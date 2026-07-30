using Godot;
using System;
using System.Collections.Generic;
using System.IO;

public partial class ActionZeroTopologyLabController : Node2D
{
    [ExportGroup("Isolated profile source")]
    [Export] public TransferActionZeroProfile SourceProfile { get; set; }

    [ExportGroup("Independent lab rig")]
    [Export] public Node2D Joint2 { get; set; }
    [Export] public Node2D Joint3 { get; set; }
    [Export] public Node2D Joint4 { get; set; }
    [Export] public Node2D EndEffector { get; set; }
    [Export] public Line2D Link1Line { get; set; }
    [Export] public Line2D Link2Line { get; set; }
    [Export] public Line2D ToolLine { get; set; }

    [ExportGroup("Controls")]
    [Export] public SpinBox BendDegreesInput { get; set; }
    [Export] public OptionButton BendSignInput { get; set; }
    [Export] public OptionButton WristSideInput { get; set; }
    [Export] public SpinBox Link1Input { get; set; }
    [Export] public SpinBox Link2Input { get; set; }
    [Export] public SpinBox ToolOffsetXInput { get; set; }
    [Export] public SpinBox ToolOffsetYInput { get; set; }
    [Export] public SpinBox ToolDirectionInput { get; set; }
    [Export] public SpinBox SingularityMarginInput { get; set; }
    [Export] public Label PoseReadout { get; set; }
    [Export] public Label TransitionReadout { get; set; }
    [Export] public Label StatusReadout { get; set; }
    [Export] public Label ModeReadout { get; set; }
    [Export] public Button ApplyButton { get; set; }
    [Export] public Button SaveCandidateButton { get; set; }
    [Export] public Button Front150Button { get; set; }
    [Export] public Button Front170Button { get; set; }
    [Export] public Button Rear150Button { get; set; }
    [Export] public Button Rear170Button { get; set; }
    [Export] public Button SingularButton { get; set; }
    [Export] public Button RadialButton { get; set; }
    [Export] public Button ClockwiseButton { get; set; }
    [Export] public Button CounterClockwiseButton { get; set; }

    [ExportGroup("Lab drawing")]
    [Export] public Color AxisColor { get; set; } = new("8793a1");
    [Export] public Color WristColor { get; set; } = new("26d9a0");
    [Export] public Color TcpColor { get; set; } = new("8e6cff");
    [Export] public Color SingularityColor { get; set; } = new("ff5a5f");
    [Export] public Color SafePathColor { get; set; } = new("3b9cff");

    private TransferActionZeroProfile _workingProfile;
    private TransferActionZeroSolution _solution;
    private TransferActionZeroTransitionKind _transitionKind =
        TransferActionZeroTransitionKind.PureRadial;
    private bool _singularPreview;
    private string _captureDirectory = string.Empty;
    private int _captureScenarioIndex = -1;
    private int _captureWarmupFrames;

    private readonly (string FileName, TransferActionZeroWristSide Side,
        float Bend, bool Singular)[] _captureScenarios =
    [
        ("lab_front_150.png", TransferActionZeroWristSide.Front, 150f, false),
        ("lab_front_170.png", TransferActionZeroWristSide.Front, 170f, false),
        ("lab_rear_150.png", TransferActionZeroWristSide.Rear, 150f, false),
        ("lab_rear_170.png", TransferActionZeroWristSide.Rear, 170f, false),
        ("lab_singular_intercept.png", TransferActionZeroWristSide.Front, 170f, true)
    ];

