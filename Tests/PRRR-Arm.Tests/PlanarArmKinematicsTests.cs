using Godot;
using Xunit;

public sealed class PlanarArmKinematicsTests
{
    private static readonly PlanarArmGeometry DemoGeometry = RobotProfiles.StandardWaferGeometry();

    [Fact]
    public void Forward_UsesTwoMainLinksAndExplicitToolOffset()
    {
        PlanarJointPose pose = new(
            Mathf.DegToRad(80f),
            Mathf.DegToRad(-160f),
            Mathf.DegToRad(80f));

        Vector2 actual = PlanarArmKinematics.Forward(DemoGeometry, pose, Vector2.Zero);
        Vector2 expected =
            AngleVector(pose.Theta1) * 168f +
            AngleVector(pose.Theta1 + pose.Theta2) * 168f +
            PlanarArmKinematics.Rotate(new Vector2(262f, 0f), pose.ToolAngle);

        AssertVectorNear(expected, actual, 0.0001f);
    }

    [Fact]
    public void Solve_RoundTripsAnExactPose()
    {
        PlanarJointPose expectedPose = new(0.4f, -1.2f, 0.8f);
        Vector2 target = PlanarArmKinematics.Forward(DemoGeometry, expectedPose, Vector2.Zero);

        PlanarIkResult result = PlanarArmKinematics.Solve(
            DemoGeometry,
            target,
            Vector2.Zero,
            expectedPose.ToolAngle,
            expectedPose,
            preferredBendSign: -1,
            limits: PlanarJointLimits.Unbounded);

        Assert.Equal(PlanarIkStatus.Exact, result.Status);
        Assert.True(result.Success);
        Assert.InRange(result.PositionResidual, 0f, 0.001f);
        AssertVectorNear(target, PlanarArmKinematics.Forward(DemoGeometry, result.Pose, Vector2.Zero), 0.001f);
        Assert.InRange(Mathf.Abs(Wrap(result.Pose.ToolAngle - expectedPose.ToolAngle)), 0f, 0.0001f);
    }

    [Fact]
    public void Solve_ReportsProjectionAndEffectiveTarget()
    {
        Vector2 requested = new(700f, 80f);
        PlanarJointPose reference = new(0f, -1f, 1f);

        PlanarIkResult result = PlanarArmKinematics.Solve(
            DemoGeometry,
            requested,
            Vector2.Zero,
            toolAngle: 0f,
            reference,
            preferredBendSign: -1,
            limits: PlanarJointLimits.Unbounded);

        Assert.Equal(PlanarIkStatus.Projected, result.Status);
        Assert.True(result.Success);
        Assert.True(result.ProjectionResidual > 0f);
        AssertVectorNear(result.EffectiveTarget, PlanarArmKinematics.Forward(DemoGeometry, result.Pose, Vector2.Zero), 0.001f);
        Assert.True(result.EffectiveTarget.DistanceTo(requested) > 0f);
    }

    [Fact]
    public void Solve_FailsWhenEveryBranchViolatesJointLimits()
    {
        PlanarJointPose source = new(1.0f, -1.1f, 0.1f);
        Vector2 target = PlanarArmKinematics.Forward(DemoGeometry, source, Vector2.Zero);
        PlanarJointLimits narrowLimits = PlanarJointLimits.Symmetric(0.1f);

        PlanarIkResult result = PlanarArmKinematics.Solve(
            DemoGeometry,
            target,
            Vector2.Zero,
            source.ToolAngle,
            PlanarJointPose.Zero,
            preferredBendSign: -1,
            limits: narrowLimits);

        Assert.Equal(PlanarIkStatus.JointLimitViolation, result.Status);
        Assert.False(result.Success);
    }

    [Fact]
    public void Solve_SupportsDualForkLateralToolOffset()
    {
        PlanarArmGeometry geometry = new(168f, 168f, new Vector2(262f, 56f), 0.5f);
        PlanarJointPose source = new(0.7f, -1.4f, 0.7f);
        Vector2 target = PlanarArmKinematics.Forward(geometry, source, new Vector2(20f, -15f));

        PlanarIkResult result = PlanarArmKinematics.Solve(
            geometry,
            target,
            new Vector2(20f, -15f),
            source.ToolAngle,
            source,
            preferredBendSign: -1,
            limits: PlanarJointLimits.Unbounded);

        Assert.True(result.Success);
        Assert.InRange(result.PositionResidual, 0f, 0.001f);
    }

    [Fact]
    public void Solve_UsesFallbackDirectionForDegenerateInnerProjection()
    {
        PlanarArmGeometry geometry = new(168f, 120f, Vector2.Zero, 0.5f);

        PlanarIkResult result = PlanarArmKinematics.Solve(
            geometry,
            requestedTarget: Vector2.Zero,
            basePosition: Vector2.Zero,
            toolAngle: 0f,
            reference: PlanarJointPose.Zero,
            preferredBendSign: 1,
            limits: PlanarJointLimits.Unbounded,
            fallbackDirection: Vector2.Down);

        Assert.Equal(PlanarIkStatus.Projected, result.Status);
        Assert.Equal(PlanarIkProjectionReason.DegenerateDirection, result.ProjectionReason);
        Assert.True(result.EffectiveTarget.Y > 0f);
        Assert.InRange(result.PositionResidual, 0f, 0.001f);
    }

