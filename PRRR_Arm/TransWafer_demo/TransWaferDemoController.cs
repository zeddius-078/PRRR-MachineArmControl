using Godot;
using System.Collections.Generic;

public partial class TransWaferDemoController : Node2D
{
    #region 01 导出参数：双机械臂节点、三工位几何、运动时序、诊断与 UI 绑定

    [ExportGroup("Arm 1")]
    [Export] public Node2D Arm1BaseOrigin;
    [Export] public Node2D Arm1Joint2;
    [Export] public Node2D Arm1Joint3;
    [Export] public Node2D Arm1Joint4;
    [Export] public Node2D Arm1EndEffector;

    [ExportGroup("Arm 2")]
    [Export] public Node2D Arm2BaseOrigin;
    [Export] public Node2D Arm2Joint2;
    [Export] public Node2D Arm2Joint3;
    [Export] public Node2D Arm2Joint4;
    [Export] public Node2D Arm2EndEffector;

    [ExportGroup("Stations")]
    [Export] public Sprite2D Station1Visual;
    [Export] public Sprite2D Station2Visual;
    [Export] public Sprite2D Station3Visual;
    [Export] public Label Station1NameLabel;
    [Export] public Label Station2NameLabel;
    [Export] public Label Station3NameLabel;
    [Export] public Sprite2D Wafer;

    [ExportGroup("Geometry")]
    [Export] public float Link1Length = 101f;
    [Export] public float Link2Length = 101f;
    [Export] public float ToolLength = 132f;
    [Export] public float HomeRadius = 130f;
    [Export] public float OuterStationAxisDistance = 320f;
    [Export] public float CenterLineTolerance = 8f;
    [Export] public float StationMouthInset = 32f;
    [Export] public float StationVisualRotationOffsetDeg = 90f;
    [Export] public Vector2 PickupLocalOffset = new(41f, 0f);

    [ExportGroup("Motion")]
    [Export] public float PlannedJointSpeedLimitDegPerSecond = 90f;
    [Export] public float RadialDuration = 1.05f;
    [Export] public float TransitionDuration = 1.0f;
    [Export] public float InlineDuration = 1.35f;
    [Export] public float CenteredDuration = 1.6f;
    [Export] public float HomePivotDuration = 2.8f;
    [Export] public float DwellDuration = 0.28f;
    [Export] public float AutoLoopDelay = 0.25f;
    [Export] public float MotionSpeedDegPerSecond = 90f;

    [ExportGroup("Diagnostics")]
    [Export] public bool MotionDiagnosticsEnabled = true;
    [Export] public float DiagnosticSpeedLimitDegPerSecond = 90f;
    [Export] public float RadialElbowTravelWarnDeg = 180f;

    [ExportGroup("UI")]
    [Export] public HSlider Station1OffsetSlider;
    [Export] public HSlider Station3OffsetSlider;
    [Export] public HSlider InlineStrokeSlider;
    [Export] public HSlider RetractRadiusSlider;
    [Export] public HSlider MotionSpeedSlider;
    [Export] public Label PhaseLabel;
    [Export] public Label RouteLabel;
    [Export] public Label Station1OffsetLabel;
    [Export] public Label Station3OffsetLabel;
    [Export] public Label InlineStrokeLabel;
    [Export] public Label RetractRadiusLabel;
    [Export] public Label MotionSpeedLabel;
    [Export] public Button RunButton;
    [Export] public Button CenterOffsetsButton;
    [Export] public Button PresetButton;
    [Export] public Button ResetButton;
    [Export] public CheckButton AutoLoopButton;

    #endregion

    #region 02 类型定义：机械臂、工位、路径段、传输阶段与路径数据

    private enum ArmId
    {
        None,
        Arm1,
        Arm2
    }

    private enum StationId
    {
        Station1,
        Station2,
        Station3
    }

    private enum SegmentKind
    {
        Centered,
        Radial,
        Transition,
        Inline
    }

    private enum TransferPhase
    {
        Idle,
        ExtendToPick,
        PickDwell,
        RetractFromPick,
        PivotAtHome,
        ExtendToPlace,
        PlaceDwell,
        RetractFromPlace
    }

    private readonly struct TransferLeg
    {
        public readonly ArmId Arm;
        public readonly StationId From;
        public readonly StationId To;

        public TransferLeg(ArmId arm, StationId from, StationId to)
        {
            Arm = arm;
            From = from;
            To = to;
        }
    }

    private readonly struct PathSegment
    {
        public readonly Vector2 A;
        public readonly Vector2 B;
        public readonly float AngleA;
        public readonly float AngleB;
        public readonly float Duration;
        public readonly SegmentKind Kind;
        public readonly bool HasJointPose;
        public readonly float J2A;
        public readonly float J3A;
        public readonly float J4A;
        public readonly float J2B;
        public readonly float J3B;
        public readonly float J4B;

        public PathSegment(Vector2 a, Vector2 b, float angleA, float angleB, float duration, SegmentKind kind)
        {
            A = a;
            B = b;
            AngleA = angleA;
            AngleB = angleB;
            Duration = Mathf.Max(duration, 0.001f);
            Kind = kind;
            HasJointPose = false;
            J2A = 0f;
            J3A = 0f;
            J4A = 0f;
            J2B = 0f;
            J3B = 0f;
            J4B = 0f;
        }

        public PathSegment(
            Vector2 a,
            Vector2 b,
            float angleA,
            float angleB,
            float duration,
            SegmentKind kind,
            float j2A,
            float j3A,
            float j4A,
            float j2B,
            float j3B,
            float j4B)
        {
            A = a;
            B = b;
            AngleA = angleA;
            AngleB = angleB;
            Duration = Mathf.Max(duration, 0.001f);
            Kind = kind;
            HasJointPose = true;
            J2A = j2A;
            J3A = j3A;
            J4A = j4A;
            J2B = j2B;
            J3B = j3B;
            J4B = j4B;
        }
    }

    private readonly struct PoseSample
    {
        public readonly Vector2 Position;
        public readonly float Angle;
        public readonly SegmentKind Kind;
        public readonly bool HasJointPose;
        public readonly float J2;
        public readonly float J3;
        public readonly float J4;

        public PoseSample(Vector2 position, float angle, SegmentKind kind)
        {
            Position = position;
            Angle = angle;
            Kind = kind;
            HasJointPose = false;
            J2 = 0f;
            J3 = 0f;
            J4 = 0f;
        }

        public PoseSample(Vector2 position, float angle, SegmentKind kind, float j2, float j3, float j4)
        {
            Position = position;
            Angle = angle;
            Kind = kind;
            HasJointPose = true;
            J2 = j2;
            J3 = j3;
            J4 = j4;
        }
    }

    private sealed class RobotRig
    {
        public readonly ArmId Id;
        public readonly string Name;
        public readonly Node2D BaseOrigin;
        public readonly Node2D Joint2;
        public readonly Node2D Joint3;
        public readonly Node2D Joint4;
        public readonly Node2D EndEffector;
        public float J2;
        public float J3;
        public float J4;
        public int PreferredBendSign = 1;

        public RobotRig(ArmId id, string name, Node2D baseOrigin, Node2D joint2, Node2D joint3, Node2D joint4, Node2D endEffector)
        {
            Id = id;
            Name = name;
            BaseOrigin = baseOrigin;
            Joint2 = joint2;
            Joint3 = joint3;
            Joint4 = joint4;
            EndEffector = endEffector;
        }
    }

    private sealed class MotionPath
    {
        public readonly List<PathSegment> Segments = new();
        public StationId Station;
        public Vector2 TargetGlobal;
        public Vector2 InlineStartGlobal;
        public Vector2 RadialEndGlobal;
        public Vector2 MotionDir;
        public float TotalDuration = 0.001f;
        public float HomeJ2;
        public float HomeJ3;
        public float HomeJ4;
        public bool IsCentered;
    }

