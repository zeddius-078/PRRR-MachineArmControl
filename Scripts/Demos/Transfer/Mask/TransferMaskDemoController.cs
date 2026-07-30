using Godot;
using System;
using System.Collections.Generic;

public partial class TransferMaskDemoController : Node2D
{
    [ExportGroup("Arm 1 - X moving base")]
    [Export] public Node2D Arm1BaseMover { get; set; }
    [Export] public Node2D Arm1BaseOrigin { get; set; }
    [Export] public Node2D Arm1Joint2 { get; set; }
    [Export] public Node2D Arm1Joint3 { get; set; }
    [Export] public Node2D Arm1Joint4 { get; set; }
    [Export] public Node2D Arm1EndEffector { get; set; }

    [ExportGroup("Arm 1 base axis calibration")]
    [Export] public Marker2D Arm1DockA { get; set; }
    [Export] public Marker2D Arm1DockB { get; set; }
    [Export(PropertyHint.Range, "0.01,10,0.01")]
    public float Arm1BaseAxisTolerance { get; set; } = 0.5f;

    [ExportGroup("Arm 1 park pose calibration")]
    [Export] public Marker2D Arm1ParkTcpA { get; set; }
    [Export] public Marker2D Arm1ParkDirectionA { get; set; }
    [Export] public Marker2D Arm1ParkTcpB { get; set; }
    [Export] public Marker2D Arm1ParkDirectionB { get; set; }
    [Export(PropertyHint.Range, "-1,1,2")]
    public int Arm1ParkBendSign { get; set; } = 1;
    [Export] public float Arm1ParkDirectionToleranceDegrees { get; set; } = 1f;
    [Export(PropertyHint.Range, "0.1,120,0.1")]
    public float Arm1GlobalDefaultIdleDelay { get; set; } = 8f;

    [ExportGroup("Arm 1 action zero calibration")]
    [Export] public Marker2D Arm1ActionZeroTcpReference { get; set; }
    [Export] public Marker2D Arm1ActionZeroDirectionReference { get; set; }
    [Export(PropertyHint.Range, "0.01,2,0.01")]
    public float Arm1ActionZeroJointToleranceDegrees { get; set; } = 0.1f;
    [Export] public Arm1HomeTransferMode Arm1HomeTransferMode { get; set; } =
        global::Arm1HomeTransferMode.ConstrainedActionZero;

    [ExportGroup("Arm 1 station motion")]
    [Export] public float Arm1CenterLineTolerance { get; set; } = 8f;
    [Export] public float Arm1RadialClearance { get; set; } = 35f;
    [Export] public float Arm1TransitionTrimDistance { get; set; } = 24f;
    [Export(PropertyHint.Range, "0.15,0.75,0.01")]
    public float Arm1BezierHandleRatio { get; set; } = 0.42f;
    [Export] public float Arm1WristSingularityMargin { get; set; } = 20f;
    [Export(PropertyHint.Range, "1,170,1")]
    public float Arm1MaxRadialJointTravelDegrees { get; set; } = 85f;
    [Export(PropertyHint.Range, "50,1200,10")]
    public float Arm1EndEffectorSpeedPxPerSecond { get; set; } = 110f;
    [Export(PropertyHint.Range, "0.02,0.50,0.01")]
    public float Arm1MotionRampDuration { get; set; } = 0.08f;

    [ExportGroup("Arm 2 - fixed chamber center")]
    [Export] public Node2D Arm2BaseOrigin { get; set; }
    [Export] public Node2D Arm2Joint2 { get; set; }
    [Export] public Node2D Arm2Joint3 { get; set; }
    [Export] public Node2D Arm2Joint4 { get; set; }
    [Export] public Node2D Arm2EndEffector { get; set; }
    [Export] public Marker2D Arm2ActionZeroTcp { get; set; }
    [Export(PropertyHint.Range, "0.001,5,0.001")]
    public float Arm2PolarInterlockTolerance { get; set; } = 0.05f;

    [ExportGroup("Arm 2 planned fold-through")]
    [Export] public bool Arm2UsePlannedFoldThrough { get; set; } = true;
    [Export(PropertyHint.Range, "0.02,0.50,0.01")]
    public float Arm2FoldThroughRampDuration { get; set; } = 0.08f;
    [Export(PropertyHint.Range, "1,90,0.1")]
    public float Arm2FoldThroughMaxJointTravelDegrees { get; set; } = 45f;
    [Export(PropertyHint.Range, "0.0001,1,0.0001")]
    public float Arm2FoldThroughEqualLinkTolerance { get; set; } = 0.01f;
    [Export(PropertyHint.Range, "0.01,2,0.01")]
    public float Arm2FoldThroughAlignmentToleranceDegrees { get; set; } = 0.1f;
    [Export(PropertyHint.Range, "0,20,0.01")]
    public float Arm2FoldThroughSingularEnterDistance { get; set; } = 0.5f;
    [Export(PropertyHint.Range, "0.01,30,0.01")]
    public float Arm2FoldThroughSingularExitDistance { get; set; } = 1f;
    [Export(PropertyHint.Range, "64,8192,64")]
    public int Arm2FoldThroughSearchSamples { get; set; } = 2048;
    [Export(PropertyHint.Range, "64,4096,64")]
    public int Arm2FoldThroughValidationSamples { get; set; } = 512;
    [Export(PropertyHint.Range, "64,4096,64")]
    public int Arm2FoldThroughArcLengthSamples { get; set; } = 512;
    [Export(PropertyHint.Range, "0.01,10,0.01")]
    public float Arm2FoldThroughRuntimeStepToleranceDegrees { get; set; } =
        0.5f;

    [ExportGroup("Shared action zero")]
    [Export] public TransferActionZeroProfile ActionZeroProfile { get; set; }
    [Export] public bool Arm2UseCompatibilityTargetBendOverride { get; set; } = true;
    [Export(PropertyHint.Range, "1,179,0.1")]
    public float Arm2CompatibilityTargetBendDegrees { get; set; } = 170f;
    [Export] public bool Arm2UseCompatibilityWristSideOverride { get; set; } = true;
    [Export]
    public TransferActionZeroWristSide Arm2CompatibilityWristSide { get; set; } =
        TransferActionZeroWristSide.Front;
    [Export(PropertyHint.Range, "0.01,2,0.01")]
    public float ActionZeroBendToleranceDegrees { get; set; } = 0.1f;

    [ExportGroup("Scene data")]
    [Export] public Node StationsRoot { get; set; }
    [Export] public Node PathsRoot { get; set; }
    [Export] public Polygon2D Arm2AllowedMotionArea { get; set; }
    [Export] public Sprite2D Wafer { get; set; }

    [ExportGroup("Routes")]
    [Export] public Godot.Collections.Array<TransferRouteDefinition> Routes { get; set; } = new();
    [Export] public int DefaultRouteIndex { get; set; }
    [Export] public bool ContinuousEnabled { get; set; } = true;

    [ExportGroup("Rig pickup binding")]
    [Export] public Vector2 PickupLocalOffset { get; set; } = new(41f, 0f);

    [ExportGroup("Path sampling")]
    [Export(PropertyHint.Range, "0.05,0.45,0.01")]
    public float CurveApproachFraction { get; set; } = 0.20f;
    [Export] public float TangentSampleDistance { get; set; } = 4f;
    [Export] public float PathEndpointTolerance { get; set; } = 2f;
    [Export] public float PathResidualTolerance { get; set; } = 2f;
    [Export] public int PathValidationSamples { get; set; } = 48;
    [Export] public float Arm2RadialTangentToleranceDegrees { get; set; } = 70f;
    [Export] public float ValidationJointStepLimitDegrees { get; set; } = 170f;

    [ExportGroup("Motion timing")]
    [Export] public float MotionSpeedDegPerSecond { get; set; } = 90f;
    [Export] public float ReferenceMotionSpeedDegPerSecond { get; set; } = 90f;
    [Export] public float ExtendToPickDuration { get; set; } = 0.65f;
    [Export] public float PickDwellDuration { get; set; } = 0.28f;
    [Export] public float RetractFromPickDuration { get; set; } = 0.55f;
    [Export] public float HomeTransferDuration { get; set; } = 1.60f;
    [Export] public float ExtendToPlaceDuration { get; set; } = 0.55f;
    [Export] public float PlaceDwellDuration { get; set; } = 0.28f;
    [Export] public float RetractFromPlaceDuration { get; set; } = 0.55f;
    [Export] public float AutoLoopDelay { get; set; } = 0.25f;

    [ExportGroup("Diagnostics")]
    [Export] public bool DebugActionZeroTransfer { get; set; }
    [Export] public bool DebugBendMetrics { get; set; }
    [Export] public bool DebugStationParameters { get; set; }

    public event Action<TransferProgressSnapshot> ProgressChanged;

    public int SelectedRouteIndex { get; private set; } = -1;
    public float Link1Length => ActionZeroProfile?.Link1Length ?? float.NaN;
    public float Link2Length => ActionZeroProfile?.Link2Length ?? float.NaN;
    public float ReachEpsilon => ActionZeroProfile?.ReachEpsilon ?? float.NaN;
    public int Arm1ActionZeroBendSign => _arm1ActionZeroSolution.BendSign;
    public float Arm1ActionZeroTargetBendDegrees =>
        Mathf.RadToDeg(_arm1ActionZeroSolution.TargetBendRadians);
    public TransferActionZeroWristSide Arm1ActionZeroExpectedWristSide =>
        _arm1ActionZeroSolution.WristSide;
    public int Arm1ActionZeroWristSideSign =>
        _arm1ActionZeroSolution.WristSideSign;
    public float Arm1ActionZeroSignedWristDistance =>
        _arm1ActionZeroSolution.SignedWristDistance;
    public int Arm2ActionZeroBendSign => _arm2ActionZeroSolution.BendSign;
    public float Arm2ActionZeroTargetBendDegrees =>
        Mathf.RadToDeg(_arm2ActionZeroSolution.TargetBendRadians);
    public TransferActionZeroWristSide Arm2ActionZeroExpectedWristSide =>
        _arm2ActionZeroSolution.WristSide;
    public int Arm2ActionZeroWristSideSign =>
        _arm2ActionZeroSolution.WristSideSign;
    public float Arm2ActionZeroSignedWristDistance =>
        _arm2ActionZeroSolution.SignedWristDistance;

    private sealed class RobotRig
    {
        public readonly TransferArmId Id;
        public readonly Node2D BaseMover;
        public readonly Node2D BaseOrigin;
        public readonly Node2D Joint2;
        public readonly Node2D Joint3;
        public readonly Node2D Joint4;
        public readonly Node2D EndEffector;
        public readonly Vector2 NominalMoverGlobal;
        public readonly Vector2 BaseOffsetFromMover;
        public float J2;
        public float J3;
        public float J4;

        public RobotRig(
            TransferArmId id,
            Node2D baseMover,
            Node2D baseOrigin,
            Node2D joint2,
            Node2D joint3,
            Node2D joint4,
            Node2D endEffector)
        {
            Id = id;
            BaseMover = baseMover;
            BaseOrigin = baseOrigin;
            Joint2 = joint2;
            Joint3 = joint3;
            Joint4 = joint4;
            EndEffector = endEffector;
            NominalMoverGlobal = baseMover?.GlobalPosition ?? baseOrigin?.GlobalPosition ?? Vector2.Zero;
            BaseOffsetFromMover = baseMover != null && baseOrigin != null
                ? baseOrigin.GlobalPosition - baseMover.GlobalPosition
                : Vector2.Zero;
        }
    }

    private readonly struct Arm1ParkPose
    {
        public readonly Vector2 MoverGlobal;
        public readonly Vector2 TcpGlobal;
        public readonly float ToolAngle;
        public readonly PlanarJointPose Joints;

        public Arm1ParkPose(
            Vector2 moverGlobal,
            Vector2 tcpGlobal,
            float toolAngle,
            PlanarJointPose joints)
        {
            MoverGlobal = moverGlobal;
            TcpGlobal = tcpGlobal;
            ToolAngle = toolAngle;
            Joints = joints;
        }
    }

    private sealed class Arm1TransferMotion
    {
        public TransferStationMotionPath SourcePath;
        public TransferStationMotionPath TargetPath;
        public TransferArm1ActionZeroPlan ActionZeroPlan;
        public bool HasConstrainedActionZeroPlan;
    }

    private readonly Dictionary<TransferStationId, TransferStationNode> _stations = new();
    private readonly List<TransferPathEdge> _pathEdges = new();
    private readonly List<StationProgressState> _progressStates = new();

    private RobotRig _arm1;
    private RobotRig _arm2;
    private TransferBaseAxis _arm1BaseAxis;
    private Arm1ParkPose _arm1ParkA;
    private Arm1ParkPose _arm1ParkB;
    private Arm1ParkPose _arm1CanonicalActionZero;
    private TransferActionZeroSolution _arm1ActionZeroSolution;
    private TransferActionZeroSolution _arm2ActionZeroSolution;
    private TransferActionZeroProfileFingerprint _actionZeroProfileFingerprint;
    private TransferActionZeroCompatibilityOverride _arm2ActionZeroCompatibility;
    private Arm1TransferMotion _arm1TransferMotion;
    private TransferArm2ActionZeroCalibration _arm2ActionZeroCalibration;
    private TransferPolarMotionPath _arm2TransferMotion;
    private TransferArm2FoldedHomeMotion _arm2FoldedHomeMotion;
    private float _arm2FoldedHomeLastElapsed = -1f;
    private bool _arm2CommandReady;
    private Vector2 _arm2LastCommandedTcp;
    private RobotRig _activeRig;
    private TransferRouteDefinition _route;
    private TransferPathEdge _activeEdge;
    private TransferStationNode _sourceStation;
    private TransferStationNode _targetStation;
    private TransferArmId _waferCarrier = TransferArmId.None;
    private TransferStationId _waferStation = TransferStationId.F01;
    private TransferExecutionPhase _phase = TransferExecutionPhase.Idle;
    private TransferPathPhase _pathPhase = TransferPathPhase.None;
    private bool _activeEdgeReverse;
    private bool _initialized;
    private bool _configurationValid;
    private bool _routeAligned;
    private bool _running;
    private bool _paused;
    private bool _cycleComplete;
    private int _sourceStepIndex;
    private float _phaseTime;
    private float _idleDelay;
    private float _arm1GlobalDefaultIdleTime;
    private bool _arm1AtGlobalDefault;
    private PlanarJointPose _arm1GlobalReturnStartJoints;
    private Vector2 _arm1GlobalReturnStartMover;
    private string _diagnostic = string.Empty;

    public override void _Ready()
    {
        _arm1 = new RobotRig(
            TransferArmId.Arm1,
            Arm1BaseMover,
            Arm1BaseOrigin,
            Arm1Joint2,
            Arm1Joint3,
            Arm1Joint4,
            Arm1EndEffector);
        _arm2 = new RobotRig(
            TransferArmId.Arm2,
            null,
            Arm2BaseOrigin,
            Arm2Joint2,
            Arm2Joint3,
            Arm2Joint4,
            Arm2EndEffector);

        if (!ValidateRequiredNodes())
        {
            ReportError("TransferMaskDemoController: required scene node bindings are missing.");
            SetProcess(false);
            EmitProgress();
            return;
        }

        CacheRigAngles(_arm1);
        CacheRigAngles(_arm2);
        DiscoverSceneData();
        _configurationValid = ValidateConfiguration(out string configurationError);
        if (!_configurationValid)
        {
            ReportError(configurationError);
            SetProcess(false);
            EmitProgress();
            return;
        }

        _initialized = true;
        SelectedRouteIndex = Mathf.Clamp(DefaultRouteIndex, 0, Routes.Count - 1);
        _route = Routes[SelectedRouteIndex];
        ResetDemo();
    }

    public override void _Process(double delta)
    {
        if (!_initialized)
            return;

        if (_paused)
        {
            EmitProgress();
            return;
        }

        if (_phase != TransferExecutionPhase.Idle &&
            !ValidateActionZeroProfileUnchanged(
                out string activeProfileError))
        {
            _running = false;
            ReportError(activeProfileError);
            EmitProgress();
            return;
        }

        float dt = (float)delta;
        if (_phase == TransferExecutionPhase.Idle)
        {
            if (_cycleComplete &&
                !ContinuousEnabled &&
                _routeAligned &&
                !_running &&
                !_arm1AtGlobalDefault)
            {
                _arm1GlobalDefaultIdleTime += dt;
                if (_arm1GlobalDefaultIdleTime >=
                    Mathf.Max(Arm1GlobalDefaultIdleDelay, 0.1f))
                {
                    BeginArm1GlobalDefaultReturn();
                }

                EmitProgress();
                return;
            }

            if (!_running || !ContinuousEnabled || !_routeAligned)
            {
                EmitProgress();
                return;
            }

            _idleDelay -= dt;
            if (_idleDelay <= 0f)
            {
                if (_cycleComplete)
                    ResetProgressForNextCycle();
                StartNextTransfer();
            }

            EmitProgress();
            return;
        }

        if (!_running)
        {
            EmitProgress();
            return;
        }

        _phaseTime += dt;
        TickTransferPhase();
        RefreshWafer();
        EmitProgress();
    }

