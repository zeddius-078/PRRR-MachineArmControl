using Godot;

public readonly struct TransferArm2ActionZeroCalibration
{
    private const float GeometryEpsilon = 0.0001f;

    public Vector2 MarkerGlobal { get; }
    public float Radius { get; }
    public float WristRadius { get; }
    public float ReverseBendRadians { get; }

    private TransferArm2ActionZeroCalibration(
        Vector2 markerGlobal,
        float radius,
        float wristRadius,
        float reverseBendRadians)
    {
        MarkerGlobal = markerGlobal;
        Radius = radius;
        WristRadius = wristRadius;
        ReverseBendRadians = reverseBendRadians;
    }

    public static bool TryCreate(
        Vector2 baseGlobal,
        Vector2 actionZeroMarkerGlobal,
        PlanarArmGeometry geometry,
        float minimumReverseBendRadians,
        out TransferArm2ActionZeroCalibration calibration,
        out string error)
    {
        calibration = default;
        if (!geometry.IsValid ||
            !IsFinite(baseGlobal) ||
            !IsFinite(actionZeroMarkerGlobal) ||
            !float.IsFinite(minimumReverseBendRadians))
        {
            error = "Arm2 action-zero calibration contains invalid or non-finite data.";
            return false;
        }

        if (minimumReverseBendRadians < 0f ||
            minimumReverseBendRadians >= Mathf.Pi)
        {
            error = "Arm2 minimum reverse-bend angle must be in [0, 180) degrees.";
            return false;
        }

        Vector2 radial = actionZeroMarkerGlobal - baseGlobal;
        float radius = radial.Length();
        if (radius <= GeometryEpsilon)
        {
            error = "Arm2 action-zero TCP marker must not overlap the fixed base.";
            return false;
        }

        float toolAngle = radial.Angle();
        Vector2 wristGlobal =
            actionZeroMarkerGlobal -
            geometry.ToolLocalOffset.Rotated(toolAngle);
        float wristRadius = wristGlobal.DistanceTo(baseGlobal);
        if (wristRadius < geometry.MinWristReach ||
            wristRadius > geometry.MaxWristReach)
        {
            error =
                $"Arm2 action-zero wrist radius {wristRadius:F3} is outside the " +
                $"reachable interval [{geometry.MinWristReach:F3}, " +
                $"{geometry.MaxWristReach:F3}].";
            return false;
        }

        float cosBend =
            (wristRadius * wristRadius -
             geometry.Link1Length * geometry.Link1Length -
             geometry.Link2Length * geometry.Link2Length) /
            (2f * geometry.Link1Length * geometry.Link2Length);
        float bend = Mathf.Acos(Mathf.Clamp(cosBend, -1f, 1f));
        if (!float.IsFinite(bend))
        {
            error = "Arm2 action-zero reverse-bend calculation is not finite.";
            return false;
        }

        if (bend + GeometryEpsilon < minimumReverseBendRadians)
        {
            error =
                $"Arm2 action-zero reverse bend {Mathf.RadToDeg(bend):F2} degrees " +
                $"is below the configured minimum " +
                $"{Mathf.RadToDeg(minimumReverseBendRadians):F2} degrees; " +
                $"TCP radius={radius:F3}, wrist radius={wristRadius:F3}.";
            return false;
        }

        calibration = new TransferArm2ActionZeroCalibration(
            actionZeroMarkerGlobal,
            radius,
            wristRadius,
            bend);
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
