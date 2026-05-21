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

    [Export] public HSlider Theta1Slider;
    [Export] public HSlider Theta2Slider;
    [Export] public HSlider Theta3Slider;
    [Export] public Label Theta1Label;
    [Export] public Label Theta2Label;
    [Export] public Label Theta3Label;
    [Export] public Label EndEffectorPosLabel;

    private float _theta1, _theta2, _theta3;

    public override void _Ready()
    {
        Theta1Slider.MinValue = -180;
        Theta1Slider.MaxValue = 180;
        Theta2Slider.MinValue = -180;
        Theta2Slider.MaxValue = 180;
        Theta3Slider.MinValue = -180;
        Theta3Slider.MaxValue = 180;

        _theta1 = Joint2?.Rotation ?? 0f;
        _theta2 = Joint3?.Rotation ?? 0f;
        _theta3 = Joint4?.Rotation ?? 0f;

        Theta1Slider.Value = Mathf.RadToDeg(_theta1);
        Theta2Slider.Value = Mathf.RadToDeg(_theta2);
        Theta3Slider.Value = Mathf.RadToDeg(_theta3);

        Theta1Slider.ValueChanged += v => { _theta1 = Mathf.DegToRad((float)v); UpdateFk(); };
        Theta2Slider.ValueChanged += v => { _theta2 = Mathf.DegToRad((float)v); UpdateFk(); };
        Theta3Slider.ValueChanged += v => { _theta3 = Mathf.DegToRad((float)v); UpdateFk(); };

        UpdateFk();
    }

    private void UpdateFk()
    {
        Vector2 ee = ComputeFk(_theta1, _theta2, _theta3);

        if (EndEffectorPosLabel != null)
            EndEffectorPosLabel.Text = $"EE: ({ee.X:F1}, {ee.Y:F1})";

        if (Theta1Label != null)
            Theta1Label.Text = $"θ1: {Mathf.RadToDeg(_theta1):F1}°";
        if (Theta2Label != null)
            Theta2Label.Text = $"θ2: {Mathf.RadToDeg(_theta2):F1}°";
        if (Theta3Label != null)
            Theta3Label.Text = $"θ3: {Mathf.RadToDeg(_theta3):F1}°";

        ApplyAngles();
        QueueRedraw();
    }

    private Vector2 ComputeFk(float t1, float t2, float t3)
    {
        float x = L1 * Mathf.Cos(t1) + L2 * Mathf.Cos(t1 + t2) + L3 * Mathf.Cos(t1 + t2 + t3);
        float y = L1 * Mathf.Sin(t1) + L2 * Mathf.Sin(t1 + t2) + L3 * Mathf.Sin(t1 + t2 + t3);
        return new Vector2(x, y);
    }

    private void ApplyAngles()
    {
        if (Joint2 != null) Joint2.Rotation = _theta1;
        if (Joint3 != null) Joint3.Rotation = _theta2;
        if (Joint4 != null) Joint4.Rotation = _theta3;
    }

    private static float WrapAngle(float a)
    {
        while (a <= -Mathf.Pi) a += Mathf.Tau;
        while (a > Mathf.Pi) a -= Mathf.Tau;
        return a;
    }

    public override void _Draw()
    {
        if (Joint2 == null) return;

        Vector2 baseLocal = ToLocal(Joint2.GlobalPosition);
        float maxReach = L1 + L2 + L3;
        float minReach = Mathf.Abs(L1 - L2) + L3;

        DrawCircle(baseLocal, maxReach, new Color(0, 1, 0, 0.2f));
        DrawCircle(baseLocal, minReach, new Color(1, 0, 0, 0.2f));

        Vector2 eeLocal = ToLocal(Joint2.GlobalPosition) + ComputeFk(_theta1, _theta2, _theta3);
        DrawCircle(eeLocal, 5f, Colors.Green);

        float arrowLen = 50f;
        DrawLine(eeLocal, eeLocal + Vector2.Up * arrowLen, Colors.Green, 2f);
        DrawLine(eeLocal, eeLocal + Vector2.Down * arrowLen, Colors.Green, 2f);
        DrawLine(eeLocal, eeLocal + Vector2.Left * arrowLen, Colors.Green, 2f);
        DrawLine(eeLocal, eeLocal + Vector2.Right * arrowLen, Colors.Green, 2f);
    }
}
