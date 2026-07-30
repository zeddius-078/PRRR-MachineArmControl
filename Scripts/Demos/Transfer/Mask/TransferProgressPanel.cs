using Godot;
using System.Collections.Generic;

[GlobalClass]
public partial class TransferProgressPanel : Control
{
    [Export] public TransferMaskDemoController Controller { get; set; }
    [Export] public OptionButton RouteSelector { get; set; }
    [Export] public Label PhaseLabel { get; set; }
    [Export] public Label ActiveArmLabel { get; set; }
    [Export] public Label DiagnosticLabel { get; set; }
    [Export] public Button RunNextButton { get; set; }
    [Export] public Button PauseButton { get; set; }
    [Export] public Button ResetButton { get; set; }
    [Export] public CheckButton ContinuousButton { get; set; }
    [Export] public VBoxContainer ProgressItems { get; set; }
    [Export] public PackedScene ProgressItemScene { get; set; }

    private readonly List<StationProgressItem> _items = new();
    private TransferRouteDefinition _displayedRoute;
    private bool _subscribed;

    public override void _Ready()
    {
        if (!ValidateBindings())
        {
            GD.PrintErr("TransferProgressPanel: required scene bindings are missing.");
            SetProcess(false);
            return;
        }

        PopulateRoutes();
        WireControls();
        Controller.ProgressChanged += OnProgressChanged;
        _subscribed = true;
    }

    public override void _ExitTree()
    {
        if (_subscribed && Controller != null)
            Controller.ProgressChanged -= OnProgressChanged;
        _subscribed = false;
    }

    private bool ValidateBindings()
    {
        return Controller != null &&
               RouteSelector != null &&
               PhaseLabel != null &&
               ActiveArmLabel != null &&
               DiagnosticLabel != null &&
               RunNextButton != null &&
               PauseButton != null &&
               ResetButton != null &&
               ContinuousButton != null &&
               ProgressItems != null &&
               ProgressItemScene != null;
    }

    private void PopulateRoutes()
    {
        RouteSelector.Clear();
        for (int i = 0; i < Controller.Routes.Count; i++)
        {
            TransferRouteDefinition route = Controller.Routes[i];
            RouteSelector.AddItem(route?.DisplayName ?? $"Route {i + 1}");
        }

        if (Controller.SelectedRouteIndex >= 0 &&
            Controller.SelectedRouteIndex < RouteSelector.ItemCount)
        {
            RouteSelector.Select(Controller.SelectedRouteIndex);
        }
    }

    private void WireControls()
    {
        RouteSelector.ItemSelected += OnRouteSelected;
        RunNextButton.Pressed += Controller.RunNext;
        PauseButton.Pressed += Controller.TogglePause;
        ResetButton.Pressed += Controller.ResetDemo;
        ContinuousButton.Toggled += Controller.SetContinuousEnabled;
    }

    private void OnRouteSelected(long index)
    {
        Controller.SelectRoute((int)index);
    }

    private void OnProgressChanged(TransferProgressSnapshot snapshot)
    {
        if (snapshot?.Route == null)
            return;

        if (_displayedRoute != snapshot.Route || _items.Count != snapshot.Route.Steps.Count)
            RebuildItems(snapshot.Route);

        for (int i = 0; i < _items.Count; i++)
        {
            StationProgressState state = snapshot.StepStates[i];
            float itemProgress = state == StationProgressState.InProgress
                ? snapshot.ArrivalProgress
                : state is StationProgressState.Completed or StationProgressState.Dwelling ? 1f : 0f;
            _items[i].SetData(
                i,
                snapshot.Route.Steps[i].Station,
                snapshot.Route.PhaseForTargetStep(i),
                state,
                itemProgress);
        }

        PhaseLabel.Text = $"Path: {PathPhaseName(snapshot.PathPhase)} | Motion: {snapshot.ExecutionPhase}";
        ActiveArmLabel.Text =
            $"Active arm: {snapshot.ActiveArm}\n" +
            FormatWristSide(snapshot.Arm1WristSide) + "\n" +
            FormatWristSide(snapshot.Arm2WristSide);
        DiagnosticLabel.Text = snapshot.Diagnostic;
        DiagnosticLabel.Visible = !string.IsNullOrWhiteSpace(snapshot.Diagnostic);

        RunNextButton.Disabled = !snapshot.CanRun || snapshot.ExecutionPhase != TransferExecutionPhase.Idle;
        PauseButton.Disabled = snapshot.ExecutionPhase == TransferExecutionPhase.Idle;
        PauseButton.Text = snapshot.IsPaused ? "Resume" : "Pause";
        ContinuousButton.SetPressedNoSignal(snapshot.ContinuousEnabled);

        int routeIndex = Controller.SelectedRouteIndex;
        if (routeIndex >= 0 && routeIndex < RouteSelector.ItemCount &&
            RouteSelector.Selected != routeIndex)
        {
            RouteSelector.Select(routeIndex);
        }
    }

    private void RebuildItems(TransferRouteDefinition route)
    {
        foreach (StationProgressItem item in _items)
        {
            ProgressItems.RemoveChild(item);
            item.QueueFree();
        }
        _items.Clear();

        for (int i = 0; i < route.Steps.Count; i++)
        {
            StationProgressItem item = ProgressItemScene.Instantiate<StationProgressItem>();
            ProgressItems.AddChild(item);
            _items.Add(item);
        }

        _displayedRoute = route;
    }

    private static string PathPhaseName(TransferPathPhase phase) => phase switch
    {
        TransferPathPhase.Inbound => "Inbound",
        TransferPathPhase.Return => "Return",
        _ => "Shuttle"
    };

    private static string FormatWristSide(
        TransferWristSideSnapshot snapshot)
    {
        if (!snapshot.IsValid)
            return $"{snapshot.Arm}: 腕点侧向暂不可用";

        string sign = snapshot.SideSign switch
        {
            < 0 => "-1",
            > 0 => "+1",
            _ => "0"
        };
        string marker = snapshot.Region ==
                        TransferWristTopologyRegion.Singular
            ? " · 奇异位标记"
            : string.Empty;
        return
            $"{snapshot.Arm}: σ_w={sign} {snapshot.Region} · " +
            $"s_w={snapshot.SignedWristDistance:+0.00;-0.00;0.00}px" +
            marker;
    }
}
