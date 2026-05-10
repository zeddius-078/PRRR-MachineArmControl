using Godot;

/// <summary>
/// 基于数值Jacobian T/R解耦的末端控制器
/// 通过直接读取Godot Transform链计算末端位置和Jacobian，
/// 消除解析FK参数与UI锚点布局之间的耦合误差。
/// </summary>
public partial class SimpleEndController : Node2D
{
	[Export] private TextureRect joint1;
	[Export] private TextureRect joint2;
	[Export] private TextureRect joint3;
	[Export] private TextureRect wafer;
	[Export] private TextureRect endEffectorVisual;

	[Export] private float initialTheta1Deg = 30f;
	[Export] private float initialTheta2Deg = -60f;
	[Export] private float initialTheta3Deg = 30f;

	[Export] private float maxSpeedTDeg = 60f;
	[Export] private float maxSpeedRDeg = 90f;
	[Export] private float minJr = 1e-3f;

	// 晶圆控制
	[Export] private Slider PosXSlider;
	[Export] private Label PosXLabel;
	[Export] private Slider PosYSlider;
	[Export] private Label PosYLabel;
	[Export] private TextureRect Part;
	[Export] private HSlider RSlider;
	[Export] private HSlider ThetaSlider;
	[Export] private Label RLabel;
	[Export] private Label ThetaLabel;

	private const float MaxRadius = 480f;
	private const float NumericalEpsilon = 0.001f;

	private float _theta1, _theta2, _theta3;

	public override void _Ready()
	{
		_theta1 = Mathf.DegToRad(initialTheta1Deg);
		_theta2 = Mathf.DegToRad(initialTheta2Deg);
		_theta3 = Mathf.DegToRad(initialTheta3Deg);
		ApplyJointRotations();

		PosXSlider.MinValue = -MaxRadius;
		PosXSlider.MaxValue = MaxRadius;
		PosYSlider.MinValue = -MaxRadius;
		PosYSlider.MaxValue = MaxRadius;

		PosXSlider.ValueChanged += v => OnPosXChanged((float)v);
		PosYSlider.ValueChanged += v => OnPosYChanged((float)v);
		RSlider.ValueChanged += v => OnRChanged((float)v);
		ThetaSlider.ValueChanged += v => OnThetaChanged((float)v);
	}

	public override void _Process(double delta)
	{
		if (wafer == null || joint1 == null || endEffectorVisual == null) return;

		float dt = (float)delta;

		Vector2 target = wafer.GlobalPosition - joint1.GlobalPosition;
		Vector2 curEnd = endEffectorVisual.GlobalPosition - joint1.GlobalPosition;

		float rCur = curEnd.Length();
		float rTarget = target.Length();
		if (rCur < 1e-6f) rCur = 1e-6f;

		float phiCur = Mathf.Atan2(curEnd.Y, curEnd.X);
		float phiTarget = Mathf.Atan2(target.Y, target.X);
		float dPhi = WrapAngle(phiTarget - phiCur);
		float dR = rTarget - rCur;

		float maxDt = Mathf.DegToRad(maxSpeedTDeg) * dt;
		float maxDr = Mathf.DegToRad(maxSpeedRDeg) * dt;
		float dThetaT = Mathf.Clamp(dPhi, -maxDt, maxDt);

		ComputeJacobian(curEnd, rCur, out float Jr, out float Jt);

		float dThetaR;
		if (Mathf.Abs(Jr) > minJr)
			dThetaR = Mathf.Clamp((dR - Jt * dThetaT) / Jr, -maxDr, maxDr);
		else
			dThetaR = 0f;

		_theta1 += dThetaT + dThetaR;
		_theta2 += -2f * dThetaR;
		_theta3 += dThetaR;

		_theta1 = WrapAngle(_theta1);
		_theta2 = WrapAngle(_theta2);
		_theta3 = WrapAngle(_theta3);

		ApplyJointRotations();
	}

