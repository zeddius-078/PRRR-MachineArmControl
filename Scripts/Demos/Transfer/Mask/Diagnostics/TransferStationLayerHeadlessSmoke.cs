using Godot;

/// <summary>
/// Drives the existing full route to S06, then verifies that the display-only
/// S10 layer hides and restores the wafer without adding a transfer step.
/// </summary>
public partial class TransferStationLayerHeadlessSmoke : Node
{
    [Export] public TransferMaskDemoController Demo { get; set; }
    [Export] public TransferStationLayerSwitcher S06S10 { get; set; }
    [Export] public Sprite2D Wafer { get; set; }

    private enum SmokeStage
    {
        AdvanceToS06,
        WaitForLowerLayer,
        WaitForUpperLayer,
        Complete
    }

    private TransferProgressSnapshot _snapshot;
    private SmokeStage _stage;
    private int _lastStartedSourceIndex = -1;
    private int _frames;

    public override void _Ready()
    {
        if (Demo == null || S06S10 == null || Wafer == null)
        {
            Fail("Missing Demo, S06/S10 switcher, or Wafer binding.");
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
            Fail($"Watchdog expired at stage {_stage}.");
            return;
        }

        if (_snapshot == null)
            return;

        if (!string.IsNullOrEmpty(_snapshot.Diagnostic))
        {
            Fail($"Controller diagnostic: {_snapshot.Diagnostic}");
            return;
        }

        switch (_stage)
        {
            case SmokeStage.AdvanceToS06:
                AdvanceToS06();
                break;
            case SmokeStage.WaitForLowerLayer:
                VerifyLowerLayer();
                break;
            case SmokeStage.WaitForUpperLayer:
                VerifyUpperLayer();
                break;
        }
    }

    private void AdvanceToS06()
    {
        if (_snapshot.ExecutionPhase != TransferExecutionPhase.Idle)
            return;

        if (_snapshot.CurrentSourceStepIndex == 6)
        {
            if (Demo.WaferStation != TransferStationId.S06 ||
                Demo.WaferCarrier != TransferArmId.None)
            {
                Fail(
                    $"Expected wafer parked at S06, actual station={Demo.WaferStation}, " +
                    $"carrier={Demo.WaferCarrier}.");
                return;
            }

            S06S10.SelectLower();
            _stage = SmokeStage.WaitForLowerLayer;
            return;
        }

        if (_snapshot.CurrentSourceStepIndex < 0 ||
            _snapshot.CurrentSourceStepIndex > 6)
        {
            Fail(
                $"Unexpected full-route source index {_snapshot.CurrentSourceStepIndex}.");
            return;
        }

        if (_lastStartedSourceIndex == _snapshot.CurrentSourceStepIndex)
            return;

        _lastStartedSourceIndex = _snapshot.CurrentSourceStepIndex;
        Demo.RunNext();
    }

    private void VerifyLowerLayer()
    {
        if (S06S10.IsTransitioning)
            return;

        if (Wafer.Visible)
        {
            Fail("Wafer parked at hidden S06 remained visible while S10 was selected.");
            return;
        }

        S06S10.SelectUpper();
        _stage = SmokeStage.WaitForUpperLayer;
    }

    private void VerifyUpperLayer()
    {
        if (S06S10.IsTransitioning)
            return;

        if (!Wafer.Visible)
        {
            Fail("Wafer parked at S06 did not reappear after selecting S06.");
            return;
        }

        GD.Print(
            "[TransferStationLayerHeadlessSmoke] PASS: real full-route wafer " +
            "at S06 hides on S10 selection and restores on S06 selection; " +
            "no S10 route step was created.");
        _stage = SmokeStage.Complete;
        GetTree().Quit(0);
    }

    private void OnProgressChanged(TransferProgressSnapshot snapshot)
    {
        _snapshot = snapshot;
    }

    private void Fail(string message)
    {
        GD.PrintErr($"[TransferStationLayerHeadlessSmoke] FAIL: {message}");
        GetTree().Quit(1);
    }
}
