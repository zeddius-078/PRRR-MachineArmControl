using Godot;
using Xunit;

public sealed class TransferActionZeroConstraintTests
{
    private static readonly PlanarArmGeometry Geometry = new(
        101f,
        101f,
        new Vector2(157f, 0f),
        0.5f);

    [Fact]
    public void SameReverseBendDistinguishesBehindAndAheadWristTopology()
    {
        PlanarJointPose behindPose = new(
            Mathf.DegToRad(-95f),
            Mathf.DegToRad(-170f),
            Mathf.DegToRad(-95f));
        Vector2 behindTcp = PlanarArmKinematics.Forward(
            Geometry,
            behindPose,
            Vector2.Zero);

        Assert.True(TransferActionZeroConstraint.TryValidate(
            Geometry,
            Vector2.Zero,
            behindTcp,
            Vector2.Right,
            behindPose.Theta2,
            -1,
            Mathf.DegToRad(170f),
            Mathf.DegToRad(0.1f),
            TransferActionZeroWristSide.BehindToolDirection,
            Geometry.ReachEpsilon,
            0.01f,
            out TransferActionZeroMetrics behindMetrics,
            out string behindError), behindError);
        Assert.True(behindMetrics.SignedWristDistance < 0f);

        PlanarJointPose aheadPose = new(
            Mathf.DegToRad(85f),
            Mathf.DegToRad(-170f),
            Mathf.DegToRad(85f));
        Vector2 aheadTcp = PlanarArmKinematics.Forward(
            Geometry,
            aheadPose,
            Vector2.Zero);

        Assert.False(TransferActionZeroConstraint.TryValidate(
            Geometry,
            Vector2.Zero,
            aheadTcp,
            Vector2.Right,
            aheadPose.Theta2,
            -1,
            Mathf.DegToRad(170f),
            Mathf.DegToRad(0.1f),
            TransferActionZeroWristSide.BehindToolDirection,
            Geometry.ReachEpsilon,
            0.01f,
            out _,
            out string wrongSideError));
        Assert.Contains("wrist side", wrongSideError);
    }

    [Fact]
    public void TargetConstraintRejectsOldFoldAndAmbiguousWristSide()
    {
        PlanarJointPose oldPose = new(
            Mathf.DegToRad(75f),
            Mathf.DegToRad(-150f),
            Mathf.DegToRad(75f));
        Vector2 oldTcp = PlanarArmKinematics.Forward(
            Geometry,
            oldPose,
            Vector2.Zero);

        Assert.False(TransferActionZeroConstraint.TryValidate(
            Geometry,
            Vector2.Zero,
            oldTcp,
            Vector2.Right,
            oldPose.Theta2,
            -1,
            Mathf.DegToRad(170f),
            Mathf.DegToRad(0.1f),
            TransferActionZeroWristSide.AheadOfToolDirection,
            Geometry.ReachEpsilon,
            0.01f,
            out _,
            out string bendError));
        Assert.Contains("target", bendError);

        PlanarJointPose foldedFlat = new(
            Mathf.DegToRad(90f),
            -Mathf.Pi,
            Mathf.DegToRad(90f));
        Vector2 ambiguousTcp = PlanarArmKinematics.Forward(
            Geometry,
            foldedFlat,
            Vector2.Zero);
        Assert.False(TransferActionZeroConstraint.TryValidate(
            Geometry,
            Vector2.Zero,
            ambiguousTcp,
            Vector2.Right,
            foldedFlat.Theta2,
            -1,
            Mathf.DegToRad(179.9f),
            Mathf.DegToRad(0.2f),
            TransferActionZeroWristSide.AheadOfToolDirection,
            Geometry.ReachEpsilon,
            0.01f,
            out _,
            out string sideError));
        Assert.Contains("wrist side", sideError);
    }
}
