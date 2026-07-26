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

    [Fact]
    public void FormerTwoHundredPixelRadiusIsRejectedAsInsufficientlyFolded()
    {
        Assert.False(TransferArm2ActionZeroCalibration.TryCreate(
            Base,
            Base + Vector2.Right * 200f,
            Geometry,
            Mathf.DegToRad(168f),
            out _,
            out string error));
        Assert.Contains("155.42", error);
        Assert.Contains("below", error);
    }

    [Fact]
    public void SceneCalibratedRadiusProducesTheRequiredReverseFold()
    {
        Assert.True(TransferArm2ActionZeroCalibration.TryCreate(
            Base,
            Base + Vector2.Right * 175f,
            Geometry,
            Mathf.DegToRad(168f),
            out TransferArm2ActionZeroCalibration calibration,
            out string error), error);

        Assert.InRange(calibration.Radius, 174.999f, 175.001f);
        Assert.InRange(calibration.WristRadius, 17.999f, 18.001f);
        Assert.InRange(
            Mathf.RadToDeg(calibration.ReverseBendRadians),
            169.7f,
            169.9f);
    }

    [Fact]
    public void ChamberRetractionRadiusProducesOneHundredSeventyDegreeReverseFold()
    {
        const float approvedRadius = 174.60546f;

        Assert.True(TransferArm2ActionZeroCalibration.TryCreate(
            Base,
            Base + Vector2.Right * approvedRadius,
            Geometry,
            Mathf.DegToRad(169.9f),
            out TransferArm2ActionZeroCalibration calibration,
            out string error), error);

        Assert.InRange(
            Mathf.RadToDeg(calibration.ReverseBendRadians),
            169.99f,
            170.01f);
        Assert.InRange(calibration.Radius, 174.60f, 174.61f);
    }

    [Fact]
    public void CalibrationRejectsRuntimeMarkerChangesAndUnreachableFold()
    {
        Assert.True(TransferArm2ActionZeroCalibration.TryCreate(
            Base,
            Base + Vector2.Right * 175f,
            Geometry,
            Mathf.DegToRad(168f),
            out TransferArm2ActionZeroCalibration calibration,
            out string createError), createError);

        Assert.True(calibration.Matches(
            Base,
            Base + Vector2.Right * 175f,
            0.01f));
        Assert.False(calibration.Matches(
            Base,
            Base + Vector2.Right * 180f,
            0.01f));

        Assert.False(TransferArm2ActionZeroCalibration.TryCreate(
            Base,
            Base + Vector2.Right * 157f,
            Geometry,
            Mathf.DegToRad(168f),
            out _,
            out string unreachableError));
        Assert.Contains("reachable interval", unreachableError);
    }
}