    #endregion

    #region 03 运行状态字段：循环路线、工位缓存、状态机变量与诊断缓存

    private readonly TransferLeg[] _legs =
    {
        new(ArmId.Arm1, StationId.Station1, StationId.Station2),
        new(ArmId.Arm2, StationId.Station2, StationId.Station3),
        new(ArmId.Arm2, StationId.Station3, StationId.Station2),
        new(ArmId.Arm1, StationId.Station2, StationId.Station1),
    };

    private readonly Vector2[] _stationTargets = new Vector2[3];
    private RobotRig _arm1;
    private RobotRig _arm2;
    private RobotRig _activeArm;
    private MotionPath _pickPath;
    private MotionPath _placePath;
    private TransferPhase _phase = TransferPhase.Idle;
    private StationId _waferStation = StationId.Station1;
    private ArmId _waferCarrier = ArmId.None;
    private int _legIndex;
    private int _presetIndex;
    private float _phaseTime;
    private float _idleDelay;
    private float _station1OffsetY = -70f;
    private float _station3OffsetY = 70f;
    private float _inlineStroke = 115f;
    private bool _running = true;
    private bool _diagReady;
    private bool _diagSegmentReady;
    private bool _diagRadialTravelWarned;
    private ArmId _diagArm = ArmId.None;
    private TransferPhase _diagPhase = TransferPhase.Idle;
    private SegmentKind _diagSegment = SegmentKind.Centered;
    private StationId _diagStation = StationId.Station1;
    private string _diagMotionName = string.Empty;
    private float _diagLastJ2;
    private float _diagLastJ3;
    private float _diagLastJ4;
    private float _diagSegmentStartJ2;
    private float _diagSegmentStartJ3;
    private float _diagSegmentStartJ4;
    private float _diagSegmentTime;
    private float _diagPeakJ2Speed;
    private float _diagPeakJ3Speed;
    private float _diagPeakJ4Speed;

    private readonly Vector2[] _offsetPresets =
    {
        new(0f, 0f),
        new(-90f, 90f),
        new(95f, -85f),
        new(-110f, 35f),
    };

    #endregion

    #region 04 Godot 生命周期：初始化、逐帧推进与轨迹绘制入口

    public override void _Ready()
    {
        _arm1 = new RobotRig(ArmId.Arm1, "Arm1", Arm1BaseOrigin, Arm1Joint2, Arm1Joint3, Arm1Joint4, Arm1EndEffector);
        _arm2 = new RobotRig(ArmId.Arm2, "Arm2", Arm2BaseOrigin, Arm2Joint2, Arm2Joint3, Arm2Joint4, Arm2EndEffector);

        if (!ValidateRig(_arm1) || !ValidateRig(_arm2) || Wafer == null)
        {
            GD.PrintErr("TransWaferDemoController: scene node paths are not assigned.");
            SetProcess(false);
            return;
        }

        CacheRigAngles(_arm1);
        CacheRigAngles(_arm2);
        ConfigureUi();
        WireUi();
        ResetDemo();
    }

    public override void _Process(double delta)
    {
        float dt = (float)delta;
        RefreshUi();

        if (!_running)
            return;

        if (_phase == TransferPhase.Idle)
        {
            if (AutoLoopButton != null && !AutoLoopButton.ButtonPressed)
                return;

            _idleDelay -= dt;
            if (_idleDelay <= 0f)
                StartNextTransfer();
            return;
        }

        _phaseTime += dt;
        TickTransferPhase();
        RunMotionDiagnostics(dt); // TEST: comment this single line to disable runtime joint diagnostics.
        RefreshWafer();
        QueueRedraw();
    }

    public override void _Draw()
    {
        DrawStationGuides();
        DrawPreviewPath(_arm1, StationId.Station1, new Color(0.42f, 0.42f, 0.42f, 0.5f));
        DrawPreviewPath(_arm1, StationId.Station2, new Color(0.42f, 0.42f, 0.42f, 0.5f));
        DrawPreviewPath(_arm2, StationId.Station2, new Color(0.42f, 0.42f, 0.42f, 0.5f));
        DrawPreviewPath(_arm2, StationId.Station3, new Color(0.42f, 0.42f, 0.42f, 0.5f));

        if (_pickPath != null)
            DrawPath(_pickPath, 4f, new Color(0.25f, 0.95f, 0.55f, 0.9f));
        if (_placePath != null)
            DrawPath(_placePath, 4f, new Color(0.3f, 0.72f, 1f, 0.9f));
    }

    #endregion

    #region 05 节点校验与 UI 控制：滑条范围、按钮事件、预设和复位

    private bool ValidateRig(RobotRig rig)
    {
        return rig.BaseOrigin != null && rig.Joint2 != null && rig.Joint3 != null &&
               rig.Joint4 != null && rig.EndEffector != null;
    }

    private void CacheRigAngles(RobotRig rig)
    {
        rig.J2 = rig.Joint2.Rotation;
        rig.J3 = rig.Joint3.Rotation;
        rig.J4 = rig.Joint4.Rotation;
    }

    private void ConfigureUi()
    {
        if (Station1OffsetSlider != null)
        {
            Station1OffsetSlider.MinValue = -110f;
            Station1OffsetSlider.MaxValue = 110f;
            Station1OffsetSlider.Value = _station1OffsetY;
        }

        if (Station3OffsetSlider != null)
        {
            Station3OffsetSlider.MinValue = -110f;
            Station3OffsetSlider.MaxValue = 110f;
            Station3OffsetSlider.Value = _station3OffsetY;
        }

        if (InlineStrokeSlider != null)
        {
            InlineStrokeSlider.MinValue = 80f;
            InlineStrokeSlider.MaxValue = 145f;
            InlineStrokeSlider.Value = _inlineStroke;
        }

        if (RetractRadiusSlider != null)
        {
            RetractRadiusSlider.MinValue = 105f;
            RetractRadiusSlider.MaxValue = 150f;
            RetractRadiusSlider.Value = HomeRadius;
        }

        if (MotionSpeedSlider != null)
        {
            MotionSpeedSlider.MinValue = 15f;
            MotionSpeedSlider.MaxValue = 90f;
            MotionSpeedSlider.Step = 1f;
            MotionSpeedSlider.Value = MotionSpeedDegPerSecond;
        }

        if (AutoLoopButton != null)
            AutoLoopButton.ButtonPressed = true;
    }

    private void WireUi()
    {
        if (Station1OffsetSlider != null)
            Station1OffsetSlider.ValueChanged += value => OnStationControlChanged();
        if (Station3OffsetSlider != null)
            Station3OffsetSlider.ValueChanged += value => OnStationControlChanged();
        if (InlineStrokeSlider != null)
            InlineStrokeSlider.ValueChanged += value => OnStationControlChanged();
        if (RetractRadiusSlider != null)
            RetractRadiusSlider.ValueChanged += value => OnStationControlChanged();
        if (MotionSpeedSlider != null)
            MotionSpeedSlider.ValueChanged += value => OnStationControlChanged();
        if (RunButton != null)
            RunButton.Pressed += OnRunPressed;
        if (CenterOffsetsButton != null)
            CenterOffsetsButton.Pressed += OnCenterOffsetsPressed;
        if (PresetButton != null)
            PresetButton.Pressed += OnPresetPressed;
        if (ResetButton != null)
            ResetButton.Pressed += ResetDemo;
    }

    private void OnStationControlChanged()
    {
        ReadUiValues();
        UpdateStationGeometry();
        UpdateStationVisuals();

        if (_phase == TransferPhase.Idle)
            ApplyWaitingHomes();

        RefreshWafer();
        RefreshUi();
        QueueRedraw();
    }

