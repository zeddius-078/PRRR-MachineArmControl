using Godot;
using System;

/// <summary>
/// 平面晶圆机械臂的几何参数。
/// 两段主臂负责到达腕点，ToolLocalOffset 从 Joint4 指向实际取片点。
/// </summary>
public readonly struct PlanarArmGeometry
{
    public float Link1Length { get; }
    public float Link2Length { get; }
    public Vector2 ToolLocalOffset { get; }
    public float ReachEpsilon { get; }

    public PlanarArmGeometry(float link1Length, float link2Length, Vector2 toolLocalOffset, float reachEpsilon = 0.5f)
    {
        Link1Length = link1Length;
        Link2Length = link2Length;
        ToolLocalOffset = toolLocalOffset;
        ReachEpsilon = reachEpsilon;
    }

    public bool IsValid =>
        float.IsFinite(Link1Length) && Link1Length > 0f &&
        float.IsFinite(Link2Length) && Link2Length > 0f &&
        float.IsFinite(ToolLocalOffset.X) && float.IsFinite(ToolLocalOffset.Y) &&
        float.IsFinite(ReachEpsilon) && ReachEpsilon >= 0f &&
        MinWristReach <= MaxWristReach;

    public float MinWristReach => Mathf.Abs(Link1Length - Link2Length) + ReachEpsilon;
    public float MaxWristReach => Link1Length + Link2Length - ReachEpsilon;
}

public readonly struct PlanarJointPose
{
    public static PlanarJointPose Zero => new(0f, 0f, 0f);

    public float Theta1 { get; }
    public float Theta2 { get; }
    public float Theta3 { get; }
    public float ToolAngle => Theta1 + Theta2 + Theta3;

    public PlanarJointPose(float theta1, float theta2, float theta3)
    {
        Theta1 = theta1;
        Theta2 = theta2;
        Theta3 = theta3;
    }
}

/// <summary>三个旋转关节的硬限位。Unbounded 仅用于明确允许连续旋转的仿真。</summary>
public readonly struct PlanarJointLimits
{
    public static PlanarJointLimits Unbounded => new(false, 0f, 0f, 0f, 0f, 0f, 0f);

    public bool Enabled { get; }
    public float Theta1Min { get; }
    public float Theta1Max { get; }
    public float Theta2Min { get; }
    public float Theta2Max { get; }
    public float Theta3Min { get; }
    public float Theta3Max { get; }

    public PlanarJointLimits(
        float theta1Min, float theta1Max,
        float theta2Min, float theta2Max,
        float theta3Min, float theta3Max)
        : this(true, theta1Min, theta1Max, theta2Min, theta2Max, theta3Min, theta3Max)
    {
    }

    private PlanarJointLimits(
        bool enabled,
        float theta1Min, float theta1Max,
        float theta2Min, float theta2Max,
        float theta3Min, float theta3Max)
    {
        Enabled = enabled;
        Theta1Min = theta1Min;
        Theta1Max = theta1Max;
        Theta2Min = theta2Min;
        Theta2Max = theta2Max;
        Theta3Min = theta3Min;
        Theta3Max = theta3Max;
    }

    public static PlanarJointLimits Symmetric(float absoluteLimit)
    {
        float limit = Mathf.Abs(absoluteLimit);
        return new PlanarJointLimits(-limit, limit, -limit, limit, -limit, limit);
    }

    public bool Contains(PlanarJointPose pose, float tolerance = 0.00001f)
    {
        if (!Enabled)
            return true;

        return pose.Theta1 >= Theta1Min - tolerance && pose.Theta1 <= Theta1Max + tolerance &&
               pose.Theta2 >= Theta2Min - tolerance && pose.Theta2 <= Theta2Max + tolerance &&
               pose.Theta3 >= Theta3Min - tolerance && pose.Theta3 <= Theta3Max + tolerance;
    }
}

public enum PlanarIkStatus
{
    Exact,
    Projected,
    JointLimitViolation,
    InvalidInput
}

public enum PlanarIkProjectionReason
{
    None,
    OuterReach,
    InnerReach,
    DegenerateDirection
}

