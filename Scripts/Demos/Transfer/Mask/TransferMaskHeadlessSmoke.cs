using Godot;
using System;

public partial class TransferMaskHeadlessSmoke : Node
{
    [Export(PropertyHint.Range, "1,20,1")]
    public int AutomaticCyclesToRun { get; set; } = 10;

    private enum SmokeStage
    {
        ShuttleOutbound,
        ShuttleReturnReset,
        FullCycle,
        ContinuousRestart,
        GlobalDefaultReturn,
        Complete
    }

    private TransferMaskDemoController _controller;
    private TransferProgressSnapshot _snapshot;
    private SmokeStage _stage;
    private int _pauseFrames;
    private bool _pauseStarted;
    private Vector2 _pausedBase;
    private PlanarJointPose _pausedJoints;
    private int _fullCycleCompletedLegs;
    private int _frames;
    private bool _suppressDiagnostics;
    private bool _jointTrackingReady;
    private PlanarJointPose _previousJoints;
    private Vector2 _previousBase;
    private float _maximumJointStepDegrees;
    private float _maximumBaseStep;
    private bool _automaticCycleRunning;
    private int _automaticCyclesCompleted;
    private float _simulationTime;
    private float _shuttleHomeTransferStart = -1f;
    private float _shuttleOutboundComplete = -1f;
    private bool _arm2PolarTrackingReady;
    private Vector2 _previousArm2TcpOffset;
    private float _arm2ActionZeroBendDegrees;
    private float _arm1ActionZeroBendDegrees;
    private bool _globalDefaultReturnObserved;
    private bool _globalDefaultPauseStarted;
    private bool _arm1HomeTransferTracking;
    private PlanarJointPose _arm1HomeTransferStart;
    private float _maximumHomeTransferJ3DeltaDegrees;
    private float _maximumHomeTransferJ4DeltaDegrees;
    private float _maximumObservedHomeTransferJ3DeltaDegrees;
    private float _maximumObservedHomeTransferJ4DeltaDegrees;
    private float _ebToS03MaximumJ3DeltaDegrees;
    private float _ebToS03MaximumJ4DeltaDegrees;
    private int _validatedArm1HomeTransfers;
    private bool _ebToS03Observed;
    private bool _arm2HomePauseStarted;
    private bool _arm2HomePauseCompleted;
    private PlanarJointPose _pausedArm2Joints;
    private bool _arm2HomeTransferTracking;
    private PlanarJointPose _arm2HomeTransferStart;
    private float _arm2HomeTransferMaximumJ3DeltaDegrees;
    private float _arm2HomeTransferMaximumJ4DeltaDegrees;
    private float _arm2MaximumObservedHomeTransferJ3DeltaDegrees;
    private float _arm2MaximumObservedHomeTransferJ4DeltaDegrees;
    private int _validatedArm2HomeTransfers;
    private bool _s07ToS06Observed;

    public override void _Ready()
    {
        _controller = GetNodeOrNull<TransferMaskDemoController>("TransferMaskDemo");
        if (_controller == null)
        {
            Fail("Target TransferMaskDemoController child is missing.");
            return;
        }

        if (!ValidateInitialArm2ActionZero(out string actionZeroError))
        {
            Fail(actionZeroError);
            return;
        }

        _controller.ProgressChanged += OnProgressChanged;
        _controller.SetContinuousEnabled(false);
        StartRoute(TransferRouteKind.Shuttle);
        _stage = SmokeStage.ShuttleOutbound;
    }

    public override void _ExitTree()
    {
        if (_controller != null)
            _controller.ProgressChanged -= OnProgressChanged;
    }

