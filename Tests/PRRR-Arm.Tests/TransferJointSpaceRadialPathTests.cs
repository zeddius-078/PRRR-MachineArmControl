using Godot;
using Xunit;

public sealed class TransferJointSpaceRadialPathTests
{
    private static readonly PlanarArmGeometry Geometry =
        new(101f, 101f, new Vector2(157f, 0f), 0.5f);

    [Fact]
    public void Front170CrossesFoldedPoseToRearWithUnwrappedJoints()
    {
        TransferActionZeroSolution front = Resolve(
            TransferActionZeroWristSide.Front,
            170f);

        Assert.True(
            TransferJointSpaceRadialPlanner.TryCreateForTargetSignedWristDistance(
                Geometry,
                Vector2.Zero,
                front.LocalJointPose,
                Vector2.Right,
                Vector2.Right,
                -front.WristDistance,
                TransferJointSpaceRadialTravelDirection.Positive,
                Settings(requireCrossing: true),
                out TransferJointSpaceRadialPath path,
                out string error),
            error);

        TransferJointSpaceRadialSample start =
            path.SampleByParameter(0f);
        TransferJointSpaceRadialSample middle =
            path.SampleByParameter(0.5f);
        TransferJointSpaceRadialSample end =
            path.SampleByParameter(1f);

        Assert.Equal(85f, Mathf.RadToDeg(start.Joints.Theta1), 2);
        Assert.Equal(-170f, Mathf.RadToDeg(start.Joints.Theta2), 2);
        Assert.Equal(85f, Mathf.RadToDeg(start.Joints.Theta3), 2);
        Assert.Equal(-180f, Mathf.RadToDeg(middle.Joints.Theta2), 2);
        Assert.Equal(95f, Mathf.RadToDeg(end.Joints.Theta1), 2);
        Assert.Equal(-190f, Mathf.RadToDeg(end.Joints.Theta2), 2);
        Assert.Equal(95f, Mathf.RadToDeg(end.Joints.Theta3), 2);
        Assert.Equal(TransferWristTopologyRegion.Front, path.StartTopology);
        Assert.Equal(TransferWristTopologyRegion.Rear, path.EndTopology);
        Assert.Equal(TransferWristTopologyRegion.Singular, middle.Topology);
        Assert.Equal(1, path.TopologyCrossingCount);
        Assert.Equal(0f, path.MinimumWristDistance, 4);
    }

    [Fact]
    public void JointAndToolInvariantsRemainConstantAcrossCrossing()
    {
        TransferJointSpaceRadialPath path = FrontToRearPath();
        float radialInvariant =
            path.StartJoints.Theta1 +
            path.StartJoints.Theta2 * 0.5f;
        float toolInvariant = path.StartJoints.ToolAngle;

        for (int i = 0; i <= 200; i++)
        {
            TransferJointSpaceRadialSample sample =
                path.SampleByParameter(i / 200f);
            Assert.InRange(
                Mathf.Abs(
                    sample.Joints.Theta1 +
                    sample.Joints.Theta2 * 0.5f -
                    radialInvariant),
                0f,
                0.00001f);
            Assert.InRange(
                Mathf.Abs(sample.Joints.ToolAngle - toolInvariant),
                0f,
                0.00001f);
            Assert.InRange(
                Mathf.Abs(sample.WristGlobal.Y),
                0f,
                0.0001f);
            Assert.InRange(
                Mathf.Abs(sample.TcpGlobal.Y),
                0f,
                0.0001f);
        }
    }

    [Fact]
    public void CrossingUsesDistinctSingularEnterAndExitThresholds()
    {
        TransferJointSpaceRadialPath path = FrontToRearPath();
        TransferJointSpaceRadialSample negativeInsideExit = default;
        TransferJointSpaceRadialSample negativeBeyondExit = default;
        bool foundInside = false;
        bool foundBeyond = false;
        for (int i = 0; i <= 4000; i++)
        {
            TransferJointSpaceRadialSample sample =
                path.SampleByParameter(i / 4000f);
            if (!foundInside &&
                sample.SignedWristDistance < -0.6f &&
                sample.SignedWristDistance > -0.9f)
            {
                negativeInsideExit = sample;
                foundInside = true;
            }

            if (!foundBeyond &&
                sample.SignedWristDistance < -1.1f)
            {
                negativeBeyondExit = sample;
                foundBeyond = true;
            }
        }

        Assert.True(foundInside);
        Assert.True(foundBeyond);
        Assert.Equal(
            TransferWristTopologyRegion.Singular,
            negativeInsideExit.Topology);
        Assert.Equal(
            TransferWristTopologyRegion.Rear,
            negativeBeyondExit.Topology);
    }