public readonly struct PlanarIkResult
{
    public PlanarIkStatus Status { get; }
    public PlanarIkProjectionReason ProjectionReason { get; }
    public Vector2 RequestedTarget { get; }
    public Vector2 EffectiveTarget { get; }
    public PlanarJointPose Pose { get; }
    public float ProjectionResidual { get; }
    public float PositionResidual { get; }
    public int PhysicalBendSign { get; }
    public bool Success => Status is PlanarIkStatus.Exact or PlanarIkStatus.Projected;
    public bool WasProjected => Status == PlanarIkStatus.Projected;

    public PlanarIkResult(
        PlanarIkStatus status,
        PlanarIkProjectionReason projectionReason,
        Vector2 requestedTarget,
        Vector2 effectiveTarget,
        PlanarJointPose pose,
        float projectionResidual,
        float positionResidual,
        int physicalBendSign)
    {
        Status = status;
        ProjectionReason = projectionReason;
        RequestedTarget = requestedTarget;
        EffectiveTarget = effectiveTarget;
        Pose = pose;
        ProjectionResidual = projectionResidual;
        PositionResidual = positionResidual;
        PhysicalBendSign = physicalBendSign;
    }
}

public readonly struct PlanarSceneGeometryValidation
{
    public bool IsValid { get; }
    public PlanarArmGeometry MeasuredGeometry { get; }
    public float Link1Error { get; }
    public float Link2Error { get; }
    public float ToolOffsetError { get; }

    public PlanarSceneGeometryValidation(
        bool isValid,
        PlanarArmGeometry measuredGeometry,
        float link1Error,
        float link2Error,
        float toolOffsetError)
    {
        IsValid = isValid;
        MeasuredGeometry = measuredGeometry;
        Link1Error = link1Error;
        Link2Error = link2Error;
        ToolOffsetError = toolOffsetError;
    }

    public override string ToString() =>
        $"valid={IsValid}, errors=(L1:{Link1Error:F3}, L2:{Link2Error:F3}, tool:{ToolOffsetError:F3}), " +
        $"measured=(L1:{MeasuredGeometry.Link1Length:F3}, L2:{MeasuredGeometry.Link2Length:F3}, tool:{MeasuredGeometry.ToolLocalOffset})";
}

/// <summary>
/// 无状态的平面 2R 腕点 + 第三旋转关节工具姿态运动学。
/// Godot 场景和 headless 测试均通过此处获得同一数学结果。
/// </summary>
public static class PlanarArmKinematics
{
    private const float ScoreTieBreak = 0.01f;
    private const int EquivalentTurns = 2;

    public static Vector2 Forward(PlanarArmGeometry geometry, PlanarJointPose pose, Vector2 basePosition)
    {
        Vector2 joint3 = basePosition + AngleVector(pose.Theta1) * geometry.Link1Length;
        Vector2 joint4 = joint3 + AngleVector(pose.Theta1 + pose.Theta2) * geometry.Link2Length;
        return joint4 + Rotate(geometry.ToolLocalOffset, pose.ToolAngle);
    }

    public static Vector2 WristPosition(PlanarArmGeometry geometry, PlanarJointPose pose, Vector2 basePosition)
    {
        Vector2 joint3 = basePosition + AngleVector(pose.Theta1) * geometry.Link1Length;
        return joint3 + AngleVector(pose.Theta1 + pose.Theta2) * geometry.Link2Length;
    }

