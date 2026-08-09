using Godot;
using System;
using System.IO;

public partial class TransferMaskVisualCapture : Node
{
    [Export] public TransferMaskDemoController Demo { get; set; }

    private enum CaptureStage
    {
        Disabled,
        InitialActionZero,
        WaitingForArm2Radial,
        Arm2RadialPaused,
        WaitingForS07ToS06Home,
        S07ToS06HomePaused,
        WaitingForS06Radial,
        S06RadialPaused,
        Complete
    }

    private CaptureStage _stage = CaptureStage.Disabled;
    private string _captureDirectory = string.Empty;
    private TransferProgressSnapshot _snapshot;
    private int _warmupFrames;
    private double _arm2RadialSeconds;
    private double _elapsedSeconds;

    public override void _Ready()
    {
        foreach (string argument in OS.GetCmdlineUserArgs())
        {
            const string prefix = "--transfer-mask-capture-dir=";
            if (argument.StartsWith(prefix, StringComparison.Ordinal))
            {
                _captureDirectory = argument[prefix.Length..];
                break;
            }
        }

        if (Demo == null || string.IsNullOrWhiteSpace(_captureDirectory))
        {
            GD.PrintErr(
                "[TransferMaskVisualCapture] Missing Demo binding or capture directory.");
            GetTree().Quit(2);
            return;
        }

        Directory.CreateDirectory(_captureDirectory);
        Demo.ProgressChanged += OnProgressChanged;
        Demo.SetContinuousEnabled(false);
        Demo.ResetDemo();
        _stage = CaptureStage.InitialActionZero;
    }

    public override void _ExitTree()
    {
        if (Demo != null)
            Demo.ProgressChanged -= OnProgressChanged;
    }

    public override void _Process(double delta)
    {
        if (_stage is CaptureStage.Disabled or CaptureStage.Complete)
            return;

        _elapsedSeconds += delta;
        if (_elapsedSeconds > 120d)
        {
            GD.PrintErr(
                "[TransferMaskVisualCapture] Timed out before the Arm2 radial keyframe.");
            GetTree().Quit(4);
            return;
        }

        switch (_stage)
        {
            case CaptureStage.InitialActionZero:
                _warmupFrames++;
                if (_warmupFrames < 4)
                    return;

                if (!Capture("transfer_mask_arm1_action_zero.png") ||
                    !Capture("transfer_mask_arm2_action_zero.png"))
                {
                    GetTree().Quit(3);
                    return;
                }

                Demo.SetContinuousEnabled(true);
                Demo.RunNext();
                _stage = CaptureStage.WaitingForArm2Radial;
                break;

            case CaptureStage.WaitingForArm2Radial:
                if (_snapshot == null ||
                    _snapshot.ActiveArm != TransferArmId.Arm2 ||
                    _snapshot.ExecutionPhase !=
                    TransferExecutionPhase.ExtendToPick)
                {
                    _arm2RadialSeconds = 0d;
                    return;
                }

                _arm2RadialSeconds += delta;
                if (_arm2RadialSeconds < 0.08d)
                    return;

                Demo.Pause();
                _warmupFrames = 0;
                _stage = CaptureStage.Arm2RadialPaused;
                break;

            case CaptureStage.Arm2RadialPaused:
                _warmupFrames++;
                if (_warmupFrames < 3)
                    return;

                if (!Capture("transfer_mask_arm2_legal_radial.png"))
                {
                    GetTree().Quit(3);
                    return;
                }

                Demo.Resume();
                _arm2RadialSeconds = 0d;
                _stage = CaptureStage.WaitingForS07ToS06Home;
                break;

            case CaptureStage.WaitingForS07ToS06Home:
                if (!IsActiveLeg(
                        TransferStationId.S07,
                        TransferStationId.S06,
                        TransferExecutionPhase.HomeTransfer))
                {
                    _arm2RadialSeconds = 0d;
                    return;
                }

                _arm2RadialSeconds += delta;
                if (_arm2RadialSeconds < 0.15d)
                    return;

                Demo.Pause();
                _warmupFrames = 0;
                _stage = CaptureStage.S07ToS06HomePaused;
                break;

            case CaptureStage.S07ToS06HomePaused:
                _warmupFrames++;
                if (_warmupFrames < 3)
                    return;

                if (!Capture("transfer_mask_arm2_s07_to_s06_home.png"))
                {
                    GetTree().Quit(3);
                    return;
                }

                Demo.Resume();
                _arm2RadialSeconds = 0d;
                _stage = CaptureStage.WaitingForS06Radial;
                break;

            case CaptureStage.WaitingForS06Radial:
                if (!IsActiveLeg(
                        TransferStationId.S07,
                        TransferStationId.S06,
                        TransferExecutionPhase.ExtendToPlace))
                {
                    _arm2RadialSeconds = 0d;
                    return;
                }

                _arm2RadialSeconds += delta;
                if (_arm2RadialSeconds < 0.08d)
                    return;

                Demo.Pause();
                _warmupFrames = 0;
                _stage = CaptureStage.S06RadialPaused;
                break;

            case CaptureStage.S06RadialPaused:
                _warmupFrames++;
                if (_warmupFrames < 3)
                    return;

                if (!Capture("transfer_mask_arm2_s06_radial.png"))
                {
                    GetTree().Quit(3);
                    return;
                }

                GD.Print(
                    "[TransferMaskVisualCapture] PASS: captured Arm1/Arm2 " +
                    "shared Action Zero, explicit joint-space radial motion, " +
                    "and S07-to-S06 J2-only HomeTransfer keyframes.");
                _stage = CaptureStage.Complete;
                GetTree().Quit();
                break;
        }
    }

    private bool IsActiveLeg(
        TransferStationId source,
        TransferStationId target,
        TransferExecutionPhase phase)
    {
        if (_snapshot?.Route?.Steps == null ||
            _snapshot.ActiveArm != TransferArmId.Arm2 ||
            _snapshot.ExecutionPhase != phase)
        {
            return false;
        }

        int index = _snapshot.CurrentSourceStepIndex;
        return index >= 0 &&
               index + 1 < _snapshot.Route.Steps.Count &&
               _snapshot.Route.Steps[index].Station == source &&
               _snapshot.Route.Steps[index + 1].Station == target;
    }

    private void OnProgressChanged(TransferProgressSnapshot snapshot)
    {
        _snapshot = snapshot;
    }

    private bool Capture(string fileName)
    {
        Texture2D viewportTexture = GetViewport()?.GetTexture();
        Image image = viewportTexture?.GetImage();
        if (image == null || image.IsEmpty())
        {
            GD.PrintErr(
                "[TransferMaskVisualCapture] The active renderer did not expose " +
                "a viewport image.");
            return false;
        }

        string path = Path.Combine(_captureDirectory, fileName);
        Error error = image.SavePng(path);
        if (error != Error.Ok)
        {
            GD.PrintErr(
                $"[TransferMaskVisualCapture] Failed to save '{path}': {error}.");
            return false;
        }

        GD.Print($"[TransferMaskVisualCapture] {path}");
        return true;
    }
}
