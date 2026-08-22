using Godot;
using System;

/// <summary>
/// 单臂单叉 R+theta 程序化搬运演示。
///
/// 与 ProceduralTransferController 的核心差异：
/// 1. 不保存独立关节角状态，不运行通用 Cartesian IK。
/// 2. MotionState 只包含 R、theta 和固定折叠分支。
/// 3. 旋转阶段固定安全 R；径向伸缩阶段固定 theta。
/// 4. q2/q3/q4 每帧由 RThetaKinematics 闭式派生。
/// </summary>
public partial class RThetaTransferController : Node2D
{
    #region 01 导出参数：场景节点、机构几何、运动速度和 UI

    [ExportGroup("Robot")]
    [Export] public Node2D BaseOrigin;
    [Export] public Node2D Joint2;
    [Export] public Node2D Joint3;
    [Export] public Node2D Joint4;
    [Export] public Node2D EndEffector;
    [Export] public Sprite2D Wafer;
    [Export] public Sprite2D StationVisual;

    [ExportGroup("Kinematics")]
    // R+theta 闭式模型要求两段主臂等长；节点局部位置由该值统一设置。
    [Export] public float CoupledLinkLength = 168f;
    [Export] public float ToolRootOffset = 193f;
    [Export] public Vector2 PickupLocalOffset = new(69f, 0f);
    [Export] public float ReachBoundaryMargin = 12f;
    [Export] public int InitialBranch = 1;

    [ExportGroup("Visual Adapter")]
    // 默认素材与数学坐标一致。换素材时只调整符号和零位，不修改闭式公式。
    [Export] public float Joint2VisualSign = 1f;
    [Export] public float Joint3VisualSign = 1f;
    [Export] public float Joint4VisualSign = 1f;
    [Export] public float Joint2ZeroOffsetDeg;
    [Export] public float Joint3ZeroOffsetDeg;
    [Export] public float Joint4ZeroOffsetDeg;

    [ExportGroup("Station")]
    [Export] public float InitialTargetThetaDeg;
    [Export] public float WorkRadius = 500f;
    [Export] public float SafeRadius = 180f;
    [Export] public float HomeThetaDeg;
    [Export] public float StationMouthInset = 32f;
    // loadFoup.png 的开口位于图片下方，因此局部开口方向为 +Y。
    // 运行时把该方向旋转到 -u(theta)，使工位开口始终朝向机械臂基座。
    [Export] public Vector2 StationMouthLocalDirection = Vector2.Down;
    [Export] public float StationVisualRotationTrimDeg;

    [ExportGroup("Motion")]
    [Export] public float RadialSpeedPxPerSecond = 500f;
    [Export] public float AngularSpeedDegPerSecond = 90f;
    [Export] public float SpeedRampFraction = 0.12f;
    [Export] public float DwellDuration = 0.35f;

    [ExportGroup("UI")]
    [Export] public HSlider TargetThetaSlider;
    [Export] public HSlider WorkRadiusSlider;
    [Export] public HSlider SafeRadiusSlider;
    [Export] public HSlider RadialSpeedSlider;
    [Export] public HSlider AngularSpeedSlider;
    [Export] public Label TargetThetaLabel;
    [Export] public Label WorkRadiusLabel;
    [Export] public Label SafeRadiusLabel;
    [Export] public Label RadialSpeedLabel;
    [Export] public Label AngularSpeedLabel;
    [Export] public Label ModeLabel;
    [Export] public Label PhaseLabel;
    [Export] public Label JointStateLabel;
    [Export] public Button RunButton;
    [Export] public Button ZeroThetaButton;
    [Export] public Button PresetButton;
    [Export] public Button BranchButton;
    [Export] public CheckButton AutoLoopButton;
    [Export] public Button ResetButton;

    #endregion

    #region 02 状态模型：只保存 R、theta、Branch

    private enum MotionPhase
    {
        Idle,
        Rotating,
        Extending,
        Dwell,
        Retracting
    }

    private static readonly float[] ThetaPresetsDeg =
    {
        0f, 45f, 90f, 135f, 180f, -135f, -90f, -45f
    };