    public override void _Process(double delta)
    {
        _simulationTime += (float)delta;
        _frames++;
        if (_frames > 120000)
        {
            Fail($"Watchdog expired at stage {_stage}.");
            return;
        }

        if (_controller == null || _snapshot == null)
            return;

        if (!ValidateArm1BaseOnAxis(out string baseError))
        {
            Fail(baseError);
            return;
        }

        if (!TrackArm1Continuity(out string continuityError))
        {
            Fail(continuityError);
            return;
        }

        if (!ValidateArm1ConstrainedHomeTransfer(
                out string homeTransferError))
        {
            Fail(homeTransferError);
            return;
        }

        if (!ValidateArm2J2OnlyHomeTransfer(
                out string arm2HomeTransferError))
        {
            Fail(arm2HomeTransferError);
            return;
        }

        if (!ValidateArm2PolarMotionInterlock(out string polarError))
        {
            Fail(polarError);
            return;
        }

        if (!ValidateParkedMaskPose(out string waferError))
        {
            Fail(waferError);
            return;
        }

        if (!ValidateIdleArm1ActionZero(out string actionZeroError))
        {
            Fail(actionZeroError);
            return;
        }

        switch (_stage)
        {
            case SmokeStage.ShuttleOutbound:
                TickShuttleOutbound();
                break;
            case SmokeStage.ShuttleReturnReset:
                TickShuttleReturnReset();
                break;
            case SmokeStage.FullCycle:
                TickFullCycle();
                break;
            case SmokeStage.ContinuousRestart:
                TickContinuousRestart();
                break;
            case SmokeStage.GlobalDefaultReturn:
                TickGlobalDefaultReturn();
                break;
        }
    }

    private void TickShuttleOutbound()
    {
        if (_snapshot.ExecutionPhase == TransferExecutionPhase.HomeTransfer &&
            !_pauseStarted)
        {
            _shuttleHomeTransferStart = _simulationTime;
            _pauseStarted = true;
            _pauseFrames = 0;
            _pausedBase = _controller.Arm1BaseMover.GlobalPosition;
            _pausedJoints = CurrentArm1Joints();
            _controller.Pause();
            return;
        }

        if (_pauseStarted && _snapshot.IsPaused)
        {
            _pauseFrames++;
            if (_pauseFrames < 12)
                return;

            if (!_controller.Arm1BaseMover.GlobalPosition.IsEqualApprox(_pausedBase) ||
                !JointPoseEqual(CurrentArm1Joints(), _pausedJoints))
            {
                Fail("Pause advanced the Arm1 base or action-zero joint pose.");
                return;
            }

            _controller.Resume();
            return;
        }

        if (_pauseStarted &&
            !_snapshot.IsPaused &&
            _snapshot.ExecutionPhase == TransferExecutionPhase.Idle &&
            _snapshot.CurrentSourceStepIndex == 1)
        {
            _shuttleOutboundComplete = _simulationTime;
            GD.Print(
                "[TransferMaskHeadlessSmoke] Shuttle timing: " +
                $"baseStartsAt={_shuttleHomeTransferStart:F3}s, " +
                $"outboundCompletesAt={_shuttleOutboundComplete:F3}s.");
            _controller.RunNext();
            _stage = SmokeStage.ShuttleReturnReset;
        }
    }

    private void TickShuttleReturnReset()
    {
        if (_snapshot.ExecutionPhase != TransferExecutionPhase.HomeTransfer)
            return;

        Vector2 current = _controller.Arm1BaseMover.GlobalPosition;
        Vector2 dockA = _controller.Arm1DockA.GlobalPosition;
        Vector2 dockB = _controller.Arm1DockB.GlobalPosition;
        if (current.DistanceTo(dockA) <= 2f || current.DistanceTo(dockB) <= 2f)
            return;

        _controller.ResetDemo();
        _jointTrackingReady = false;
        if (!_controller.Arm1BaseMover.GlobalPosition.IsEqualApprox(dockA))
        {
            Fail("Reset during B-to-A transfer did not restore the Shuttle start Dock A.");
            return;
        }

        StartRoute(TransferRouteKind.InboundReturnCycle);
        _fullCycleCompletedLegs = 0;
        _stage = SmokeStage.FullCycle;
    }

