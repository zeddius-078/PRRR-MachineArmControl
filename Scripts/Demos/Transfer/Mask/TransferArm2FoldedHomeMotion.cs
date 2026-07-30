using Godot;
using System;

public enum TransferArm2FoldedHomeSegment
{
    SourceFoldThrough,
    Rotation,
    TargetFoldThrough
}

public readonly struct TransferArm2FoldedHomeSample
{
    public TransferArm2FoldedHomeSegment Segment { get; }
    public float SegmentProgress { get; }
    public PlanarJointPose Joints { get; }
    public Vector2 WristGlobal { get; }
    public Vector2 TcpGlobal { get; }
    public Vector2 ToolDirection { get; }
    public float SignedWristDistance { get; }
    public TransferWristTopologyRegion Topology { get; }

    public TransferArm2FoldedHomeSample(
        TransferArm2FoldedHomeSegment segment,
        float segmentProgress,
        PlanarJointPose joints,
        Vector2 wristGlobal,
        Vector2 tcpGlobal,
        Vector2 toolDirection,
        float signedWristDistance,
        TransferWristTopologyRegion topology)
    {
        Segment = segment;
        SegmentProgress = segmentProgress;
        Joints = joints;
        WristGlobal = wristGlobal;
        TcpGlobal = tcpGlobal;
        ToolDirection = toolDirection;
        SignedWristDistance = signedWristDistance;
        Topology = topology;
    }
}

/// <summary>
/// Pure Arm2 home-transfer sequence:
/// Front action zero -> explicit fold-through -> rear J2-only rotation ->
/// reverse fold-through -> Front action zero.
/// </summary>
public sealed class TransferArm2FoldedHomeMotion
{
    public PlanarArmGeometry Geometry { get; }
    public Vector2 BaseGlobal { get; }
    public float SourceAngle { get; }
    public float TargetAngle { get; }
    public float RotationAngleDelta { get; }
    public TransferJointSpaceRadialPath SourceFoldThrough { get; }
    public TransferJointSpaceRadialPath TargetFrontToRearPath { get; }
    public ArcLengthMotionProfile SourceFoldProfile { get; }
    public ArcLengthMotionProfile RotationProfile { get; }
    public ArcLengthMotionProfile TargetFoldProfile { get; }
    public float Duration { get; }
    public PlanarJointPose SourceRearJoints =>
        SourceFoldThrough.EndJoints;
    public PlanarJointPose TargetRearJoints =>
        TargetFrontToRearPath.EndJoints;
    public PlanarJointPose TargetFrontJoints =>
        TargetFrontToRearPath.StartJoints;

    private TransferArm2FoldedHomeMotion(
        PlanarArmGeometry geometry,
        Vector2 baseGlobal,
        float sourceAngle,
        float targetAngle,
        float rotationAngleDelta,
        TransferJointSpaceRadialPath sourceFoldThrough,
        TransferJointSpaceRadialPath targetFrontToRearPath,
        ArcLengthMotionProfile sourceFoldProfile,
        ArcLengthMotionProfile rotationProfile,
        ArcLengthMotionProfile targetFoldProfile)
    {
        Geometry = geometry;
        BaseGlobal = baseGlobal;
        SourceAngle = sourceAngle;
        TargetAngle = targetAngle;
        RotationAngleDelta = rotationAngleDelta;
        SourceFoldThrough = sourceFoldThrough;
        TargetFrontToRearPath = targetFrontToRearPath;
        SourceFoldProfile = sourceFoldProfile;
        RotationProfile = rotationProfile;
        TargetFoldProfile = targetFoldProfile;
        Duration =
            sourceFoldProfile.Duration +
            rotationProfile.Duration +
            targetFoldProfile.Duration;
    }

    public static bool TryCreate(
        TransferActionZeroSolution frontActionZero,
        Vector2 baseGlobal,
        float sourceAngle,
        float targetAngle,
        float jointSpeedRadiansPerSecond,
        float rampDuration,
        TransferJointSpaceRadialSettings foldSettings,
        out TransferArm2FoldedHomeMotion motion,
        out string error)
    {
        return TryCreate(
            frontActionZero,
            baseGlobal,
            sourceAngle,
            targetAngle,
            jointSpeedRadiansPerSecond,
            rampDuration,
            foldSettings,
            null,
            out motion,
            out error);
    }

