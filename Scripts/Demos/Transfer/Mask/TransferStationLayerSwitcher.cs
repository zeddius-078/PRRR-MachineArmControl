using Godot;
using System;

/// <summary>
/// Switches one physical station stack between its routed upper station and a
/// display-only lower station. This component observes transfer state but never
/// changes route, station, path, or robot motion data.
/// </summary>
[GlobalClass]
public partial class TransferStationLayerSwitcher : VBoxContainer
{
    [ExportGroup("Bindings")]
    [Export] public TransferMaskDemoController Controller { get; set; }
    [Export] public TransferStationNode UpperStation { get; set; }
    [Export] public Node2D LowerStationVisual { get; set; }
    [Export] public Sprite2D Wafer { get; set; }
    [Export] public Button UpperTab { get; set; }
    [Export] public Button LowerTab { get; set; }

    [ExportGroup("Layer transition")]
    [Export(PropertyHint.Range, "0.05,1,0.01")]
    public float TransitionDuration { get; set; } = 0.22f;
    [Export(PropertyHint.Range, "0.5,1,0.01")]
    public float InactiveScale { get; set; } = 0.92f;
    [Export(PropertyHint.Range, "0,16,1")]
    public int ActiveZOffset { get; set; } = 2;

    public bool IsLowerLayerSelected => _lowerSelected;
    public bool IsTransitioning => _transitioning;
    public float TransitionProgress => _transitionProgress;

    private Vector2 _upperBaseScale;
    private Vector2 _lowerBaseScale;
    private Color _upperBaseModulate;
    private Color _lowerBaseModulate;
    private int _upperBaseZIndex;
    private int _lowerBaseZIndex;

    private Vector2 _upperFromScale;
    private Vector2 _lowerFromScale;
    private float _upperFromAlpha;
    private float _lowerFromAlpha;
    private float _transitionProgress;
    private bool _lowerSelected;
    private bool _transitioning;
    private bool _isHidingWafer;
    private bool _bindingsValid;

    public override void _Ready()
    {
        _bindingsValid = ValidateBindings();
        if (!_bindingsValid)
        {
            SetProcess(false);
            return;
        }

        _upperBaseScale = UpperStation.Scale;
        _lowerBaseScale = LowerStationVisual.Scale;
        _upperBaseModulate = UpperStation.Modulate;
        _lowerBaseModulate = LowerStationVisual.Modulate;
        _upperBaseZIndex = UpperStation.ZIndex;
        _lowerBaseZIndex = LowerStationVisual.ZIndex;

        UpperTab.Pressed += SelectUpper;
        LowerTab.Pressed += SelectLower;
        Controller.ProgressChanged += OnProgressChanged;

        ApplyImmediateState(lowerSelected: false);
        SetProcess(false);
    }

    public override void _ExitTree()
    {
        if (!_bindingsValid)
            return;

        UpperTab.Pressed -= SelectUpper;
        LowerTab.Pressed -= SelectLower;
        Controller.ProgressChanged -= OnProgressChanged;

        if (_isHidingWafer && IsInstanceValid(Wafer))
            Wafer.Visible = true;
        _isHidingWafer = false;
    }

    public override void _Process(double delta)
    {
        if (!_transitioning)
            return;

        float duration = Mathf.Max(TransitionDuration, 0.001f);
        _transitionProgress = Mathf.Min(
            _transitionProgress + (float)delta / duration,
            1f);
        float eased = SmoothStep(_transitionProgress);

        Vector2 upperTargetScale = _upperBaseScale *
            (_lowerSelected ? InactiveScale : 1f);
        Vector2 lowerTargetScale = _lowerBaseScale *
            (_lowerSelected ? 1f : InactiveScale);
        float upperTargetAlpha = _lowerSelected ? 0f : _upperBaseModulate.A;
        float lowerTargetAlpha = _lowerSelected ? _lowerBaseModulate.A : 0f;

        UpperStation.Scale = _upperFromScale.Lerp(upperTargetScale, eased);
        LowerStationVisual.Scale = _lowerFromScale.Lerp(lowerTargetScale, eased);
        UpperStation.Modulate = WithAlpha(
            _upperBaseModulate,
            Mathf.Lerp(_upperFromAlpha, upperTargetAlpha, eased));
        LowerStationVisual.Modulate = WithAlpha(
            _lowerBaseModulate,
            Mathf.Lerp(_lowerFromAlpha, lowerTargetAlpha, eased));

        if (_transitionProgress < 1f)
            return;

        _transitioning = false;
        UpperStation.Visible = !_lowerSelected;
        LowerStationVisual.Visible = _lowerSelected;
        SetProcess(false);
    }