    private MotionPhase _phase = MotionPhase.Idle;
    private RThetaMotionState _motion;
    private RThetaJointSolution _jointSolution;
    private float _targetTheta;
    private float _phaseStartRadius;
    private float _phaseTargetRadius;
    private float _phaseStartTheta;
    private float _phaseTargetTheta;
    private float _phaseDuration = 0.001f;
    private float _phaseTime;
    private float _autoLoopDelay;
    private bool _carryingWafer;
    private bool _placing;
    private bool _updatingUi;
    private int _presetIndex;

    #endregion

    #region 03 可测试的只读运行状态与外部控制入口

    public float CurrentRadius => _motion.Radius;
    public float CurrentTheta => _motion.Theta;
    public float CurrentThetaDeg => Mathf.RadToDeg(_motion.Theta);
    public float CurrentJoint2 => _jointSolution.Joint2;
    public float CurrentJoint3 => _jointSolution.Joint3;
    public float CurrentJoint4 => _jointSolution.Joint4;
    public int CurrentBranch => _motion.Branch;
    public bool IsIdle => _phase == MotionPhase.Idle;
    public bool IsCarryingWafer => _carryingWafer;
    public string CurrentPhase => PhaseName(_phase);
    public Vector2 TargetGlobalPosition => StationTargetGlobal();
    public Vector2 CurrentPickupGlobalPosition => PickupGlobalPosition();
    public Vector2 CurrentStationMouthDirection => StationMouthGlobalDirection();

    public bool SetPolarTarget(float workRadius, float thetaDegrees)
    {
        if (_phase != MotionPhase.Idle)
            return false;

        WorkRadius = workRadius;
        _targetTheta = Mathf.DegToRad(thetaDegrees);
        ClampParameters();
        SyncControlsFromModel();
        UpdateStationVisual();
        RefreshWafer();
        RefreshUi();
        QueueRedraw();
        return true;
    }

    public void StartCycle()
    {
        if (_phase != MotionPhase.Idle)
            return;

        ReadControlsIntoModel();
        _placing = _carryingWafer;
        float targetThetaNearCurrent = _motion.Theta + ShortestAngleDelta(_motion.Theta, _targetTheta);
        if (Mathf.Abs(targetThetaNearCurrent - _motion.Theta) > 0.0001f)
            BeginRotation(targetThetaNearCurrent);
        else
            BeginExtension();

        RefreshUi();
    }

    #endregion

    #region 04 Godot 生命周期与输入

    public override void _Ready()
    {
        if (!ValidateRequiredNodes())
            return;

        // 几何长度来自模型参数，不从 PNG 尺寸反推。
        Joint3.Position = new Vector2(CoupledLinkLength, 0f);
        Joint4.Position = new Vector2(CoupledLinkLength, 0f);
        EndEffector.Position = new Vector2(ToolRootOffset, 0f);

        _targetTheta = Mathf.DegToRad(InitialTargetThetaDeg);
        _motion = new RThetaMotionState(
            SafeRadius,
            Mathf.DegToRad(HomeThetaDeg),
            InitialBranch);

        ConfigureSliders();
        WireUi();
        ClampParameters();
        SyncControlsFromModel();
        ApplyPolarPose(_motion);
        UpdateStationVisual();
        RefreshWafer();
        RefreshUi();
        QueueRedraw();
    }

    public override void _Process(double delta)
    {
        float dt = (float)delta;
        if (_phase == MotionPhase.Idle)
        {
            if (AutoLoopButton != null && AutoLoopButton.ButtonPressed)
            {
                _autoLoopDelay -= dt;
                if (_autoLoopDelay <= 0f)
                    StartCycle();
            }

            return;
        }

        _phaseTime += dt;
        if (_phase == MotionPhase.Dwell)
        {
            ApplyPolarPose(_motion);
            RefreshWafer();
            if (_phaseTime >= DwellDuration)
                BeginRetraction();
        }
        else
        {
            float normalizedTime = Mathf.Clamp(_phaseTime / _phaseDuration, 0f, 1f);
            float progress = TrapezoidalProgress(normalizedTime, SpeedRampFraction);
            float radius = Mathf.Lerp(_phaseStartRadius, _phaseTargetRadius, progress);
            float theta = Mathf.Lerp(_phaseStartTheta, _phaseTargetTheta, progress);
            _motion = new RThetaMotionState(radius, theta, _motion.Branch);
            ApplyPolarPose(_motion);

            if (normalizedTime >= 1f)
                CompleteCurrentMotionPhase();
        }

        RefreshWafer();
        RefreshUi();
        QueueRedraw();
    }

