using Godot;
using System;
using System.Collections.Generic;

internal enum TransferMotionSegmentKind
{
    Centered,
    Radial,
    Transition,
    Inline
}

internal readonly struct TransferStationMotionSample
{
    public readonly Vector2 TcpGlobal;
    public readonly float ToolAngle;
    public readonly TransferMotionSegmentKind Kind;
    public readonly bool HasJointPose;
    public readonly PlanarJointPose Joints;

    public TransferStationMotionSample(
        Vector2 tcpGlobal,
        float toolAngle,
        TransferMotionSegmentKind kind)
    {
        TcpGlobal = tcpGlobal;
        ToolAngle = toolAngle;
        Kind = kind;
        HasJointPose = false;
        Joints = PlanarJointPose.Zero;
    }

    public TransferStationMotionSample(
        Vector2 tcpGlobal,
        float toolAngle,
        TransferMotionSegmentKind kind,
        PlanarJointPose joints)
    {
        TcpGlobal = tcpGlobal;
        ToolAngle = toolAngle;
        Kind = kind;
        HasJointPose = true;
        Joints = joints;
    }
}

internal readonly struct TransferStationMotionSettings
{
    public readonly PlanarArmGeometry Geometry;
    public readonly float CenterLineTolerance;
    public readonly float RadialClearance;
    public readonly float TransitionTrimDistance;
    public readonly float BezierHandleRatio;
    public readonly float WristSingularityMargin;
    public readonly float MaxRadialJointTravel;
    public readonly float ResidualTolerance;
    public readonly float JointStepLimit;
    public readonly int ValidationSamples;

    public TransferStationMotionSettings(
        PlanarArmGeometry geometry,
        float centerLineTolerance,
        float radialClearance,
        float transitionTrimDistance,
        float bezierHandleRatio,
        float wristSingularityMargin,
        float maxRadialJointTravel,
        float residualTolerance,
        float jointStepLimit,
        int validationSamples)
    {
        Geometry = geometry;
        CenterLineTolerance = centerLineTolerance;
        RadialClearance = radialClearance;
        TransitionTrimDistance = transitionTrimDistance;
        BezierHandleRatio = bezierHandleRatio;
        WristSingularityMargin = wristSingularityMargin;
        MaxRadialJointTravel = maxRadialJointTravel;
        ResidualTolerance = residualTolerance;
        JointStepLimit = jointStepLimit;
        ValidationSamples = validationSamples;
    }
}

internal sealed class TransferStationMotionPath
{
    private readonly List<Segment> _segments;
    private readonly List<float> _segmentLengths;
    private readonly List<float[]> _segmentArcLengthTables;

    public Vector2 BaseGlobal { get; }
    public Vector2 TargetGlobal { get; }
    public Vector2 HomeGlobal { get; }
    public Vector2 InlineStartGlobal { get; }
    public Vector2 MotionDirection { get; }
    public bool IsCentered { get; }
    public PlanarJointPose HomeJoints { get; }
    public int PreferredBendSign { get; }
    public float TotalLength { get; }

    internal TransferStationMotionPath(
        List<Segment> segments,
        Vector2 baseGlobal,
        Vector2 targetGlobal,
        Vector2 homeGlobal,
        Vector2 inlineStartGlobal,
        Vector2 motionDirection,
        bool isCentered,
        PlanarJointPose homeJoints,
        int preferredBendSign)
    {
        _segments = segments;
        _segmentLengths = new List<float>(segments.Count);
        _segmentArcLengthTables = new List<float[]>(segments.Count);
        BaseGlobal = baseGlobal;
        TargetGlobal = targetGlobal;
        HomeGlobal = homeGlobal;
        InlineStartGlobal = inlineStartGlobal;
        MotionDirection = motionDirection;
        IsCentered = isCentered;
        HomeJoints = homeJoints;
        PreferredBendSign = preferredBendSign < 0 ? -1 : 1;

        float total = 0f;
        foreach (Segment segment in segments)
        {
            float[] arcLengthTable = BuildArcLengthTable(segment);
            float length = Mathf.Max(arcLengthTable[^1], 0.001f);
            _segmentArcLengthTables.Add(arcLengthTable);
            _segmentLengths.Add(length);
            total += length;
        }
        TotalLength = Mathf.Max(total, 0.001f);
    }