    public static PlanarIkResult Solve(
        PlanarArmGeometry geometry,
        Vector2 requestedTarget,
        Vector2 basePosition,
        float toolAngle,
        PlanarJointPose reference,
        int preferredBendSign,
        PlanarJointLimits limits,
        Vector2 fallbackDirection = default,
        bool forcePreferredBend = false)
    {
        if (!geometry.IsValid ||
            !IsFinite(requestedTarget) ||
            !IsFinite(basePosition) ||
            !float.IsFinite(toolAngle))
        {
            return new PlanarIkResult(
                PlanarIkStatus.InvalidInput,
                PlanarIkProjectionReason.None,
                requestedTarget,
                requestedTarget,
                reference,
                0f,
                float.PositiveInfinity,
                PhysicalBendSign(reference.Theta2));
        }

        Vector2 rotatedToolOffset = Rotate(geometry.ToolLocalOffset, toolAngle);
        Vector2 requestedWristOffset = requestedTarget - rotatedToolOffset - basePosition;
        float requestedDistance = requestedWristOffset.Length();
        if (!IsFinite(rotatedToolOffset) || !IsFinite(requestedWristOffset) || !float.IsFinite(requestedDistance))
        {
            return new PlanarIkResult(
                PlanarIkStatus.InvalidInput,
                PlanarIkProjectionReason.None,
                requestedTarget,
                requestedTarget,
                reference,
                0f,
                float.PositiveInfinity,
                PhysicalBendSign(reference.Theta2));
        }

        float effectiveDistance = requestedDistance;
        Vector2 effectiveDirection;
        PlanarIkProjectionReason projectionReason = PlanarIkProjectionReason.None;

        if (requestedWristOffset.LengthSquared() <= 0.0000001f)
        {
            effectiveDirection = SafeNormalize(fallbackDirection, AngleVector(toolAngle));
            if (geometry.MinWristReach > 0f)
            {
                effectiveDistance = geometry.MinWristReach;
                projectionReason = PlanarIkProjectionReason.DegenerateDirection;
            }
        }
        else
        {
            effectiveDirection = requestedWristOffset / requestedDistance;
        }

        if (effectiveDistance > geometry.MaxWristReach)
        {
            effectiveDistance = geometry.MaxWristReach;
            projectionReason = PlanarIkProjectionReason.OuterReach;
        }
        else if (effectiveDistance < geometry.MinWristReach)
        {
            effectiveDistance = geometry.MinWristReach;
            if (projectionReason == PlanarIkProjectionReason.None)
                projectionReason = PlanarIkProjectionReason.InnerReach;
        }

        Vector2 effectiveWristOffset = effectiveDirection * effectiveDistance;
        Vector2 effectiveTarget = basePosition + effectiveWristOffset + rotatedToolOffset;
        float cosBend =
            (effectiveDistance * effectiveDistance - geometry.Link1Length * geometry.Link1Length - geometry.Link2Length * geometry.Link2Length) /
            (2f * geometry.Link1Length * geometry.Link2Length);
        float bendAbs = Mathf.Acos(Mathf.Clamp(cosBend, -1f, 1f));

        bool foundAny = false;
        bool foundWithinLimits = false;
        float bestAnyScore = float.PositiveInfinity;
        float bestLimitedScore = float.PositiveInfinity;
        PlanarJointPose bestAny = reference;
        PlanarJointPose bestLimited = reference;

        for (int sign = -1; sign <= 1; sign += 2)
        {
            if (forcePreferredBend && sign != NormalizeSign(preferredBendSign))
                continue;

            float bend = sign * bendAbs;
            float alpha = effectiveWristOffset.Angle();
            float beta = Mathf.Atan2(
                geometry.Link2Length * Mathf.Sin(bend),
                geometry.Link1Length + geometry.Link2Length * Mathf.Cos(bend));
            float principalTheta1 = alpha - beta;
            float principalTheta2 = bend;
            float principalTheta3 = toolAngle - principalTheta1 - principalTheta2;

            for (int k1 = -EquivalentTurns; k1 <= EquivalentTurns; k1++)
            for (int k2 = -EquivalentTurns; k2 <= EquivalentTurns; k2++)
            for (int k3 = -EquivalentTurns; k3 <= EquivalentTurns; k3++)
            {
                PlanarJointPose candidate = new(
                    principalTheta1 + k1 * Mathf.Tau,
                    principalTheta2 + k2 * Mathf.Tau,
                    principalTheta3 + k3 * Mathf.Tau);
                float score =
                    Mathf.Abs(candidate.Theta1 - reference.Theta1) +
                    Mathf.Abs(candidate.Theta2 - reference.Theta2) +
                    Mathf.Abs(candidate.Theta3 - reference.Theta3);

                if (PhysicalBendSign(candidate.Theta2) != NormalizeSign(preferredBendSign))
                    score += ScoreTieBreak;

                if (score < bestAnyScore)
                {
                    foundAny = true;
                    bestAnyScore = score;
                    bestAny = candidate;
                }

                if (limits.Contains(candidate) && score < bestLimitedScore)
                {
                    foundWithinLimits = true;
                    bestLimitedScore = score;
                    bestLimited = candidate;
                }
            }
        }

        if (!foundAny)
        {
            return new PlanarIkResult(
                PlanarIkStatus.InvalidInput,
                projectionReason,
                requestedTarget,
                effectiveTarget,
                reference,
                requestedTarget.DistanceTo(effectiveTarget),
                float.PositiveInfinity,
                PhysicalBendSign(reference.Theta2));
        }

        if (!foundWithinLimits)
        {
            float unconstrainedResidual = Forward(geometry, bestAny, basePosition).DistanceTo(effectiveTarget);
            return new PlanarIkResult(
                PlanarIkStatus.JointLimitViolation,
                projectionReason,
                requestedTarget,
                effectiveTarget,
                bestAny,
                requestedTarget.DistanceTo(effectiveTarget),
                unconstrainedResidual,
                PhysicalBendSign(bestAny.Theta2));
        }

        float positionResidual = Forward(geometry, bestLimited, basePosition).DistanceTo(effectiveTarget);
        PlanarIkStatus status = projectionReason == PlanarIkProjectionReason.None
            ? PlanarIkStatus.Exact
            : PlanarIkStatus.Projected;

        return new PlanarIkResult(
            status,
            projectionReason,
            requestedTarget,
            effectiveTarget,
            bestLimited,
            requestedTarget.DistanceTo(effectiveTarget),
            positionResidual,
            PhysicalBendSign(bestLimited.Theta2));
    }