    public static bool TryCreate(
        TransferActionZeroSolution frontActionZero,
        Vector2 baseGlobal,
        float sourceAngle,
        float targetAngle,
        float jointSpeedRadiansPerSecond,
        float rampDuration,
        TransferJointSpaceRadialSettings foldSettings,
        PlanarJointPose? sourceReferenceJoints,
        out TransferArm2FoldedHomeMotion motion,
        out string error)
    {
        motion = null;
        if (!frontActionZero.Geometry.IsValid ||
            !IsFinite(baseGlobal) ||
            !float.IsFinite(sourceAngle) ||
            !float.IsFinite(targetAngle) ||
            !float.IsFinite(jointSpeedRadiansPerSecond) ||
            jointSpeedRadiansPerSecond <= 0f ||
            !float.IsFinite(rampDuration) ||
            rampDuration <= 0f ||
            frontActionZero.WristSide !=
            TransferActionZeroWristSide.Front)
        {
            error =
                "[PlannedFoldThroughViolation] Arm2 folded home input is invalid " +
                "or its compatibility Action Zero is not Front.";
            return false;
        }

        float localToolAngle =
            frontActionZero.LocalToolDirection.Angle();
        PlanarJointPose sourceFrontCanonical = RotatePose(
            frontActionZero.LocalJointPose,
            sourceAngle - localToolAngle);
        PlanarJointPose sourceFront = sourceReferenceJoints.HasValue
            ? UnwrapPoseNear(
                sourceReferenceJoints.Value,
                sourceFrontCanonical)
            : sourceFrontCanonical;
        Vector2 sourceDirection = Vector2.FromAngle(sourceAngle);
        TransferJointSpaceRadialTravelDirection foldDirection =
            sourceFront.Theta2 < 0f
                ? TransferJointSpaceRadialTravelDirection.Positive
                : TransferJointSpaceRadialTravelDirection.Negative;
        if (!TransferJointSpaceRadialPlanner
                .TryCreateForTargetSignedWristDistance(
                    frontActionZero.Geometry,
                    baseGlobal,
                    sourceFront,
                    sourceDirection,
                    sourceDirection,
                    -frontActionZero.WristDistance,
                    foldDirection,
                    foldSettings,
                    out TransferJointSpaceRadialPath sourceFold,
                    out string sourceError))
        {
            error =
                "[PlannedFoldThroughViolation] Source fold-through failed: " +
                sourceError;
            return false;
        }

        float rotationDelta = Mathf.Wrap(
            targetAngle - sourceAngle,
            -Mathf.Pi,
            Mathf.Pi);
        if (Mathf.Abs(rotationDelta) <= 0.000001f)
        {
            error =
                "[PlannedFoldThroughViolation] Source and target radial axes " +
                "must define a non-zero chamber rotation.";
            return false;
        }

        PlanarJointPose expectedTargetFront = new(
            sourceFront.Theta1 + rotationDelta,
            sourceFront.Theta2,
            sourceFront.Theta3);
        PlanarJointPose targetFrontCanonical = RotatePose(
            frontActionZero.LocalJointPose,
            targetAngle - localToolAngle);
        PlanarJointPose targetFront = new(
            PlanarArmKinematics.UnwrapNear(
                expectedTargetFront.Theta1,
                targetFrontCanonical.Theta1),
            PlanarArmKinematics.UnwrapNear(
                expectedTargetFront.Theta2,
                targetFrontCanonical.Theta2),
            PlanarArmKinematics.UnwrapNear(
                expectedTargetFront.Theta3,
                targetFrontCanonical.Theta3));
        Vector2 targetDirection = Vector2.FromAngle(targetAngle);
        if (!TransferJointSpaceRadialPlanner
                .TryCreateForTargetSignedWristDistance(
                    frontActionZero.Geometry,
                    baseGlobal,
                    targetFront,
                    targetDirection,
                    targetDirection,
                    -frontActionZero.WristDistance,
                    foldDirection,
                    foldSettings,
                    out TransferJointSpaceRadialPath targetFold,
                    out string targetError))
        {
            error =
                "[PlannedFoldThroughViolation] Target fold-through failed: " +
                targetError;
            return false;
        }

        PlanarJointPose expectedTargetRear = new(
            sourceFold.EndJoints.Theta1 + rotationDelta,
            sourceFold.EndJoints.Theta2,
            sourceFold.EndJoints.Theta3);
        if (MaximumJointDifference(
                expectedTargetRear,
                targetFold.EndJoints) >
            Mathf.Max(
                foldSettings.AlignmentToleranceRadians,
                0.0001f))
        {
            error =
                "[PlannedFoldThroughViolation] J2-only rear rotation does not " +
                "meet the target rear FoldThrough endpoint.";
            return false;
        }

        if (!ArcLengthMotionProfile.TryCreate(
                sourceFold.MaximumJointTravelRadians,
                jointSpeedRadiansPerSecond,
                rampDuration,
                out ArcLengthMotionProfile sourceProfile,
                out string sourceTimingError))
        {
            error =
                "[PlannedFoldThroughViolation] Motion timing is invalid: " +
                $"source={sourceTimingError}.";
            return false;
        }

        if (!ArcLengthMotionProfile.TryCreate(
                Mathf.Abs(rotationDelta),
                jointSpeedRadiansPerSecond,
                rampDuration,
                out ArcLengthMotionProfile rotationProfile,
                out string rotationTimingError))
        {
            error =
                "[PlannedFoldThroughViolation] Motion timing is invalid: " +
                $"rotation={rotationTimingError}.";
            return false;
        }

        if (!ArcLengthMotionProfile.TryCreate(
                targetFold.MaximumJointTravelRadians,
                jointSpeedRadiansPerSecond,
                rampDuration,
                out ArcLengthMotionProfile targetProfile,
                out string targetTimingError))
        {
            error =
                "[PlannedFoldThroughViolation] Motion timing is invalid: " +
                $"target={targetTimingError}.";
            return false;
        }

        motion = new TransferArm2FoldedHomeMotion(
            frontActionZero.Geometry,
            baseGlobal,
            sourceAngle,
            targetAngle,
            rotationDelta,
            sourceFold,
            targetFold,
            sourceProfile,
            rotationProfile,
            targetProfile);
        error = string.Empty;
        return true;
    }

