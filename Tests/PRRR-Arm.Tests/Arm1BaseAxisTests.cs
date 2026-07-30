using Godot;
using System.Text.RegularExpressions;
using Xunit;

public sealed class Arm1BaseAxisTests
{
    private static readonly Vector2 DockA = new(983f, 724f);
    private static readonly Vector2 DockB = new(1088f, 724f);
    private const float Tolerance = 0.5f;

    [Fact]
    public void CalibrationRequiresFiniteDistinctHorizontalDocks()
    {
        Assert.True(TryCreate(out _, out string validError), validError);

        Assert.False(TransferBaseAxis.TryCreate(
            DockA,
            DockA,
            Tolerance,
            out _,
            out string zeroLengthError));
        Assert.Contains("non-zero", zeroLengthError);

        Assert.False(TransferBaseAxis.TryCreate(
            DockA,
            DockB + Vector2.Down,
            Tolerance,
            out _,
            out string verticalError));
        Assert.Contains("horizontal", verticalError);

        Assert.False(TransferBaseAxis.TryCreate(
            new Vector2(float.NaN, DockA.Y),
            DockB,
            Tolerance,
            out _,
            out string finiteError));
        Assert.Contains("finite", finiteError);
    }

    [Fact]
    public void StationAnchorsMustResolveToExactlyDockAOrDockB()
    {
        Assert.True(TryCreate(out TransferBaseAxis axis, out string createError), createError);

        Assert.True(axis.TryResolveDock(DockA, out float a, out string aError), aError);
        Assert.Equal(0f, a);
        Assert.True(axis.TryResolveDock(DockB, out float b, out string bError), bError);
        Assert.Equal(1f, b);

        Assert.False(axis.TryResolveDock(
            DockA.Lerp(DockB, 0.5f),
            out _,
            out string midpointError));
        Assert.Contains("exactly one", midpointError);
    }

    [Fact]
    public void EveryInterpolatedSampleStaysOnTheABSegmentWithoutYDrift()
    {
        Assert.True(TryCreate(out TransferBaseAxis axis, out string createError), createError);

        for (int i = 0; i <= 100; i++)
        {
            float progress = i / 100f;
            Assert.True(axis.TryInterpolate(
                0f,
                1f,
                progress,
                out Vector2 position,
                out string interpolationError), interpolationError);
            Assert.InRange(position.X, DockA.X, DockB.X);
            Assert.Equal(DockA.Y, position.Y, 4);
        }
    }

    [Fact]
    public void SameDockLegsRemainStationaryAndRoundTripsDoNotAccumulate()
    {
        Assert.True(TryCreate(out TransferBaseAxis axis, out string createError), createError);

        foreach (float progress in new[] { 0f, 0.2f, 0.5f, 0.8f, 1f })
        {
            Assert.True(axis.TryInterpolate(
                0f,
                0f,
                progress,
                out Vector2 atA,
                out string atAError), atAError);
            Assert.Equal(DockA, atA);
        }

        Vector2 position = DockA;
        for (int cycle = 0; cycle < 100; cycle++)
        {
            Assert.True(axis.TryInterpolate(
                0f,
                1f,
                1f,
                out position,
                out string toBError), toBError);
            Assert.Equal(DockB, position);

            Assert.True(axis.TryInterpolate(
                1f,
                0f,
                1f,
                out position,
                out string toAError), toAError);
            Assert.Equal(DockA, position);
        }
    }

    [Fact]
    public void ConstraintClampsOnlyFloatingPointToleranceAndRejectsRealOvertravel()
    {
        Assert.True(TryCreate(out TransferBaseAxis axis, out string createError), createError);

        Assert.True(axis.TryConstrain(
            DockA + new Vector2(-0.25f, 0.25f),
            out Vector2 clamped,
            out string clampError), clampError);
        Assert.Equal(DockA, clamped);

        Assert.False(axis.TryConstrain(
            DockA + new Vector2(-3f, 0f),
            out _,
            out string overtravelError));
        Assert.Contains("outside", overtravelError);

        Assert.False(axis.TryConstrain(
            DockA + new Vector2(0f, 3f),
            out _,
            out string offAxisError));
        Assert.Contains("leaves", offAxisError);

        Assert.False(axis.TryConstrain(
            new Vector2(float.PositiveInfinity, DockA.Y),
            out _,
            out string finiteError));
        Assert.Contains("non-finite", finiteError);
    }

