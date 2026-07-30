using Godot;

public readonly struct TransferArm2ActionZeroCalibration
{
    private const float GeometryEpsilon = 0.0001f;

    public Vector2 MarkerGlobal { get; }
    public float Radius { get; }
    public float WristRadius { get; }
    public float SignedWristDistance { get; }
    public float ReverseBendRadians { get; }
    public TransferActionZeroWristSide WristSide { get; }

    private TransferArm2ActionZeroCalibration(
        Vector2 markerGlobal,
        float radius,
        float wristRadius,
        float signedWristDistance,
        float reverseBendRadians,
        TransferActionZeroWristSide wristSide)
    {
        MarkerGlobal = markerGlobal;
        Radius = radius;
        WristRadius = wristRadius;
        SignedWristDistance = signedWristDistance;
        ReverseBendRadians = reverseBendRadians;
        WristSide = wristSide;
    }

    public static bool TryCreate(
        Vector2 baseGlobal,
        Vector2 actionZeroMarkerGlobal,
        PlanarArmGeometry geometry,
        int expectedBendSign,
        float targetReverseBendRadians,
        float bendToleranceRadians,
        TransferActionZeroWristSide expectedWristSide,
        float wristSideMargin,
        float radialTolerance,
        out TransferArm2ActionZeroCalibration calibration,
        out string error)
    {
        calibration = default;
        if (!geometry.IsValid ||
            !IsFinite(baseGlobal) ||
            !IsFinite(actionZeroMarkerGlobal) ||
            !float.IsFinite(targetReverseBendRadians) ||
            !float.IsFinite(bendToleranceRadians) ||
            !float.IsFinite(wristSideMargin) ||
            !float.IsFinite(radialTolerance))
        {
            error = "Arm2 action-zero calibration contains invalid or non-finite data.";
            return false;
        }

        if (targetReverseBendRadians <= 0f ||
            targetReverseBendRadians >= Mathf.Pi)
        {
            error = "Arm2 target reverse-bend angle must be in (0, 180) degrees.";
            return false;
        }

        Vector2 radial = actionZeroMarkerGlobal - baseGlobal;
        float radius = radial.Length();
        if (radius <= GeometryEpsilon)
        {
            error = "Arm2 action-zero TCP marker must not overlap the fixed base.";
            return false;
        }

        if (!TransferActionZeroConstraint.TryValidate(
                geometry,
                baseGlobal,
                actionZeroMarkerGlobal,
                radial,
                expectedBendSign * targetReverseBendRadians,
                expectedBendSign,
                targetReverseBendRadians,
                bendToleranceRadians,
                expectedWristSide,
                wristSideMargin,
                radialTolerance,
                out TransferActionZeroMetrics metrics,
                out string constraintError))
        {
            error =
                $"Arm2 action-zero constraint failed: {constraintError}";
            return false;
        }

        if (metrics.WristRadius < geometry.MinWristReach ||
            metrics.WristRadius > geometry.MaxWristReach)
        {
            error =
                $"Arm2 action-zero wrist radius {metrics.WristRadius:F3} is outside " +
                $"the reachable interval [{geometry.MinWristReach:F3}, " +
                $"{geometry.MaxWristReach:F3}].";
            return false;
        }

        calibration = new TransferArm2ActionZeroCalibration(
            actionZeroMarkerGlobal,
            radius,
            metrics.WristRadius,
            metrics.SignedWristDistance,
            metrics.GeometricBendRadians,
            expectedWristSide);
        error = string.Empty;
        return true;
    }

    public bool Matches(
        Vector2 baseGlobal,
        Vector2 actionZeroMarkerGlobal,
        float tolerance)
    {
        if (!IsFinite(baseGlobal) ||
            !IsFinite(actionZeroMarkerGlobal) ||
            !float.IsFinite(tolerance) ||
            tolerance < 0f)
        {
            return false;
        }

        return MarkerGlobal.DistanceTo(actionZeroMarkerGlobal) <= tolerance &&
               Mathf.Abs(
                   actionZeroMarkerGlobal.DistanceTo(baseGlobal) - Radius) <=
               tolerance;
    }

    private static bool IsFinite(Vector2 value)
    {
        return float.IsFinite(value.X) && float.IsFinite(value.Y);
    }
}
