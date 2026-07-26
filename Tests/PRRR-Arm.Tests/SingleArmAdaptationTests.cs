using Godot;
using Xunit;

public sealed class SingleArmAdaptationTests
{
    [Fact]
    public void TwoPointCalibrationMapsArbitrarySourceDirectionAndPreservesCrossThickness()
    {
        Vector2 sourceStart = new(0f, -110f);
        Vector2 sourceEnd = new(0f, 80f);
        Vector2 targetStart = new(0f, 0f);
        Vector2 targetEnd = new(210f, 35f);

        Assert.True(ArmVisualAdapter.TryComputeAnchorTransform(
            sourceStart, sourceEnd, targetStart, targetEnd, out Transform2D transform));

        AssertClose(targetStart, transform * sourceStart, 0.0001f);
        AssertClose(targetEnd, transform * sourceEnd, 0.0001f);

        Vector2 sourceAxis = (sourceEnd - sourceStart).Normalized();
        Vector2 sourceNormal = new(-sourceAxis.Y, sourceAxis.X);
        Vector2 mappedNormal = transform * (sourceStart + sourceNormal) - transform * sourceStart;
        Assert.InRange(mappedNormal.Length(), 0.9999f, 1.0001f);
    }

    [Fact]
    public void CalibrationIgnoresTextureCanvasBoundsAndSupportsReverseAnchors()
    {
        Vector2 sourceStart = new(100f, -40f);
        Vector2 sourceEnd = new(-110f, 40f);

        Assert.True(ArmVisualAdapter.TryComputeAnchorTransform(
            sourceStart, sourceEnd, Vector2.Zero, new Vector2(92f, 0f), out Transform2D transform));
        AssertClose(Vector2.Zero, transform * sourceStart, 0.0001f);
        AssertClose(new Vector2(92f, 0f), transform * sourceEnd, 0.0001f);

        // The mapper has no texture-size or alpha-bounds input; only authored anchors affect the result.
        Assert.True(ArmVisualAdapter.TryComputeAnchorTransform(
            sourceStart, sourceEnd, Vector2.Zero, new Vector2(92f, 0f), out Transform2D second));
        AssertClose(transform.Origin, second.Origin, 0.0001f);
        AssertClose(transform.X, second.X, 0.0001f);
        AssertClose(transform.Y, second.Y, 0.0001f);
    }

    [Fact]
    public void DegenerateVisualAnchorsAreRejected()
    {
        Assert.False(ArmVisualAdapter.TryComputeAnchorTransform(
            Vector2.One, Vector2.One, Vector2.Zero, Vector2.Right, out _));
        Assert.False(ArmVisualAdapter.TryComputeAnchorTransform(
            Vector2.Zero, Vector2.Right, Vector2.One, Vector2.One, out _));
    }

    [Theory]
    [InlineData(168f, 168f, 262f)]
    [InlineData(210f, 140f, 267f)]
    public void LabTargetsAreExactlyReachableForBothGeometryCases(float link1, float link2, float toolOffset)
    {
        PlanarArmGeometry geometry = new(link1, link2, new Vector2(toolOffset, 0f), 0.5f);
        PlanarJointPose home = new(
            Mathf.DegToRad(80f),
            Mathf.DegToRad(-160f),
            Mathf.DegToRad(80f));
        PlanarJointLimits limits = PlanarJointLimits.Symmetric(Mathf.DegToRad(170f));

        AssertExact(geometry, new Vector2(500f, 100f), 0f, home, limits);
        AssertExact(geometry, new Vector2(420f, -180f), Mathf.DegToRad(-20f), home, limits);
    }

    [Fact]
    public void ReferenceDefaultStationBuildsProceduralTransferSegments()
    {
        PlanarArmGeometry geometry = new(168f, 168f, new Vector2(262f, 0f), 0.5f);
        bool built = SingleArmDemo.TryBuildReferencePath(
            geometry,
            new Vector2(500f, -160f),
            inlineStroke: 180f,
            homeRadius: 180f,
            SingleArmReferenceTiming.Default,
            PlanarJointPose.Zero,
            PlanarJointLimits.Symmetric(Mathf.DegToRad(360f)),
            out SingleArmReferencePath path,
            out string error);

        Assert.True(built, error);
        Assert.False(path.IsCentered);
        Assert.Equal(3, path.Segments.Length);
        Assert.Equal(SingleArmPathSegmentKind.Radial, path.Segments[0].Kind);
        Assert.Equal(SingleArmPathSegmentKind.Transition, path.Segments[1].Kind);
        Assert.Equal(SingleArmPathSegmentKind.Inline, path.Segments[2].Kind);
        Assert.True(path.Segments[0].HasJointPose);
        Assert.False(path.Segments[1].HasJointPose);
        Assert.False(path.Segments[2].HasJointPose);

        AssertClose(new Vector2(500f, -160f), path.TargetLocal, 0.001f);
        AssertClose(new Vector2(320f, -160f), path.InlineStartLocal, 0.001f);
        AssertClose(new Vector2(171.429f, -54.857f), path.HomeLocal, 0.01f);
        Assert.InRange(Mathf.RadToDeg(path.Segments[0].AngleA), -17.75f, -17.74f);
        Assert.InRange(Mathf.RadToDeg(path.Segments[2].AngleB), -0.001f, 0.001f);
        Assert.InRange(path.Segments[0].Duration, 0.849f, 0.851f);
        Assert.InRange(path.Segments[1].Duration, 0.719f, 0.721f);
        Assert.InRange(path.Segments[2].Duration, 1.149f, 1.151f);
    }