    private void OnRunPressed()
    {
        if (_phase == TransferPhase.Idle)
        {
            _running = true;
            _idleDelay = 0f;
            StartNextTransfer();
            return;
        }

        _running = !_running;
        RefreshUi();
    }

    private void OnCenterOffsetsPressed()
    {
        _station1OffsetY = 0f;
        _station3OffsetY = 0f;
        SyncUiValues();
        OnStationControlChanged();
    }

    private void OnPresetPressed()
    {
        _presetIndex = (_presetIndex + 1) % _offsetPresets.Length;
        Vector2 preset = _offsetPresets[_presetIndex];
        _station1OffsetY = preset.X;
        _station3OffsetY = preset.Y;
        SyncUiValues();
        OnStationControlChanged();
    }

    private void ReadUiValues()
    {
        if (Station1OffsetSlider != null)
            _station1OffsetY = (float)Station1OffsetSlider.Value;
        if (Station3OffsetSlider != null)
            _station3OffsetY = (float)Station3OffsetSlider.Value;
        if (InlineStrokeSlider != null)
            _inlineStroke = (float)InlineStrokeSlider.Value;
        if (RetractRadiusSlider != null)
            HomeRadius = (float)RetractRadiusSlider.Value;
        if (MotionSpeedSlider != null)
            MotionSpeedDegPerSecond = (float)MotionSpeedSlider.Value;

        _station1OffsetY = Mathf.Clamp(_station1OffsetY, -110f, 110f);
        _station3OffsetY = Mathf.Clamp(_station3OffsetY, -110f, 110f);
        _inlineStroke = Mathf.Clamp(_inlineStroke, 80f, 145f);
        HomeRadius = Mathf.Clamp(HomeRadius, 105f, 150f);
        MotionSpeedDegPerSecond = Mathf.Clamp(MotionSpeedDegPerSecond, 15f, 90f);
    }

    private void SyncUiValues()
    {
        if (Station1OffsetSlider != null)
            Station1OffsetSlider.SetValueNoSignal(_station1OffsetY);
        if (Station3OffsetSlider != null)
            Station3OffsetSlider.SetValueNoSignal(_station3OffsetY);
        if (InlineStrokeSlider != null)
            InlineStrokeSlider.SetValueNoSignal(_inlineStroke);
        if (RetractRadiusSlider != null)
            RetractRadiusSlider.SetValueNoSignal(HomeRadius);
        if (MotionSpeedSlider != null)
            MotionSpeedSlider.SetValueNoSignal(MotionSpeedDegPerSecond);
    }

    private void ResetDemo()
    {
        ReadUiValues();
        ResetMotionDiagnostics();
        _phase = TransferPhase.Idle;
        _phaseTime = 0f;
        _idleDelay = AutoLoopDelay;
        _legIndex = 0;
        _activeArm = null;
        _pickPath = null;
        _placePath = null;
        _waferStation = StationId.Station1;
        _waferCarrier = ArmId.None;
        _running = AutoLoopButton == null || AutoLoopButton.ButtonPressed;

        UpdateStationGeometry();
        UpdateStationVisuals();
        ApplyWaitingHomes();
        RefreshWafer();
        RefreshUi();
        QueueRedraw();
    }

    #endregion

    #region 06 工位几何与可视化：三工位坐标、工站朝向、标签和等待位

    private void UpdateStationGeometry()
    {
        Vector2 arm1Base = _arm1.BaseOrigin.GlobalPosition;
        Vector2 arm2Base = _arm2.BaseOrigin.GlobalPosition;
        _stationTargets[(int)StationId.Station1] = arm1Base + Vector2.Left * OuterStationAxisDistance + Vector2.Down * _station1OffsetY;
        _stationTargets[(int)StationId.Station2] = (arm1Base + arm2Base) * 0.5f;
        _stationTargets[(int)StationId.Station3] = arm2Base + Vector2.Right * OuterStationAxisDistance + Vector2.Down * _station3OffsetY;
    }

    private void UpdateStationVisuals()
    {
        PlaceSideStationVisual(Station1Visual, StationId.Station1, Vector2.Left);
        PlaceCenterStationVisual();
        PlaceSideStationVisual(Station3Visual, StationId.Station3, Vector2.Right);

        PlaceStationLabel(Station1NameLabel, StationId.Station1, "Station 1");
        PlaceStationLabel(Station2NameLabel, StationId.Station2, "Station 2");
        PlaceStationLabel(Station3NameLabel, StationId.Station3, "Station 3");
    }

    private void PlaceSideStationVisual(Sprite2D visual, StationId station, Vector2 motionDir)
    {
        if (visual == null)
            return;

        float halfDepth = 70f;
        if (visual.Texture != null)
        {
            Vector2 size = visual.Texture.GetSize();
            float rotationOffset = Mathf.Abs(Mathf.PosMod(StationVisualRotationOffsetDeg, 180f));
            bool quarterTurn = Mathf.Abs(rotationOffset - 90f) < 0.01f;
            halfDepth = (quarterTurn ? size.Y * Mathf.Abs(visual.Scale.Y) : size.X * Mathf.Abs(visual.Scale.X)) * 0.5f;
        }

        visual.GlobalPosition = StationPosition(station) + motionDir * Mathf.Max(0f, halfDepth - StationMouthInset);
        visual.GlobalRotation = motionDir.Angle() + Mathf.DegToRad(StationVisualRotationOffsetDeg);
        visual.Modulate = new Color(1f, 0.77f, 0.35f, 0.64f);
    }

    private void PlaceCenterStationVisual()
    {
        if (Station2Visual == null)
            return;

        Station2Visual.GlobalPosition = StationPosition(StationId.Station2);
        Station2Visual.GlobalRotation = Mathf.Pi * 0.5f;
        Station2Visual.Modulate = new Color(0.55f, 0.88f, 1f, 0.58f);
    }

    private void PlaceStationLabel(Label label, StationId station, string text)
    {
        if (label == null)
            return;

        label.Text = text;
        label.GlobalPosition = StationPosition(station) + new Vector2(-42f, -92f);
    }

    private void ApplyWaitingHomes()
    {
        MotionPath arm1Home = BuildPath(_arm1, NextSourceForArm(ArmId.Arm1));
        MotionPath arm2Home = BuildPath(_arm2, NextSourceForArm(ArmId.Arm2));
        ApplyPose(_arm1, SamplePath(arm1Home, 0f), true);
        ApplyPose(_arm2, SamplePath(arm2Home, 0f), true);
    }

    #endregion

    #region 07 传输状态机：按路线执行取片、缩回、换位、放片与循环

    private StationId NextSourceForArm(ArmId arm)
    {
        for (int i = 0; i < _legs.Length; i++)
        {
            TransferLeg leg = _legs[(_legIndex + i) % _legs.Length];
            if (leg.Arm == arm)
                return leg.From;
        }

        return arm == ArmId.Arm1 ? StationId.Station1 : StationId.Station2;
    }

    private void StartNextTransfer()
    {
        if (_phase != TransferPhase.Idle)
            return;

        ResetMotionDiagnostics();
        TransferLeg leg = _legs[_legIndex];
        _activeArm = RigFor(leg.Arm);
        _pickPath = BuildPath(_activeArm, leg.From);
        _placePath = BuildPath(_activeArm, leg.To);
        _waferStation = leg.From;
        _waferCarrier = ArmId.None;
        _phase = TransferPhase.ExtendToPick;
        _phaseTime = 0f;

        ApplyPose(_activeArm, SamplePath(_pickPath, 0f), true);
        RefreshWafer();
        RefreshUi();
        QueueRedraw();
    }

