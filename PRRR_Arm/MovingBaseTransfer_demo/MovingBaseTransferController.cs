using Godot;
using System.Collections.Generic;

public partial class MovingBaseTransferController : Node2D
{
    #region 01 导出参数：场景节点、工位几何、运动时序与 UI 绑定

    [ExportGroup("Arm 1")]
    [Export] public Node2D Arm1BaseOrigin;
    [Export] public Node2D Arm1Joint2;
    [Export] public Node2D Arm1Joint3;
    [Export] public Node2D Arm1Joint4;
    [Export] public Node2D Arm1EndEffector;

    [ExportGroup("Arm 2 Moving Base")]
    [Export] public Node2D Arm2BaseMover;
    [Export] public Node2D Arm2BaseOrigin;
    [Export] public Node2D Arm2Joint2;
    [Export] public Node2D Arm2Joint3;
    [Export] public Node2D Arm2Joint4;
    [Export] public Node2D Arm2EndEffector;

    [ExportGroup("Stations")]
    [Export] public Sprite2D Station1Visual;
    [Export] public Sprite2D Station2Visual;
    [Export] public Sprite2D Station3Visual;
    [Export] public Sprite2D Station4Visual;
    [Export] public Label Station1NameLabel;
    [Export] public Label Station2NameLabel;
    [Export] public Label Station3NameLabel;
    [Export] public Label Station4NameLabel;
    [Export] public Sprite2D Wafer;

    [ExportGroup("Geometry")]
    [Export] public float Link1Length = 101f;
    [Export] public float Link2Length = 101f;
    [Export] public float ToolLength = 132f;
    [Export] public float HomeRadius = 130f;
    [Export] public float Station1AxisDistance = 320f;
    [Export] public float RightStationAxisDistance = 320f;
    [Export] public float Station3YOffset = -80f;
    [Export] public float Station4YOffset = 80f;
    [Export] public float CenterLineTolerance = 8f;
    [Export] public float StationMouthInset = 32f;
    [Export] public float StationVisualRotationOffsetDeg = 90f;
    [Export] public Vector2 PickupLocalOffset = new(41f, 0f);

    [ExportGroup("Motion")]
    [Export] public float PlannedJointSpeedLimitDegPerSecond = 90f;
    [Export] public float Arm1RadialDuration = 1.05f;
    [Export] public float Arm1TransitionDuration = 1.0f;
    [Export] public float Arm1InlineDuration = 1.35f;
    [Export] public float Arm2RadialDuration = 1.6f;
    [Export] public float HomeTransferDuration = 2.8f;
    [Export] public float DwellDuration = 0.28f;
    [Export] public float AutoLoopDelay = 0.25f;
    [Export] public float MotionSpeedDegPerSecond = 90f;

    [ExportGroup("Diagnostics")]
    [Export] public bool Arm1StationAxisDiagnosticsEnabled = true;
    [Export] public float AxisDiagnosticTolerance = 0.2f;

    [ExportGroup("UI")]
    [Export] public HSlider Station1OffsetSlider;
    [Export] public HSlider MotionSpeedSlider;
    [Export] public Label PhaseLabel;
    [Export] public Label RouteLabel;
    [Export] public Label Station1OffsetLabel;
    [Export] public Label MotionSpeedLabel;
    [Export] public Button RunButton;
    [Export] public Button CenterStation1Button;
    [Export] public Button PresetButton;
    [Export] public Button ResetButton;
    [Export] public CheckButton AutoLoopButton;

    #endregion

    #region 02 类型定义：机械臂编号、工位编号、路径段与运行阶段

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
        Station3,
        Station4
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
        HomeTransfer,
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
        public readonly Vector2 BaseGlobal;
        public readonly float Angle;
        public readonly SegmentKind Kind;
        public readonly bool HasJointPose;
        public readonly float J2;
        public readonly float J3;
        public readonly float J4;

        public PoseSample(Vector2 position, Vector2 baseGlobal, float angle, SegmentKind kind)
        {
            Position = position;
            BaseGlobal = baseGlobal;
            Angle = angle;
            Kind = kind;
            HasJointPose = false;
            J2 = 0f;
            J3 = 0f;
            J4 = 0f;
        }

