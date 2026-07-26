using Xunit;

public sealed class ArcLengthMotionProfileTests
{
    [Fact]
    public void LongPathUsesRequestedCruiseSpeedWithoutSafetyMultiplier()
    {
        Assert.True(ArcLengthMotionProfile.TryCreate(
            360f,
            500f,
            0.08f,
            out ArcLengthMotionProfile profile,
            out string error), error);

        Assert.Equal(0.8f, profile.Duration, 4);
        Assert.Equal(360f, profile.DistanceAtElapsed(profile.Duration), 3);

        float before = profile.DistanceAtElapsed(0.2f);
        float after = profile.DistanceAtElapsed(0.21f);
        Assert.InRange((after - before) / 0.01f, 499f, 501f);
    }

    [Fact]
    public void ShortPathUsesSymmetricRampWithoutOvershooting()
    {
        Assert.True(ArcLengthMotionProfile.TryCreate(
            20f,
            500f,
            0.08f,
            out ArcLengthMotionProfile profile,
            out string error), error);

        Assert.Equal(0.16f, profile.Duration, 4);
        Assert.Equal(10f, profile.DistanceAtElapsed(0.08f), 3);
        Assert.Equal(20f, profile.DistanceAtElapsed(profile.Duration), 3);
        Assert.Equal(1f, profile.NormalizedDistanceAtElapsed(profile.Duration), 4);
    }

    [Theory]
    [InlineData(0f, 500f, 0.08f)]
    [InlineData(100f, 0f, 0.08f)]
    [InlineData(100f, 500f, 0f)]
    [InlineData(float.NaN, 500f, 0.08f)]
    public void InvalidMotionParametersAreRejected(
        float pathLength,
        float speed,
        float ramp)
    {
        Assert.False(ArcLengthMotionProfile.TryCreate(
            pathLength,
            speed,
            ramp,
            out _,
            out string error));
        Assert.NotEmpty(error);
    }
}
