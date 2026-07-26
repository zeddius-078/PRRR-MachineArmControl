using Godot;

[GlobalClass]
public partial class TransferPathEdge : Path2D
{
    [Export] public TransferStationId FromStation { get; set; }
    [Export] public TransferStationId ToStation { get; set; }
    [Export] public TransferArmId ExecutingArm { get; set; }
    [Export] public bool Bidirectional { get; set; }

    public bool TryMatch(
        TransferStationId from,
        TransferStationId to,
        TransferArmId arm,
        out bool reverse)
    {
        return TransferPathEdgeRules.TryMatch(
            FromStation,
            ToStation,
            ExecutingArm,
            Bidirectional,
            from,
            to,
            arm,
            out reverse);
    }

    public float BakedLength => Curve?.GetBakedLength() ?? 0f;

    public Vector2 SampleGlobal(float normalizedT, bool reverse)
    {
        if (Curve == null)
            return GlobalPosition;

        float t = Mathf.Clamp(normalizedT, 0f, 1f);
        if (reverse)
            t = 1f - t;

        return ToGlobal(Curve.SampleBaked(BakedLength * t, true));
    }

    public Vector2 TangentGlobal(float normalizedT, bool reverse, float sampleDistance)
    {
        float length = BakedLength;
        if (Curve == null || length <= 0.001f)
            return Vector2.Right;

        float offset = Mathf.Clamp(sampleDistance / length, 0.0001f, 0.25f);
        float before = Mathf.Clamp(normalizedT - offset, 0f, 1f);
        float after = Mathf.Clamp(normalizedT + offset, 0f, 1f);
        Vector2 tangent = SampleGlobal(after, reverse) - SampleGlobal(before, reverse);
        if (tangent.LengthSquared() <= 0.000001f)
            return Vector2.Right;

        return tangent.Normalized();
    }
}