    public bool SelectRoute(int routeIndex)
    {
        if (!_initialized || _phase != TransferExecutionPhase.Idle)
        {
            ReportError("Route changes are allowed only while the transfer state machine is idle.");
            EmitProgress();
            return false;
        }

        if (routeIndex < 0 || routeIndex >= Routes.Count)
        {
            ReportError($"Route index {routeIndex} is outside the configured route collection.");
            EmitProgress();
            return false;
        }

        SelectedRouteIndex = routeIndex;
        _route = Routes[routeIndex];
        _sourceStepIndex = 0;
        _pathPhase = _route.PhaseForTargetStep(1);
        _cycleComplete = false;
        _running = false;
        _paused = false;
        InitializeProgressStates();

        _routeAligned = _waferCarrier == TransferArmId.None &&
                        _waferStation == _route.Steps[0].Station;
        if (_routeAligned)
        {
            _progressStates[0] = StationProgressState.Completed;
            _diagnostic = string.Empty;
        }
        else
        {
            _diagnostic =
                $"Route '{_route.DisplayName}' starts at {_route.Steps[0].Station}, " +
                $"but the wafer is at {_waferStation}. Press Reset to reposition it.";
        }

        EmitProgress();
        return _routeAligned;
    }

    public void RunNext()
    {
        if (!_initialized || !_configurationValid || _phase != TransferExecutionPhase.Idle)
            return;

        if (!_routeAligned)
        {
            ReportError(
                $"Cannot run route '{_route.DisplayName}': wafer must be at {_route.Steps[0].Station}.");
            EmitProgress();
            return;
        }

        if (_cycleComplete)
            ResetProgressForNextCycle();

        _paused = false;
        _running = true;
        _idleDelay = 0f;
        StartNextTransfer();
        EmitProgress();
    }

    public void TogglePause()
    {
        if (!_initialized || _phase == TransferExecutionPhase.Idle)
            return;

        if (_paused)
            Resume();
        else
            Pause();
    }

    public void Pause()
    {
        if (!_initialized || _phase == TransferExecutionPhase.Idle || _paused)
            return;

        _paused = true;
        EmitProgress();
    }

    public void Resume()
    {
        if (!_initialized || _phase == TransferExecutionPhase.Idle || !_paused)
            return;

        _paused = false;
        EmitProgress();
    }

    public void SetContinuousEnabled(bool enabled)
    {
        ContinuousEnabled = enabled;
        if (!enabled && _phase == TransferExecutionPhase.Idle)
            _running = false;
        else if (enabled && _phase == TransferExecutionPhase.Idle && _routeAligned)
        {
            _running = true;
            _idleDelay = AutoLoopDelay;
        }

        EmitProgress();
    }

    public void ResetDemo()
    {
        if (!_initialized || _route == null)
            return;

        _phase = TransferExecutionPhase.Idle;
        _pathPhase = _route.PhaseForTargetStep(1);
        _phaseTime = 0f;
        _idleDelay = AutoLoopDelay;
        _arm1GlobalDefaultIdleTime = 0f;
        _arm1AtGlobalDefault = false;
        _sourceStepIndex = 0;
        _activeRig = null;
        _activeEdge = null;
        _sourceStation = null;
        _targetStation = null;
        _arm1TransferMotion = null;
        _arm2TransferMotion = null;
        _arm2FoldedHomeMotion = null;
        _arm2FoldedHomeLastElapsed = -1f;
        _arm2CommandReady = false;
        _waferCarrier = TransferArmId.None;
        _waferStation = _route.Steps[0].Station;
        _routeAligned = true;
        _cycleComplete = false;
        _paused = false;
        _running = ContinuousEnabled;
        _diagnostic = string.Empty;
        InitializeProgressStates();
        _progressStates[0] = StationProgressState.Completed;

        TransferStationNode resetStation = _stations[_waferStation];
        if (!TryGetArm1MoverAtStationDock(resetStation, out Vector2 resetMoverGlobal, out string resetError))
        {
            StopForArm1BaseError(
                $"Reset at station {_waferStation}",
                resetError);
            EmitProgress();
            return;
        }

        if (!TryWriteArm1BasePosition(
                resetMoverGlobal,
                $"Reset at station {_waferStation}"))
        {
            EmitProgress();
            return;
        }

        ApplyWaitingPose(_arm1);
        ApplyWaitingPose(_arm2);
        RefreshWafer();
        EmitProgress();
    }

    private bool ValidateRequiredNodes()
    {
        return ValidateRig(_arm1) &&
               ValidateRig(_arm2) &&
               ActionZeroProfile != null &&
               Arm1BaseMover != null &&
               Arm1DockA != null &&
               Arm1DockB != null &&
               Arm1ParkTcpA != null &&
               Arm1ParkDirectionA != null &&
               Arm1ParkTcpB != null &&
               Arm1ParkDirectionB != null &&
               Arm1ActionZeroTcpReference != null &&
               Arm1ActionZeroDirectionReference != null &&
               Arm2ActionZeroTcp != null &&
               StationsRoot != null &&
               PathsRoot != null &&
               Arm2AllowedMotionArea != null &&
               Wafer != null &&
               Routes != null &&
               Routes.Count > 0;
    }

    private static bool ValidateRig(RobotRig rig)
    {
        return rig?.BaseOrigin != null &&
               rig.Joint2 != null &&
               rig.Joint3 != null &&
               rig.Joint4 != null &&
               rig.EndEffector != null;
    }

    private bool ValidateRigGeometryAgainstProfile(
        RobotRig rig,
        out string error)
    {
        PlanarSceneGeometryValidation validation =
            PlanarArmKinematics.ValidateSceneGeometry(
                _arm1ActionZeroSolution.Geometry,
                rig.Joint3.Position,
                rig.Joint4.Position,
                rig.EndEffector.Position,
                PickupLocalOffset,
                0.01f);
        if (!validation.IsValid)
        {
            error = validation.ToString();
            return false;
        }

        error = string.Empty;
        return true;
    }

    private bool ValidateActionZeroProfileUnchanged(out string error)
    {
        if (!_actionZeroProfileFingerprint.Matches(ActionZeroProfile))
        {
            error =
                "[ActionZeroProfileMismatch] Shared Action Zero profile changed " +
                "after scene configuration. Reset the scene before applying a " +
                "different profile.";
            return false;
        }

        if (_arm2ActionZeroCompatibility.UseTargetBendOverride !=
                Arm2UseCompatibilityTargetBendOverride ||
            Mathf.Abs(
                _arm2ActionZeroCompatibility.TargetBendDegrees -
                Arm2CompatibilityTargetBendDegrees) > 0.0001f ||
            _arm2ActionZeroCompatibility.UseWristSideOverride !=
                Arm2UseCompatibilityWristSideOverride ||
            _arm2ActionZeroCompatibility.WristSide !=
                Arm2CompatibilityWristSide)
        {
            error =
                "[ActionZeroProfileMismatch] Arm2 compatibility override changed " +
                "after scene configuration. Reset the scene before applying a " +
                "different TargetBend or WristSide.";
            return false;
        }

        error = string.Empty;
        return true;
    }

    private static void CacheRigAngles(RobotRig rig)
    {
        rig.J2 = rig.Joint2.Rotation;
        rig.J3 = rig.Joint3.Rotation;
        rig.J4 = rig.Joint4.Rotation;
    }

    private void DiscoverSceneData()
    {
        _stations.Clear();
        foreach (Node child in StationsRoot.GetChildren())
        {
            if (child is not TransferStationNode station)
                continue;

            if (_stations.ContainsKey(station.StationId))
            {
                ReportError($"Duplicate station node for {station.StationId}.");
                continue;
            }
            _stations.Add(station.StationId, station);
        }

        _pathEdges.Clear();
        foreach (Node child in PathsRoot.GetChildren())
        {
            if (child is TransferPathEdge edge)
                _pathEdges.Add(edge);
        }
    }

    private bool ValidateConfiguration(out string error)
    {
        if (!ActionZeroProfile.TryResolve(
                TransferActionZeroCompatibilityOverride.None,
                out _arm1ActionZeroSolution,
                out string arm1ProfileError))
        {
            error =
                $"TransferMaskDemo Arm1 action-zero profile is invalid: " +
                arm1ProfileError;
            return false;
        }

        _arm2ActionZeroCompatibility = new(
            Arm2UseCompatibilityTargetBendOverride,
            Arm2CompatibilityTargetBendDegrees,
            Arm2UseCompatibilityWristSideOverride,
            Arm2CompatibilityWristSide);
        if (!ActionZeroProfile.TryResolve(
                _arm2ActionZeroCompatibility,
                out _arm2ActionZeroSolution,
                out string arm2ProfileError))
        {
            error =
                $"TransferMaskDemo Arm2 action-zero profile is invalid: " +
                arm2ProfileError;
            return false;
        }

        _actionZeroProfileFingerprint =
            ActionZeroProfile.CaptureFingerprint();
        GD.Print(
            "[ActionZeroCompatibilityOverride] " +
            $"arm=Arm2, targetOverride=" +
            $"{Arm2UseCompatibilityTargetBendOverride}, " +
            $"target={Arm2ActionZeroTargetBendDegrees:F2}deg " +
            $"(profile={ActionZeroProfile.TargetBendDegrees:F2}deg), " +
            $"wristSideOverride={Arm2UseCompatibilityWristSideOverride}, " +
            $"wristSide={Arm2ActionZeroExpectedWristSide} " +
            $"(profile={ActionZeroProfile.DefaultWristSide}), " +
            $"sigmaW={Arm2ActionZeroWristSideSign:+0;-0;0}, " +
            $"signedWristDistance=" +
            $"{Arm2ActionZeroSignedWristDistance:+0.000;-0.000;0.000}px.");

        bool arm1GeometryValid = ValidateRigGeometryAgainstProfile(
            _arm1,
            out string arm1GeometryError);
        bool arm2GeometryValid = ValidateRigGeometryAgainstProfile(
            _arm2,
            out string arm2GeometryError);
        if (!arm1GeometryValid || !arm2GeometryValid)
        {
            error =
                "[ActionZeroProfileMismatch] Scene rig geometry does not match " +
                $"the shared profile. Arm1={arm1GeometryError}; " +
                $"Arm2={arm2GeometryError}.";
            return false;
        }

        if (!TransferBaseAxis.TryCreate(
                Arm1DockA.GlobalPosition,
                Arm1DockB.GlobalPosition,
                Arm1BaseAxisTolerance,
                out _arm1BaseAxis,
                out string axisError))
        {
            error = $"TransferMaskDemo Arm1 base calibration is invalid: {axisError}";
            return false;
        }

        if (!TryBuildArm1ParkPose(
                _arm1BaseAxis.DockA,
                Arm1ParkTcpA,
                Arm1ParkDirectionA,
                Arm1ParkBendSign,
                out _arm1ParkA,
                out string parkAError))
        {
            error = $"TransferMaskDemo Arm1 Dock A Park pose is invalid: {parkAError}";
            return false;
        }

        if (!TryBuildArm1ParkPose(
                _arm1BaseAxis.DockB,
                Arm1ParkTcpB,
                Arm1ParkDirectionB,
                Arm1ParkBendSign,
                out _arm1ParkB,
                out string parkBError))
        {
            error = $"TransferMaskDemo Arm1 Dock B Park pose is invalid: {parkBError}";
            return false;
        }

        Vector2 arm1CanonicalBase =
            _arm1BaseAxis.DockA + _arm1.BaseOffsetFromMover;
        float arm1BaseRotation = _arm1.BaseOrigin.GlobalRotation;
        Vector2 canonicalTcp =
            arm1CanonicalBase +
            PlanarArmKinematics.Rotate(
                _arm1ActionZeroSolution.LocalTcp,
                arm1BaseRotation);
        Vector2 canonicalDirection =
            PlanarArmKinematics.Rotate(
                _arm1ActionZeroSolution.LocalToolDirection,
                arm1BaseRotation);
        Vector2 markerDirection =
            Arm1ActionZeroDirectionReference.GlobalPosition -
            Arm1ActionZeroTcpReference.GlobalPosition;
        if (Arm1ActionZeroTcpReference.GlobalPosition.DistanceTo(
                canonicalTcp) > PathEndpointTolerance ||
            markerDirection.LengthSquared() <= 0.000001f ||
            Mathf.Abs(Mathf.AngleDifference(
                markerDirection.Angle(),
                canonicalDirection.Angle())) >
            Mathf.DegToRad(
                Mathf.Max(Arm1ParkDirectionToleranceDegrees, 0f)))
        {
            error =
                "[ActionZeroProfileMismatch] Arm1 canonical reference Marker " +
                $"does not match the shared profile: derivedTcp=" +
                $"{FormatVector(canonicalTcp)}, markerTcp=" +
                $"{FormatVector(Arm1ActionZeroTcpReference.GlobalPosition)}.";
            return false;
        }

        if (!TryBuildArm1Pose(
                _arm1BaseAxis.DockA,
                canonicalTcp,
                canonicalDirection,
                _arm1ActionZeroSolution.BendSign,
                out _arm1CanonicalActionZero,
                out string actionZeroError))
        {
            error =
                $"TransferMaskDemo Arm1 canonical action zero is invalid: " +
                actionZeroError;
            return false;
        }

        PlanarArmGeometry arm1Geometry =
            _arm1ActionZeroSolution.Geometry;
        if (!TransferActionZeroConstraint.TryValidate(
                arm1Geometry,
                arm1CanonicalBase,
                canonicalTcp,
                canonicalDirection,
                _arm1CanonicalActionZero.Joints.Theta2,
                _arm1ActionZeroSolution.BendSign,
                _arm1ActionZeroSolution.TargetBendRadians,
                Mathf.DegToRad(ActionZeroBendToleranceDegrees),
                _arm1ActionZeroSolution.WristSide,
                _arm1ActionZeroSolution.WristSingularityMargin,
                Mathf.Max(PathResidualTolerance, 0.001f),
                out TransferActionZeroMetrics arm1ActionZeroMetrics,
                out string arm1ConstraintError))
        {
            error =
                $"TransferMaskDemo Arm1 canonical action-zero constraint is " +
                $"invalid: {arm1ConstraintError}";
            return false;
        }

        PlanarArmGeometry arm2Geometry =
            _arm2ActionZeroSolution.Geometry;
        Vector2 arm2DerivedTcp =
            _arm2.BaseOrigin.ToGlobal(
                _arm2ActionZeroSolution.LocalTcp);
        if (Arm2ActionZeroTcp.GlobalPosition.DistanceTo(arm2DerivedTcp) >
            PathEndpointTolerance)
        {
            error =
                "[ActionZeroProfileMismatch] Arm2 action-zero reference Marker " +
                $"does not match the shared profile with compatibility override: " +
                $"derived={FormatVector(arm2DerivedTcp)}, " +
                $"marker={FormatVector(Arm2ActionZeroTcp.GlobalPosition)}.";
            return false;
        }

        if (!TransferArm2ActionZeroCalibration.TryCreate(
                _arm2.BaseOrigin.GlobalPosition,
                arm2DerivedTcp,
                arm2Geometry,
                _arm2ActionZeroSolution.BendSign,
                _arm2ActionZeroSolution.TargetBendRadians,
                Mathf.DegToRad(ActionZeroBendToleranceDegrees),
                _arm2ActionZeroSolution.WristSide,
                _arm2ActionZeroSolution.WristSingularityMargin,
                Mathf.Max(PathResidualTolerance, 0.001f),
                out _arm2ActionZeroCalibration,
                out string arm2ActionZeroError))
        {
            error =
                $"TransferMaskDemo Arm2 action-zero calibration is invalid: " +
                arm2ActionZeroError;
            return false;
        }

        if (DebugBendMetrics)
        {
            GD.Print(
                $"[BendAudit] Arm1 DockA Park beta=" +
                $"{Mathf.RadToDeg(PlanarArmKinematics.WrapAngle(_arm1ParkA.Joints.Theta2)):F2}deg, " +
                $"DockB Park beta=" +
                $"{Mathf.RadToDeg(PlanarArmKinematics.WrapAngle(_arm1ParkB.Joints.Theta2)):F2}deg, " +
                $"canonical ActionZero beta=" +
                $"{Mathf.RadToDeg(PlanarArmKinematics.WrapAngle(_arm1CanonicalActionZero.Joints.Theta2)):F2}deg, " +
                $"Arm1 signed wrist=" +
                $"{arm1ActionZeroMetrics.SignedWristDistance:F3}px, " +
                $"Arm2 ActionZero beta=-" +
                $"{Mathf.RadToDeg(_arm2ActionZeroCalibration.BendMagnitudeRadians):F2}deg, " +
                $"Arm2 signed wrist=" +
                $"{_arm2ActionZeroCalibration.SignedWristDistance:F3}px.");
        }

        foreach (TransferStationId stationId in Enum.GetValues<TransferStationId>())
        {
            if (!_stations.ContainsKey(stationId))
            {
                error = $"TransferMaskDemo: station node {stationId} does not exist.";
                return false;
            }
        }

        foreach (TransferStationNode station in _stations.Values)
        {
            if (!station.Supports(TransferArmId.Arm1))
                continue;

            if (station.Arm1BaseAnchor == null)
            {
                error =
                    $"Arm1-capable station {station.StationId} has no base dock calibration.";
                return false;
            }

            if (station.Arm1HomeTcp == null || station.Arm1InlineStart == null)
            {
                error =
                    $"Arm1-capable station {station.StationId} requires Home TCP and " +
                    "inline-start calibration markers.";
                return false;
            }

            if (!_arm1BaseAxis.TryResolveDock(
                    station.Arm1BaseAnchor.GlobalPosition,
                    out _,
                    out string dockError))
            {
                error =
                    $"Arm1-capable station {station.StationId} has an invalid base dock: " +
                    dockError;
                return false;
            }

            if (!TryBuildArm1StationPath(
                    station,
                    out _,
                    out string stationPathError))
            {
                error =
                    $"Arm1 station {station.StationId} motion calibration is invalid: " +
                    stationPathError;
                return false;
            }
        }

        foreach (TransferRouteDefinition route in Routes)
        {
            if (route == null)
            {
                error = "TransferMaskDemo: route collection contains a null resource.";
                return false;
            }

            if (!route.TryValidate(out error))
                return false;

            for (int targetIndex = 1; targetIndex < route.Steps.Count; targetIndex++)
            {
                if (!ValidateRouteLeg(route, targetIndex, out error))
                    return false;
            }
        }

        error = string.Empty;
        return true;
    }