    [Fact]
    public void SceneUsesSharedDockCalibrationForEveryArm1Station()
    {
        string scene = File.ReadAllText(RepoPath(
            "PRRR_Arm/TransferMaskDemo/transfer_mask_demo.tscn"));

        Assert.Contains(
            "Arm1DockA = NodePath(\"Calibration/Arm1BaseAxis/DockA\")",
            scene);
        Assert.Contains(
            "Arm1DockB = NodePath(\"Calibration/Arm1BaseAxis/DockB\")",
            scene);
        Assert.Contains(
            "[node name=\"DockA\" type=\"Marker2D\" parent=\"Calibration/Arm1BaseAxis\"]",
            scene);
        Assert.Contains(
            "[node name=\"DockB\" type=\"Marker2D\" parent=\"Calibration/Arm1BaseAxis\"]",
            scene);

        AssertStationDock(scene, "F01", "DockA");
        AssertStationDock(scene, "EA", "DockA");
        AssertStationDock(scene, "S03", "DockA");
        AssertStationDock(scene, "F02", "DockB");
        AssertStationDock(scene, "EB", "DockB");

        Assert.DoesNotContain(
            "[node name=\"Arm1BaseAnchor\" type=\"Marker2D\" parent=\"Stations/F01\"]",
            scene);
        Assert.DoesNotContain(
            "[node name=\"Arm1BaseAnchor\" type=\"Marker2D\" parent=\"Stations/F02\"]",
            scene);
        Assert.DoesNotContain(
            "[node name=\"Arm1BaseAnchor\" type=\"Marker2D\" parent=\"Stations/EA\"]",
            scene);
        Assert.DoesNotContain(
            "[node name=\"Arm1BaseAnchor\" type=\"Marker2D\" parent=\"Stations/EB\"]",
            scene);
        Assert.DoesNotContain(
            "[node name=\"Arm1BaseAnchor\" type=\"Marker2D\" parent=\"Stations/S03\"]",
            scene);
    }

    [Fact]
    public void ControllerHasOneArm1BasePositionWriter()
    {
        string controller = File.ReadAllText(RepoPath(
            "Scripts/Demos/Transfer/Mask/TransferMaskDemoController.cs"));

        MatchCollection writes = Regex.Matches(
            controller,
            @"\b(?:Arm1BaseMover|[A-Za-z_][A-Za-z0-9_]*\.BaseMover)\.GlobalPosition\s*=");
        Match write = Assert.Single(writes.Cast<Match>());
        int writerStart = controller.IndexOf(
            "private bool TryWriteArm1BasePosition",
            StringComparison.Ordinal);
        int writerEnd = controller.IndexOf(
            "private bool StopForArm1BaseError",
            writerStart,
            StringComparison.Ordinal);

        Assert.True(writerStart >= 0);
        Assert.True(writerEnd > writerStart);
        Assert.InRange(write.Index, writerStart, writerEnd);
        Assert.Contains("TryConstrain", controller[writerStart..writerEnd]);
    }

    [Fact]
    public void PauseGuardPrecedesAllPerFrameMotionAdvancement()
    {
        string controller = File.ReadAllText(RepoPath(
            "Scripts/Demos/Transfer/Mask/TransferMaskDemoController.cs"));
        string process = MethodBlock(
            controller,
            "public override void _Process(double delta)",
            "public bool SelectRoute");

        int pauseGuard = process.IndexOf("if (_paused)", StringComparison.Ordinal);
        int phaseAdvance = process.IndexOf("_phaseTime += dt", StringComparison.Ordinal);
        int phaseTick = process.IndexOf("TickTransferPhase()", StringComparison.Ordinal);

        Assert.True(pauseGuard >= 0);
        Assert.True(phaseAdvance > pauseGuard);
        Assert.True(phaseTick > phaseAdvance);
        Assert.Contains("return;", process[pauseGuard..phaseAdvance]);
    }

    [Fact]
    public void ResetResolvesTheRouteStartDockAndUsesTheCentralWriter()
    {
        string controller = File.ReadAllText(RepoPath(
            "Scripts/Demos/Transfer/Mask/TransferMaskDemoController.cs"));
        string reset = MethodBlock(
            controller,
            "public void ResetDemo()",
            "private bool ValidateRequiredNodes");

        Assert.Contains("TryGetArm1MoverAtStationDock", reset);
        Assert.Contains("TryWriteArm1BasePosition", reset);
        Assert.DoesNotContain("Arm1BaseMover.GlobalPosition =", reset);

        string waitingPose = MethodBlock(
            controller,
            "private void ApplyWaitingPose",
            "private void StartNextTransfer");
        Assert.Contains("TryBuildArm1StationPath", waitingPose);
        Assert.Contains("ApplyArm1ActionZero", waitingPose);
        Assert.DoesNotContain("ApplyArm1ParkPose", waitingPose);
        Assert.DoesNotContain("Arm1BaseMover.GlobalPosition =", waitingPose);
    }

