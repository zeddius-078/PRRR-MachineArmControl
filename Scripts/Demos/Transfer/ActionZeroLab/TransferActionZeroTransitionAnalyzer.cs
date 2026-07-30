using Godot;
using System;

public enum TransferActionZeroTransitionKind
{
    PureRadial,
    PlannedJointSpaceFoldThrough,
    ClockwiseWristArc,
    CounterClockwiseWristArc
}

public readonly struct TransferActionZeroTransitionResult
{
    public bool IsSafe { get; }
    public TransferActionZeroTransitionKind Kind { get; }
    public int SampleCount { get; }
    public int FailedSampleIndex { get; }
    public float MinimumWristDistance { get; }
    public float MaximumJointStepRadians { get; }
    public float TcpPathLength { get; }
    public string Diagnostic { get; }

    public TransferActionZeroTransitionResult(
        bool isSafe,
        TransferActionZeroTransitionKind kind,
        int sampleCount,
        int failedSampleIndex,
        float minimumWristDistance,
        float maximumJointStepRadians,
        float tcpPathLength,
        string diagnostic)
    {
        IsSafe = isSafe;
        Kind = kind;
        SampleCount = sampleCount;
        FailedSampleIndex = failedSampleIndex;
        MinimumWristDistance = minimumWristDistance;
        MaximumJointStepRadians = maximumJointStepRadians;
        TcpPathLength = tcpPathLength;
        Diagnostic = diagnostic ?? string.Empty;
    }
}

/// <summary>
/// Pure, lab-only transition evaluator. Results are diagnostic and are never
/// converted into a TransferMaskDemo production path.
/// </summary>
public static class TransferActionZeroTransitionAnalyzer
{
    public static TransferActionZeroTransitionResult Analyze(
        TransferActionZeroProfileValue profile,
        TransferActionZeroTransitionKind kind,
        int sampleCount = 180)
    {
        int samples = Mathf.Max(sampleCount, 2);
        if (!TransferActionZeroResolver.TryResolve(
                profile,
                TransferActionZeroCompatibilityOverride.None,
                out TransferActionZeroSolution start,
                out string profileError))
        {
            return Failed(kind, samples, 0, float.NaN, 0f, 0f, profileError);
        }

        if (kind ==
            TransferActionZeroTransitionKind.PlannedJointSpaceFoldThrough)
        {
            return AnalyzePlannedJointSpaceFoldThrough(
                profile,
                start,
                samples);
        }

        PlanarJointPose reference = start.LocalJointPose;
        Vector2 previousTcp = start.LocalTcp;
        float pathLength = 0f;
        float minWristDistance = float.PositiveInfinity;
        float maxJointStep = 0f;
        float directionAngle = start.LocalToolDirection.Angle();
        float wristRadius = start.WristDistance;

        for (int i = 0; i <= samples; i++)
        {
            float t = (float)i / samples;
            Vector2 wrist;
            switch (kind)
            {
                case TransferActionZeroTransitionKind.PureRadial:
                    wrist = start.LocalToolDirection *
                            Mathf.Lerp(wristRadius, -wristRadius, t);
                    break;
                case TransferActionZeroTransitionKind.ClockwiseWristArc:
                    wrist = Vector2.FromAngle(directionAngle - Mathf.Pi * t) *
                            wristRadius;
                    break;
                case TransferActionZeroTransitionKind.CounterClockwiseWristArc:
                    wrist = Vector2.FromAngle(directionAngle + Mathf.Pi * t) *
                            wristRadius;
                    break;
                default:
                    return Failed(
                        kind,
                        samples,
                        i,
                        minWristDistance,
                        maxJointStep,
                        pathLength,
                        "Unknown Action Zero transition kind.");
            }

            Vector2 tcp =
                wrist +
                PlanarArmKinematics.Rotate(
                    start.Geometry.ToolLocalOffset,
                    directionAngle);
            if (!TransferWristTopologyGuard.TryEvaluate(
                    start.Geometry,
                    Vector2.Zero,
                    tcp,
                    start.LocalToolDirection,
                    start.WristSingularityMargin,
                    start.WristSingularityMargin,
                    out TransferWristTopologyMetrics metrics,
                    out string topologyError))
            {
                return Failed(
                    kind,
                    samples,
                    i,
                    minWristDistance,
                    maxJointStep,
                    pathLength,
                    topologyError);
            }

            minWristDistance = Mathf.Min(
                minWristDistance,
                metrics.WristDistance);
            if (metrics.Region == TransferWristTopologyRegion.Singular)
            {
                return Failed(
                    kind,
                    samples,
                    i,
                    minWristDistance,
                    maxJointStep,
                    pathLength,
                    "[WristSingularityGuard] Lab transition entered the " +
                    $"inner singularity zone at sample {i}/{samples}; " +
                    $"wristDistance={metrics.WristDistance:F4}.");
            }

            PlanarIkResult result = PlanarArmKinematics.Solve(
                start.Geometry,
                tcp,
                Vector2.Zero,
                directionAngle,
                reference,
                start.BendSign,
                PlanarJointLimits.Unbounded,
                start.LocalToolDirection,
                true);
            if (result.Status != PlanarIkStatus.Exact ||
                result.WasProjected ||
                result.PhysicalBendSign != start.BendSign)
            {
                return Failed(
                    kind,
                    samples,
                    i,
                    minWristDistance,
                    maxJointStep,
                    pathLength,
                    "[WristTopologyViolation] Lab transition lost exact IK or " +
                    $"its BendSign at sample {i}/{samples}: " +
                    $"status={result.Status}, projected={result.WasProjected}, " +
                    $"bendSign={result.PhysicalBendSign}.");
            }

            if (i > 0)
            {
                maxJointStep = Mathf.Max(
                    maxJointStep,
                    MaxJointStep(reference, result.Pose));
                pathLength += previousTcp.DistanceTo(tcp);
            }

            reference = result.Pose;
            previousTcp = tcp;
        }

        return new TransferActionZeroTransitionResult(
            true,
            kind,
            samples,
            -1,
            minWristDistance,
            maxJointStep,
            pathLength,
            "The sampled wrist path stays outside the inner singularity zone. " +
            "This is a kinematic lab result, not equipment collision approval.");
    }

