using Godot;

internal readonly struct TransferArm1ActionZeroPlan
{
    public Vector2 SourceMover { get; }
    public Vector2 TargetMover { get; }
    public float SourceJ2 { get; }
    public float TargetJ2 { get; }
    public float FixedJ3 { get; }
    public float FixedJ4 { get; }
    public bool HasBaseTranslation { get; }
    public float BaseDistance { get; }
    public float Joint2Travel { get; }
    public float Duration { get; }

    private TransferArm1ActionZeroPlan(
        Vector2 sourceMover,
        Vector2 targetMover,
        float sourceJ2,
        float targetJ2,
        float fixedJ3,
        float fixedJ4,
        float duration)
    {
        SourceMover = sourceMover;
        TargetMover = targetMover;
        SourceJ2 = sourceJ2;
        TargetJ2 = targetJ2;
        FixedJ3 = fixedJ3;
        FixedJ4 = fixedJ4;
        BaseDistance = sourceMover.DistanceTo(targetMover);
        Joint2Travel = Mathf.Abs(targetJ2 - sourceJ2);
        HasBaseTranslation = BaseDistance > 0.0001f;
        Duration = duration;
    }

    public Vector2 SampleMover(float normalizedT)
    {
        return SourceMover.Lerp(TargetMover, Mathf.Clamp(normalizedT, 0f, 1f));
    }

    public PlanarJointPose SampleJoints(float normalizedT)
    {
        float t = Mathf.Clamp(normalizedT, 0f, 1f);
        return new PlanarJointPose(
            Mathf.Lerp(SourceJ2, TargetJ2, t),
            FixedJ3,
            FixedJ4);
    }

    public static bool TryCreateFixedBase(
        Vector2 baseGlobal,
        PlanarJointPose sourceActionZero,
        PlanarJointPose targetActionZero,
        PlanarJointPose canonicalReference,
        float jointTolerance,
        float joint2Speed,
        out TransferArm1ActionZeroPlan plan,
        out string error)
    {
        return TryCreate(
            baseGlobal,
            baseGlobal,
            sourceActionZero,
            targetActionZero,
            canonicalReference,
            jointTolerance,
            1f,
            0f,
            joint2Speed,
            out plan,
            out error);
    }

    public static bool TryCreate(
        Vector2 sourceMover,
        Vector2 targetMover,
        PlanarJointPose sourceActionZero,
        PlanarJointPose targetActionZero,
        PlanarJointPose canonicalReference,
        float jointTolerance,
        float baseAxisLength,
        float fullAxisDuration,
        float joint2Speed,
        out TransferArm1ActionZeroPlan plan,
        out string error)
    {
        plan = default;
        if (!IsFinite(sourceMover) ||
            !IsFinite(targetMover) ||
            !IsFinite(sourceActionZero) ||
            !IsFinite(targetActionZero) ||
            !IsFinite(canonicalReference))
        {
            error = "Action-zero transfer inputs must be finite.";
            return false;
        }

        float tolerance = Mathf.Max(jointTolerance, 0f);
        if (!MatchesCanonical(
                sourceActionZero.Theta2,
                canonicalReference.Theta2,
                tolerance))
        {
            error =
                $"Source Joint3 differs from canonical by " +
                $"{Mathf.RadToDeg(Mathf.Abs(Mathf.AngleDifference(sourceActionZero.Theta2, canonicalReference.Theta2))):F3}deg.";
            return false;
        }

        if (!MatchesCanonical(
                targetActionZero.Theta2,
                canonicalReference.Theta2,
                tolerance))
        {
            error =
                $"Target Joint3 differs from canonical by " +
                $"{Mathf.RadToDeg(Mathf.Abs(Mathf.AngleDifference(targetActionZero.Theta2, canonicalReference.Theta2))):F3}deg.";
            return false;
        }

        if (!MatchesCanonical(
                sourceActionZero.Theta3,
                canonicalReference.Theta3,
                tolerance))
        {
            error =
                $"Source Joint4 differs from canonical by " +
                $"{Mathf.RadToDeg(Mathf.Abs(Mathf.AngleDifference(sourceActionZero.Theta3, canonicalReference.Theta3))):F3}deg.";
            return false;
        }

        if (!MatchesCanonical(
                targetActionZero.Theta3,
                canonicalReference.Theta3,
                tolerance))
        {
            error =
                $"Target Joint4 differs from canonical by " +
                $"{Mathf.RadToDeg(Mathf.Abs(Mathf.AngleDifference(targetActionZero.Theta3, canonicalReference.Theta3))):F3}deg.";
            return false;
        }

        if (!float.IsFinite(baseAxisLength) || baseAxisLength <= 0.0001f)
        {
            error = "Arm1 base axis length must be finite and non-zero.";
            return false;
        }

        if (!float.IsFinite(fullAxisDuration) || fullAxisDuration < 0f)
        {
            error = "Full-axis translation duration must be finite and non-negative.";
            return false;
        }

        if (!float.IsFinite(joint2Speed) || joint2Speed <= 0f)
        {
            error = "Joint2 speed must be finite and positive.";
            return false;
        }

        float baseDistance = sourceMover.DistanceTo(targetMover);
        if (baseDistance > baseAxisLength + 0.001f)
        {
            error =
                $"Requested base translation {baseDistance:F3} exceeds " +
                $"calibrated axis length {baseAxisLength:F3}.";
            return false;
        }

        float sourceJ2 = sourceActionZero.Theta1;
        float targetJ2 = PlanarArmKinematics.UnwrapNear(
            sourceJ2,
            targetActionZero.Theta1);
        float fixedJ3 = PlanarArmKinematics.UnwrapNear(
            sourceActionZero.Theta2,
            canonicalReference.Theta2);
        float fixedJ4 = PlanarArmKinematics.UnwrapNear(
            sourceActionZero.Theta3,
            canonicalReference.Theta3);
        float translationDuration =
            fullAxisDuration *
            Mathf.Clamp(baseDistance / baseAxisLength, 0f, 1f);
        float rotationDuration = Mathf.Abs(targetJ2 - sourceJ2) / joint2Speed;
        float duration = Mathf.Max(translationDuration, rotationDuration);

        plan = new TransferArm1ActionZeroPlan(
            sourceMover,
            targetMover,
            sourceJ2,
            targetJ2,
            fixedJ3,
            fixedJ4,
            duration);
        error = string.Empty;
        return true;
    }

    private static bool MatchesCanonical(
        float value,
        float canonical,
        float tolerance)
    {
        return Mathf.Abs(Mathf.AngleDifference(value, canonical)) <= tolerance;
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
