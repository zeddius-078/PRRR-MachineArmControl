using Godot;
using System;
using System.Collections.Generic;

public partial class DualForkTransferController : Node2D
{
    #region Exports

    [ExportGroup("Robot")]
    [Export] public Node2D BaseOrigin;
    [Export] public Node2D Joint2;
    [Export] public Node2D Joint3;
    [Export] public Node2D Joint4;
    [Export] public Node2D EndEffector;
    [Export] public Sprite2D ForkA;
    [Export] public Sprite2D ForkB;
    [Export] public Sprite2D StationVisual;
    [Export] public Sprite2D StationWafer;
    [Export] public Sprite2D ForkAWafer;
    [Export] public Sprite2D ForkBWafer;

    [ExportGroup("Geometry")]
    [Export] public float Link1Length = 168f;
    [Export] public float Link2Length = 168f;
    [Export] public float ToolLength = 220f;
    [Export] public Vector2 PickupLocalOffset = new(69f, 0f);
    [Export] public Vector2 ForkTipExtraLocal = new(92f, 0f);
    [Export] public float ForkPitch = 112f;
    [Export] public float HomeRadius = 180f;
    [Export] public float StationMouthInset = 32f;
    [Export] public float StationVisualRotationOffsetDeg = 90f;
    [Export] public float CenterLineTolerance = 8f;
    [Export] public float StationMouthWidth = 120f;
    [Export] public float StationMouthDepth = 150f;

    [ExportGroup("Motion")]
    [Export] public float RadialDuration = 0.85f;
    [Export] public float TransitionDuration = 0.75f;
    [Export] public float InlineDuration = 1.05f;
    [Export] public float ForkSwitchDuration = 1.15f;
    [Export] public float DwellDuration = 0.35f;
    [Export] public float MotionSpeedDegPerSecond = 90f;
    [Export] public float SwitchClearanceDistance = 140f;
    [Export] public float AvoidanceYawDeg = 8f;
    [Export] public float WristSingularityMargin = 72f;
    [Export] public bool JointVelocityWarningsEnabled = true;
    [Export] public bool PlannerWarningsEnabled = true;

    [ExportGroup("UI")]
    [Export] public HSlider StationSideSlider;
    [Export] public HSlider AxisDistanceSlider;
    [Export] public HSlider LateralOffsetSlider;
    [Export] public HSlider InlineStrokeSlider;
    [Export] public HSlider ForkPitchSlider;
    [Export] public HSlider SwitchClearanceSlider;
    [Export] public HSlider AvoidanceYawSlider;
    [Export] public HSlider MotionSpeedSlider;
    [Export] public Label StationSideLabel;
    [Export] public Label AxisDistanceLabel;
    [Export] public Label LateralOffsetLabel;
    [Export] public Label InlineStrokeLabel;
    [Export] public Label ForkPitchLabel;
    [Export] public Label SwitchClearanceLabel;
    [Export] public Label AvoidanceYawLabel;
    [Export] public Label MotionSpeedLabel;
    [Export] public Label ModeLabel;
    [Export] public Label PhaseLabel;
    [Export] public Label ActiveForkLabel;
    [Export] public Label WaferStateLabel;
    [Export] public Button RunButton;
    [Export] public Button CenterLineButton;
    [Export] public Button PresetButton;
    [Export] public Button ResetButton;

    #endregion

    #region Types

    private enum ForkId { A, B }
    private enum StationSide { Right = 0, Top = 1, Left = 2, Bottom = 3 }
    private enum SegmentKind { Radial, BezierTransition, Inline, ForkSwitch }
    private enum LegKind { PickExtend, PickRetractToSwitch, ForkSwitch, PlaceExtend, PlaceRetract }
    private enum RunMode { Idle, Moving, Dwell }
    private enum LegEvent { None, PickStationWafer, PlaceForkAWafer }
    private enum WaferLocation { Station, ForkA, ForkB, Hidden }

    private readonly struct StationPreset
    {
        public readonly StationSide Side;
        public readonly float AxisDistance;
        public readonly float LateralOffset;
        public readonly float InlineStroke;

        public StationPreset(StationSide side, float axisDistance, float lateralOffset, float inlineStroke)
        {
            Side = side;
            AxisDistance = axisDistance;
            LateralOffset = lateralOffset;
            InlineStroke = inlineStroke;
        }
    }

    private readonly struct MotionSample
    {
        public readonly Vector2 Target;
        public readonly float ToolAngle;
        public readonly float ForkOffsetY;
        public readonly ForkId ActiveFork;
        public readonly SegmentKind Kind;
        public readonly bool HasJointPose;
        public readonly float J2;
        public readonly float J3;
        public readonly float J4;

        public MotionSample(Vector2 target, float toolAngle, float forkOffsetY, ForkId activeFork, SegmentKind kind)
        {
            Target = target;
            ToolAngle = toolAngle;
            ForkOffsetY = forkOffsetY;
            ActiveFork = activeFork;
            Kind = kind;
            HasJointPose = false;
            J2 = 0f;
            J3 = 0f;
            J4 = 0f;
        }

        public MotionSample(Vector2 target, float toolAngle, float forkOffsetY, ForkId activeFork, SegmentKind kind, float j2, float j3, float j4)
        {
            Target = target;
            ToolAngle = toolAngle;
            ForkOffsetY = forkOffsetY;
            ActiveFork = activeFork;
            Kind = kind;
            HasJointPose = true;
            J2 = j2;
            J3 = j3;
            J4 = j4;
        }
    }

    private sealed class PathSegment
    {
        public Vector2 A;
        public Vector2 B;
        public Vector2 ControlA;
        public Vector2 ControlB;
        public float AngleA;
        public float AngleB;
        public float ForkOffsetA;
        public float ForkOffsetB;
        public ForkId ActiveA;
        public ForkId ActiveB;
        public SegmentKind Kind;
        public float Duration;
        public bool UseBezier;
        public bool HasJointPose;
        public float J2A;
        public float J3A;
        public float J4A;
        public float J2B;
        public float J3B;
        public float J4B;

        public PathSegment CloneReversed()
        {
            return new PathSegment
            {
                A = B,
                B = A,
                ControlA = ControlB,
                ControlB = ControlA,
                AngleA = AngleB,
                AngleB = AngleA,
                ForkOffsetA = ForkOffsetB,
                ForkOffsetB = ForkOffsetA,
                ActiveA = ActiveB,
                ActiveB = ActiveA,
                Kind = Kind,
                Duration = Duration,
                UseBezier = UseBezier,
                HasJointPose = HasJointPose,
                J2A = J2B,
                J3A = J3B,
                J4A = J4B,
                J2B = J2A,
                J3B = J3A,
                J4B = J4A,
            };
        }
    }

    private sealed class MotionLeg
    {
        public readonly List<PathSegment> Segments = new();
        public LegKind Kind;
        public LegEvent EventOnComplete;
        public float Duration;
    }

    #endregion

    #region Runtime fields

    private readonly List<MotionLeg> _legs = new();
    private readonly StationPreset[] _presets =
    {
        new(StationSide.Right, 500f, -160f, 180f),
        new(StationSide.Right, 500f, 0f, 180f),
        new(StationSide.Top, 480f, 150f, 170f),
        new(StationSide.Left, 480f, -150f, 170f),
        new(StationSide.Bottom, 500f, 140f, 180f),
    };

    private RunMode _runMode = RunMode.Idle;
    private StationSide _stationSide = StationSide.Right;
    private float _axisDistance = 500f;
    private float _lateralOffset = -160f;
    private float _inlineStroke = 180f;
    private int _presetIndex;
    private int _legIndex;
    private float _legTime;
    private float _dwellTime;
    private LegEvent _pendingEvent;
    private float _plannedSwitchClearance;
    private float _plannedYawBias;
    private bool _avoidanceViolation;
    private bool _lastWarningWasAvoidance;

    private Vector2 _targetGlobal;
    private Vector2 _targetOffset;
    private Vector2 _inlineStartGlobal;
    private Vector2 _switchGlobal;
    private Vector2 _radialEndGlobal;
    private Vector2 _motionDir = Vector2.Right;
    private Vector2 _sideTangent = Vector2.Down;
    private bool _isCentered;

    private float _j2;
    private float _j3;
    private float _j4;
    private int _preferredBendSign = -1;
    private bool _jointVelocityMonitorReady;
    private float _lastMonitorJ2;
    private float _lastMonitorJ3;
    private float _lastMonitorJ4;

    private WaferLocation _stationWaferLocation = WaferLocation.Station;
    private WaferLocation _forkAWaferLocation = WaferLocation.ForkA;
    private WaferLocation _forkBWaferLocation = WaferLocation.Hidden;

