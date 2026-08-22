using Godot;

/// <summary>
/// Hosts the two presentation demos and keeps the switching UI above their CanvasLayers.
/// Each switch creates a fresh scene instance so the selected demo starts from a known state.
/// </summary>
public partial class DemoShowcaseController : Node
{
    private const string StationTransferScenePath =
        "res://PRRR_Arm/TransferMaskDemo/transfer_mask_demo.tscn";
    private const string SingleArmScenePath =
        "res://PRRR_Arm/Procedural_transfer_Demo/procedural_transfer_demo.tscn";

    private enum DemoMode
    {
        None,
        StationTransfer,
        SingleArm,
    }

    private Node _demoHost = null!;
    private Button _stationTransferButton = null!;
    private Button _singleArmButton = null!;
    private Label _currentDemoLabel = null!;
    private PackedScene _stationTransferScene = null!;
    private PackedScene _singleArmScene = null!;
    private Node _currentDemo;
    private DemoMode _currentMode;

    public override void _Ready()
    {
        _demoHost = GetNode<Node>("DemoHost");
        _stationTransferButton = GetNode<Button>(
            "Navigation/Toolbar/Content/StationTransferButton");
        _singleArmButton = GetNode<Button>(
            "Navigation/Toolbar/Content/SingleArmButton");
        _currentDemoLabel = GetNode<Label>(
            "Navigation/Toolbar/Content/CurrentDemoLabel");
        _stationTransferScene = GD.Load<PackedScene>(StationTransferScenePath);
        _singleArmScene = GD.Load<PackedScene>(SingleArmScenePath);

        _stationTransferButton.Pressed += ShowStationTransfer;
        _singleArmButton.Pressed += ShowSingleArm;

        ShowStationTransfer();
    }

    public override void _ExitTree()
    {
        if (IsInstanceValid(_stationTransferButton))
        {
            _stationTransferButton.Pressed -= ShowStationTransfer;
        }

        if (IsInstanceValid(_singleArmButton))
        {
            _singleArmButton.Pressed -= ShowSingleArm;
        }
    }

    public void ShowStationTransfer()
    {
        SwitchDemo(
            _stationTransferScene,
            DemoMode.StationTransfer,
            "工站位置与传输路径");
    }

    public void ShowSingleArm()
    {
        SwitchDemo(
            _singleArmScene,
            DemoMode.SingleArm,
            "单臂取放片运动");
    }

    private void SwitchDemo(PackedScene scene, DemoMode mode, string displayName)
    {
        if (_currentMode == mode && IsInstanceValid(_currentDemo))
        {
            return;
        }

        if (scene is null)
        {
            GD.PushError($"[DemoShowcase] Scene is not assigned for mode {mode}.");
            return;
        }

        Node nextDemo = scene.Instantiate();

        if (IsInstanceValid(_currentDemo))
        {
            _currentDemo.ProcessMode = ProcessModeEnum.Disabled;
            _demoHost.RemoveChild(_currentDemo);
            _currentDemo.QueueFree();
        }

        _currentDemo = nextDemo;
        _currentMode = mode;
        _demoHost.AddChild(nextDemo);

        _stationTransferButton.SetPressedNoSignal(mode == DemoMode.StationTransfer);
        _singleArmButton.SetPressedNoSignal(mode == DemoMode.SingleArm);
        _currentDemoLabel.Text = displayName;
    }
}
