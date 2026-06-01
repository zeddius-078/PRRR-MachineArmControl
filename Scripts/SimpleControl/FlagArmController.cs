using Godot;

public partial class FlagArmController : Node2D
{
    [Export] private Slider joint2Slider;
    [Export] private Label joint2_Arg;
    [Export] private Slider joint3Slider;
    [Export] private Label joint3_Arg;
    [Export] private Slider joint4Slider;
    [Export] private Label joint4_Arg;
    [Export] private Label joint5_Arg;
    [Export] private Label joint6_Arg;
    [Export] private Button rotateButton;
    [Export] private Button extendButton;

    [Export] private Slider effectorX_Slider;
    [Export] private Label effectorX_Pos;
    [Export] private Slider effectorY_Slider;
    [Export] private Label effectorY_Pos;

    [Export] private TextureRect basePlate;
    [Export] private TextureRect armAssembly;
    [Export] private TextureRect joint2;
    [Export] private TextureRect joint3;
    [Export] private TextureRect joint4;
    [Export] private TextureRect joint5;
    [Export] private TextureRect joint6;
    [Export] private TextureRect endEffector;

    // 关节角度（度）— 上链
    private float _joint2Deg = 30f;
    private float _joint3Deg = -60f;
    private float _joint4Deg = 30f;

    // 底座旋转
    private bool _rotating;
    private const float BaseRotSpeed = 45f;

    // 伸出/缩回动画
    private bool _extended;
    private float _targetJ2Deg = 30f;
    private float _targetJ3Deg = -60f;
    private float _targetJ4Deg = 30f;
    private float _fromJ2Deg;
    private float _fromJ3Deg;
    private float _fromJ4Deg;
    private float _lerpT;
    private const float AnimDuration = 0.5f;

    public override void _Ready()
    {
        joint2Slider.MinValue = -360f;
        joint2Slider.MaxValue = 360f;
        joint2Slider.Value = _joint2Deg;
        joint2_Arg.Text = _joint2Deg.ToString();

        joint3Slider.MinValue = -360f;
        joint3Slider.MaxValue = 360f;
        joint3Slider.Value = _joint3Deg;
        joint3_Arg.Text = _joint3Deg.ToString();

        joint4Slider.MinValue = -360f;
        joint4Slider.MaxValue = 360f;
        joint4Slider.Value = _joint4Deg;
        joint4_Arg.Text = _joint4Deg.ToString();

        joint5_Arg.Text = (-_joint2Deg).ToString();
        joint6_Arg.Text = (-_joint3Deg).ToString();

        effectorX_Slider.MinValue = -600f;
        effectorX_Slider.MaxValue = 600f;
        effectorY_Slider.MinValue = -600f;
        effectorY_Slider.MaxValue = 600f;

        joint2Slider.ValueChanged += v => SetJointAngle(2, (float)v);
        joint3Slider.ValueChanged += v => SetJointAngle(3, (float)v);
        joint4Slider.ValueChanged += v => SetJointAngle(4, (float)v);
        rotateButton.Pressed += ToggleRotate;
        extendButton.Pressed += ToggleExtend;
    }

    private void SetJointAngle(int joint, float degrees)
    {
        switch (joint)
        {
            case 2: _joint2Deg = degrees; break;
            case 3: _joint3Deg = degrees; break;
            case 4: _joint4Deg = degrees; break;
        }
        ApplyJointRotations();
    }

    private void ApplyJointRotations()
    {
        joint2_Arg.Text = _joint2Deg.ToString("F2");
        joint3_Arg.Text = _joint3Deg.ToString("F2");
        joint4_Arg.Text = _joint4Deg.ToString("F2");
        joint5_Arg.Text = (-_joint2Deg).ToString("F2");
        joint6_Arg.Text = (-_joint3Deg).ToString("F2");

        joint2.Rotation = Mathf.DegToRad(_joint2Deg);
        joint3.Rotation = Mathf.DegToRad(_joint3Deg);
        joint4.Rotation = Mathf.DegToRad(_joint4Deg);
        joint5.Rotation = Mathf.DegToRad(-_joint2Deg);
        joint6.Rotation = Mathf.DegToRad(-_joint3Deg);

        joint2Slider.SetValueNoSignal(_joint2Deg);
        joint3Slider.SetValueNoSignal(_joint3Deg);
        joint4Slider.SetValueNoSignal(_joint4Deg);

        UpdateEffectorDisplay();
    }

    private void UpdateEffectorDisplay()
    {
        if (endEffector == null || joint2 == null)
            return;

        Vector2 eeLocal = endEffector.GlobalPosition - joint2.GlobalPosition;
        effectorX_Slider.SetValueNoSignal(eeLocal.X);
        effectorY_Slider.SetValueNoSignal(eeLocal.Y);
        effectorX_Pos.Text = eeLocal.X.ToString("F1");
        effectorY_Pos.Text = eeLocal.Y.ToString("F1");
    }

    #region 按钮功能

    private void ToggleRotate() => _rotating = !_rotating;

    private void ToggleExtend()
    {
        _extended = !_extended;
        _fromJ2Deg = _joint2Deg;
        _fromJ3Deg = _joint3Deg;
        _fromJ4Deg = _joint4Deg;

        float delta = 90f;
        if (_extended)
        {
            _targetJ2Deg = _fromJ2Deg - delta;
            _targetJ3Deg = _fromJ3Deg + 2f * delta;
            _targetJ4Deg = _fromJ4Deg - delta;
        }
        else
        {
            _targetJ2Deg = _fromJ2Deg + delta;
            _targetJ3Deg = _fromJ3Deg - 2f * delta;
            _targetJ4Deg = _fromJ4Deg + delta;
        }
        _lerpT = 0f;
    }

    #endregion

    public override void _Process(double delta)
    {
        float dt = (float)delta;

        if (_rotating)
        {
            _joint2Deg += BaseRotSpeed * dt;
            ApplyJointRotations();
        }

        if (_lerpT < 1f)
        {
            _lerpT += dt / AnimDuration;
            _lerpT = Mathf.Min(_lerpT, 1f);

            _joint2Deg = Mathf.Lerp(_fromJ2Deg, _targetJ2Deg, _lerpT);
            _joint3Deg = Mathf.Lerp(_fromJ3Deg, _targetJ3Deg, _lerpT);
            _joint4Deg = Mathf.Lerp(_fromJ4Deg, _targetJ4Deg, _lerpT);
            ApplyJointRotations();
        }
    }
}