    private void TickTransferPhase()
    {
        switch (_phase)
        {
            case TransferPhase.ExtendToPick:
                TickPath(_pickPath, forward: true, carrying: false, next: TransferPhase.PickDwell);
                break;

            case TransferPhase.PickDwell:
                ApplyPose(_activeArm, SamplePath(_pickPath, 1f));
                _waferCarrier = _activeArm.Id;
                if (_phaseTime >= DwellDuration)
                    SwitchPhase(TransferPhase.RetractFromPick);
                break;

            case TransferPhase.RetractFromPick:
                TickPath(_pickPath, forward: false, carrying: true, next: TransferPhase.PivotAtHome);
                break;

            case TransferPhase.PivotAtHome:
                TickHomePivot();
                break;

            case TransferPhase.ExtendToPlace:
                TickPath(_placePath, forward: true, carrying: true, next: TransferPhase.PlaceDwell);
                break;

            case TransferPhase.PlaceDwell:
                ApplyPose(_activeArm, SamplePath(_placePath, 1f));
                _waferStation = CurrentLeg().To;
                _waferCarrier = ArmId.None;
                if (_phaseTime >= DwellDuration)
                    SwitchPhase(TransferPhase.RetractFromPlace);
                break;

            case TransferPhase.RetractFromPlace:
                TickPath(_placePath, forward: false, carrying: false, next: TransferPhase.Idle);
                break;
        }
    }

    private void TickPath(MotionPath path, bool forward, bool carrying, TransferPhase next)
    {
        float t = Mathf.Clamp(_phaseTime / path.TotalDuration, 0f, 1f);
        float sampleT = forward ? t : 1f - t;
        ApplyPose(_activeArm, SamplePath(path, sampleT));
        _waferCarrier = carrying ? _activeArm.Id : ArmId.None;

        if (t >= 1f)
        {
            if (next == TransferPhase.Idle)
            {
                CompleteTransfer();
                return;
            }

            SwitchPhase(next);
        }
    }

    private void TickHomePivot()
    {
        float t = Ease(Mathf.Clamp(_phaseTime / ScaledDuration(HomePivotDuration), 0f, 1f));
        float j2 = Mathf.Lerp(_pickPath.HomeJ2, _placePath.HomeJ2, t);
        float j3 = Mathf.Lerp(_pickPath.HomeJ3, _placePath.HomeJ3, t);
        float j4 = Mathf.Lerp(_pickPath.HomeJ4, _placePath.HomeJ4, t);
        ApplyJoints(_activeArm, j2, j3, j4);
        _waferCarrier = _activeArm.Id;

        if (t >= 1f)
            SwitchPhase(TransferPhase.ExtendToPlace);
    }

    private void SwitchPhase(TransferPhase next)
    {
        _phase = next;
        _phaseTime = 0f;

        if (next == TransferPhase.ExtendToPlace)
            ApplyPose(_activeArm, SamplePath(_placePath, 0f), true);
    }

    private void CompleteTransfer()
    {
        _phase = TransferPhase.Idle;
        _phaseTime = 0f;
        _idleDelay = AutoLoopDelay;
        _legIndex = (_legIndex + 1) % _legs.Length;
        _activeArm = null;
        _pickPath = null;
        _placePath = null;
        _waferCarrier = ArmId.None;

        if (AutoLoopButton != null && !AutoLoopButton.ButtonPressed)
            _running = false;

        RefreshWafer();
        RefreshUi();
    }

    #endregion

    #region 08 运动诊断：关节速度告警、径向段摘要和诊断状态维护

    private void RunMotionDiagnostics(float dt)
    {
        if (!MotionDiagnosticsEnabled || dt <= 0.0001f || _activeArm == null ||
            !TryGetMotionDiagnosticContext(out MotionPath path, out float pathT, out SegmentKind segment, out StationId station, out string motionName))
        {
            ResetMotionDiagnostics();
            return;
        }

        RobotRig rig = _activeArm;
        if (!_diagReady)
        {
            BeginDiagnosticSegment(rig, segment, station, motionName);
            SeedDiagnosticAngles(rig);
            _diagReady = true;
            return;
        }

        float j2Speed = Mathf.Abs(rig.J2 - _diagLastJ2) * 180f / Mathf.Pi / dt;
        float j3Speed = Mathf.Abs(rig.J3 - _diagLastJ3) * 180f / Mathf.Pi / dt;
        float j4Speed = Mathf.Abs(rig.J4 - _diagLastJ4) * 180f / Mathf.Pi / dt;
        float speedLimit = Mathf.Max(0.001f, CurrentMotionSpeed());

        if (j2Speed > speedLimit || j3Speed > speedLimit || j4Speed > speedLimit)
        {
            GD.PushWarning(
                "[TransWaferJointSpeedWarning] joint speed exceeds limit. " +
                $"limit={speedLimit:F1}deg/s, arm={rig.Name}, phase={_phase}, motion={motionName}, " +
                $"segment={SegmentName(segment)}, station={StationName(station)}, pathT={pathT:F3}, dt={dt:F4}s, " +
                $"speeds(deg/s)=J2:{j2Speed:F1}, J3:{j3Speed:F1}, J4:{j4Speed:F1}, " +
                $"angles(deg)=J2:{ToDegrees(rig.J2):F1}, J3:{ToDegrees(rig.J3):F1}, J4:{ToDegrees(rig.J4):F1}, " +
                $"lastAngles(deg)=J2:{ToDegrees(_diagLastJ2):F1}, J3:{ToDegrees(_diagLastJ3):F1}, J4:{ToDegrees(_diagLastJ4):F1}, " +
                $"leg={CurrentLeg().Arm}:{StationName(CurrentLeg().From)}->{StationName(CurrentLeg().To)}, " +
                $"wafer={WaferName()}, target={FormatVector(path?.TargetGlobal ?? Vector2.Zero)}"
            );
        }

        bool segmentChanged =
            !_diagSegmentReady ||
            _diagArm != rig.Id ||
            _diagPhase != _phase ||
            _diagSegment != segment ||
            _diagStation != station ||
            _diagMotionName != motionName;

        if (segmentChanged)
        {
            EmitRadialDiagnosticSummary();
            BeginDiagnosticSegment(rig, segment, station, motionName);
        }

        _diagSegmentTime += dt;
        _diagPeakJ2Speed = Mathf.Max(_diagPeakJ2Speed, j2Speed);
        _diagPeakJ3Speed = Mathf.Max(_diagPeakJ3Speed, j3Speed);
        _diagPeakJ4Speed = Mathf.Max(_diagPeakJ4Speed, j4Speed);

        if (IsRadialDiagnosticSegment(segment))
        {
            float j2Travel = Mathf.Abs(ToDegrees(rig.J2 - _diagSegmentStartJ2));
            float j3Travel = Mathf.Abs(ToDegrees(rig.J3 - _diagSegmentStartJ3));
            float j4Travel = Mathf.Abs(ToDegrees(rig.J4 - _diagSegmentStartJ4));
            float travelLimit = Mathf.Max(0.001f, RadialElbowTravelWarnDeg);

            if (!_diagRadialTravelWarned && j3Travel > travelLimit)
            {
                _diagRadialTravelWarned = true;
                GD.PushWarning(
                    "[TransWaferRadialElbowTravelWarning] radial elbow travel exceeds limit. " +
                    $"limit={travelLimit:F1}deg, arm={rig.Name}, phase={_phase}, motion={motionName}, " +
                    $"segment={SegmentName(segment)}, station={StationName(station)}, pathT={pathT:F3}, " +
                    $"travel(deg)=J2:{j2Travel:F1}, J3:{j3Travel:F1}, J4:{j4Travel:F1}, " +
                    $"start(deg)=J2:{ToDegrees(_diagSegmentStartJ2):F1}, J3:{ToDegrees(_diagSegmentStartJ3):F1}, J4:{ToDegrees(_diagSegmentStartJ4):F1}, " +
                    $"current(deg)=J2:{ToDegrees(rig.J2):F1}, J3:{ToDegrees(rig.J3):F1}, J4:{ToDegrees(rig.J4):F1}, " +
                    $"target={FormatVector(path?.TargetGlobal ?? Vector2.Zero)}"
                );
            }
        }

        SeedDiagnosticAngles(rig);
    }