    private void TickFullCycle()
    {
        if (_snapshot.ActiveArm == TransferArmId.Arm2 &&
            _snapshot.ExecutionPhase ==
            TransferExecutionPhase.HomeTransfer &&
            !_arm2HomePauseCompleted)
        {
            if (!_arm2HomePauseStarted)
            {
                _arm2HomePauseStarted = true;
                _pauseFrames = 0;
                _pausedArm2Joints = CurrentArm2Joints();
                _controller.Pause();
                return;
            }

            if (_snapshot.IsPaused)
            {
                _pauseFrames++;
                if (_pauseFrames < 12)
                    return;

                if (!JointPoseEqual(
                        CurrentArm2Joints(),
                        _pausedArm2Joints))
                {
                    Fail(
                        "Pause advanced the Arm2 J2-only HomeTransfer pose.");
                    return;
                }

                _controller.Resume();
                _arm2HomePauseCompleted = true;
                return;
            }
        }

        if (_snapshot.ExecutionPhase != TransferExecutionPhase.Idle)
            return;

        int completedLegs = _snapshot.CurrentSourceStepIndex;
        if (completedLegs <= _fullCycleCompletedLegs)
            return;

        _fullCycleCompletedLegs = completedLegs;
        int finalStep = _snapshot.Route.Steps.Count - 1;
        if (completedLegs < finalStep)
        {
            _controller.RunNext();
            return;
        }

        if (!_controller.Arm1BaseMover.GlobalPosition.IsEqualApprox(
                _controller.Arm1DockA.GlobalPosition))
        {
            Fail("Full cycle did not finish with Arm1 parked at Dock A.");
            return;
        }

        _controller.SetContinuousEnabled(true);
        _automaticCycleRunning = false;
        _automaticCyclesCompleted = 0;
        _stage = SmokeStage.ContinuousRestart;
    }

    private void TickContinuousRestart()
    {
        int finalStep = _snapshot.Route.Steps.Count - 1;
        if (!_automaticCycleRunning)
        {
            if (_snapshot.CurrentSourceStepIndex == 0 &&
                _snapshot.ExecutionPhase != TransferExecutionPhase.Idle)
            {
                _automaticCycleRunning = true;
            }
            return;
        }

        if (_snapshot.CurrentSourceStepIndex != finalStep ||
            _snapshot.ExecutionPhase != TransferExecutionPhase.Idle)
        {
            return;
        }

        _automaticCyclesCompleted++;
        _automaticCycleRunning = false;
        if (_automaticCyclesCompleted <
            Mathf.Max(AutomaticCyclesToRun, 1))
            return;

        _controller.SetContinuousEnabled(false);
        _stage = SmokeStage.GlobalDefaultReturn;
    }

    private void TickGlobalDefaultReturn()
    {
        if (_snapshot.ExecutionPhase ==
            TransferExecutionPhase.ReturnToGlobalDefault)
        {
            _globalDefaultReturnObserved = true;
            if (!_globalDefaultPauseStarted)
            {
                _globalDefaultPauseStarted = true;
                _pauseFrames = 0;
                _pausedBase = _controller.Arm1BaseMover.GlobalPosition;
                _pausedJoints = CurrentArm1Joints();
                _controller.Pause();
                return;
            }

            if (_snapshot.IsPaused)
            {
                _pauseFrames++;
                if (_pauseFrames < 12)
                    return;

                if (!_controller.Arm1BaseMover.GlobalPosition.IsEqualApprox(
                        _pausedBase) ||
                    !JointPoseEqual(CurrentArm1Joints(), _pausedJoints))
                {
                    Fail("Pause advanced the long-idle global-default return.");
                    return;
                }

                _controller.Resume();
            }
            return;
        }

        if (!_globalDefaultReturnObserved ||
            _snapshot.ExecutionPhase != TransferExecutionPhase.Idle)
        {
            return;
        }

        Vector2 tcp =
            _controller.Arm1EndEffector.GlobalPosition +
            _controller.PickupLocalOffset.Rotated(
                _controller.Arm1EndEffector.GlobalRotation);
        if (!_controller.Arm1BaseMover.GlobalPosition.IsEqualApprox(
                _controller.Arm1DockA.GlobalPosition) ||
            tcp.DistanceTo(_controller.Arm1ParkTcpA.GlobalPosition) > 2f)
        {
            Fail(
                "Long-idle return did not finish at the single Arm1 global " +
                "default calibration on Dock A.");
            return;
        }

        if (!_ebToS03Observed ||
            _validatedArm1HomeTransfers < 1 ||
            !_s07ToS06Observed ||
            _validatedArm2HomeTransfers < 1 ||
            !_arm2HomePauseCompleted)
        {
            Fail(
                "The HomeTransfer checks did not observe Arm1 EB->S03 " +
                "and Arm2 S07->S06 J2-only transfers, including Pause/Resume.");
            return;
        }

        _stage = SmokeStage.Complete;
        GD.Print(
            "[TransferMaskHeadlessSmoke] PASS: per-station action zero, " +
            "action-zero transfer, delayed global default, A-B bounds, " +
            "station-oriented Mask placement, Arm2 radial/rotation interlock, " +
            $"Pause/Resume, mid-transfer Reset, full cycle and " +
            $"{Mathf.Max(AutomaticCyclesToRun, 1)} automatic cycles. " +
            $"validatedHomeTransfers={_validatedArm1HomeTransfers}, " +
            $"maxHomeTransferDeltaJ3={_maximumObservedHomeTransferJ3DeltaDegrees:F4}deg, " +
            $"maxHomeTransferDeltaJ4={_maximumObservedHomeTransferJ4DeltaDegrees:F4}deg, " +
            $"ebToS03DeltaJ3={_ebToS03MaximumJ3DeltaDegrees:F4}deg, " +
            $"ebToS03DeltaJ4={_ebToS03MaximumJ4DeltaDegrees:F4}deg, " +
            $"arm2HomeDeltaJ3={_arm2MaximumObservedHomeTransferJ3DeltaDegrees:F4}deg, " +
            $"arm2HomeDeltaJ4={_arm2MaximumObservedHomeTransferJ4DeltaDegrees:F4}deg, " +
            $"arm1ActionZeroJ3={_arm1ActionZeroBendDegrees:F2}deg, " +
            $"arm2ActionZeroJ3={_arm2ActionZeroBendDegrees:F2}deg, " +
            $"arm2HomePause={_arm2HomePauseCompleted}, " +
            $"maxJointStep={_maximumJointStepDegrees:F2}deg, " +
            $"maxBaseStep={_maximumBaseStep:F2}px.");
        GetTree().Quit(0);
    }