        public PoseSample(Vector2 position, Vector2 baseGlobal, float angle, SegmentKind kind, float j2, float j3, float j4)
        {
            Position = position;
            BaseGlobal = baseGlobal;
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
        public readonly Node2D BaseMover;
        public readonly Node2D BaseOrigin;
        public readonly Node2D Joint2;
        public readonly Node2D Joint3;
        public readonly Node2D Joint4;
        public readonly Node2D EndEffector;
        public float J2;
        public float J3;
        public float J4;
        public int PreferredBendSign = 1;

        public RobotRig(
            ArmId id,
            string name,
            Node2D baseMover,
            Node2D baseOrigin,
            Node2D joint2,
            Node2D joint3,
            Node2D joint4,
            Node2D endEffector)
        {
            Id = id;
            Name = name;
            BaseMover = baseMover;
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
        public Vector2 BaseGlobal;
        public Vector2 InlineStartGlobal;
        public Vector2 RadialEndGlobal;
        public Vector2 MotionDir;
        public bool MovesBase;
        public float TotalDuration = 0.001f;
        public float HomeJ2;
        public float HomeJ3;
        public float HomeJ4;
    }

    #endregion

    #region 03 运行状态字段：循环路线、工位缓存、机械臂状态与晶圆归属

    private readonly TransferLeg[] _legs =
    {
        new(ArmId.Arm1, StationId.Station1, StationId.Station2),
        new(ArmId.Arm2, StationId.Station2, StationId.Station3),
        new(ArmId.Arm2, StationId.Station3, StationId.Station2),
        new(ArmId.Arm2, StationId.Station2, StationId.Station4),
        new(ArmId.Arm2, StationId.Station4, StationId.Station2),
        new(ArmId.Arm1, StationId.Station2, StationId.Station1),
    };

    private readonly Vector2[] _stationTargets = new Vector2[4];
    private readonly float[] _station1OffsetPresets = { -70f, 0f, 70f, -105f };
    private RobotRig _arm1;
    private RobotRig _arm2;
    private RobotRig _activeArm;
    private MotionPath _pickPath;
    private MotionPath _placePath;
    private TransferPhase _phase = TransferPhase.Idle;
    private StationId _waferStation = StationId.Station1;
    private ArmId _waferCarrier = ArmId.None;
    private Vector2 _arm2NominalBaseGlobal;
    private int _legIndex;
    private int _presetIndex;
    private float _phaseTime;
    private float _idleDelay;
    private float _station1OffsetY = -70f;
    private float _arm1InlineStroke = 115f;
    private bool _running = true;
    private bool _axisDiagReady;
    private bool _axisDiagRadialWarned;
    private bool _axisDiagInlineWarned;
    private TransferPhase _axisDiagPhase = TransferPhase.Idle;
    private SegmentKind _axisDiagSegment = SegmentKind.Centered;
    private StationId _axisDiagStation = StationId.Station1;
    private Vector2 _axisDiagLastPickup;
    private Vector2 _axisDiagLastWafer;

    #endregion

    #region 04 Godot 生命周期：初始化、逐帧推进与绘制入口

    public override void _Ready()
    {
        _arm1 = new RobotRig(ArmId.Arm1, "Arm1", null, Arm1BaseOrigin, Arm1Joint2, Arm1Joint3, Arm1Joint4, Arm1EndEffector);
        _arm2 = new RobotRig(ArmId.Arm2, "Arm2", Arm2BaseMover, Arm2BaseOrigin, Arm2Joint2, Arm2Joint3, Arm2Joint4, Arm2EndEffector);

        if (!ValidateRig(_arm1) || !ValidateRig(_arm2) || Wafer == null)
        {
            GD.PrintErr("MovingBaseTransferController: scene node paths are not assigned.");
            SetProcess(false);
            return;
        }

        _arm2NominalBaseGlobal = _arm2.BaseOrigin.GlobalPosition;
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
        DrawPreviewPath(_arm2, StationId.Station4, new Color(0.42f, 0.42f, 0.42f, 0.5f));

        if (_pickPath != null)
            DrawPath(_pickPath, 4f, new Color(0.25f, 0.95f, 0.55f, 0.9f));
        if (_placePath != null)
            DrawPath(_placePath, 4f, new Color(0.3f, 0.72f, 1f, 0.9f));
    }

    #endregion

    #region 05 节点校验与 UI 控制：按钮、滑条、预设和复位入口

    private bool ValidateRig(RobotRig rig)
    {
        return rig.BaseOrigin != null && rig.Joint2 != null && rig.Joint3 != null &&
               rig.Joint4 != null && rig.EndEffector != null &&
               (rig.Id != ArmId.Arm2 || rig.BaseMover != null);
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
            Station1OffsetSlider.ValueChanged += _ => OnStationControlChanged();
        if (MotionSpeedSlider != null)
            MotionSpeedSlider.ValueChanged += _ => OnStationControlChanged();
        if (RunButton != null)
            RunButton.Pressed += OnRunPressed;
        if (CenterStation1Button != null)
            CenterStation1Button.Pressed += OnCenterStation1Pressed;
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

    private void OnCenterStation1Pressed()
    {
        _station1OffsetY = 0f;
        SyncUiValues();
        OnStationControlChanged();
    }

    private void OnPresetPressed()
    {
        _presetIndex = (_presetIndex + 1) % _station1OffsetPresets.Length;
        _station1OffsetY = _station1OffsetPresets[_presetIndex];
        SyncUiValues();
        OnStationControlChanged();
    }

    private void ReadUiValues()
    {
        if (Station1OffsetSlider != null)
            _station1OffsetY = (float)Station1OffsetSlider.Value;
        if (MotionSpeedSlider != null)
            MotionSpeedDegPerSecond = (float)MotionSpeedSlider.Value;

        _station1OffsetY = Mathf.Clamp(_station1OffsetY, -110f, 110f);
        MotionSpeedDegPerSecond = Mathf.Clamp(MotionSpeedDegPerSecond, 15f, 90f);
    }

    private void SyncUiValues()
    {
        if (Station1OffsetSlider != null)
            Station1OffsetSlider.SetValueNoSignal(_station1OffsetY);
        if (MotionSpeedSlider != null)
            MotionSpeedSlider.SetValueNoSignal(MotionSpeedDegPerSecond);
    }

    private void ResetDemo()
    {
        ReadUiValues();
        ResetArm1AxisDiagnostics();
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

        if (_arm2.BaseMover != null)
            _arm2.BaseMover.GlobalPosition = new Vector2(_arm2.BaseMover.GlobalPosition.X, _arm2NominalBaseGlobal.Y);

        UpdateStationGeometry();
        UpdateStationVisuals();
        ApplyWaitingHomes();
        RefreshWafer();
        RefreshUi();
        QueueRedraw();
    }

    #endregion

    #region 06 工位几何与场景可视化：固定工位、移动基座目标和工站图像摆放

    private void UpdateStationGeometry()
    {
        Vector2 arm1Base = _arm1.BaseOrigin.GlobalPosition;
        _stationTargets[(int)StationId.Station1] = arm1Base + Vector2.Left * Station1AxisDistance + Vector2.Down * _station1OffsetY;
        _stationTargets[(int)StationId.Station2] = (arm1Base + _arm2NominalBaseGlobal) * 0.5f;
        _stationTargets[(int)StationId.Station3] = _arm2NominalBaseGlobal + Vector2.Right * RightStationAxisDistance + Vector2.Down * Station3YOffset;
        _stationTargets[(int)StationId.Station4] = _arm2NominalBaseGlobal + Vector2.Right * RightStationAxisDistance + Vector2.Down * Station4YOffset;
    }

    private void UpdateStationVisuals()
    {
        PlaceSideStationVisual(Station1Visual, StationId.Station1, Vector2.Left);
        PlaceCenterStationVisual(Station2Visual, StationId.Station2);
        PlaceSideStationVisual(Station3Visual, StationId.Station3, Vector2.Right);
        PlaceSideStationVisual(Station4Visual, StationId.Station4, Vector2.Right);

        PlaceStationLabel(Station1NameLabel, StationId.Station1, "Station 1");
        PlaceStationLabel(Station2NameLabel, StationId.Station2, "Station 2");
        PlaceStationLabel(Station3NameLabel, StationId.Station3, "Station 3");
        PlaceStationLabel(Station4NameLabel, StationId.Station4, "Station 4");
    }

    private void PlaceSideStationVisual(Sprite2D visual, StationId station, Vector2 motionDir)
    {
        if (visual == null)
            return;

        float halfDepth = StationHalfDepth(visual);
        visual.GlobalPosition = StationPosition(station) + motionDir * Mathf.Max(0f, halfDepth - StationMouthInset);
        visual.GlobalRotation = motionDir.Angle() + Mathf.DegToRad(StationVisualRotationOffsetDeg);
        visual.Modulate = new Color(1f, 0.77f, 0.35f, 0.64f);
    }

    private void PlaceCenterStationVisual(Sprite2D visual, StationId station)
    {
        if (visual == null)
            return;

        visual.GlobalPosition = StationPosition(station);
        visual.GlobalRotation = Mathf.Pi * 0.5f;
        visual.Modulate = new Color(0.55f, 0.88f, 1f, 0.58f);
    }

    private static float StationHalfDepth(Sprite2D visual)
    {
        if (visual.Texture == null)
            return 70f;

        Vector2 size = visual.Texture.GetSize();
        return size.Y * Mathf.Abs(visual.Scale.Y) * 0.5f;
    }

    private void PlaceStationLabel(Label label, StationId station, string text)
    {
        if (label == null)
            return;

        label.Text = text;
        label.GlobalPosition = StationPosition(station) + new Vector2(-42f, -92f);
    }

    #endregion

    #region 07 传输状态机：取片、缩回、换位、放片与循环路线推进

    private void ApplyWaitingHomes()
    {
        MotionPath arm1Home = BuildPath(_arm1, NextSourceForArm(ArmId.Arm1));
        MotionPath arm2Home = BuildPath(_arm2, NextSourceForArm(ArmId.Arm2));
        ApplyPose(_arm1, SamplePath(arm1Home, 0f), true);
        ApplyPose(_arm2, SamplePath(arm2Home, 0f), true);
    }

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

        ResetArm1AxisDiagnostics();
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
                TickPath(_pickPath, forward: false, carrying: true, next: TransferPhase.HomeTransfer);
                break;

            case TransferPhase.HomeTransfer:
                TickHomeTransfer();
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
        PoseSample sample = SamplePath(path, sampleT);
        ApplyPose(_activeArm, sample);
        RunArm1StationAxisDiagnostics(path, sample, forward, carrying, t);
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

    private void TickHomeTransfer()
    {
        float t = Ease(Mathf.Clamp(_phaseTime / ScaledDuration(HomeTransferDuration), 0f, 1f));
        Vector2 baseGlobal = _pickPath.BaseGlobal.Lerp(_placePath.BaseGlobal, t);
        float j2 = Mathf.Lerp(_pickPath.HomeJ2, _placePath.HomeJ2, t);
        float j3 = Mathf.Lerp(_pickPath.HomeJ3, _placePath.HomeJ3, t);
        float j4 = Mathf.Lerp(_pickPath.HomeJ4, _placePath.HomeJ4, t);
        MoveBaseIfNeeded(_activeArm, baseGlobal);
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

    private TransferLeg CurrentLeg()
    {
        return _legs[_legIndex];
    }

    #endregion

    #region 08 路径规划：Arm1 径向/过渡/直排与 Arm2 移动基座径向路径

    private void RunArm1StationAxisDiagnostics(MotionPath path, PoseSample sample, bool forward, bool carrying, float pathT)
    {
        if (!Arm1StationAxisDiagnosticsEnabled || _activeArm == null || _activeArm.Id != ArmId.Arm1 || path == null || path.Station != StationId.Station1)
        {
            ResetArm1AxisDiagnostics();
            return;
        }

        Vector2 pickup = PickupGlobalPosition(_activeArm);
        Vector2 wafer = carrying ? pickup : StationPosition(_waferStation);

        if (!_axisDiagReady || _axisDiagPhase != _phase || _axisDiagSegment != sample.Kind || _axisDiagStation != path.Station)
        {
            BeginArm1AxisDiagnosticSegment(path.Station, sample.Kind, pickup, wafer);
            return;
        }

        Vector2 pickupDelta = pickup - _axisDiagLastPickup;
        Vector2 waferDelta = wafer - _axisDiagLastWafer;
        float tolerance = Mathf.Max(0.001f, AxisDiagnosticTolerance);
        bool pickupHasX = Mathf.Abs(pickupDelta.X) > tolerance;
        bool pickupHasY = Mathf.Abs(pickupDelta.Y) > tolerance;
        bool waferHasX = Mathf.Abs(waferDelta.X) > tolerance;
        bool waferHasY = Mathf.Abs(waferDelta.Y) > tolerance;

        bool stationInlineIsNotXAxis = Mathf.Abs(path.InlineStartGlobal.Y - path.TargetGlobal.Y) > tolerance;
        if (sample.Kind == SegmentKind.Radial && pickupHasY && stationInlineIsNotXAxis && !_axisDiagRadialWarned)
        {
            _axisDiagRadialWarned = true;
            GD.PushWarning(
                "[MovingBaseAxisDiagnostic] Arm1 Station1 radial segment contains Y motion while inlineStart is not on the station X axis. " +
                "This means the station straight-in/out section has been polluted by the outer radial point. " +
                FormatAxisDiagnostic(path, sample, forward, carrying, pathT, pickupDelta, waferDelta, pickupHasX, pickupHasY, waferHasX, waferHasY)
            );
        }

        if (sample.Kind == SegmentKind.Inline && (pickupHasY || waferHasY) && !_axisDiagInlineWarned)
        {
            _axisDiagInlineWarned = true;
            GD.PushWarning(
                "[MovingBaseAxisDiagnostic] Arm1 Station1 inline segment should move only on X, but Y motion was detected. " +
                FormatAxisDiagnostic(path, sample, forward, carrying, pathT, pickupDelta, waferDelta, pickupHasX, pickupHasY, waferHasX, waferHasY)
            );
        }

        _axisDiagLastPickup = pickup;
        _axisDiagLastWafer = wafer;
    }

    private void BeginArm1AxisDiagnosticSegment(StationId station, SegmentKind segment, Vector2 pickup, Vector2 wafer)
    {
        _axisDiagReady = true;
        _axisDiagRadialWarned = false;
        _axisDiagInlineWarned = false;
        _axisDiagPhase = _phase;
        _axisDiagSegment = segment;
        _axisDiagStation = station;
        _axisDiagLastPickup = pickup;
        _axisDiagLastWafer = wafer;
    }

    private void ResetArm1AxisDiagnostics()
    {
        _axisDiagReady = false;
        _axisDiagRadialWarned = false;
        _axisDiagInlineWarned = false;
        _axisDiagPhase = TransferPhase.Idle;
    }

    private string FormatAxisDiagnostic(
        MotionPath path,
        PoseSample sample,
        bool forward,
        bool carrying,
        float pathT,
        Vector2 pickupDelta,
        Vector2 waferDelta,
        bool pickupHasX,
        bool pickupHasY,
        bool waferHasX,
        bool waferHasY)
    {
        return
            $" phase={PhaseName(_phase)}, station={StationName(path.Station)}, segment={SegmentName(sample.Kind)}, " +
            $"forward={forward}, carrying={carrying}, pathT={pathT:F3}, " +
            $"pickupDelta={FormatVector(pickupDelta)}, pickupAxis={(pickupHasX ? "X" : "-")}{(pickupHasY ? "Y" : "-")}, " +
            $"waferDelta={FormatVector(waferDelta)}, waferAxis={(waferHasX ? "X" : "-")}{(waferHasY ? "Y" : "-")}, " +
            $"target={FormatVector(path.TargetGlobal)}, inlineStart={FormatVector(path.InlineStartGlobal)}, radialEnd={FormatVector(path.RadialEndGlobal)}";
    }

    private MotionPath BuildPath(RobotRig rig, StationId station)
    {
        return rig.Id == ArmId.Arm2 ? BuildMovingBaseRadialPath(rig, station) : BuildArm1Path(rig, station);
    }

    private MotionPath BuildArm1Path(RobotRig rig, StationId station)
    {
        MotionPath path = NewPath(rig, station, StationPosition(station), rig.BaseOrigin.GlobalPosition, MotionDirection(rig.Id, station));
        Vector2 basePos = path.BaseGlobal;
        Vector2 targetOffset = path.TargetGlobal - basePos;
        bool isCentered = Mathf.Abs(Cross(path.MotionDir, targetOffset)) <= CenterLineTolerance || station == StationId.Station2;
        Vector2 radialDir = isCentered ? path.MotionDir : SafeNormalize(targetOffset, path.MotionDir);
        Vector2 home = basePos + radialDir * HomeRadius;
        float radialAngle = radialDir.Angle();
        float inlineAngle = path.MotionDir.Angle();
        Vector2 toolDir = AngleToVector(isCentered ? inlineAngle : radialAngle);

        SelectBendPreferenceForHome(rig, basePos, home, toolDir, targetOffset, path.MotionDir);
        SolveIk(rig, basePos, home, toolDir, true, out float homeJ2, out float homeJ3, out float homeJ4);
        float homeToolAngle = homeJ2 + homeJ3 + homeJ4;
        StoreHome(path, homeJ2, homeJ3, homeJ4);

        if (isCentered)
        {
            AddRadialSegment(rig, path, home, basePos, radialDir, (path.TargetGlobal - basePos).Dot(radialDir), homeToolAngle, homeJ2, homeJ3, homeJ4, ScaledDuration(Arm2RadialDuration), SegmentKind.Centered);
            path.InlineStartGlobal = path.RadialEndGlobal;
            return FinishPath(path);
        }

        path.InlineStartGlobal = path.TargetGlobal - path.MotionDir * _arm1InlineStroke;
        Vector2 inlineStartOffset = path.InlineStartGlobal - basePos;
        float inlineStartRadius = inlineStartOffset.Length();
        float inlineStartProjection = inlineStartOffset.Dot(radialDir);
        float radialUpper = Mathf.Max(HomeRadius + 35f, inlineStartRadius - 8f);
        float targetRadialRadius = Mathf.Clamp(inlineStartProjection, HomeRadius + 35f, radialUpper);
        AddRadialSegment(rig, path, home, basePos, radialDir, targetRadialRadius, homeToolAngle, homeJ2, homeJ3, homeJ4, ScaledDuration(Arm1RadialDuration), SegmentKind.Radial);
        path.Segments.Add(new PathSegment(path.RadialEndGlobal, path.InlineStartGlobal, homeToolAngle, inlineAngle, ScaledDuration(Arm1TransitionDuration), SegmentKind.Transition));
        path.Segments.Add(new PathSegment(path.InlineStartGlobal, path.TargetGlobal, inlineAngle, inlineAngle, ScaledDuration(Arm1InlineDuration), SegmentKind.Inline));
        return FinishPath(path);
    }

    private MotionPath BuildMovingBaseRadialPath(RobotRig rig, StationId station)
    {
        Vector2 target = StationPosition(station);
        Vector2 baseGlobal = new(_arm2NominalBaseGlobal.X, target.Y);
        Vector2 motionDir = MotionDirection(rig.Id, station);
        MotionPath path = NewPath(rig, station, target, baseGlobal, motionDir);
        path.MovesBase = true;

        Vector2 radialDir = motionDir;
        Vector2 home = baseGlobal + radialDir * HomeRadius;
        Vector2 targetOffset = target - baseGlobal;
        Vector2 toolDir = motionDir;
        SelectBendPreferenceForHome(rig, baseGlobal, home, toolDir, targetOffset, motionDir);
        SolveIk(rig, baseGlobal, home, toolDir, true, out float homeJ2, out float homeJ3, out float homeJ4);
        float homeToolAngle = homeJ2 + homeJ3 + homeJ4;
        StoreHome(path, homeJ2, homeJ3, homeJ4);
        AddRadialSegment(rig, path, home, baseGlobal, radialDir, targetOffset.Dot(radialDir), homeToolAngle, homeJ2, homeJ3, homeJ4, ScaledDuration(Arm2RadialDuration), SegmentKind.Centered);
        path.InlineStartGlobal = path.RadialEndGlobal;
        return FinishPath(path);
    }

    #endregion

    #region 09 路径采样与执行：按时间采样末端轨迹并应用到关节/移动基座

    private MotionPath NewPath(RobotRig rig, StationId station, Vector2 target, Vector2 baseGlobal, Vector2 motionDir)
    {
        return new MotionPath
        {
            Station = station,
            TargetGlobal = target,
            BaseGlobal = baseGlobal,
            MotionDir = motionDir,
            MovesBase = rig.Id == ArmId.Arm2
        };
    }

    private void StoreHome(MotionPath path, float homeJ2, float homeJ3, float homeJ4)
    {
        path.HomeJ2 = homeJ2;
        path.HomeJ3 = homeJ3;
        path.HomeJ4 = homeJ4;
    }

    private void AddRadialSegment(
        RobotRig rig,
        MotionPath path,
        Vector2 home,
        Vector2 basePos,
        Vector2 radialDir,
        float targetRadius,
        float homeToolAngle,
        float homeJ2,
        float homeJ3,
        float homeJ4,
        float duration,
        SegmentKind kind)
    {
        float s = FindRadialExtensionParameter(rig, homeJ2, homeJ3, homeJ4, radialDir, targetRadius, basePos, duration);
        float radialEndJ2 = homeJ2 + s;
        float radialEndJ3 = homeJ3 - 2f * s;
        float radialEndJ4 = homeJ4 + s;
        path.RadialEndGlobal = ComputeEndEffectorPosition(rig, radialEndJ2, radialEndJ3, radialEndJ4, basePos);
        path.Segments.Add(new PathSegment(
            home,
            path.RadialEndGlobal,
            homeToolAngle,
            homeToolAngle,
            duration,
            kind,
            homeJ2,
            homeJ3,
            homeJ4,
            radialEndJ2,
            radialEndJ3,
            radialEndJ4));
    }

    private MotionPath FinishPath(MotionPath path)
    {
        path.TotalDuration = 0f;
        foreach (PathSegment segment in path.Segments)
            path.TotalDuration += segment.Duration;

        return path;
    }

    private PoseSample SamplePath(MotionPath path, float normalizedT)
    {
        if (path.Segments.Count == 0)
            return new PoseSample(path.TargetGlobal, path.BaseGlobal, 0f, SegmentKind.Centered);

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
                        path.BaseGlobal,
                        angle,
                        segment.Kind,
                        Mathf.Lerp(segment.J2A, segment.J2B, t),
                        Mathf.Lerp(segment.J3A, segment.J3B, t),
                        Mathf.Lerp(segment.J4A, segment.J4B, t));
                }

                return new PoseSample(position, path.BaseGlobal, angle, segment.Kind);
            }

            time -= segment.Duration;
        }