    private bool ValidateRouteLeg(
        TransferRouteDefinition route,
        int targetIndex,
        out string error)
    {
        TransferRouteStep sourceStep = route.Steps[targetIndex - 1];
        TransferRouteStep targetStep = route.Steps[targetIndex];
        TransferArmId arm = targetStep.ArrivalArm;
        TransferStationNode source = _stations[sourceStep.Station];
        TransferStationNode target = _stations[targetStep.Station];

        if (!source.Supports(arm) || !target.Supports(arm))
        {
            error =
                $"Route '{route.DisplayName}' leg {targetIndex - 1}->{targetIndex} assigns {arm} " +
                $"to {source.StationId}->{target.StationId}, but the station capability does not allow it.";
            return false;
        }

        if (arm == TransferArmId.Arm1)
        {
            error = string.Empty;
            return true;
        }

        TransferPathEdge edge = FindEdge(source.StationId, target.StationId, arm, out bool reverse);
        if (edge == null)
        {
            error =
                $"Route '{route.DisplayName}' has no Path2D edge for " +
                $"{arm} {source.StationId}->{target.StationId}.";
            return false;
        }

        if (edge.Curve == null || edge.BakedLength <= PathEndpointTolerance)
        {
            error = $"Path '{edge.Name}' has no usable Curve2D data.";
            return false;
        }

        if (edge.SampleGlobal(0f, reverse).DistanceTo(source.GlobalPosition) > PathEndpointTolerance ||
            edge.SampleGlobal(1f, reverse).DistanceTo(target.GlobalPosition) > PathEndpointTolerance)
        {
            error =
                $"Path '{edge.Name}' endpoints do not match " +
                $"{source.StationId}/{target.StationId} station centers.";
            return false;
        }

        if (!TryCreateArm2PolarMotion(
                source,
                target,
                out TransferPolarMotionPath polarMotion,
                out error))
        {
            return false;
        }

        if (!ValidateArm2PolarMotionSamples(
                polarMotion,
                source,
                target,
                out error))
        {
            return false;
        }

        if (Arm2UsePlannedFoldThrough &&
            !TryCreateArm2FoldedHomeMotion(
                polarMotion,
                null,
                source,
                target,
                out _,
                out error))
        {
            return false;
        }

        return true;
    }

    private bool TryCreateArm2PolarMotion(
        TransferStationNode source,
        TransferStationNode target,
        out TransferPolarMotionPath motion,
        out string error)
    {
        if (source == null || target == null)
        {
            motion = null;
            error = "Arm2 polar motion requires source and target station nodes.";
            return false;
        }

        if (!TransferPolarMotionPath.TryCreate(
                _arm2.BaseOrigin.GlobalPosition,
                source.GlobalPosition,
                target.GlobalPosition,
                _arm2ActionZeroCalibration.Radius,
                out motion,
                out error))
        {
            error =
                $"Arm2 polar motion {source.StationId}->{target.StationId} is invalid: {error}";
            return false;
        }

        return true;
    }

    private TransferJointSpaceRadialSettings Arm2FoldThroughSettings()
    {
        return new TransferJointSpaceRadialSettings(
            Arm2FoldThroughEqualLinkTolerance,
            Mathf.DegToRad(Arm2FoldThroughAlignmentToleranceDegrees),
            Mathf.Max(Arm2PolarInterlockTolerance, 0.001f),
            Mathf.Max(Arm2PolarInterlockTolerance, 0.001f),
            Mathf.DegToRad(Arm2FoldThroughMaxJointTravelDegrees),
            Arm2FoldThroughSearchSamples,
            Arm2FoldThroughValidationSamples,
            Arm2FoldThroughArcLengthSamples,
            Arm2FoldThroughSingularEnterDistance,
            Arm2FoldThroughSingularExitDistance,
            true,
            PlanarJointLimits.Unbounded);
    }

    private bool TryCreateArm2FoldedHomeMotion(
        TransferPolarMotionPath polarMotion,
        PlanarJointPose? sourceReference,
        TransferStationNode source,
        TransferStationNode target,
        out TransferArm2FoldedHomeMotion motion,
        out string error)
    {
        motion = null;
        if (polarMotion == null)
        {
            error =
                "[PlannedFoldThroughViolation] Arm2 polar station motion " +
                "was not prepared.";
            return false;
        }

        if (!TransferArm2FoldedHomeMotion.TryCreate(
                _arm2ActionZeroSolution,
                polarMotion.BaseGlobal,
                polarMotion.SourceAngle,
                polarMotion.TargetAngle,
                Mathf.DegToRad(
                    Mathf.Max(MotionSpeedDegPerSecond, 0.001f)),
                Arm2FoldThroughRampDuration,
                Arm2FoldThroughSettings(),
                sourceReference,
                out motion,
                out string createError))
        {
            error =
                $"Arm2 planned FoldThrough {source?.StationId}->" +
                $"{target?.StationId} is invalid: {createError}";
            return false;
        }

        if (!ValidateArm2FoldedHomeMotionSamples(
                motion,
                source,
                target,
                out error))
        {
            motion = null;
            return false;
        }

        return true;
    }

    private bool ValidateArm2FoldedHomeMotionSamples(
        TransferArm2FoldedHomeMotion motion,
        TransferStationNode source,
        TransferStationNode target,
        out string error)
    {
        int samples = Mathf.Max(Arm2FoldThroughValidationSamples, 64);
        float jointStepLimit = Mathf.DegToRad(
            Mathf.Max(ValidationJointStepLimitDegrees, 1f));
        bool hasPrevious = false;
        TransferArm2FoldedHomeSample previous = default;
        for (int i = 0; i <= samples; i++)
        {
            float elapsed = motion.Duration * i / samples;
            TransferArm2FoldedHomeSample sample =
                motion.SampleAtElapsed(elapsed);
            if (!IsFinite(sample.Joints) ||
                !IsFinite(sample.WristGlobal) ||
                !IsFinite(sample.TcpGlobal) ||
                !IsFinite(sample.ToolDirection))
            {
                error =
                    "[PlannedFoldThroughViolation] Non-finite Arm2 sample " +
                    $"{i}/{samples} for {source?.StationId}->" +
                    $"{target?.StationId}.";
                return false;
            }

            Vector2 solvedTcp = PlanarArmKinematics.Forward(
                motion.Geometry,
                sample.Joints,
                motion.BaseGlobal);
            if (solvedTcp.DistanceTo(sample.TcpGlobal) >
                Mathf.Max(PathResidualTolerance, 0.001f))
            {
                error =
                    "[PlannedFoldThroughViolation] FK residual exceeds the " +
                    $"configured tolerance at sample {i}/{samples}.";
                return false;
            }

            if (!TryValidateArm2FoldedPoseEnvelope(
                    motion,
                    sample,
                    $"{source?.StationId}->{target?.StationId}, " +
                    $"sample={i}/{samples}",
                    out error))
            {
                return false;
            }

            if (sample.Segment == TransferArm2FoldedHomeSegment.Rotation &&
                sample.Topology != TransferWristTopologyRegion.Rear)
            {
                error =
                    "[PlannedFoldThroughViolation] Rear J2-only rotation " +
                    $"left Rear topology at sample {i}/{samples}: " +
                    $"region={sample.Topology}, signedWrist=" +
                    $"{sample.SignedWristDistance:F4}px.";
                return false;
            }

            if (hasPrevious)
            {
                float maxStep = Mathf.Max(
                    Mathf.Abs(sample.Joints.Theta1 - previous.Joints.Theta1),
                    Mathf.Max(
                        Mathf.Abs(
                            sample.Joints.Theta2 - previous.Joints.Theta2),
                        Mathf.Abs(
                            sample.Joints.Theta3 - previous.Joints.Theta3)));
                if (maxStep > jointStepLimit)
                {
                    error =
                        "[PlannedFoldThroughViolation] Raw joint-space sample " +
                        $"step exceeds {ValidationJointStepLimitDegrees:F2}deg " +
                        $"at {i}/{samples}; no angle wrapping is allowed.";
                    return false;
                }

                if (sample.Segment == previous.Segment)
                {
                    float radialStep = Mathf.Abs(
                        sample.WristGlobal.DistanceTo(motion.BaseGlobal) -
                        previous.WristGlobal.DistanceTo(motion.BaseGlobal));
                    float angularStep = Mathf.Abs(Mathf.AngleDifference(
                        sample.ToolDirection.Angle(),
                        previous.ToolDirection.Angle()));
                    float tangentialStep =
                        Mathf.Min(
                            sample.TcpGlobal.DistanceTo(motion.BaseGlobal),
                            previous.TcpGlobal.DistanceTo(
                                motion.BaseGlobal)) *
                        angularStep;
                    if (sample.Segment ==
                            TransferArm2FoldedHomeSegment.Rotation &&
                        radialStep >
                        Mathf.Max(Arm2PolarInterlockTolerance, 0.001f))
                    {
                        error =
                            "[PlannedFoldThroughViolation] Rear rotation " +
                            $"changed wrist radius by {radialStep:F4}px.";
                        return false;
                    }

                    if (sample.Segment !=
                            TransferArm2FoldedHomeSegment.Rotation &&
                        tangentialStep >
                        Mathf.Max(Arm2PolarInterlockTolerance, 0.001f))
                    {
                        error =
                            "[PlannedFoldThroughViolation] FoldThrough " +
                            $"changed wrist azimuth by {tangentialStep:F4}px.";
                        return false;
                    }
                }
            }

            previous = sample;
            hasPrevious = true;
        }

        TransferArm2FoldedHomeSample start =
            motion.SampleAtElapsed(0f);
        TransferArm2FoldedHomeSample end =
            motion.SampleAtElapsed(motion.Duration);
        if (start.Topology != TransferWristTopologyRegion.Front ||
            end.Topology != TransferWristTopologyRegion.Front ||
            motion.SourceFoldThrough.TopologyCrossingCount != 1 ||
            motion.TargetFrontToRearPath.TopologyCrossingCount != 1)
        {
            error =
                "[PlannedFoldThroughViolation] The composite must contain " +
                "exactly one Front-to-Rear and one Rear-to-Front crossing.";
            return false;
        }

        error = string.Empty;
        return true;
    }

    private bool TryValidateArm2FoldedPoseEnvelope(
        TransferArm2FoldedHomeMotion motion,
        TransferArm2FoldedHomeSample sample,
        string context,
        out string error)
    {
        Vector2 joint3 =
            motion.BaseGlobal +
            Vector2.FromAngle(sample.Joints.Theta1) *
            motion.Geometry.Link1Length;
        Vector2 wrist = joint3 +
            Vector2.FromAngle(
                sample.Joints.Theta1 + sample.Joints.Theta2) *
            motion.Geometry.Link2Length;
        Vector2[] centers =
        {
            motion.BaseGlobal.Lerp(joint3, 0.25f),
            motion.BaseGlobal.Lerp(joint3, 0.50f),
            motion.BaseGlobal.Lerp(joint3, 0.75f),
            joint3,
            joint3.Lerp(wrist, 0.25f),
            joint3.Lerp(wrist, 0.50f),
            joint3.Lerp(wrist, 0.75f),
            wrist,
            wrist.Lerp(sample.TcpGlobal, 0.25f),
            wrist.Lerp(sample.TcpGlobal, 0.50f),
            wrist.Lerp(sample.TcpGlobal, 0.75f),
            sample.TcpGlobal
        };
        for (int i = 0; i < centers.Length; i++)
        {
            Vector2 local =
                Arm2AllowedMotionArea.ToLocal(centers[i]);
            if (!Geometry2D.IsPointInPolygon(
                    local,
                    Arm2AllowedMotionArea.Polygon))
            {
                error =
                    "[PlannedFoldThroughViolation] The planned Arm2 " +
                    $"centerline leaves the configured 2D motion envelope " +
                    $"during {context}; point={i}, world=" +
                    $"{FormatVector(centers[i])}. This is a centerline guard, " +
                    "not a physical collision certificate.";
                return false;
            }
        }

        error = string.Empty;
        return true;
    }

    private bool ValidateArm2PolarMotionSamples(
        TransferPolarMotionPath motion,
        TransferStationNode source,
        TransferStationNode target,
        out string error)
    {
        float savedJ2 = _arm2.J2;
        float savedJ3 = _arm2.J3;
        float savedJ4 = _arm2.J4;
        int samples = Mathf.Max(PathValidationSamples, 2);
        float jointStepLimit = Mathf.DegToRad(
            Mathf.Max(ValidationJointStepLimitDegrees, 1f));
        var passes = Arm2UsePlannedFoldThrough
            ? new[]
            {
                (TransferPolarMotionSegment.SourceRadial, 0f, 1f),
                (TransferPolarMotionSegment.SourceRadial, 1f, 0f),
                (TransferPolarMotionSegment.TargetRadial, 0f, 1f),
                (TransferPolarMotionSegment.TargetRadial, 1f, 0f)
            }
            : new[]
            {
                (TransferPolarMotionSegment.SourceRadial, 0f, 1f),
                (TransferPolarMotionSegment.SourceRadial, 1f, 0f),
                (TransferPolarMotionSegment.Rotation, 0f, 1f),
                (TransferPolarMotionSegment.TargetRadial, 0f, 1f),
                (TransferPolarMotionSegment.TargetRadial, 1f, 0f)
            };
        bool hasPrevious = false;
        Vector2 previousTcp = Vector2.Zero;

        foreach ((TransferPolarMotionSegment segment, float from, float to) in passes)
        {
            if (Arm2UsePlannedFoldThrough)
                hasPrevious = false;

            for (int i = 0; i <= samples; i++)
            {
                float progress = Mathf.Lerp(from, to, (float)i / samples);
                if (!motion.TrySample(
                        segment,
                        progress,
                        out TransferPolarMotionSample sample,
                        out string sampleError))
                {
                    RestoreRigAngles(_arm2, savedJ2, savedJ3, savedJ4);
                    error =
                        $"Arm2 polar motion {source.StationId}->{target.StationId} " +
                        $"failed to sample {segment} at {i}/{samples}: {sampleError}";
                    return false;
                }

                if (hasPrevious &&
                    !motion.TryValidateStep(
                        previousTcp,
                        sample.TcpGlobal,
                        segment,
                        Arm2PolarInterlockTolerance,
                        out string interlockError))
                {
                    RestoreRigAngles(_arm2, savedJ2, savedJ3, savedJ4);
                    error =
                        $"Arm2 polar motion {source.StationId}->{target.StationId} " +
                        $"violates the rotation/radial interlock at {segment} " +
                        $"{i}/{samples}: {interlockError}";
                    return false;
                }

                if (!TryValidateArm2WristTopology(
                        motion,
                        sample,
                        $"{source.StationId}->{target.StationId}, " +
                        $"segment={segment}, sample={i}/{samples}",
                        out _,
                        out string topologyError))
                {
                    RestoreRigAngles(_arm2, savedJ2, savedJ3, savedJ4);
                    error = topologyError;
                    return false;
                }

                Vector2 localPoint =
                    Arm2AllowedMotionArea.ToLocal(sample.TcpGlobal);
                if (!Geometry2D.IsPointInPolygon(
                        localPoint,
                        Arm2AllowedMotionArea.Polygon))
                {
                    RestoreRigAngles(_arm2, savedJ2, savedJ3, savedJ4);
                    error =
                        $"Arm2 polar motion {source.StationId}->{target.StationId} " +
                        $"leaves the configured chamber/gate motion area during " +
                        $"{segment} at sample {i}/{samples}.";
                    return false;
                }

                float previousJ2 = _arm2.J2;
                float previousJ3 = _arm2.J3;
                float previousJ4 = _arm2.J4;
                bool resetActionZeroBranch =
                    !hasPrevious &&
                    segment == TransferPolarMotionSegment.SourceRadial &&
                    Mathf.IsZeroApprox(progress);
                if (!TrySolvePose(
                        _arm2,
                        motion.BaseGlobal,
                        sample.TcpGlobal,
                        sample.ToolDirection,
                        false,
                        out float j2,
                        out float j3,
                        out float j4,
                        out float residual,
                        resetActionZeroBranch
                            ? Arm2ActionZeroBendSign
                            : 0))
                {
                    RestoreRigAngles(_arm2, savedJ2, savedJ3, savedJ4);
                    error =
                        $"Arm2 polar motion {source.StationId}->{target.StationId} " +
                        $"is unreachable during {segment} at sample {i}/{samples}; " +
                        $"TCP={FormatVector(sample.TcpGlobal)}.";
                    return false;
                }

                if (IsArm2ActionZeroSample(motion, sample) &&
                    !ValidateArm2ActionZeroPose(
                        motion,
                        sample,
                        j3,
                        out string bendError))
                {
                    RestoreRigAngles(_arm2, savedJ2, savedJ3, savedJ4);
                    error =
                        $"Arm2 polar motion {source.StationId}->{target.StationId} " +
                        $"has an invalid action-zero pose during {segment} at " +
                        $"{i}/{samples}: {bendError}";
                    return false;
                }

                if (residual > PathResidualTolerance)
                {
                    RestoreRigAngles(_arm2, savedJ2, savedJ3, savedJ4);
                    error =
                        $"Arm2 polar motion {source.StationId}->{target.StationId} " +
                        $"has residual {residual:F3} during {segment} at " +
                        $"{i}/{samples}.";
                    return false;
                }

                if (PlanarArmKinematics.PhysicalBendSign(j3) !=
                    Arm2ActionZeroBendSign)
                {
                    RestoreRigAngles(_arm2, savedJ2, savedJ3, savedJ4);
                    error =
                        "[WristTopologyViolation] Arm2 polar motion " +
                        $"{source.StationId}->{target.StationId} changed its " +
                        $"BendSign during {segment} at sample {i}/{samples}: " +
                        $"expected={Arm2ActionZeroBendSign}, " +
                        $"actual={PlanarArmKinematics.PhysicalBendSign(j3)}, " +
                        $"joints=({Mathf.RadToDeg(j2):F3}, " +
                        $"{Mathf.RadToDeg(j3):F3}, " +
                        $"{Mathf.RadToDeg(j4):F3})deg.";
                    return false;
                }

                if (hasPrevious &&
                    (Mathf.Abs(AngleDelta(previousJ2, j2)) > jointStepLimit ||
                     Mathf.Abs(AngleDelta(previousJ3, j3)) > jointStepLimit ||
                     Mathf.Abs(AngleDelta(previousJ4, j4)) > jointStepLimit))
                {
                    RestoreRigAngles(_arm2, savedJ2, savedJ3, savedJ4);
                    error =
                        $"Arm2 polar motion {source.StationId}->{target.StationId} " +
                        $"has a discontinuous IK branch during {segment} at " +
                        $"{i}/{samples}.";
                    return false;
                }

                _arm2.J2 = j2;
                _arm2.J3 = j3;
                _arm2.J4 = j4;
                previousTcp = sample.TcpGlobal;
                hasPrevious = true;
            }
        }

        RestoreRigAngles(_arm2, savedJ2, savedJ3, savedJ4);
        error = string.Empty;
        return true;
    }