    public TransferStationMotionSample Sample(float normalizedT)
    {
        float distance = Mathf.Clamp(normalizedT, 0f, 1f) * TotalLength;
        for (int i = 0; i < _segments.Count; i++)
        {
            Segment segment = _segments[i];
            float length = _segmentLengths[i];
            if (distance <= length || i == _segments.Count - 1)
            {
                float t = SegmentParameterAtDistance(i, distance);
                return segment.Sample(t);
            }
            distance -= length;
        }

        return _segments[^1].Sample(1f);
    }

    internal readonly struct Segment
    {
        public readonly Vector2 A;
        public readonly Vector2 B;
        public readonly Vector2 ControlA;
        public readonly Vector2 ControlB;
        public readonly float AngleA;
        public readonly float AngleB;
        public readonly TransferMotionSegmentKind Kind;
        public readonly bool UseBezier;
        public readonly bool HasJointPose;
        public readonly PlanarJointPose JointsA;
        public readonly PlanarJointPose JointsB;
        public readonly PlanarArmGeometry Geometry;
        public readonly Vector2 BaseGlobal;

        public Segment(
            Vector2 a,
            Vector2 b,
            float angleA,
            float angleB,
            TransferMotionSegmentKind kind,
            PlanarJointPose jointsA,
            PlanarJointPose jointsB,
            PlanarArmGeometry geometry,
            Vector2 baseGlobal)
        {
            A = a;
            B = b;
            ControlA = a;
            ControlB = b;
            AngleA = angleA;
            AngleB = angleB;
            Kind = kind;
            UseBezier = false;
            HasJointPose = true;
            JointsA = jointsA;
            JointsB = jointsB;
            Geometry = geometry;
            BaseGlobal = baseGlobal;
        }

        public Segment(
            Vector2 a,
            Vector2 controlA,
            Vector2 controlB,
            Vector2 b,
            float angleA,
            float angleB,
            TransferMotionSegmentKind kind,
            bool useBezier)
        {
            A = a;
            B = b;
            ControlA = controlA;
            ControlB = controlB;
            AngleA = angleA;
            AngleB = angleB;
            Kind = kind;
            UseBezier = useBezier;
            HasJointPose = false;
            JointsA = PlanarJointPose.Zero;
            JointsB = PlanarJointPose.Zero;
            Geometry = default;
            BaseGlobal = Vector2.Zero;
        }

        public TransferStationMotionSample Sample(float t)
        {
            float angleProgress = Kind == TransferMotionSegmentKind.Transition
                ? QuinticSmoothStep(t)
                : t;
            float angle = Mathf.LerpAngle(
                AngleA,
                AngleB,
                angleProgress);
            if (!HasJointPose)
            {
                Vector2 position = UseBezier
                    ? CubicBezier(A, ControlA, ControlB, B, t)
                    : A.Lerp(B, t);
                return new TransferStationMotionSample(position, angle, Kind);
            }

            PlanarJointPose joints = new(
                Mathf.Lerp(JointsA.Theta1, JointsB.Theta1, t),
                Mathf.Lerp(JointsA.Theta2, JointsB.Theta2, t),
                Mathf.Lerp(JointsA.Theta3, JointsB.Theta3, t));
            Vector2 jointDerivedTcp = PlanarArmKinematics.Forward(
                Geometry,
                joints,
                BaseGlobal);
            return new TransferStationMotionSample(
                jointDerivedTcp,
                joints.ToolAngle,
                Kind,
                joints);
        }
    }

    private static float[] BuildArcLengthTable(Segment segment)
    {
        int samples = segment.UseBezier || segment.HasJointPose ? 96 : 1;
        float[] cumulativeLengths = new float[samples + 1];
        Vector2 previous = segment.A;
        for (int i = 1; i <= samples; i++)
        {
            Vector2 current = segment.Sample(i / (float)samples).TcpGlobal;
            cumulativeLengths[i] =
                cumulativeLengths[i - 1] +
                previous.DistanceTo(current);
            previous = current;
        }
        return cumulativeLengths;
    }

    private float SegmentParameterAtDistance(
        int segmentIndex,
        float distance)
    {
        float[] table = _segmentArcLengthTables[segmentIndex];
        float segmentLength = Mathf.Max(
            _segmentLengths[segmentIndex],
            0.001f);
        distance = Mathf.Clamp(distance, 0f, segmentLength);

        int low = 0;
        int high = table.Length - 1;
        while (low + 1 < high)
        {
            int middle = (low + high) / 2;
            if (table[middle] <= distance)
                low = middle;
            else
                high = middle;
        }

        float intervalLength = table[high] - table[low];
        float fraction = intervalLength <= 0.000001f
            ? 0f
            : (distance - table[low]) / intervalLength;
        return (low + fraction) / (table.Length - 1f);
    }