    [Fact]
    public void Arm1StationCyclesUsePerStationActionZeroWithoutIntermediateGlobalPark()
    {
        string controller = File.ReadAllText(RepoPath(
            "Scripts/Demos/Transfer/Mask/TransferMaskDemoController.cs"));

        string localMotion = MethodBlock(
            controller,
            "private void TickArm1LocalMotion",
            "private void TickArm1HomeTransfer");
        Assert.DoesNotContain("SourcePark", localMotion);
        Assert.DoesNotContain("TargetPark", localMotion);
        Assert.DoesNotContain("Park-to-station-home", localMotion);
        Assert.DoesNotContain("station-home-to-Park", localMotion);
        Assert.Contains("ApplyArm1StationPathSample", localMotion);

        string actionZeroTransfer = MethodBlock(
            controller,
            "private void TickArm1HomeTransfer",
            "private bool ApplyArm1ActionZero");
        Assert.Contains("sourcePath.HomeJoints", actionZeroTransfer);
        Assert.Contains("targetPath.HomeJoints", actionZeroTransfer);
        Assert.DoesNotContain("SourcePark", actionZeroTransfer);
        Assert.DoesNotContain("TargetPark", actionZeroTransfer);

        string constrainedTransfer = MethodBlock(
            controller,
            "private void TickArm1ConstrainedActionZeroTransfer",
            "private void BeginArm1GlobalDefaultReturn");
        Assert.Contains("plan.SampleMover(t)", constrainedTransfer);
        Assert.Contains("plan.SampleJoints(t)", constrainedTransfer);
        Assert.DoesNotContain("LerpJointPose", constrainedTransfer);
        Assert.Contains(
            "global::Arm1HomeTransferMode.ConstrainedActionZero",
            controller);

        string startTransfer = MethodBlock(
            controller,
            "private void StartNextTransfer",
            "private void TickTransferPhase");
        Assert.DoesNotContain("ApplyArm1ParkPose", startTransfer);
    }

    [Fact]
    public void SceneProvidesOneCanonicalReverseFoldActionZeroForAllArm1Stations()
    {
        string scene = File.ReadAllText(RepoPath(
            "PRRR_Arm/TransferMaskDemo/transfer_mask_demo.tscn"));

        Assert.Contains(
            "Arm1ActionZeroTcpReference = NodePath(\"Calibration/Arm1ActionZeroReference/Tcp\")",
            scene);
        Assert.Contains(
            "Arm1ActionZeroDirectionReference = NodePath(\"Calibration/Arm1ActionZeroReference/ToolDirection\")",
            scene);
        foreach (string station in new[] { "F01", "F02", "EA", "EB", "S03" })
        {
            Assert.DoesNotContain(
                "Arm1BendSign",
                NodeBlock(scene, station, "Stations"));
        }

        Assert.Contains(
            "ActionZeroProfile = ExtResource(\"24_action_profile\")",
            scene);
        string profile = File.ReadAllText(RepoPath(
            "PRRR_Arm/ActionZero/transfer_action_zero_profile.tres"));
        Assert.Contains("BendSign = -1", profile);
    }

    private static bool TryCreate(out TransferBaseAxis axis, out string error)
    {
        return TransferBaseAxis.TryCreate(
            DockA,
            DockB,
            Tolerance,
            out axis,
            out error);
    }

    private static void AssertStationDock(string scene, string station, string dock)
    {
        string block = NodeBlock(scene, station, "Stations");
        Assert.Contains(
            $"Arm1BaseAnchor = NodePath(\"../../Calibration/Arm1BaseAxis/{dock}\")",
            block);
    }

    private static string NodeBlock(string scene, string nodeName, string parent)
    {
        string header =
            $"[node name=\"{nodeName}\" type=\"Node2D\" parent=\"{parent}\"";
        int start = scene.IndexOf(header, StringComparison.Ordinal);
        Assert.True(start >= 0, $"Missing scene node {parent}/{nodeName}.");
        int end = scene.IndexOf("\n[node ", start + header.Length, StringComparison.Ordinal);
        return end >= 0 ? scene[start..end] : scene[start..];
    }

    private static string MethodBlock(string source, string startText, string nextText)
    {
        int start = source.IndexOf(startText, StringComparison.Ordinal);
        Assert.True(start >= 0, $"Missing method start: {startText}");
        int end = source.IndexOf(nextText, start + startText.Length, StringComparison.Ordinal);
        Assert.True(end > start, $"Missing method boundary: {nextText}");
        return source[start..end];
    }

    private static string RepoPath(string relativePath)
    {
        DirectoryInfo? current = new(AppContext.BaseDirectory);
        while (current != null && !File.Exists(Path.Combine(current.FullName, "project.godot")))
            current = current.Parent;
        Assert.NotNull(current);
        return Path.Combine(
            current!.FullName,
            relativePath.Replace('/', Path.DirectorySeparatorChar));
    }
}
