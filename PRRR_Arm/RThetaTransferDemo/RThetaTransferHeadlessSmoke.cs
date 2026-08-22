using Godot;
using System;

/// <summary>
/// R+theta Demo 的运行时契约测试：
/// 1. 八方向工位开口都必须朝向基座。
/// 2. 末端承片点必须等于 Base + R*u(theta)。
/// 3. 径向阶段 theta 必须保持常数，旋转阶段 R 必须保持安全半径。
/// 4. 完成一次取片和一次放片后回到 Idle。
/// </summary>
public partial class RThetaTransferHeadlessSmoke : Node
{
    private RThetaTransferController _controller;
    private string _previousPhase = string.Empty;
    private float _radialTheta;
    private float _elapsed;
    private int _warmupFrames;
    private int _completedCycles;
    private bool _started;
    private bool _sawRotation;
    private bool _sawExtension;
    private bool _sawRetraction;
    private float _maximumPickupError;

    public override void _Ready()
    {
        _controller = GetNodeOrNull<RThetaTransferController>("RThetaTransferDemo");
        if (_controller == null)
            Fail("RThetaTransferDemo controller instance is missing.");
    }

    public override void _Process(double delta)
    {
        if (_controller == null)
            return;

        if (!_started)
        {
            _warmupFrames++;
            if (_warmupFrames < 3)
                return;

            ValidateClosedFormGrid();
            ValidateStationOrientationAtEightDirections();
            if (!_controller.SetPolarTarget(500f, 60f))
            {
                Fail("Unable to configure the initial polar target.");
                return;
            }

            _controller.StartCycle();
            _started = true;
            return;
        }

        _elapsed += (float)delta;
        ValidateCurrentPose();
        TrackPhaseContracts();

        if (_controller.IsIdle)
        {
            _completedCycles++;
            if (_completedCycles == 1)
            {
                if (!_controller.IsCarryingWafer)
                {
                    Fail("The first cycle did not pick the wafer.");
                    return;
                }

                _controller.StartCycle();
            }
            else
            {
                if (_controller.IsCarryingWafer)
                {
                    Fail("The second cycle did not place the wafer.");
                    return;
                }

                if (!_sawRotation || !_sawExtension || !_sawRetraction)
                {
                    Fail("The complete rotate/extend/retract state sequence was not observed.");
                    return;
                }

                GD.Print(
                    "[RThetaTransferHeadlessSmoke] PASS: " +
                    $"cycles={_completedCycles}, " +
                    $"maxPickupError={_maximumPickupError:F4}px, " +
                    "eight station mouth orientations aligned.");
                GetTree().Quit(0);
                return;
            }
        }

        if (_elapsed > 12f)
            Fail($"Timed out in phase '{_controller.CurrentPhase}'.");
    }

    private void ValidateStationOrientationAtEightDirections()
    {
        float[] angles = { 0f, 45f, 90f, 135f, 180f, -135f, -90f, -45f };
        foreach (float angleDeg in angles)
        {
            if (!_controller.SetPolarTarget(500f, angleDeg))
            {
                Fail($"Unable to set station angle {angleDeg:F0} deg.");
                return;
            }

            Vector2 outward = Vector2.FromAngle(Mathf.DegToRad(angleDeg));
            Vector2 mouthDirection = _controller.CurrentStationMouthDirection.Normalized();
            if (mouthDirection.Dot(-outward) < 0.9999f)
            {
                Fail(
                    $"Station mouth is not facing the base at theta={angleDeg:F0} deg: " +
                    $"mouth={mouthDirection}, expected={-outward}.");
                return;
            }

            Vector2 stationOffset = _controller.StationVisual.GlobalPosition -
                                    _controller.TargetGlobalPosition;
            if (Mathf.Abs(Cross(stationOffset, outward)) > 0.01f ||
                stationOffset.Dot(outward) < 0f)
            {
                Fail(
                    $"Station center is not placed on the radial line at theta={angleDeg:F0} deg: " +
                    $"offset={stationOffset}.");
                return;
            }
        }
    }