    private bool TryGetMotionDiagnosticContext(out MotionPath path, out float pathT, out SegmentKind segment, out StationId station, out string motionName)
    {
        path = null;
        pathT = 0f;
        segment = SegmentKind.Centered;
        station = CurrentLeg().From;
        motionName = string.Empty;

        switch (_phase)
        {
            case TransferPhase.ExtendToPick:
                path = _pickPath;
                if (path == null)
                    return false;
                pathT = Mathf.Clamp(_phaseTime / Mathf.Max(0.001f, path.TotalDuration), 0f, 1f);
                motionName = "pick-extend";
                break;

            case TransferPhase.PickDwell:
                path = _pickPath;
                if (path == null)
                    return false;
                pathT = 1f;
                motionName = "pick-dwell";
                break;

            case TransferPhase.RetractFromPick:
                path = _pickPath;
                if (path == null)
                    return false;
                pathT = 1f - Mathf.Clamp(_phaseTime / Mathf.Max(0.001f, path.TotalDuration), 0f, 1f);
                motionName = "pick-retract";
                break;

            case TransferPhase.PivotAtHome:
                station = CurrentLeg().To;
                motionName = "home-pivot";
                return true;

            case TransferPhase.ExtendToPlace:
                path = _placePath;
                if (path == null)
                    return false;
                pathT = Mathf.Clamp(_phaseTime / Mathf.Max(0.001f, path.TotalDuration), 0f, 1f);
                motionName = "place-extend";
                break;

            case TransferPhase.PlaceDwell:
                path = _placePath;
                if (path == null)
                    return false;
                pathT = 1f;
                motionName = "place-dwell";
                break;

            case TransferPhase.RetractFromPlace:
                path = _placePath;
                if (path == null)
                    return false;
                pathT = 1f - Mathf.Clamp(_phaseTime / Mathf.Max(0.001f, path.TotalDuration), 0f, 1f);
                motionName = "place-retract";
                break;

            default:
                return false;
        }

        if (path == null)
            return false;

        PoseSample sample = SamplePath(path, pathT);
        segment = sample.Kind;
        station = path.Station;
        return true;
    }

    private void BeginDiagnosticSegment(RobotRig rig, SegmentKind segment, StationId station, string motionName)
    {
        _diagSegmentReady = true;
        _diagRadialTravelWarned = false;
        _diagArm = rig.Id;
        _diagPhase = _phase;
        _diagSegment = segment;
        _diagStation = station;
        _diagMotionName = motionName;
        _diagSegmentStartJ2 = rig.J2;
        _diagSegmentStartJ3 = rig.J3;
        _diagSegmentStartJ4 = rig.J4;
        _diagSegmentTime = 0f;
        _diagPeakJ2Speed = 0f;
        _diagPeakJ3Speed = 0f;
        _diagPeakJ4Speed = 0f;
    }

    private void EmitRadialDiagnosticSummary()
    {
        if (!_diagSegmentReady || !IsRadialDiagnosticSegment(_diagSegment))
            return;

        float j2Travel = Mathf.Abs(ToDegrees(_diagLastJ2 - _diagSegmentStartJ2));
        float j3Travel = Mathf.Abs(ToDegrees(_diagLastJ3 - _diagSegmentStartJ3));
        float j4Travel = Mathf.Abs(ToDegrees(_diagLastJ4 - _diagSegmentStartJ4));
        GD.Print(
            "[TransWaferRadialSegmentSummary] " +
            $"arm={_diagArm}, phase={_diagPhase}, motion={_diagMotionName}, segment={SegmentName(_diagSegment)}, station={StationName(_diagStation)}, " +
            $"duration={_diagSegmentTime:F3}s, travel(deg)=J2:{j2Travel:F1}, J3:{j3Travel:F1}, J4:{j4Travel:F1}, " +
            $"peakSpeed(deg/s)=J2:{_diagPeakJ2Speed:F1}, J3:{_diagPeakJ3Speed:F1}, J4:{_diagPeakJ4Speed:F1}, " +
            $"start(deg)=J2:{ToDegrees(_diagSegmentStartJ2):F1}, J3:{ToDegrees(_diagSegmentStartJ3):F1}, J4:{ToDegrees(_diagSegmentStartJ4):F1}, " +
            $"end(deg)=J2:{ToDegrees(_diagLastJ2):F1}, J3:{ToDegrees(_diagLastJ3):F1}, J4:{ToDegrees(_diagLastJ4):F1}"
        );
    }

    private void ResetMotionDiagnostics()
    {
        EmitRadialDiagnosticSummary();
        _diagReady = false;
        _diagSegmentReady = false;
        _diagRadialTravelWarned = false;
        _diagArm = ArmId.None;
        _diagPhase = TransferPhase.Idle;
        _diagMotionName = string.Empty;
    }

    private void SeedDiagnosticAngles(RobotRig rig)
    {
        _diagLastJ2 = rig.J2;
        _diagLastJ3 = rig.J3;
        _diagLastJ4 = rig.J4;
    }

    private static bool IsRadialDiagnosticSegment(SegmentKind segment)
    {
        return segment is SegmentKind.Radial or SegmentKind.Centered;
    }

    #endregion

    #region 09 路径规划与工位辅助：径向/过渡/直排路径、工位朝向和机械臂选择

    private TransferLeg CurrentLeg()
    {
        return _legs[_legIndex];
    }