    public override void _Ready()
    {
        if (!ValidateNodes(out string nodeError))
        {
            GD.PrintErr($"[ActionZeroLab] {nodeError}");
            SetProcess(false);
            return;
        }

        _workingProfile =
            (TransferActionZeroProfile)SourceProfile.Duplicate(true);
        ConfigureInputs();
        ConnectControls();
        LoadProfileIntoInputs();
        ApplyInputs();

        foreach (string argument in OS.GetCmdlineUserArgs())
        {
            const string prefix = "--lab-capture-dir=";
            if (argument.StartsWith(prefix, StringComparison.Ordinal))
            {
                _captureDirectory = argument[prefix.Length..];
                break;
            }
        }

        if (!string.IsNullOrWhiteSpace(_captureDirectory))
        {
            Directory.CreateDirectory(_captureDirectory);
            _captureScenarioIndex = 0;
            ApplyCaptureScenario();
            SetProcess(true);
        }
        else
        {
            SetProcess(false);
        }
    }

    public override void _Process(double delta)
    {
        if (_captureScenarioIndex < 0)
            return;

        _captureWarmupFrames++;
        if (_captureWarmupFrames < 3)
            return;

        Texture2D viewportTexture = GetViewport()?.GetTexture();
        Image image = viewportTexture?.GetImage();
        if (image == null || image.IsEmpty())
        {
            GD.PrintErr(
                "[ActionZeroLab] The active display driver did not expose a " +
                "rendered viewport. Screenshot capture requires a real renderer.");
            GetTree().Quit(3);
            return;
        }
        string path = Path.Combine(
            _captureDirectory,
            _captureScenarios[_captureScenarioIndex].FileName);
        Error saveError = image.SavePng(path);
        if (saveError != Error.Ok)
        {
            GD.PrintErr(
                $"[ActionZeroLab] Failed to save '{path}': {saveError}.");
            GetTree().Quit(2);
            return;
        }

        GD.Print($"[ActionZeroLabCapture] {path}");
        _captureScenarioIndex++;
        if (_captureScenarioIndex >= _captureScenarios.Length)
        {
            GD.Print("[ActionZeroLab] PASS: rendered all topology scenarios.");
            GetTree().Quit();
            return;
        }

        ApplyCaptureScenario();
    }

    public override void _Draw()
    {
        if (Joint2 == null || EndEffector == null)
            return;

        Vector2 baseLocal = ToLocal(Joint2.GlobalPosition);
        float innerReach = _workingProfile == null
            ? 0f
            : Mathf.Abs(
                _workingProfile.Link1Length -
                _workingProfile.Link2Length);
        float singularRadius = _workingProfile == null
            ? 0f
            : innerReach + _workingProfile.WristSingularityMargin;

        DrawLine(
            baseLocal + Vector2.Left * 330f,
            baseLocal + Vector2.Right * 330f,
            AxisColor,
            1.5f);
        DrawLine(
            baseLocal + Vector2.Up * 270f,
            baseLocal + Vector2.Down * 270f,
            AxisColor,
            1.5f);
        DrawCircle(
            baseLocal,
            Mathf.Max(singularRadius, 1f),
            new Color(SingularityColor, 0.18f));
        DrawArc(
            baseLocal,
            Mathf.Max(singularRadius, 1f),
            0f,
            Mathf.Tau,
            64,
            SingularityColor,
            2f);

        DrawTransitionPath(baseLocal);

        Vector2 wristLocal = ToLocal(Joint4.GlobalPosition);
        Vector2 tcpLocal = ToLocal(EndEffector.GlobalPosition);
        DrawLine(baseLocal, wristLocal, WristColor, 2f);
        DrawCircle(wristLocal, 7f, WristColor);
        DrawLine(wristLocal, tcpLocal, TcpColor, 2f);
        DrawCircle(tcpLocal, 8f, TcpColor);

        DrawCircle(baseLocal, 36f, new Color("6a717c"));
        DrawCircle(baseLocal, 25f, new Color("dfe3e8"));
        DrawCircle(ToLocal(Joint3.GlobalPosition), 7f, new Color("2f343b"));
        DrawCircle(wristLocal, 4f, new Color("2f343b"));
    }