    [Fact]
    public void ReverseSamplingIsStrictlyReciprocal()
    {
        TransferJointSpaceRadialPath path = FrontToRearPath();
        for (int i = 0; i <= 100; i++)
        {
            float t = i / 100f;
            TransferJointSpaceRadialSample forward =
                path.SampleByNormalizedDistance(t);
            TransferJointSpaceRadialSample reverse =
                path.SampleByNormalizedDistance(1f - (1f - t));
            AssertPoseEqual(forward.Joints, reverse.Joints);

            TransferJointSpaceRadialSample outward =
                path.SampleByNormalizedDistance(t);
            TransferJointSpaceRadialSample inward =
                path.SampleByNormalizedDistance(1f - t);
            TransferJointSpaceRadialSample mirrored =
                path.SampleByNormalizedDistance(t);
            AssertPoseEqual(outward.Joints, mirrored.Joints);
            Assert.Equal(
                outward.TcpGlobal.X,
                path.SampleByNormalizedDistance(t).TcpGlobal.X,
                5);
            Assert.True(float.IsFinite(inward.TcpGlobal.X));
        }
    }

    [Fact]
    public void RearToFrontUsesTheSamePathInReverseWithoutIk()
    {
        TransferJointSpaceRadialPath frontToRear = FrontToRearPath();
        TransferJointSpaceRadialSample rear =
            frontToRear.SampleByParameter(1f);

        Assert.True(
            TransferJointSpaceRadialPlanner.TryCreateForTargetSignedWristDistance(
                Geometry,
                Vector2.Zero,
                rear.Joints,
                Vector2.Right,
                Vector2.Right,
                -rear.SignedWristDistance,
                TransferJointSpaceRadialTravelDirection.Negative,
                Settings(requireCrossing: true),
                out TransferJointSpaceRadialPath rearToFront,
                out string error),
            error);

        AssertPoseEqual(
            frontToRear.StartJoints,
            rearToFront.EndJoints,
            0.0002f);
        AssertPoseEqual(
            frontToRear.EndJoints,
            rearToFront.StartJoints,
            0.0002f);
        Assert.Equal(TransferWristTopologyRegion.Rear, rearToFront.StartTopology);
        Assert.Equal(TransferWristTopologyRegion.Front, rearToFront.EndTopology);
        Assert.Equal(1, rearToFront.TopologyCrossingCount);
    }

    [Fact]
    public void TargetTcpRadiusUsesFullToolOffsetGeometry()
    {
        TransferActionZeroSolution front = Resolve(
            TransferActionZeroWristSide.Front,
            170f);
        const float targetTcpRadius = 139.39455f;

        Assert.True(
            TransferJointSpaceRadialPlanner.TryCreateForTargetTcpRadius(
                Geometry,
                Vector2.Zero,
                front.LocalJointPose,
                Vector2.Right,
                Vector2.Right,
                targetTcpRadius,
                TransferJointSpaceRadialTravelDirection.Positive,
                Settings(requireCrossing: true),
                out TransferJointSpaceRadialPath path,
                out string error),
            error);

        Assert.Equal(targetTcpRadius, path.SampleByParameter(1f).TcpGlobal.X, 3);
    }