    private static Vector2 CubicBezier(
        Vector2 p0,
        Vector2 p1,
        Vector2 p2,
        Vector2 p3,
        float t)
    {
        float u = 1f - t;
        return p0 * (u * u * u) +
               p1 * (3f * u * u * t) +
               p2 * (3f * u * t * t) +
               p3 * (t * t * t);
    }

    private static float QuinticSmoothStep(float t)
    {
        t = Mathf.Clamp(t, 0f, 1f);
        return t * t * t * (10f + t * (-15f + 6f * t));
    }
}

internal static class TransferStationMotionPlanner
{
    public static bool TryBuild(
        Vector2 baseGlobal,
        Vector2 targetGlobal,
        Vector2 homeGlobal,
        Vector2 inlineStartGlobal,
        PlanarJointPose parkReference,
        int preferredBendSign,
        TransferStationMotionSettings settings,
        out TransferStationMotionPath path,
        out string error)
    {
        path = null;
        if (!settings.Geometry.IsValid ||
            !IsFinite(baseGlobal) ||
            !IsFinite(targetGlobal) ||
            !IsFinite(homeGlobal) ||
            !IsFinite(inlineStartGlobal))
        {
            error = "Station motion geometry contains invalid or non-finite data.";
            return false;
        }

        Vector2 motionDirection = targetGlobal - inlineStartGlobal;
        Vector2 radialDirection = homeGlobal - baseGlobal;
        if (motionDirection.LengthSquared() <= 0.000001f ||
            radialDirection.LengthSquared() <= 0.000001f)
        {
            error = "Home TCP and inline-start markers must define non-zero directions.";
            return false;
        }
        motionDirection = motionDirection.Normalized();
        radialDirection = radialDirection.Normalized();

        Vector2 targetOffset = targetGlobal - baseGlobal;
        bool centered =
            Mathf.Abs(Cross(motionDirection, targetOffset)) <=
            Mathf.Max(settings.CenterLineTolerance, 0f);
        float homeAngle = (centered ? motionDirection : radialDirection).Angle();
        PlanarIkResult homeResult = PlanarArmKinematics.Solve(
            settings.Geometry,
            homeGlobal,
            baseGlobal,
            homeAngle,
            parkReference,
            preferredBendSign,
            PlanarJointLimits.Unbounded,
            radialDirection,
            true);
        if (!homeResult.Success || homeResult.WasProjected)
        {
            error =
                $"Home pose must be exact; status={homeResult.Status}, " +
                $"projection={homeResult.ProjectionReason}.";
            return false;
        }

        if (homeResult.PositionResidual > settings.ResidualTolerance)
        {
            error =
                $"Home pose residual {homeResult.PositionResidual:F3} exceeds " +
                $"{settings.ResidualTolerance:F3}.";
            return false;
        }

        PlanarJointPose homeJoints = homeResult.Pose;
        int continuationBendSign = preferredBendSign;
        float homeRadius = (homeGlobal - baseGlobal).Length();
        float homeToolAngle = homeJoints.ToolAngle;
        List<TransferStationMotionPath.Segment> segments = new();

        if (centered)
        {
            float targetRadius = (targetGlobal - baseGlobal).Dot(radialDirection);
            if (!TryBuildJointSpaceRadialPath(
                settings.Geometry,
                baseGlobal,
                homeJoints,
                radialDirection,
                targetRadius,
                settings,
                out TransferJointSpaceRadialPath radialPath,
                out error))
            {
                error =
                    "Centered radial endpoint misses the requested station: " +
                    error;
                return false;
            }
            PlanarJointPose radialEnd = radialPath.EndJoints;
            Vector2 radialEndGlobal =
                radialPath.SampleByParameter(1f).TcpGlobal;
            continuationBendSign =
                PlanarArmKinematics.PhysicalBendSign(radialEnd.Theta2);
            if (radialEndGlobal.DistanceTo(targetGlobal) > settings.ResidualTolerance)
            {
                error =
                    $"Centered radial endpoint misses the station by " +
                    $"{radialEndGlobal.DistanceTo(targetGlobal):F3}.";
                return false;
            }

            segments.Add(new TransferStationMotionPath.Segment(
                homeGlobal,
                radialEndGlobal,
                homeToolAngle,
                homeToolAngle,
                TransferMotionSegmentKind.Centered,
                homeJoints,
                radialEnd,
                settings.Geometry,
                baseGlobal));
        }
        else
        {
            Vector2 inlineOffset = inlineStartGlobal - baseGlobal;
            float inlineRadius = inlineOffset.Length();
            float inlineProjection = inlineOffset.Dot(radialDirection);
            float clearance = Mathf.Max(settings.RadialClearance, 0f);
            float radialUpper = Mathf.Max(homeRadius + clearance, inlineRadius - 0.001f);
            float reachableRadius = Mathf.Clamp(
                inlineProjection,
                homeRadius + clearance,
                radialUpper);
            float trim = Mathf.Min(
                Mathf.Max(settings.TransitionTrimDistance, 0f),
                Mathf.Max(0f, reachableRadius - (homeRadius + clearance)));
            float radialTarget = SmoothRadialTargetRadius(
                reachableRadius,
                reachableRadius - trim,
                homeRadius + clearance,
                settings.Geometry.ToolLocalOffset.Length(),
                settings.WristSingularityMargin);
            if (!TryBuildJointSpaceRadialPath(
                settings.Geometry,
                baseGlobal,
                homeJoints,
                radialDirection,
                radialTarget,
                settings,
                out TransferJointSpaceRadialPath radialPath,
                out error))
            {
                error = $"Offset radial path: {error}";
                return false;
            }
            PlanarJointPose radialEnd = radialPath.EndJoints;
            Vector2 radialEndGlobal =
                radialPath.SampleByParameter(1f).TcpGlobal;
            continuationBendSign =
                PlanarArmKinematics.PhysicalBendSign(radialEnd.Theta2);
            segments.Add(new TransferStationMotionPath.Segment(
                homeGlobal,
                radialEndGlobal,
                homeToolAngle,
                homeToolAngle,
                TransferMotionSegmentKind.Radial,
                homeJoints,
                radialEnd,
                settings.Geometry,
                baseGlobal));

            Vector2 radialTangent = SafeNormalize(
                radialEndGlobal - homeGlobal,
                radialDirection);
            BuildBezierControls(
                radialEndGlobal,
                inlineStartGlobal,
                radialTangent,
                motionDirection,
                settings.BezierHandleRatio,
                out Vector2 controlA,
                out Vector2 controlB);
            segments.Add(new TransferStationMotionPath.Segment(
                radialEndGlobal,
                controlA,
                controlB,
                inlineStartGlobal,
                homeToolAngle,
                motionDirection.Angle(),
                TransferMotionSegmentKind.Transition,
                true));
            segments.Add(new TransferStationMotionPath.Segment(
                inlineStartGlobal,
                inlineStartGlobal,
                targetGlobal,
                targetGlobal,
                motionDirection.Angle(),
                motionDirection.Angle(),
                TransferMotionSegmentKind.Inline,
                false));
        }

        path = new TransferStationMotionPath(
            segments,
            baseGlobal,
            targetGlobal,
            homeGlobal,
            inlineStartGlobal,
            motionDirection,
            centered,
            homeJoints,
            continuationBendSign);
        if (!ValidatePath(
                path,
                parkReference,
                continuationBendSign,
                settings,
                out error))
        {
            path = null;
            return false;
        }

        error = string.Empty;
        return true;
    }