    #endregion

    #region Godot lifecycle

    public override void _Ready()
    {
        if (BaseOrigin == null || Joint2 == null || Joint3 == null || Joint4 == null || EndEffector == null)
        {
            GD.PrintErr("DualForkTransferController: robot node paths are not assigned.");
            return;
        }

        _j2 = Joint2.Rotation;
        _j3 = Joint3.Rotation;
        _j4 = Joint4.Rotation;

        ConfigureSliders();
        WireUi();
        ApplyPreset(0);
        ResetDemoState();
    }

    public override void _Process(double delta)
    {
        float dt = (float)delta;
        if (_runMode == RunMode.Moving)
        {
            TickMoving(dt);
        }
        else if (_runMode == RunMode.Dwell)
        {
            TickDwell(dt);
        }

        RefreshWafers();
        RefreshUi();
        QueueRedraw();
    }

    public override void _Draw()
    {
        if (BaseOrigin == null)
            return;

        Vector2 basePos = ToLocal(BaseOrigin.GlobalPosition);
        DrawLine(basePos + Vector2.Left * MaxEndReach(), basePos + Vector2.Right * MaxEndReach(), new Color(0.86f, 0.93f, 0.98f, 0.2f), 2f);
        DrawLine(basePos + Vector2.Up * MaxEndReach(), basePos + Vector2.Down * MaxEndReach(), new Color(0.86f, 0.93f, 0.98f, 0.2f), 2f);
        DrawArc(basePos, MaxEndReach(), 0f, Mathf.Tau, 128, new Color(0.2f, 0.75f, 0.55f, 0.16f), 2f);

        DrawStationMouth();
        DrawPathPreview();

        DrawCircle(ToLocal(_targetGlobal), 9f, new Color(1f, 0.72f, 0.18f, 0.95f));
        DrawCircle(ToLocal(_switchGlobal), 6f, new Color(0.7f, 0.9f, 1f, 0.85f));
    }

    #endregion

    #region UI

    private void ConfigureSliders()
    {
        ConfigureSlider(StationSideSlider, 0, 3, 1, (float)_stationSide, true);
        ConfigureSlider(AxisDistanceSlider, 350, 520, 1, _axisDistance);
        ConfigureSlider(LateralOffsetSlider, -220, 220, 1, _lateralOffset);
        ConfigureSlider(InlineStrokeSlider, 80, 230, 1, _inlineStroke);
        ConfigureSlider(ForkPitchSlider, 80, 160, 1, ForkPitch);
        ConfigureSlider(SwitchClearanceSlider, 100, 220, 1, SwitchClearanceDistance);
        ConfigureSlider(AvoidanceYawSlider, 0, 12, 1, AvoidanceYawDeg);
        ConfigureSlider(MotionSpeedSlider, 15, 90, 1, MotionSpeedDegPerSecond);
    }

    private static void ConfigureSlider(HSlider slider, float min, float max, float step, float value, bool rounded = false)
    {
        if (slider == null)
            return;

        slider.MinValue = min;
        slider.MaxValue = max;
        slider.Step = step;
        slider.Value = value;
        slider.Rounded = rounded;
    }

    private void WireUi()
    {
        if (StationSideSlider != null) StationSideSlider.ValueChanged += _ => OnControlsChanged();
        if (AxisDistanceSlider != null) AxisDistanceSlider.ValueChanged += _ => OnControlsChanged();
        if (LateralOffsetSlider != null) LateralOffsetSlider.ValueChanged += _ => OnControlsChanged();
        if (InlineStrokeSlider != null) InlineStrokeSlider.ValueChanged += _ => OnControlsChanged();
        if (ForkPitchSlider != null) ForkPitchSlider.ValueChanged += _ => OnControlsChanged();
        if (SwitchClearanceSlider != null) SwitchClearanceSlider.ValueChanged += _ => OnControlsChanged();
        if (AvoidanceYawSlider != null) AvoidanceYawSlider.ValueChanged += _ => OnControlsChanged();
        if (MotionSpeedSlider != null) MotionSpeedSlider.ValueChanged += _ => OnControlsChanged();
        if (RunButton != null) RunButton.Pressed += StartSwapCycle;
        if (ResetButton != null) ResetButton.Pressed += ResetDemoState;
        if (CenterLineButton != null) CenterLineButton.Pressed += CenterStation;
        if (PresetButton != null) PresetButton.Pressed += NextPreset;
    }

    private void OnControlsChanged()
    {
        if (_runMode != RunMode.Idle)
            return;

        ReadControls();
        ClampParameters();
        SyncControls();
        BuildRoute();
        ApplyHomePose();
        RefreshForkVisuals(ForkId.B);
        RefreshWafers();
        RefreshUi();
        QueueRedraw();
    }

    private void ReadControls()
    {
        _stationSide = (StationSide)Mathf.Clamp(Mathf.RoundToInt(StationSideSlider != null ? (float)StationSideSlider.Value : (float)_stationSide), 0, 3);
        _axisDistance = AxisDistanceSlider != null ? (float)AxisDistanceSlider.Value : _axisDistance;
        _lateralOffset = LateralOffsetSlider != null ? (float)LateralOffsetSlider.Value : _lateralOffset;
        _inlineStroke = InlineStrokeSlider != null ? (float)InlineStrokeSlider.Value : _inlineStroke;
        ForkPitch = ForkPitchSlider != null ? (float)ForkPitchSlider.Value : ForkPitch;
        SwitchClearanceDistance = SwitchClearanceSlider != null ? (float)SwitchClearanceSlider.Value : SwitchClearanceDistance;
        AvoidanceYawDeg = AvoidanceYawSlider != null ? (float)AvoidanceYawSlider.Value : AvoidanceYawDeg;
        MotionSpeedDegPerSecond = MotionSpeedSlider != null ? (float)MotionSpeedSlider.Value : MotionSpeedDegPerSecond;
    }

    private void SyncControls()
    {
        if (StationSideSlider != null) StationSideSlider.SetValueNoSignal((float)_stationSide);
        if (AxisDistanceSlider != null) AxisDistanceSlider.SetValueNoSignal(_axisDistance);
        if (LateralOffsetSlider != null) LateralOffsetSlider.SetValueNoSignal(_lateralOffset);
        if (InlineStrokeSlider != null) InlineStrokeSlider.SetValueNoSignal(_inlineStroke);
        if (ForkPitchSlider != null) ForkPitchSlider.SetValueNoSignal(ForkPitch);
        if (SwitchClearanceSlider != null) SwitchClearanceSlider.SetValueNoSignal(SwitchClearanceDistance);
        if (AvoidanceYawSlider != null) AvoidanceYawSlider.SetValueNoSignal(AvoidanceYawDeg);
        if (MotionSpeedSlider != null) MotionSpeedSlider.SetValueNoSignal(MotionSpeedDegPerSecond);
    }

    private void RefreshUi()
    {
        if (StationSideLabel != null) StationSideLabel.Text = $"Side: {SideName(_stationSide)}";
        if (AxisDistanceLabel != null) AxisDistanceLabel.Text = $"Axis distance: {_axisDistance:F0}";
        if (LateralOffsetLabel != null) LateralOffsetLabel.Text = $"Offset from axis: {_lateralOffset:F0}";
        if (InlineStrokeLabel != null) InlineStrokeLabel.Text = $"Inline stroke: {_inlineStroke:F0}";
        if (ForkPitchLabel != null) ForkPitchLabel.Text = $"Fork pitch: {ForkPitch:F0}";
        if (SwitchClearanceLabel != null) SwitchClearanceLabel.Text = $"Switch clearance: {_plannedSwitchClearance:F0}";
        if (AvoidanceYawLabel != null) AvoidanceYawLabel.Text = $"Avoidance yaw: {_plannedYawBias:F1} deg";
        if (MotionSpeedLabel != null) MotionSpeedLabel.Text = $"Motion speed: {CurrentMotionSpeed():F0} deg/s";
        if (ModeLabel != null) ModeLabel.Text = "Mode: parallel dual-fork single-slot swap";
        if (ActiveForkLabel != null) ActiveForkLabel.Text = $"Active fork: {ActiveForkName(CurrentActiveFork())}";
        if (WaferStateLabel != null) WaferStateLabel.Text = $"Wafers: station={_stationWaferLocation}, A={_forkAWaferLocation}, B={_forkBWaferLocation}";

        if (PhaseLabel != null)
        {
            string phase = _runMode == RunMode.Idle
                ? "Idle"
                : _runMode == RunMode.Dwell
                    ? EventName(_pendingEvent)
                    : LegName(CurrentLegKind());
            PhaseLabel.Text = _avoidanceViolation ? $"Phase: {phase} | avoidance warning" : $"Phase: {phase}";
        }

        if (RunButton != null)
            RunButton.Text = _runMode == RunMode.Idle ? "Run swap" : "Running";
    }