    private void ValidateClosedFormGrid()
    {
        float[] radii = { 120f, 180f, 320f, 500f, 586f };
        float[] anglesDeg = { 0f, 45f, 90f, 135f, 180f, -135f, -90f, -45f };
        float linkLength = _controller.CoupledLinkLength;
        float toolOffset = _controller.ToolRootOffset + _controller.PickupLocalOffset.X;

        foreach (int branch in new[] { -1, 1 })
        {
            foreach (float radius in radii)
            {
                foreach (float angleDeg in anglesDeg)
                {
                    float theta = Mathf.DegToRad(angleDeg);
                    RThetaMotionState state = new(radius, theta, branch);
                    if (!RThetaKinematics.TrySolve(
                            state,
                            linkLength,
                            toolOffset,
                            out RThetaJointSolution solution))
                    {
                        Fail(
                            $"Closed-form solver rejected R={radius:F0}, " +
                            $"theta={angleDeg:F0}, branch={branch}.");
                        return;
                    }

                    Vector2 forward =
                        Vector2.FromAngle(solution.Joint2) * linkLength +
                        Vector2.FromAngle(solution.Joint2 + solution.Joint3) * linkLength +
                        Vector2.FromAngle(
                            solution.Joint2 + solution.Joint3 + solution.Joint4) * toolOffset;
                    Vector2 expected = RThetaKinematics.PickupOffset(radius, theta);
                    if (forward.DistanceTo(expected) > 0.001f)
                    {
                        Fail(
                            $"Closed-form FK mismatch at R={radius:F0}, theta={angleDeg:F0}, " +
                            $"branch={branch}: actual={forward}, expected={expected}.");
                        return;
                    }
                }
            }
        }
    }

    private void ValidateCurrentPose()
    {
        Vector2 expectedPickup = _controller.BaseOrigin.GlobalPosition +
                                 RThetaKinematics.PickupOffset(
                                     _controller.CurrentRadius,
                                     _controller.CurrentTheta);
        float pickupError = expectedPickup.DistanceTo(_controller.CurrentPickupGlobalPosition);
        _maximumPickupError = Mathf.Max(_maximumPickupError, pickupError);
        if (pickupError > 0.05f)
        {
            Fail(
                $"Forward transform disagrees with polar state: error={pickupError:F4}px, " +
                $"R={_controller.CurrentRadius:F2}, theta={_controller.CurrentThetaDeg:F2}deg.");
            return;
        }

        float toolAngleError = Mathf.Abs(AngleDelta(
            _controller.CurrentJoint2 +
            _controller.CurrentJoint3 +
            _controller.CurrentJoint4,
            _controller.CurrentTheta));
        if (toolAngleError > 0.0001f)
        {
            Fail($"Joint sum does not equal theta: error={Mathf.RadToDeg(toolAngleError):F5}deg.");
            return;
        }

        float couplingError = Mathf.Abs(
            _controller.CurrentJoint3 + 2f * _controller.CurrentJoint4);
        if (couplingError > 0.0001f)
            Fail($"Coupled joint relation q3 + 2*q4 = 0 failed: error={couplingError:F6}rad.");
    }

    private void TrackPhaseContracts()
    {
        string phase = _controller.CurrentPhase;
        if (!string.Equals(phase, _previousPhase, StringComparison.Ordinal))
        {
            if (phase.Contains("Radial", StringComparison.Ordinal))
                _radialTheta = _controller.CurrentTheta;
            _previousPhase = phase;
        }

        if (phase.Contains("Rotate", StringComparison.Ordinal))
        {
            _sawRotation = true;
            if (Mathf.Abs(_controller.CurrentRadius - _controller.SafeRadius) > 0.001f)
                Fail("R changed during the theta-only rotation phase.");
        }
        else if (phase.Contains("Radial extend", StringComparison.Ordinal))
        {
            _sawExtension = true;
            if (Mathf.Abs(AngleDelta(_controller.CurrentTheta, _radialTheta)) > 0.0001f)
                Fail("Theta drifted during radial extension.");
        }
        else if (phase.Contains("Radial retract", StringComparison.Ordinal))
        {
            _sawRetraction = true;
            if (Mathf.Abs(AngleDelta(_controller.CurrentTheta, _radialTheta)) > 0.0001f)
                Fail("Theta drifted during radial retraction.");
        }
    }

    private static float AngleDelta(float from, float to)
    {
        return Mathf.PosMod(to - from + Mathf.Pi, Mathf.Tau) - Mathf.Pi;
    }

    private static float Cross(Vector2 a, Vector2 b)
    {
        return a.X * b.Y - a.Y * b.X;
    }

    private void Fail(string message)
    {
        GD.PrintErr($"[RThetaTransferHeadlessSmoke] FAIL: {message}");
        GetTree().Quit(1);
    }
}