    private MotionPath BuildPath(RobotRig rig, StationId station)
    {
        MotionPath path = new()
        {
            Station = station,
            TargetGlobal = StationPosition(station),
            MotionDir = MotionDirection(rig.Id, station)
        };

        Vector2 basePos = rig.BaseOrigin.GlobalPosition;
        Vector2 targetOffset = path.TargetGlobal - basePos;
        path.IsCentered = IsCenteredStation(rig.Id, station);
        Vector2 radialDir = path.IsCentered ? path.MotionDir : SafeNormalize(targetOffset, path.MotionDir);
        Vector2 home = basePos + radialDir * HomeRadius;
        float radialAngle = radialDir.Angle();
        float inlineAngle = path.MotionDir.Angle();

        SelectBendPreferenceForHome(rig, home, AngleToVector(path.IsCentered ? inlineAngle : radialAngle), targetOffset, path.MotionDir);
        SolveIk(rig, home, AngleToVector(path.IsCentered ? inlineAngle : radialAngle), true, out float homeJ2, out float homeJ3, out float homeJ4);
        float homeToolAngle = homeJ2 + homeJ3 + homeJ4;
        path.HomeJ2 = homeJ2;
        path.HomeJ3 = homeJ3;
        path.HomeJ4 = homeJ4;

        if (path.IsCentered)
        {
            float targetRadius = (path.TargetGlobal - basePos).Length();
            float s = FindRadialExtensionParameter(rig, homeJ2, homeJ3, homeJ4, radialDir, targetRadius, basePos, ScaledDuration(CenteredDuration));
            float radialEndJ2 = homeJ2 + s;
            float radialEndJ3 = homeJ3 - 2f * s;
            float radialEndJ4 = homeJ4 + s;
            path.RadialEndGlobal = ComputeEndEffectorPosition(rig, radialEndJ2, radialEndJ3, radialEndJ4, basePos);
            path.InlineStartGlobal = path.RadialEndGlobal;
            path.Segments.Add(new PathSegment(
                home,
                path.RadialEndGlobal,
                homeToolAngle,
                homeToolAngle,
                ScaledDuration(CenteredDuration),
                SegmentKind.Centered,
                homeJ2,
                homeJ3,
                homeJ4,
                radialEndJ2,
                radialEndJ3,
                radialEndJ4));
        }
        else
        {
            path.InlineStartGlobal = path.TargetGlobal - path.MotionDir * _inlineStroke;
            Vector2 inlineStartOffset = path.InlineStartGlobal - basePos;
            float inlineStartRadius = inlineStartOffset.Length();
            float inlineStartProjection = inlineStartOffset.Dot(radialDir);
            float radialUpper = Mathf.Max(HomeRadius + 35f, inlineStartRadius - 8f);
            float targetRadialRadius = Mathf.Clamp(inlineStartProjection, HomeRadius + 35f, radialUpper);
            float s = FindRadialExtensionParameter(rig, homeJ2, homeJ3, homeJ4, radialDir, targetRadialRadius, basePos, ScaledDuration(RadialDuration));
            float radialEndJ2 = homeJ2 + s;
            float radialEndJ3 = homeJ3 - 2f * s;
            float radialEndJ4 = homeJ4 + s;
            path.RadialEndGlobal = ComputeEndEffectorPosition(rig, radialEndJ2, radialEndJ3, radialEndJ4, basePos);

            path.Segments.Add(new PathSegment(
                home,
                path.RadialEndGlobal,
                homeToolAngle,
                homeToolAngle,
                ScaledDuration(RadialDuration),
                SegmentKind.Radial,
                homeJ2,
                homeJ3,
                homeJ4,
                radialEndJ2,
                radialEndJ3,
                radialEndJ4));
            path.Segments.Add(new PathSegment(path.RadialEndGlobal, path.InlineStartGlobal, homeToolAngle, inlineAngle, ScaledDuration(TransitionDuration), SegmentKind.Transition));
            path.Segments.Add(new PathSegment(path.InlineStartGlobal, path.TargetGlobal, inlineAngle, inlineAngle, ScaledDuration(InlineDuration), SegmentKind.Inline));
        }

        path.TotalDuration = 0f;
        foreach (PathSegment segment in path.Segments)
            path.TotalDuration += segment.Duration;

        return path;
    }

    private bool IsCenteredStation(ArmId arm, StationId station)
    {
        if (station == StationId.Station2)
            return true;

        Vector2 basePos = RigFor(arm).BaseOrigin.GlobalPosition;
        Vector2 toStation = StationPosition(station) - basePos;
        Vector2 motionDir = MotionDirection(arm, station);
        float lateral = Cross(motionDir, toStation);
        return Mathf.Abs(lateral) <= CenterLineTolerance;
    }

    private Vector2 MotionDirection(ArmId arm, StationId station)
    {
        if (station == StationId.Station1)
            return Vector2.Left;
        if (station == StationId.Station3)
            return Vector2.Right;

        return arm == ArmId.Arm1 ? Vector2.Right : Vector2.Left;
    }

    private Vector2 StationPosition(StationId station)
    {
        return _stationTargets[(int)station];
    }

    private RobotRig RigFor(ArmId arm)
    {
        return arm == ArmId.Arm1 ? _arm1 : _arm2;
    }

    #endregion

    #region 10 路径采样与执行：末端轨迹采样、IK 应用与关节角写回

    private PoseSample SamplePath(MotionPath path, float normalizedT)
    {
        if (path.Segments.Count == 0)
            return new PoseSample(path.TargetGlobal, 0f, SegmentKind.Centered);

        float time = Mathf.Clamp(normalizedT, 0f, 1f) * path.TotalDuration;
        foreach (PathSegment segment in path.Segments)
        {
            if (time <= segment.Duration)
            {
                float t = Ease(time / segment.Duration);
                Vector2 position = segment.A.Lerp(segment.B, t);
                float angle = Mathf.LerpAngle(segment.AngleA, segment.AngleB, t);

                if (segment.HasJointPose)
                {
                    return new PoseSample(
                        position,
                        angle,
                        segment.Kind,
                        Mathf.Lerp(segment.J2A, segment.J2B, t),
                        Mathf.Lerp(segment.J3A, segment.J3B, t),
                        Mathf.Lerp(segment.J4A, segment.J4B, t));
                }

                return new PoseSample(position, angle, segment.Kind);
            }

            time -= segment.Duration;
        }

        PathSegment last = path.Segments[^1];
        return new PoseSample(last.B, last.AngleB, last.Kind);
    }

    private void ApplyPose(RobotRig rig, PoseSample pose, bool resetIkBranch = false)
    {
        if (pose.HasJointPose)
        {
            ApplyJoints(rig, pose.J2, pose.J3, pose.J4);
            return;
        }

        SolveIk(rig, pose.Position, AngleToVector(pose.Angle), resetIkBranch, out float j2, out float j3, out float j4);
        ApplyJoints(rig, j2, j3, j4);
    }

    private void ApplyJoints(RobotRig rig, float j2, float j3, float j4)
    {
        rig.J2 = j2;
        rig.J3 = j3;
        rig.J4 = j4;
        rig.Joint2.Rotation = j2;
        rig.Joint3.Rotation = j3;
        rig.Joint4.Rotation = j4;
    }

    #endregion

    #region 11 运动学求解：连续 IK、折叠方向选择与径向伸缩约束

    private void SolveIk(RobotRig rig, Vector2 targetGlobal, Vector2 toolDir, bool resetIkBranch, out float theta1, out float theta2, out float theta3)
    {
        Vector2 basePos = rig.Joint2.GlobalPosition;
        float toolAngle = toolDir.Angle();
        Vector2 wrist = targetGlobal - Rotate(ToolLocalOffset(rig), toolAngle);
        Vector2 toWrist = wrist - basePos;
        float dist = toWrist.Length();
        float maxReach = Link1Length + Link2Length - 0.5f;
        float minReach = Mathf.Abs(Link1Length - Link2Length) + 0.5f;

        if (dist > maxReach)
        {
            toWrist = toWrist.Normalized() * maxReach;
            dist = maxReach;
        }
        else if (dist < minReach)
        {
            toWrist = SafeNormalize(toWrist, toolDir) * minReach;
            dist = minReach;
        }

        float cosBend = (dist * dist - Link1Length * Link1Length - Link2Length * Link2Length) /
                        (2f * Link1Length * Link2Length);
        float bendAbs = Mathf.Acos(Mathf.Clamp(cosBend, -1f, 1f));

        if (resetIkBranch)
        {
            ComputeIkCandidate(bendAbs * rig.PreferredBendSign, toWrist, toolAngle, out theta1, out theta2, out theta3);
            return;
        }

        SolveContinuousIk(rig, bendAbs, toWrist, toolAngle, out theta1, out theta2, out theta3);
    }