    private static bool ValidatePath(
        TransferStationMotionPath path,
        PlanarJointPose reference,
        int preferredBendSign,
        TransferStationMotionSettings settings,
        out string error)
    {
        int samples = Mathf.Max(settings.ValidationSamples, 2);
        PlanarJointPose previous = reference;
        for (int i = 0; i <= samples; i++)
        {
            TransferStationMotionSample sample = path.Sample(i / (float)samples);
            PlanarJointPose pose;
            float residual;
            if (sample.HasJointPose)
            {
                pose = sample.Joints;
                residual = PlanarArmKinematics.Forward(
                    settings.Geometry,
                    pose,
                    path.BaseGlobal).DistanceTo(sample.TcpGlobal);
            }
            else
            {
                PlanarIkResult result = PlanarArmKinematics.Solve(
                    settings.Geometry,
                    sample.TcpGlobal,
                    path.BaseGlobal,
                    sample.ToolAngle,
                    previous,
                    preferredBendSign,
                    PlanarJointLimits.Unbounded,
                    path.MotionDirection,
                    true);
                if (!result.Success || result.WasProjected)
                {
                    error =
                        $"Generated {sample.Kind} path is not exactly reachable at " +
                        $"sample {i}/{samples}; status={result.Status}.";
                    return false;
                }
                pose = result.Pose;
                residual = result.PositionResidual;
            }

            if (!IsFinite(pose) || residual > settings.ResidualTolerance)
            {
                error =
                    $"Generated {sample.Kind} path residual {residual:F3} is invalid " +
                    $"at sample {i}/{samples}.";
                return false;
            }

            if (i > 0 &&
                (Mathf.Abs(pose.Theta1 - previous.Theta1) > settings.JointStepLimit ||
                 Mathf.Abs(pose.Theta2 - previous.Theta2) > settings.JointStepLimit ||
                 Mathf.Abs(pose.Theta3 - previous.Theta3) > settings.JointStepLimit))
            {
                error =
                    $"Generated {sample.Kind} path changes IK branch at sample " +
                    $"{i}/{samples}.";
                return false;
            }

            previous = pose;
        }

        error = string.Empty;
        return true;
    }