    private void ApplyPreset(int index)
    {
        _presetIndex = Mathf.PosMod(index, _presets.Length);
        StationPreset preset = _presets[_presetIndex];
        _stationSide = preset.Side;
        _axisDistance = preset.AxisDistance;
        _lateralOffset = preset.LateralOffset;
        _inlineStroke = preset.InlineStroke;
        ClampParameters();
        SyncControls();
        BuildRoute();
    }

    private void NextPreset()
    {
        if (_runMode != RunMode.Idle)
            return;

        ApplyPreset(_presetIndex + 1);
        ApplyHomePose();
        RefreshWafers();
    }

    private void CenterStation()
    {
        if (_runMode != RunMode.Idle)
            return;

        _lateralOffset = 0f;
        ClampParameters();
        SyncControls();
        BuildRoute();
        ApplyHomePose();
        RefreshWafers();
    }

    #endregion

    #region State machine

    private void StartSwapCycle()
    {
        if (_runMode != RunMode.Idle || _legs.Count == 0)
            return;

        BuildRoute();
        ResetWaferState();
        _legIndex = 0;
        _legTime = 0f;
        _dwellTime = 0f;
        _pendingEvent = LegEvent.None;
        _runMode = RunMode.Moving;
        ApplySample(SampleLeg(_legs[0], 0f), true);
        SeedJointVelocityMonitor();
        RefreshForkVisuals(ForkId.B);
    }

    private void ResetDemoState()
    {
        _runMode = RunMode.Idle;
        _legIndex = 0;
        _legTime = 0f;
        _dwellTime = 0f;
        _pendingEvent = LegEvent.None;
        ResetWaferState();
        ClampParameters();
        SyncControls();
        BuildRoute();
        ApplyHomePose();
        ResetJointVelocityMonitor();
        RefreshForkVisuals(ForkId.B);
        RefreshWafers();
        RefreshUi();
        QueueRedraw();
    }

    private void ResetWaferState()
    {
        _stationWaferLocation = WaferLocation.Station;
        _forkAWaferLocation = WaferLocation.ForkA;
        _forkBWaferLocation = WaferLocation.Hidden;
    }

    public bool ConfigureForParameterScan(int side, float lateralOffset, float forkPitch, float switchClearance)
    {
        if (_runMode != RunMode.Idle)
            return false;

        _stationSide = (StationSide)Mathf.Clamp(side, 0, 3);
        _lateralOffset = lateralOffset;
        ForkPitch = forkPitch;
        SwitchClearanceDistance = switchClearance;
        ClampParameters();
        SyncControls();
        BuildRoute();
        ApplyHomePose();
        ResetJointVelocityMonitor();
        RefreshForkVisuals(ForkId.B);
        RefreshWafers();
        RefreshUi();
        QueueRedraw();
        return !_avoidanceViolation && ValidateAllLegs(false);
    }

    private void TickMoving(float dt)
    {
        if (_legIndex < 0 || _legIndex >= _legs.Count)
        {
            _runMode = RunMode.Idle;
            return;
        }

        MotionLeg leg = _legs[_legIndex];
        _legTime += dt;
        float t = Mathf.Clamp(_legTime / Mathf.Max(leg.Duration, 0.001f), 0f, 1f);
        MotionSample sample = SampleLeg(leg, t);
        ApplySample(sample);
        CheckJointVelocity(dt, sample, t);
        RefreshForkVisuals(sample.ActiveFork);

        if (t < 1f)
            return;

        _pendingEvent = leg.EventOnComplete;
        ApplyLegEvent(_pendingEvent);

        if (_pendingEvent == LegEvent.None)
        {
            AdvanceLeg();
        }
        else
        {
            _runMode = RunMode.Dwell;
            _dwellTime = 0f;
        }
    }

    private void TickDwell(float dt)
    {
        _dwellTime += dt;
        if (_dwellTime < DwellDuration)
            return;

        AdvanceLeg();
    }

    private void AdvanceLeg()
    {
        _pendingEvent = LegEvent.None;
        _legIndex++;
        _legTime = 0f;

        if (_legIndex >= _legs.Count)
        {
            _runMode = RunMode.Idle;
            ApplyHomePose();
            ResetJointVelocityMonitor();
            RefreshForkVisuals(ForkId.B);
            return;
        }

        _runMode = RunMode.Moving;
        SeedJointVelocityMonitor();
    }

    private void ApplyLegEvent(LegEvent legEvent)
    {
        if (legEvent == LegEvent.PickStationWafer)
        {
            _stationWaferLocation = WaferLocation.ForkB;
            _forkBWaferLocation = WaferLocation.Hidden;
        }
        else if (legEvent == LegEvent.PlaceForkAWafer)
        {
            _forkAWaferLocation = WaferLocation.Station;
        }
    }

    #endregion

    #region Route building

    private void BuildRoute()
    {
        _avoidanceViolation = false;
        _lastWarningWasAvoidance = false;
        ClampParameters();
        RefreshDerivedGeometry();

        float baseClearance = CurrentSwitchClearance();
        float maxClearance = baseClearance + 120f;

        for (float clearance = baseClearance; clearance <= maxClearance + 0.001f; clearance += 30f)
        {
            BuildRouteInternal(clearance, 0f);
            if (ValidateAllLegs(false))
            {
                _plannedSwitchClearance = clearance;
                _plannedYawBias = 0f;
                return;
            }
        }

        float yawLimit = CurrentAvoidanceYaw();
        for (float yaw = 3f; yaw <= yawLimit + 0.001f; yaw += 3f)
        {
            for (int sign = -1; sign <= 1; sign += 2)
            {
                BuildRouteInternal(maxClearance, yaw * sign);
                if (ValidateAllLegs(false))
                {
                    _plannedSwitchClearance = maxClearance;
                    _plannedYawBias = yaw * sign;
                    return;
                }
            }
        }

        BuildRouteInternal(maxClearance, yawLimit);
        _plannedSwitchClearance = maxClearance;
        _plannedYawBias = yawLimit;
        _avoidanceViolation = true;
        ValidateAllLegs(true);

        if (PlannerWarningsEnabled)
        {
            GD.PushWarning(
                "[DualForkAvoidanceWarning] inactive fork enters station mouth after all clearance/yaw attempts. " +
                $"station={SideName(_stationSide)}, target={FormatVector(_targetGlobal)}, switch={FormatVector(_switchGlobal)}, pitch={ForkPitch:F1}, clearance={_plannedSwitchClearance:F1}, yaw={_plannedYawBias:F1}"
            );
        }
    }

    private void BuildRouteInternal(float switchClearance, float yawBiasDeg)
    {
        _legs.Clear();
        RefreshDerivedGeometry();
        _plannedSwitchClearance = switchClearance;
        _plannedYawBias = yawBiasDeg;
        _switchGlobal = _targetGlobal - _motionDir * switchClearance;

        MotionLeg pickExtend = new() { Kind = LegKind.PickExtend, EventOnComplete = LegEvent.PickStationWafer };
        pickExtend.Segments.AddRange(BuildForkPath(ForkId.B, _targetGlobal));
        FinalizeLeg(pickExtend);
        _legs.Add(pickExtend);

        MotionLeg pickRetract = new() { Kind = LegKind.PickRetractToSwitch, EventOnComplete = LegEvent.None };
        pickRetract.Segments.Add(InlineSegment(ForkId.B, _targetGlobal, _switchGlobal, _motionDir.Angle(), SegmentKind.Inline));
        FinalizeLeg(pickRetract);
        _legs.Add(pickRetract);

        MotionLeg forkSwitch = new() { Kind = LegKind.ForkSwitch, EventOnComplete = LegEvent.None };
        forkSwitch.Segments.Add(BuildForkSwitchPath(ForkId.B, ForkId.A, _switchGlobal, Mathf.DegToRad(yawBiasDeg)));
        FinalizeLeg(forkSwitch);
        _legs.Add(forkSwitch);

        MotionLeg placeExtend = new() { Kind = LegKind.PlaceExtend, EventOnComplete = LegEvent.PlaceForkAWafer };
        placeExtend.Segments.Add(InlineSegment(ForkId.A, _switchGlobal, _targetGlobal, _motionDir.Angle(), SegmentKind.Inline));
        FinalizeLeg(placeExtend);
        _legs.Add(placeExtend);

        MotionLeg placeRetract = new() { Kind = LegKind.PlaceRetract, EventOnComplete = LegEvent.None };
        List<PathSegment> forkAPath = BuildForkPath(ForkId.A, _targetGlobal);
        for (int i = forkAPath.Count - 1; i >= 0; i--)
            placeRetract.Segments.Add(forkAPath[i].CloneReversed());
        FinalizeLeg(placeRetract);
        _legs.Add(placeRetract);

        StretchLegDurationsForJointSpeed();
    }

