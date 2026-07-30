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
    [Export] public Label TopologyExplanationReadout { get; set; }
    [Export] public Button ApplyButton { get; set; }
    [Export] public Button SaveCandidateButton { get; set; }
    [Export] public Button Front150Button { get; set; }
    [Export] public Button Front170Button { get; set; }
    [Export] public Button Rear150Button { get; set; }
    [Export] public Button Rear170Button { get; set; }
    [Export] public Button SingularButton { get; set; }
    [Export] public Button RadialButton { get; set; }
    [Export] public Button PlannedFoldButton { get; set; }
    [Export] public Button ClockwiseButton { get; set; }
    [Export] public Button CounterClockwiseButton { get; set; }
    [Export] public Button RunTransitionButton { get; set; }
    [Export] public Button PauseTransitionButton { get; set; }
    [Export] public Button ResetTransitionButton { get; set; }

    [ExportGroup("Lab FoldThrough playback")]
    [Export(PropertyHint.Range, "1,360,1")]
    public float FoldThroughSpeedDegreesPerSecond { get; set; } = 45f;
    [Export(PropertyHint.Range, "0.02,0.50,0.01")]
    public float FoldThroughRampDuration { get; set; } = 0.12f;
    [Export(PropertyHint.Range, "64,2048,64")]
    public int FoldThroughSamples { get; set; } = 512;

    [ExportGroup("Lab drawing")]
    [Export] public Color AxisColor { get; set; } = new("8793a1");
    [Export] public Color WristColor { get; set; } = new("26d9a0");
    [Export] public Color TcpColor { get; set; } = new("8e6cff");
    [Export] public Color SingularityColor { get; set; } = new("ff5a5f");
    [Export] public Color SafePathColor { get; set; } = new("3b9cff");
    [Export] public Color FrontTopologyWarningColor { get; set; } =
        new("ffc857");

    private TransferActionZeroProfile _workingProfile;
    private TransferActionZeroSolution _solution;
    private TransferActionZeroTransitionKind _transitionKind =
        TransferActionZeroTransitionKind.PureRadial;
    private TransferJointSpaceRadialPath _plannedFoldPath;
    private ArcLengthMotionProfile _plannedFoldProfile;
    private bool _transitionAnimating;
    private bool _transitionPaused;
    private float _transitionElapsed;
    private bool _singularPreview;
    private string _captureDirectory = string.Empty;
    private int _captureScenarioIndex = -1;
    private int _captureWarmupFrames;
    private bool _quitAfterAutomaticFoldThrough;

    private readonly (string FileName, TransferActionZeroWristSide Side,
        float Bend, bool Singular, float PlannedProgress)[]
        _captureScenarios =
    [
        ("lab_front_150.png", TransferActionZeroWristSide.Front, 150f, false, -1f),
        ("lab_front_170.png", TransferActionZeroWristSide.Front, 170f, false, -1f),
        ("lab_rear_150.png", TransferActionZeroWristSide.Rear, 150f, false, -1f),
        ("lab_rear_170.png", TransferActionZeroWristSide.Rear, 170f, false, -1f),
        ("lab_singular_intercept.png", TransferActionZeroWristSide.Front, 170f, true, -1f),
        ("lab_planned_foldthrough_front.png", TransferActionZeroWristSide.Front, 170f, false, 0f),
        ("lab_planned_foldthrough_singular.png", TransferActionZeroWristSide.Front, 170f, false, 0.5f),
        ("lab_planned_foldthrough_rear.png", TransferActionZeroWristSide.Front, 170f, false, 1f)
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
                continue;
            }

            if (argument == "--lab-auto-foldthrough")
                _quitAfterAutomaticFoldThrough = true;
        }

        if (!string.IsNullOrWhiteSpace(_captureDirectory))
        {
            Directory.CreateDirectory(_captureDirectory);
            _captureScenarioIndex = 0;
            ApplyCaptureScenario();
        }

        SetProcess(true);
        if (_quitAfterAutomaticFoldThrough)
            CallDeferred(nameof(BeginPlannedFoldThrough));
    }

    public override void _Process(double delta)
    {
        TickPlannedFoldThrough((float)delta);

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
        AddMissing(
            missing,
            TopologyExplanationReadout,
            nameof(TopologyExplanationReadout));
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
        AddMissing(
            missing,
            PlannedFoldButton,
            nameof(PlannedFoldButton));
        AddMissing(missing, ClockwiseButton, nameof(ClockwiseButton));
        AddMissing(
            missing,
            CounterClockwiseButton,
            nameof(CounterClockwiseButton));
        AddMissing(
            missing,
            RunTransitionButton,
            nameof(RunTransitionButton));
        AddMissing(
            missing,
            PauseTransitionButton,
            nameof(PauseTransitionButton));
        AddMissing(
            missing,
            ResetTransitionButton,
            nameof(ResetTransitionButton));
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
        BendSignInput.AddItem("负向折弯 Negative (-1)", 0);
        BendSignInput.SetItemMetadata(0, -1);
        BendSignInput.AddItem("正向折弯 Positive (+1)", 1);
        BendSignInput.SetItemMetadata(1, 1);

        WristSideInput.Clear();
        WristSideInput.AddItem("Rear（腕点后侧）", 0);
        WristSideInput.SetItemMetadata(
            0,
            (int)TransferActionZeroWristSide.Rear);
        WristSideInput.AddItem("Front（腕点前侧）", 1);
        WristSideInput.SetItemMetadata(
            1,
            (int)TransferActionZeroWristSide.Front);
        SingularButton.Text =
            "Singular 奇异位（预留标记，本阶段略过）";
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
        PlannedFoldButton.Pressed += () =>
            SetTransitionKind(
                TransferActionZeroTransitionKind
                    .PlannedJointSpaceFoldThrough);
        ClockwiseButton.Pressed += () =>
            SetTransitionKind(
                TransferActionZeroTransitionKind.ClockwiseWristArc);
        CounterClockwiseButton.Pressed += () =>
            SetTransitionKind(
                TransferActionZeroTransitionKind.CounterClockwiseWristArc);
        RunTransitionButton.Pressed += BeginPlannedFoldThrough;
        PauseTransitionButton.Pressed += ToggleTransitionPause;
        ResetTransitionButton.Pressed += ResetTransitionPlayback;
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
        StopTransitionPlayback();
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
        StopTransitionPlayback();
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
            "奇异位预留标记：W = B，|β| = 180°。" +
            "本阶段不展开奇异位路径分析。";
        StatusReadout.Modulate = SingularityColor;
        PoseReadout.Text =
            "奇异位预览（不可执行）\n" +
            $"J2 基座回转 = 0.00°\n" +
            $"J3 折弯角 β = {sign * 180f:F2}°\n" +
            $"J4 工具补偿 = {-sign * 180f:F2}°\n" +
            "侧向符号 σ_w = 0（侧别未定义）\n" +
            "有符号腕点距离 s_w = 0 px\n" +
            "拓扑区域 = Singular（预留标记）";
        TransitionReadout.Text =
            "奇异位只保留红色位置标记。\n" +
            "本阶段不对穿越方式、约束或路径可行性作结论。";
        ModeReadout.Text = "场景：奇异位预留标记";
        TopologyExplanationReadout.Text =
            "奇异位预留：真实腕点 W 与基座 B 重合，侧向符号 σ_w 暂不定义。" +
            "本阶段只标出该位置，不把它纳入 Front / Rear 数学结论。";
        TopologyExplanationReadout.Modulate = SingularityColor;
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
        PoseReadout.Text =
            $"J2 基座回转 = {Mathf.RadToDeg(
                _solution.LocalJointPose.Theta1):F2}°\n" +
            $"J3 折弯角 β = {Mathf.RadToDeg(
                _solution.LocalJointPose.Theta2):F2}°\n" +
            $"J4 工具补偿 = {Mathf.RadToDeg(
                _solution.LocalJointPose.Theta3):F2}°\n" +
            $"片叉方向角 = {Mathf.RadToDeg(
                _solution.LocalJointPose.ToolAngle):F2}°\n" +
            $"真实腕点 W = {_solution.LocalWrist}\n" +
            $"取放点 TCP = {_solution.LocalTcp}\n" +
            $"腕点距离 d_w = {_solution.WristDistance:F3} px\n" +
            $"侧向符号 σ_w = {_solution.WristSideSign:+0;-0;0}\n" +
            $"有符号腕点距离 s_w = {
                _solution.SignedWristDistance:+0.000;-0.000;0.000} px\n" +
            $"TCP 半径 R_TCP = {_solution.TcpRadius:F3} px\n" +
            $"折弯分支 BendSign = {_solution.BendSign}\n" +
            $"腕点拓扑 WristSide = {_solution.WristSide}";
        TransitionReadout.Text =
            "侧向数学模型：\n" +
            $"σ_w = {_solution.WristSideSign:+0;-0;0}，" +
            $"s_w = σ_w · d_w = {
                _solution.SignedWristDistance:+0.000;-0.000;0.000} px\n" +
            "W = B + s_w · e_φ\n" +
            "P_TCP = W + R(φ) · t\n" +
            $"当前侧别 = {WristSideChinese(_solution.WristSide)}\n" +
            "奇异位暂只保留红色标记，不在本阶段展开。";
        StatusReadout.Text =
            "Profile 已通过 Exact IK。这里只修改隔离副本，" +
            "不会回写 TransferMaskDemo 的生产配置。";
        StatusReadout.Modulate = WristColor;
        ModeReadout.Text =
            $"当前场景：{WristSideChinese(_solution.WristSide)} / " +
            $"折弯程度 {Mathf.RadToDeg(
                _solution.TargetBendRadians):F0}°";
        RefreshTopologyExplanation();
        QueueRedraw();
    }

    private void RefreshTransitionReadout()
    {
        TransferActionZeroTransitionResult result =
            TransferActionZeroTransitionAnalyzer.Analyze(
                _workingProfile.ToValue(),
                _transitionKind);
        TransitionReadout.Text =
            $"{TransitionKindChinese(_transitionKind)}：" +
            $"{TransitionResultChinese(result)}\n" +
            $"最小腕点距离 = {result.MinimumWristDistance:F3} px\n" +
            $"最大单关节步长 = {Mathf.RadToDeg(
                result.MaximumJointStepRadians):F3}°/采样\n" +
            $"TCP 路径长度 = {result.TcpPathLength:F3} px\n" +
            (result.IsSafe
                ? result.Diagnostic
                : "路径进入腕点奇异区，禁止作为生产运动输入。");
    }

    private void SetTransitionKind(
        TransferActionZeroTransitionKind kind)
    {
        StopTransitionPlayback();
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

        int samples = Mathf.Max(FoldThroughSamples / 4, 96);
        Vector2[] points = new Vector2[samples + 1];
        float radius = solution.WristDistance;
        float directionAngle = solution.LocalToolDirection.Angle();
        TransferJointSpaceRadialPath plannedPath = null;
        if (_transitionKind ==
                TransferActionZeroTransitionKind
                    .PlannedJointSpaceFoldThrough &&
            !TransferActionZeroTransitionAnalyzer
                .TryCreatePlannedJointSpaceFoldThrough(
                    _workingProfile.ToValue(),
                    FoldThroughSamples,
                    out _,
                    out plannedPath,
                    out _))
        {
            return;
        }

        for (int i = 0; i <= samples; i++)
        {
            float t = (float)i / samples;
            if (plannedPath != null)
            {
                points[i] =
                    baseLocal +
                    plannedPath.SampleByParameter(t).TcpGlobal;
                continue;
            }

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
            _transitionKind ==
                TransferActionZeroTransitionKind.PureRadial
                ? SingularityColor
                : SafePathColor,
            3f,
            true);
    }

    private void ApplyCaptureScenario()
    {
        var scenario = _captureScenarios[_captureScenarioIndex];
        ApplyPreset(scenario.Side, scenario.Bend, scenario.Singular);
        if (scenario.PlannedProgress >= 0f)
            ApplyPlannedCaptureProgress(scenario.PlannedProgress);
        _captureWarmupFrames = 0;
    }

    private void ApplyPlannedCaptureProgress(float progress)
    {
        _transitionKind =
            TransferActionZeroTransitionKind
                .PlannedJointSpaceFoldThrough;
        RefreshTransitionReadout();
        if (!TransferActionZeroTransitionAnalyzer
                .TryCreatePlannedJointSpaceFoldThrough(
                    _workingProfile.ToValue(),
                    FoldThroughSamples,
                    out _,
                    out _plannedFoldPath,
                    out string error))
        {
            StatusReadout.Text = error;
            StatusReadout.Modulate = SingularityColor;
            return;
        }

        float clamped = Mathf.Clamp(progress, 0f, 1f);
        ApplyPlannedFoldSample(clamped);
        TransferJointSpaceRadialSample sample =
            _plannedFoldPath.SampleByParameter(clamped);
        StatusReadout.Text =
            "实际渲染校验帧：计划 1:-2:1 关节穿越，" +
            $"进度={clamped:P0}，区域={sample.Topology}。" +
            "奇异帧是明确的运动事件，不触发 IK 重求解。";
        StatusReadout.Modulate =
            sample.Topology == TransferWristTopologyRegion.Singular
                ? SingularityColor
                : WristColor;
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
                $"隔离候选保存失败：{saveError}。";
            StatusReadout.Modulate = SingularityColor;
            return;
        }

        StatusReadout.Text =
            $"隔离候选已保存到 {path}。生产 Resource 未修改。";
        StatusReadout.Modulate = WristColor;
    }

    private void RefreshTopologyExplanation()
    {
        if (_solution.WristSide == TransferActionZeroWristSide.Front)
        {
            TopologyExplanationReadout.Text =
                "Front（前侧腕点）：σ_w = +1，s_w = +d_w > 0，" +
                "真实腕点满足 W = B + s_w·e_φ，位于工具正方向一侧。" +
                "共线时 TCP 半径满足 R_TCP = t + d_w。它不是 Rear 的镜像折回姿态。" +
                "因此即使 |β| 从 150° 增大到 170°，主连杆仍可能视觉上像“没有折回去”；" +
                "这是腕点拓扑造成的，不是 β 没有生效。";
            TopologyExplanationReadout.Modulate =
                FrontTopologyWarningColor;
            return;
        }

        TopologyExplanationReadout.Text =
            "Rear（后侧腕点）：σ_w = -1，s_w = -d_w < 0，" +
            "真实腕点满足 W = B + s_w·e_φ，位于工具反方向一侧。" +
            "TCP 半径满足 R_TCP = t - d_w。主连杆围绕基座向后折回，" +
            "所以 150° 与 170° 都更符合当前期望的回缩视觉。";
        TopologyExplanationReadout.Modulate = WristColor;
    }

    private static string WristSideChinese(
        TransferActionZeroWristSide side)
    {
        return side == TransferActionZeroWristSide.Front
            ? "Front（腕点前侧）"
            : "Rear（腕点后侧）";
    }

    private static string TransitionKindChinese(
        TransferActionZeroTransitionKind kind)
    {
        return kind switch
        {
            TransferActionZeroTransitionKind.PureRadial =>
                "纯径向 Front/Rear 切换",
            TransferActionZeroTransitionKind
                .PlannedJointSpaceFoldThrough =>
                "计划关节穿越 1:-2:1（主动通过完全折叠位）",
            TransferActionZeroTransitionKind.ClockwiseWristArc =>
                "顺时针非零腕点圆弧",
            TransferActionZeroTransitionKind.CounterClockwiseWristArc =>
                "逆时针非零腕点圆弧",
            _ => kind.ToString()
        };
    }

    private static string TransitionResultChinese(
        TransferActionZeroTransitionResult result)
    {
        if (!result.IsSafe)
            return "已阻断";
        return result.Kind ==
               TransferActionZeroTransitionKind
                   .PlannedJointSpaceFoldThrough
            ? "允许主动穿越（奇异位作为显式事件）"
            : "运动学连续";
    }

    private void BeginPlannedFoldThrough()
    {
        StopTransitionPlayback();
        _transitionKind =
            TransferActionZeroTransitionKind
                .PlannedJointSpaceFoldThrough;
        RefreshTransitionReadout();
        if (!TransferActionZeroTransitionAnalyzer
                .TryCreatePlannedJointSpaceFoldThrough(
                    _workingProfile.ToValue(),
                    FoldThroughSamples,
                    out _,
                    out _plannedFoldPath,
                    out string plannerError))
        {
            StatusReadout.Text = plannerError;
            StatusReadout.Modulate = SingularityColor;
            return;
        }

        if (!ArcLengthMotionProfile.TryCreate(
                _plannedFoldPath.MaximumJointTravelRadians,
                Mathf.DegToRad(
                    Mathf.Max(
                        FoldThroughSpeedDegreesPerSecond,
                        0.001f)),
                FoldThroughRampDuration,
                out _plannedFoldProfile,
                out string timingError))
        {
            StatusReadout.Text =
                "[PlannedFoldThroughViolation] " + timingError;
            StatusReadout.Modulate = SingularityColor;
            _plannedFoldPath = null;
            return;
        }

        _transitionElapsed = 0f;
        _transitionPaused = false;
        _transitionAnimating = true;
        PauseTransitionButton.Text = "暂停穿越";
        ApplyPlannedFoldSample(0f);
        StatusReadout.Text =
            "正在执行明确的 1:-2:1 关节空间穿越：J2:+s、" +
            "J3:-2s、J4:+s。该阶段不调用 IK，也不包裹原始角度。";
        StatusReadout.Modulate = SafePathColor;
    }

    private void TickPlannedFoldThrough(float delta)
    {
        if (!_transitionAnimating ||
            _transitionPaused ||
            _plannedFoldPath == null)
        {
            return;
        }

        _transitionElapsed = Mathf.Min(
            _transitionElapsed + Mathf.Max(delta, 0f),
            _plannedFoldProfile.Duration);
        float progress =
            _plannedFoldProfile.NormalizedDistanceAtElapsed(
                _transitionElapsed);
        ApplyPlannedFoldSample(progress);
        if (_transitionElapsed < _plannedFoldProfile.Duration)
            return;

        _transitionAnimating = false;
        PauseTransitionButton.Text = "暂停穿越";
        TransferJointSpaceRadialSample finalSample =
            _plannedFoldPath.SampleByParameter(1f);
        StatusReadout.Text =
            "计划关节穿越已完成：Front/Rear 侧别已切换，" +
            $"最终区域 = {finalSample.Topology}，" +
            "完整折叠位只作为路径中的显式事件。";
        StatusReadout.Modulate = WristColor;
        if (_quitAfterAutomaticFoldThrough)
        {
            GD.Print(
                "[ActionZeroLab] PASS: planned 1:-2:1 FoldThrough " +
                "completed without IK or raw-angle wrapping.");
            GetTree().Quit();
        }
    }

    private void ApplyPlannedFoldSample(float progress)
    {
        TransferJointSpaceRadialSample sample =
            _plannedFoldPath.SampleByParameter(progress);
        Joint2.Rotation = sample.Joints.Theta1;
        Joint3.Rotation = sample.Joints.Theta2;
        Joint4.Rotation = sample.Joints.Theta3;
        ModeReadout.Text =
            $"计划穿越 {progress:P0} · 区域 {sample.Topology} · " +
            $"J2/J3/J4 = " +
            $"{Mathf.RadToDeg(sample.Joints.Theta1):F1}° / " +
            $"{Mathf.RadToDeg(sample.Joints.Theta2):F1}° / " +
            $"{Mathf.RadToDeg(sample.Joints.Theta3):F1}°";
        PoseReadout.Text =
            "计划关节穿越实时派生值\n" +
            $"J2 基座回转 = {Mathf.RadToDeg(
                sample.Joints.Theta1):F2}°\n" +
            $"J3 原始折弯角 = {Mathf.RadToDeg(
                sample.Joints.Theta2):F2}°\n" +
            $"J4 工具补偿 = {Mathf.RadToDeg(
                sample.Joints.Theta3):F2}°\n" +
            $"片叉方向角 = {Mathf.RadToDeg(
                sample.Joints.ToolAngle):F2}°\n" +
            $"真实腕点 W = ({sample.WristGlobal.X:F3}, " +
            $"{sample.WristGlobal.Y:F3}) px\n" +
            $"取放点 TCP = ({sample.TcpGlobal.X:F3}, " +
            $"{sample.TcpGlobal.Y:F3}) px\n" +
            $"腕点距离 d_w = {sample.WristDistance:F3} px\n" +
            $"有符号腕点距离 s_w = {
                sample.SignedWristDistance:+0.000;-0.000;0.000} px\n" +
            $"实时拓扑区域 = {sample.Topology}\n" +
            "输入框 = 穿越起点；本区 = 当前动画帧。";
        if (sample.Topology == TransferWristTopologyRegion.Singular)
        {
            TopologyExplanationReadout.Text =
                "当前实时位置：Singular（完全折叠事件）。" +
                "此帧由连续原始关节轨迹直接给出；不调用 IK，不选择新解支，" +
                "下一帧继续沿同一 1:-2:1 轨迹进入另一侧。";
            TopologyExplanationReadout.Modulate = SingularityColor;
        }
        else
        {
            TopologyExplanationReadout.Text =
                $"当前实时位置：{sample.Topology}。" +
                "输入控件中的 WristSide 是起点配置；实时侧别由 " +
                "s_w=(W-B)·e_φ 的符号逐帧测得。计划穿越允许该符号" +
                "仅在明确的完全折叠事件处改变一次。";
            TopologyExplanationReadout.Modulate =
                sample.Topology == TransferWristTopologyRegion.Front
                    ? FrontTopologyWarningColor
                    : WristColor;
        }
        QueueRedraw();
    }

    private void ToggleTransitionPause()
    {
        if (!_transitionAnimating)
            return;

        _transitionPaused = !_transitionPaused;
        PauseTransitionButton.Text =
            _transitionPaused ? "继续穿越" : "暂停穿越";
        StatusReadout.Text =
            _transitionPaused
                ? "计划关节穿越已暂停；当前原始关节角保持不变。"
                : "计划关节穿越已恢复；从当前进度继续，不重新求解。";
    }

    private void ResetTransitionPlayback()
    {
        StopTransitionPlayback();
        ApplyInputs();
        RefreshTransitionReadout();
    }

    private void StopTransitionPlayback()
    {
        _transitionAnimating = false;
        _transitionPaused = false;
        _transitionElapsed = 0f;
        _plannedFoldPath = null;
        PauseTransitionButton.Text = "暂停穿越";
    }
}