    private bool ValidatePathSamples(
        TransferPathEdge edge,
        bool reverse,
        TransferStationNode source,
        TransferStationNode target,
        TransferArmId arm,
        out string error)
    {
        RobotRig rig = RigFor(arm);
        float savedJ2 = rig.J2;
        float savedJ3 = rig.J3;
        float savedJ4 = rig.J4;
        int samples = Mathf.Max(PathValidationSamples, 2);
        float jointStepLimit = Mathf.DegToRad(Mathf.Max(ValidationJointStepLimitDegrees, 1f));

        for (int i = 0; i <= samples; i++)
        {
            float t = (float)i / samples;
            if (!TryGetBaseGlobalForSample(
                    rig,
                    source,
                    target,
                    t,
                    out Vector2 baseGlobal,
                    out string baseError))
            {
                RestoreRigAngles(rig, savedJ2, savedJ3, savedJ4);
                error =
                    $"Path '{edge.Name}' has an invalid Arm1 base sample at " +
                    $"{i}/{samples}: {baseError}";
                return false;
            }
            Vector2 tcp = edge.SampleGlobal(t, reverse);
            Vector2 tangent = edge.TangentGlobal(t, reverse, TangentSampleDistance);
            Vector2 toolDirection = ToolDirectionForSample(baseGlobal, tcp, tangent);

            if (arm == TransferArmId.Arm2)
            {
                Vector2 localPoint = Arm2AllowedMotionArea.ToLocal(tcp);
                if (!Geometry2D.IsPointInPolygon(localPoint, Arm2AllowedMotionArea.Polygon))
                {
                    RestoreRigAngles(rig, savedJ2, savedJ3, savedJ4);
                    error =
                        $"Arm2 path '{edge.Name}' leaves the configured chamber/gate motion area at sample {i}/{samples}.";
                    return false;
                }
            }

            if (!TrySolvePose(rig, baseGlobal, tcp, toolDirection, false, out float j2, out float j3, out float j4, out float residual))
            {
                RestoreRigAngles(rig, savedJ2, savedJ3, savedJ4);
                error =
                    $"Path '{edge.Name}' is unreachable at sample {i}/{samples}; TCP={FormatVector(tcp)}.";
                return false;
            }

            if (residual > PathResidualTolerance)
            {
                RestoreRigAngles(rig, savedJ2, savedJ3, savedJ4);
                error =
                    $"Path '{edge.Name}' residual {residual:F2} exceeds {PathResidualTolerance:F2} " +
                    $"at sample {i}/{samples}.";
                return false;
            }

            if (i > 0 &&
                (Mathf.Abs(AngleDelta(rig.J2, j2)) > jointStepLimit ||
                 Mathf.Abs(AngleDelta(rig.J3, j3)) > jointStepLimit ||
                 Mathf.Abs(AngleDelta(rig.J4, j4)) > jointStepLimit))
            {
                RestoreRigAngles(rig, savedJ2, savedJ3, savedJ4);
                error = $"Path '{edge.Name}' has a discontinuous IK branch at sample {i}/{samples}.";
                return false;
            }

            rig.J2 = j2;
            rig.J3 = j3;
            rig.J4 = j4;
        }

        if (arm == TransferArmId.Arm2 &&
            !ValidateArm2RadialTangents(edge, reverse, source, target, rig.BaseOrigin.GlobalPosition))
        {
            RestoreRigAngles(rig, savedJ2, savedJ3, savedJ4);
            error =
                $"Arm2 path '{edge.Name}' endpoint tangents are not radial within " +
                $"{Arm2RadialTangentToleranceDegrees:F0} degrees.";
            return false;
        }

        RestoreRigAngles(rig, savedJ2, savedJ3, savedJ4);
        error = string.Empty;
        return true;
    }

    private bool ValidateArm2RadialTangents(
        TransferPathEdge edge,
        bool reverse,
        TransferStationNode source,
        TransferStationNode target,
        Vector2 baseGlobal)
    {
        Vector2 startTangent = edge.TangentGlobal(0f, reverse, TangentSampleDistance);
        Vector2 endTangent = edge.TangentGlobal(1f, reverse, TangentSampleDistance);
        Vector2 expectedStart = (baseGlobal - source.GlobalPosition).Normalized();
        Vector2 expectedEnd = (target.GlobalPosition - baseGlobal).Normalized();
        float tolerance = Mathf.DegToRad(Mathf.Max(Arm2RadialTangentToleranceDegrees, 0f));
        return Mathf.Abs(startTangent.AngleTo(expectedStart)) <= tolerance &&
               Mathf.Abs(endTangent.AngleTo(expectedEnd)) <= tolerance;
    }

    private void ApplyWaitingPose(RobotRig rig)
    {
        if (rig.Id == TransferArmId.Arm1)
        {
            if (!TryBuildArm1StationPath(
                    _stations[_waferStation],
                    out TransferStationMotionPath waitingPath,
                    out string waitingError))
            {
                StopForArm1BaseError(
                    $"Apply waiting action zero at {_waferStation}",
                    waitingError);
                return;
            }

            ApplyArm1ActionZero(
                waitingPath,
                _stations[_waferStation],
                $"Waiting action zero at {_waferStation}");
            return;
        }

        for (int targetIndex = 1; targetIndex < _route.Steps.Count; targetIndex++)
        {
            TransferRouteStep targetStep = _route.Steps[targetIndex];
            if (targetStep.ArrivalArm != rig.Id)
                continue;

            TransferStationNode source = _stations[_route.Steps[targetIndex - 1].Station];
            TransferStationNode target = _stations[targetStep.Station];
            TransferPathEdge edge = FindEdge(source.StationId, target.StationId, rig.Id, out bool reverse);
            if (edge != null)
            {
                if (!TryCreateArm2PolarMotion(
                        source,
                        target,
                        out TransferPolarMotionPath waitingMotion,
                        out string waitingError))
                {
                    StopForArm2MotionError(
                        $"Apply waiting pose for {source.StationId}->{target.StationId}",
                        waitingError);
                    return;
                }

                _arm2CommandReady = false;
                ApplyArm2PolarPose(
                    waitingMotion,
                    TransferPolarMotionSegment.SourceRadial,
                    0f,
                    $"Waiting pose at {source.StationId}");
            }
            return;
        }
    }

    private void StartNextTransfer()
    {
        if (_phase != TransferExecutionPhase.Idle || !_routeAligned)
            return;

        if (!ValidateActionZeroProfileUnchanged(out string profileError))
        {
            _running = false;
            ReportError(profileError);
            return;
        }

        if (_sourceStepIndex < 0 || _sourceStepIndex >= _route.Steps.Count)
        {
            _running = false;
            ReportError(
                $"Current route step index {_sourceStepIndex} is outside " +
                $"route '{_route.DisplayName}' with {_route.Steps.Count} steps.");
            return;
        }

        if (_sourceStepIndex >= _route.Steps.Count - 1)
        {
            _cycleComplete = true;
            return;
        }

        TransferRouteStep sourceStep = _route.Steps[_sourceStepIndex];
        TransferRouteStep targetStep = _route.Steps[_sourceStepIndex + 1];
        if (_waferCarrier != TransferArmId.None || _waferStation != sourceStep.Station)
        {
            _running = false;
            ReportError(
                $"Animation/path state mismatch at step {_sourceStepIndex}: " +
                $"expected wafer at {sourceStep.Station}, actual carrier={_waferCarrier}, station={_waferStation}.");
            return;
        }

        _sourceStation = _stations[sourceStep.Station];
        _targetStation = _stations[targetStep.Station];
        _activeRig = RigFor(targetStep.ArrivalArm);
        _activeEdge = FindEdge(
            _sourceStation.StationId,
            _targetStation.StationId,
            targetStep.ArrivalArm,
            out _activeEdgeReverse);
        if (_activeRig.Id == TransferArmId.Arm2 && _activeEdge == null)
        {
            _running = false;
            ReportError(
                $"No path edge for {targetStep.ArrivalArm} " +
                $"{_sourceStation.StationId}->{_targetStation.StationId}.");
            return;
        }

        if (_activeRig.Id == TransferArmId.Arm1 &&
            !TryPrepareArm1TransferMotion(out string arm1MotionError))
        {
            _running = false;
            ReportError(
                $"Cannot prepare Arm1 action-zero transfer " +
                $"{_sourceStation.StationId}->{_targetStation.StationId}: {arm1MotionError}");
            return;
        }

        if (_activeRig.Id == TransferArmId.Arm2 &&
            !TryCreateArm2PolarMotion(
                _sourceStation,
                _targetStation,
                out _arm2TransferMotion,
                out string arm2MotionError))
        {
            _running = false;
            ReportError(
                $"Cannot prepare Arm2 interlocked transfer " +
                $"{_sourceStation.StationId}->{_targetStation.StationId}: " +
                arm2MotionError);
            return;
        }

        if (_activeRig.Id == TransferArmId.Arm2 &&
            Arm2UsePlannedFoldThrough &&
            !TryCreateArm2FoldedHomeMotion(
                _arm2TransferMotion,
                new PlanarJointPose(
                    _arm2.J2,
                    _arm2.J3,
                    _arm2.J4),
                _sourceStation,
                _targetStation,
                out _arm2FoldedHomeMotion,
                out string foldedHomeError))
        {
            _running = false;
            ReportError(
                $"Cannot prepare Arm2 planned FoldThrough " +
                $"{_sourceStation.StationId}->{_targetStation.StationId}: " +
                foldedHomeError);
            return;
        }
        _arm2FoldedHomeLastElapsed = -1f;

        _pathPhase = _route.PhaseForTargetStep(_sourceStepIndex + 1);
        _progressStates[_sourceStepIndex] = StationProgressState.Completed;
        _progressStates[_sourceStepIndex + 1] = StationProgressState.InProgress;
        _diagnostic = string.Empty;
        _cycleComplete = false;
        _arm1GlobalDefaultIdleTime = 0f;
        _arm1AtGlobalDefault = false;
        _running = true;
        EnterPhase(TransferExecutionPhase.ExtendToPick);
        if (_activeRig.Id == TransferArmId.Arm1)
        {
            ApplyArm1ActionZero(
                _arm1TransferMotion.SourcePath,
                _sourceStation,
                $"Start {_sourceStation.StationId}->{_targetStation.StationId}");
        }
        else
        {
            _arm2CommandReady = false;
            ApplyArm2PolarPose(
                _arm2TransferMotion,
                TransferPolarMotionSegment.SourceRadial,
                0f,
                $"Start {_sourceStation.StationId}->{_targetStation.StationId}");
        }
        RefreshWafer();
    }

    private void TickTransferPhase()
    {
        switch (_phase)
        {
            case TransferExecutionPhase.ExtendToPick:
                if (_activeRig.Id == TransferArmId.Arm1)
                {
                    TickArm1LocalMotion(
                        sourceSide: true,
                        extending: true,
                        carrying: false,
                        next: TransferExecutionPhase.PickDwell);
                }
                else
                {
                    TickArm2PolarMotion(
                        TransferPolarMotionSegment.SourceRadial,
                        0f,
                        1f,
                        ExtendToPickDuration,
                        false,
                        TransferExecutionPhase.PickDwell);
                }
                break;

            case TransferExecutionPhase.PickDwell:
                if (_activeRig.Id == TransferArmId.Arm1)
                {
                    if (!ApplyActiveEdgePose(0f))
                        return;
                }
                else if (!ApplyArm2PolarPose(
                             _arm2TransferMotion,
                             TransferPolarMotionSegment.SourceRadial,
                             1f,
                             "Pick dwell"))
                {
                    return;
                }
                _waferCarrier = _activeRig.Id;
                if (_phaseTime >= PickDwellDuration)
                    EnterPhase(TransferExecutionPhase.RetractFromPick);
                break;

            case TransferExecutionPhase.RetractFromPick:
                if (_activeRig.Id == TransferArmId.Arm1)
                {
                    TickArm1LocalMotion(
                        sourceSide: true,
                        extending: false,
                        carrying: true,
                        next: TransferExecutionPhase.HomeTransfer);
                }
                else
                {
                    TickArm2PolarMotion(
                        TransferPolarMotionSegment.SourceRadial,
                        1f,
                        0f,
                        RetractFromPickDuration,
                        true,
                        TransferExecutionPhase.HomeTransfer);
                }
                break;

            case TransferExecutionPhase.HomeTransfer:
                if (_activeRig.Id == TransferArmId.Arm1)
                    TickArm1HomeTransfer();
                else if (Arm2UsePlannedFoldThrough)
                    TickArm2FoldedHomeTransfer();
                else
                    TickArm2PolarMotion(
                        TransferPolarMotionSegment.Rotation,
                        0f,
                        1f,
                        HomeTransferDuration,
                        true,
                        TransferExecutionPhase.ExtendToPlace);
                break;

            case TransferExecutionPhase.ExtendToPlace:
                if (_activeRig.Id == TransferArmId.Arm1)
                {
                    TickArm1LocalMotion(
                        sourceSide: false,
                        extending: true,
                        carrying: true,
                        next: TransferExecutionPhase.PlaceDwell);
                }
                else
                {
                    TickArm2PolarMotion(
                        TransferPolarMotionSegment.TargetRadial,
                        0f,
                        1f,
                        ExtendToPlaceDuration,
                        true,
                        TransferExecutionPhase.PlaceDwell);
                }
                break;

            case TransferExecutionPhase.PlaceDwell:
                if (_activeRig.Id == TransferArmId.Arm1)
                {
                    if (!ApplyActiveEdgePose(1f))
                        return;
                }
                else if (!ApplyArm2PolarPose(
                             _arm2TransferMotion,
                             TransferPolarMotionSegment.TargetRadial,
                             1f,
                             "Place dwell"))
                {
                    return;
                }
                if (_phaseTime >= PlaceDwellDuration)
                    EnterPhase(TransferExecutionPhase.RetractFromPlace);
                break;

            case TransferExecutionPhase.RetractFromPlace:
                if (_activeRig.Id == TransferArmId.Arm1)
                {
                    TickArm1LocalMotion(
                        sourceSide: false,
                        extending: false,
                        carrying: false,
                        next: TransferExecutionPhase.Idle);
                }
                else
                {
                    TickArm2PolarMotion(
                        TransferPolarMotionSegment.TargetRadial,
                        1f,
                        0f,
                        RetractFromPlaceDuration,
                        false,
                        TransferExecutionPhase.Idle);
                }
                break;

            case TransferExecutionPhase.ReturnToGlobalDefault:
                TickArm1GlobalDefaultReturn();
                break;
        }
    }

