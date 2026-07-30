using Godot;
using Xunit;

public sealed class TransferArm2ActionZeroCalibrationTests
{
    private static readonly Vector2 Base = new(1000f, 293f);
    private static readonly PlanarArmGeometry Geometry = new(
        101f,
        101f,
        new Vector2(157f, 0f),
        0.5f);
    private static readonly float TargetBend = Mathf.DegToRad(170f);
    private static readonly float BendTolerance = Mathf.DegToRad(0.1f);

    [Fact]
    public void FormerTwoHundredPixelRadiusIsRejectedAsWrongTarget()
    {
        Assert.False(TransferArm2ActionZeroCalibration.TryCreate(
            Base,
            Base + Vector2.Right * 200f,
            Geometry,
            -1,
            TargetBend,
            BendTolerance,
            TransferActionZeroWristSide.AheadOfToolDirection,
            Geometry.ReachEpsilon,
            0.01f,
            out _,
            out string error));
        Assert.Contains("marker geometry misses its bend target", error);
    }

    [Fact]
    public void SceneCalibratedRadiusProducesTargetFoldOnAheadSide()
    {
        const float approvedRadius = 174.60546f;

        Assert.True(TransferArm2ActionZeroCalibration.TryCreate(
            Base,
            Base + Vector2.Right * approvedRadius,
            Geometry,
            -1,
            TargetBend,
            BendTolerance,
            TransferActionZeroWristSide.AheadOfToolDirection,
            Geometry.ReachEpsilon,
            0.01f,
            out TransferArm2ActionZeroCalibration calibration,
            out string error), error);

        Assert.InRange(calibration.Radius, 174.60f, 174.61f);
        Assert.InRange(calibration.WristRadius, 17.60f, 17.61f);
        Assert.InRange(calibration.SignedWristDistance, 17.60f, 17.61f);
        Assert.Equal(
            TransferActionZeroWristSide.AheadOfToolDirection,
            calibration.WristSide);
        Assert.InRange(
            Mathf.RadToDeg(calibration.ReverseBendRadians),
            169.99f,
            170.01f);
    }

    [Fact]
    public void SameBendMagnitudeOnBehindSideIsRejected()
    {
        const float behindRadius = 139.39454f;

        Assert.False(TransferArm2ActionZeroCalibration.TryCreate(
            Base,
            Base + Vector2.Right * behindRadius,
            Geometry,
            -1,
            TargetBend,
            BendTolerance,
            TransferActionZeroWristSide.AheadOfToolDirection,
            Geometry.ReachEpsilon,
            0.01f,
            out _,
            out string error));
        Assert.Contains("wrist side", error);
    }

    [Fact]
    public void CalibrationRejectsRuntimeMarkerChangesAndAmbiguousWristSide()
    {
        Assert.True(TransferArm2ActionZeroCalibration.TryCreate(
            Base,
            Base + Vector2.Right * 174.60546f,
            Geometry,
            -1,
            TargetBend,
            BendTolerance,
            TransferActionZeroWristSide.AheadOfToolDirection,
            Geometry.ReachEpsilon,
            0.01f,
            out TransferArm2ActionZeroCalibration calibration,
            out string createError), createError);

        Assert.True(calibration.Matches(
            Base,
            Base + Vector2.Right * 174.60546f,
            0.01f));
        Assert.False(calibration.Matches(
            Base,
            Base + Vector2.Right * 180f,
            0.01f));

        Assert.False(TransferArm2ActionZeroCalibration.TryCreate(
            Base,
            Base + Vector2.Right * 157f,
            Geometry,
            -1,
            TargetBend,
            BendTolerance,
            TransferActionZeroWristSide.AheadOfToolDirection,
            Geometry.ReachEpsilon,
            0.01f,
            out _,
            out string ambiguousError));
        Assert.Contains("wrist side", ambiguousError);
    }
}