	/// <summary>
	/// 数值Jacobian: 通过微扰各关节测量末端位移来计算 ∂p/∂θ
	/// v_r = [1, -2, 1]  — 径向运动方向
	/// v_t = [1, 0, 0]   — 切向运动方向
	/// </summary>
	private void ComputeJacobian(Vector2 end, float r, out float Jr, out float Jt)
	{
		float t1 = _theta1, t2 = _theta2, t3 = _theta3;
		Vector2 basePos = joint1.GlobalPosition;

		// 扰动 θ₁
		_theta1 = t1 + NumericalEpsilon;
		ApplyJointRotations();
		Vector2 p1 = endEffectorVisual.GlobalPosition - basePos;

		// 扰动 θ₂
		_theta1 = t1;
		_theta2 = t2 + NumericalEpsilon;
		ApplyJointRotations();
		Vector2 p2 = endEffectorVisual.GlobalPosition - basePos;

		// 扰动 θ₃
		_theta2 = t2;
		_theta3 = t3 + NumericalEpsilon;
		ApplyJointRotations();
		Vector2 p3 = endEffectorVisual.GlobalPosition - basePos;

		// 恢复原始角度
		_theta3 = t3;
		ApplyJointRotations();

		Vector2 J0 = (p1 - end) / NumericalEpsilon;
		Vector2 J1 = (p2 - end) / NumericalEpsilon;
		Vector2 J2 = (p3 - end) / NumericalEpsilon;

		Vector2 Jv_r = J0 - 2f * J1 + J2;
		Vector2 Jv_t = J0;

		Jr = (end.X * Jv_r.X + end.Y * Jv_r.Y) / r;
		Jt = (end.X * Jv_t.X + end.Y * Jv_t.Y) / r;
	}

	private void ApplyJointRotations()
	{
		if (joint1 != null) joint1.Rotation = _theta1;
		if (joint2 != null) joint2.Rotation = _theta2;
		if (joint3 != null) joint3.Rotation = _theta3;
	}

	#region 晶圆控制

	private Vector2 Origin => joint1?.GlobalPosition ?? Vector2.Zero;

	public override void _Input(InputEvent e)
	{
		if (e is InputEventMouseMotion motion && Input.IsActionPressed("click"))
			UpdatePart(ClampToCircle(motion.Position - Origin));
	}

	private Vector2 ClampToCircle(Vector2 offset)
	{
		return offset.Length() > MaxRadius ? offset.Normalized() * MaxRadius : offset;
	}

	private void UpdatePart(Vector2 offset)
	{
		Part.GlobalPosition = Origin + offset;

		PosXSlider.SetValueNoSignal(offset.X);
		PosYSlider.SetValueNoSignal(offset.Y);

		float r = offset.Length();
		float theta = Mathf.RadToDeg(Mathf.Atan2(offset.Y, offset.X));
		RSlider.SetValueNoSignal(r);
		ThetaSlider.SetValueNoSignal(theta);

		PosXLabel.Text = $"X: {offset.X:F1}";
		PosYLabel.Text = $"Y: {offset.Y:F1}";
		RLabel.Text = $"R: {r:F1}";
		ThetaLabel.Text = $"θ: {theta:F1}°";
	}

	private void OnPosXChanged(float v) => UpdatePart(ClampToCircle(new Vector2(v, (float)PosYSlider.Value)));
	private void OnPosYChanged(float v) => UpdatePart(ClampToCircle(new Vector2((float)PosXSlider.Value, v)));

	private void OnRChanged(float v)
	{
		float thetaRad = Mathf.DegToRad((float)ThetaSlider.Value);
		UpdatePart(ClampToCircle(new Vector2(v * Mathf.Cos(thetaRad), v * Mathf.Sin(thetaRad))));
	}

	private void OnThetaChanged(float v)
	{
		float r = (float)RSlider.Value;
		float thetaRad = Mathf.DegToRad(v);
		UpdatePart(ClampToCircle(new Vector2(r * Mathf.Cos(thetaRad), r * Mathf.Sin(thetaRad))));
	}

	#endregion

	private static float WrapAngle(float a)
	{
		while (a <= -Mathf.Pi) a += Mathf.Tau;
		while (a > Mathf.Pi) a -= Mathf.Tau;
		return a;
	}
}