    private void RefreshDerivedGeometry()
    {
        Vector2 basePos = BaseOrigin.GlobalPosition;
        _motionDir = SideDirection(_stationSide);
        _sideTangent = SideTangent(_stationSide);
        _targetOffset = _motionDir * _axisDistance + _sideTangent * _lateralOffset;
        _targetGlobal = basePos + _targetOffset;
        _inlineStartGlobal = _targetGlobal - _motionDir * _inlineStroke;
        _switchGlobal = _targetGlobal - _motionDir * CurrentSwitchClearance();
        _isCentered = Mathf.Abs(_lateralOffset) <= CenterLineTolerance;
        UpdateBendPreference();
        UpdateStationVisual();
        UpdateForkSpriteOffsets();
    }

    private List<PathSegment> BuildForkPath(ForkId activeFork, Vector2 targetGlobal)
    {
        List<PathSegment> segments = new();
        Vector2 basePos = BaseOrigin.GlobalPosition;
        float activeOffset = ForkOffsetY(activeFork);
        float planningInlineStroke = CurrentInlineStrokeForPlanning();
        Vector2 rawInlineStart = targetGlobal - _motionDir * planningInlineStroke;
        bool centeredRadial = _isCentered && Mathf.Abs(activeOffset) <= 0.001f;
        Vector2 radialAnchorOffset = centeredRadial ? targetGlobal - basePos : rawInlineStart - basePos;
        Vector2 radialDir = centeredRadial ? _motionDir : SafeNormalize(radialAnchorOffset, _motionDir);
        Vector2 home = basePos + radialDir * HomeRadius;
        float radialAngle = radialDir.Angle();
        float inlineAngle = _motionDir.Angle();

        SelectBendPreferenceForHome(activeOffset, home, AngleToVector(centeredRadial ? inlineAngle : radialAngle));
        SolveIkForForkOffset(activeOffset, home, AngleToVector(centeredRadial ? inlineAngle : radialAngle), true, out float homeJ2, out float homeJ3, out float homeJ4);
        float homeToolAngle = homeJ2 + homeJ3 + homeJ4;

        if (centeredRadial)
        {
            float targetRadius = (targetGlobal - basePos).Length();
            float s = FindRadialExtensionParameter(activeOffset, homeJ2, homeJ3, homeJ4, radialDir, targetRadius, basePos);
            float radialEndJ2 = homeJ2 + s;
            float radialEndJ3 = homeJ3 - 2f * s;
            float radialEndJ4 = homeJ4 + s;
            Vector2 radialEnd = ComputeForkPickupPosition(activeOffset, radialEndJ2, radialEndJ3, radialEndJ4, basePos);
            _radialEndGlobal = radialEnd;

            segments.Add(JointSegment(activeFork, home, radialEnd, homeToolAngle, homeToolAngle, activeOffset, ScaledDuration(RadialDuration + InlineDuration), SegmentKind.Radial, homeJ2, homeJ3, homeJ4, radialEndJ2, radialEndJ3, radialEndJ4));
            return segments;
        }

        Vector2 inlineStartOffset = rawInlineStart - basePos;
        float inlineStartRadius = inlineStartOffset.Length();
        float inlineStartProjection = inlineStartOffset.Dot(radialDir);
        float radialUpper = Mathf.Max(HomeRadius + 35f, inlineStartRadius - 8f);
        float targetRadialRadius = Mathf.Clamp(inlineStartProjection, HomeRadius + 35f, radialUpper);
        float radialTarget = SmoothRadialTargetRadius(targetRadialRadius, targetRadialRadius - Mathf.Min(72f, Mathf.Max(0f, targetRadialRadius - (HomeRadius + 35f))));

        float radialS = FindRadialExtensionParameter(activeOffset, homeJ2, homeJ3, homeJ4, radialDir, radialTarget, basePos);
        float endJ2 = homeJ2 + radialS;
        float endJ3 = homeJ3 - 2f * radialS;
        float endJ4 = homeJ4 + radialS;
        Vector2 radialEndGlobal = ComputeForkPickupPosition(activeOffset, endJ2, endJ3, endJ4, basePos);
        _radialEndGlobal = radialEndGlobal;

        segments.Add(JointSegment(activeFork, home, radialEndGlobal, homeToolAngle, homeToolAngle, activeOffset, ScaledDuration(RadialDuration), SegmentKind.Radial, homeJ2, homeJ3, homeJ4, endJ2, endJ3, endJ4));

        Vector2 bezierStartTangent = SafeNormalize(radialEndGlobal - home, radialDir);
        BuildStableBezierControls(radialEndGlobal, rawInlineStart, bezierStartTangent, _motionDir, out Vector2 controlA, out Vector2 controlB);
        segments.Add(BezierSegment(activeFork, radialEndGlobal, controlA, controlB, rawInlineStart, homeToolAngle, inlineAngle, activeOffset, ScaledDuration(TransitionDuration)));
        segments.Add(InlineSegment(activeFork, rawInlineStart, targetGlobal, inlineAngle, SegmentKind.Inline));
        return segments;
    }

    private PathSegment BuildForkSwitchPath(ForkId fromFork, ForkId toFork, Vector2 switchGlobal, float yawBias)
    {
        float inlineAngle = _motionDir.Angle();
        Vector2 lift = _sideTangent * ForkPitch * 0.45f * Mathf.Sign(ForkOffsetY(fromFork) - ForkOffsetY(toFork));
        Vector2 controlA = switchGlobal + lift - _motionDir * 20f;
        Vector2 controlB = switchGlobal + lift + _motionDir * 20f;

        return new PathSegment
        {
            A = switchGlobal,
            B = switchGlobal,
            ControlA = controlA,
            ControlB = controlB,
            AngleA = inlineAngle,
            AngleB = inlineAngle,
            ForkOffsetA = ForkOffsetY(fromFork),
            ForkOffsetB = ForkOffsetY(toFork),
            ActiveA = fromFork,
            ActiveB = toFork,
            Duration = ScaledDuration(ForkSwitchDuration),
            Kind = SegmentKind.ForkSwitch,
            UseBezier = true,
        };
    }

    private PathSegment InlineSegment(ForkId activeFork, Vector2 a, Vector2 b, float angle, SegmentKind kind)
    {
        return new PathSegment
        {
            A = a,
            B = b,
            ControlA = a,
            ControlB = b,
            AngleA = angle,
            AngleB = angle,
            ForkOffsetA = ForkOffsetY(activeFork),
            ForkOffsetB = ForkOffsetY(activeFork),
            ActiveA = activeFork,
            ActiveB = activeFork,
            Duration = ScaledDuration(InlineDuration * Mathf.Clamp((b - a).Length() / Mathf.Max(_inlineStroke, 0.001f), 0.35f, 1f)),
            Kind = kind,
        };
    }

    private PathSegment BezierSegment(ForkId activeFork, Vector2 a, Vector2 ca, Vector2 cb, Vector2 b, float angleA, float angleB, float forkOffset, float duration)
    {
        return new PathSegment
        {
            A = a,
            B = b,
            ControlA = ca,
            ControlB = cb,
            AngleA = angleA,
            AngleB = angleB,
            ForkOffsetA = forkOffset,
            ForkOffsetB = forkOffset,
            ActiveA = activeFork,
            ActiveB = activeFork,
            Duration = duration,
            Kind = SegmentKind.BezierTransition,
            UseBezier = true,
        };
    }

    private PathSegment JointSegment(ForkId activeFork, Vector2 a, Vector2 b, float angleA, float angleB, float forkOffset, float duration, SegmentKind kind, float j2A, float j3A, float j4A, float j2B, float j3B, float j4B)
    {
        return new PathSegment
        {
            A = a,
            B = b,
            ControlA = a,
            ControlB = b,
            AngleA = angleA,
            AngleB = angleB,
            ForkOffsetA = forkOffset,
            ForkOffsetB = forkOffset,
            ActiveA = activeFork,
            ActiveB = activeFork,
            Duration = duration,
            Kind = kind,
            HasJointPose = true,
            J2A = j2A,
            J3A = j3A,
            J4A = j4A,
            J2B = j2B,
            J3B = j3B,
            J4B = j4B,
        };
    }