    public override void _Input(InputEvent inputEvent)
    {
        if (inputEvent is not InputEventMouseButton mouse ||
            mouse.ButtonIndex != MouseButton.Left ||
            !mouse.Pressed ||
            _phase != MotionPhase.Idle)
        {
            return;
        }

        Vector2 click = GetViewport().GetMousePosition();
        if (click.X < 390f)
            return;

        Vector2 offset = click - BaseOrigin.GlobalPosition;
        if (offset.LengthSquared() < 1f)
            return;

        SetPolarTarget(offset.Length(), Mathf.RadToDeg(offset.Angle()));
    }

    #endregion

    #region 05 状态机：安全半径旋转、径向伸出、取放和原路缩回

    private void BeginRotation(float targetTheta)
    {
        float angleDistanceDeg = Mathf.Abs(Mathf.RadToDeg(targetTheta - _motion.Theta));
        BeginMotionPhase(
            MotionPhase.Rotating,
            _motion.Radius,
            targetTheta,
            DurationForDistance(angleDistanceDeg, CurrentAngularSpeed()));
    }

    private void BeginExtension()
    {
        float distance = Mathf.Abs(WorkRadius - _motion.Radius);
        BeginMotionPhase(
            MotionPhase.Extending,
            WorkRadius,
            _motion.Theta,
            DurationForDistance(distance, CurrentRadialSpeed()));
    }

    private void BeginRetraction()
    {
        float distance = Mathf.Abs(_motion.Radius - SafeRadius);
        BeginMotionPhase(
            MotionPhase.Retracting,
            SafeRadius,
            _motion.Theta,
            DurationForDistance(distance, CurrentRadialSpeed()));
    }

    private void BeginMotionPhase(
        MotionPhase phase,
        float targetRadius,
        float targetTheta,
        float duration)
    {
        _phase = phase;
        _phaseTime = 0f;
        _phaseStartRadius = _motion.Radius;
        _phaseTargetRadius = targetRadius;
        _phaseStartTheta = _motion.Theta;
        _phaseTargetTheta = targetTheta;
        _phaseDuration = Mathf.Max(0.001f, duration);
        SetControlsEditable(false);
    }

    private void CompleteCurrentMotionPhase()
    {
        _motion = new RThetaMotionState(
            _phaseTargetRadius,
            _phaseTargetTheta,
            _motion.Branch);
        ApplyPolarPose(_motion);

        switch (_phase)
        {
            case MotionPhase.Rotating:
                BeginExtension();
                break;
            case MotionPhase.Extending:
                _phase = MotionPhase.Dwell;
                _phaseTime = 0f;
                _carryingWafer = !_placing;
                break;
            case MotionPhase.Retracting:
                _phase = MotionPhase.Idle;
                _phaseTime = 0f;
                _autoLoopDelay = 0.8f;
                SetControlsEditable(true);
                break;
        }
    }

    #endregion

    #region 06 R+theta 闭式求解与视觉适配

    private void ApplyPolarPose(RThetaMotionState state)
    {
        if (!RThetaKinematics.TrySolve(
                state,
                CoupledLinkLength,
                ToolPickupOffset(),
                out _jointSolution))
        {
            GD.PushError(
                $"RThetaKinematics: unreachable polar state R={state.Radius:F2}, " +
                $"theta={Mathf.RadToDeg(state.Theta):F2} deg.");
            return;
        }

        Joint2.Rotation = Joint2VisualSign * _jointSolution.Joint2 + Mathf.DegToRad(Joint2ZeroOffsetDeg);
        Joint3.Rotation = Joint3VisualSign * _jointSolution.Joint3 + Mathf.DegToRad(Joint3ZeroOffsetDeg);
        Joint4.Rotation = Joint4VisualSign * _jointSolution.Joint4 + Mathf.DegToRad(Joint4ZeroOffsetDeg);
    }

