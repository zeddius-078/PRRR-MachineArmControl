using Godot;
using Xunit;

public sealed class TransferArm2FoldedHomeMotionTests
{
    private static readonly PlanarArmGeometry Geometry =
        new(101f, 101f, new Vector2(157f, 0f), 0.5f);

    [Fact]
    public void CompositeCrossesFoldedPoseThenRotatesRearThenReturnsFront()
    {
        TransferArm2FoldedHomeMotion motion = CreateMotion(
            Mathf.DegToRad(-90f),
            Mathf.DegToRad(-30f));

        TransferArm2FoldedHomeSample start =
            motion.SampleAtElapsed(0f);
        TransferArm2FoldedHomeSample sourceRear =
            motion.SampleAtElapsed(motion.SourceFoldProfile.Duration);
        TransferArm2FoldedHomeSample targetRear =
            motion.SampleAtElapsed(
                motion.SourceFoldProfile.Duration +
                motion.RotationProfile.Duration);
        TransferArm2FoldedHomeSample end =
            motion.SampleAtElapsed(motion.Duration);

        Assert.Equal(TransferWristTopologyRegion.Front, start.Topology);
        Assert.Equal(TransferWristTopologyRegion.Rear, sourceRear.Topology);
        Assert.Equal(TransferWristTopologyRegion.Rear, targetRear.Topology);
        Assert.Equal(TransferWristTopologyRegion.Front, end.Topology);
        Assert.Equal(1, motion.SourceFoldThrough.TopologyCrossingCount);
        Assert.Equal(1, motion.TargetFrontToRearPath.TopologyCrossingCount);
        AssertPoseEqual(motion.SourceRearJoints, sourceRear.Joints);
        AssertPoseEqual(motion.TargetRearJoints, targetRear.Joints);
        AssertPoseEqual(motion.TargetFrontJoints, end.Joints);
    }

    [Fact]
    public void RearRotationChangesOnlyJoint2()
    {
        TransferArm2FoldedHomeMotion motion = CreateMotion(
            Mathf.DegToRad(-90f),
            Mathf.DegToRad(30f));
        float rotationStart = motion.SourceFoldProfile.Duration;

        TransferArm2FoldedHomeSample start =
            motion.SampleAtElapsed(rotationStart);
        TransferArm2FoldedHomeSample middle =
            motion.SampleAtElapsed(
                rotationStart + motion.RotationProfile.Duration * 0.5f);
        TransferArm2FoldedHomeSample end =
            motion.SampleAtElapsed(
                rotationStart + motion.RotationProfile.Duration);

        Assert.Equal(start.Joints.Theta2, middle.Joints.Theta2, 5);
        Assert.Equal(start.Joints.Theta3, middle.Joints.Theta3, 5);
        Assert.Equal(start.Joints.Theta2, end.Joints.Theta2, 5);
        Assert.Equal(start.Joints.Theta3, end.Joints.Theta3, 5);
        Assert.Equal(
            motion.RotationAngleDelta,
            end.Joints.Theta1 - start.Joints.Theta1,
            5);
    }

    [Fact]
    public void SegmentBoundariesArePositionAndJointContinuous()
    {
        TransferArm2FoldedHomeMotion motion = CreateMotion(
            Mathf.DegToRad(20f),
            Mathf.DegToRad(140f));
        const float epsilon = 0.00001f;

        float sourceBoundary = motion.SourceFoldProfile.Duration;
        float targetBoundary =
            sourceBoundary + motion.RotationProfile.Duration;
        AssertSampleNear(
            motion.SampleAtElapsed(sourceBoundary - epsilon),
            motion.SampleAtElapsed(sourceBoundary + epsilon),
            0.001f);
        AssertSampleNear(
            motion.SampleAtElapsed(targetBoundary - epsilon),
            motion.SampleAtElapsed(targetBoundary + epsilon),
            0.001f);
    }

    [Fact]
    public void ReverseRouteProducesReciprocalEndpointPoses()
    {
        float source = Mathf.DegToRad(-110f);
        float target = Mathf.DegToRad(70f);
        TransferArm2FoldedHomeMotion forward =
            CreateMotion(source, target);
        TransferArm2FoldedHomeMotion reverse =
            CreateMotion(target, source);

        AssertPoseEqual(
            forward.SampleAtElapsed(0f).Joints,
            reverse.SampleAtElapsed(reverse.Duration).Joints,
            0.0002f);
        AssertPoseEqual(
            forward.SampleAtElapsed(forward.Duration).Joints,
            reverse.SampleAtElapsed(0f).Joints,
            0.0002f);
    }

    [Theory]
    [InlineData(60)]
    [InlineData(240)]
    public void FrameSamplingHasNoWrapOrCompensationJump(int framesPerSecond)
    {
        TransferArm2FoldedHomeMotion motion = CreateMotion(
            Mathf.DegToRad(-120f),
            Mathf.DegToRad(120f));
        float delta = 1f / framesPerSecond;
        TransferArm2FoldedHomeSample previous =
            motion.SampleAtElapsed(0f);

        for (float elapsed = delta;
             elapsed <= motion.Duration + delta;
             elapsed += delta)
        {
            TransferArm2FoldedHomeSample current =
                motion.SampleAtElapsed(elapsed);
            Assert.InRange(
                Mathf.Abs(current.Joints.Theta1 - previous.Joints.Theta1),
                0f,
                Mathf.DegToRad(2f));
            Assert.InRange(
                Mathf.Abs(current.Joints.Theta2 - previous.Joints.Theta2),
                0f,
                Mathf.DegToRad(2f));
            Assert.InRange(
                Mathf.Abs(current.Joints.Theta3 - previous.Joints.Theta3),
                0f,
                Mathf.DegToRad(2f));
            previous = current;
        }
    }

    [Fact]
    public void RearActionZeroInputIsRejected()
    {
        TransferActionZeroSolution rear = Resolve(
            TransferActionZeroWristSide.Rear,
            170f);

        Assert.False(
            TransferArm2FoldedHomeMotion.TryCreate(
                rear,
                Vector2.Zero,
                0f,
                Mathf.Pi * 0.5f,
                Mathf.DegToRad(90f),
                0.08f,
                Settings(),
                out _,
                out string error));
        Assert.Contains("not Front", error);
    }

    private static TransferArm2FoldedHomeMotion CreateMotion(
        float sourceAngle,
        float targetAngle)
    {
        TransferActionZeroSolution front = Resolve(
            TransferActionZeroWristSide.Front,
            170f);
        Assert.True(
            TransferArm2FoldedHomeMotion.TryCreate(
                front,
                Vector2.Zero,
                sourceAngle,
                targetAngle,
                Mathf.DegToRad(90f),
                0.08f,
                Settings(),
                out TransferArm2FoldedHomeMotion motion,
                out string error),
            error);
        return motion;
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

    private static TransferJointSpaceRadialSettings Settings()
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
            true,
            PlanarJointLimits.Unbounded);
    }

    private static void AssertSampleNear(
        TransferArm2FoldedHomeSample expected,
        TransferArm2FoldedHomeSample actual,
        float tolerance)
    {
        AssertPoseEqual(expected.Joints, actual.Joints, tolerance);
        Assert.InRange(
            expected.TcpGlobal.DistanceTo(actual.TcpGlobal),
            0f,
            tolerance);
        Assert.InRange(
            expected.WristGlobal.DistanceTo(actual.WristGlobal),
            0f,
            tolerance);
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
