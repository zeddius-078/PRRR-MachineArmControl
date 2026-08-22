using Godot;
using System.Collections.Generic;
using System.Linq;

public partial class TransferAdaptiveParameterPanelHeadlessSmoke : Node
{
    [Export] public TransferAdaptiveStationSizingController Sizing { get; set; }
    [Export] public TransferMaskDemoController Demo { get; set; }
    [Export] public TransferAdaptiveParameterPanel Panel { get; set; }

    private readonly Dictionary<StringName, Transform2D> _stationTransforms = new();
    private readonly Dictionary<StringName, Transform2D> _markerTransforms = new();
    private readonly Dictionary<StringName, Transform2D> _pathTransforms = new();
    private TransferProgressSnapshot _snapshot;
    private int _lastStartedSourceIndex = -1;
    private int _frames;
    private int _openRefreshBaseline;

    public override void _Ready()
    {
        if (Sizing == null ||
            Demo == null ||
            Panel == null ||
            Demo.StationsRoot == null ||
            Demo.PathsRoot == null)
        {
            Fail("Missing sizing, demo, panel, stations, or paths binding.");
            return;
        }

        CaptureConfiguration();
        if (!Sizing.SetRequestedSize(80f) ||
            !Sizing.SetRequestedSize(96f) ||
            !Sizing.SetRequestedSize(120f))
        {
            Fail($"Adaptive 80/96/120 sizing failed: {Sizing.LastDiagnostic}");
            return;
        }

        Panel.InitializeCatalog();
        if (!ValidateCatalog())
            return;
        Panel.OpenPanel();
        if (!Panel.IsOpen)
        {
            Fail("Parameter panel did not open.");
            return;
        }
        _openRefreshBaseline = Panel.RuntimeRefreshCount;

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
            Fail("Watchdog expired before the panel-open route completed.");
            return;
        }

        if (_snapshot == null)
            return;
        if (!string.IsNullOrEmpty(_snapshot.Diagnostic))
        {
            Fail($"Controller diagnostic: {_snapshot.Diagnostic}");
            return;
        }
        if (!Panel.IsOpen)
        {
            Fail("Parameter panel closed unexpectedly while the route was running.");
            return;
        }
        if (!ValidateConfigurationUnchanged())
        {
            Fail("Panel or adaptive sizing changed Station, Marker, or Path transforms.");
            return;
        }

        if (_snapshot.ExecutionPhase != TransferExecutionPhase.Idle)
            return;

