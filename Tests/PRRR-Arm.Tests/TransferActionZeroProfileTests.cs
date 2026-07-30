using Godot;
using Xunit;

public sealed class TransferActionZeroProfileTests
{
    [Theory]
    [InlineData(150f, 52.28145f, 104.71855f, 209.28145f)]
    [InlineData(170f, 17.60546f, 139.39454f, 174.60546f)]
    public void EqualLinkAnalyticValuesMatchApprovedTable(
        float bendDegrees,
        float expectedWristDistance,
        float expectedRearRadius,
        float expectedFrontRadius)
    {
        TransferActionZeroProfileValue rear = CreateProfile(
            bendDegrees,
            TransferActionZeroWristSide.Rear);
        TransferActionZeroProfileValue front = CreateProfile(
            bendDegrees,
            TransferActionZeroWristSide.Front);

        Assert.True(TransferActionZeroResolver.TryResolve(
            rear,
            TransferActionZeroCompatibilityOverride.None,
            out TransferActionZeroSolution rearSolution,
            out string rearError), rearError);
        Assert.True(TransferActionZeroResolver.TryResolve(
            front,
            TransferActionZeroCompatibilityOverride.None,
            out TransferActionZeroSolution frontSolution,
            out string frontError), frontError);

        Assert.InRange(
            rearSolution.WristDistance,
            expectedWristDistance - 0.05f,
            expectedWristDistance + 0.05f);
        Assert.InRange(
            rearSolution.TcpRadius,
            expectedRearRadius - 0.05f,
            expectedRearRadius + 0.05f);
        Assert.InRange(
            frontSolution.TcpRadius,
            expectedFrontRadius - 0.05f,
            expectedFrontRadius + 0.05f);
        Assert.Equal(-1, rearSolution.WristSideSign);
        Assert.Equal(1, frontSolution.WristSideSign);
        Assert.InRange(
            rearSolution.SignedWristDistance,
            -expectedWristDistance - 0.05f,
            -expectedWristDistance + 0.05f);
        Assert.InRange(
            frontSolution.SignedWristDistance,
            expectedWristDistance - 0.05f,
            expectedWristDistance + 0.05f);
    }

    [Fact]
    public void BendSignChangesJointBranchWithoutChangingWristTopology()
    {
        TransferActionZeroProfileValue negative = CreateProfile(
            150f,
            TransferActionZeroWristSide.Rear);
        TransferActionZeroProfileValue positive = CreateProfile(
            150f,
            TransferActionZeroWristSide.Rear);
        positive = positive with { BendSign = 1 };

        Assert.True(TransferActionZeroResolver.TryResolve(
            negative,
            TransferActionZeroCompatibilityOverride.None,
            out TransferActionZeroSolution negativeSolution,
            out string negativeError), negativeError);
        Assert.True(TransferActionZeroResolver.TryResolve(
            positive,
            TransferActionZeroCompatibilityOverride.None,
            out TransferActionZeroSolution positiveSolution,
            out string positiveError), positiveError);

        Assert.Equal(-1, PlanarArmKinematics.PhysicalBendSign(
            negativeSolution.LocalJointPose.Theta2));
        Assert.Equal(1, PlanarArmKinematics.PhysicalBendSign(
            positiveSolution.LocalJointPose.Theta2));
        Assert.True(negativeSolution.LocalWrist.IsEqualApprox(
            positiveSolution.LocalWrist));
        Assert.True(negativeSolution.LocalTcp.IsEqualApprox(
            positiveSolution.LocalTcp));
        Assert.Equal(
            TransferActionZeroWristSide.Rear,
            positiveSolution.WristSide);
    }

    [Fact]
    public void TargetBendChangesDistanceWithoutChangingWristSide()
    {
        TransferActionZeroProfileValue profile = CreateProfile(
            150f,
            TransferActionZeroWristSide.Front);
        Assert.True(TransferActionZeroResolver.TryResolve(
            profile,
            TransferActionZeroCompatibilityOverride.None,
            out TransferActionZeroSolution bend150,
            out string firstError), firstError);

        profile = profile with { TargetBendDegrees = 170f };
        Assert.True(TransferActionZeroResolver.TryResolve(
            profile,
            TransferActionZeroCompatibilityOverride.None,
            out TransferActionZeroSolution bend170,
            out string secondError), secondError);

        Assert.Equal(
            TransferActionZeroWristSide.Front,
            bend150.WristSide);
        Assert.Equal(
            TransferActionZeroWristSide.Front,
            bend170.WristSide);
        Assert.True(bend170.WristDistance < bend150.WristDistance);
        Assert.True(bend170.TcpRadius < bend150.TcpRadius);
    }