    public static PlanarSceneGeometryValidation ValidateSceneGeometry(
        PlanarArmGeometry configured,
        Vector2 joint3LocalPosition,
        Vector2 joint4LocalPosition,
        Vector2 endEffectorLocalPosition,
        Vector2 pickupLocalOffset,
        float tolerance = 0.25f)
    {
        PlanarArmGeometry measured = new(
            joint3LocalPosition.Length(),
            joint4LocalPosition.Length(),
            endEffectorLocalPosition + pickupLocalOffset,
            configured.ReachEpsilon);
        float link1Error = Mathf.Abs(configured.Link1Length - measured.Link1Length);
        float link2Error = Mathf.Abs(configured.Link2Length - measured.Link2Length);
        float toolError = configured.ToolLocalOffset.DistanceTo(measured.ToolLocalOffset);
        bool valid = configured.IsValid && measured.IsValid &&
                     link1Error <= tolerance && link2Error <= tolerance && toolError <= tolerance;
        return new PlanarSceneGeometryValidation(valid, measured, link1Error, link2Error, toolError);
    }

    public static Vector2 Rotate(Vector2 vector, float angle)
    {
        float cos = Mathf.Cos(angle);
        float sin = Mathf.Sin(angle);
        return new Vector2(vector.X * cos - vector.Y * sin, vector.X * sin + vector.Y * cos);
    }

    public static float WrapAngle(float angle)
    {
        while (angle <= -Mathf.Pi) angle += Mathf.Tau;
        while (angle > Mathf.Pi) angle -= Mathf.Tau;
        return angle;
    }

    public static float UnwrapNear(float reference, float angle) => reference + WrapAngle(angle - reference);

    public static int PhysicalBendSign(float bend)
    {
        float sine = Mathf.Sin(bend);
        if (Mathf.Abs(sine) > 0.0001f)
            return sine >= 0f ? 1 : -1;
        return bend >= 0f ? 1 : -1;
    }

    private static Vector2 AngleVector(float angle) => new(Mathf.Cos(angle), Mathf.Sin(angle));

    private static bool IsFinite(Vector2 value) => float.IsFinite(value.X) && float.IsFinite(value.Y);

    private static Vector2 SafeNormalize(Vector2 vector, Vector2 fallback)
    {
        if (vector.LengthSquared() > 0.0000001f)
            return vector.Normalized();
        if (fallback.LengthSquared() > 0.0000001f)
            return fallback.Normalized();
        return Vector2.Right;
    }

    private static int NormalizeSign(int sign) => sign < 0 ? -1 : 1;
}