    private bool TryPrepareArm1TransferMotion(out string error)
    {
        if (!TryBuildArm1StationPath(
                _sourceStation,
                out TransferStationMotionPath sourcePath,
                out string sourcePathError))
        {
            error = $"Source station path: {sourcePathError}";
            return false;
        }

        if (!TryBuildArm1StationPath(
                _targetStation,
                out TransferStationMotionPath targetPath,
                out string targetPathError))
        {
            error = $"Target station path: {targetPathError}";
            return false;
        }

        var motion = new Arm1TransferMotion
        {
            SourcePath = sourcePath,
            TargetPath = targetPath
        };

        if (Arm1HomeTransferMode ==
            global::Arm1HomeTransferMode.ConstrainedActionZero)
        {
            PlanarJointPose continuousSourceActionZero = new(
                PlanarArmKinematics.UnwrapNear(
                    _arm1.J2,
                    sourcePath.HomeJoints.Theta1),
                PlanarArmKinematics.UnwrapNear(
                    _arm1.J3,
                    sourcePath.HomeJoints.Theta2),
                PlanarArmKinematics.UnwrapNear(
                    _arm1.J4,
                    sourcePath.HomeJoints.Theta3));
            if (!TransferArm1ActionZeroPlan.TryCreate(
                    Arm1MoverGlobalForPath(sourcePath),
                    Arm1MoverGlobalForPath(targetPath),
                    continuousSourceActionZero,
                    targetPath.HomeJoints,
                    _arm1CanonicalActionZero.Joints,
                    Mathf.DegToRad(
                        Mathf.Max(Arm1ActionZeroJointToleranceDegrees, 0f)),
                    _arm1BaseAxis.Length,
                    ScaledDuration(HomeTransferDuration),
                    Mathf.DegToRad(
                        Mathf.Max(MotionSpeedDegPerSecond, 0.001f)),
                    out TransferArm1ActionZeroPlan actionZeroPlan,
                    out string planError))
            {
                error =
                    $"Constrained action-zero plan rejected " +
                    $"{_sourceStation.StationId}->{_targetStation.StationId}: " +
                    $"{planError} No Legacy fallback was used.";
                return false;
            }

            int validationSamples = Mathf.Max(PathValidationSamples, 2);
            for (int i = 0; i <= validationSamples; i++)
            {
                float t = i / (float)validationSamples;
                Vector2 mover = actionZeroPlan.SampleMover(t);
                if (!_arm1BaseAxis.TryConstrain(
                        mover,
                        out Vector2 constrainedMover,
                        out string baseError) ||
                    constrainedMover.DistanceTo(mover) >
                    Mathf.Max(Arm1BaseAxisTolerance, 0f))
                {
                    error =
                        $"Constrained action-zero plan sample {i}/{validationSamples} " +
                        $"leaves the Arm1 A-B axis: {baseError}";
                    return false;
                }
            }

            motion.ActionZeroPlan = actionZeroPlan;
            motion.HasConstrainedActionZeroPlan = true;
            if (DebugActionZeroTransfer)
                PrintArm1ActionZeroPlan(actionZeroPlan);
        }

        _arm1TransferMotion = motion;
        error = string.Empty;
        return true;
    }

    private void TickArm1LocalMotion(
        bool sourceSide,
        bool extending,
        bool carrying,
        TransferExecutionPhase next)
    {
        TransferStationMotionPath path = sourceSide
            ? _arm1TransferMotion.SourcePath
            : _arm1TransferMotion.TargetPath;
        if (!TryCreateArm1StationMotionProfile(
                path,
                out ArcLengthMotionProfile motionProfile,
                out string timingError))
        {
            _running = false;
            ReportError(
                $"Arm1 station motion stopped during {_phase}: {timingError}");
            return;
        }

        float pathDuration = motionProfile.Duration;
        float elapsed = Mathf.Clamp(_phaseTime, 0f, pathDuration);
        float pathT = motionProfile.NormalizedDistanceAtElapsed(elapsed);
        bool applied = ApplyArm1StationPathSample(
            path,
            extending ? pathT : 1f - pathT,
            sourceSide ? _sourceStation : _targetStation,
            $"{_phase} station {(extending ? "extend" : "retract")}");

        if (!applied)
            return;

        _waferCarrier = carrying ? TransferArmId.Arm1 : TransferArmId.None;
        if (_phaseTime < pathDuration)
            return;

        if (next == TransferExecutionPhase.Idle)
            CompleteTransfer();
        else
            EnterPhase(next);
    }

    private void TickArm1HomeTransfer()
    {
        TransferStationMotionPath sourcePath = _arm1TransferMotion.SourcePath;
        TransferStationMotionPath targetPath = _arm1TransferMotion.TargetPath;
        if (Arm1HomeTransferMode ==
            global::Arm1HomeTransferMode.ConstrainedActionZero)
        {
            TickArm1ConstrainedActionZeroTransfer();
            return;
        }

        Vector2 sourceMover = Arm1MoverGlobalForPath(sourcePath);
        Vector2 targetMover = Arm1MoverGlobalForPath(targetPath);
        float duration = LegacyArm1ActionZeroTransferDuration(
            sourcePath,
            targetPath);

        if (duration <= 0.0001f)
        {
            if (!ApplyArm1ActionZero(
                    targetPath,
                    _targetStation,
                    $"{_phase} action-zero transfer"))
            {
                return;
            }

            _waferCarrier = TransferArmId.Arm1;
            EnterPhase(TransferExecutionPhase.ExtendToPlace);
            return;
        }

        float rawT = Mathf.Clamp(_phaseTime / duration, 0f, 1f);
        float t = Ease(rawT);
        Vector2 moverGlobal = sourceMover.Lerp(targetMover, t);
        PlanarJointPose joints = LerpJointPose(
            sourcePath.HomeJoints,
            targetPath.HomeJoints,
            t);
        if (!ApplyArm1JointPose(
                moverGlobal,
                joints,
                $"{_phase} action-zero-to-action-zero"))
        {
            return;
        }

        _waferCarrier = TransferArmId.Arm1;
        if (rawT >= 1f)
            EnterPhase(TransferExecutionPhase.ExtendToPlace);
    }

    private void TickArm1ConstrainedActionZeroTransfer()
    {
        if (!_arm1TransferMotion.HasConstrainedActionZeroPlan)
        {
            _running = false;
            ReportError(
                $"[ActionZeroConstraint] {_sourceStation.StationId}->" +
                $"{_targetStation.StationId} has no validated constrained plan. " +
                "No Legacy fallback was used.");
            return;
        }

        TransferArm1ActionZeroPlan plan =
            _arm1TransferMotion.ActionZeroPlan;
        float rawT = plan.Duration <= 0.0001f
            ? 1f
            : Mathf.Clamp(_phaseTime / plan.Duration, 0f, 1f);
        float t = Ease(rawT);
        if (!ApplyArm1JointPose(
                plan.SampleMover(t),
                plan.SampleJoints(t),
                $"{_phase} constrained action-zero"))
        {
            return;
        }

        _waferCarrier = TransferArmId.Arm1;
        if (rawT >= 1f)
            EnterPhase(TransferExecutionPhase.ExtendToPlace);
    }

    private void BeginArm1GlobalDefaultReturn()
    {
        if (_phase != TransferExecutionPhase.Idle ||
            !_cycleComplete ||
            _waferCarrier != TransferArmId.None)
        {
            return;
        }

        _arm1GlobalReturnStartMover = Arm1BaseMover.GlobalPosition;
        _arm1GlobalReturnStartJoints = new PlanarJointPose(
            _arm1.J2,
            _arm1.J3,
            _arm1.J4);
        _activeRig = _arm1;
        _running = true;
        EnterPhase(TransferExecutionPhase.ReturnToGlobalDefault);
    }

    private void TickArm1GlobalDefaultReturn()
    {
        float baseDistanceFraction =
            _arm1GlobalReturnStartMover.DistanceTo(_arm1ParkA.MoverGlobal) /
            Mathf.Max(_arm1BaseAxis.Length, 0.001f);
        float baseDuration =
            ScaledDuration(HomeTransferDuration) *
            Mathf.Clamp(baseDistanceFraction, 0f, 1f);
        float jointDuration = JointTravelDuration(
            _arm1GlobalReturnStartJoints,
            _arm1ParkA.Joints);
        float duration = Mathf.Max(baseDuration, jointDuration);
        float rawT = duration <= 0.0001f
            ? 1f
            : Mathf.Clamp(_phaseTime / duration, 0f, 1f);
        float t = Ease(rawT);
        if (!ApplyArm1JointPose(
                _arm1GlobalReturnStartMover.Lerp(_arm1ParkA.MoverGlobal, t),
                LerpJointPose(
                    _arm1GlobalReturnStartJoints,
                    _arm1ParkA.Joints,
                    t),
                "Long-idle return to Arm1 global default"))
        {
            return;
        }

        if (rawT < 1f)
            return;

        _phase = TransferExecutionPhase.Idle;
        _phaseTime = 0f;
        _arm1GlobalDefaultIdleTime = 0f;
        _arm1AtGlobalDefault = true;
        _activeRig = null;
        _running = ContinuousEnabled;
        _idleDelay = AutoLoopDelay;
    }

    private bool ApplyArm1ActionZero(
        TransferStationMotionPath path,
        TransferStationNode station,
        string context)
    {
        return ApplyArm1StationPathSample(path, 0f, station, context);
    }

    private bool ApplyArm1StationPathSample(
        TransferStationMotionPath path,
        float normalizedT,
        TransferStationNode station,
        string context)
    {
        if (station == null ||
            station.Arm1HomeTcp == null ||
            station.Arm1InlineStart == null ||
            station.GlobalPosition.DistanceTo(path.TargetGlobal) > PathEndpointTolerance ||
            station.Arm1HomeTcp.GlobalPosition.DistanceTo(path.HomeGlobal) > PathEndpointTolerance ||
            station.Arm1InlineStart.GlobalPosition.DistanceTo(path.InlineStartGlobal) > PathEndpointTolerance)
        {
            _running = false;
            ReportError(
                $"Arm1 station motion stopped during {context}: station " +
                $"{station?.StationId.ToString() ?? "<null>"} calibration changed " +
                "after the motion path was built.");
            return false;
        }

        TransferStationMotionSample sample = path.Sample(normalizedT);
        Vector2 moverGlobal = Arm1MoverGlobalForPath(path);
        if (sample.HasJointPose)
        {
            PlanarJointPose continuousSample = new(
                PlanarArmKinematics.UnwrapNear(
                    _arm1.J2,
                    sample.Joints.Theta1),
                PlanarArmKinematics.UnwrapNear(
                    _arm1.J3,
                    sample.Joints.Theta2),
                PlanarArmKinematics.UnwrapNear(
                    _arm1.J4,
                    sample.Joints.Theta3));
            return ApplyArm1JointPose(
                moverGlobal,
                continuousSample,
                $"{context} ({sample.Kind})");
        }

        if (!TryWriteArm1BasePosition(moverGlobal, context))
            return false;

        PlanarArmGeometry geometry = new(
            Link1Length,
            Link2Length,
            ToolLocalOffset(_arm1),
            ReachEpsilon);
        PlanarJointPose reference = new(_arm1.J2, _arm1.J3, _arm1.J4);
        PlanarIkResult result = PlanarArmKinematics.Solve(
            geometry,
            sample.TcpGlobal,
            path.BaseGlobal,
            sample.ToolAngle,
            reference,
            path.PreferredBendSign,
            PlanarJointLimits.Unbounded,
            path.MotionDirection,
            true);
        if (!result.Success || result.WasProjected)
        {
            _running = false;
            ReportError(
                $"Arm1 station motion stopped during {context} ({sample.Kind}): " +
                $"TCP {FormatVector(sample.TcpGlobal)} is not exactly reachable; " +
                $"status={result.Status}, projection={result.ProjectionReason}.");
            return false;
        }

        if (result.PositionResidual > PathResidualTolerance)
        {
            _running = false;
            ReportError(
                $"Arm1 station motion stopped during {context} ({sample.Kind}): " +
                $"TCP residual {result.PositionResidual:F3} exceeds " +
                $"{PathResidualTolerance:F3}.");
            return false;
        }

        ApplyJoints(
            _arm1,
            PlanarArmKinematics.UnwrapNear(
                _arm1.J2,
                result.Pose.Theta1),
            PlanarArmKinematics.UnwrapNear(
                _arm1.J3,
                result.Pose.Theta2),
            PlanarArmKinematics.UnwrapNear(
                _arm1.J4,
                result.Pose.Theta3));
        return true;
    }

    private bool ApplyArm1JointPose(
        Vector2 moverGlobal,
        PlanarJointPose joints,
        string context)
    {
        if (!TryWriteArm1BasePosition(moverGlobal, context))
            return false;

        if (!IsFinite(joints))
        {
            _running = false;
            ReportError($"Arm1 joint motion stopped during {context}: joint pose is not finite.");
            return false;
        }

        ApplyJoints(
            _arm1,
            joints.Theta1,
            joints.Theta2,
            joints.Theta3);
        return true;
    }

    private float JointTravelDuration(PlanarJointPose from, PlanarJointPose to)
    {
        float travel = Mathf.Max(
            Mathf.Abs(to.Theta1 - from.Theta1),
            Mathf.Max(
                Mathf.Abs(to.Theta2 - from.Theta2),
                Mathf.Abs(to.Theta3 - from.Theta3)));
        float speedRadians = Mathf.DegToRad(
            Mathf.Max(MotionSpeedDegPerSecond, 0.001f));
        return travel / speedRadians;
    }

    private bool TryCreateArm1StationMotionProfile(
        TransferStationMotionPath path,
        out ArcLengthMotionProfile profile,
        out string error)
    {
        if (path == null)
        {
            profile = default;
            error = "Arm1 station path is missing.";
            return false;
        }

        return ArcLengthMotionProfile.TryCreate(
            path.TotalLength,
            Arm1EndEffectorSpeedPxPerSecond,
            Arm1MotionRampDuration,
            out profile,
            out error);
    }

    private float Arm1StationPathDuration(
        TransferStationMotionPath path)
    {
        return TryCreateArm1StationMotionProfile(
            path,
            out ArcLengthMotionProfile profile,
            out _)
            ? profile.Duration
            : 0.001f;
    }

    private float Arm1LocalMotionDuration(
        TransferStationMotionPath path)
    {
        return Arm1StationPathDuration(path);
    }

    private float Arm1ActionZeroTransferDuration(
        Arm1TransferMotion motion)
    {
        if (Arm1HomeTransferMode ==
            global::Arm1HomeTransferMode.ConstrainedActionZero)
        {
            return motion != null && motion.HasConstrainedActionZeroPlan
                ? motion.ActionZeroPlan.Duration
                : 0f;
        }

        return motion == null
            ? 0f
            : LegacyArm1ActionZeroTransferDuration(
                motion.SourcePath,
                motion.TargetPath);
    }

    private float LegacyArm1ActionZeroTransferDuration(
        TransferStationMotionPath source,
        TransferStationMotionPath target)
    {
        Vector2 sourceMover = Arm1MoverGlobalForPath(source);
        Vector2 targetMover = Arm1MoverGlobalForPath(target);
        float baseDistanceFraction =
            sourceMover.DistanceTo(targetMover) /
            Mathf.Max(_arm1BaseAxis.Length, 0.001f);
        float baseDuration =
            ScaledDuration(HomeTransferDuration) *
            Mathf.Clamp(baseDistanceFraction, 0f, 1f);
        float jointDuration = JointTravelDuration(
            source.HomeJoints,
            target.HomeJoints);
        return Mathf.Max(baseDuration, jointDuration);
    }

    private Vector2 Arm1MoverGlobalForPath(TransferStationMotionPath path)
    {
        return path.BaseGlobal - _arm1.BaseOffsetFromMover;
    }

    private static PlanarJointPose LerpJointPose(
        PlanarJointPose from,
        PlanarJointPose to,
        float t)
    {
        return new PlanarJointPose(
            Mathf.Lerp(from.Theta1, to.Theta1, t),
            Mathf.Lerp(from.Theta2, to.Theta2, t),
            Mathf.Lerp(from.Theta3, to.Theta3, t));
    }

    private static bool IsFinite(PlanarJointPose pose)
    {
        return float.IsFinite(pose.Theta1) &&
               float.IsFinite(pose.Theta2) &&
               float.IsFinite(pose.Theta3);
    }

    private static bool IsFinite(Vector2 value)
    {
        return float.IsFinite(value.X) &&
               float.IsFinite(value.Y);
    }

    private void TickArm2FoldedHomeTransfer()
    {
        if (_arm2FoldedHomeMotion == null)
        {
            StopForArm2MotionError(
                "Planned FoldThrough HomeTransfer",
                "[PlannedFoldThroughViolation] The active joint-space " +
                "FoldThrough motion was not prepared.");
            return;
        }

        float elapsed = Mathf.Clamp(
            _phaseTime,
            0f,
            _arm2FoldedHomeMotion.Duration);
        if (!ApplyArm2FoldedHomePose(
                _arm2FoldedHomeMotion,
                elapsed,
                $"{_phase} {_sourceStation?.StationId}->" +
                $"{_targetStation?.StationId}"))
        {
            return;
        }

        _waferCarrier = _activeRig.Id;
        if (_phaseTime < _arm2FoldedHomeMotion.Duration)
            return;

        EnterPhase(TransferExecutionPhase.ExtendToPlace);
    }

