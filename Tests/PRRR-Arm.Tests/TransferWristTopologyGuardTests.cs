using Godot;
using Xunit;

public sealed class TransferWristTopologyGuardTests
{
    private static readonly PlanarArmGeometry Geometry =
        new(101f, 101f, new Vector2(157f, 0f), 0.5f);
    private static readonly Vector2 Base = new(1000f, 300f);
    private static readonly Vector2 Direction = Vector2.Right;

    [Theory]
    [InlineData(174.60546f, TransferWristTopologyRegion.Front)]
    [InlineData(139.39454f, TransferWristTopologyRegion.Rear)]
    public void FullToolOffsetVectorClassifiesFrontAndRear(
        float tcpRadius,
        TransferWristTopologyRegion expectedRegion)
    {
        Assert.True(TransferWristTopologyGuard.TryEvaluate(
            Geometry,
            Base,
            Base + Direction * tcpRadius,
            Direction,
            0.5f,
            0.5f,
            out TransferWristTopologyMetrics metrics,
            out string error), error);

        Assert.Equal(expectedRegion, metrics.Region);
        Assert.InRange(metrics.WristDistance, 17.55f, 17.66f);
        Assert.Equal(
            expectedRegion == TransferWristTopologyRegion.Front ? 1 : -1,
            Mathf.Sign(metrics.SignedWristDistance));
    }

    [Fact]
    public void FrontToFrontPathRemainsValid()
    {
        foreach (float radius in new[] { 174.60546f, 190f, 220f, 250f })
        {
            Assert.True(TryRequire(
                radius,
                TransferActionZeroWristSide.Front,
                out string error), error);
        }
    }

    [Fact]
    public void RearToRearPathRemainsValid()
    {
        foreach (float radius in new[] { 139.39454f, 130f, 120f, 110f })
        {
            Assert.True(TryRequire(
                radius,
                TransferActionZeroWristSide.Rear,
                out string error), error);
        }
    }

    [Fact]
    public void FrontToRearAndRearToFrontAreRejected()
    {
        Assert.False(TryRequire(
            139.39454f,
            TransferActionZeroWristSide.Front,
            out string frontError));
        Assert.Contains("[WristTopologyViolation]", frontError);

        Assert.False(TryRequire(
            174.60546f,
            TransferActionZeroWristSide.Rear,
            out string rearError));
        Assert.Contains("[WristTopologyViolation]", rearError);
    }

    [Fact]
    public void InnerSingularityAndLateralBoundaryAreDistinct()
    {
        Assert.True(TransferWristTopologyGuard.TryEvaluate(
            Geometry,
            Base,
            Base + Direction * 157.25f,
            Direction,
            0.5f,
            0.1f,
            out TransferWristTopologyMetrics singular,
            out string singularEvaluationError), singularEvaluationError);
        Assert.Equal(TransferWristTopologyRegion.Singular, singular.Region);
        Assert.False(TransferWristTopologyGuard.TryRequireSide(
            singular,
            TransferActionZeroWristSide.Front,
            out string singularError));
        Assert.Contains("[WristSingularityGuard]", singularError);

        Vector2 lateralDirection = Vector2.Up;
        Vector2 lateralWrist = Base + Vector2.Right * 20f;
        Vector2 lateralTcp =
            lateralWrist +
            PlanarArmKinematics.Rotate(
                Geometry.ToolLocalOffset,
                lateralDirection.Angle());
        Assert.True(TransferWristTopologyGuard.TryEvaluate(
            Geometry,
            Base,
            lateralTcp,
            lateralDirection,
            0.5f,
            0.1f,
            out TransferWristTopologyMetrics lateral,
            out string lateralEvaluationError), lateralEvaluationError);
        Assert.Equal(TransferWristTopologyRegion.Lateral, lateral.Region);
        Assert.False(TransferWristTopologyGuard.TryRequireSide(
            lateral,
            TransferActionZeroWristSide.Front,
            out string lateralError));
        Assert.Contains("lateral", lateralError);
        Assert.DoesNotContain("[WristSingularityGuard]", lateralError);
    }

