using Godot;
using System;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("PRRR-Arm.Tests")]

internal readonly struct TransferBaseAxis
{
    private readonly Vector2 _dockA;
    private readonly Vector2 _dockB;
    private readonly Vector2 _axis;
    private readonly float _lengthSquared;
    private readonly float _tolerance;

    public Vector2 DockA => _dockA;
    public Vector2 DockB => _dockB;
    public float Length => Mathf.Sqrt(_lengthSquared);

    private TransferBaseAxis(Vector2 dockA, Vector2 dockB, float tolerance)
    {
        _dockA = dockA;
        _dockB = dockB;
        _axis = dockB - dockA;
        _lengthSquared = _axis.LengthSquared();
        _tolerance = tolerance;
    }

    public static bool TryCreate(
        Vector2 dockA,
        Vector2 dockB,
        float tolerance,
        out TransferBaseAxis axis,
        out string error)
    {
        axis = default;
        float safeTolerance = Mathf.Max(tolerance, 0f);
        if (!IsFinite(dockA) || !IsFinite(dockB))
        {
            error = "Dock A and Dock B must contain finite coordinates.";
            return false;
        }

        Vector2 delta = dockB - dockA;
        if (delta.Length() <= safeTolerance)
        {
            error = "Dock A and Dock B must define a non-zero base axis.";
            return false;
        }

        if (Mathf.Abs(delta.Y) > safeTolerance)
        {
            error =
                $"Arm1 base axis must be horizontal; Dock A/B Y delta is {delta.Y:F3}.";
            return false;
        }

        axis = new TransferBaseAxis(dockA, dockB, safeTolerance);
        error = string.Empty;
        return true;
    }

    public bool MatchesCalibration(Vector2 dockA, Vector2 dockB)
    {
        return IsFinite(dockA) &&
               IsFinite(dockB) &&
               dockA.DistanceTo(_dockA) <= _tolerance &&
               dockB.DistanceTo(_dockB) <= _tolerance;
    }

    public bool TryResolveDock(
        Vector2 markerGlobal,
        out float normalizedDock,
        out string error)
    {
        normalizedDock = 0f;
        if (!IsFinite(markerGlobal))
        {
            error = "Arm1 station base anchor contains a non-finite coordinate.";
            return false;
        }

        bool atA = markerGlobal.DistanceTo(_dockA) <= _tolerance;
        bool atB = markerGlobal.DistanceTo(_dockB) <= _tolerance;
        if (atA == atB)
        {
            error =
                $"Arm1 station base anchor {Format(markerGlobal)} must match exactly one " +
                $"configured dock (A={Format(_dockA)}, B={Format(_dockB)}).";
            return false;
        }

        normalizedDock = atB ? 1f : 0f;
        error = string.Empty;
        return true;
    }

    public bool TryInterpolate(
        float sourceDock,
        float targetDock,
        float normalizedProgress,
        out Vector2 position,
        out string error)
    {
        position = _dockA;
        if (!float.IsFinite(sourceDock) ||
            !float.IsFinite(targetDock) ||
            !float.IsFinite(normalizedProgress))
        {
            error = "Arm1 base interpolation received a non-finite value.";
            return false;
        }

        if (!IsDockValue(sourceDock) || !IsDockValue(targetDock))
        {
            error =
                $"Arm1 base interpolation endpoints must be Dock A or Dock B; " +
                $"received {sourceDock:F3}->{targetDock:F3}.";
            return false;
        }

        float normalizedTolerance = _tolerance / Mathf.Max(Length, float.Epsilon);
        if (normalizedProgress < -normalizedTolerance ||
            normalizedProgress > 1f + normalizedTolerance)
        {
            error =
                $"Arm1 base interpolation progress {normalizedProgress:F6} is outside [0, 1].";
            return false;
        }

        float progress = Mathf.Clamp(normalizedProgress, 0f, 1f);
        float axisPosition = Mathf.Lerp(sourceDock, targetDock, progress);
        position = _dockA.Lerp(_dockB, axisPosition);
        error = string.Empty;
        return true;
    }

    public bool TryConstrain(
        Vector2 requested,
        out Vector2 safePosition,
        out string error)
    {
        safePosition = _dockA;
        if (!IsFinite(requested))
        {
            error = "Arm1 base write requested a non-finite position.";
            return false;
        }

        float normalized = (requested - _dockA).Dot(_axis) / _lengthSquared;
        Vector2 projected = _dockA + _axis * normalized;
        float perpendicularResidual = requested.DistanceTo(projected);
        if (perpendicularResidual > _tolerance)
        {
            error =
                $"Arm1 base write leaves the configured A-B axis by " +
                $"{perpendicularResidual:F3}.";
            return false;
        }

        float normalizedTolerance = _tolerance / Mathf.Max(Length, float.Epsilon);
        if (normalized < -normalizedTolerance || normalized > 1f + normalizedTolerance)
        {
            error =
                $"Arm1 base write projects to {normalized:F6}, outside the A-B range.";
            return false;
        }

        safePosition = _dockA.Lerp(_dockB, Mathf.Clamp(normalized, 0f, 1f));
        error = string.Empty;
        return true;
    }

    private bool IsDockValue(float value)
    {
        float normalizedTolerance = _tolerance / Mathf.Max(Length, float.Epsilon);
        return Mathf.Abs(value) <= normalizedTolerance ||
               Mathf.Abs(value - 1f) <= normalizedTolerance;
    }

    private static bool IsFinite(Vector2 value)
    {
        return float.IsFinite(value.X) && float.IsFinite(value.Y);
    }

    private static string Format(Vector2 value)
    {
        return $"({value.X:F2}, {value.Y:F2})";
    }
}
