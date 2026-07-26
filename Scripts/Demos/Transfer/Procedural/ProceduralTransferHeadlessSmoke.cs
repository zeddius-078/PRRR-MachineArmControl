using Godot;
using System;

public partial class ProceduralTransferHeadlessSmoke : Node
{
    private ProceduralTransferController _controller;
    private Vector2 _previousTcp;
    private Vector2 _initialBase;
    private float _elapsed;
    private float _extendElapsed;
    private float _extendDistance;
    private float _maximumTcpSpeed;
    private float _maximumBaseDisplacement;
    private int _warmupFrames;
    private bool _started;
    private bool _reachedDwell;

    public override void _Ready()
    {
        _controller = GetNodeOrNull<ProceduralTransferController>(
            "ProceduralTransferDemo");
        if (_controller == null)
        {
            Fail("ProceduralTransferDemo controller instance is missing.");
            return;
        }

        if (_controller.BaseOrigin == null ||
            _controller.EndEffector == null ||
            _controller.RunButton == null ||
            _controller.PhaseLabel == null)
        {
            Fail("Controller runtime nodes are not ready.");
        }
    }

    public override void _Process(double delta)
    {
        if (_controller == null)
            return;

        float dt = (float)delta;
        if (!_started)
        {
            _warmupFrames++;
            if (_warmupFrames < 3)
                return;

            _initialBase = _controller.BaseOrigin.GlobalPosition;
            _previousTcp = PickupGlobalPosition();
            _controller.RunButton.EmitSignal(Button.SignalName.Pressed);
            _started = true;
            return;
        }

        _elapsed += dt;
        Vector2 tcp = PickupGlobalPosition();
        float stepDistance = tcp.DistanceTo(_previousTcp);
        _maximumTcpSpeed = Mathf.Max(
            _maximumTcpSpeed,
            stepDistance / Mathf.Max(dt, 0.000001f));
        _maximumBaseDisplacement = Mathf.Max(
            _maximumBaseDisplacement,
            _controller.BaseOrigin.GlobalPosition.DistanceTo(_initialBase));

        string phase = _controller.PhaseLabel.Text;
        if (!_reachedDwell)
        {
            _extendElapsed += dt;
            _extendDistance += stepDistance;
            if (phase.Contains("Pick wafer", StringComparison.Ordinal) ||
                phase.Contains("Place wafer", StringComparison.Ordinal))
            {
                _reachedDwell = true;
                ValidateExtendMeasurement();
            }
        }
        else if (phase.Contains("Phase: Idle", StringComparison.Ordinal))
        {
            GD.Print(
                "[ProceduralTransferHeadlessSmoke] PASS: " +
                $"extend={_extendElapsed:F3}s, " +
                $"tcpDistance={_extendDistance:F2}px, " +
                $"maxTcpSpeed={_maximumTcpSpeed:F2}px/s, " +
                $"baseDisplacement={_maximumBaseDisplacement:F3}px.");
            GetTree().Quit(0);
            return;
        }

        _previousTcp = tcp;
        if (_elapsed > 15f)
            Fail($"Timed out in phase '{phase}'.");
    }

    private void ValidateExtendMeasurement()
    {
        float requestedSpeed = Mathf.Clamp(
            _controller.EndEffectorSpeedPxPerSecond,
            100f,
            1200f);
        float rampDuration = Mathf.Clamp(
            _controller.MotionRampDuration,
            0.02f,
            0.25f);
        float expectedDuration = _extendDistance / requestedSpeed + rampDuration;
        float frameTolerance = 3f / 60f;

        if (Mathf.Abs(_extendElapsed - expectedDuration) >
            frameTolerance + 0.04f)
        {
            Fail(
                "Extend duration is not governed by TCP arc length: " +
                $"actual={_extendElapsed:F3}s, expected={expectedDuration:F3}s, " +
                $"distance={_extendDistance:F2}px, speed={requestedSpeed:F2}px/s.");
            return;
        }

        if (_maximumTcpSpeed < requestedSpeed * 0.90f)
        {
            Fail(
                "TCP never reaches the requested cruise speed: " +
                $"peak={_maximumTcpSpeed:F2}px/s, requested={requestedSpeed:F2}px/s.");
        }
    }

    private Vector2 PickupGlobalPosition()
    {
        float angle = _controller.EndEffector.GlobalRotation;
        Vector2 offset = _controller.PickupLocalOffset.Rotated(angle);
        return _controller.EndEffector.GlobalPosition + offset;
    }

    private void Fail(string message)
    {
        GD.PrintErr($"[ProceduralTransferHeadlessSmoke] FAIL: {message}");
        GetTree().Quit(1);
    }
}