    private void StartRoute(TransferRouteKind kind)
    {
        int routeIndex = -1;
        for (int i = 0; i < _controller.Routes.Count; i++)
        {
            if (_controller.Routes[i]?.RouteKind == kind)
            {
                routeIndex = i;
                break;
            }
        }

        if (routeIndex < 0)
        {
            Fail($"No route with kind {kind} is configured.");
            return;
        }

        _suppressDiagnostics = true;
        _jointTrackingReady = false;
        try
        {
            _controller.SelectRoute(routeIndex);
            _controller.ResetDemo();
            _controller.RunNext();
        }
        finally
        {
            _suppressDiagnostics = false;
        }
    }

    private bool ValidateArm1BaseOnAxis(out string error)
    {
        Vector2 a = _controller.Arm1DockA.GlobalPosition;
        Vector2 b = _controller.Arm1DockB.GlobalPosition;
        Vector2 current = _controller.Arm1BaseMover.GlobalPosition;
        Vector2 axis = b - a;
        float lengthSquared = axis.LengthSquared();
        if (lengthSquared <= 0.000001f)
        {
            error = "Headless smoke found a degenerate A-B calibration.";
            return false;
        }

        float normalized = (current - a).Dot(axis) / lengthSquared;
        Vector2 projected = a + axis * normalized;
        if (current.DistanceTo(projected) > _controller.Arm1BaseAxisTolerance ||
            normalized < -0.001f ||
            normalized > 1.001f)
        {
            error =
                $"Arm1 base left A-B during {_snapshot.ExecutionPhase}: " +
                $"position={current}, normalized={normalized:F4}.";
            return false;
        }

        error = string.Empty;
        return true;
    }

    private PlanarJointPose CurrentArm1Joints()
    {
        return new PlanarJointPose(
            _controller.Arm1Joint2.Rotation,
            _controller.Arm1Joint3.Rotation,
            _controller.Arm1Joint4.Rotation);
    }

    private PlanarJointPose CurrentArm2Joints()
    {
        return new PlanarJointPose(
            _controller.Arm2Joint2.Rotation,
            _controller.Arm2Joint3.Rotation,
            _controller.Arm2Joint4.Rotation);
    }