    private float ToolPickupOffset()
    {
        return ToolRootOffset + PickupLocalOffset.X;
    }

    #endregion

    #region 07 UI 参数、预设与复位

    private void ConfigureSliders()
    {
        float minReach = MinimumUsableRadius();
        float maxReach = MaximumUsableRadius();

        ConfigureSlider(TargetThetaSlider, -180f, 180f, 1f, InitialTargetThetaDeg);
        ConfigureSlider(WorkRadiusSlider, Mathf.Max(320f, minReach + 60f), maxReach, 1f, WorkRadius);
        ConfigureSlider(SafeRadiusSlider, Mathf.Max(120f, minReach), Mathf.Min(280f, maxReach - 40f), 1f, SafeRadius);
        ConfigureSlider(RadialSpeedSlider, 100f, 1200f, 10f, RadialSpeedPxPerSecond);
        ConfigureSlider(AngularSpeedSlider, 15f, 90f, 1f, AngularSpeedDegPerSecond);
    }

    private void WireUi()
    {
        if (TargetThetaSlider != null)
            TargetThetaSlider.ValueChanged += _ => OnControlsChanged();
        if (WorkRadiusSlider != null)
            WorkRadiusSlider.ValueChanged += _ => OnControlsChanged();
        if (SafeRadiusSlider != null)
            SafeRadiusSlider.ValueChanged += _ => OnControlsChanged();
        if (RadialSpeedSlider != null)
            RadialSpeedSlider.ValueChanged += _ => OnControlsChanged();
        if (AngularSpeedSlider != null)
            AngularSpeedSlider.ValueChanged += _ => OnControlsChanged();
        if (RunButton != null)
            RunButton.Pressed += StartCycle;
        if (ZeroThetaButton != null)
            ZeroThetaButton.Pressed += () => SetPolarTarget(WorkRadius, 0f);
        if (PresetButton != null)
            PresetButton.Pressed += NextPreset;
        if (BranchButton != null)
            BranchButton.Pressed += ToggleBranch;
        if (ResetButton != null)
            ResetButton.Pressed += ResetHome;
    }

    private void OnControlsChanged()
    {
        if (_updatingUi || _phase != MotionPhase.Idle)
            return;

        ReadControlsIntoModel();
        _motion = new RThetaMotionState(SafeRadius, _motion.Theta, _motion.Branch);
        ApplyPolarPose(_motion);
        UpdateStationVisual();
        RefreshWafer();
        RefreshUi();
        QueueRedraw();
    }

    private void ReadControlsIntoModel()
    {
        if (TargetThetaSlider != null)
            _targetTheta = Mathf.DegToRad((float)TargetThetaSlider.Value);
        if (WorkRadiusSlider != null)
            WorkRadius = (float)WorkRadiusSlider.Value;
        if (SafeRadiusSlider != null)
            SafeRadius = (float)SafeRadiusSlider.Value;
        if (RadialSpeedSlider != null)
            RadialSpeedPxPerSecond = (float)RadialSpeedSlider.Value;
        if (AngularSpeedSlider != null)
            AngularSpeedDegPerSecond = (float)AngularSpeedSlider.Value;

        ClampParameters();
        SyncControlsFromModel();
    }

    private void ClampParameters()
    {
        float minReach = MinimumUsableRadius();
        float maxReach = MaximumUsableRadius();
        WorkRadius = Mathf.Clamp(WorkRadius, Mathf.Max(320f, minReach + 60f), maxReach);
        SafeRadius = Mathf.Clamp(SafeRadius, Mathf.Max(120f, minReach), WorkRadius - 40f);
        RadialSpeedPxPerSecond = Mathf.Clamp(RadialSpeedPxPerSecond, 100f, 1200f);
        AngularSpeedDegPerSecond = Mathf.Clamp(AngularSpeedDegPerSecond, 15f, 90f);
        SpeedRampFraction = Mathf.Clamp(SpeedRampFraction, 0.02f, 0.3f);
    }

