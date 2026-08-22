using Godot;
using System;
using System.IO;

public partial class TransferAdaptiveParameterPanelVisualCapture : Node
{
    [Export] public TransferAdaptiveParameterPanel Panel { get; set; }

    private string _captureDirectory = string.Empty;
    private int _frames;
    private bool _captured;

    public override void _Ready()
    {
        foreach (string argument in OS.GetCmdlineUserArgs())
        {
            const string prefix = "--adaptive-parameter-capture-dir=";
            if (argument.StartsWith(prefix, StringComparison.Ordinal))
            {
                _captureDirectory = argument[prefix.Length..];
                break;
            }
        }

        if (Panel == null || string.IsNullOrWhiteSpace(_captureDirectory))
        {
            GD.PrintErr(
                "[AdaptiveParameterPanelVisualCapture] Missing panel or output directory.");
            GetTree().Quit(2);
            return;
        }
        Directory.CreateDirectory(_captureDirectory);
    }

    public override void _Process(double delta)
    {
        if (_captured)
            return;

        _frames++;
        if (_frames == 2)
        {
            Panel.InitializeCatalog();
            Panel.OpenPanel();
            Panel.SelectCategory("station:F01");
            return;
        }
        if (_frames < 8)
            return;

        Image image = GetViewport()?.GetTexture()?.GetImage();
        if (image == null || image.IsEmpty())
        {
            GD.PrintErr("[AdaptiveParameterPanelVisualCapture] Viewport image unavailable.");
            GetTree().Quit(3);
            return;
        }

        string path = Path.Combine(
            _captureDirectory,
            "adaptive_parameter_panel_f01.png");
        Error error = image.SavePng(path);
        if (error != Error.Ok)
        {
            GD.PrintErr(
                $"[AdaptiveParameterPanelVisualCapture] Failed to save '{path}': {error}.");
            GetTree().Quit(4);
            return;
        }

        _captured = true;
        GD.Print(
            "[AdaptiveParameterPanelVisualCapture] PASS: captured the 1920x1080 " +
            "read-only F01 parameter catalog.");
        GetTree().Quit(0);
    }
}
