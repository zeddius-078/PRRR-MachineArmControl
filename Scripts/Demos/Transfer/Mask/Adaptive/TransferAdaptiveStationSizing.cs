using Godot;

public readonly record struct TransferStationVisualFootprint(
    Vector2 Center,
    float RotationRadians,
    float Size);

public readonly record struct TransferStationPairFit(
    float FirstSize,
    float SecondSize,
    bool WasReduced);

/// <summary>
/// Pure geometry rules used by the isolated adaptive-station scene. Station
/// centers remain physical truth; only square visual envelopes are resized.
/// </summary>
public static class TransferAdaptiveStationSizing
{
    private const float SeparationEpsilon = 0.0001f;

    public static bool OverlapsWithGap(
        TransferStationVisualFootprint first,
        TransferStationVisualFootprint second,
        float minimumGap)
    {
        float gap = Mathf.Max(minimumGap, 0f);
        float firstHalf = Mathf.Max(first.Size, 0f) * 0.5f + gap * 0.5f;
        float secondHalf = Mathf.Max(second.Size, 0f) * 0.5f + gap * 0.5f;

        Vector2 firstX = Vector2.FromAngle(first.RotationRadians);
        Vector2 firstY = new(-firstX.Y, firstX.X);
        Vector2 secondX = Vector2.FromAngle(second.RotationRadians);
        Vector2 secondY = new(-secondX.Y, secondX.X);
        Vector2 centerDelta = second.Center - first.Center;

        return OverlapsOnAxis(
                   centerDelta,
                   firstX,
                   firstHalf,
                   firstX,
                   firstY,
                   secondHalf,
                   secondX,
                   secondY) &&
               OverlapsOnAxis(
                   centerDelta,
                   firstY,
                   firstHalf,
                   firstX,
                   firstY,
                   secondHalf,
                   secondX,
                   secondY) &&
               OverlapsOnAxis(
                   centerDelta,
                   secondX,
                   firstHalf,
                   firstX,
                   firstY,
                   secondHalf,
                   secondX,
                   secondY) &&
               OverlapsOnAxis(
                   centerDelta,
                   secondY,
                   firstHalf,
                   firstX,
                   firstY,
                   secondHalf,
                   secondX,
                   secondY);
    }

    public static bool TryFitPair(
        Vector2 firstCenter,
        float firstRotation,
        float firstRequestedSize,
        Vector2 secondCenter,
        float secondRotation,
        float secondRequestedSize,
        float minimumSize,
        float minimumGap,
        out TransferStationPairFit fit)
    {
        fit = default;
        if (!IsFinite(firstCenter) ||
            !IsFinite(secondCenter) ||
            !float.IsFinite(firstRotation) ||
            !float.IsFinite(secondRotation) ||
            !float.IsFinite(firstRequestedSize) ||
            !float.IsFinite(secondRequestedSize) ||
            !float.IsFinite(minimumSize) ||
            !float.IsFinite(minimumGap) ||
            minimumSize <= 0f ||
            minimumGap < 0f)
        {
            return false;
        }

        float requestedFirst = Mathf.Max(firstRequestedSize, minimumSize);
        float requestedSecond = Mathf.Max(secondRequestedSize, minimumSize);
        TransferStationVisualFootprint requestedA = new(
            firstCenter,
            firstRotation,
            requestedFirst);
        TransferStationVisualFootprint requestedB = new(
            secondCenter,
            secondRotation,
            requestedSecond);

        if (!OverlapsWithGap(requestedA, requestedB, minimumGap))
        {
            fit = new TransferStationPairFit(
                requestedFirst,
                requestedSecond,
                false);
            return true;
        }

        TransferStationVisualFootprint minimumA = requestedA with
        {
            Size = minimumSize
        };
        TransferStationVisualFootprint minimumB = requestedB with
        {
            Size = minimumSize
        };
        if (OverlapsWithGap(minimumA, minimumB, minimumGap))
            return false;

        float safe = 0f;
        float colliding = 1f;
        for (int i = 0; i < 28; i++)
        {
            float candidate = (safe + colliding) * 0.5f;
            float firstSize = Mathf.Lerp(
                minimumSize,
                requestedFirst,
                candidate);
            float secondSize = Mathf.Lerp(
                minimumSize,
                requestedSecond,
                candidate);
            if (OverlapsWithGap(
                    requestedA with { Size = firstSize },
                    requestedB with { Size = secondSize },
                    minimumGap))
            {
                colliding = candidate;
            }
            else
            {
                safe = candidate;
            }
        }

        fit = new TransferStationPairFit(
            Mathf.Lerp(minimumSize, requestedFirst, safe),
            Mathf.Lerp(minimumSize, requestedSecond, safe),
            true);
        return true;
    }

    private static bool OverlapsOnAxis(
        Vector2 centerDelta,
        Vector2 axis,
        float firstHalf,
        Vector2 firstX,
        Vector2 firstY,
        float secondHalf,
        Vector2 secondX,
        Vector2 secondY)
    {
        float centerDistance = Mathf.Abs(centerDelta.Dot(axis));
        float firstRadius = firstHalf *
            (Mathf.Abs(firstX.Dot(axis)) + Mathf.Abs(firstY.Dot(axis)));
        float secondRadius = secondHalf *
            (Mathf.Abs(secondX.Dot(axis)) + Mathf.Abs(secondY.Dot(axis)));
        return centerDistance < firstRadius + secondRadius - SeparationEpsilon;
    }

    private static bool IsFinite(Vector2 value)
    {
        return float.IsFinite(value.X) && float.IsFinite(value.Y);
    }
}