    private bool ValidateNodes(out string error)
    {
        List<string> missing = [];
        AddMissing(missing, SourceProfile, nameof(SourceProfile));
        AddMissing(missing, Joint2, nameof(Joint2));
        AddMissing(missing, Joint3, nameof(Joint3));
        AddMissing(missing, Joint4, nameof(Joint4));
        AddMissing(missing, EndEffector, nameof(EndEffector));
        AddMissing(missing, Link1Line, nameof(Link1Line));
        AddMissing(missing, Link2Line, nameof(Link2Line));
        AddMissing(missing, ToolLine, nameof(ToolLine));
        AddMissing(missing, BendDegreesInput, nameof(BendDegreesInput));
        AddMissing(missing, BendSignInput, nameof(BendSignInput));
        AddMissing(missing, WristSideInput, nameof(WristSideInput));
        AddMissing(missing, Link1Input, nameof(Link1Input));
        AddMissing(missing, Link2Input, nameof(Link2Input));
        AddMissing(missing, ToolOffsetXInput, nameof(ToolOffsetXInput));
        AddMissing(missing, ToolOffsetYInput, nameof(ToolOffsetYInput));
        AddMissing(missing, ToolDirectionInput, nameof(ToolDirectionInput));
        AddMissing(
            missing,
            SingularityMarginInput,
            nameof(SingularityMarginInput));
        AddMissing(missing, PoseReadout, nameof(PoseReadout));
        AddMissing(missing, TransitionReadout, nameof(TransitionReadout));
        AddMissing(missing, StatusReadout, nameof(StatusReadout));
        AddMissing(missing, ModeReadout, nameof(ModeReadout));
        AddMissing(missing, ApplyButton, nameof(ApplyButton));
        AddMissing(
            missing,
            SaveCandidateButton,
            nameof(SaveCandidateButton));
        AddMissing(missing, Front150Button, nameof(Front150Button));
        AddMissing(missing, Front170Button, nameof(Front170Button));
        AddMissing(missing, Rear150Button, nameof(Rear150Button));
        AddMissing(missing, Rear170Button, nameof(Rear170Button));
        AddMissing(missing, SingularButton, nameof(SingularButton));
        AddMissing(missing, RadialButton, nameof(RadialButton));
        AddMissing(missing, ClockwiseButton, nameof(ClockwiseButton));
        AddMissing(
            missing,
            CounterClockwiseButton,
            nameof(CounterClockwiseButton));
        error = missing.Count == 0
            ? string.Empty
            : "Scene is missing isolated bindings: " +
              string.Join(", ", missing) + ".";
        return missing.Count == 0;
    }

    private static void AddMissing(
        List<string> missing,
        GodotObject value,
        string name)
    {
        if (value == null)
            missing.Add(name);
    }

    private void ConfigureInputs()
    {
        BendSignInput.Clear();
        BendSignInput.AddItem("Negative (-1)", 0);
        BendSignInput.SetItemMetadata(0, -1);
        BendSignInput.AddItem("Positive (+1)", 1);
        BendSignInput.SetItemMetadata(1, 1);

        WristSideInput.Clear();
        WristSideInput.AddItem("Rear", 0);
        WristSideInput.SetItemMetadata(
            0,
            (int)TransferActionZeroWristSide.Rear);
        WristSideInput.AddItem("Front", 1);
        WristSideInput.SetItemMetadata(
            1,
            (int)TransferActionZeroWristSide.Front);
    }

    private void ConnectControls()
    {
        ApplyButton.Pressed += ApplyInputs;
        SaveCandidateButton.Pressed += SaveCandidateProfile;
        Front150Button.Pressed += () =>
            ApplyPreset(TransferActionZeroWristSide.Front, 150f, false);
        Front170Button.Pressed += () =>
            ApplyPreset(TransferActionZeroWristSide.Front, 170f, false);
        Rear150Button.Pressed += () =>
            ApplyPreset(TransferActionZeroWristSide.Rear, 150f, false);
        Rear170Button.Pressed += () =>
            ApplyPreset(TransferActionZeroWristSide.Rear, 170f, false);
        SingularButton.Pressed += () =>
            ApplyPreset(TransferActionZeroWristSide.Front, 170f, true);
        RadialButton.Pressed += () =>
            SetTransitionKind(TransferActionZeroTransitionKind.PureRadial);
        ClockwiseButton.Pressed += () =>
            SetTransitionKind(
                TransferActionZeroTransitionKind.ClockwiseWristArc);
        CounterClockwiseButton.Pressed += () =>
            SetTransitionKind(
                TransferActionZeroTransitionKind.CounterClockwiseWristArc);
    }