        if (_snapshot.CurrentSourceStepIndex == 8)
        {
            if (Panel.RuntimeRefreshCount <= _openRefreshBaseline)
            {
                Fail("Selected-category runtime cells were not refreshed.");
                return;
            }
            Panel.ClosePanel();
            if (Panel.IsOpen)
            {
                Fail("Parameter panel did not close.");
                return;
            }
            Panel.OpenPanel();
            if (!Panel.IsOpen || Panel.SelectedCategoryId != "overview")
            {
                Fail("Panel reopen duplicated or lost its catalog selection.");
                return;
            }
            Panel._UnhandledKeyInput(new InputEventKey
            {
                Keycode = Key.Escape,
                Pressed = true
            });
            if (Panel.IsOpen)
            {
                Fail("Escape did not close the modal panel.");
                return;
            }

            GD.Print(
                "[TransferAdaptiveParameterPanelHeadlessSmoke] PASS: catalog " +
                "contains every station including S10/S11, modal stayed open " +
                "through one full route, runtime cells refreshed, and Station/" +
                "Marker/Path transforms were not written.");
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

    private bool ValidateCatalog()
    {
        if (!Panel.IsCatalogReady || Panel.Catalog == null)
        {
            Fail("Parameter catalog was not built.");
            return false;
        }

        string[] requiredCategories =
        {
            "overview", "assets", "stations", "arm1", "arm2",
            "calibration", "paths", "routes", "timing", "runtime",
            "station:F01", "station:F02", "station:EA", "station:EB",
            "station:S03", "station:S04", "station:S05", "station:S06",
            "station:S07", "station:S08", "station:S09",
            "station:S10", "station:S11"
        };
        foreach (string categoryId in requiredCategories)
        {
            if (!Panel.Catalog.TryGetCategory(categoryId, out _))
            {
                Fail($"Required catalog category is missing: {categoryId}.");
                return false;
            }
        }

        if (!Panel.Catalog.TryGetCategory(
                "station:S10",
                out TransferParameterCategory s10) ||
            !s10.DisplayName.Contains("仅显示层"))
        {
            Fail("S10 is not classified as display-only.");
            return false;
        }
        if (!Panel.Catalog.TryGetCategory(
                "station:F01",
                out TransferParameterCategory f01) ||
            f01.Parameters.Count == 0)
        {
            Fail("F01 station parameters are missing.");
            return false;
        }

        if (!HasChangeClass(
                f01,
                "station:F01.root_local_position",
                TransferParameterChangeClass.RequiresSceneReload) ||
            !HasChangeClass(
                f01,
                "station:F01.requested_size",
                TransferParameterChangeClass.VisualOnly) ||
            !HasChangeClass(
                f01,
                "station:F01.effective_size",
                TransferParameterChangeClass.DerivedReadOnly) ||
            !HasChangeClass(
                f01,
                "station:F01.visual_rotation",
                TransferParameterChangeClass.RequiresSceneReload))
        {
            Fail("F01 position, visual sizing, or placement rotation risk class is invalid.");
            return false;
        }
        if (!Panel.Catalog.TryGetCategory(
                "timing",
                out TransferParameterCategory timing) ||
            !HasChangeClass(
                timing,
                "timing.station_speed",
                TransferParameterChangeClass.RequiresIdleRebuild))
        {
            Fail("Station speed is not classified as RequiresIdleRebuild.");
            return false;
        }
        if (!Panel.Catalog.TryGetCategory(
                "arm1",
                out TransferParameterCategory arm1) ||
            !HasChangeClass(
                arm1,
                "arm1.Joint2.angle",
                TransferParameterChangeClass.DerivedReadOnly))
        {
            Fail("Arm1 runtime Joint2 angle is not DerivedReadOnly.");
            return false;
        }
        return true;
    }

    private static bool HasChangeClass(
        TransferParameterCategory category,
        string parameterId,
        TransferParameterChangeClass expected)
    {
        TransferParameterDescriptor descriptor = category.Parameters
            .FirstOrDefault(parameter => parameter.Id == parameterId);
        return descriptor != null && descriptor.ChangeClass == expected;
    }

    private void CaptureConfiguration()
    {
        _stationTransforms.Clear();
        foreach (Node child in Demo.StationsRoot.GetChildren())
        {
            if (child is not Node2D station)
                continue;
            _stationTransforms[station.Name] = station.Transform;
            foreach (Node node in station.GetChildren())
            {
                if (node is Marker2D marker)
                    _markerTransforms[$"{station.Name}/{marker.Name}"] = marker.Transform;
            }
        }
        _pathTransforms.Clear();
        foreach (Node child in Demo.PathsRoot.GetChildren())
        {
            if (child is Node2D path)
                _pathTransforms[path.Name] = path.Transform;
        }
    }

    private bool ValidateConfigurationUnchanged()
    {
        foreach (Node child in Demo.StationsRoot.GetChildren())
        {
            if (child is not Node2D station ||
                !_stationTransforms.TryGetValue(station.Name, out Transform2D expected) ||
                !station.Transform.IsEqualApprox(expected))
            {
                return false;
            }
            foreach (Node node in station.GetChildren())
            {
                if (node is Marker2D marker &&
                    (!_markerTransforms.TryGetValue(
                         $"{station.Name}/{marker.Name}",
                         out Transform2D markerExpected) ||
                     !marker.Transform.IsEqualApprox(markerExpected)))
                {
                    return false;
                }
            }
        }
        foreach (Node child in Demo.PathsRoot.GetChildren())
        {
            if (child is Node2D path &&
                (!_pathTransforms.TryGetValue(path.Name, out Transform2D expected) ||
                 !path.Transform.IsEqualApprox(expected)))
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
        GD.PrintErr($"[TransferAdaptiveParameterPanelHeadlessSmoke] FAIL: {message}");
        GetTree().Quit(1);
    }
}