    private static void FinalizeLeg(MotionLeg leg)
    {
        leg.Duration = 0f;
        foreach (PathSegment segment in leg.Segments)
            leg.Duration += segment.Duration;
    }

    #endregion

    #region Sampling and IK application

    private MotionSample SampleLeg(MotionLeg leg, float normalizedT)
    {
        if (leg.Segments.Count == 0)
            return new MotionSample(BaseOrigin.GlobalPosition + Vector2.Right * HomeRadius, 0f, ForkOffsetY(ForkId.B), ForkId.B, SegmentKind.Radial);

        float totalDuration = Mathf.Max(leg.Duration, 0.001f);
        float time = Mathf.Clamp(normalizedT, 0f, 1f) * totalDuration;

        for (int i = 0; i < leg.Segments.Count; i++)
        {
            PathSegment segment = leg.Segments[i];
            if (time <= segment.Duration || i == leg.Segments.Count - 1)
                return SampleSegment(segment, Ease(time / Mathf.Max(segment.Duration, 0.001f)));

            time -= segment.Duration;
        }

        return SampleSegment(leg.Segments[leg.Segments.Count - 1], 1f);
    }

    private MotionSample SampleSegment(PathSegment segment, float t)
    {
        Vector2 target = segment.UseBezier
            ? CubicBezier(segment.A, segment.ControlA, segment.ControlB, segment.B, t)
            : segment.A.Lerp(segment.B, t);
        float angle = Mathf.LerpAngle(segment.AngleA, segment.AngleB, t);
        float forkOffset = Mathf.Lerp(segment.ForkOffsetA, segment.ForkOffsetB, t);
        ForkId activeFork = t < 0.5f ? segment.ActiveA : segment.ActiveB;

        if (segment.Kind == SegmentKind.ForkSwitch)
        {
            float switchCurve = Mathf.Sin(t * Mathf.Pi);
            angle += Mathf.DegToRad(_plannedYawBias) * switchCurve;
        }

        if (segment.HasJointPose)
        {
            return new MotionSample(
                target,
                angle,
                forkOffset,
                activeFork,
                segment.Kind,
                Mathf.Lerp(segment.J2A, segment.J2B, t),
                Mathf.Lerp(segment.J3A, segment.J3B, t),
                Mathf.Lerp(segment.J4A, segment.J4B, t));
        }

        return new MotionSample(target, angle, forkOffset, activeFork, segment.Kind);
    }

    private void ApplyHomePose()
    {
        if (_legs.Count == 0 || _legs[0].Segments.Count == 0)
            return;

        ApplySample(SampleLeg(_legs[0], 0f), true);
    }

    private void ApplySample(MotionSample sample, bool resetIkBranch = false)
    {
        if (sample.HasJointPose)
        {
            _j2 = sample.J2;
            _j3 = sample.J3;
            _j4 = sample.J4;
        }
        else
        {
            SolveIkForForkOffset(sample.ForkOffsetY, sample.Target, AngleToVector(sample.ToolAngle), resetIkBranch, out _j2, out _j3, out _j4);
        }

        Joint2.Rotation = _j2;
        Joint3.Rotation = _j3;
        Joint4.Rotation = _j4;
    }

    private void SolveIkForFork(ForkId fork, Vector2 targetGlobal, Vector2 toolDir, bool resetIkBranch, out float theta1, out float theta2, out float theta3)
    {
        SolveIkForForkOffset(ForkOffsetY(fork), targetGlobal, toolDir, resetIkBranch, out theta1, out theta2, out theta3);
    }

    private void SolveIkForForkOffset(float forkOffsetY, Vector2 targetGlobal, Vector2 toolDir, bool resetIkBranch, out float theta1, out float theta2, out float theta3)
    {
        Vector2 basePos = Joint2.GlobalPosition;
        float toolAngle = toolDir.Angle();
        Vector2 wrist = targetGlobal - Rotate(ToolLocalOffset(forkOffsetY), toolAngle);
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

        float cosBend = (dist * dist - Link1Length * Link1Length - Link2Length * Link2Length) / (2f * Link1Length * Link2Length);
        float bendAbs = Mathf.Acos(Mathf.Clamp(cosBend, -1f, 1f));

        if (resetIkBranch)
        {
            ComputeIkCandidate(bendAbs * _preferredBendSign, toWrist, toolAngle, out theta1, out theta2, out theta3);
            return;
        }

        SolveContinuousIk(bendAbs, toWrist, toolAngle, out theta1, out theta2, out theta3);
    }

    private void SolveContinuousIk(float bendAbs, Vector2 toWrist, float toolAngle, out float theta1, out float theta2, out float theta3)
    {
        float bestScore = float.PositiveInfinity;
        float bestTheta1 = _j2;
        float bestTheta2 = _j3;
        float bestTheta3 = _j4;
        float twoPi = Mathf.Pi * 2f;

        for (int sign = -1; sign <= 1; sign += 2)
        {
            for (int turn = -2; turn <= 2; turn++)
            {
                float bend = sign * bendAbs + turn * twoPi;
                ComputeIkCandidateRaw(bend, toWrist, toolAngle, out float c1, out float c2, out float c3);
                c1 = UnwrapNear(_j2, c1);
                c2 = UnwrapNear(_j3, c2);
                c3 = UnwrapNear(_j4, toolAngle - c1 - c2);
                float score = Mathf.Abs(c1 - _j2) + Mathf.Abs(c2 - _j3) + Mathf.Abs(c3 - _j4);
                if (PhysicalBendSign(bend) != _preferredBendSign)
                    score += 0.01f;

                if (score < bestScore)
                {
                    bestScore = score;
                    bestTheta1 = c1;
                    bestTheta2 = c2;
                    bestTheta3 = c3;
                }
            }
        }

        theta1 = bestTheta1;
        theta2 = bestTheta2;
        theta3 = bestTheta3;
    }

    private void ComputeIkCandidateRaw(float bend, Vector2 toWrist, float toolAngle, out float theta1, out float theta2, out float theta3)
    {
        float alpha = toWrist.Angle();
        float beta = Mathf.Atan2(Link2Length * Mathf.Sin(bend), Link1Length + Link2Length * Mathf.Cos(bend));
        theta1 = alpha - beta;
        theta2 = bend;
        theta3 = toolAngle - theta1 - theta2;
    }

    private void ComputeIkCandidate(float bend, Vector2 toWrist, float toolAngle, out float theta1, out float theta2, out float theta3)
    {
        ComputeIkCandidateRaw(bend, toWrist, toolAngle, out theta1, out theta2, out theta3);
        theta1 = WrapAngle(theta1);
        theta2 = WrapAngle(theta2);
        theta3 = WrapAngle(theta3);
    }

    private void SelectBendPreferenceForHome(float forkOffsetY, Vector2 home, Vector2 toolDir)
    {
        Vector2 basePos = Joint2.GlobalPosition;
        float toolAngle = toolDir.Angle();
        Vector2 wrist = home - Rotate(ToolLocalOffset(forkOffsetY), toolAngle);
        Vector2 toWrist = wrist - basePos;
        float dist = Mathf.Clamp(toWrist.Length(), Mathf.Abs(Link1Length - Link2Length) + 0.5f, Link1Length + Link2Length - 0.5f);
        float cosBend = (dist * dist - Link1Length * Link1Length - Link2Length * Link2Length) / (2f * Link1Length * Link2Length);
        float bendAbs = Mathf.Acos(Mathf.Clamp(cosBend, -1f, 1f));
        float positive = HomeBendScore(1, bendAbs, toWrist, toolAngle);
        float negative = HomeBendScore(-1, bendAbs, toWrist, toolAngle);
        _preferredBendSign = positive <= negative ? 1 : -1;
    }

    private float HomeBendScore(int sign, float bendAbs, Vector2 toWrist, float toolAngle)
    {
        ComputeIkCandidate(bendAbs * sign, toWrist, toolAngle, out float theta1, out float theta2, out float theta3);
        float score = Mathf.Abs(AngleDelta(_j2, theta1)) + Mathf.Abs(AngleDelta(_j3, theta2)) + Mathf.Abs(AngleDelta(_j4, theta3));
        if (sign != _preferredBendSign)
            score += 25f;
        return score;
    }

    #endregion

    #region Avoidance and diagnostics

    private bool ValidateAllLegs(bool emitWarning)
    {
        foreach (MotionLeg leg in _legs)
        {
            if (!ValidateInactiveForkClearance(leg, emitWarning))
                return false;
        }

        return true;
    }