    private bool ApplyArm2FoldedHomePose(
        TransferArm2FoldedHomeMotion motion,
        float elapsed,
        string context)
    {
        if (motion == null ||
            !float.IsFinite(elapsed) ||
            _arm2.BaseOrigin.GlobalPosition.DistanceTo(motion.BaseGlobal) >
            Arm2PolarInterlockTolerance)
        {
            return StopForArm2MotionError(
                context,
                "[PlannedFoldThroughViolation] The fixed base or elapsed " +
                "time no longer matches the prepared motion.");
        }

        TransferArm2FoldedHomeSample sample =
            motion.SampleAtElapsed(elapsed);
        if (!IsFinite(sample.Joints) ||
            !IsFinite(sample.WristGlobal) ||
            !IsFinite(sample.TcpGlobal) ||
            !IsFinite(sample.ToolDirection))
        {
            return StopForArm2MotionError(
                context,
                "[PlannedFoldThroughViolation] Runtime sampling produced " +
                "NaN or Infinity.");
        }

        if (sample.Segment == TransferArm2FoldedHomeSegment.Rotation &&
            sample.Topology != TransferWristTopologyRegion.Rear)
        {
            return StopForArm2MotionError(
                context,
                "[PlannedFoldThroughViolation] J2-only rotation is allowed " +
                $"only in Rear topology; actual={sample.Topology}, " +
                $"signedWrist={sample.SignedWristDistance:F4}px.");
        }

        if (!TryValidateArm2FoldedPoseEnvelope(
                motion,
                sample,
                context,
                out string envelopeError))
        {
            return StopForArm2MotionError(context, envelopeError);
        }

        float previousElapsed =
            _arm2FoldedHomeLastElapsed < 0f
                ? 0f
                : _arm2FoldedHomeLastElapsed;
        float elapsedStep = Mathf.Max(elapsed - previousElapsed, 0f);
        float allowedStep =
            Mathf.DegToRad(
                Mathf.Max(MotionSpeedDegPerSecond, 0.001f)) *
            elapsedStep +
            Mathf.DegToRad(
                Mathf.Max(
                    Arm2FoldThroughRuntimeStepToleranceDegrees,
                    0.001f));
        float rawJ2Step = Mathf.Abs(sample.Joints.Theta1 - _arm2.J2);
        float rawJ3Step = Mathf.Abs(sample.Joints.Theta2 - _arm2.J3);
        float rawJ4Step = Mathf.Abs(sample.Joints.Theta3 - _arm2.J4);
        if (rawJ2Step > allowedStep ||
            rawJ3Step > allowedStep ||
            rawJ4Step > allowedStep)
        {
            return StopForArm2MotionError(
                context,
                "[PlannedFoldThroughViolation] Raw, unwrapped joint step " +
                "exceeds the speed-derived bound; " +
                $"dt={elapsedStep:F6}s, allowed=" +
                $"{Mathf.RadToDeg(allowedStep):F3}deg, actual=" +
                $"({Mathf.RadToDeg(rawJ2Step):F3}, " +
                $"{Mathf.RadToDeg(rawJ3Step):F3}, " +
                $"{Mathf.RadToDeg(rawJ4Step):F3})deg. IK and angle wrapping " +
                "are disabled for this phase.");
        }

        Vector2 solvedTcp = PlanarArmKinematics.Forward(
            motion.Geometry,
            sample.Joints,
            motion.BaseGlobal);
        float residual = solvedTcp.DistanceTo(sample.TcpGlobal);
        if (residual > Mathf.Max(PathResidualTolerance, 0.001f))
        {
            return StopForArm2MotionError(
                context,
                "[PlannedFoldThroughViolation] FK result differs from the " +
                $"planned TCP by {residual:F4}px.");
        }

        ApplyJoints(
            _arm2,
            sample.Joints.Theta1,
            sample.Joints.Theta2,
            sample.Joints.Theta3);
        _arm2LastCommandedTcp = sample.TcpGlobal;
        _arm2CommandReady = true;
        _arm2FoldedHomeLastElapsed = elapsed;
        return true;
    }

    private void TickArm2PolarMotion(
        TransferPolarMotionSegment segment,
        float from,
        float to,
        float configuredDuration,
        bool carrying,
        TransferExecutionPhase next)
    {
        float duration = ScaledDuration(configuredDuration);
        float rawT = Mathf.Clamp(_phaseTime / duration, 0f, 1f);
        float progress = Mathf.Lerp(from, to, Ease(rawT));
        if (!ApplyArm2PolarPose(
                _arm2TransferMotion,
                segment,
                progress,
                $"{_phase} {_sourceStation?.StationId}->{_targetStation?.StationId}"))
        {
            return;
        }
        _waferCarrier = carrying ? _activeRig.Id : TransferArmId.None;

        if (rawT < 1f)
            return;

        if (next == TransferExecutionPhase.Idle)
            CompleteTransfer();
        else
            EnterPhase(next);
    }

    private void EnterPhase(TransferExecutionPhase phase)
    {
        _phase = phase;
        _phaseTime = 0f;
        if (phase == TransferExecutionPhase.HomeTransfer &&
            _activeRig?.Id == TransferArmId.Arm2 &&
            Arm2UsePlannedFoldThrough)
        {
            _arm2FoldedHomeLastElapsed = -1f;
        }

        if (phase == TransferExecutionPhase.PickDwell)
            _waferCarrier = _activeRig.Id;

        if (phase == TransferExecutionPhase.PlaceDwell)
        {
            _waferStation = _targetStation.StationId;
            _waferCarrier = TransferArmId.None;
            _progressStates[_sourceStepIndex + 1] = StationProgressState.Dwelling;
            RefreshWafer();
        }
    }

    private void CompleteTransfer()
    {
        _progressStates[_sourceStepIndex + 1] = StationProgressState.Completed;
        _sourceStepIndex++;
        _phase = TransferExecutionPhase.Idle;
        _phaseTime = 0f;
        _idleDelay = AutoLoopDelay;
        _activeRig = null;
        _activeEdge = null;
        _sourceStation = null;
        _targetStation = null;
        _arm1TransferMotion = null;
        _arm2TransferMotion = null;
        _arm2FoldedHomeMotion = null;
        _arm2FoldedHomeLastElapsed = -1f;
        _arm2CommandReady = false;
        _waferCarrier = TransferArmId.None;

        if (_sourceStepIndex >= _route.Steps.Count - 1)
        {
            _cycleComplete = true;
        }

        if (!ContinuousEnabled)
            _running = false;
    }

    private void ResetProgressForNextCycle()
    {
        TransferStationId first = _route.Steps[0].Station;
        if (_waferCarrier != TransferArmId.None || _waferStation != first)
        {
            _routeAligned = false;
            _running = false;
            ReportError(
                $"Cannot restart route '{_route.DisplayName}': cycle ended at {_waferStation}, expected {first}.");
            return;
        }

        InitializeProgressStates();
        _progressStates[0] = StationProgressState.Completed;
        _sourceStepIndex = 0;
        _cycleComplete = false;
        _pathPhase = _route.PhaseForTargetStep(1);
        _idleDelay = 0f;
    }

    private void InitializeProgressStates()
    {
        _progressStates.Clear();
        if (_route == null)
            return;

        for (int i = 0; i < _route.Steps.Count; i++)
            _progressStates.Add(StationProgressState.NotReached);
    }

    private TransferPathEdge FindEdge(
        TransferStationId from,
        TransferStationId to,
        TransferArmId arm,
        out bool reverse)
    {
        foreach (TransferPathEdge edge in _pathEdges)
        {
            if (edge.TryMatch(from, to, arm, out reverse))
                return edge;
        }

        reverse = false;
        return null;
    }

    private RobotRig RigFor(TransferArmId arm) => arm switch
    {
        TransferArmId.Arm1 => _arm1,
        TransferArmId.Arm2 => _arm2,
        _ => null
    };

    private bool TryGetBaseGlobalForSample(
        RobotRig rig,
        TransferStationNode source,
        TransferStationNode target,
        float normalizedT,
        out Vector2 baseGlobal,
        out string error)
    {
        if (rig.Id != TransferArmId.Arm1)
        {
            baseGlobal = rig.BaseOrigin.GlobalPosition;
            error = string.Empty;
            return true;
        }

        if (!TryGetArm1MoverForSample(
                source,
                target,
                normalizedT,
                out Vector2 moverGlobal,
                out error))
        {
            baseGlobal = rig.BaseOrigin.GlobalPosition;
            return false;
        }

        baseGlobal = moverGlobal + rig.BaseOffsetFromMover;
        return true;
    }

    private bool ApplyActiveEdgePose(float normalizedT)
    {
        if (_activeRig?.Id == TransferArmId.Arm1 && _arm1TransferMotion != null)
        {
            bool sourceSide = _phase is
                TransferExecutionPhase.ExtendToPick or
                TransferExecutionPhase.PickDwell or
                TransferExecutionPhase.RetractFromPick;
            TransferStationMotionPath path = sourceSide
                ? _arm1TransferMotion.SourcePath
                : _arm1TransferMotion.TargetPath;
            return ApplyArm1StationPathSample(
                path,
                1f,
                sourceSide ? _sourceStation : _targetStation,
                $"{_phase} station endpoint");
        }

        Vector2? arm1MoverOverride = null;
        if (_activeRig?.Id == TransferArmId.Arm1 && _arm1TransferMotion != null)
        {
            bool sourceSide = _phase is
                TransferExecutionPhase.ExtendToPick or
                TransferExecutionPhase.PickDwell or
                TransferExecutionPhase.RetractFromPick;
            arm1MoverOverride = sourceSide
                ? Arm1MoverGlobalForPath(_arm1TransferMotion.SourcePath)
                : Arm1MoverGlobalForPath(_arm1TransferMotion.TargetPath);
        }

        return ApplyEdgePose(
            _activeRig,
            _activeEdge,
            _activeEdgeReverse,
            _sourceStation,
            _targetStation,
            normalizedT,
            arm1MoverOverride);
    }

    private bool ApplyArm2PolarPose(
        TransferPolarMotionPath motion,
        TransferPolarMotionSegment segment,
        float normalizedProgress,
        string context)
    {
        if (motion == null)
        {
            return StopForArm2MotionError(
                context,
                "The active Arm2 polar motion was not prepared.");
        }

        if (_arm2.BaseOrigin.GlobalPosition.DistanceTo(motion.BaseGlobal) >
            Arm2PolarInterlockTolerance)
        {
            return StopForArm2MotionError(
                context,
                $"The fixed Arm2 base moved after path preparation; " +
                $"prepared={FormatVector(motion.BaseGlobal)}, " +
                $"current={FormatVector(_arm2.BaseOrigin.GlobalPosition)}.");
        }

        if (!_arm2ActionZeroCalibration.Matches(
                _arm2.BaseOrigin.GlobalPosition,
                Arm2ActionZeroTcp.GlobalPosition,
                Arm2PolarInterlockTolerance))
        {
            return StopForArm2MotionError(
                context,
                "The Arm2 action-zero marker changed after configuration.");
        }

        if (!motion.TrySample(
                segment,
                normalizedProgress,
                out TransferPolarMotionSample sample,
                out string sampleError))
        {
            return StopForArm2MotionError(context, sampleError);
        }

        if (_arm2CommandReady &&
            !motion.TryValidateStep(
                _arm2LastCommandedTcp,
                sample.TcpGlobal,
                segment,
                Arm2PolarInterlockTolerance,
                out string interlockError))
        {
            return StopForArm2MotionError(context, interlockError);
        }

        if (!TryValidateArm2WristTopology(
                motion,
                sample,
                context,
                out _,
                out string topologyError))
        {
            return StopForArm2MotionError(context, topologyError);
        }

        Vector2 localPoint =
            Arm2AllowedMotionArea.ToLocal(sample.TcpGlobal);
        if (!Geometry2D.IsPointInPolygon(
                localPoint,
                Arm2AllowedMotionArea.Polygon))
        {
            return StopForArm2MotionError(
                context,
                $"Requested TCP {FormatVector(sample.TcpGlobal)} leaves the " +
                "configured chamber/gate motion area.");
        }

        bool resetActionZeroBranch =
            !_arm2CommandReady &&
            segment == TransferPolarMotionSegment.SourceRadial &&
            Mathf.IsZeroApprox(normalizedProgress);
        if (!TrySolvePose(
                _arm2,
                motion.BaseGlobal,
                sample.TcpGlobal,
                sample.ToolDirection,
                false,
                out float j2,
                out float j3,
                out float j4,
                out float residual,
                resetActionZeroBranch
                    ? Arm2ActionZeroBendSign
                    : 0))
        {
            return StopForArm2MotionError(
                context,
                $"Exact IK failed for TCP={FormatVector(sample.TcpGlobal)} " +
                $"during {segment}; projection is disabled.");
        }

        if (IsArm2ActionZeroSample(motion, sample) &&
            !ValidateArm2ActionZeroPose(
                motion,
                sample,
                j3,
                out string bendError))
        {
            return StopForArm2MotionError(context, bendError);
        }

        if (residual > PathResidualTolerance)
        {
            return StopForArm2MotionError(
                context,
                $"Exact IK residual {residual:F3} exceeds " +
                $"{PathResidualTolerance:F3} during {segment}.");
        }

        if (PlanarArmKinematics.PhysicalBendSign(j3) !=
            Arm2ActionZeroBendSign)
        {
            return StopForArm2MotionError(
                context,
                "[WristTopologyViolation] Exact IK changed the configured " +
                $"BendSign: expected={Arm2ActionZeroBendSign}, " +
                $"actual={PlanarArmKinematics.PhysicalBendSign(j3)}, " +
                $"joints=({Mathf.RadToDeg(j2):F3}, " +
                $"{Mathf.RadToDeg(j3):F3}, " +
                $"{Mathf.RadToDeg(j4):F3})deg.");
        }

        if (_arm2CommandReady)
        {
            float jointStepLimit = Mathf.DegToRad(
                Mathf.Max(ValidationJointStepLimitDegrees, 1f));
            if (Mathf.Abs(AngleDelta(_arm2.J2, j2)) > jointStepLimit ||
                Mathf.Abs(AngleDelta(_arm2.J3, j3)) > jointStepLimit ||
                Mathf.Abs(AngleDelta(_arm2.J4, j4)) > jointStepLimit)
            {
                return StopForArm2MotionError(
                    context,
                    "[WristTopologyViolation] Runtime IK compensation step " +
                    $"exceeds {ValidationJointStepLimitDegrees:F2}deg: " +
                    $"previous=({Mathf.RadToDeg(_arm2.J2):F3}, " +
                    $"{Mathf.RadToDeg(_arm2.J3):F3}, " +
                    $"{Mathf.RadToDeg(_arm2.J4):F3})deg, next=" +
                    $"({Mathf.RadToDeg(j2):F3}, " +
                    $"{Mathf.RadToDeg(j3):F3}, " +
                    $"{Mathf.RadToDeg(j4):F3})deg.");
            }
        }

        Vector2 solvedTcp = ComputeEndEffectorPosition(
            _arm2,
            j2,
            j3,
            j4,
            motion.BaseGlobal);
        if (solvedTcp.DistanceTo(sample.TcpGlobal) > PathResidualTolerance)
        {
            return StopForArm2MotionError(
                context,
                $"Solved Arm2 pose disagrees with its safe polar target; " +
                $"target={FormatVector(sample.TcpGlobal)}, " +
                $"solved={FormatVector(solvedTcp)}.");
        }

        ApplyJoints(_arm2, j2, j3, j4);
        _arm2LastCommandedTcp = sample.TcpGlobal;
        _arm2CommandReady = true;
        return true;
    }

    private bool TryValidateArm2WristTopology(
        TransferPolarMotionPath motion,
        TransferPolarMotionSample sample,
        string context,
        out TransferWristTopologyMetrics metrics,
        out string error)
    {
        if (!TransferWristTopologyGuard.TryEvaluate(
                _arm2ActionZeroSolution.Geometry,
                motion.BaseGlobal,
                sample.TcpGlobal,
                sample.ToolDirection,
                _arm2ActionZeroSolution.WristSingularityMargin,
                Mathf.Max(
                    _arm2ActionZeroSolution.WristSingularityMargin,
                    0.001f),
                out metrics,
                out string evaluateError))
        {
            error =
                $"{evaluateError} context={context}, " +
                $"TCP={FormatVector(sample.TcpGlobal)}, " +
                $"base={FormatVector(motion.BaseGlobal)}, " +
                $"targetBend={Arm2ActionZeroTargetBendDegrees:F3}deg.";
            return false;
        }

        if (!TransferWristTopologyGuard.TryRequireSide(
                metrics,
                TransferActionZeroWristSide.Front,
                out string sideError))
        {
            error =
                $"{sideError} context={context}, " +
                $"TCP={FormatVector(sample.TcpGlobal)}, " +
                $"wrist={FormatVector(metrics.WristGlobal)}, " +
                $"source={_sourceStation?.StationId.ToString() ?? "<none>"}, " +
                $"target={_targetStation?.StationId.ToString() ?? "<none>"}, " +
                $"targetBend={Arm2ActionZeroTargetBendDegrees:F3}deg.";
            return false;
        }

        // Ordinary station radial paths stay on the production Front branch.
        // The only permitted singular crossing is the separately planned
        // joint-space FoldThrough phase, which never calls this IK path.
        error = string.Empty;
        return true;
    }

