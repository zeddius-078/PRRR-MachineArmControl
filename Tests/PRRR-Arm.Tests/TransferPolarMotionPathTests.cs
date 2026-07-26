using Godot;
using Xunit;

public sealed class TransferPolarMotionPathTests
{
    private static readonly Vector2 Base = new(1000f, 293f);
    private static readonly Vector2 Source = new(999f, 532f);
    private static readonly Vector2 Target = new(1190f, 182f);
    private const float SafeRadius = 175f;
    private const float Tolerance = 0.001f;

    [Fact]
    public void SourceAndTargetSegmentsChangeOnlyRadius()
    {
        TransferPolarMotionPath path = CreatePath();

        AssertConstantAngle(path, TransferPolarMotionSegment.SourceRadial);
        AssertConstantAngle(path, TransferPolarMotionSegment.TargetRadial);

        Assert.True(path.TrySample(
            TransferPolarMotionSegment.SourceRadial,
            1f,
            out TransferPolarMotionSample source,
            out string sourceError), sourceError);
        Assert.True(path.TrySample(
            TransferPolarMotionSegment.TargetRadial,
            1f,
            out TransferPolarMotionSample target,
            out string targetError), targetError);
        Assert.True(source.TcpGlobal.DistanceTo(Source) <= Tolerance);
        Assert.True(target.TcpGlobal.DistanceTo(Target) <= Tolerance);
    }

    [Fact]
    public void RotationSegmentChangesOnlyAngleAtConfiguredSafeRadius()
    {
        TransferPolarMotionPath path = CreatePath();

        for (int i = 0; i <= 100; i++)
        {
            Assert.True(path.TrySample(
                TransferPolarMotionSegment.Rotation,
                i / 100f,
                out TransferPolarMotionSample sample,
                out string error), error);
            Assert.InRange(
                sample.TcpGlobal.DistanceTo(Base),
                SafeRadius - Tolerance,
                SafeRadius + Tolerance);
        }
    }

    [Fact]
    public void ConsecutiveSamplesNeverRequestRotationAndExtensionTogether()
    {
        TransferPolarMotionPath path = CreatePath();
        foreach (TransferPolarMotionSegment segment in
                 Enum.GetValues<TransferPolarMotionSegment>())
        {
            Assert.True(path.TrySample(
                segment,
                0f,
                out TransferPolarMotionSample previous,
                out string firstError), firstError);

            for (int i = 1; i <= 100; i++)
            {
                Assert.True(path.TrySample(
                    segment,
                    i / 100f,
                    out TransferPolarMotionSample next,
                    out string sampleError), sampleError);
                Assert.True(path.TryValidateStep(
                    previous.TcpGlobal,
                    next.TcpGlobal,
                    segment,
                    Tolerance,
                    out string interlockError), interlockError);
                previous = next;
            }
        }
    }

    [Fact]
    public void InterlockRejectsMixedPolarMotion()
    {
        TransferPolarMotionPath path = CreatePath();
        Vector2 previous = Base + Vector2.Right * SafeRadius;
        Vector2 mixed = Base + Vector2.FromAngle(0.1f) * (SafeRadius + 10f);

        Assert.False(path.TryValidateStep(
            previous,
            mixed,
            TransferPolarMotionSegment.Rotation,
            Tolerance,
            out string rotationError));
        Assert.Contains("radialStep", rotationError);

        Assert.False(path.TryValidateStep(
            previous,
            mixed,
            TransferPolarMotionSegment.SourceRadial,
            Tolerance,
            out string radialError));
        Assert.Contains("tangentialStep", radialError);
    }

    [Fact]
    public void CalibrationRejectsInvalidOrNonRetractedSafeRadius()
    {
        Assert.False(TransferPolarMotionPath.TryCreate(
            Base,
            Base,
            Target,
            SafeRadius,
            out _,
            out string overlapError));
        Assert.Contains("overlap", overlapError);

        Assert.False(TransferPolarMotionPath.TryCreate(
            Base,
            Source,
            Target,
            float.NaN,
            out _,
            out string finiteError));
        Assert.Contains("NaN", finiteError);

        Assert.False(TransferPolarMotionPath.TryCreate(
            Base,
            Source,
            Target,
            500f,
            out _,
            out string radiusError));
        Assert.Contains("exceeds", radiusError);
    }

    private static TransferPolarMotionPath CreatePath()
    {
        Assert.True(TransferPolarMotionPath.TryCreate(
            Base,
            Source,
            Target,
            SafeRadius,
            out TransferPolarMotionPath path,
            out string error), error);
        return path;
    }

    private static void AssertConstantAngle(
        TransferPolarMotionPath path,
        TransferPolarMotionSegment segment)
    {
        Assert.True(path.TrySample(
            segment,
            0f,
            out TransferPolarMotionSample first,
            out string firstError), firstError);
        float expected = (first.TcpGlobal - Base).Angle();

        for (int i = 1; i <= 100; i++)
        {
            Assert.True(path.TrySample(
                segment,
                i / 100f,
                out TransferPolarMotionSample sample,
                out string error), error);
            float actual = (sample.TcpGlobal - Base).Angle();
            Assert.True(
                Mathf.Abs(Mathf.AngleDifference(expected, actual)) <= Tolerance);
        }
    }
}