    private bool TrackArm1Continuity(out string error)
    {
        PlanarJointPose currentJoints = CurrentArm1Joints();
        Vector2 currentBase = _controller.Arm1BaseMover.GlobalPosition;
        if (!_jointTrackingReady)
        {
            _previousJoints = currentJoints;
            _previousBase = currentBase;
            _jointTrackingReady = true;
            error = string.Empty;
            return true;
        }

        PlanarJointPose previousJoints = _previousJoints;
        float jointStep = Mathf.RadToDeg(Mathf.Max(
            Mathf.Abs(Mathf.AngleDifference(
                previousJoints.Theta1,
                currentJoints.Theta1)),
            Mathf.Max(
                Mathf.Abs(Mathf.AngleDifference(
                    previousJoints.Theta2,
                    currentJoints.Theta2)),
                Mathf.Abs(Mathf.AngleDifference(
                    previousJoints.Theta3,
                    currentJoints.Theta3)))));
        float baseStep = currentBase.DistanceTo(_previousBase);
        _maximumJointStepDegrees = Mathf.Max(_maximumJointStepDegrees, jointStep);
        _maximumBaseStep = Mathf.Max(_maximumBaseStep, baseStep);
        _previousJoints = currentJoints;
        _previousBase = currentBase;

        if (jointStep > 15f)
        {
            error =
                $"Arm1 joint pose jumped {jointStep:F2} degrees in one frame during " +
                $"{_snapshot.ExecutionPhase}, stage={_stage}, frame={_frames}, " +
                $"step={_snapshot.CurrentSourceStepIndex}, " +
                $"previous=({previousJoints.Theta1:F3}," +
                $"{previousJoints.Theta2:F3},{previousJoints.Theta3:F3}), " +
                $"current=({currentJoints.Theta1:F3}," +
                $"{currentJoints.Theta2:F3},{currentJoints.Theta3:F3}).";
            return false;
        }

        if (baseStep > 10f)
        {
            error =
                $"Arm1 base jumped {baseStep:F2}px in one frame during " +
                $"{_snapshot.ExecutionPhase}.";
            return false;
        }

        error = string.Empty;
        return true;
    }

    private bool ValidateArm1ConstrainedHomeTransfer(out string error)
    {
        bool isArm1HomeTransfer =
            _snapshot.ActiveArm == TransferArmId.Arm1 &&
            _snapshot.ExecutionPhase == TransferExecutionPhase.HomeTransfer &&
            !_snapshot.IsPaused;
        if (!isArm1HomeTransfer)
        {
            if (_arm1HomeTransferTracking)
            {
                _arm1HomeTransferTracking = false;
                _validatedArm1HomeTransfers++;
                if (_maximumHomeTransferJ3DeltaDegrees > 0.1f ||
                    _maximumHomeTransferJ4DeltaDegrees > 0.1f)
                {
                    error =
                        $"Arm1 constrained HomeTransfer changed its folded joints: " +
                        $"maxDeltaJ3={_maximumHomeTransferJ3DeltaDegrees:F4}deg, " +
                        $"maxDeltaJ4={_maximumHomeTransferJ4DeltaDegrees:F4}deg.";
                    return false;
                }
            }

            error = string.Empty;
            return true;
        }

        PlanarJointPose current = CurrentArm1Joints();
        if (!_arm1HomeTransferTracking)
        {
            _arm1HomeTransferTracking = true;
            _arm1HomeTransferStart = current;
            _maximumHomeTransferJ3DeltaDegrees = 0f;
            _maximumHomeTransferJ4DeltaDegrees = 0f;
        }

        _maximumHomeTransferJ3DeltaDegrees = Mathf.Max(
            _maximumHomeTransferJ3DeltaDegrees,
            Mathf.RadToDeg(Mathf.Abs(Mathf.AngleDifference(
                _arm1HomeTransferStart.Theta2,
                current.Theta2))));
        _maximumHomeTransferJ4DeltaDegrees = Mathf.Max(
            _maximumHomeTransferJ4DeltaDegrees,
            Mathf.RadToDeg(Mathf.Abs(Mathf.AngleDifference(
                _arm1HomeTransferStart.Theta3,
                current.Theta3))));
        _maximumObservedHomeTransferJ3DeltaDegrees = Mathf.Max(
            _maximumObservedHomeTransferJ3DeltaDegrees,
            _maximumHomeTransferJ3DeltaDegrees);
        _maximumObservedHomeTransferJ4DeltaDegrees = Mathf.Max(
            _maximumObservedHomeTransferJ4DeltaDegrees,
            _maximumHomeTransferJ4DeltaDegrees);

        int sourceIndex = _snapshot.CurrentSourceStepIndex;
        if (sourceIndex >= 0 &&
            sourceIndex + 1 < _snapshot.Route.Steps.Count &&
            _snapshot.Route.Steps[sourceIndex].Station ==
            TransferStationId.EB &&
            _snapshot.Route.Steps[sourceIndex + 1].Station ==
            TransferStationId.S03)
        {
            _ebToS03Observed = true;
            _ebToS03MaximumJ3DeltaDegrees = Mathf.Max(
                _ebToS03MaximumJ3DeltaDegrees,
                _maximumHomeTransferJ3DeltaDegrees);
            _ebToS03MaximumJ4DeltaDegrees = Mathf.Max(
                _ebToS03MaximumJ4DeltaDegrees,
                _maximumHomeTransferJ4DeltaDegrees);
        }

        error = string.Empty;
        return true;
    }