    private bool ValidateInactiveForkClearance(MotionLeg leg, bool emitWarning)
    {
        foreach (PathSegment segment in leg.Segments)
        {
            const int steps = 32;
            for (int i = 0; i <= steps; i++)
            {
                float t = i / (float)steps;
                MotionSample sample = SampleSegment(segment, Ease(t));
                ForkId inactive = OtherFork(sample.ActiveFork);
                if (ForkIntersectsStationMouth(sample, inactive))
                {
                    if (emitWarning && PlannerWarningsEnabled && !_lastWarningWasAvoidance)
                    {
                        _lastWarningWasAvoidance = true;
                        GD.PushWarning(
                            "[DualForkAvoidanceWarning] inactive fork enters station mouth. " +
                            $"leg={LegName(leg.Kind)}, segment={SegmentName(segment.Kind)}, active={ActiveForkName(sample.ActiveFork)}, inactive={ActiveForkName(inactive)}, target={FormatVector(sample.Target)}"
                        );
                    }
                    return false;
                }
            }
        }

        return true;
    }

    private bool ForkIntersectsStationMouth(MotionSample sample, ForkId fork)
    {
        Vector2 pickup = ForkPickupFromSample(sample, fork);
        Vector2 tip = ForkTipFromSample(sample, fork);
        Vector2 heel = ForkRootFromSample(sample, fork);
        return IsInStationMouth(pickup) || IsInStationMouth(tip) || IsInStationMouth(heel);
    }

    private bool IsInStationMouth(Vector2 globalPoint)
    {
        Vector2 delta = globalPoint - _targetGlobal;
        float along = delta.Dot(_motionDir);
        float lateral = delta.Dot(_sideTangent);
        return along >= -StationMouthDepth * 0.35f &&
               along <= StationMouthDepth &&
               Mathf.Abs(lateral) <= StationMouthWidth * 0.5f;
    }

    private void StretchLegDurationsForJointSpeed()
    {
        float savedJ2 = _j2;
        float savedJ3 = _j3;
        float savedJ4 = _j4;

        foreach (MotionLeg leg in _legs)
        {
            foreach (PathSegment segment in leg.Segments)
            {
                float required = EstimateRequiredDuration(segment, false);
                required = Mathf.Max(required, EstimateRequiredDuration(segment, true));
                if (required > segment.Duration)
                    segment.Duration = required;
            }
            FinalizeLeg(leg);
        }

        _j2 = savedJ2;
        _j3 = savedJ3;
        _j4 = savedJ4;
    }

    private float EstimateRequiredDuration(PathSegment segment, bool reverse)
    {
        const int samples = 128;
        MotionSample start = SampleSegment(segment, reverse ? 1f : 0f);
        ApplySampleForEstimate(start, true);
        float prevJ2 = _j2;
        float prevJ3 = _j3;
        float prevJ4 = _j4;
        float peak = 0f;

        for (int i = 1; i <= samples; i++)
        {
            float u = i / (float)samples;
            float t = reverse ? 1f - u : u;
            ApplySampleForEstimate(SampleSegment(segment, Ease(t)));
            float scale = samples;
            float j2Speed = Mathf.Abs(AngleDelta(prevJ2, _j2)) * scale * 180f / Mathf.Pi;
            float j3Speed = Mathf.Abs(AngleDelta(prevJ3, _j3)) * scale * 180f / Mathf.Pi;
            float j4Speed = Mathf.Abs(AngleDelta(prevJ4, _j4)) * scale * 180f / Mathf.Pi;
            peak = Mathf.Max(peak, Mathf.Max(j2Speed, Mathf.Max(j3Speed, j4Speed)));
            prevJ2 = _j2;
            prevJ3 = _j3;
            prevJ4 = _j4;
        }

        return peak / Mathf.Max(CurrentMotionSpeed(), 0.001f) * 1.5f;
    }

    private void ApplySampleForEstimate(MotionSample sample, bool reset = false)
    {
        if (sample.HasJointPose)
        {
            _j2 = sample.J2;
            _j3 = sample.J3;
            _j4 = sample.J4;
            return;
        }

        SolveIkForForkOffset(sample.ForkOffsetY, sample.Target, AngleToVector(sample.ToolAngle), reset, out _j2, out _j3, out _j4);
    }

    private void SeedJointVelocityMonitor()
    {
        _lastMonitorJ2 = _j2;
        _lastMonitorJ3 = _j3;
        _lastMonitorJ4 = _j4;
        _jointVelocityMonitorReady = true;
    }

    private void ResetJointVelocityMonitor()
    {
        _jointVelocityMonitorReady = false;
        _lastMonitorJ2 = _j2;
        _lastMonitorJ3 = _j3;
        _lastMonitorJ4 = _j4;
    }

    private void CheckJointVelocity(float dt, MotionSample sample, float pathT)
    {
        if (!JointVelocityWarningsEnabled || dt <= 0.0001f)
        {
            SeedJointVelocityMonitor();
            return;
        }

        if (!_jointVelocityMonitorReady)
        {
            SeedJointVelocityMonitor();
            return;
        }

        float j2Speed = Mathf.Abs(AngleDelta(_lastMonitorJ2, _j2)) / dt * 180f / Mathf.Pi;
        float j3Speed = Mathf.Abs(AngleDelta(_lastMonitorJ3, _j3)) / dt * 180f / Mathf.Pi;
        float j4Speed = Mathf.Abs(AngleDelta(_lastMonitorJ4, _j4)) / dt * 180f / Mathf.Pi;
        float limit = CurrentMotionSpeed();

        if (j2Speed > limit || j3Speed > limit || j4Speed > limit)
        {
            GD.PushWarning(
                "[JointVelocityWarning] dual-fork joint angular speed exceeds limit. " +
                $"limit={limit:F1}deg/s, leg={LegName(CurrentLegKind())}, segment={SegmentName(sample.Kind)}, pathT={pathT:F3}, " +
                $"speeds=J2:{j2Speed:F1},J3:{j3Speed:F1},J4:{j4Speed:F1}, active={ActiveForkName(sample.ActiveFork)}, target={FormatVector(sample.Target)}"
            );
        }

        SeedJointVelocityMonitor();
    }

    #endregion

    #region Visuals

    private void RefreshWafers()
    {
        PlaceWafer(StationWafer, _stationWaferLocation, new Color(0.45f, 0.58f, 1f, 0.95f));
        PlaceWafer(ForkAWafer, _forkAWaferLocation, new Color(0.45f, 1f, 0.72f, 0.95f));
        PlaceWafer(ForkBWafer, _forkBWaferLocation, new Color(1f, 0.75f, 0.35f, 0.95f));
    }

    private void PlaceWafer(Sprite2D wafer, WaferLocation location, Color color)
    {
        if (wafer == null)
            return;

        wafer.Modulate = color;
        wafer.Visible = location != WaferLocation.Hidden;
        if (!wafer.Visible)
            return;

        if (location == WaferLocation.Station)
        {
            wafer.GlobalPosition = _targetGlobal;
            wafer.GlobalRotation = 0f;
        }
        else if (location == WaferLocation.ForkA)
        {
            wafer.GlobalPosition = PickupGlobalPosition(ForkId.A);
            wafer.GlobalRotation = EndEffector.GlobalRotation;
        }
        else if (location == WaferLocation.ForkB)
        {
            wafer.GlobalPosition = PickupGlobalPosition(ForkId.B);
            wafer.GlobalRotation = EndEffector.GlobalRotation;
        }
    }

    private void RefreshForkVisuals(ForkId activeFork)
    {
        UpdateForkSpriteOffsets();

        if (ForkA != null)
            ForkA.Modulate = activeFork == ForkId.A ? new Color(0.45f, 1f, 0.72f, 1f) : new Color(0.45f, 1f, 0.72f, 0.55f);
        if (ForkB != null)
            ForkB.Modulate = activeFork == ForkId.B ? new Color(1f, 0.72f, 0.3f, 1f) : new Color(1f, 0.72f, 0.3f, 0.55f);
    }

    private void UpdateForkSpriteOffsets()
    {
        if (ForkA != null)
            ForkA.Position = new Vector2(0f, ForkOffsetY(ForkId.A));
        if (ForkB != null)
            ForkB.Position = new Vector2(0f, ForkOffsetY(ForkId.B));
    }