    [Fact]
    public void WristSideChangesTcpTopologyWithoutChangingBendBranch()
    {
        TransferActionZeroProfileValue profile = CreateProfile(
            170f,
            TransferActionZeroWristSide.Rear);
        Assert.True(TransferActionZeroResolver.TryResolve(
            profile,
            TransferActionZeroCompatibilityOverride.None,
            out TransferActionZeroSolution rear,
            out string rearError), rearError);

        profile = profile with
        {
            DefaultWristSide = TransferActionZeroWristSide.Front
        };
        Assert.True(TransferActionZeroResolver.TryResolve(
            profile,
            TransferActionZeroCompatibilityOverride.None,
            out TransferActionZeroSolution front,
            out string frontError), frontError);

        Assert.Equal(rear.BendSign, front.BendSign);
        Assert.True(rear.LocalWrist.X < 0f);
        Assert.True(front.LocalWrist.X > 0f);
        Assert.NotEqual(rear.TcpRadius, front.TcpRadius);
    }

    [Fact]
    public void SameLocalSolutionMapsToDifferentWorldBases()
    {
        TransferActionZeroProfileValue profile = CreateProfile(
            150f,
            TransferActionZeroWristSide.Rear);
        Assert.True(TransferActionZeroResolver.TryResolve(
            profile,
            TransferActionZeroCompatibilityOverride.None,
            out TransferActionZeroSolution solution,
            out string error), error);

        Transform2D arm1Base = new(0f, new Vector2(983f, 724f));
        Transform2D arm2Base = new(0f, new Vector2(1000f, 293f));
        Vector2 arm1Tcp = arm1Base * solution.LocalTcp;
        Vector2 arm2Tcp = arm2Base * solution.LocalTcp;
        Vector2 arm1Wrist = arm1Base * solution.LocalWrist;
        Vector2 arm2Wrist = arm2Base * solution.LocalWrist;

        Assert.True(solution.LocalJointPose.Theta2 < 0f);
        Assert.False(arm1Tcp.IsEqualApprox(arm2Tcp));
        Assert.False(arm1Wrist.IsEqualApprox(arm2Wrist));
        Assert.True((arm1Tcp - arm2Tcp).IsEqualApprox(
            arm1Base.Origin - arm2Base.Origin));
    }

    [Fact]
    public void CompatibilityOverrideChangesOnlyApprovedSemantics()
    {
        TransferActionZeroProfileValue profile = CreateProfile(
            150f,
            TransferActionZeroWristSide.Rear);
        TransferActionZeroCompatibilityOverride compatibility = new(
            true,
            170f,
            true,
            TransferActionZeroWristSide.Front);

        Assert.True(TransferActionZeroResolver.TryResolve(
            profile,
            compatibility,
            out TransferActionZeroSolution solution,
            out string error), error);

        Assert.Equal(101f, solution.Geometry.Link1Length);
        Assert.Equal(101f, solution.Geometry.Link2Length);
        Assert.True(solution.Geometry.ToolLocalOffset.IsEqualApprox(
            new Vector2(157f, 0f)));
        Assert.Equal(-1, solution.BendSign);
        Assert.Equal(170f, Mathf.RadToDeg(solution.TargetBendRadians), 3);
        Assert.Equal(TransferActionZeroWristSide.Front, solution.WristSide);
        Assert.InRange(solution.TcpRadius, 174.60f, 174.61f);
    }

    [Fact]
    public void InvalidAndInnerSingularProfilesFailClosed()
    {
        TransferActionZeroProfileValue invalidDirection = CreateProfile(
            150f,
            TransferActionZeroWristSide.Rear);
        invalidDirection = invalidDirection with
        {
            LocalToolDirection = Vector2.Zero
        };
        Assert.False(TransferActionZeroResolver.TryResolve(
            invalidDirection,
            TransferActionZeroCompatibilityOverride.None,
            out _,
            out string directionError));
        Assert.Contains("invalid source parameters", directionError);

        TransferActionZeroProfileValue singular = CreateProfile(
            179.9f,
            TransferActionZeroWristSide.Front);
        singular = singular with { WristSingularityMargin = 1f };
        Assert.False(TransferActionZeroResolver.TryResolve(
            singular,
            TransferActionZeroCompatibilityOverride.None,
            out _,
            out string singularError));
        Assert.Contains("singularity margin", singularError);
    }

    private static TransferActionZeroProfileValue CreateProfile(
        float targetBendDegrees,
        TransferActionZeroWristSide wristSide)
    {
        return new TransferActionZeroProfileValue(
            101f,
            101f,
            new Vector2(157f, 0f),
            0.5f,
            -1,
            targetBendDegrees,
            wristSide,
            Vector2.Right,
            0.5f);
    }
}