    private void SolveContinuousIk(RobotRig rig, float bendAbs, Vector2 toWrist, float toolAngle, out float theta1, out float theta2, out float theta3)
    {
        float bestScore = float.PositiveInfinity;
        float bestTheta1 = rig.J2;
        float bestTheta2 = rig.J3;
        float bestTheta3 = rig.J4;
        float twoPi = Mathf.Pi * 2f;

        for (int sign = -1; sign <= 1; sign += 2)
        {
            for (int turn = -2; turn <= 2; turn++)
            {
                float bend = sign * bendAbs + turn * twoPi;
                ComputeIkCandidateRaw(bend, toWrist, toolAngle, out float theta1Candidate, out float theta2Candidate, out float theta3Candidate);
                theta1Candidate = UnwrapNear(rig.J2, theta1Candidate);
                theta2Candidate = UnwrapNear(rig.J3, theta2Candidate);
                theta3Candidate = UnwrapNear(rig.J4, toolAngle - theta1Candidate - theta2Candidate);

                float score =
                    Mathf.Abs(theta1Candidate - rig.J2) +
                    Mathf.Abs(theta2Candidate - rig.J3) +
                    Mathf.Abs(theta3Candidate - rig.J4);

                if (PhysicalBendSign(bend) != rig.PreferredBendSign)
                    score += 0.01f;

                if (score < bestScore)
                {
                    bestScore = score;
                    bestTheta1 = theta1Candidate;
                    bestTheta2 = theta2Candidate;
                    bestTheta3 = theta3Candidate;
                }
            }
        }

        theta1 = bestTheta1;
        theta2 = bestTheta2;
        theta3 = bestTheta3;
    }

    private void SelectBendPreferenceForHome(RobotRig rig, Vector2 home, Vector2 toolDir, Vector2 targetOffset, Vector2 motionDir)
    {
        float sideOfApproach = Cross(motionDir, SafeNormalize(targetOffset, motionDir));
        int fallbackSign = Mathf.Abs(sideOfApproach) > 0.001f ? (sideOfApproach >= 0f ? 1 : -1) : rig.PreferredBendSign;
        int currentFoldSign = Mathf.Abs(rig.J3) > 0.05f ? (Mathf.Sin(rig.J3) >= 0f ? 1 : -1) : 0;
        float toolAngle = toolDir.Angle();
        Vector2 basePos = rig.Joint2.GlobalPosition;
        Vector2 wrist = home - Rotate(ToolLocalOffset(rig), toolAngle);
        Vector2 toWrist = wrist - basePos;
        float dist = toWrist.Length();
        float maxReach = Link1Length + Link2Length - 0.5f;
        float minReach = Mathf.Abs(Link1Length - Link2Length) + 0.5f;

        if (dist > maxReach)
        {
            toWrist = toWrist.Normalized() * maxReach;
            dist = maxReach;
        }
        else if (dist < minReach)
        {
            toWrist = SafeNormalize(toWrist, toolDir) * minReach;
            dist = minReach;
        }

        float cosBend = (dist * dist - Link1Length * Link1Length - Link2Length * Link2Length) /
                        (2f * Link1Length * Link2Length);
        float bendAbs = Mathf.Acos(Mathf.Clamp(cosBend, -1f, 1f));
        float positiveScore = HomeBendScore(rig, 1, bendAbs, toWrist, toolAngle, currentFoldSign, fallbackSign);
        float negativeScore = HomeBendScore(rig, -1, bendAbs, toWrist, toolAngle, currentFoldSign, fallbackSign);
        rig.PreferredBendSign = positiveScore <= negativeScore ? 1 : -1;
    }

    private float HomeBendScore(RobotRig rig, int sign, float bendAbs, Vector2 toWrist, float toolAngle, int currentFoldSign, int fallbackSign)
    {
        ComputeIkCandidate(bendAbs * sign, toWrist, toolAngle, out float theta1, out float theta2, out float theta3);
        float score =
            Mathf.Abs(AngleDelta(rig.J2, theta1)) +
            Mathf.Abs(AngleDelta(rig.J3, theta2)) +
            Mathf.Abs(AngleDelta(rig.J4, theta3));

        if (currentFoldSign != 0 && sign != currentFoldSign)
            score += 1000f;
        else if (currentFoldSign == 0 && sign != fallbackSign)
            score += 25f;

        return score;
    }

    private void ComputeIkCandidate(float bend, Vector2 toWrist, float toolAngle, out float theta1, out float theta2, out float theta3)
    {
        float alpha = toWrist.Angle();
        float beta = Mathf.Atan2(Link2Length * Mathf.Sin(bend), Link1Length + Link2Length * Mathf.Cos(bend));
        theta1 = WrapAngle(alpha - beta);
        theta2 = WrapAngle(bend);
        theta3 = WrapAngle(toolAngle - theta1 - theta2);
    }

    private void ComputeIkCandidateRaw(float bend, Vector2 toWrist, float toolAngle, out float theta1, out float theta2, out float theta3)
    {
        float alpha = toWrist.Angle();
        float beta = Mathf.Atan2(Link2Length * Mathf.Sin(bend), Link1Length + Link2Length * Mathf.Cos(bend));
        theta1 = alpha - beta;
        theta2 = bend;
        theta3 = toolAngle - theta1 - theta2;
    }

    private float FindRadialExtensionParameter(
        RobotRig rig,
        float homeJ2,
        float homeJ3,
        float homeJ4,
        Vector2 radialDir,
        float targetRadius,
        Vector2 basePos,
        float segmentDuration)
    {
        float bestS = 0f;
        float bestScore = float.MaxValue;
        float maxAbsS = MaxRadialParameterForDuration(segmentDuration);
        const int samples = 240;

        // Search both opening directions inside a speed-limited window. The old positive-only
        // search could choose the geometrically equivalent but physically absurd full-turn path.
        for (int i = 0; i <= samples; i++)
        {
            float ratio = (float)i / samples;
            float s = Mathf.Lerp(-maxAbsS, maxAbsS, ratio);
            float j2 = homeJ2 + s;
            float j3 = homeJ3 - 2f * s;
            float j4 = homeJ4 + s;
            Vector2 eePos = ComputeEndEffectorPosition(rig, j2, j3, j4, basePos);
            float radialDist = (eePos - basePos).Dot(radialDir);
            float diff = Mathf.Abs(radialDist - targetRadius);
            float score = diff + Mathf.Abs(s) * 0.05f;

            if (score < bestScore)
            {
                bestScore = score;
                bestS = s;
            }
        }

        return bestS;
    }

    private float CurrentMotionSpeed()
    {
        return Mathf.Clamp(MotionSpeedDegPerSecond, 15f, 90f);
    }

    private float ScaledDuration(float baseDuration)
    {
        return Mathf.Max(0.001f, baseDuration * (90f / CurrentMotionSpeed()));
    }

    private float MaxRadialParameterForDuration(float segmentDuration)
    {
        // Joint3 travels 2 * |s|. Smoothstep peaks at 1.5x average speed, so this caps
        // the planned radial path near the configured speed limit before animation starts.
        float speedLimit = Mathf.Max(15f, CurrentMotionSpeed());
        float maxJoint3TravelDeg = speedLimit * Mathf.Max(0.001f, segmentDuration) / 1.5f;
        float maxSdeg = maxJoint3TravelDeg * 0.5f;
        return Mathf.DegToRad(Mathf.Clamp(maxSdeg, 12f, 85f));
    }

    private Vector2 ComputeEndEffectorPosition(RobotRig rig, float j2, float j3, float j4, Vector2 basePos)
    {
        float toolAngle = j2 + j3 + j4;
        Vector2 joint3Pos = basePos + AngleToVector(j2) * Link1Length;
        Vector2 joint4Pos = joint3Pos + AngleToVector(j2 + j3) * Link2Length;
        return joint4Pos + Rotate(ToolLocalOffset(rig), toolAngle);
    }

    #endregion

    #region 12 晶圆跟随、UI 文案与轨迹绘制

    private Vector2 ToolLocalOffset(RobotRig rig)
    {
        if (rig.EndEffector != null && rig.EndEffector.Position.LengthSquared() > 0.001f)
            return rig.EndEffector.Position + PickupLocalOffset;

        return Vector2.Right * ToolLength;
    }