    private void SyncControlsFromModel()
    {
        _updatingUi = true;
        if (TargetThetaSlider != null)
            TargetThetaSlider.Value = Mathf.RadToDeg(NormalizeAngle(_targetTheta));
        if (WorkRadiusSlider != null)
            WorkRadiusSlider.Value = WorkRadius;
        if (SafeRadiusSlider != null)
            SafeRadiusSlider.Value = SafeRadius;
        if (RadialSpeedSlider != null)
            RadialSpeedSlider.Value = RadialSpeedPxPerSecond;
        if (AngularSpeedSlider != null)
            AngularSpeedSlider.Value = AngularSpeedDegPerSecond;
        _updatingUi = false;
    }

    private void NextPreset()
    {
        if (_phase != MotionPhase.Idle)
            return;

        _presetIndex = (_presetIndex + 1) % ThetaPresetsDeg.Length;
        SetPolarTarget(WorkRadius, ThetaPresetsDeg[_presetIndex]);
    }

    private void ToggleBranch()
    {
        if (_phase != MotionPhase.Idle)
            return;

        _motion = new RThetaMotionState(_motion.Radius, _motion.Theta, -_motion.Branch);
        ApplyPolarPose(_motion);
        RefreshUi();
        QueueRedraw();
    }

    private void ResetHome()
    {
        _phase = MotionPhase.Idle;
        _phaseTime = 0f;
        _autoLoopDelay = 0.8f;
        _carryingWafer = false;
        _placing = false;
        _motion = new RThetaMotionState(
            SafeRadius,
            Mathf.DegToRad(HomeThetaDeg),
            InitialBranch);
        ApplyPolarPose(_motion);
        SetControlsEditable(true);
        RefreshWafer();
        RefreshUi();
        QueueRedraw();
    }

    private void SetControlsEditable(bool editable)
    {
        if (TargetThetaSlider != null)
            TargetThetaSlider.Editable = editable;
        if (WorkRadiusSlider != null)
            WorkRadiusSlider.Editable = editable;
        if (SafeRadiusSlider != null)
            SafeRadiusSlider.Editable = editable;
        if (RadialSpeedSlider != null)
            RadialSpeedSlider.Editable = editable;
        if (AngularSpeedSlider != null)
            AngularSpeedSlider.Editable = editable;
        if (RunButton != null)
            RunButton.Disabled = !editable;
        if (ZeroThetaButton != null)
            ZeroThetaButton.Disabled = !editable;
        if (PresetButton != null)
            PresetButton.Disabled = !editable;
        if (BranchButton != null)
            BranchButton.Disabled = !editable;
        if (ResetButton != null)
            ResetButton.Disabled = false;
    }

    #endregion

    #region 08 工位、晶圆和 UI 状态同步

    private void RefreshWafer()
    {
        if (Wafer == null)
            return;

        Wafer.GlobalPosition = _carryingWafer
            ? PickupGlobalPosition()
            : StationTargetGlobal();
        Wafer.GlobalRotation = _carryingWafer ? EndEffector.GlobalRotation : 0f;
    }

    private void UpdateStationVisual()
    {
        if (StationVisual == null)
            return;

        Vector2 direction = RThetaKinematics.Direction(_targetTheta);
        Vector2 mouthLocal = SafeNormalize(StationMouthLocalDirection, Vector2.Down);
        Vector2 desiredMouthDirection = -direction;
        float halfDepth = 70f;
        if (StationVisual.Texture != null)
            halfDepth = StationVisual.Texture.GetSize().Y * Mathf.Abs(StationVisual.Scale.Y) * 0.5f;

        StationVisual.GlobalPosition = StationTargetGlobal() +
                                       direction * Mathf.Max(0f, halfDepth - StationMouthInset);
        StationVisual.GlobalRotation = desiredMouthDirection.Angle() -
                                       mouthLocal.Angle() +
                                       Mathf.DegToRad(StationVisualRotationTrimDeg);
        StationVisual.Modulate = new Color(0.6f, 0.9f, 1f, 0.58f);
    }