    private void LoadProfileIntoInputs()
    {
        BendDegreesInput.Value = _workingProfile.TargetBendDegrees;
        BendSignInput.Select(_workingProfile.BendSign < 0 ? 0 : 1);
        WristSideInput.Select(
            _workingProfile.DefaultWristSide ==
            TransferActionZeroWristSide.Rear ? 0 : 1);
        Link1Input.Value = _workingProfile.Link1Length;
        Link2Input.Value = _workingProfile.Link2Length;
        ToolOffsetXInput.Value = _workingProfile.ToolLocalOffset.X;
        ToolOffsetYInput.Value = _workingProfile.ToolLocalOffset.Y;
        ToolDirectionInput.Value =
            Mathf.RadToDeg(_workingProfile.LocalToolDirection.Angle());
        SingularityMarginInput.Value =
            _workingProfile.WristSingularityMargin;
    }

    private void ApplyInputs()
    {
        _singularPreview = false;
        _workingProfile.Link1Length = (float)Link1Input.Value;
        _workingProfile.Link2Length = (float)Link2Input.Value;
        _workingProfile.ToolLocalOffset = new Vector2(
            (float)ToolOffsetXInput.Value,
            (float)ToolOffsetYInput.Value);
        _workingProfile.BendSign =
            BendSignInput.GetSelectedId() == 0 ? -1 : 1;
        _workingProfile.TargetBendDegrees =
            (float)BendDegreesInput.Value;
        _workingProfile.DefaultWristSide =
            WristSideInput.GetSelectedId() == 0
                ? TransferActionZeroWristSide.Rear
                : TransferActionZeroWristSide.Front;
        _workingProfile.LocalToolDirection =
            Vector2.FromAngle(
                Mathf.DegToRad((float)ToolDirectionInput.Value));
        _workingProfile.WristSingularityMargin =
            (float)SingularityMarginInput.Value;

        if (!_workingProfile.TryResolve(
                TransferActionZeroCompatibilityOverride.None,
                out _solution,
                out string error))
        {
            StatusReadout.Text = error;
            StatusReadout.Modulate = SingularityColor;
            GD.PrintErr($"[ActionZeroLab] {error}");
            return;
        }

        ApplySolutionToIndependentRig(_solution);
        RefreshReadouts();
    }

    private void ApplyPreset(
        TransferActionZeroWristSide side,
        float bendDegrees,
        bool singular)
    {
        WristSideInput.Select(
            side == TransferActionZeroWristSide.Rear ? 0 : 1);
        BendDegreesInput.Value = bendDegrees;
        if (singular)
        {
            ApplySingularPreview();
            return;
        }

        ApplyInputs();
    }

    private void ApplySingularPreview()
    {
        _singularPreview = true;
        float sign = BendSignInput.GetSelectedId() == 0 ? -1f : 1f;
        Joint2.Rotation = 0f;
        Joint3.Rotation = sign * Mathf.Pi;
        Joint4.Rotation = -sign * Mathf.Pi;
        UpdateRigGeometry(
            (float)Link1Input.Value,
            (float)Link2Input.Value,
            new Vector2(
                (float)ToolOffsetXInput.Value,
                (float)ToolOffsetYInput.Value));
        StatusReadout.Text =
            "[WristSingularityGuard] BLOCKED — W = B, |β| = 180°, " +
            "Joint2 direction is not unique.";
        StatusReadout.Modulate = SingularityColor;
        PoseReadout.Text =
            "Singular preview\n" +
            $"J2 = 0.00°\nJ3 (β) = {sign * 180f:F2}°\n" +
            $"J4 = {-sign * 180f:F2}°\n" +
            "Wrist distance = 0 px\nTopology = Singular";
        RefreshTransitionReadout();
        ModeReadout.Text = "Scenario: singular intercept (not executable)";
        QueueRedraw();
    }

