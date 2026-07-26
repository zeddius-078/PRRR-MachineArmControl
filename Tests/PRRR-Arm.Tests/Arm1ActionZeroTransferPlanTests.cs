using Godot;
using Xunit;

public sealed class Arm1ActionZeroTransferPlanTests
{
    private static readonly PlanarJointPose Canonical = new(
        Mathf.DegToRad(-92.5f),
        Mathf.DegToRad(-175f),
        Mathf.DegToRad(-92.5f));

    [Fact]
    public void ConstrainedPlanKeepsJoint3AndJoint4Fixed()
    {
        PlanarJointPose source = new(
            Mathf.DegToRad(70f),
            Canonical.Theta2,
            Canonical.Theta3);
        PlanarJointPose target = new(
            Mathf.DegToRad(12f),
            Canonical.Theta2,
            Canonical.Theta3);

        Assert.True(TransferArm1ActionZeroPlan.TryCreate(
            new Vector2(1088f, 724f),
            new Vector2(983f, 724f),
            source,
            target,
            Canonical,
            Mathf.DegToRad(0.1f),
            105f,
            1.6f,
            Mathf.DegToRad(90f),
            out TransferArm1ActionZeroPlan plan,
            out string error), error);

        for (int i = 0; i <= 100; i++)
        {
            PlanarJointPose sample = plan.SampleJoints(i / 100f);
            Assert.InRange(
                Mathf.Abs(Mathf.AngleDifference(plan.FixedJ3, sample.Theta2)),
                0f,
                Mathf.DegToRad(0.001f));
            Assert.InRange(
                Mathf.Abs(Mathf.AngleDifference(plan.FixedJ4, sample.Theta3)),
                0f,
                Mathf.DegToRad(0.001f));
        }
    }

    [Fact]
    public void TargetJoint2UsesShortestEquivalentAngle()
    {
        PlanarJointPose source = new(
            Mathf.DegToRad(170f),
            Canonical.Theta2,
            Canonical.Theta3);
        PlanarJointPose target = new(
            Mathf.DegToRad(-170f),
            Canonical.Theta2,
            Canonical.Theta3);

        Assert.True(TransferArm1ActionZeroPlan.TryCreate(
            Vector2.Zero,
            Vector2.Zero,
            source,
            target,
            Canonical,
            Mathf.DegToRad(0.1f),
            105f,
            1.6f,
            Mathf.DegToRad(90f),
            out TransferArm1ActionZeroPlan plan,
            out string error), error);

        Assert.Equal(20f, Mathf.RadToDeg(plan.TargetJ2 - plan.SourceJ2), 3);
        Assert.Equal(20f / 90f, plan.Duration, 3);
    }

    [Fact]
    public void PlanRejectsNonCanonicalFoldWithoutLegacyFallback()
    {
        PlanarJointPose source = new(
            0f,
            Mathf.DegToRad(-164f),
            Canonical.Theta3);

        Assert.False(TransferArm1ActionZeroPlan.TryCreate(
            Vector2.Zero,
            new Vector2(10f, 0f),
            source,
            Canonical,
            Canonical,
            Mathf.DegToRad(0.1f),
            105f,
            1.6f,
            Mathf.DegToRad(90f),
            out _,
            out string error));
        Assert.Contains("Joint3", error);
    }

    [Fact]
    public void CrossDockDurationUsesOnlyTranslationAndJoint2()
    {
        PlanarJointPose source = new(
            Mathf.DegToRad(10f),
            Canonical.Theta2,
            Canonical.Theta3);
        PlanarJointPose target = new(
            Mathf.DegToRad(55f),
            Canonical.Theta2,
            Canonical.Theta3);

        Assert.True(TransferArm1ActionZeroPlan.TryCreate(
            new Vector2(983f, 724f),
            new Vector2(1088f, 724f),
            source,
            target,
            Canonical,
            Mathf.DegToRad(0.1f),
            105f,
            1.6f,
            Mathf.DegToRad(90f),
            out TransferArm1ActionZeroPlan plan,
            out string error), error);

        Assert.True(plan.HasBaseTranslation);
        Assert.Equal(1.6f, plan.Duration, 3);
        Assert.Equal(new Vector2(1088f, 724f), plan.SampleMover(1f));
    }

