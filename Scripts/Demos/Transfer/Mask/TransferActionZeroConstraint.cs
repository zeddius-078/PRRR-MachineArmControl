using Godot;

internal readonly struct TransferActionZeroMetrics
{
    public Vector2 WristGlobal { get; }
    public float SignedWristDistance { get; }
    public float WristRadius { get; }
    public float RadialResidual { get; }
    public float GeometricBendRadians { get; }
    public float JointBendRadians { get; }

    public TransferActionZeroMetrics(
        Vector2 wristGlobal,
        float signedWristDistance,
        float wristRadius,
        float radialResidual,
        float geometricBendRadians,
        float jointBendRadians)
    {
        WristGlobal = wristGlobal;
        SignedWristDistance = signedWristDistance;
        WristRadius = wristRadius;
        RadialResidual = radialResidual;
        GeometricBendRadians = geometricBendRadians;
        JointBendRadians = jointBendRadians;
    }
}

internal static class TransferActionZeroConstraint
{
    private const float GeometryEpsilon = 0.0001f;

    public static bool TryValidate(
        PlanarArmGeometry geometry,
        Vector2 baseGlobal,
        Vector2 tcpGlobal,
        Vector2 toolDirection,
        float joint3,
        int expectedBendSign,
        float targetBendRadians,
        float bendToleranceRadians,
        TransferActionZeroWristSide expectedWristSide,
        float wristSideMargin,
        float radialTolerance,
        out TransferActionZeroMetrics metrics,
        out string error)
    {
        metrics = default;
        if (!geometry.IsValid ||
            !IsFinite(baseGlobal) ||
            !IsFinite(tcpGlobal) ||
            !IsFinite(toolDirection) ||
            !float.IsFinite(joint3) ||
            !float.IsFinite(targetBendRadians) ||
            !float.IsFinite(bendToleranceRadians) ||
            !float.IsFinite(wristSideMargin) ||
            !float.IsFinite(radialTolerance))
        {
            error = "Action-zero constraint contains invalid or non-finite data.";
            return false;
        }

        if (expectedBendSign is not (-1 or 1))
        {
            error = "Action-zero bend sign must be -1 or 1.";
            return false;
        }

        if (expectedWristSide is not (
                TransferActionZeroWristSide.BehindToolDirection or
                TransferActionZeroWristSide.AheadOfToolDirection))
        {
            error = "Action-zero wrist side is not a supported topology.";
            return false;
        }

        if (targetBendRadians <= 0f ||
            targetBendRadians >= Mathf.Pi ||
            bendToleranceRadians < 0f ||
            wristSideMargin < 0f ||
            radialTolerance < 0f)
        {
            error = "Action-zero target and tolerances are outside their valid ranges.";
            return false;
        }

        if (toolDirection.LengthSquared() <=
            GeometryEpsilon * GeometryEpsilon)
        {
            error = "Action-zero tool direction must be non-zero.";
            return false;
        }

        Vector2 unitDirection = toolDirection.Normalized();
        Vector2 wristGlobal =
            tcpGlobal -
            PlanarArmKinematics.Rotate(
                geometry.ToolLocalOffset,
                unitDirection.Angle());
        Vector2 wristOffset = wristGlobal - baseGlobal;
        float wristRadius = wristOffset.Length();
        float signedWristDistance = wristOffset.Dot(unitDirection);
        float radialResidual = Mathf.Abs(Cross(
            wristOffset,
            unitDirection));
        float cosBend =
            (wristRadius * wristRadius -
             geometry.Link1Length * geometry.Link1Length -
             geometry.Link2Length * geometry.Link2Length) /
            (2f * geometry.Link1Length * geometry.Link2Length);
        float geometricBend =
            Mathf.Acos(Mathf.Clamp(cosBend, -1f, 1f));
        float physicalBend = PlanarArmKinematics.WrapAngle(joint3);

        metrics = new TransferActionZeroMetrics(
            wristGlobal,
            signedWristDistance,
            wristRadius,
            radialResidual,
            geometricBend,
            physicalBend);

        float sideValue =
            signedWristDistance * (int)expectedWristSide;
        if (sideValue <= wristSideMargin)
        {
            error =
                $"Action-zero wrist side is wrong or ambiguous: " +
                $"actualSignedDistance={signedWristDistance:F3}, " +
                $"expected={expectedWristSide}, margin={wristSideMargin:F3}.";
            return false;
        }

        if (radialResidual > radialTolerance)
        {
            error =
                $"Action-zero wrist is not radially aligned: " +
                $"residual={radialResidual:F3}, tolerance={radialTolerance:F3}.";
            return false;
        }

        int actualBendSign =
            PlanarArmKinematics.PhysicalBendSign(physicalBend);
        if (actualBendSign != expectedBendSign)
        {
            error =
                $"Action-zero bend sign is wrong: actual={actualBendSign}, " +
                $"expected={expectedBendSign}.";
            return false;
        }

        float bendMagnitude = Mathf.Abs(physicalBend);
        if (Mathf.Abs(bendMagnitude - targetBendRadians) >
            bendToleranceRadians)
        {
            error =
                $"Action-zero bend misses its target: " +
                $"actual={Mathf.RadToDeg(bendMagnitude):F3}deg, " +
                $"target={Mathf.RadToDeg(targetBendRadians):F3}deg, " +
                $"tolerance={Mathf.RadToDeg(bendToleranceRadians):F3}deg.";
            return false;
        }

        if (Mathf.Abs(geometricBend - targetBendRadians) >
            bendToleranceRadians)
        {
            error =
                $"Action-zero marker geometry misses its bend target: " +
                $"actual={Mathf.RadToDeg(geometricBend):F3}deg, " +
                $"target={Mathf.RadToDeg(targetBendRadians):F3}deg.";
            return false;
        }

        if (Mathf.Abs(geometricBend - bendMagnitude) >
            bendToleranceRadians)
        {
            error =
                $"Action-zero Joint3 and marker geometry disagree: " +
                $"joint={Mathf.RadToDeg(bendMagnitude):F3}deg, " +
                $"geometry={Mathf.RadToDeg(geometricBend):F3}deg.";
            return false;
        }

        error = string.Empty;
        return true;
    }

    private static float Cross(Vector2 a, Vector2 b)
    {
        return a.X * b.Y - a.Y * b.X;
    }

    private static bool IsFinite(Vector2 value)
    {
        return float.IsFinite(value.X) && float.IsFinite(value.Y);
    }
}