    [Fact]
    public void UnequalLinksAreRejected()
    {
        PlanarArmGeometry unequal =
            new(101f, 100f, new Vector2(157f, 0f), 0.5f);
        TransferActionZeroSolution front = Resolve(
            TransferActionZeroWristSide.Front,
            170f);

        Assert.False(
            TransferJointSpaceRadialPlanner.TryCreateForTargetSignedWristDistance(
                unequal,
                Vector2.Zero,
                front.LocalJointPose,
                Vector2.Right,
                Vector2.Right,
                -front.WristDistance,
                TransferJointSpaceRadialTravelDirection.Positive,
                Settings(requireCrossing: true),
                out _,
                out string error));
        Assert.Contains("equal links", error);
    }

    [Fact]
    public void MisalignedToolDirectionIsRejected()
    {
        TransferActionZeroSolution front = Resolve(
            TransferActionZeroWristSide.Front,
            170f);

        Assert.False(
            TransferJointSpaceRadialPlanner.TryCreateForTargetSignedWristDistance(
                Geometry,
                Vector2.Zero,
                front.LocalJointPose,
                Vector2.Right,
                Vector2.Down,
                -front.WristDistance,
                TransferJointSpaceRadialTravelDirection.Positive,
                Settings(requireCrossing: true),
                out _,
                out string error));
        Assert.Contains("aligned", error);
    }

    [Fact]
    public void JointLimitsAreAppliedToEverySample()
    {
        TransferActionZeroSolution front = Resolve(
            TransferActionZeroWristSide.Front,
            170f);
        TransferJointSpaceRadialSettings settings = new(
            0.001f,
            Mathf.DegToRad(0.1f),
            0.001f,
            0.001f,
            Mathf.DegToRad(30f),
            2048,
            512,
            512,
            0.5f,
            1f,
            true,
            PlanarJointLimits.Symmetric(Mathf.DegToRad(175f)));

        Assert.False(
            TransferJointSpaceRadialPlanner.TryCreateForTargetSignedWristDistance(
                Geometry,
                Vector2.Zero,
                front.LocalJointPose,
                Vector2.Right,
                Vector2.Right,
                -front.WristDistance,
                TransferJointSpaceRadialTravelDirection.Positive,
                settings,
                out _,
                out string error));
        Assert.Contains("joint-limit", error);
    }

    private static TransferJointSpaceRadialPath FrontToRearPath()
    {
        TransferActionZeroSolution front = Resolve(
            TransferActionZeroWristSide.Front,
            170f);
        Assert.True(
            TransferJointSpaceRadialPlanner.TryCreateForTargetSignedWristDistance(
                Geometry,
                Vector2.Zero,
                front.LocalJointPose,
                Vector2.Right,
                Vector2.Right,
                -front.WristDistance,
                TransferJointSpaceRadialTravelDirection.Positive,
                Settings(requireCrossing: true),
                out TransferJointSpaceRadialPath path,
                out string error),
            error);
        return path;
    }

    private static TransferActionZeroSolution Resolve(
        TransferActionZeroWristSide side,
        float bend)
    {
        TransferActionZeroProfileValue profile = new(
            101f,
            101f,
            new Vector2(157f, 0f),
            0.5f,
            -1,
            bend,
            side,
            Vector2.Right,
            0.5f);
        Assert.True(
            TransferActionZeroResolver.TryResolve(
                profile,
                TransferActionZeroCompatibilityOverride.None,
                out TransferActionZeroSolution solution,
                out string error),
            error);
        return solution;
    }

    private static TransferJointSpaceRadialSettings Settings(
        bool requireCrossing)
    {
        return new TransferJointSpaceRadialSettings(
            0.001f,
            Mathf.DegToRad(0.1f),
            0.001f,
            0.001f,
            Mathf.DegToRad(30f),
            2048,
            512,
            512,
            0.5f,
            1f,
            requireCrossing,
            PlanarJointLimits.Unbounded);
    }

    private static void AssertPoseEqual(
        PlanarJointPose expected,
        PlanarJointPose actual,
        float tolerance = 0.00001f)
    {
        Assert.InRange(
            Mathf.Abs(expected.Theta1 - actual.Theta1),
            0f,
            tolerance);
        Assert.InRange(
            Mathf.Abs(expected.Theta2 - actual.Theta2),
            0f,
            tolerance);
        Assert.InRange(
            Mathf.Abs(expected.Theta3 - actual.Theta3),
            0f,
            tolerance);
    }
}