    private bool ValidateArm2J2OnlyHomeTransfer(out string error)
    {
        bool isArm2HomeTransfer =
            _snapshot.ActiveArm == TransferArmId.Arm2 &&
            _snapshot.ExecutionPhase == TransferExecutionPhase.HomeTransfer &&
            !_snapshot.IsPaused;
        if (!isArm2HomeTransfer)
        {
            if (_arm2HomeTransferTracking)
            {
                _arm2HomeTransferTracking = false;
                _validatedArm2HomeTransfers++;
                if (_arm2HomeTransferMaximumJ3DeltaDegrees > 0.1f ||
                    _arm2HomeTransferMaximumJ4DeltaDegrees > 0.1f)
                {
                    error =
                        "Arm2 J2-only HomeTransfer changed its folded joints: " +
                        $"maxDeltaJ3={_arm2HomeTransferMaximumJ3DeltaDegrees:F4}deg, " +
                        $"maxDeltaJ4={_arm2HomeTransferMaximumJ4DeltaDegrees:F4}deg.";
                    return false;
                }
            }

            error = string.Empty;
            return true;
        }

        PlanarJointPose current = CurrentArm2Joints();
        if (!_arm2HomeTransferTracking)
        {
            _arm2HomeTransferTracking = true;
            _arm2HomeTransferStart = current;
            _arm2HomeTransferMaximumJ3DeltaDegrees = 0f;
            _arm2HomeTransferMaximumJ4DeltaDegrees = 0f;
        }

        _arm2HomeTransferMaximumJ3DeltaDegrees = Mathf.Max(
            _arm2HomeTransferMaximumJ3DeltaDegrees,
            Mathf.RadToDeg(Mathf.Abs(Mathf.AngleDifference(
                _arm2HomeTransferStart.Theta2,
                current.Theta2))));
        _arm2HomeTransferMaximumJ4DeltaDegrees = Mathf.Max(
            _arm2HomeTransferMaximumJ4DeltaDegrees,
            Mathf.RadToDeg(Mathf.Abs(Mathf.AngleDifference(
                _arm2HomeTransferStart.Theta3,
                current.Theta3))));
        _arm2MaximumObservedHomeTransferJ3DeltaDegrees = Mathf.Max(
            _arm2MaximumObservedHomeTransferJ3DeltaDegrees,
            _arm2HomeTransferMaximumJ3DeltaDegrees);
        _arm2MaximumObservedHomeTransferJ4DeltaDegrees = Mathf.Max(
            _arm2MaximumObservedHomeTransferJ4DeltaDegrees,
            _arm2HomeTransferMaximumJ4DeltaDegrees);

        int sourceIndex = _snapshot.CurrentSourceStepIndex;
        if (sourceIndex >= 0 &&
            sourceIndex + 1 < _snapshot.Route.Steps.Count &&
            _snapshot.Route.Steps[sourceIndex].Station ==
            TransferStationId.S07 &&
            _snapshot.Route.Steps[sourceIndex + 1].Station ==
            TransferStationId.S06)
        {
            _s07ToS06Observed = true;
        }

        error = string.Empty;
        return true;
    }

