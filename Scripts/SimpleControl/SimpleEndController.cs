using Godot;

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
		Vector2 dp = target - curEnd;

		ComputeJacobian(curEnd, out Vector2 J0, out Vector2 J1, out Vector2 J2);
		Vector3 dTheta = ComputeJointDeltas(J0, J1, J2, dp);

		float maxDt1 = Mathf.DegToRad(maxSpeedTDeg) * dt;
		float maxDt23 = Mathf.DegToRad(maxSpeedRDeg) * dt;
		dTheta.X = Mathf.Clamp(dTheta.X, -maxDt1, maxDt1);
		dTheta.Y = Mathf.Clamp(dTheta.Y, -maxDt23, maxDt23);
		dTheta.Z = Mathf.Clamp(dTheta.Z, -maxDt23, maxDt23);

		_theta1 += dTheta.X;
		_theta2 += dTheta.Y;
		_theta3 += dTheta.Z;

		_theta1 = WrapAngle(_theta1);
		_theta2 = WrapAngle(_theta2);
		_theta3 = WrapAngle(_theta3);

		ApplyJointRotations();
	}

	private void ComputeJacobian(Vector2 end, out Vector2 J0, out Vector2 J1, out Vector2 J2)
	{
		float t1 = _theta1, t2 = _theta2, t3 = _theta3;
		Vector2 basePos = joint1.GlobalPosition;

		_theta1 = t1 + NumericalEpsilon;
		ApplyJointRotations();
		Vector2 p1 = endEffectorVisual.GlobalPosition - basePos;

		_theta1 = t1;
		_theta2 = t2 + NumericalEpsilon;
		ApplyJointRotations();
		Vector2 p2 = endEffectorVisual.GlobalPosition - basePos;

		_theta2 = t2;
		_theta3 = t3 + NumericalEpsilon;
		ApplyJointRotations();
		Vector2 p3 = endEffectorVisual.GlobalPosition - basePos;

		_theta3 = t3;
		ApplyJointRotations();

		J0 = (p1 - end) / NumericalEpsilon;
		J1 = (p2 - end) / NumericalEpsilon;
		J2 = (p3 - end) / NumericalEpsilon;
	}

	private Vector3 ComputeJointDeltas(Vector2 J0, Vector2 J1, Vector2 J2, Vector2 dp)
	{
		float m11 = J0.X * J0.X + J1.X * J1.X + J2.X * J2.X;
		float m12 = J0.X * J0.Y + J1.X * J1.Y + J2.X * J2.Y;
		float m22 = J0.Y * J0.Y + J1.Y * J1.Y + J2.Y * J2.Y;

		float det = m11 * m22 - m12 * m12;

		float lambdaSq = 0f;
		if (det < minJr)
		{
			float t = 1f - det / minJr;
			lambdaSq = 0.01f * t * t;
		}

		float a = m11 + lambdaSq;
		float c = m22 + lambdaSq;
		float detDamped = a * c - m12 * m12;

		if (detDamped < 1e-12f)
			return Vector3.Zero;

		float invDet = 1f / detDamped;
		float d0 = ((J0.X * c - J0.Y * m12) * dp.X + (-J0.X * m12 + J0.Y * a) * dp.Y) * invDet;
		float d1 = ((J1.X * c - J1.Y * m12) * dp.X + (-J1.X * m12 + J1.Y * a) * dp.Y) * invDet;
		float d2 = ((J2.X * c - J2.Y * m12) * dp.X + (-J2.X * m12 + J2.Y * a) * dp.Y) * invDet;

		return new Vector3(d0, d1, d2);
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
