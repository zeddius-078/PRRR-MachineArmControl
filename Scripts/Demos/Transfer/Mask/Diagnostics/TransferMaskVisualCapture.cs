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
        WaitingForFoldThroughSingular,
        FoldThroughSingularPaused,
        WaitingForFoldThroughRear,
        FoldThroughRearPaused,
        WaitingForTargetFront,
        TargetFrontPaused,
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
                _stage = CaptureStage.WaitingForFoldThroughSingular;
                break;

            case CaptureStage.WaitingForFoldThroughSingular:
                if (_snapshot?.ActiveArm != TransferArmId.Arm2 ||
                    _snapshot.ExecutionPhase !=
                    TransferExecutionPhase.HomeTransfer ||
                    _snapshot.Arm2WristSide.Region !=
                    TransferWristTopologyRegion.Singular)
                {
                    return;
                }

                Demo.Pause();
                _warmupFrames = 0;
                _stage = CaptureStage.FoldThroughSingularPaused;
                break;

            case CaptureStage.FoldThroughSingularPaused:
                _warmupFrames++;
                if (_warmupFrames < 3)
                    return;

                if (!Capture(
                        "transfer_mask_arm2_foldthrough_singular.png"))
                {
                    GetTree().Quit(3);
                    return;
                }

                Demo.Resume();
                _stage = CaptureStage.WaitingForFoldThroughRear;
                break;

            case CaptureStage.WaitingForFoldThroughRear:
                if (_snapshot?.ActiveArm != TransferArmId.Arm2 ||
                    _snapshot.ExecutionPhase !=
                    TransferExecutionPhase.HomeTransfer ||
                    Mathf.RadToDeg(Demo.Arm2Joint3.Rotation) > -189.8f)
                {
                    return;
                }

                Demo.Pause();
                _warmupFrames = 0;
                _stage = CaptureStage.FoldThroughRearPaused;
                break;

            case CaptureStage.FoldThroughRearPaused:
                _warmupFrames++;
                if (_warmupFrames < 3)
                    return;

                if (!Capture("transfer_mask_arm2_foldthrough_rear.png"))
                {
                    GetTree().Quit(3);
                    return;
                }

                Demo.Resume();
                _stage = CaptureStage.WaitingForTargetFront;
                break;

            case CaptureStage.WaitingForTargetFront:
                if (_snapshot?.ActiveArm != TransferArmId.Arm2 ||
                    _snapshot.ExecutionPhase !=
                    TransferExecutionPhase.ExtendToPlace)
                {
                    return;
                }

                Demo.Pause();
                _warmupFrames = 0;
                _stage = CaptureStage.TargetFrontPaused;
                break;

            case CaptureStage.TargetFrontPaused:
                _warmupFrames++;
                if (_warmupFrames < 3)
                    return;

                if (!Capture(
                        "transfer_mask_arm2_foldthrough_front_restored.png"))
                {
                    GetTree().Quit(3);
                    return;
                }

                GD.Print(
                    "[TransferMaskVisualCapture] PASS: captured Arm1/Arm2 " +
                    "Action Zero, guarded radial motion, and the explicit " +
                    "Front-to-Rear-to-Front FoldThrough keyframes.");
                _stage = CaptureStage.Complete;
                GetTree().Quit();
                break;
        }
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