    private Vector2 StationMouthGlobalDirection()
    {
        if (StationVisual == null)
            return Vector2.Zero;

        Vector2 mouthLocal = SafeNormalize(StationMouthLocalDirection, Vector2.Down);
        return mouthLocal.Rotated(StationVisual.GlobalRotation);
    }

    private void RefreshUi()
    {
        if (TargetThetaLabel != null)
            TargetThetaLabel.Text = $"Target theta: {Mathf.RadToDeg(NormalizeAngle(_targetTheta)):F0} deg";
        if (WorkRadiusLabel != null)
            WorkRadiusLabel.Text = $"Work radius R: {WorkRadius:F0} px";
        if (SafeRadiusLabel != null)
            SafeRadiusLabel.Text = $"Safe radius R: {SafeRadius:F0} px";
        if (RadialSpeedLabel != null)
            RadialSpeedLabel.Text = $"Radial speed: {CurrentRadialSpeed():F0} px/s";
        if (AngularSpeedLabel != null)
            AngularSpeedLabel.Text = $"Angular speed: {CurrentAngularSpeed():F0} deg/s";
        if (ModeLabel != null)
        {
            string branch = _motion.Branch > 0 ? "upper" : "lower";
            ModeLabel.Text = $"R + theta | R={_motion.Radius:F1} | theta={CurrentThetaDeg:F1} | {branch}";
        }
        if (PhaseLabel != null)
        {
            string wafer = _carryingWafer ? "wafer on hand" : "wafer at station";
            string phase = _phase == MotionPhase.Dwell
                ? (_placing ? "Place wafer" : "Pick wafer")
                : PhaseName(_phase);
            PhaseLabel.Text = $"Phase: {phase} | {wafer}";
        }
        if (JointStateLabel != null)
        {
            JointStateLabel.Text =
                $"q2={Mathf.RadToDeg(_jointSolution.Joint2):F1} deg\n" +
                $"q3={Mathf.RadToDeg(_jointSolution.Joint3):F1} deg\n" +
                $"q4={Mathf.RadToDeg(_jointSolution.Joint4):F1} deg";
        }
        if (RunButton != null)
            RunButton.Text = _carryingWafer ? "Run place" : "Run pick";
        if (BranchButton != null)
            BranchButton.Text = _motion.Branch > 0 ? "Fold: upper" : "Fold: lower";
    }

    private Vector2 StationTargetGlobal()
    {
        return BaseOrigin.GlobalPosition + RThetaKinematics.PickupOffset(WorkRadius, _targetTheta);
    }

    private Vector2 PickupGlobalPosition()
    {
        return EndEffector.ToGlobal(PickupLocalOffset);
    }

    #endregion

    #region 09 预计轨迹与工作范围绘制

    public override void _Draw()
    {
        if (BaseOrigin == null)
            return;

        Vector2 baseLocal = ToLocal(BaseOrigin.GlobalPosition);
        float minReach = MinimumUsableRadius();
        float maxReach = MaximumUsableRadius();
        Color axisColor = new(0.88f, 0.94f, 0.98f, 0.20f);
        Color rangeColor = new(0.23f, 0.70f, 0.55f, 0.20f);
        Color previewColor = new(0.404f, 0.404f, 0.404f, 0.50f);
        Color radialColor = new(1f, 0.76f, 0.20f, 0.92f);
        Color targetColor = new(0.25f, 0.85f, 1f, 0.95f);

        DrawLine(baseLocal + Vector2.Left * maxReach, baseLocal + Vector2.Right * maxReach, axisColor, 2f);
        DrawLine(baseLocal + Vector2.Up * maxReach, baseLocal + Vector2.Down * maxReach, axisColor, 2f);
        DrawArc(baseLocal, maxReach, 0f, Mathf.Tau, 128, rangeColor, 2f);
        DrawArc(baseLocal, minReach, 0f, Mathf.Tau, 96, rangeColor, 2f);
        DrawCircle(baseLocal, 5f, new Color(0.95f, 0.95f, 1f, 0.95f));

        DrawPredictedRotationArc(baseLocal, previewColor);
        Vector2 direction = RThetaKinematics.Direction(_targetTheta);
        Vector2 radialStart = baseLocal + direction * SafeRadius;
        Vector2 radialEnd = baseLocal + direction * WorkRadius;
        DrawLine(radialStart, radialEnd, radialColor, 5f);
        DrawCircle(radialStart, 5f, previewColor);
        DrawCircle(radialEnd, 9f, targetColor);
    }

