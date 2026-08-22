using Godot;
using System;
using System.IO;

public partial class TransferAdaptiveStationVisualCapture : Node
{
    [Export] public TransferAdaptiveStationSizingController Sizing { get; set; }
    [Export] public Godot.Collections.Array<float> CaptureSizes { get; set; } = new();

    private string _captureDirectory = string.Empty;
    private int _captureIndex;
    private int _settleFrames;
    private bool _sizeApplied;

    public override void _Ready()
    {
        foreach (string argument in OS.GetCmdlineUserArgs())
        {
            const string prefix = "--adaptive-station-capture-dir=";
            if (argument.StartsWith(prefix, StringComparison.Ordinal))
            {
                _captureDirectory = argument[prefix.Length..];
                break;
            }
        }

        if (Sizing == null ||
            CaptureSizes.Count == 0 ||
            string.IsNullOrWhiteSpace(_captureDirectory))
        {
            GD.PrintErr(
                "[AdaptiveStationVisualCapture] Missing sizing controller, " +
                "capture sizes, or output directory.");
            GetTree().Quit(2);
            return;
        }

        Directory.CreateDirectory(_captureDirectory);
    }

    public override void _Process(double delta)
    {
        if (_captureIndex >= CaptureSizes.Count)
            return;

        if (!_sizeApplied)
        {
            float requested = CaptureSizes[_captureIndex];
            if (!Sizing.SetRequestedSize(requested))
            {
                GD.PrintErr(
                    $"[AdaptiveStationVisualCapture] Layout failed at {requested:F0}px: " +
                    Sizing.LastDiagnostic);
                GetTree().Quit(3);
                return;
            }

            _sizeApplied = true;
            _settleFrames = 0;
            return;
        }

        _settleFrames++;
        if (_settleFrames < 4)
            return;

        float size = CaptureSizes[_captureIndex];
        string fileName = $"adaptive_stations_{size:F0}px.png";
        if (!Capture(fileName))
        {
            GetTree().Quit(4);
            return;
        }

        GD.Print(
            $"[AdaptiveStationVisualCapture] requested={size:F0}px, " +
            $"F01={Sizing.GetEffectiveSize("F01"):F2}px, " +
            $"F02={Sizing.GetEffectiveSize("F02"):F2}px, " +
            $"S06={Sizing.GetEffectiveSize("S06"):F2}px.");

        _captureIndex++;
        _sizeApplied = false;
        if (_captureIndex < CaptureSizes.Count)
            return;

        GD.Print(
            "[AdaptiveStationVisualCapture] PASS: captured every configured " +
            "station size while preserving the production scene instance.");
        GetTree().Quit(0);
    }

    private bool Capture(string fileName)
    {
        Image image = GetViewport()?.GetTexture()?.GetImage();
        if (image == null || image.IsEmpty())
        {
            GD.PrintErr("[AdaptiveStationVisualCapture] Viewport image is unavailable.");
            return false;
        }

        string path = Path.Combine(_captureDirectory, fileName);
        Error error = image.SavePng(path);
        if (error != Error.Ok)
        {
            GD.PrintErr(
                $"[AdaptiveStationVisualCapture] Failed to save '{path}': {error}.");
            return false;
        }

        return true;
    }
}
