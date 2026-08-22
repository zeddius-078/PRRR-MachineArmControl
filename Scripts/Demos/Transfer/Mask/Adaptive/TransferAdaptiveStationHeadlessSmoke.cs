using Godot;
using System.Collections.Generic;

public partial class TransferAdaptiveStationHeadlessSmoke : Node
{
    [Export] public TransferAdaptiveStationSizingController Sizing { get; set; }
    [Export] public TransferMaskDemoController Demo { get; set; }

    private readonly Dictionary<StringName, Vector2> _stationCenters = new();
    private TransferProgressSnapshot _snapshot;
    private int _lastStartedSourceIndex = -1;
    private int _frames;

    public override void _Ready()
    {
        if (Sizing == null || Demo == null || Demo.StationsRoot == null)
        {
            Fail("Missing sizing controller, demo, or StationsRoot binding.");
            return;
        }

        CaptureStationCenters();
        if (!Sizing.SetRequestedSize(80f) ||
            !ValidateStationCenters() ||
            !Sizing.SetRequestedSize(120f) ||
            !ValidateStationCenters())
        {
            Fail(
                "Station visual resizing failed or changed a physical station center: " +
                Sizing.LastDiagnostic);
            return;
        }

        float f01Size = Sizing.GetEffectiveSize("F01");
        float f02Size = Sizing.GetEffectiveSize("F02");
        if (f01Size > 80.01f || f02Size > 80.01f)
        {
            Fail(
                $"F01/F02 overlap fit is invalid at requested 120px: " +
                $"F01={f01Size:F2}px, F02={f02Size:F2}px.");
            return;
        }

        Demo.ProgressChanged += OnProgressChanged;
        Demo.SetContinuousEnabled(false);
        Demo.SelectRoute(0);
        Demo.ResetDemo();
    }

    public override void _ExitTree()
    {
        if (Demo != null)
            Demo.ProgressChanged -= OnProgressChanged;
    }

    public override void _Process(double delta)
    {
        _frames++;
        if (_frames > 60000)
        {
            Fail("Watchdog expired before one full adaptive-scene route completed.");
            return;
        }

        if (_snapshot == null)
            return;

        if (!string.IsNullOrEmpty(_snapshot.Diagnostic))
        {
            Fail($"Controller diagnostic: {_snapshot.Diagnostic}");
            return;
        }

        if (!ValidateStationCenters())
        {
            Fail("A station center changed while the transfer route was running.");
            return;
        }

        if (_snapshot.ExecutionPhase != TransferExecutionPhase.Idle)
            return;

        if (_snapshot.CurrentSourceStepIndex == 8)
        {
            GD.Print(
                "[TransferAdaptiveStationHeadlessSmoke] PASS: requested 120px, " +
                "F01/F02 auto-fit without overlap, all station centers stayed " +
                "fixed, and one complete production route finished.");
            GetTree().Quit(0);
            return;
        }

        if (_snapshot.CurrentSourceStepIndex < 0 ||
            _snapshot.CurrentSourceStepIndex > 7 ||
            _lastStartedSourceIndex == _snapshot.CurrentSourceStepIndex)
        {
            return;
        }

        _lastStartedSourceIndex = _snapshot.CurrentSourceStepIndex;
        Demo.RunNext();
    }

    private void CaptureStationCenters()
    {
        _stationCenters.Clear();
        foreach (Node child in Demo.StationsRoot.GetChildren())
        {
            if (child is Node2D station)
                _stationCenters[station.Name] = station.GlobalPosition;
        }
    }

    private bool ValidateStationCenters()
    {
        foreach (Node child in Demo.StationsRoot.GetChildren())
        {
            if (child is not Node2D station ||
                !_stationCenters.TryGetValue(station.Name, out Vector2 expected) ||
                !station.GlobalPosition.IsEqualApprox(expected))
            {
                return false;
            }
        }
        return true;
    }

    private void OnProgressChanged(TransferProgressSnapshot snapshot)
    {
        _snapshot = snapshot;
    }

    private void Fail(string message)
    {
        GD.PrintErr($"[TransferAdaptiveStationHeadlessSmoke] FAIL: {message}");
        GetTree().Quit(1);
    }
}