    private void UpdateStationVisual()
    {
        if (StationVisual == null)
            return;

        float halfDepth = 70f;
        if (StationVisual.Texture != null)
        {
            Vector2 size = StationVisual.Texture.GetSize();
            float rotationOffset = Mathf.Abs(Mathf.PosMod(StationVisualRotationOffsetDeg, 180f));
            bool quarterTurn = Mathf.Abs(rotationOffset - 90f) < 0.01f;
            halfDepth = (quarterTurn ? size.Y * Mathf.Abs(StationVisual.Scale.Y) : size.X * Mathf.Abs(StationVisual.Scale.X)) * 0.5f;
        }

        StationVisual.GlobalPosition = _targetGlobal + _motionDir * Mathf.Max(0f, halfDepth - StationMouthInset);
        StationVisual.GlobalRotation = _motionDir.Angle() + Mathf.DegToRad(StationVisualRotationOffsetDeg);
        StationVisual.Modulate = new Color(1f, 0.77f, 0.35f, 0.62f);
    }

    private void DrawPathPreview()
    {
        foreach (MotionLeg leg in _legs)
        {
            foreach (PathSegment segment in leg.Segments)
            {
                Vector2 prev = ToLocal(SampleSegment(segment, 0f).Target);
                for (int i = 1; i <= 28; i++)
                {
                    float t = i / 28f;
                    Vector2 cur = ToLocal(SampleSegment(segment, Ease(t)).Target);
                    DrawLine(prev, cur, SegmentColor(segment.Kind), 4f);
                    prev = cur;
                }
            }
        }
    }

    private void DrawStationMouth()
    {
        Vector2 a = ToLocal(_targetGlobal + _motionDir * StationMouthDepth + _sideTangent * StationMouthWidth * 0.5f);
        Vector2 b = ToLocal(_targetGlobal + _motionDir * StationMouthDepth - _sideTangent * StationMouthWidth * 0.5f);
        Vector2 c = ToLocal(_targetGlobal - _motionDir * StationMouthDepth * 0.35f - _sideTangent * StationMouthWidth * 0.5f);
        Vector2 d = ToLocal(_targetGlobal - _motionDir * StationMouthDepth * 0.35f + _sideTangent * StationMouthWidth * 0.5f);
        Color color = _avoidanceViolation ? new Color(1f, 0.18f, 0.16f, 0.5f) : new Color(0.4f, 0.4f, 0.4f, 0.5f);
        DrawColoredPolygon(new[] { a, b, c, d }, color);
        DrawLine(a, b, new Color(1f, 1f, 1f, 0.35f), 2f);
        DrawLine(b, c, new Color(1f, 1f, 1f, 0.35f), 2f);
        DrawLine(c, d, new Color(1f, 1f, 1f, 0.35f), 2f);
        DrawLine(d, a, new Color(1f, 1f, 1f, 0.35f), 2f);
    }

    #endregion

    #region Geometry helpers

    private void ClampParameters()
    {
        ForkPitch = Mathf.Clamp(ForkPitch, 80f, 160f);
        SwitchClearanceDistance = Mathf.Clamp(SwitchClearanceDistance, 100f, 220f);
        AvoidanceYawDeg = Mathf.Clamp(AvoidanceYawDeg, 0f, 12f);
        MotionSpeedDegPerSecond = Mathf.Clamp(MotionSpeedDegPerSecond, 15f, 90f);
        _axisDistance = Mathf.Clamp(_axisDistance, 350f, MaxEndReach() - 12f);
        float maxOffsetByReach = Mathf.Sqrt(Mathf.Max(0f, MaxEndReach() * MaxEndReach() - _axisDistance * _axisDistance)) - 8f;
        float maxOffset = Mathf.Clamp(maxOffsetByReach, 0f, 220f);
        _lateralOffset = Mathf.Clamp(_lateralOffset, -maxOffset, maxOffset);
        float maxStroke = Mathf.Max(80f, _axisDistance - HomeRadius - 45f);
        _inlineStroke = Mathf.Clamp(_inlineStroke, 80f, Mathf.Min(230f, maxStroke));
    }

    private float CurrentMotionSpeed()
    {
        return Mathf.Clamp(MotionSpeedDegPerSecond, 15f, 90f);
    }

    private float CurrentSwitchClearance()
    {
        return Mathf.Clamp(SwitchClearanceDistance, 100f, 220f);
    }

    private float CurrentInlineStrokeForPlanning()
    {
        float inactiveTipClearance = StationMouthDepth * 0.35f + Mathf.Max(0f, ForkTipExtraLocal.X) + ForkPitch * 0.45f + 20f;
        return Mathf.Max(_inlineStroke, inactiveTipClearance);
    }

    private float CurrentAvoidanceYaw()
    {
        return Mathf.Clamp(AvoidanceYawDeg, 0f, 12f);
    }

    private float ScaledDuration(float baseDuration)
    {
        return Mathf.Max(0.001f, baseDuration * (90f / CurrentMotionSpeed()));
    }

    private float ForkOffsetY(ForkId fork)
    {
        return fork == ForkId.A ? -ForkPitch * 0.5f : ForkPitch * 0.5f;
    }

    private float ForkOffsetYFromLocation(WaferLocation location)
    {
        return location == WaferLocation.ForkA ? ForkOffsetY(ForkId.A) : ForkOffsetY(ForkId.B);
    }

    private Vector2 ToolLocalOffset(ForkId fork)
    {
        return ToolLocalOffset(ForkOffsetY(fork));
    }

    private Vector2 ToolLocalOffset(float forkOffsetY)
    {
        if (EndEffector != null && EndEffector.Position.LengthSquared() > 0.001f)
            return EndEffector.Position + PickupLocalOffset + Vector2.Down * forkOffsetY;

        return Vector2.Right * ToolLength + Vector2.Down * forkOffsetY;
    }

    private Vector2 PickupGlobalPosition(ForkId fork)
    {
        if (EndEffector == null)
            return _targetGlobal;

        return EndEffector.GlobalPosition + Rotate(PickupLocalOffset + Vector2.Down * ForkOffsetY(fork), EndEffector.GlobalRotation);
    }

    private Vector2 ForkPickupFromSample(MotionSample sample, ForkId fork)
    {
        Vector2 root = EndEffectorRootFromSample(sample);
        return root + Rotate(PickupLocalOffset + Vector2.Down * ForkOffsetY(fork), sample.ToolAngle);
    }

    private Vector2 ForkTipFromSample(MotionSample sample, ForkId fork)
    {
        Vector2 root = EndEffectorRootFromSample(sample);
        return root + Rotate(PickupLocalOffset + ForkTipExtraLocal + Vector2.Down * ForkOffsetY(fork), sample.ToolAngle);
    }

    private Vector2 ForkRootFromSample(MotionSample sample, ForkId fork)
    {
        Vector2 root = EndEffectorRootFromSample(sample);
        return root + Rotate(Vector2.Down * ForkOffsetY(fork), sample.ToolAngle);
    }

    private Vector2 EndEffectorRootFromSample(MotionSample sample)
    {
        return sample.Target - Rotate(PickupLocalOffset + Vector2.Down * sample.ForkOffsetY, sample.ToolAngle);
    }

    private Vector2 ComputeForkPickupPosition(float forkOffsetY, float j2, float j3, float j4, Vector2 basePos)
    {
        float toolAngle = j2 + j3 + j4;
        Vector2 joint3Pos = basePos + AngleToVector(j2) * Link1Length;
        Vector2 joint4Pos = joint3Pos + AngleToVector(j2 + j3) * Link2Length;
        return joint4Pos + Rotate(ToolLocalOffset(forkOffsetY), toolAngle);
    }

    private float MaxEndReach()
    {
        return Link1Length + Link2Length + ToolLocalOffset(ForkId.A).Length();
    }

    private float SmoothRadialTargetRadius(float reachableRadius, float requestedRadius)
    {
        float minRadius = HomeRadius + 35f;
        float toolRadius = Mathf.Max(ToolLocalOffset(ForkId.A).Length(), ToolLocalOffset(ForkId.B).Length());
        float beforeSingularity = Mathf.Max(minRadius, toolRadius - WristSingularityMargin);
        float afterSingularity = toolRadius + WristSingularityMargin;
        float radius = Mathf.Clamp(requestedRadius, minRadius, reachableRadius);

        if (reachableRadius >= afterSingularity)
            return Mathf.Clamp(Mathf.Max(radius, afterSingularity), minRadius, reachableRadius);

        if (radius > beforeSingularity && radius < afterSingularity)
            return Mathf.Clamp(beforeSingularity, minRadius, reachableRadius);

        return radius;
    }