    [Fact]
    public void ReferenceTimingScalesAllPathSegmentsWithOneSpeedRatio()
    {
        PlanarArmGeometry geometry = new(168f, 168f, new Vector2(262f, 0f), 0.5f);
        SingleArmReferenceTiming halfSpeed = new(0.85f, 0.72f, 1.15f, 1.65f, 90f, 45f);

        bool built = SingleArmDemo.TryBuildReferencePath(
            geometry,
            new Vector2(500f, -160f),
            180f,
            180f,
            halfSpeed,
            PlanarJointPose.Zero,
            PlanarJointLimits.Symmetric(Mathf.DegToRad(360f)),
            out SingleArmReferencePath path,
            out string error);

        Assert.True(built, error);
        Assert.InRange(path.Segments[0].Duration, 1.699f, 1.701f);
        Assert.InRange(path.Segments[1].Duration, 1.439f, 1.441f);
        Assert.InRange(path.Segments[2].Duration, 2.299f, 2.301f);
    }

    [Fact]
    public void ReferenceRadialPathRejectsLimitsThatCannotReachPlannedEndpoint()
    {
        PlanarArmGeometry geometry = new(168f, 168f, new Vector2(262f, 0f), 0.5f);

        bool built = SingleArmDemo.TryBuildReferencePath(
            geometry,
            new Vector2(500f, -160f),
            180f,
            180f,
            SingleArmReferenceTiming.Default,
            PlanarJointPose.Zero,
            PlanarJointLimits.Symmetric(Mathf.DegToRad(170f)),
            out _,
            out string error);

        Assert.False(built);
        Assert.Contains("joint limits", error, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void ReferencePathBuildsFromConfiguredNegativeFoldHome()
    {
        PlanarArmGeometry geometry = new(168f, 168f, new Vector2(262f, 0f), 0.5f);
        PlanarJointPose configuredHome = new(
            Mathf.DegToRad(80f),
            Mathf.DegToRad(-160f),
            Mathf.DegToRad(80f));

        bool built = SingleArmDemo.TryBuildReferencePath(
            geometry,
            new Vector2(500f, -160f),
            180f,
            180f,
            SingleArmReferenceTiming.Default,
            configuredHome,
            PlanarJointLimits.Symmetric(Mathf.DegToRad(360f)),
            out SingleArmReferencePath path,
            out string error);

        Assert.True(built, error);
        Assert.InRange(path.Segments[0].PoseB.Theta1, -Mathf.Tau, Mathf.Tau);
        Assert.InRange(path.Segments[0].PoseB.Theta2, -Mathf.Tau, Mathf.Tau);
        Assert.InRange(path.Segments[0].PoseB.Theta3, -Mathf.Tau, Mathf.Tau);
    }

    [Fact]
    public void ExperimentResourcesStayPhysicallyIsolatedAndCSharpOnly()
    {
        string root = RepoRoot();
        string experiment = Path.Combine(root, "PRRR_Arm", "Experiments", "SingleArmAdaptation");
        string scripts = Path.Combine(root, "Scripts", "Experiments", "SingleArmAdaptation");
        Assert.True(Directory.Exists(experiment));
        Assert.True(Directory.Exists(scripts));

        string allText = string.Join(
            "\n",
            Directory.EnumerateFiles(experiment, "*", SearchOption.AllDirectories)
                .Where(path => Path.GetExtension(path) is ".tscn" or ".tres" or ".svg")
                .Select(File.ReadAllText));
        Assert.DoesNotContain("res://Res/UIs", allText);
        Assert.DoesNotContain("res://Scripts/Demos", allText);
        Assert.DoesNotContain("res://PRRR_Arm/Procedural_transfer_Demo", allText);

        Assert.Empty(Directory.EnumerateFiles(experiment, "*.gd", SearchOption.AllDirectories));
        Assert.Empty(Directory.EnumerateFiles(scripts, "*.gd", SearchOption.AllDirectories));
        Assert.Equal(7, Directory.EnumerateFiles(scripts, "*.cs", SearchOption.TopDirectoryOnly).Count());

        string project = File.ReadAllText(Path.Combine(root, "project.godot"));
        Assert.Contains("run/main_scene=\"res://PRRR_Arm/BasicExploration/main_ui.tscn\"", project);
    }

    private static void AssertExact(
        PlanarArmGeometry geometry,
        Vector2 target,
        float toolAngle,
        PlanarJointPose reference,
        PlanarJointLimits limits)
    {
        PlanarIkResult result = PlanarArmKinematics.Solve(
            geometry,
            target,
            Vector2.Zero,
            toolAngle,
            reference,
            PlanarArmKinematics.PhysicalBendSign(reference.Theta2),
            limits,
            Vector2.Right);
        Assert.Equal(PlanarIkStatus.Exact, result.Status);
        Assert.InRange(result.PositionResidual, 0f, 0.001f);
    }

    private static void AssertClose(Vector2 expected, Vector2 actual, float tolerance) =>
        Assert.InRange(expected.DistanceTo(actual), 0f, tolerance);

    private static string RepoRoot()
    {
        DirectoryInfo? current = new(AppContext.BaseDirectory);
        while (current != null && !File.Exists(Path.Combine(current.FullName, "project.godot")))
            current = current.Parent;
        Assert.NotNull(current);
        return current!.FullName;
    }
}
