using Godot;

public partial class InlineController : Node2D
{
    [Export] public float L1 = 168f;
    [Export] public float L2 = 168f;
    [Export] public float L3 = 220f;

    [Export] public TextureRect BasePlate;
    [Export] public TextureRect ArmAssembly;
    [Export] public TextureRect Joint2;
    [Export] public TextureRect Joint3;
    [Export] public TextureRect Joint4;
    [Export] public TextureRect EndEffector;
    [Export] public TextureRect Wafer;

    [Export] public HSlider PosXSlider;
    [Export] public HSlider PosYSlider;
    [Export] public Label PosXLabel;
    [Export] public Label PosYLabel;

    [Export] public bool PreferElbowUp = true;

    private float _theta1, _theta2, _theta3;
    private bool _reachable = true;
    private const float Epsilon = 1e-6f;

    public override void _Ready()
    {
        PosXSlider.MinValue = -600;
        PosXSlider.MaxValue = 600;
        PosYSlider.MinValue = -600;
        PosYSlider.MaxValue = 600;

        Vector2 waferCenterGlobal = Wafer.GlobalPosition + Wafer.Size / 2f;
        Vector2 baseGlobal = Joint2.GlobalPosition;
        Vector2 relativeToBase = waferCenterGlobal - baseGlobal;
        PosXSlider.Value = relativeToBase.X;
        PosYSlider.Value = relativeToBase.Y;

        UpdateWaferPosition(relativeToBase.X, relativeToBase.Y);

        PosXSlider.ValueChanged += v => UpdateWaferPosition((float)v, (float)PosYSlider.Value);
        PosYSlider.ValueChanged += v => UpdateWaferPosition((float)PosXSlider.Value, (float)v);
    }

    private void UpdateWaferPosition(float x, float y)
    {
        Vector2 baseGlobal = Joint2.GlobalPosition;
        Vector2 targetGlobal = baseGlobal + new Vector2(x, y);
        Wafer.GlobalPosition = targetGlobal - Wafer.Size / 2f;

        PosXLabel.Text = $"X: {x:F1}";
        PosYLabel.Text = $"Y: {y:F1}";

        Vector2 waferCenter = Wafer.GlobalPosition + Wafer.Size / 2f;
        _reachable = SolveIK(waferCenter, PreferElbowUp);
        QueueRedraw();
    }

    public bool SolveIK(Vector2 targetGlobal, bool elbowUp)
    {
        Vector2 basePos = Joint2.GlobalPosition;
        Vector2 rawDir = targetGlobal - Joint4.GlobalPosition;
        if (rawDir.LengthSquared() < Epsilon)
            rawDir = Vector2.Right;

        Vector2 dir = SnapToCardinal(rawDir);
        Vector2 pJ4 = targetGlobal - dir * L3;

        Vector2 toJ4 = pJ4 - basePos;
        float dist = toJ4.Length();

        float maxReach = L1 + L2;
        float minReach = Mathf.Abs(L1 - L2);
        bool clamped = false;

        if (dist > maxReach)
        {
            toJ4 = toJ4.Normalized() * maxReach;
            pJ4 = basePos + toJ4;
            dist = maxReach;
            clamped = true;
        }
        else if (dist < minReach)
        {
            toJ4 = dist < Epsilon
                ? new Vector2(minReach, 0f)
                : toJ4.Normalized() * minReach;
            pJ4 = basePos + toJ4;
            dist = minReach;
            clamped = true;
        }

        float cosT2 = (dist * dist - L1 * L1 - L2 * L2) / (2f * L1 * L2);
        cosT2 = Mathf.Clamp(cosT2, -1f, 1f);
        float t2Abs = Mathf.Acos(cosT2);
        float theta2 = elbowUp ? t2Abs : -t2Abs;

        float alpha = Mathf.Atan2(toJ4.Y, toJ4.X);
        float beta = Mathf.Atan2(L2 * Mathf.Sin(theta2), L1 + L2 * Mathf.Cos(theta2));
        float theta1 = alpha - beta;

        float phiJ4 = Mathf.Atan2((targetGlobal - pJ4).Y, (targetGlobal - pJ4).X);
        float theta3 = phiJ4 - (theta1 + theta2);

        _theta1 = WrapAngle(theta1);
        _theta2 = WrapAngle(theta2);
        _theta3 = WrapAngle(theta3);

        ApplyAngles();
        return !clamped;
    }

    private void ApplyAngles()
    {
        if (Joint2 != null) Joint2.Rotation = _theta1;
        if (Joint3 != null) Joint3.Rotation = _theta2;
        if (Joint4 != null) Joint4.Rotation = _theta3;
    }

    private static Vector2 SnapToCardinal(Vector2 v)
    {
        if (v.LengthSquared() < Epsilon) return Vector2.Right;
        Vector2 n = v.Normalized();
        return Mathf.Abs(n.X) >= Mathf.Abs(n.Y)
            ? new Vector2(Mathf.Sign(n.X), 0f)
            : new Vector2(0f, Mathf.Sign(n.Y));
    }

    private static float WrapAngle(float a)
    {
        while (a <= -Mathf.Pi) a += Mathf.Tau;
        while (a > Mathf.Pi) a -= Mathf.Tau;
        return a;
    }

    public override void _Draw()
    {
        if (Joint2 == null || Wafer == null) return;

        Vector2 baseLocal = ToLocal(Joint2.GlobalPosition);
        float maxReach = L1 + L2 + L3;
        float minReach = Mathf.Abs(L1 - L2) + L3;

        DrawCircle(baseLocal, maxReach, new Color(0, 1, 0, 0.2f));
        DrawCircle(baseLocal, minReach, new Color(1, 0, 0, 0.2f));

        Vector2 waferCenterGlobal = Wafer.GlobalPosition + Wafer.Size / 2f;
        Vector2 waferLocal = ToLocal(waferCenterGlobal);
        Color crossColor = _reachable ? Colors.Green : Colors.Red;
        DrawCircle(waferLocal, 5f, crossColor);

        float arrowLen = 50f;
        DrawLine(waferLocal, waferLocal + Vector2.Up * arrowLen, crossColor, 2f);
        DrawLine(waferLocal, waferLocal + Vector2.Down * arrowLen, crossColor, 2f);
        DrawLine(waferLocal, waferLocal + Vector2.Left * arrowLen, crossColor, 2f);
        DrawLine(waferLocal, waferLocal + Vector2.Right * arrowLen, crossColor, 2f);
    }
}
