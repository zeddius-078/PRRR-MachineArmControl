using Godot;

public enum TransferWristTopologyRegion
{
    Rear,
    Lateral,
    Front,
    Singular
}

public readonly struct TransferWristTopologyMetrics
{
    public Vector2 TcpGlobal { get; }
    public Vector2 ToolDirection { get; }
    public Vector2 WristGlobal { get; }
    public Vector2 WristFromBase { get; }
    public float WristDistance { get; }
    public float SignedWristDistance { get; }
    public TransferWristTopologyRegion Region { get; }

    public TransferWristTopologyMetrics(
        Vector2 tcpGlobal,
        Vector2 toolDirection,
        Vector2 wristGlobal,
        Vector2 wristFromBase,
        float wristDistance,
        float signedWristDistance,
        TransferWristTopologyRegion region)
    {
        TcpGlobal = tcpGlobal;
        ToolDirection = toolDirection;
        WristGlobal = wristGlobal;
        WristFromBase = wristFromBase;
        WristDistance = wristDistance;
        SignedWristDistance = signedWristDistance;
        Region = region;
    }
}

/// <summary>
/// Pure wrist-topology evaluator. It classifies the real wrist computed from
/// TCP, tool direction and the full tool-offset vector. It never owns nodes,
/// advances animation, chooses another IK branch, or writes a joint.
/// </summary>
public static class TransferWristTopologyGuard
{
    private const float DirectionEpsilonSquared = 0.0000001f;

    public static bool TryEvaluate(
        PlanarArmGeometry geometry,
        Vector2 baseGlobal,
        Vector2 tcpGlobal,
        Vector2 toolDirection,
        float singularityMargin,
        float lateralEpsilon,
        out TransferWristTopologyMetrics metrics,
        out string error)
    {
        metrics = default;
        if (!geometry.IsValid ||
            !IsFinite(baseGlobal) ||
            !IsFinite(tcpGlobal) ||
            !IsFinite(toolDirection) ||
            toolDirection.LengthSquared() <= DirectionEpsilonSquared ||
            !float.IsFinite(singularityMargin) ||
            singularityMargin < 0f ||
            !float.IsFinite(lateralEpsilon) ||
            lateralEpsilon < 0f)
        {
            error =
                "[WristTopologyViolation] Wrist topology input is invalid.";
            return false;
        }

        Vector2 direction = toolDirection.Normalized();
        float toolAngle = direction.Angle();
        Vector2 wristGlobal =
            tcpGlobal -
            PlanarArmKinematics.Rotate(
                geometry.ToolLocalOffset,
                toolAngle);
        Vector2 wristFromBase = wristGlobal - baseGlobal;
        float wristDistance = wristFromBase.Length();
        float signedWristDistance = wristFromBase.Dot(direction);
        if (!IsFinite(wristGlobal) ||
            !float.IsFinite(wristDistance) ||
            !float.IsFinite(signedWristDistance))
        {
            error =
                "[WristTopologyViolation] Wrist topology calculation produced " +
                "NaN or Infinity.";
            return false;
        }

        float innerReach = Mathf.Abs(
            geometry.Link1Length - geometry.Link2Length);
        TransferWristTopologyRegion region;
        if (wristDistance - innerReach <= singularityMargin)
        {
            region = TransferWristTopologyRegion.Singular;
        }
        else if (Mathf.Abs(signedWristDistance) <= lateralEpsilon)
        {
            region = TransferWristTopologyRegion.Lateral;
        }
        else
        {
            region = signedWristDistance > 0f
                ? TransferWristTopologyRegion.Front
                : TransferWristTopologyRegion.Rear;
        }

        metrics = new TransferWristTopologyMetrics(
            tcpGlobal,
            direction,
            wristGlobal,
            wristFromBase,
            wristDistance,
            signedWristDistance,
            region);
        error = string.Empty;
        return true;
    }

    public static bool TryRequireSide(
        TransferWristTopologyMetrics metrics,
        TransferActionZeroWristSide expectedSide,
        out string error)
    {
        if (expectedSide is not (
            TransferActionZeroWristSide.Rear or
            TransferActionZeroWristSide.Front))
        {
            error =
                "[WristTopologyViolation] Expected wrist side is invalid.";
            return false;
        }

        if (metrics.Region == TransferWristTopologyRegion.Singular)
        {
            error =
                "[WristSingularityGuard] Wrist entered the configured inner " +
                $"singularity zone: wristDistance={metrics.WristDistance:F4}, " +
                $"signedWristSide={metrics.SignedWristDistance:F4}.";
            return false;
        }

        if (metrics.Region == TransferWristTopologyRegion.Lateral)
        {
            error =
                "[WristTopologyViolation] Wrist entered the lateral topology " +
                $"boundary: wristDistance={metrics.WristDistance:F4}, " +
                $"signedWristSide={metrics.SignedWristDistance:F4}.";
            return false;
        }

        TransferWristTopologyRegion expectedRegion =
            expectedSide == TransferActionZeroWristSide.Front
                ? TransferWristTopologyRegion.Front
                : TransferWristTopologyRegion.Rear;
        if (metrics.Region != expectedRegion)
        {
            error =
                "[WristTopologyViolation] Wrist side changed: " +
                $"expected={expectedSide}, actual={metrics.Region}, " +
                $"wristDistance={metrics.WristDistance:F4}, " +
                $"signedWristSide={metrics.SignedWristDistance:F4}.";
            return false;
        }

        error = string.Empty;
        return true;
    }

    private static bool IsFinite(Vector2 value)
    {
        return float.IsFinite(value.X) && float.IsFinite(value.Y);
    }
}