    private bool IsArm2ActionZeroSample(
        TransferPolarMotionPath motion,
        TransferPolarMotionSample sample)
    {
        float radius = sample.TcpGlobal.DistanceTo(motion.BaseGlobal);
        return Mathf.Abs(radius - _arm2ActionZeroCalibration.Radius) <=
               Mathf.Max(Arm2PolarInterlockTolerance, 0.001f);
    }

    private bool ValidateArm2ActionZeroPose(
        TransferPolarMotionPath motion,
        TransferPolarMotionSample sample,
        float joint3,
        out string error)
    {
        PlanarArmGeometry geometry = new(
            Link1Length,
            Link2Length,
            ToolLocalOffset(_arm2),
            ReachEpsilon);
        if (!TransferActionZeroConstraint.TryValidate(
                geometry,
                motion.BaseGlobal,
                sample.TcpGlobal,
                sample.ToolDirection,
                joint3,
                Arm2ActionZeroBendSign,
                Mathf.DegToRad(Arm2ActionZeroTargetBendDegrees),
                Mathf.DegToRad(ActionZeroBendToleranceDegrees),
                Arm2ActionZeroExpectedWristSide,
                Mathf.Max(ReachEpsilon, 0f),
                Mathf.Max(PathResidualTolerance, 0.001f),
                out _,
                out string constraintError))
        {
            error =
                $"Arm2 action-zero constraint failed: {constraintError}";
            return false;
        }

        error = string.Empty;
        return true;
    }

    private bool StopForArm2MotionError(string context, string detail)
    {
        _running = false;
        ReportError(
            $"Arm2 polar motion stopped before joint write during {context}. " +
            $"Route='{_route?.DisplayName ?? "<none>"}', step={_sourceStepIndex}, " +
            $"phase={_phase}, source={_sourceStation?.StationId.ToString() ?? "<none>"}, " +
            $"target={_targetStation?.StationId.ToString() ?? "<none>"}, " +
            $"base={FormatVector(_arm2?.BaseOrigin?.GlobalPosition ?? Vector2.Zero)}, " +
            $"TCP={FormatVector(_arm2 == null ? Vector2.Zero : PickupGlobalPosition(_arm2))}, " +
            $"actionZeroRadius={_arm2ActionZeroCalibration.Radius:F3}, " +
            $"targetBend={Arm2ActionZeroTargetBendDegrees:F2}deg, " +
            $"expectedWristSide={Arm2ActionZeroExpectedWristSide}. " +
            detail);
        return false;
    }

    private bool ApplyEdgePose(
        RobotRig rig,
        TransferPathEdge edge,
        bool reverse,
        TransferStationNode source,
        TransferStationNode target,
        float normalizedT,
        Vector2? arm1MoverOverride = null)
    {
        if (rig == null || edge == null || source == null || target == null)
            return false;

        if (!float.IsFinite(normalizedT))
        {
            ReportError(
                $"Unable to apply {rig.Id} pose on path '{edge.Name}': " +
                "normalized path progress is not finite.");
            _running = false;
            return false;
        }

        float t = Mathf.Clamp(normalizedT, 0f, 1f);
        if (rig.Id == TransferArmId.Arm1)
        {
            Vector2 requestedMoverGlobal;
            if (arm1MoverOverride.HasValue)
            {
                requestedMoverGlobal = arm1MoverOverride.Value;
            }
            else if (!TryGetArm1MoverForSample(
                         source,
                         target,
                         t,
                         out requestedMoverGlobal,
                         out string sampleError))
            {
                return StopForArm1BaseError(
                    $"Path '{edge.Name}' at t={t:F3}",
                    sampleError);
            }

            if (!TryWriteArm1BasePosition(
                    requestedMoverGlobal,
                    $"Path '{edge.Name}' {source.StationId}->{target.StationId} at t={t:F3}"))
            {
                return false;
            }
        }

        Vector2 targetGlobal = edge.SampleGlobal(t, reverse);
        Vector2 tangent = edge.TangentGlobal(t, reverse, TangentSampleDistance);
        Vector2 toolDirection = ToolDirectionForSample(
            rig.BaseOrigin.GlobalPosition,
            targetGlobal,
            tangent);
        if (!TrySolvePose(
                rig,
                rig.BaseOrigin.GlobalPosition,
                targetGlobal,
                toolDirection,
                true,
                out float j2,
                out float j3,
                out float j4,
                out float residual))
        {
            ReportError(
                $"Unable to solve {rig.Id} pose on path '{edge.Name}' at t={t:F3}.");
            _running = false;
            return false;
        }

        if (residual > PathResidualTolerance)
        {
            ReportError(
                $"Animation/path state mismatch on '{edge.Name}' at t={t:F3}: " +
                $"TCP residual={residual:F2}.");
            _running = false;
            return false;
        }

        ApplyJoints(rig, j2, j3, j4);
        return true;
    }

    private bool TryGetArm1MoverAtStationDock(
        TransferStationNode station,
        out Vector2 moverGlobal,
        out string error)
    {
        moverGlobal = _arm1BaseAxis.DockA;
        if (station?.Arm1BaseAnchor == null)
        {
            error =
                $"Station {station?.StationId.ToString() ?? "<null>"} has no Arm1 base dock.";
            return false;
        }

        if (!ValidateArm1BaseCalibrationUnchanged(out error))
            return false;

        if (!_arm1BaseAxis.TryResolveDock(
                station.Arm1BaseAnchor.GlobalPosition,
                out float dock,
                out error))
        {
            return false;
        }

        return _arm1BaseAxis.TryInterpolate(
            dock,
            dock,
            0f,
            out moverGlobal,
            out error);
    }

    private bool TryBuildArm1ParkPose(
        Vector2 moverGlobal,
        Marker2D tcpMarker,
        Marker2D directionMarker,
        int preferredBendSign,
        out Arm1ParkPose park,
        out string error)
    {
        park = default;
        if (tcpMarker == null || directionMarker == null)
        {
            error = "TCP or tool-direction calibration marker is missing.";
            return false;
        }

        Vector2 direction = directionMarker.GlobalPosition - tcpMarker.GlobalPosition;
        if (direction.LengthSquared() <= 0.000001f)
        {
            error = "Park tool-direction marker must not overlap its TCP marker.";
            return false;
        }

        return TryBuildArm1Pose(
            moverGlobal,
            tcpMarker.GlobalPosition,
            direction,
            preferredBendSign,
            out park,
            out error);
    }

    private bool TryBuildArm1Pose(
        Vector2 moverGlobal,
        Vector2 tcpGlobal,
        Vector2 toolDirection,
        int preferredBendSign,
        out Arm1ParkPose park,
        out string error)
    {
        park = default;
        if (!IsFinite(tcpGlobal) ||
            !IsFinite(toolDirection) ||
            toolDirection.LengthSquared() <= 0.000001f)
        {
            error = "Action-zero TCP or tool direction is invalid.";
            return false;
        }

        Vector2 baseGlobal = moverGlobal + _arm1.BaseOffsetFromMover;
        PlanarArmGeometry geometry =
            _arm1ActionZeroSolution.Geometry;
        PlanarIkResult result = PlanarArmKinematics.Solve(
            geometry,
            tcpGlobal,
            baseGlobal,
            toolDirection.Angle(),
            PlanarJointPose.Zero,
            preferredBendSign,
            PlanarJointLimits.Unbounded,
            toolDirection,
            true);
        if (!result.Success || result.WasProjected)
        {
            error =
                $"Park IK must be exact; status={result.Status}, " +
                $"projection={result.ProjectionReason}, " +
                $"target={FormatVector(tcpGlobal)}, " +
                $"base={FormatVector(baseGlobal)}.";
            return false;
        }

        if (result.PositionResidual > PathResidualTolerance ||
            !IsFinite(result.Pose))
        {
            error =
                $"Park IK residual {result.PositionResidual:F3} exceeds " +
                $"{PathResidualTolerance:F3}, or its joint pose is not finite.";
            return false;
        }

        park = new Arm1ParkPose(
            moverGlobal,
            tcpGlobal,
            toolDirection.Angle(),
            result.Pose);
        error = string.Empty;
        return true;
    }

    private bool TryGetArm1ParkPoseForStation(
        TransferStationNode station,
        out Arm1ParkPose park,
        out string error)
    {
        park = _arm1ParkA;
        if (station?.Arm1BaseAnchor == null)
        {
            error =
                $"Station {station?.StationId.ToString() ?? "<null>"} has no Arm1 Park dock.";
            return false;
        }

        if (!_arm1BaseAxis.TryResolveDock(
                station.Arm1BaseAnchor.GlobalPosition,
                out float dock,
                out error))
        {
            return false;
        }

        bool useDockB = dock >= 0.5f;
        park = useDockB ? _arm1ParkB : _arm1ParkA;
        Marker2D tcpMarker = useDockB ? Arm1ParkTcpB : Arm1ParkTcpA;
        Marker2D directionMarker = useDockB
            ? Arm1ParkDirectionB
            : Arm1ParkDirectionA;
        Vector2 direction = directionMarker.GlobalPosition - tcpMarker.GlobalPosition;
        float directionError = direction.LengthSquared() <= 0.000001f
            ? float.PositiveInfinity
            : Mathf.Abs(Mathf.AngleDifference(direction.Angle(), park.ToolAngle));
        if (tcpMarker.GlobalPosition.DistanceTo(park.TcpGlobal) > PathEndpointTolerance ||
            directionError >
            Mathf.DegToRad(Mathf.Max(Arm1ParkDirectionToleranceDegrees, 0f)))
        {
            error =
                $"Dock {(useDockB ? "B" : "A")} Park calibration changed while active.";
            return false;
        }

        error = string.Empty;
        return true;
    }

    private bool TryBuildArm1StationPath(
        TransferStationNode station,
        out TransferStationMotionPath path,
        out string error)
    {
        path = null;
        if (station == null ||
            station.Arm1HomeTcp == null ||
            station.Arm1InlineStart == null)
        {
            error = "Station Home TCP or inline-start calibration is missing.";
            return false;
        }

        if (!TryGetArm1ParkPoseForStation(
                station,
                out Arm1ParkPose park,
                out error))
        {
            return false;
        }

        Vector2 baseGlobal =
            park.MoverGlobal + _arm1.BaseOffsetFromMover;
        if (!TryBuildArm1CanonicalActionZeroPose(
                station,
                baseGlobal,
                out PlanarJointPose canonicalActionZero,
                out error))
        {
            return false;
        }

        PlanarArmGeometry geometry =
            _arm1ActionZeroSolution.Geometry;
        Vector2 derivedHomeGlobal = PlanarArmKinematics.Forward(
            geometry,
            canonicalActionZero,
            baseGlobal);
        if (station.Arm1HomeTcp.GlobalPosition.DistanceTo(
                derivedHomeGlobal) > PathEndpointTolerance)
        {
            error =
                $"[ActionZeroProfileMismatch] Station {station.StationId} Home " +
                $"reference does not match the shared profile: derived=" +
                $"{FormatVector(derivedHomeGlobal)}, marker=" +
                $"{FormatVector(station.Arm1HomeTcp.GlobalPosition)}.";
            return false;
        }

        TransferStationMotionSettings settings = new(
            geometry,
            Mathf.Max(Arm1CenterLineTolerance, 0f),
            Mathf.Max(Arm1RadialClearance, 0f),
            Mathf.Max(Arm1TransitionTrimDistance, 0f),
            Mathf.Clamp(Arm1BezierHandleRatio, 0.15f, 0.75f),
            Mathf.Max(Arm1WristSingularityMargin, 0f),
            Mathf.DegToRad(Mathf.Max(Arm1MaxRadialJointTravelDegrees, 0f)),
            Mathf.Max(PathResidualTolerance, 0.001f),
            Mathf.DegToRad(Mathf.Max(ValidationJointStepLimitDegrees, 1f)),
            Mathf.Max(PathValidationSamples, 160));
        if (!TransferStationMotionPlanner.TryBuild(
            baseGlobal,
            station.GlobalPosition,
            derivedHomeGlobal,
            station.Arm1InlineStart.GlobalPosition,
            canonicalActionZero,
            _arm1ActionZeroSolution.BendSign,
            settings,
            out path,
            out error))
        {
            return false;
        }

        float actionZeroTolerance = Mathf.DegToRad(
            Mathf.Max(Arm1ActionZeroJointToleranceDegrees, 0f));
        if (Mathf.Abs(Mathf.AngleDifference(
                path.HomeJoints.Theta1,
                canonicalActionZero.Theta1)) > actionZeroTolerance ||
            Mathf.Abs(Mathf.AngleDifference(
                path.HomeJoints.Theta2,
                canonicalActionZero.Theta2)) > actionZeroTolerance ||
            Mathf.Abs(Mathf.AngleDifference(
                path.HomeJoints.Theta3,
                canonicalActionZero.Theta3)) > actionZeroTolerance)
        {
            error =
                $"Station {station.StationId} Home IK does not match the canonical " +
                $"action zero within {Arm1ActionZeroJointToleranceDegrees:F3}deg; " +
                $"expected={FormatJoints(canonicalActionZero)}, " +
                $"actual={FormatJoints(path.HomeJoints)}.";
            path = null;
            return false;
        }

        Vector2 actionZeroToolDirection =
            Vector2.FromAngle(path.HomeJoints.ToolAngle);
        if (!TransferActionZeroConstraint.TryValidate(
                geometry,
                baseGlobal,
                path.HomeGlobal,
                actionZeroToolDirection,
                path.HomeJoints.Theta2,
                _arm1ActionZeroSolution.BendSign,
                _arm1ActionZeroSolution.TargetBendRadians,
                Mathf.DegToRad(ActionZeroBendToleranceDegrees),
                _arm1ActionZeroSolution.WristSide,
                _arm1ActionZeroSolution.WristSingularityMargin,
                Mathf.Max(PathResidualTolerance, 0.001f),
                out _,
                out string actionZeroConstraintError))
        {
            error =
                $"Station {station.StationId} Home action-zero constraint is " +
                $"invalid: {actionZeroConstraintError}";
            path = null;
            return false;
        }

        if (!TryCreateArm1StationMotionProfile(
                path,
                out _,
                out string timingError))
        {
            error =
                $"Station arc-length timing is invalid: {timingError}";
            path = null;
            return false;
        }

        return true;
    }

    private bool TryBuildArm1CanonicalActionZeroPose(
        TransferStationNode station,
        Vector2 baseGlobal,
        out PlanarJointPose pose,
        out string error)
    {
        pose = default;
        Vector2 motionDirection =
            station.GlobalPosition - station.Arm1InlineStart.GlobalPosition;
        Vector2 radialDirection =
            station.GlobalPosition - baseGlobal;
        if (motionDirection.LengthSquared() <= 0.000001f ||
            radialDirection.LengthSquared() <= 0.000001f)
        {
            error =
                $"Station {station.StationId} action-zero directions must be non-zero.";
            return false;
        }

        motionDirection = motionDirection.Normalized();
        radialDirection = radialDirection.Normalized();
        Vector2 targetOffset = station.GlobalPosition - baseGlobal;
        bool centered =
            Mathf.Abs(Cross(motionDirection, targetOffset)) <=
            Mathf.Max(Arm1CenterLineTolerance, 0f);
        float toolAngle =
            (centered ? motionDirection : radialDirection).Angle();
        float joint2Rotation =
            PlanarArmKinematics.WrapAngle(
                toolAngle - _arm1CanonicalActionZero.ToolAngle);
        pose = new PlanarJointPose(
            _arm1CanonicalActionZero.Joints.Theta1 + joint2Rotation,
            _arm1CanonicalActionZero.Joints.Theta2,
            _arm1CanonicalActionZero.Joints.Theta3);

        if (_arm1ActionZeroSolution.BendSign !=
            PlanarArmKinematics.PhysicalBendSign(pose.Theta2))
        {
            error =
                $"Station {station.StationId} shared action-zero BendSign=" +
                $"{_arm1ActionZeroSolution.BendSign} conflicts with canonical sign " +
                $"{PlanarArmKinematics.PhysicalBendSign(pose.Theta2)}.";
            return false;
        }

        PlanarArmGeometry geometry =
            _arm1ActionZeroSolution.Geometry;
        Vector2 expectedTcp = PlanarArmKinematics.Forward(
            geometry,
            pose,
            baseGlobal);
        float tcpError =
            expectedTcp.DistanceTo(station.Arm1HomeTcp.GlobalPosition);
        if (tcpError > PathEndpointTolerance)
        {
            error =
                $"Station {station.StationId} Home marker conflicts with the " +
                $"canonical action zero by {tcpError:F3}px; expected " +
                $"{FormatVector(expectedTcp)}, marker " +
                $"{FormatVector(station.Arm1HomeTcp.GlobalPosition)}.";
            return false;
        }

        if (DebugStationParameters)
        {
            Vector2 sideTangent =
                new(-motionDirection.Y, motionDirection.X);
            GD.Print(
                $"[StationMotionParameter] station={station.StationId}, " +
                $"axisDistance={targetOffset.Dot(motionDirection):F3}, " +
                $"offsetFromAxis={targetOffset.Dot(sideTangent):F3}, " +
                $"inlineStroke={(station.GlobalPosition - station.Arm1InlineStart.GlobalPosition).Dot(motionDirection):F3}, " +
                $"actionZeroRadius={(station.Arm1HomeTcp.GlobalPosition - baseGlobal).Length():F3}, " +
                $"centered={centered}.");
        }

        error = string.Empty;
        return true;
    }