    private Vector2 PickupGlobalPosition(RobotRig rig)
    {
        return rig.EndEffector.GlobalPosition + Rotate(PickupLocalOffset, rig.EndEffector.GlobalRotation);
    }

    private void RefreshWafer()
    {
        if (Wafer == null)
            return;

        if (_waferCarrier == ArmId.Arm1)
        {
            Wafer.GlobalPosition = PickupGlobalPosition(_arm1);
            Wafer.Rotation = _arm1.EndEffector.GlobalRotation;
            return;
        }

        if (_waferCarrier == ArmId.Arm2)
        {
            Wafer.GlobalPosition = PickupGlobalPosition(_arm2);
            Wafer.Rotation = _arm2.EndEffector.GlobalRotation;
            return;
        }

        Wafer.GlobalPosition = StationPosition(_waferStation);
        Wafer.Rotation = 0f;
    }

    private void RefreshUi()
    {
        if (PhaseLabel != null)
            PhaseLabel.Text = $"Phase: {PhaseName(_phase)} | wafer: {WaferName()}";
        if (RouteLabel != null)
        {
            TransferLeg leg = _legs[_legIndex];
            RouteLabel.Text = $"Next route: {leg.Arm}  {StationName(leg.From)} -> {StationName(leg.To)}";
        }
        if (Station1OffsetLabel != null)
            Station1OffsetLabel.Text = $"Left station Offset of Axis: {_station1OffsetY:F0}";
        if (Station3OffsetLabel != null)
            Station3OffsetLabel.Text = $"Right station Offset of Axis: {_station3OffsetY:F0}";
        if (InlineStrokeLabel != null)
            InlineStrokeLabel.Text = $"Inline stroke: {_inlineStroke:F0}";
        if (RetractRadiusLabel != null)
            RetractRadiusLabel.Text = $"Retract radius: {HomeRadius:F0}";
        if (MotionSpeedLabel != null)
            MotionSpeedLabel.Text = $"Motion speed: {CurrentMotionSpeed():F0} deg/s";
        if (RunButton != null)
            RunButton.Text = _phase == TransferPhase.Idle ? "Run next" : (_running ? "Pause" : "Resume");
    }

    private string WaferName()
    {
        return _waferCarrier switch
        {
            ArmId.Arm1 => "on Arm1",
            ArmId.Arm2 => "on Arm2",
            _ => StationName(_waferStation)
        };
    }

    private void DrawStationGuides()
    {
        DrawLine(_arm1.BaseOrigin.GlobalPosition + Vector2.Left * 360f, _arm2.BaseOrigin.GlobalPosition + Vector2.Right * 360f, new Color(0.78f, 0.88f, 0.9f, 0.28f), 2f);
        DrawLine(_arm1.BaseOrigin.GlobalPosition + Vector2.Up * 170f, _arm1.BaseOrigin.GlobalPosition + Vector2.Down * 170f, new Color(0.78f, 0.88f, 0.9f, 0.18f), 1.5f);
        DrawLine(_arm2.BaseOrigin.GlobalPosition + Vector2.Up * 170f, _arm2.BaseOrigin.GlobalPosition + Vector2.Down * 170f, new Color(0.78f, 0.88f, 0.9f, 0.18f), 1.5f);

        for (int i = 0; i < _stationTargets.Length; i++)
        {
            Vector2 p = _stationTargets[i];
            DrawCircle(p, 7f, new Color(1f, 0.72f, 0.2f, 0.95f));
            DrawLine(p + Vector2.Left * 18f, p + Vector2.Right * 18f, new Color(1f, 0.72f, 0.2f, 0.8f), 2f);
            DrawLine(p + Vector2.Up * 18f, p + Vector2.Down * 18f, new Color(1f, 0.72f, 0.2f, 0.8f), 2f);
        }
    }

    private void DrawPreviewPath(RobotRig rig, StationId station, Color color)
    {
        if (rig == null)
            return;

        int savedBendSign = rig.PreferredBendSign;
        MotionPath path = BuildPath(rig, station);
        rig.PreferredBendSign = savedBendSign;
        DrawPath(path, 2f, color);
    }

    private void DrawPath(MotionPath path, float width, Color fallbackColor)
    {
        foreach (PathSegment segment in path.Segments)
        {
            Color color = fallbackColor;
            if (fallbackColor.A > 0.6f)
                color = SegmentColor(segment.Kind);

            DrawLine(segment.A, segment.B, color, width);
            DrawCircle(segment.B, width + 2f, color);
        }
    }

    #endregion

    #region 13 通用工具：颜色、名称、向量、角度与格式化函数

    private static Color SegmentColor(SegmentKind kind)
    {
        return kind switch
        {
            SegmentKind.Radial => new Color(0.22f, 0.9f, 0.55f, 0.88f),
            SegmentKind.Transition => new Color(1f, 0.78f, 0.18f, 0.9f),
            SegmentKind.Inline => new Color(0.3f, 0.7f, 1f, 0.9f),
            _ => new Color(0.25f, 0.85f, 1f, 0.9f)
        };
    }

    private static string SegmentName(SegmentKind kind)
    {
        return kind switch
        {
            SegmentKind.Radial => "Radial",
            SegmentKind.Transition => "Transition",
            SegmentKind.Inline => "Inline",
            _ => "Centered"
        };
    }

    private static string PhaseName(TransferPhase phase)
    {
        return phase switch
        {
            TransferPhase.ExtendToPick => "extend to pick",
            TransferPhase.PickDwell => "pick wafer",
            TransferPhase.RetractFromPick => "retract with wafer",
            TransferPhase.PivotAtHome => "home pivot",
            TransferPhase.ExtendToPlace => "extend to place",
            TransferPhase.PlaceDwell => "place wafer",
            TransferPhase.RetractFromPlace => "return home",
            _ => "idle"
        };
    }

    private static string StationName(StationId station)
    {
        return station switch
        {
            StationId.Station1 => "Station1",
            StationId.Station2 => "Station2",
            StationId.Station3 => "Station3",
            _ => "Station"
        };
    }

    private static Vector2 AngleToVector(float angle)
    {
        return new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
    }

    private static float ToDegrees(float radians)
    {
        return radians * 180f / Mathf.Pi;
    }

    private static string FormatVector(Vector2 v)
    {
        return $"({v.X:F1}, {v.Y:F1})";
    }

    private static Vector2 Rotate(Vector2 v, float angle)
    {
        float cos = Mathf.Cos(angle);
        float sin = Mathf.Sin(angle);
        return new Vector2(v.X * cos - v.Y * sin, v.X * sin + v.Y * cos);
    }

    private static float Cross(Vector2 a, Vector2 b)
    {
        return a.X * b.Y - a.Y * b.X;
    }

    private static Vector2 SafeNormalize(Vector2 v, Vector2 fallback)
    {
        return v.LengthSquared() < 0.000001f ? fallback.Normalized() : v.Normalized();
    }

    private static float Ease(float t)
    {
        t = Mathf.Clamp(t, 0f, 1f);
        return t * t * (3f - 2f * t);
    }

    private static float WrapAngle(float angle)
    {
        while (angle <= -Mathf.Pi) angle += Mathf.Tau;
        while (angle > Mathf.Pi) angle -= Mathf.Tau;
        return angle;
    }

    private static float UnwrapNear(float reference, float angle)
    {
        return reference + AngleDelta(reference, angle);
    }

    private static float AngleDelta(float from, float to)
    {
        return WrapAngle(to - from);
    }

    private static int PhysicalBendSign(float bend)
    {
        float sine = Mathf.Sin(bend);
        if (Mathf.Abs(sine) > 0.0001f)
            return sine >= 0f ? 1 : -1;

        return bend >= 0f ? 1 : -1;
    }

    #endregion
}