        PathSegment last = path.Segments[^1];
        return new PoseSample(last.B, path.BaseGlobal, last.AngleB, last.Kind);
    }

    private void ApplyPose(RobotRig rig, PoseSample pose, bool resetIkBranch = false)
    {
        MoveBaseIfNeeded(rig, pose.BaseGlobal);

        if (pose.HasJointPose)
        {
            ApplyJoints(rig, pose.J2, pose.J3, pose.J4);
            return;
        }

        SolveIk(rig, pose.BaseGlobal, pose.Position, AngleToVector(pose.Angle), resetIkBranch, out float j2, out float j3, out float j4);
        ApplyJoints(rig, j2, j3, j4);
    }

    private void MoveBaseIfNeeded(RobotRig rig, Vector2 baseGlobal)
    {
        if (rig.BaseMover == null)
            return;

        rig.BaseMover.GlobalPosition = new Vector2(rig.BaseMover.GlobalPosition.X, baseGlobal.Y);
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

    #region 10 运动学求解：连续 IK、折叠方向选择与径向伸缩参数搜索

    private void SolveIk(RobotRig rig, Vector2 basePos, Vector2 targetGlobal, Vector2 toolDir, bool resetIkBranch, out float theta1, out float theta2, out float theta3)
    {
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

    private void SelectBendPreferenceForHome(RobotRig rig, Vector2 basePos, Vector2 home, Vector2 toolDir, Vector2 targetOffset, Vector2 motionDir)
    {
        float sideOfApproach = Cross(motionDir, SafeNormalize(targetOffset, motionDir));
        int fallbackSign = Mathf.Abs(sideOfApproach) > 0.001f ? (sideOfApproach >= 0f ? 1 : -1) : rig.PreferredBendSign;
        int currentFoldSign = Mathf.Abs(rig.J3) > 0.05f ? (Mathf.Sin(rig.J3) >= 0f ? 1 : -1) : 0;
        float toolAngle = toolDir.Angle();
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

    private float FindRadialExtensionParameter(RobotRig rig, float homeJ2, float homeJ3, float homeJ4, Vector2 radialDir, float targetRadius, Vector2 basePos, float segmentDuration)
    {
        float bestS = 0f;
        float bestScore = float.MaxValue;
        float maxAbsS = MaxRadialParameterForDuration(segmentDuration);
        const int samples = 240;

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

    #region 11 晶圆跟随、UI 文案与轨迹绘制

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
            Station1OffsetLabel.Text = $"Station1 Offset of Axis: {_station1OffsetY:F0}";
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
        DrawLine(_arm1.BaseOrigin.GlobalPosition + Vector2.Left * 380f, _arm2NominalBaseGlobal + Vector2.Right * 380f, new Color(0.78f, 0.88f, 0.9f, 0.28f), 2f);
        DrawLine(new Vector2(_arm2NominalBaseGlobal.X, _arm2NominalBaseGlobal.Y + Station3YOffset - 35f), new Vector2(_arm2NominalBaseGlobal.X, _arm2NominalBaseGlobal.Y + Station4YOffset + 35f), new Color(0.45f, 0.85f, 1f, 0.48f), 3f);
        DrawCircle(_arm2.BaseOrigin.GlobalPosition, 8f, new Color(0.45f, 0.85f, 1f, 0.9f));

        foreach (Vector2 p in _stationTargets)
        {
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
        Vector2 savedBase = rig.BaseMover?.GlobalPosition ?? Vector2.Zero;
        MotionPath path = BuildPath(rig, station);
        rig.PreferredBendSign = savedBendSign;
        if (rig.BaseMover != null)
            rig.BaseMover.GlobalPosition = savedBase;
        DrawPath(path, 2f, color);
    }

    private void DrawPath(MotionPath path, float width, Color fallbackColor)
    {
        foreach (PathSegment segment in path.Segments)
        {
            Color color = fallbackColor.A > 0.6f ? SegmentColor(segment.Kind) : fallbackColor;
            DrawLine(segment.A, segment.B, color, width);
            DrawCircle(segment.B, width + 2f, color);
        }
    }

    private StationId NextStationForArm2()
    {
        return NextSourceForArm(ArmId.Arm2);
    }

    private Vector2 StationPosition(StationId station)
    {
        return _stationTargets[(int)station];
    }

    private Vector2 MotionDirection(ArmId arm, StationId station)
    {
        if (arm == ArmId.Arm1)
            return station == StationId.Station1 ? Vector2.Left : Vector2.Right;

        return station == StationId.Station2 ? Vector2.Left : Vector2.Right;
    }

    private RobotRig RigFor(ArmId arm)
    {
        return arm == ArmId.Arm1 ? _arm1 : _arm2;
    }

    #endregion

    #region 12 通用工具：颜色、名称、向量、角度与插值函数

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

    private static string PhaseName(TransferPhase phase)
    {
        return phase switch
        {
            TransferPhase.ExtendToPick => "extend to pick",
            TransferPhase.PickDwell => "pick wafer",
            TransferPhase.RetractFromPick => "retract with wafer",
            TransferPhase.HomeTransfer => "base Y move / joint2 rotate",
            TransferPhase.ExtendToPlace => "extend to place",
            TransferPhase.PlaceDwell => "place wafer",
            TransferPhase.RetractFromPlace => "return home",
            _ => "idle"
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

    private static string StationName(StationId station)
    {
        return station switch
        {
            StationId.Station1 => "Station1",
            StationId.Station2 => "Station2",
            StationId.Station3 => "Station3",
            StationId.Station4 => "Station4",
            _ => "Station"
        };
    }

    private static string FormatVector(Vector2 v)
    {
        return $"({v.X:F2}, {v.Y:F2})";
    }

    private static Vector2 AngleToVector(float angle)
    {
        return new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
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