    public static bool TryCreatePlannedJointSpaceFoldThrough(
        TransferActionZeroProfileValue profile,
        int sampleCount,
        out TransferActionZeroSolution start,
        out TransferJointSpaceRadialPath path,
        out string error)
    {
        path = null;
        if (!TransferActionZeroResolver.TryResolve(
                profile,
                TransferActionZeroCompatibilityOverride.None,
                out start,
                out error))
        {
            return false;
        }

        int samples = Mathf.Max(sampleCount, 64);
        float singularEnter = Mathf.Max(
            start.WristSingularityMargin,
            0.001f);
        float singularExit = Mathf.Max(
            singularEnter * 2f,
            singularEnter + 0.001f);
        var settings = new TransferJointSpaceRadialSettings(
            0.001f,
            Mathf.DegToRad(0.1f),
            Mathf.Max(start.Geometry.ReachEpsilon, 0.001f),
            0.001f,
            Mathf.DegToRad(45f),
            Mathf.Max(samples * 8, 512),
            samples,
            samples,
            singularEnter,
            singularExit,
            true,
            PlanarJointLimits.Unbounded);
        if (!TransferJointSpaceRadialPlanner
                .TryCreateForTargetSignedWristDistance(
                    start.Geometry,
                    Vector2.Zero,
                    start.LocalJointPose,
                    start.LocalToolDirection,
                    start.LocalToolDirection,
                    -start.SignedWristDistance,
                    TransferJointSpaceRadialTravelDirection.Shortest,
                    settings,
                    out path,
                    out string plannerError))
        {
            error =
                "[PlannedFoldThroughViolation] Lab joint-space planner " +
                $"rejected the candidate: {plannerError}";
            return false;
        }

        error = string.Empty;
        return true;
    }

    private static TransferActionZeroTransitionResult
        AnalyzePlannedJointSpaceFoldThrough(
            TransferActionZeroProfileValue profile,
            TransferActionZeroSolution start,
            int samples)
    {
        if (!TryCreatePlannedJointSpaceFoldThrough(
                profile,
                samples,
                out _,
                out TransferJointSpaceRadialPath path,
                out string error))
        {
            return Failed(
                TransferActionZeroTransitionKind
                    .PlannedJointSpaceFoldThrough,
                samples,
                0,
                float.NaN,
                0f,
                0f,
                error);
        }

        float maximumJointStep = 0f;
        float tcpPathLength = 0f;
        TransferJointSpaceRadialSample previous =
            path.SampleByParameter(0f);
        for (int i = 1; i <= samples; i++)
        {
            TransferJointSpaceRadialSample current =
                path.SampleByParameter(i / (float)samples);
            maximumJointStep = Mathf.Max(
                maximumJointStep,
                MaxRawJointStep(previous.Joints, current.Joints));
            tcpPathLength +=
                previous.TcpGlobal.DistanceTo(current.TcpGlobal);
            previous = current;
        }

        return new TransferActionZeroTransitionResult(
            true,
            TransferActionZeroTransitionKind
                .PlannedJointSpaceFoldThrough,
            samples,
            -1,
            path.MinimumWristDistance,
            maximumJointStep,
            tcpPathLength,
            "Intentional 1:-2:1 raw joint-space FoldThrough: the path " +
            "crosses the fully folded pose exactly once, keeps tool angle " +
            "fixed, does not call IK, and preserves unwrapped joint angles. " +
            "The singular point is an explicit event marker, not silently " +
            "avoided. This is still a 2D kinematic result, not equipment " +
            "collision approval.");
    }

    private static float MaxJointStep(
        PlanarJointPose from,
        PlanarJointPose to)
    {
        return Mathf.Max(
            Mathf.Abs(Mathf.AngleDifference(from.Theta1, to.Theta1)),
            Mathf.Max(
                Mathf.Abs(Mathf.AngleDifference(from.Theta2, to.Theta2)),
                Mathf.Abs(Mathf.AngleDifference(from.Theta3, to.Theta3))));
    }

    private static float MaxRawJointStep(
        PlanarJointPose from,
        PlanarJointPose to)
    {
        return Mathf.Max(
            Mathf.Abs(from.Theta1 - to.Theta1),
            Mathf.Max(
                Mathf.Abs(from.Theta2 - to.Theta2),
                Mathf.Abs(from.Theta3 - to.Theta3)));
    }

    private static TransferActionZeroTransitionResult Failed(
        TransferActionZeroTransitionKind kind,
        int samples,
        int failedIndex,
        float minWristDistance,
        float maxJointStep,
        float pathLength,
        string diagnostic)
    {
        return new TransferActionZeroTransitionResult(
            false,
            kind,
            samples,
            failedIndex,
            minWristDistance,
            maxJointStep,
            pathLength,
            diagnostic);
    }
}