    private void ApplySolutionToIndependentRig(
        TransferActionZeroSolution solution)
    {
        UpdateRigGeometry(
            solution.Geometry.Link1Length,
            solution.Geometry.Link2Length,
            solution.Geometry.ToolLocalOffset);
        Joint2.Rotation = solution.LocalJointPose.Theta1;
        Joint3.Rotation = solution.LocalJointPose.Theta2;
        Joint4.Rotation = solution.LocalJointPose.Theta3;
    }

    private void UpdateRigGeometry(
        float link1,
        float link2,
        Vector2 toolOffset)
    {
        Joint3.Position = new Vector2(link1, 0f);
        Joint4.Position = new Vector2(link2, 0f);
        EndEffector.Position = toolOffset;
        Link1Line.Points =
        [
            Vector2.Zero,
            new Vector2(link1, 0f)
        ];
        Link2Line.Points =
        [
            Vector2.Zero,
            new Vector2(link2, 0f)
        ];
        ToolLine.Points =
        [
            Vector2.Zero,
            toolOffset
        ];
    }

    private void RefreshReadouts()
    {
        TransferActionZeroProfileValue value = _workingProfile.ToValue();
        TransferActionZeroTransitionResult radial =
            TransferActionZeroTransitionAnalyzer.Analyze(
                value,
                TransferActionZeroTransitionKind.PureRadial);
        TransferActionZeroTransitionResult clockwise =
            TransferActionZeroTransitionAnalyzer.Analyze(
                value,
                TransferActionZeroTransitionKind.ClockwiseWristArc);
        TransferActionZeroTransitionResult counterClockwise =
            TransferActionZeroTransitionAnalyzer.Analyze(
                value,
                TransferActionZeroTransitionKind.CounterClockwiseWristArc);

        PoseReadout.Text =
            $"J2 = {Mathf.RadToDeg(_solution.LocalJointPose.Theta1):F2}°\n" +
            $"J3 (β) = {Mathf.RadToDeg(_solution.LocalJointPose.Theta2):F2}°\n" +
            $"J4 = {Mathf.RadToDeg(_solution.LocalJointPose.Theta3):F2}°\n" +
            $"Tool angle = {Mathf.RadToDeg(
                _solution.LocalJointPose.ToolAngle):F2}°\n" +
            $"Wrist = {_solution.LocalWrist}\n" +
            $"TCP = {_solution.LocalTcp}\n" +
            $"d_w = {_solution.WristDistance:F3} px\n" +
            $"R_TCP = {_solution.TcpRadius:F3} px\n" +
            $"BendSign = {_solution.BendSign}\n" +
            $"WristSide = {_solution.WristSide}";
        TransitionReadout.Text =
            $"Pure radial: {(radial.IsSafe ? "SAFE" : "BLOCKED")} " +
            $"(min d_w={radial.MinimumWristDistance:F3}px)\n" +
            $"CW arc: {(clockwise.IsSafe ? "KINEMATICALLY SAFE" : "BLOCKED")}, " +
            $"max ΔJ={Mathf.RadToDeg(
                clockwise.MaximumJointStepRadians):F2}°/sample\n" +
            $"CCW arc: {(counterClockwise.IsSafe ? "KINEMATICALLY SAFE" : "BLOCKED")}, " +
            $"max ΔJ={Mathf.RadToDeg(
                counterClockwise.MaximumJointStepRadians):F2}°/sample\n" +
            "Arc results do not certify equipment collision clearance.";
        StatusReadout.Text =
            "Profile resolved with Exact IK. Production configuration is " +
            "read-only and was not modified.";
        StatusReadout.Modulate = WristColor;
        ModeReadout.Text =
            $"Scenario: {_solution.WristSide} / " +
            $"{Mathf.RadToDeg(_solution.TargetBendRadians):F0}°";
        QueueRedraw();
    }

    private void RefreshTransitionReadout()
    {
        TransferActionZeroTransitionResult result =
            TransferActionZeroTransitionAnalyzer.Analyze(
                _workingProfile.ToValue(),
                _transitionKind);
        TransitionReadout.Text =
            $"{_transitionKind}: {(result.IsSafe ? "KINEMATICALLY SAFE" : "BLOCKED")}\n" +
            $"min wrist distance={result.MinimumWristDistance:F3}px\n" +
            $"max ΔJoint={Mathf.RadToDeg(
                result.MaximumJointStepRadians):F3}°/sample\n" +
            $"TCP path={result.TcpPathLength:F3}px\n" +
            result.Diagnostic;
    }

    private void SetTransitionKind(
        TransferActionZeroTransitionKind kind)
    {
        _transitionKind = kind;
        RefreshTransitionReadout();
        QueueRedraw();
    }

    private void DrawTransitionPath(Vector2 baseLocal)
    {
        if (_workingProfile == null ||
            !_workingProfile.TryResolve(
                TransferActionZeroCompatibilityOverride.None,
                out TransferActionZeroSolution solution,
                out _))
        {
            return;
        }

        const int samples = 96;
        Vector2[] points = new Vector2[samples + 1];
        float radius = solution.WristDistance;
        float directionAngle = solution.LocalToolDirection.Angle();
        for (int i = 0; i <= samples; i++)
        {
            float t = (float)i / samples;
            Vector2 wrist = _transitionKind switch
            {
                TransferActionZeroTransitionKind.PureRadial =>
                    solution.LocalToolDirection *
                    Mathf.Lerp(radius, -radius, t),
                TransferActionZeroTransitionKind.ClockwiseWristArc =>
                    Vector2.FromAngle(directionAngle - Mathf.Pi * t) *
                    radius,
                TransferActionZeroTransitionKind.CounterClockwiseWristArc =>
                    Vector2.FromAngle(directionAngle + Mathf.Pi * t) *
                    radius,
                _ => Vector2.Zero
            };
            Vector2 tcp =
                wrist +
                PlanarArmKinematics.Rotate(
                    solution.Geometry.ToolLocalOffset,
                    directionAngle);
            points[i] = baseLocal + tcp;
        }

        DrawPolyline(
            points,
            _transitionKind == TransferActionZeroTransitionKind.PureRadial
                ? SingularityColor
                : SafePathColor,
            3f,
            true);
    }

    private void ApplyCaptureScenario()
    {
        var scenario = _captureScenarios[_captureScenarioIndex];
        ApplyPreset(scenario.Side, scenario.Bend, scenario.Singular);
        _captureWarmupFrames = 0;
    }

    private void SaveCandidateProfile()
    {
        const string directory = "user://action_zero_lab";
        DirAccess.MakeDirRecursiveAbsolute(
            ProjectSettings.GlobalizePath(directory));
        string stamp = Time.GetDatetimeStringFromSystem()
            .Replace(":", string.Empty, StringComparison.Ordinal)
            .Replace("-", string.Empty, StringComparison.Ordinal);
        string path = $"{directory}/candidate_{stamp}.tres";
        Error saveError = ResourceSaver.Save(_workingProfile, path);
        if (saveError != Error.Ok)
        {
            StatusReadout.Text =
                $"Failed to save isolated candidate: {saveError}.";
            StatusReadout.Modulate = SingularityColor;
            return;
        }

        StatusReadout.Text =
            $"Isolated candidate saved to {path}. Production resources remain unchanged.";
        StatusReadout.Modulate = WristColor;
    }
}