    [Fact]
    public void NonFiniteInputIsRejected()
    {
        Assert.False(TransferWristTopologyGuard.TryEvaluate(
            Geometry,
            Base,
            new Vector2(float.NaN, 0f),
            Direction,
            0.5f,
            0.5f,
            out _,
            out string error));
        Assert.Contains("[WristTopologyViolation]", error);
    }

    [Fact]
    public void ProductionArm2RadialPathUsesExplicitJointSamplesAcrossTheFold()
    {
        string controller = File.ReadAllText(RepoPath(
            "Scripts/Demos/Transfer/Mask/TransferMaskDemoController.cs"));
        string runtime = MethodBlock(
            controller,
            "private bool ApplyArm2StationPathSample(",
            "private bool ApplyArm1JointPose(");
        string preparation = MethodBlock(
            controller,
            "private bool ValidateArm2StationMotionSamples(",
            "private bool TryBuildArm1CanonicalActionZeroPose(");

        Assert.Contains("sample.HasJointPose", runtime);
        Assert.DoesNotContain("TrySolvePose(", runtime);
        Assert.True(
            runtime.IndexOf(
                "TryValidateArm2PoseEnvelope(",
                StringComparison.Ordinal) <
            runtime.IndexOf("ApplyJoints(", StringComparison.Ordinal));
        Assert.Contains("PlanarArmKinematics.Forward(", runtime);
        Assert.Contains("TransferWristTopologyGuard.TryEvaluate(", preparation);
        Assert.DoesNotContain("TransferWristTopologyGuard.TryRequireSide(", preparation);
        Assert.True(
            preparation.IndexOf(
                "TransferWristTopologyGuard.TryEvaluate(",
                StringComparison.Ordinal) <
            preparation.IndexOf("TryValidateArm2PoseEnvelope(", StringComparison.Ordinal));
        Assert.Contains("sawRear", preparation);
        Assert.Contains("sawFront", preparation);
        Assert.Contains("topologyCrossings != 1", preparation);
        Assert.Contains("fully folded pose exactly once", preparation);

        string homeTransfer = MethodBlock(
            controller,
            "private void TickArm2ActionZeroTransfer(",
            "private void TickArm1HomeTransfer(");
        Assert.DoesNotContain("TrySolvePose(", homeTransfer);
        Assert.Contains("plan.SampleJoints(Ease(rawT))", homeTransfer);
        Assert.Contains("ApplyJoints(", homeTransfer);
    }

    private static bool TryRequire(
        float tcpRadius,
        TransferActionZeroWristSide expectedSide,
        out string error)
    {
        if (!TransferWristTopologyGuard.TryEvaluate(
                Geometry,
                Base,
                Base + Direction * tcpRadius,
                Direction,
                0.5f,
                0.5f,
                out TransferWristTopologyMetrics metrics,
                out error))
        {
            return false;
        }

        return TransferWristTopologyGuard.TryRequireSide(
            metrics,
            expectedSide,
            out error);
    }

    private static string MethodBlock(
        string source,
        string startText,
        string nextText)
    {
        int start = source.IndexOf(startText, StringComparison.Ordinal);
        Assert.True(start >= 0, $"Missing method start: {startText}");
        int end = source.IndexOf(
            nextText,
            start + startText.Length,
            StringComparison.Ordinal);
        Assert.True(end > start, $"Missing method boundary: {nextText}");
        return source[start..end];
    }

    private static string RepoPath(string relativePath)
    {
        DirectoryInfo? current = new(AppContext.BaseDirectory);
        while (current != null &&
               !File.Exists(Path.Combine(current.FullName, "project.godot")))
        {
            current = current.Parent;
        }

        Assert.NotNull(current);
        return Path.Combine(
            current!.FullName,
            relativePath.Replace('/', Path.DirectorySeparatorChar));
    }
}