    private float FindRadialExtensionParameter(float forkOffsetY, float homeJ2, float homeJ3, float homeJ4, Vector2 radialDir, float targetRadius, Vector2 basePos)
    {
        float bestS = 0f;
        float bestDiff = float.MaxValue;
        float previousS = 0f;
        const float step = 0.02f;

        for (int i = 0; i < 600; i++)
        {
            float s = i * step;
            float radialDist = RadialDistanceAt(forkOffsetY, homeJ2, homeJ3, homeJ4, s, radialDir, basePos);
            float diff = Mathf.Abs(radialDist - targetRadius);
            if (diff < bestDiff)
            {
                bestDiff = diff;
                bestS = s;
            }

            if (radialDist >= targetRadius)
            {
                bestS = RefineRadialExtensionParameter(forkOffsetY, homeJ2, homeJ3, homeJ4, previousS, s, targetRadius, radialDir, basePos);
                break;
            }

            previousS = s;
        }

        return bestS;
    }

    private float RefineRadialExtensionParameter(float forkOffsetY, float homeJ2, float homeJ3, float homeJ4, float lowS, float highS, float targetRadius, Vector2 radialDir, Vector2 basePos)
    {
        for (int i = 0; i < 18; i++)
        {
            float midS = (lowS + highS) * 0.5f;
            float midRadius = RadialDistanceAt(forkOffsetY, homeJ2, homeJ3, homeJ4, midS, radialDir, basePos);
            if (midRadius < targetRadius)
                lowS = midS;
            else
                highS = midS;
        }

        return (lowS + highS) * 0.5f;
    }

    private float RadialDistanceAt(float forkOffsetY, float homeJ2, float homeJ3, float homeJ4, float s, Vector2 radialDir, Vector2 basePos)
    {
        Vector2 pos = ComputeForkPickupPosition(forkOffsetY, homeJ2 + s, homeJ3 - 2f * s, homeJ4 + s, basePos);
        return (pos - basePos).Dot(radialDir);
    }

    private void UpdateBendPreference()
    {
        float sideOfApproach = Cross(_motionDir, SafeNormalize(_targetOffset, _motionDir));
        if (Mathf.Abs(sideOfApproach) > 0.001f)
            _preferredBendSign = sideOfApproach >= 0f ? 1 : -1;
    }

    private void BuildStableBezierControls(Vector2 a, Vector2 b, Vector2 tangentA, Vector2 tangentB, out Vector2 controlA, out Vector2 controlB)
    {
        float chord = (b - a).Length();
        if (chord <= 0.001f)
        {
            controlA = a;
            controlB = b;
            return;
        }

        tangentA = SafeNormalize(tangentA, b - a);
        tangentB = SafeNormalize(tangentB, b - a);
        float handle = Mathf.Min(chord * 0.42f, chord * 0.62f);
        float minHandle = Mathf.Max(8f, chord * 0.08f);

        for (int i = 0; i < 10; i++)
        {
            Vector2 candidateA = a + tangentA * handle;
            Vector2 candidateB = b - tangentB * handle;
            if (BezierCurvatureSignIsStable(a, candidateA, candidateB, b))
            {
                controlA = candidateA;
                controlB = candidateB;
                return;
            }

            handle *= 0.78f;
            if (handle < minHandle)
                break;
        }

        controlA = a + tangentA * minHandle;
        controlB = b - tangentB * minHandle;
    }

    private static bool BezierCurvatureSignIsStable(Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3)
    {
        int observedSign = 0;
        for (int i = 1; i < 32; i++)
        {
            float t = i / 32f;
            float value = Cross(CubicBezierDerivative(p0, p1, p2, p3, t), CubicBezierSecondDerivative(p0, p1, p2, p3, t));
            if (Mathf.Abs(value) < 0.0001f)
                continue;

            int sign = Math.Sign(value);
            if (observedSign == 0)
            {
                observedSign = sign;
                continue;
            }

            if (sign != observedSign)
                return false;
        }

        return true;
    }

    #endregion

    #region Static helpers

    private LegKind CurrentLegKind()
    {
        return _legIndex >= 0 && _legIndex < _legs.Count ? _legs[_legIndex].Kind : LegKind.PickExtend;
    }

    private ForkId CurrentActiveFork()
    {
        if (_runMode == RunMode.Idle || _legIndex < 0 || _legIndex >= _legs.Count)
            return ForkId.B;

        return SampleLeg(_legs[_legIndex], Mathf.Clamp(_legTime / Mathf.Max(_legs[_legIndex].Duration, 0.001f), 0f, 1f)).ActiveFork;
    }

    private static ForkId OtherFork(ForkId fork)
    {
        return fork == ForkId.A ? ForkId.B : ForkId.A;
    }

    private static Vector2 SideDirection(StationSide side)
    {
        return side switch
        {
            StationSide.Right => Vector2.Right,
            StationSide.Top => Vector2.Up,
            StationSide.Left => Vector2.Left,
            StationSide.Bottom => Vector2.Down,
            _ => Vector2.Right
        };
    }

    private static Vector2 SideTangent(StationSide side)
    {
        return side is StationSide.Right or StationSide.Left ? Vector2.Down : Vector2.Right;
    }

    private static string SideName(StationSide side)
    {
        return side switch
        {
            StationSide.Right => "Right +X",
            StationSide.Top => "Top -Y",
            StationSide.Left => "Left -X",
            StationSide.Bottom => "Bottom +Y",
            _ => "Right +X"
        };
    }

    private static string ActiveForkName(ForkId fork)
    {
        return fork == ForkId.A ? "ForkA" : "ForkB";
    }

    private static string LegName(LegKind kind)
    {
        return kind switch
        {
            LegKind.PickExtend => "Pick extend",
            LegKind.PickRetractToSwitch => "Pick retract to switch",
            LegKind.ForkSwitch => "Fork switch",
            LegKind.PlaceExtend => "Place extend",
            LegKind.PlaceRetract => "Place retract",
            _ => "Idle"
        };
    }

    private static string EventName(LegEvent legEvent)
    {
        return legEvent switch
        {
            LegEvent.PickStationWafer => "Pick wafer",
            LegEvent.PlaceForkAWafer => "Place wafer",
            _ => "Dwell"
        };
    }

    private static string SegmentName(SegmentKind kind)
    {
        return kind switch
        {
            SegmentKind.Radial => "Radial",
            SegmentKind.BezierTransition => "Bezier transition",
            SegmentKind.Inline => "Inline",
            SegmentKind.ForkSwitch => "Fork switch",
            _ => "Segment"
        };
    }

    private static Color SegmentColor(SegmentKind kind)
    {
        return kind switch
        {
            SegmentKind.Radial => new Color(0.22f, 0.9f, 0.55f, 0.82f),
            SegmentKind.BezierTransition => new Color(1f, 0.78f, 0.18f, 0.9f),
            SegmentKind.Inline => new Color(0.3f, 0.7f, 1f, 0.88f),
            SegmentKind.ForkSwitch => new Color(1f, 0.42f, 0.86f, 0.9f),
            _ => new Color(0.8f, 0.8f, 0.8f, 0.8f)
        };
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

    private static float AngleDelta(float from, float to)
    {
        return WrapAngle(to - from);
    }

    private static float UnwrapNear(float reference, float angle)
    {
        return reference + AngleDelta(reference, angle);
    }

    private static int PhysicalBendSign(float bend)
    {
        float sine = Mathf.Sin(bend);
        if (Mathf.Abs(sine) > 0.0001f)
            return sine >= 0f ? 1 : -1;
        return bend >= 0f ? 1 : -1;
    }

    private static float Cross(Vector2 a, Vector2 b)
    {
        return a.X * b.Y - a.Y * b.X;
    }

    private static Vector2 CubicBezier(Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, float t)
    {
        t = Mathf.Clamp(t, 0f, 1f);
        float u = 1f - t;
        return p0 * (u * u * u) + p1 * (3f * u * u * t) + p2 * (3f * u * t * t) + p3 * (t * t * t);
    }

    private static Vector2 CubicBezierDerivative(Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, float t)
    {
        t = Mathf.Clamp(t, 0f, 1f);
        float u = 1f - t;
        return (p1 - p0) * (3f * u * u) + (p2 - p1) * (6f * u * t) + (p3 - p2) * (3f * t * t);
    }

    private static Vector2 CubicBezierSecondDerivative(Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, float t)
    {
        t = Mathf.Clamp(t, 0f, 1f);
        return (p2 - p1 * 2f + p0) * (6f * (1f - t)) + (p3 - p2 * 2f + p1) * (6f * t);
    }

    private static string FormatVector(Vector2 v)
    {
        return $"({v.X:F1}, {v.Y:F1})";
    }

    #endregion
}