    private static bool TryBuildJointSpaceRadialPath(
        PlanarArmGeometry geometry,
        Vector2 baseGlobal,
        PlanarJointPose home,
        Vector2 radialDirection,
        float targetRadius,
        TransferStationMotionSettings settings,
        out TransferJointSpaceRadialPath path,
        out string error)
    {
        float singularEnter = Mathf.Max(
            geometry.ReachEpsilon,
            0.001f);
        var radialSettings = new TransferJointSpaceRadialSettings(
            Mathf.Max(settings.ResidualTolerance * 0.1f, 0.001f),
            Mathf.DegToRad(0.25f),
            Mathf.Max(settings.ResidualTolerance, 0.001f),
            Mathf.Max(settings.ResidualTolerance, 0.001f),
            settings.MaxRadialJointTravel,
            Mathf.Max(settings.ValidationSamples * 8, 480),
            Mathf.Max(settings.ValidationSamples, 160),
            Mathf.Max(settings.ValidationSamples, 192),
            singularEnter,
            singularEnter +
            Mathf.Max(settings.WristSingularityMargin, 0.001f),
            false,
            PlanarJointLimits.Unbounded);
        return TransferJointSpaceRadialPlanner.TryCreateForTargetTcpRadius(
            geometry,
            baseGlobal,
            home,
            radialDirection,
            radialDirection,
            targetRadius,
            TransferJointSpaceRadialTravelDirection.Shortest,
            radialSettings,
            out path,
            out error);
    }

    private static float SmoothRadialTargetRadius(
        float reachableRadius,
        float requestedRadius,
        float minimumRadius,
        float toolRadius,
        float singularityMargin)
    {
        float margin = Mathf.Max(singularityMargin, 0f);
        float beforeSingularity = Mathf.Max(minimumRadius, toolRadius - margin);
        float afterSingularity = toolRadius + margin;
        float radius = Mathf.Clamp(requestedRadius, minimumRadius, reachableRadius);
        if (reachableRadius > toolRadius)
        {
            float bestAvailableAfterSingularity =
                Mathf.Min(afterSingularity, reachableRadius);
            return Mathf.Clamp(
                Mathf.Max(radius, bestAvailableAfterSingularity),
                minimumRadius,
                reachableRadius);
        }
        if (radius > beforeSingularity && radius < afterSingularity)
            return Mathf.Clamp(beforeSingularity, minimumRadius, reachableRadius);
        return radius;
    }

    private static void BuildBezierControls(
        Vector2 a,
        Vector2 b,
        Vector2 tangentA,
        Vector2 tangentB,
        float handleRatio,
        out Vector2 controlA,
        out Vector2 controlB)
    {
        float chord = a.DistanceTo(b);
        if (chord <= 0.001f)
        {
            controlA = a;
            controlB = b;
            return;
        }

        tangentA = SafeNormalize(tangentA, b - a);
        tangentB = SafeNormalize(tangentB, b - a);
        float handle = Mathf.Min(
            chord * Mathf.Clamp(handleRatio, 0.15f, 0.75f),
            chord * 0.62f);
        controlA = a + tangentA * handle;
        controlB = b - tangentB * handle;
    }

    private static Vector2 SafeNormalize(Vector2 value, Vector2 fallback)
    {
        if (value.LengthSquared() > 0.000001f)
            return value.Normalized();
        if (fallback.LengthSquared() > 0.000001f)
            return fallback.Normalized();
        return Vector2.Right;
    }

    private static float Cross(Vector2 a, Vector2 b)
    {
        return a.X * b.Y - a.Y * b.X;
    }

    private static bool IsFinite(Vector2 value)
    {
        return float.IsFinite(value.X) && float.IsFinite(value.Y);
    }

    private static bool IsFinite(PlanarJointPose pose)
    {
        return float.IsFinite(pose.Theta1) &&
               float.IsFinite(pose.Theta2) &&
               float.IsFinite(pose.Theta3);
    }
}