    private bool ValidateArm2PolarMotionInterlock(out string error)
    {
        if (_snapshot.ActiveArm != TransferArmId.Arm2 ||
            _snapshot.ExecutionPhase == TransferExecutionPhase.Idle ||
            _snapshot.IsPaused)
        {
            _arm2PolarTrackingReady = false;
            error = string.Empty;
            return true;
        }

        Vector2 tcp =
            _controller.Arm2EndEffector.GlobalPosition +
            _controller.PickupLocalOffset.Rotated(
                _controller.Arm2EndEffector.GlobalRotation);
        Vector2 offset = tcp - _controller.Arm2BaseOrigin.GlobalPosition;
        if (!_arm2PolarTrackingReady)
        {
            _previousArm2TcpOffset = offset;
            _arm2PolarTrackingReady = true;
            error = string.Empty;
            return true;
        }

        float radialStep =
            Mathf.Abs(offset.Length() - _previousArm2TcpOffset.Length());
        float angularStep = Mathf.Abs(Mathf.AngleDifference(
            _previousArm2TcpOffset.Angle(),
            offset.Angle()));
        float tangentialStep =
            Mathf.Min(offset.Length(), _previousArm2TcpOffset.Length()) *
            angularStep;
        _previousArm2TcpOffset = offset;

        float motionTolerance = _controller.Arm2PolarInterlockTolerance;
        if (radialStep > motionTolerance &&
            tangentialStep > motionTolerance)
        {
            error =
                $"Arm2 violated the polar motion interlock during " +
                $"{_snapshot.ExecutionPhase}: radialStep={radialStep:F3}px, " +
                $"tangentialStep={tangentialStep:F3}px.";
            return false;
        }

        error = string.Empty;
        return true;
    }

    private bool ValidateInitialArm2ActionZero(out string error)
    {
        Vector2 tcp =
            _controller.Arm2EndEffector.GlobalPosition +
            _controller.PickupLocalOffset.Rotated(
                _controller.Arm2EndEffector.GlobalRotation);
        float actualRadius =
            tcp.DistanceTo(_controller.Arm2BaseOrigin.GlobalPosition);
        float expectedRadius =
            _controller.Arm2ActionZeroTcp.GlobalPosition.DistanceTo(
                _controller.Arm2BaseOrigin.GlobalPosition);
        float physicalBend = Mathf.Wrap(
            _controller.Arm2Joint3.Rotation,
            -Mathf.Pi,
            Mathf.Pi);
        _arm2ActionZeroBendDegrees = Mathf.RadToDeg(physicalBend);

        if (Mathf.Abs(actualRadius - expectedRadius) >
            _controller.Arm2PolarInterlockTolerance)
        {
            error =
                $"Arm2 waiting pose is not at the action-zero marker radius: " +
                $"actual={actualRadius:F3}px, expected={expectedRadius:F3}px.";
            return false;
        }

        PlanarArmGeometry geometry = new(
            _controller.Link1Length,
            _controller.Link2Length,
            _controller.Arm2EndEffector.Position +
            _controller.PickupLocalOffset,
            _controller.ReachEpsilon);
        Vector2 radial = tcp - _controller.Arm2BaseOrigin.GlobalPosition;
        if (!TransferActionZeroConstraint.TryValidate(
                geometry,
                _controller.Arm2BaseOrigin.GlobalPosition,
                tcp,
                radial,
                physicalBend,
                _controller.Arm2ActionZeroBendSign,
                Mathf.DegToRad(
                    _controller.Arm2ActionZeroTargetBendDegrees),
                Mathf.DegToRad(
                    _controller.ActionZeroBendToleranceDegrees),
                _controller.Arm2ActionZeroExpectedWristSide,
                Mathf.Max(_controller.ReachEpsilon, 0f),
                Mathf.Max(_controller.PathResidualTolerance, 0.001f),
                out _,
                out string constraintError))
        {
            error =
                $"Arm2 waiting pose violates its action-zero constraint: " +
                constraintError;
            return false;
        }

        error = string.Empty;
        return true;
    }

    private bool ValidateParkedMaskPose(out string error)
    {
        int routeStepIndex;
        switch (_snapshot.ExecutionPhase)
        {
            case TransferExecutionPhase.Idle:
            case TransferExecutionPhase.ExtendToPick:
            case TransferExecutionPhase.ReturnToGlobalDefault:
                routeStepIndex = _snapshot.CurrentSourceStepIndex;
                break;
            case TransferExecutionPhase.PlaceDwell:
            case TransferExecutionPhase.RetractFromPlace:
                routeStepIndex = _snapshot.CurrentSourceStepIndex + 1;
                break;
            default:
                error = string.Empty;
                return true;
        }

        if (routeStepIndex < 0 ||
            routeStepIndex >= _snapshot.Route.Steps.Count)
        {
            error = $"Parked Mask route step {routeStepIndex} is invalid.";
            return false;
        }

        TransferStationId stationId =
            _snapshot.Route.Steps[routeStepIndex].Station;
        TransferStationNode station = null;
        foreach (Node child in _controller.StationsRoot.GetChildren())
        {
            if (child is TransferStationNode candidate &&
                candidate.StationId == stationId)
            {
                station = candidate;
                break;
            }
        }

        if (station == null)
        {
            error = $"Parked Mask station {stationId} is missing.";
            return false;
        }

        float positionError =
            _controller.Wafer.GlobalPosition.DistanceTo(station.GlobalPosition);
        float rotationError = Mathf.Abs(Mathf.AngleDifference(
            _controller.Wafer.GlobalRotation,
            station.PlacementGlobalRotation));
        if (positionError > 0.05f || rotationError > 0.001f)
        {
            error =
                $"Mask is not fixed to {stationId}: " +
                $"positionError={positionError:F4}px, " +
                $"rotationError={Mathf.RadToDeg(rotationError):F4}deg.";
            return false;
        }

        error = string.Empty;
        return true;
    }

