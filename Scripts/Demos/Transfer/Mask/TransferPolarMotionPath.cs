using Godot;

public enum TransferPolarMotionSegment
{
    SourceRadial,
    Rotation,
    TargetRadial
}

public readonly struct TransferPolarMotionSample
{
    public Vector2 TcpGlobal { get; }
    public Vector2 ToolDirection { get; }

    public TransferPolarMotionSample(Vector2 tcpGlobal, Vector2 toolDirection)
    {
        TcpGlobal = tcpGlobal;
        ToolDirection = toolDirection;
    }
}

/// <summary>
/// Pure polar-coordinate path for the fixed-base chamber arm.
/// Radial segments keep azimuth fixed; the rotation segment keeps radius fixed.
/// This type does not own nodes, animation state, or joint writes.
/// </summary>
public sealed class TransferPolarMotionPath
{
    private const float GeometryEpsilon = 0.0001f;

    public Vector2 BaseGlobal { get; }
    public Vector2 SourceGlobal { get; }
    public Vector2 TargetGlobal { get; }
    public float SourceRadius { get; }
    public float TargetRadius { get; }
    public float SafeRotationRadius { get; }
    public float SourceAngle { get; }
    public float TargetAngle { get; }
    public float RotationAngleDelta { get; }

    private TransferPolarMotionPath(
        Vector2 baseGlobal,
        Vector2 sourceGlobal,
        Vector2 targetGlobal,
        float safeRotationRadius)
    {
        BaseGlobal = baseGlobal;
        SourceGlobal = sourceGlobal;
        TargetGlobal = targetGlobal;
        SourceRadius = sourceGlobal.DistanceTo(baseGlobal);
        TargetRadius = targetGlobal.DistanceTo(baseGlobal);
        SafeRotationRadius = safeRotationRadius;
        SourceAngle = (sourceGlobal - baseGlobal).Angle();
        TargetAngle = (targetGlobal - baseGlobal).Angle();
        RotationAngleDelta = Mathf.Wrap(
            TargetAngle - SourceAngle,
            -Mathf.Pi,
            Mathf.Pi);
    }

    public static bool TryCreate(
        Vector2 baseGlobal,
        Vector2 sourceGlobal,
        Vector2 targetGlobal,
        float safeRotationRadius,
        out TransferPolarMotionPath path,
        out string error)
    {
        path = null;
        if (!IsFinite(baseGlobal) ||
            !IsFinite(sourceGlobal) ||
            !IsFinite(targetGlobal) ||
            !float.IsFinite(safeRotationRadius))
        {
            error = "Polar motion calibration contains NaN or Infinity.";
            return false;
        }

        float sourceRadius = sourceGlobal.DistanceTo(baseGlobal);
        float targetRadius = targetGlobal.DistanceTo(baseGlobal);
        if (sourceRadius <= GeometryEpsilon || targetRadius <= GeometryEpsilon)
        {
            error = "Source and target stations must not overlap the chamber-arm base.";
            return false;
        }

        if (safeRotationRadius <= GeometryEpsilon)
        {
            error = "The safe rotation radius must be positive.";
            return false;
        }

        float stationRadius = Mathf.Min(sourceRadius, targetRadius);
        if (safeRotationRadius > stationRadius + GeometryEpsilon)
        {
            error =
                $"The safe rotation radius {safeRotationRadius:F3} exceeds the nearer " +
                $"station radius {stationRadius:F3}; the arm cannot retract before rotating.";
            return false;
        }

        path = new TransferPolarMotionPath(
            baseGlobal,
            sourceGlobal,
            targetGlobal,
            safeRotationRadius);
        error = string.Empty;
        return true;
    }

    public bool TrySample(
        TransferPolarMotionSegment segment,
        float normalizedProgress,
        out TransferPolarMotionSample sample,
        out string error)
    {
        sample = default;
        if (!float.IsFinite(normalizedProgress))
        {
            error = "Polar motion progress is not finite.";
            return false;
        }

        float t = Mathf.Clamp(normalizedProgress, 0f, 1f);
        float angle;
        float radius;
        switch (segment)
        {
            case TransferPolarMotionSegment.SourceRadial:
                angle = SourceAngle;
                radius = Mathf.Lerp(SafeRotationRadius, SourceRadius, t);
                break;
            case TransferPolarMotionSegment.Rotation:
                angle = SourceAngle + RotationAngleDelta * t;
                radius = SafeRotationRadius;
                break;
            case TransferPolarMotionSegment.TargetRadial:
                angle = TargetAngle;
                radius = Mathf.Lerp(SafeRotationRadius, TargetRadius, t);
                break;
            default:
                error = $"Unknown polar motion segment '{segment}'.";
                return false;
        }

        Vector2 direction = Vector2.FromAngle(angle);
        Vector2 tcpGlobal = BaseGlobal + direction * radius;
        if (!IsFinite(tcpGlobal) || !IsFinite(direction))
        {
            error = $"Polar motion segment {segment} produced a non-finite sample.";
            return false;
        }

        sample = new TransferPolarMotionSample(tcpGlobal, direction);
        error = string.Empty;
        return true;
    }

    public bool TryValidateStep(
        Vector2 previousTcpGlobal,
        Vector2 nextTcpGlobal,
        TransferPolarMotionSegment segment,
        float tolerance,
        out string error)
    {
        if (!IsFinite(previousTcpGlobal) ||
            !IsFinite(nextTcpGlobal) ||
            !float.IsFinite(tolerance) ||
            tolerance < 0f)
        {
            error = "Polar interlock input or tolerance is invalid.";
            return false;
        }

        Vector2 previous = previousTcpGlobal - BaseGlobal;
        Vector2 next = nextTcpGlobal - BaseGlobal;
        if (previous.LengthSquared() <= GeometryEpsilon * GeometryEpsilon ||
            next.LengthSquared() <= GeometryEpsilon * GeometryEpsilon)
        {
            error = "Polar interlock cannot evaluate a TCP at the chamber-arm base.";
            return false;
        }

        float radialStep = Mathf.Abs(next.Length() - previous.Length());
        float angularStep = Mathf.Abs(Mathf.AngleDifference(
            previous.Angle(),
            next.Angle()));
        float tangentialStep = Mathf.Min(previous.Length(), next.Length()) * angularStep;

        bool valid = segment switch
        {
            TransferPolarMotionSegment.SourceRadial or
            TransferPolarMotionSegment.TargetRadial => tangentialStep <= tolerance,
            TransferPolarMotionSegment.Rotation => radialStep <= tolerance,
            _ => false
        };
        if (!valid)
        {
            error =
                $"Polar interlock rejected {segment}: radialStep={radialStep:F3}, " +
                $"tangentialStep={tangentialStep:F3}, tolerance={tolerance:F3}.";
            return false;
        }

        if (radialStep > tolerance && tangentialStep > tolerance)
        {
            error =
                $"Radial extension and chamber-arm rotation were requested together: " +
                $"radialStep={radialStep:F3}, tangentialStep={tangentialStep:F3}.";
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