    private bool TryGetArm1MoverForSample(
        TransferStationNode source,
        TransferStationNode target,
        float normalizedT,
        out Vector2 moverGlobal,
        out string error)
    {
        moverGlobal = _arm1BaseAxis.DockA;
        if (source?.Arm1BaseAnchor == null || target?.Arm1BaseAnchor == null)
        {
            error =
                $"Arm1 transfer {source?.StationId.ToString() ?? "<null>"}->" +
                $"{target?.StationId.ToString() ?? "<null>"} requires both station dock mappings.";
            return false;
        }

        if (!ValidateArm1BaseCalibrationUnchanged(out error))
            return false;

        if (!_arm1BaseAxis.TryResolveDock(
                source.Arm1BaseAnchor.GlobalPosition,
                out float sourceDock,
                out string sourceError))
        {
            error = $"Source station {source.StationId}: {sourceError}";
            return false;
        }

        if (!_arm1BaseAxis.TryResolveDock(
                target.Arm1BaseAnchor.GlobalPosition,
                out float targetDock,
                out string targetError))
        {
            error = $"Target station {target.StationId}: {targetError}";
            return false;
        }

        return _arm1BaseAxis.TryInterpolate(
            sourceDock,
            targetDock,
            Ease(normalizedT),
            out moverGlobal,
            out error);
    }

    private bool ValidateArm1BaseCalibrationUnchanged(out string error)
    {
        if (Arm1DockA == null || Arm1DockB == null)
        {
            error = "Dock A or Dock B scene binding is missing.";
            return false;
        }

        if (!_arm1BaseAxis.MatchesCalibration(
                Arm1DockA.GlobalPosition,
                Arm1DockB.GlobalPosition))
        {
            error =
                $"Dock calibration changed while active; configured " +
                $"A={FormatVector(_arm1BaseAxis.DockA)}, " +
                $"B={FormatVector(_arm1BaseAxis.DockB)}, current " +
                $"A={FormatVector(Arm1DockA.GlobalPosition)}, " +
                $"B={FormatVector(Arm1DockB.GlobalPosition)}.";
            return false;
        }

        error = string.Empty;
        return true;
    }

    private bool TryWriteArm1BasePosition(Vector2 requestedMoverGlobal, string context)
    {
        if (!ValidateArm1BaseCalibrationUnchanged(out string calibrationError))
            return StopForArm1BaseError(context, calibrationError);

        if (!_arm1BaseAxis.TryConstrain(
                requestedMoverGlobal,
                out Vector2 safeMoverGlobal,
                out string constraintError))
        {
            return StopForArm1BaseError(context, constraintError);
        }

        Arm1BaseMover.GlobalPosition = safeMoverGlobal;
        return true;
    }

    private bool StopForArm1BaseError(string context, string detail)
    {
        _running = false;
        ReportError(
            $"Arm1 base motion stopped during {context}. " +
            $"Route='{_route?.DisplayName ?? "<none>"}', step={_sourceStepIndex}, " +
            $"phase={_phase}, source={_sourceStation?.StationId.ToString() ?? "<none>"}, " +
            $"target={_targetStation?.StationId.ToString() ?? "<none>"}, " +
            $"current={FormatVector(Arm1BaseMover?.GlobalPosition ?? Vector2.Zero)}, " +
            $"A={FormatVector(_arm1BaseAxis.DockA)}, " +
            $"B={FormatVector(_arm1BaseAxis.DockB)}. {detail}");
        return false;
    }

    private bool TrySolvePose(
        RobotRig rig,
        Vector2 baseGlobal,
        Vector2 targetGlobal,
        Vector2 toolDirection,
        bool allowProjection,
        out float theta1,
        out float theta2,
        out float theta3,
        out float residual,
        int preferredBendSign = 0)
    {
        theta1 = rig.J2;
        theta2 = rig.J3;
        theta3 = rig.J4;
        residual = float.PositiveInfinity;

        Vector2 toolDir = toolDirection.LengthSquared() > 0.000001f
            ? toolDirection.Normalized()
            : Vector2.Right;
        float toolAngle = toolDir.Angle();
        Vector2 wrist = targetGlobal - Rotate(ToolLocalOffset(rig), toolAngle);
        Vector2 toWrist = wrist - baseGlobal;
        float distance = toWrist.Length();
        float maxReach = Link1Length + Link2Length - Mathf.Max(ReachEpsilon, 0.001f);
        float minReach = Mathf.Abs(Link1Length - Link2Length) + Mathf.Max(ReachEpsilon, 0.001f);

        if (distance > maxReach || distance < minReach)
        {
            if (!allowProjection || toWrist.LengthSquared() <= 0.000001f)
                return false;

            distance = Mathf.Clamp(distance, minReach, maxReach);
            toWrist = toWrist.Normalized() * distance;
        }

        float cosBend =
            (distance * distance - Link1Length * Link1Length - Link2Length * Link2Length) /
            (2f * Link1Length * Link2Length);
        float bendAbs = Mathf.Acos(Mathf.Clamp(cosBend, -1f, 1f));
        float bestScore = float.PositiveInfinity;
        float twoPi = Mathf.Tau;

        for (int sign = -1; sign <= 1; sign += 2)
        {
            if (preferredBendSign != 0 && sign != preferredBendSign)
                continue;

            int minimumTurn = preferredBendSign == 0 ? -1 : 0;
            int maximumTurn = preferredBendSign == 0 ? 1 : 0;
            for (int turn = minimumTurn; turn <= maximumTurn; turn++)
            {
                float bend = sign * bendAbs + turn * twoPi;
                float alpha = toWrist.Angle();
                float beta = Mathf.Atan2(
                    Link2Length * Mathf.Sin(bend),
                    Link1Length + Link2Length * Mathf.Cos(bend));
                float j2 = UnwrapNear(rig.J2, alpha - beta);
                float j3 = preferredBendSign == 0
                    ? UnwrapNear(rig.J3, bend)
                    : bend;
                float j4 = UnwrapNear(rig.J4, toolAngle - j2 - j3);
                float score =
                    Mathf.Abs(j2 - rig.J2) +
                    Mathf.Abs(j3 - rig.J3) +
                    Mathf.Abs(j4 - rig.J4);

                if (score >= bestScore)
                    continue;

                bestScore = score;
                theta1 = j2;
                theta2 = j3;
                theta3 = j4;
            }
        }

        Vector2 actual = ComputeEndEffectorPosition(rig, theta1, theta2, theta3, baseGlobal);
        residual = actual.DistanceTo(targetGlobal);
        return float.IsFinite(theta1) &&
               float.IsFinite(theta2) &&
               float.IsFinite(theta3) &&
               float.IsFinite(residual);
    }

    private Vector2 ComputeEndEffectorPosition(
        RobotRig rig,
        float j2,
        float j3,
        float j4,
        Vector2 baseGlobal)
    {
        float toolAngle = j2 + j3 + j4;
        Vector2 joint3 = baseGlobal + AngleToVector(j2) * Link1Length;
        Vector2 joint4 = joint3 + AngleToVector(j2 + j3) * Link2Length;
        return joint4 + Rotate(ToolLocalOffset(rig), toolAngle);
    }

    private Vector2 ToolLocalOffset(RobotRig rig)
    {
        return rig.EndEffector.Position + PickupLocalOffset;
    }

    private static Vector2 ToolDirectionForSample(
        Vector2 baseGlobal,
        Vector2 tcpGlobal,
        Vector2 fallback)
    {
        Vector2 radial = tcpGlobal - baseGlobal;
        return radial.LengthSquared() > 0.000001f
            ? radial.Normalized()
            : fallback.Normalized();
    }

    private Vector2 PickupGlobalPosition(RobotRig rig)
    {
        return rig.EndEffector.GlobalPosition +
               Rotate(PickupLocalOffset, rig.EndEffector.GlobalRotation);
    }

    private static void ApplyJoints(RobotRig rig, float j2, float j3, float j4)
    {
        rig.J2 = j2;
        rig.J3 = j3;
        rig.J4 = j4;
        rig.Joint2.Rotation = j2;
        rig.Joint3.Rotation = j3;
        rig.Joint4.Rotation = j4;
    }

    private static void RestoreRigAngles(RobotRig rig, float j2, float j3, float j4)
    {
        rig.J2 = j2;
        rig.J3 = j3;
        rig.J4 = j4;
    }

    private void RefreshWafer()
    {
        if (_waferCarrier == TransferArmId.Arm1)
        {
            Wafer.GlobalPosition = PickupGlobalPosition(_arm1);
            Wafer.GlobalRotation = _arm1.EndEffector.GlobalRotation;
            return;
        }

        if (_waferCarrier == TransferArmId.Arm2)
        {
            Wafer.GlobalPosition = PickupGlobalPosition(_arm2);
            Wafer.GlobalRotation = _arm2.EndEffector.GlobalRotation;
            return;
        }

        TransferStationNode station = _stations[_waferStation];
        Wafer.GlobalPosition = station.GlobalPosition;
        Wafer.GlobalRotation = station.PlacementGlobalRotation;
    }

    private float ArrivalProgress()
    {
        float extendPick = ScaledDuration(ExtendToPickDuration);
        float retractPick = ScaledDuration(RetractFromPickDuration);
        float transfer = ScaledDuration(HomeTransferDuration);
        float extendPlace = ScaledDuration(ExtendToPlaceDuration);
        if (_activeRig?.Id == TransferArmId.Arm1 && _arm1TransferMotion != null)
        {
            extendPick = Arm1LocalMotionDuration(
                _arm1TransferMotion.SourcePath);
            retractPick = Arm1LocalMotionDuration(
                _arm1TransferMotion.SourcePath);
            transfer = Arm1ActionZeroTransferDuration(
                _arm1TransferMotion);
            extendPlace = Arm1LocalMotionDuration(
                _arm1TransferMotion.TargetPath);
        }
        else if (_activeRig?.Id == TransferArmId.Arm2 &&
                 Arm2UsePlannedFoldThrough &&
                 _arm2FoldedHomeMotion != null)
        {
            transfer = _arm2FoldedHomeMotion.Duration;
        }
        float total = extendPick + PickDwellDuration + retractPick + transfer + extendPlace;
        if (total <= 0.001f)
            return 0f;

        float elapsed = _phase switch
        {
            TransferExecutionPhase.ExtendToPick =>
                Mathf.Min(_phaseTime, extendPick),
            TransferExecutionPhase.PickDwell =>
                extendPick + Mathf.Min(_phaseTime, PickDwellDuration),
            TransferExecutionPhase.RetractFromPick =>
                extendPick + PickDwellDuration + Mathf.Min(_phaseTime, retractPick),
            TransferExecutionPhase.HomeTransfer =>
                extendPick + PickDwellDuration + retractPick + Mathf.Min(_phaseTime, transfer),
            TransferExecutionPhase.ExtendToPlace =>
                extendPick + PickDwellDuration + retractPick + transfer + Mathf.Min(_phaseTime, extendPlace),
            TransferExecutionPhase.PlaceDwell or TransferExecutionPhase.RetractFromPlace =>
                total,
            _ => 0f
        };

        return Mathf.Clamp(elapsed / total, 0f, 1f);
    }

    private void EmitProgress()
    {
        if (_route == null)
            return;

        StationProgressState[] states = _progressStates.ToArray();
        bool canRun = _configurationValid && _routeAligned && _phase == TransferExecutionPhase.Idle;
        TransferProgressSnapshot snapshot = new(
            _route,
            states,
            _sourceStepIndex,
            _phase,
            _pathPhase,
            _activeRig?.Id ?? TransferArmId.None,
            ArrivalProgress(),
            _running,
            _paused,
            canRun,
            ContinuousEnabled,
            BuildWristSideSnapshot(
                _arm1,
                _arm1ActionZeroSolution),
            BuildWristSideSnapshot(
                _arm2,
                _arm2ActionZeroSolution),
            _diagnostic);
        ProgressChanged?.Invoke(snapshot);
    }

    private TransferWristSideSnapshot BuildWristSideSnapshot(
        RobotRig rig,
        TransferActionZeroSolution actionZero)
    {
        if (rig?.BaseOrigin == null ||
            rig.EndEffector == null ||
            !actionZero.Geometry.IsValid)
        {
            return new TransferWristSideSnapshot(
                rig?.Id ?? TransferArmId.None,
                false,
                TransferWristTopologyRegion.Lateral,
                0,
                float.NaN,
                float.NaN);
        }

        Vector2 toolDirection =
            AngleToVector(rig.EndEffector.GlobalRotation);
        if (!TransferWristTopologyGuard.TryEvaluate(
                actionZero.Geometry,
                rig.BaseOrigin.GlobalPosition,
                PickupGlobalPosition(rig),
                toolDirection,
                actionZero.WristSingularityMargin,
                Mathf.Max(actionZero.WristSingularityMargin, 0.001f),
                out TransferWristTopologyMetrics metrics,
                out _))
        {
            return new TransferWristSideSnapshot(
                rig.Id,
                false,
                TransferWristTopologyRegion.Lateral,
                0,
                float.NaN,
                float.NaN);
        }

        int sideSign = metrics.Region switch
        {
            TransferWristTopologyRegion.Rear => -1,
            TransferWristTopologyRegion.Front => 1,
            _ => 0
        };
        return new TransferWristSideSnapshot(
            rig.Id,
            true,
            metrics.Region,
            sideSign,
            metrics.WristDistance,
            metrics.SignedWristDistance);
    }

    private void ReportError(string message)
    {
        _diagnostic = message;
        GD.PrintErr(message);
    }

    private float ScaledDuration(float configuredDuration)
    {
        return Mathf.Max(0.001f, configuredDuration) *
               (Mathf.Max(ReferenceMotionSpeedDegPerSecond, 0.001f) /
                Mathf.Max(MotionSpeedDegPerSecond, 0.001f));
    }

    private static float Ease(float t)
    {
        t = Mathf.Clamp(t, 0f, 1f);
        return t * t * (3f - 2f * t);
    }

    private static Vector2 AngleToVector(float angle)
    {
        return new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
    }

    private static Vector2 Rotate(Vector2 vector, float angle)
    {
        float cos = Mathf.Cos(angle);
        float sin = Mathf.Sin(angle);
        return new Vector2(
            vector.X * cos - vector.Y * sin,
            vector.X * sin + vector.Y * cos);
    }

    private static float WrapAngle(float angle)
    {
        while (angle <= -Mathf.Pi)
            angle += Mathf.Tau;
        while (angle > Mathf.Pi)
            angle -= Mathf.Tau;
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

    private void PrintArm1ActionZeroPlan(
        TransferArm1ActionZeroPlan plan)
    {
        string sourceDock =
            plan.SourceMover.DistanceTo(_arm1BaseAxis.DockA) <=
            Mathf.Max(Arm1BaseAxisTolerance, 0f)
                ? "A"
                : "B";
        string targetDock =
            plan.TargetMover.DistanceTo(_arm1BaseAxis.DockA) <=
            Mathf.Max(Arm1BaseAxisTolerance, 0f)
                ? "A"
                : "B";
        GD.Print(
            $"[ActionZeroPlan] {_sourceStation.StationId}->{_targetStation.StationId}, " +
            $"dock={sourceDock}->{targetDock}, " +
            $"mover={FormatVector(plan.SourceMover)}->{FormatVector(plan.TargetMover)}, " +
            $"J2={Mathf.RadToDeg(plan.SourceJ2):F2}deg->" +
            $"{Mathf.RadToDeg(plan.TargetJ2):F2}deg, " +
            $"fixedJ3={Mathf.RadToDeg(plan.FixedJ3):F2}deg, " +
            $"fixedJ4={Mathf.RadToDeg(plan.FixedJ4):F2}deg, " +
            $"bendSign={PlanarArmKinematics.PhysicalBendSign(plan.FixedJ3)}, " +
            $"bendMagnitude={Mathf.RadToDeg(Mathf.Abs(PlanarArmKinematics.WrapAngle(plan.FixedJ3))):F2}deg, " +
            $"baseTranslation={plan.HasBaseTranslation}, " +
            $"baseDistance={plan.BaseDistance:F2}px, " +
            $"J2Travel={Mathf.RadToDeg(plan.Joint2Travel):F2}deg, " +
            $"duration={plan.Duration:F3}s.");
    }

    private static float Cross(Vector2 a, Vector2 b)
    {
        return a.X * b.Y - a.Y * b.X;
    }

    private static string FormatJoints(PlanarJointPose pose)
    {
        return
            $"({Mathf.RadToDeg(pose.Theta1):F2}deg, " +
            $"{Mathf.RadToDeg(pose.Theta2):F2}deg, " +
            $"{Mathf.RadToDeg(pose.Theta3):F2}deg)";
    }

    private static string FormatVector(Vector2 value)
    {
        return $"({value.X:F2}, {value.Y:F2})";
    }
}
