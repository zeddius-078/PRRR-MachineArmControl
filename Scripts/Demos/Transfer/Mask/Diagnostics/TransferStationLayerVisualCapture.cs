using Godot;
using System;
using System.IO;

/// <summary>
/// Visual regression capture for the display-only S06/S10 and S04/S11 stacks.
/// It is isolated from transfer execution and never starts a route.
/// </summary>
public partial class TransferStationLayerVisualCapture : Node
{
    [Export] public TransferMaskDemoController Demo { get; set; }
    [Export] public TransferStationLayerSwitcher S06S10 { get; set; }
    [Export] public TransferStationLayerSwitcher S04S11 { get; set; }

    private string _captureDirectory = string.Empty;
    private int _stage;
    private int _settleFrames;

    public override void _Ready()
    {
        foreach (string argument in OS.GetCmdlineUserArgs())
        {
            const string prefix = "--station-layer-capture-dir=";
            if (argument.StartsWith(prefix, StringComparison.Ordinal))
            {
                _captureDirectory = argument[prefix.Length..];
                break;
            }
        }

        if (Demo == null || S06S10 == null || S04S11 == null ||
            string.IsNullOrWhiteSpace(_captureDirectory))
        {
            GD.PrintErr(
                "[StationLayerVisualCapture] Missing switcher binding or capture directory.");
            GetTree().Quit(2);
            return;
        }

        Directory.CreateDirectory(_captureDirectory);
        Demo.SetContinuousEnabled(false);
        Demo.ResetDemo();
    }

    public override void _Process(double delta)
    {
        _settleFrames++;
        if (_stage == 0 && _settleFrames >= 4)
        {
            if (!Capture("station_layers_upper_s06_s04.png"))
            {
                GetTree().Quit(3);
                return;
            }

            S06S10.SelectLower();
            S04S11.SelectLower();
            _stage = 1;
            _settleFrames = 0;
            return;
        }

        if (_stage == 1 &&
            S06S10.IsTransitioning &&
            S04S11.IsTransitioning &&
            S06S10.TransitionProgress >= 0.45f)
        {
            if (!Capture("station_layers_transition.png"))
            {
                GetTree().Quit(3);
                return;
            }

            _stage = 2;
            _settleFrames = 0;
            return;
        }

        if (_stage == 2 &&
            !S06S10.IsTransitioning &&
            !S04S11.IsTransitioning &&
            _settleFrames >= 3)
        {
            if (!Capture("station_layers_lower_s10_s11.png"))
            {
                GetTree().Quit(3);
                return;
            }

            GD.Print(
                "[StationLayerVisualCapture] PASS: captured upper and lower " +
                "station layer states without starting the transfer route.");
            _stage = 3;
            GetTree().Quit();
        }
    }

    private bool Capture(string fileName)
    {
        Image image = GetViewport()?.GetTexture()?.GetImage();
        if (image == null || image.IsEmpty())
        {
            GD.PrintErr("[StationLayerVisualCapture] Viewport image is unavailable.");
            return false;
        }

        string path = Path.Combine(_captureDirectory, fileName);
        Error error = image.SavePng(path);
        if (error != Error.Ok)
        {
            GD.PrintErr(
                $"[StationLayerVisualCapture] Failed to save '{path}': {error}.");
            return false;
        }

        GD.Print($"[StationLayerVisualCapture] {path}");
        return true;
    }
}
