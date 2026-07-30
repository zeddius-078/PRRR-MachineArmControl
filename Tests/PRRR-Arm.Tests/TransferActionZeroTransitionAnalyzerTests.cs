using Godot;
using Xunit;

public sealed class TransferActionZeroTransitionAnalyzerTests
{
    private static readonly TransferActionZeroProfileValue Profile = new(
        101f,
        101f,
        new Vector2(157f, 0f),
        0.5f,
        -1,
        170f,
        TransferActionZeroWristSide.Front,
        Vector2.Right,
        0.5f);

    [Fact]
    public void FixedDirectionPureRadialFrontToRearIsBlocked()
    {
        TransferActionZeroTransitionResult result =
            TransferActionZeroTransitionAnalyzer.Analyze(
                Profile,
                TransferActionZeroTransitionKind.PureRadial,
                180);

        Assert.False(result.IsSafe);
        Assert.Contains("[WristSingularityGuard]", result.Diagnostic);
        Assert.InRange(
            result.FailedSampleIndex,
            result.SampleCount / 2 - 3,
            result.SampleCount / 2 + 1);
        Assert.InRange(result.MinimumWristDistance, 0f, 0.5f);
    }

    [Theory]
    [InlineData(TransferActionZeroTransitionKind.ClockwiseWristArc)]
    [InlineData(TransferActionZeroTransitionKind.CounterClockwiseWristArc)]
    public void NonZeroWristArcAvoidsKinematicSingularity(
        TransferActionZeroTransitionKind kind)
    {
        TransferActionZeroTransitionResult result =
            TransferActionZeroTransitionAnalyzer.Analyze(
                Profile,
                kind,
                180);

        Assert.True(result.IsSafe, result.Diagnostic);
        Assert.InRange(result.MinimumWristDistance, 17.55f, 17.66f);
        Assert.InRange(
            Mathf.RadToDeg(result.MaximumJointStepRadians),
            0f,
            2.1f);
        Assert.True(result.TcpPathLength > 50f);
        Assert.Contains("not equipment collision approval", result.Diagnostic);
    }
}