    public void SelectUpper()
    {
        BeginTransition(lowerSelected: false);
    }

    public void SelectLower()
    {
        BeginTransition(lowerSelected: true);
    }

    public static bool ShouldHideParkedWafer(
        bool lowerSelected,
        TransferStationId upperStation,
        TransferStationId waferStation,
        TransferArmId waferCarrier)
    {
        return lowerSelected &&
               waferCarrier == TransferArmId.None &&
               waferStation == upperStation;
    }

    private void BeginTransition(bool lowerSelected)
    {
        if (!_bindingsValid)
            return;

        if (_lowerSelected == lowerSelected && !_transitioning)
        {
            UpdateTabState();
            RefreshWaferVisibility();
            return;
        }

        _lowerSelected = lowerSelected;
        _transitionProgress = 0f;
        _transitioning = true;
        _upperFromScale = UpperStation.Scale;
        _lowerFromScale = LowerStationVisual.Scale;
        _upperFromAlpha = UpperStation.Modulate.A;
        _lowerFromAlpha = LowerStationVisual.Modulate.A;

        UpperStation.Visible = true;
        LowerStationVisual.Visible = true;
        UpperStation.ZIndex = _upperBaseZIndex +
            (_lowerSelected ? 0 : ActiveZOffset);
        LowerStationVisual.ZIndex = _lowerBaseZIndex +
            (_lowerSelected ? ActiveZOffset : 0);

        UpdateTabState();
        RefreshWaferVisibility();
        SetProcess(true);
    }

    private void ApplyImmediateState(bool lowerSelected)
    {
        _lowerSelected = lowerSelected;
        _transitionProgress = 1f;
        _transitioning = false;

        UpperStation.Scale = _upperBaseScale *
            (_lowerSelected ? InactiveScale : 1f);
        LowerStationVisual.Scale = _lowerBaseScale *
            (_lowerSelected ? 1f : InactiveScale);
        UpperStation.Modulate = WithAlpha(
            _upperBaseModulate,
            _lowerSelected ? 0f : _upperBaseModulate.A);
        LowerStationVisual.Modulate = WithAlpha(
            _lowerBaseModulate,
            _lowerSelected ? _lowerBaseModulate.A : 0f);
        UpperStation.ZIndex = _upperBaseZIndex +
            (_lowerSelected ? 0 : ActiveZOffset);
        LowerStationVisual.ZIndex = _lowerBaseZIndex +
            (_lowerSelected ? ActiveZOffset : 0);
        UpperStation.Visible = !_lowerSelected;
        LowerStationVisual.Visible = _lowerSelected;

        UpdateTabState();
        RefreshWaferVisibility();
    }

    private void OnProgressChanged(TransferProgressSnapshot _)
    {
        RefreshWaferVisibility();
    }

    private void RefreshWaferVisibility()
    {
        if (Controller == null || UpperStation == null || Wafer == null)
            return;

        bool shouldHide = ShouldHideParkedWafer(
            _lowerSelected,
            UpperStation.StationId,
            Controller.WaferStation,
            Controller.WaferCarrier);

        if (shouldHide)
        {
            Wafer.Visible = false;
            _isHidingWafer = true;
        }
        else if (_isHidingWafer)
        {
            Wafer.Visible = true;
            _isHidingWafer = false;
        }
    }

    private void UpdateTabState()
    {
        UpperTab.SetPressedNoSignal(!_lowerSelected);
        LowerTab.SetPressedNoSignal(_lowerSelected);
    }

    private bool ValidateBindings()
    {
        string missing = string.Empty;
        if (Controller == null)
            missing += " Controller";
        if (UpperStation == null)
            missing += " UpperStation";
        if (LowerStationVisual == null)
            missing += " LowerStationVisual";
        if (Wafer == null)
            missing += " Wafer";
        if (UpperTab == null)
            missing += " UpperTab";
        if (LowerTab == null)
            missing += " LowerTab";

        if (missing.Length == 0)
            return true;

        GD.PushError(
            $"Station layer switcher '{GetPath()}' is missing bindings:{missing}.");
        return false;
    }

    private static float SmoothStep(float value)
    {
        float t = Mathf.Clamp(value, 0f, 1f);
        return t * t * (3f - 2f * t);
    }

    private static Color WithAlpha(Color color, float alpha)
    {
        color.A = alpha;
        return color;
    }
}