    [Fact]
    public void RequiredStationPairMatrixIsReversibleAndKeepsTheCanonicalFold()
    {
        Vector2 dockA = new(983f, 724f);
        Vector2 dockB = new(1088f, 724f);
        var stations = new Dictionary<TransferStationId, (Vector2 Mover, float ToolAngle)>
        {
            [TransferStationId.F01] = (dockA, Mathf.DegToRad(90f)),
            [TransferStationId.F02] = (dockB, Mathf.DegToRad(90f)),
            [TransferStationId.EA] = (dockA, new Vector2(-200f, -62f).Angle()),
            [TransferStationId.EB] = (dockB, new Vector2(-305f, 64f).Angle()),
            [TransferStationId.S03] = (dockA, new Vector2(5f, -60f).Angle())
        };
        var pairs = new[]
        {
            (TransferStationId.EA, TransferStationId.EB),
            (TransferStationId.EB, TransferStationId.EA),
            (TransferStationId.EA, TransferStationId.F01),
            (TransferStationId.EB, TransferStationId.F01),
            (TransferStationId.F01, TransferStationId.EA),
            (TransferStationId.F01, TransferStationId.EB),
            (TransferStationId.EA, TransferStationId.F02),
            (TransferStationId.EB, TransferStationId.F02),
            (TransferStationId.F02, TransferStationId.EA),
            (TransferStationId.F02, TransferStationId.EB),
            (TransferStationId.F01, TransferStationId.F02),
            (TransferStationId.F02, TransferStationId.F01),
            (TransferStationId.EA, TransferStationId.S03),
            (TransferStationId.EB, TransferStationId.S03),
            (TransferStationId.F01, TransferStationId.S03),
            (TransferStationId.F02, TransferStationId.S03),
            (TransferStationId.S03, TransferStationId.EA),
            (TransferStationId.S03, TransferStationId.EB),
            (TransferStationId.S03, TransferStationId.F01),
            (TransferStationId.S03, TransferStationId.F02)
        };

        foreach ((TransferStationId sourceId, TransferStationId targetId) in pairs)
        {
            (Vector2 sourceMover, float sourceToolAngle) = stations[sourceId];
            (Vector2 targetMover, float targetToolAngle) = stations[targetId];
            PlanarJointPose source = StationPose(sourceToolAngle);
            PlanarJointPose target = StationPose(targetToolAngle);

            Assert.True(TransferArm1ActionZeroPlan.TryCreate(
                sourceMover,
                targetMover,
                source,
                target,
                Canonical,
                Mathf.DegToRad(0.1f),
                105f,
                1.6f,
                Mathf.DegToRad(90f),
                out TransferArm1ActionZeroPlan plan,
                out string error), $"{sourceId}->{targetId}: {error}");

            for (int sampleIndex = 0; sampleIndex <= 20; sampleIndex++)
            {
                float t = sampleIndex / 20f;
                PlanarJointPose sample = plan.SampleJoints(t);
                Assert.InRange(
                    Mathf.RadToDeg(Mathf.Abs(Mathf.AngleDifference(
                        Canonical.Theta2,
                        sample.Theta2))),
                    0f,
                    0.001f);
                Assert.InRange(
                    Mathf.RadToDeg(Mathf.Abs(Mathf.AngleDifference(
                        Canonical.Theta3,
                        sample.Theta3))),
                    0f,
                    0.001f);
                Assert.Equal(sourceMover.Y, plan.SampleMover(t).Y, 4);
            }

            bool expectedTranslation = !sourceMover.IsEqualApprox(targetMover);
            Assert.Equal(expectedTranslation, plan.HasBaseTranslation);
            Assert.InRange(
                Mathf.Abs(Mathf.RadToDeg(plan.TargetJ2 - plan.SourceJ2)),
                0f,
                180f);
            Assert.InRange(
                Mathf.Abs(Mathf.AngleDifference(
                    target.Theta1,
                    plan.SampleJoints(1f).Theta1)),
                0f,
                Mathf.DegToRad(0.001f));
        }
    }

    private static PlanarJointPose StationPose(float toolAngle)
    {
        float rotation = PlanarArmKinematics.WrapAngle(toolAngle);
        return new PlanarJointPose(
            Canonical.Theta1 + rotation,
            Canonical.Theta2,
            Canonical.Theta3);
    }
}