    [Theory]
    [InlineData(168f, 168f, 193f, 69f)]
    [InlineData(101f, 101f, 116f, 41f)]
    public void SceneGeometryValidation_MatchesDemoNodeAssembly(
        float link1, float link2, float toolRootX, float pickupX)
    {
        PlanarArmGeometry configured = new(link1, link2, new Vector2(toolRootX + pickupX, 0f), 0.5f);

        PlanarSceneGeometryValidation validation = PlanarArmKinematics.ValidateSceneGeometry(
            configured,
            new Vector2(link1, 0f),
            new Vector2(link2, 0f),
            new Vector2(toolRootX, 0f),
            new Vector2(pickupX, 0f));

        Assert.True(validation.IsValid, validation.ToString());
    }

    [Fact]
    public void SceneGeometryValidation_RejectsCodeSceneMismatch()
    {
        PlanarArmGeometry configured = new(168f, 168f, new Vector2(262f, 0f), 0.5f);

        PlanarSceneGeometryValidation validation = PlanarArmKinematics.ValidateSceneGeometry(
            configured,
            new Vector2(168f, 0f),
            new Vector2(168f, 0f),
            new Vector2(192f, 0f),
            Vector2.Zero);

        Assert.False(validation.IsValid);
        Assert.True(validation.ToolOffsetError > 60f);
    }

    [Fact]
    public void Geometry_RejectsReachEpsilonThatInvertsReachableAnnulus()
    {
        PlanarArmGeometry geometry = new(168f, 120f, Vector2.Zero, 121f);

        Assert.False(geometry.IsValid);
    }

    [Fact]
    public void Solve_RejectsFiniteComponentsWhoseLengthOverflows()
    {
        PlanarIkResult result = PlanarArmKinematics.Solve(
            DemoGeometry,
            new Vector2(float.MaxValue, float.MaxValue),
            Vector2.Zero,
            toolAngle: 0f,
            reference: PlanarJointPose.Zero,
            preferredBendSign: 1,
            limits: PlanarJointLimits.Unbounded);

        Assert.Equal(PlanarIkStatus.InvalidInput, result.Status);
        Assert.False(result.Success);
    }

    [Fact]
    public void RobotProfiles_MatchCurrentNode2DDemoAssemblies()
    {
        PlanarSceneGeometryValidation standard = PlanarArmKinematics.ValidateSceneGeometry(
            RobotProfiles.StandardWaferGeometry(),
            new Vector2(168f, 0f),
            new Vector2(168f, 0f),
            new Vector2(193f, 0f),
            new Vector2(69f, 0f));
        PlanarSceneGeometryValidation compact = PlanarArmKinematics.ValidateSceneGeometry(
            RobotProfiles.CompactWaferGeometry(),
            new Vector2(101f, 0f),
            new Vector2(101f, 0f),
            new Vector2(116f, 0f),
            new Vector2(41f, 0f));

        Assert.True(standard.IsValid, standard.ToString());
        Assert.True(compact.IsValid, compact.ToString());
    }

    [Fact]
    public void Solve_RandomExactPosesRoundTrip()
    {
        Random random = new(20260711);
        for (int i = 0; i < 250; i++)
        {
            PlanarJointPose source = new(
                NextAngle(random, -2.5f, 2.5f),
                NextAngle(random, -2.5f, -0.15f),
                NextAngle(random, -2.5f, 2.5f));
            Vector2 target = PlanarArmKinematics.Forward(DemoGeometry, source, Vector2.Zero);
            PlanarIkResult result = PlanarArmKinematics.Solve(
                DemoGeometry,
                target,
                Vector2.Zero,
                source.ToolAngle,
                source,
                preferredBendSign: PlanarArmKinematics.PhysicalBendSign(source.Theta2),
                limits: PlanarJointLimits.Unbounded);

            Assert.True(result.Success);
            Assert.InRange(result.PositionResidual, 0f, 0.002f);
        }
    }

    private static Vector2 AngleVector(float angle) => new(Mathf.Cos(angle), Mathf.Sin(angle));

    private static float NextAngle(Random random, float min, float max) =>
        min + (float)random.NextDouble() * (max - min);

    private static float Wrap(float angle)
    {
        while (angle <= -Mathf.Pi) angle += Mathf.Tau;
        while (angle > Mathf.Pi) angle -= Mathf.Tau;
        return angle;
    }

    private static void AssertVectorNear(Vector2 expected, Vector2 actual, float tolerance)
    {
        Assert.InRange(actual.DistanceTo(expected), 0f, tolerance);
    }
}