    public TransferArm2FoldedHomeSample SampleAtElapsed(float elapsed)
    {
        float clamped = Mathf.Clamp(elapsed, 0f, Duration);
        if (clamped <= SourceFoldProfile.Duration)
        {
            float progress =
                SourceFoldProfile.NormalizedDistanceAtElapsed(clamped);
            return FromRadial(
                TransferArm2FoldedHomeSegment.SourceFoldThrough,
                progress,
                SourceFoldThrough.SampleByParameter(progress));
        }

        clamped -= SourceFoldProfile.Duration;
        if (clamped <= RotationProfile.Duration)
        {
            float progress =
                RotationProfile.NormalizedDistanceAtElapsed(clamped);
            PlanarJointPose joints = new(
                SourceRearJoints.Theta1 +
                RotationAngleDelta * progress,
                SourceRearJoints.Theta2,
                SourceRearJoints.Theta3);
            Vector2 direction = Vector2.FromAngle(
                SourceAngle + RotationAngleDelta * progress);
            return FromPose(
                TransferArm2FoldedHomeSegment.Rotation,
                progress,
                joints,
                direction);
        }

        clamped -= RotationProfile.Duration;
        float targetProgress =
            TargetFoldProfile.NormalizedDistanceAtElapsed(clamped);
        return FromRadial(
            TransferArm2FoldedHomeSegment.TargetFoldThrough,
            targetProgress,
            TargetFrontToRearPath.SampleByParameter(
                1f - targetProgress));
    }

    private TransferArm2FoldedHomeSample FromPose(
        TransferArm2FoldedHomeSegment segment,
        float progress,
        PlanarJointPose joints,
        Vector2 direction)
    {
        Vector2 wrist = PlanarArmKinematics.WristPosition(
            Geometry,
            joints,
            BaseGlobal);
        Vector2 tcp = PlanarArmKinematics.Forward(
            Geometry,
            joints,
            BaseGlobal);
        Vector2 wristFromBase = wrist - BaseGlobal;
        float signed = wristFromBase.Dot(direction);
        float distance = wristFromBase.Length();
        TransferWristTopologyRegion topology =
            distance <= SourceFoldThrough.SingularEnterDistance
                ? TransferWristTopologyRegion.Singular
                : signed >= 0f
                    ? TransferWristTopologyRegion.Front
                    : TransferWristTopologyRegion.Rear;
        return new TransferArm2FoldedHomeSample(
            segment,
            progress,
            joints,
            wrist,
            tcp,
            direction,
            signed,
            topology);
    }

    private static TransferArm2FoldedHomeSample FromRadial(
        TransferArm2FoldedHomeSegment segment,
        float progress,
        TransferJointSpaceRadialSample sample)
    {
        return new TransferArm2FoldedHomeSample(
            segment,
            progress,
            sample.Joints,
            sample.WristGlobal,
            sample.TcpGlobal,
            Vector2.FromAngle(sample.Joints.ToolAngle),
            sample.SignedWristDistance,
            sample.Topology);
    }

    private static PlanarJointPose RotatePose(
        PlanarJointPose pose,
        float rotation)
    {
        return new PlanarJointPose(
            pose.Theta1 + rotation,
            pose.Theta2,
            pose.Theta3);
    }

    private static PlanarJointPose UnwrapPoseNear(
        PlanarJointPose reference,
        PlanarJointPose pose)
    {
        return new PlanarJointPose(
            PlanarArmKinematics.UnwrapNear(
                reference.Theta1,
                pose.Theta1),
            PlanarArmKinematics.UnwrapNear(
                reference.Theta2,
                pose.Theta2),
            PlanarArmKinematics.UnwrapNear(
                reference.Theta3,
                pose.Theta3));
    }

    private static float MaximumJointDifference(
        PlanarJointPose a,
        PlanarJointPose b)
    {
        return Mathf.Max(
            Mathf.Abs(a.Theta1 - b.Theta1),
            Mathf.Max(
                Mathf.Abs(a.Theta2 - b.Theta2),
                Mathf.Abs(a.Theta3 - b.Theta3)));
    }

    private static bool IsFinite(Vector2 value)
    {
        return float.IsFinite(value.X) &&
               float.IsFinite(value.Y);
    }
}
