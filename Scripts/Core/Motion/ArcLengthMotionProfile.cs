using Godot;
using System;

public readonly struct ArcLengthMotionProfile
{
    public float PathLength { get; }
    public float CruiseSpeed { get; }
    public float RampDuration { get; }
    public float Duration { get; }

    private readonly float _peakSpeed;
    private readonly bool _reachesCruiseSpeed;

    private ArcLengthMotionProfile(
        float pathLength,
        float cruiseSpeed,
        float rampDuration)
    {
        PathLength = pathLength;
        CruiseSpeed = cruiseSpeed;
        RampDuration = rampDuration;
        _reachesCruiseSpeed = pathLength >= cruiseSpeed * rampDuration;
        _peakSpeed = _reachesCruiseSpeed
            ? cruiseSpeed
            : pathLength / rampDuration;
        Duration = _reachesCruiseSpeed
            ? pathLength / cruiseSpeed + rampDuration
            : rampDuration * 2f;
    }

    public static bool TryCreate(
        float pathLength,
        float cruiseSpeed,
        float rampDuration,
        out ArcLengthMotionProfile profile,
        out string error)
    {
        profile = default;
        if (!float.IsFinite(pathLength) ||
            !float.IsFinite(cruiseSpeed) ||
            !float.IsFinite(rampDuration))
        {
            error = "Arc-length motion parameters must be finite.";
            return false;
        }

        if (pathLength <= 0f)
        {
            error = "Arc-length motion path must have positive length.";
            return false;
        }

        if (cruiseSpeed <= 0f)
        {
            error = "Arc-length motion speed must be positive.";
            return false;
        }

        if (rampDuration <= 0f)
        {
            error = "Arc-length motion ramp duration must be positive.";
            return false;
        }

        profile = new ArcLengthMotionProfile(
            pathLength,
            cruiseSpeed,
            rampDuration);
        error = string.Empty;
        return true;
    }

    public float DistanceAtElapsed(float elapsed)
    {
        elapsed = Mathf.Clamp(elapsed, 0f, Duration);
        if (!_reachesCruiseSpeed)
        {
            return elapsed <= RampDuration
                ? HalfCosineRampDistance(
                    elapsed,
                    _peakSpeed,
                    RampDuration)
                : PathLength - HalfCosineRampDistance(
                    Duration - elapsed,
                    _peakSpeed,
                    RampDuration);
        }

        float oneRampDistance = CruiseSpeed * RampDuration * 0.5f;
        float cruiseDuration =
            (PathLength - CruiseSpeed * RampDuration) / CruiseSpeed;
        if (elapsed <= RampDuration)
        {
            return HalfCosineRampDistance(
                elapsed,
                CruiseSpeed,
                RampDuration);
        }

        if (elapsed <= RampDuration + cruiseDuration)
        {
            return oneRampDistance +
                   CruiseSpeed * (elapsed - RampDuration);
        }

        return PathLength - HalfCosineRampDistance(
            Duration - elapsed,
            CruiseSpeed,
            RampDuration);
    }

    public float NormalizedDistanceAtElapsed(float elapsed)
    {
        return Mathf.Clamp(
            DistanceAtElapsed(elapsed) / PathLength,
            0f,
            1f);
    }

    private static float HalfCosineRampDistance(
        float elapsed,
        float peakSpeed,
        float rampDuration)
    {
        elapsed = Mathf.Clamp(elapsed, 0f, rampDuration);
        return peakSpeed *
               (0.5f * elapsed -
                rampDuration / (2f * Mathf.Pi) *
                Mathf.Sin(Mathf.Pi * elapsed / rampDuration));
    }
}