    private bool ValidateIdleArm1ActionZero(out string error)
    {
        if (_snapshot.ExecutionPhase != TransferExecutionPhase.Idle ||
            _snapshot.CurrentSourceStepIndex < 0 ||
            _snapshot.CurrentSourceStepIndex >= _snapshot.Route.Steps.Count)
        {
            error = string.Empty;
            return true;
        }

        TransferStationId stationId =
            _snapshot.Route.Steps[_snapshot.CurrentSourceStepIndex].Station;
        TransferStationNode station = null;
        foreach (Node child in _controller.StationsRoot.GetChildren())
        {
            if (child is TransferStationNode candidate &&
                candidate.StationId == stationId)
            {
                station = candidate;
                break;
            }
        }

        if (station == null ||
            !station.Supports(TransferArmId.Arm1) ||
            station.Arm1HomeTcp == null ||
            _globalDefaultReturnObserved)
        {
            error = string.Empty;
            return true;
        }

        Vector2 tcp =
            _controller.Arm1EndEffector.GlobalPosition +
            _controller.PickupLocalOffset.Rotated(
                _controller.Arm1EndEffector.GlobalRotation);
        float residual = tcp.DistanceTo(station.Arm1HomeTcp.GlobalPosition);
        if (residual > 2f)
        {
            error =
                $"Arm1 idle pose at {stationId} is not its action zero: " +
                $"TCP residual={residual:F3}px.";
            return false;
        }

        float bend = PlanarArmKinematics.WrapAngle(
            _controller.Arm1Joint3.Rotation);
        _arm1ActionZeroBendDegrees = Mathf.RadToDeg(bend);
        PlanarArmGeometry geometry = new(
            _controller.Link1Length,
            _controller.Link2Length,
            _controller.Arm1EndEffector.Position +
            _controller.PickupLocalOffset,
            _controller.ReachEpsilon);
        Vector2 toolDirection =
            Vector2.FromAngle(_controller.Arm1EndEffector.GlobalRotation);
        if (!TransferActionZeroConstraint.TryValidate(
                geometry,
                _controller.Arm1BaseOrigin.GlobalPosition,
                tcp,
                toolDirection,
                bend,
                _controller.Arm1ActionZeroBendSign,
                Mathf.DegToRad(
                    _controller.Arm1ActionZeroTargetBendDegrees),
                Mathf.DegToRad(
                    _controller.ActionZeroBendToleranceDegrees),
                _controller.Arm1ActionZeroExpectedWristSide,
                Mathf.Max(_controller.ReachEpsilon, 0f),
                Mathf.Max(_controller.PathResidualTolerance, 0.001f),
                out _,
                out string constraintError))
        {
            error =
                $"Arm1 idle action zero at {stationId} is invalid: " +
                constraintError;
            return false;
        }

        error = string.Empty;
        return true;
    }

    private static bool JointPoseEqual(PlanarJointPose a, PlanarJointPose b)
    {
        return Mathf.IsEqualApprox(a.Theta1, b.Theta1) &&
               Mathf.IsEqualApprox(a.Theta2, b.Theta2) &&
               Mathf.IsEqualApprox(a.Theta3, b.Theta3);
    }

    private void OnProgressChanged(TransferProgressSnapshot snapshot)
    {
        _snapshot = snapshot;
        if (!_suppressDiagnostics && !string.IsNullOrEmpty(snapshot.Diagnostic))
            Fail($"Controller diagnostic: {snapshot.Diagnostic}");
    }

    private void Fail(string message)
    {
        GD.PrintErr($"[TransferMaskHeadlessSmoke] FAIL: {message}");
        GetTree().Quit(1);
    }
}