    private void DrawPredictedRotationArc(Vector2 baseLocal, Color color)
    {
        float start = _phase == MotionPhase.Idle ? _motion.Theta : _phaseStartTheta;
        float delta = ShortestAngleDelta(start, _targetTheta);
        const int steps = 48;
        Vector2 previous = baseLocal + RThetaKinematics.Direction(start) * SafeRadius;
        for (int i = 1; i <= steps; i++)
        {
            float t = i / (float)steps;
            Vector2 current = baseLocal + RThetaKinematics.Direction(start + delta * t) * SafeRadius;
            DrawLine(previous, current, color, 3f);
            previous = current;
        }
    }

    #endregion

    #region 10 数值辅助与约束

    private bool ValidateRequiredNodes()
    {
        if (BaseOrigin != null && Joint2 != null && Joint3 != null &&
            Joint4 != null && EndEffector != null)
        {
            return true;
        }

        GD.PrintErr("RThetaTransferController: robot node paths are not assigned.");
        SetProcess(false);
        return false;
    }

    private float MinimumUsableRadius()
    {
        return RThetaKinematics.MinimumRadius(CoupledLinkLength, ToolPickupOffset()) + ReachBoundaryMargin;
    }

    private float MaximumUsableRadius()
    {
        return RThetaKinematics.MaximumRadius(CoupledLinkLength, ToolPickupOffset()) - ReachBoundaryMargin;
    }

    private float CurrentRadialSpeed()
    {
        return Mathf.Clamp(RadialSpeedPxPerSecond, 100f, 1200f);
    }

    private float CurrentAngularSpeed()
    {
        return Mathf.Clamp(AngularSpeedDegPerSecond, 15f, 90f);
    }

    private float DurationForDistance(float distance, float maximumSpeed)
    {
        // 梯形速度曲线的归一化面积为 1-ramp；据此保证峰值不超过 Slider 设定值。
        float ramp = Mathf.Clamp(SpeedRampFraction, 0.02f, 0.3f);
        return distance / Mathf.Max(maximumSpeed * (1f - ramp), 0.001f);
    }

    private static float TrapezoidalProgress(float t, float rampFraction)
    {
        float x = Mathf.Clamp(t, 0f, 1f);
        float ramp = Mathf.Clamp(rampFraction, 0.02f, 0.3f);
        float area = 1f - ramp;
        if (x < ramp)
            return x * x / (2f * ramp * area);
        if (x <= 1f - ramp)
            return (x - 0.5f * ramp) / area;

        float remaining = 1f - x;
        return 1f - remaining * remaining / (2f * ramp * area);
    }

    private static float ShortestAngleDelta(float from, float to)
    {
        return Mathf.PosMod(to - from + Mathf.Pi, Mathf.Tau) - Mathf.Pi;
    }

    private static float NormalizeAngle(float angle)
    {
        return Mathf.PosMod(angle + Mathf.Pi, Mathf.Tau) - Mathf.Pi;
    }

    private static Vector2 SafeNormalize(Vector2 vector, Vector2 fallback)
    {
        return vector.LengthSquared() > 0.000001f ? vector.Normalized() : fallback;
    }

    private static void ConfigureSlider(
        HSlider slider,
        float min,
        float max,
        float step,
        float value)
    {
        if (slider == null)
            return;

        slider.MinValue = min;
        slider.MaxValue = max;
        slider.Step = step;
        slider.Value = Mathf.Clamp(value, min, max);
    }

    private static string PhaseName(MotionPhase phase)
    {
        return phase switch
        {
            MotionPhase.Idle => "Idle",
            MotionPhase.Rotating => "Rotate theta at safe R",
            MotionPhase.Extending => "Radial extend R",
            MotionPhase.Dwell => "Dwell",
            MotionPhase.Retracting => "Radial retract R",
            _ => "Idle"
        };
    }

    #endregion
}
