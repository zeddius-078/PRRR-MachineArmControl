using Godot;

/// <summary>
/// 单臂逻辑结构配置。这里只保存运动学使用的长度、姿态和限位，不保存任何图片尺寸或视觉偏移。
/// </summary>
[GlobalClass]
public partial class ArmDefinition : Resource
{
    // 三段逻辑几何均使用 Rig 局部 model unit，与 PNG/SVG 的像素尺寸无关。
    [ExportGroup("Geometry")]
    [Export] public float ShoulderLength { get; set; } = 168f;
    [Export] public float ForearmLength { get; set; } = 168f;
    [Export] public Vector2 WristToMount { get; set; } = new(193f, 0f);
    [Export] public float ReachEpsilon { get; set; } = 0.5f;

    // Inspector 使用角度便于人工配置，交给数学内核前统一转换为弧度。
    [ExportGroup("Pose")]
    [Export] public Vector3 HomePoseDegrees { get; set; } = new(80f, -160f, 80f);
    // 参考程序化 Demo 允许关节连续转角；实验默认保留一整圈范围以复现其路径。
    // 真实设备限位应由后续机构数据替换，不能把该原型范围解释为工程规格。
    [Export] public Vector3 JointMinDegrees { get; set; } = new(-360f, -360f, -360f);
    [Export] public Vector3 JointMaxDegrees { get; set; } = new(360f, 360f, 360f);

    /// <summary>返回运动学与 Tween 实际使用的弧度制 Home 姿态。</summary>
    public PlanarJointPose HomePoseRadians => new(
        Mathf.DegToRad(HomePoseDegrees.X),
        Mathf.DegToRad(HomePoseDegrees.Y),
        Mathf.DegToRad(HomePoseDegrees.Z));

    /// <summary>把 Inspector 中的角度限位转换为纯数学内核使用的弧度限位。</summary>
    public PlanarJointLimits JointLimits => new(
        Mathf.DegToRad(JointMinDegrees.X), Mathf.DegToRad(JointMaxDegrees.X),
        Mathf.DegToRad(JointMinDegrees.Y), Mathf.DegToRad(JointMaxDegrees.Y),
        Mathf.DegToRad(JointMinDegrees.Z), Mathf.DegToRad(JointMaxDegrees.Z));

    /// <summary>在配置进入 Rig 前验证数值范围，避免半更新状态污染当前实验。</summary>
    public bool TryValidate(out string error)
    {
        if (!float.IsFinite(ShoulderLength) || ShoulderLength <= 0f ||
            !float.IsFinite(ForearmLength) || ForearmLength <= 0f)
        {
            error = "ShoulderLength and ForearmLength must be finite and greater than zero.";
            return false;
        }

        if (!IsFinite(WristToMount) || WristToMount.LengthSquared() <= 0.000001f)
        {
            error = "WristToMount must be a finite, non-zero vector.";
            return false;
        }

        if (!float.IsFinite(ReachEpsilon) || ReachEpsilon < 0f)
        {
            error = "ReachEpsilon must be finite and non-negative.";
            return false;
        }

        if (!IsFinite(HomePoseDegrees) || !IsFinite(JointMinDegrees) || !IsFinite(JointMaxDegrees))
        {
            error = "Home pose and joint limits must be finite.";
            return false;
        }

        if (JointMinDegrees.X > JointMaxDegrees.X ||
            JointMinDegrees.Y > JointMaxDegrees.Y ||
            JointMinDegrees.Z > JointMaxDegrees.Z)
        {
            error = "Each joint minimum must be less than or equal to its maximum.";
            return false;
        }

        // Home 姿态也必须遵守同一套关节限位，否则 Reset 无法保证返回合法状态。
        if (!JointLimits.Contains(HomePoseRadians))
        {
            error = "HomePoseDegrees must be inside the configured joint limits.";
            return false;
        }

        error = string.Empty;
        return true;
    }

    private static bool IsFinite(Vector2 value) => float.IsFinite(value.X) && float.IsFinite(value.Y);
    private static bool IsFinite(Vector3 value) =>
        float.IsFinite(value.X) && float.IsFinite(value.Y) && float.IsFinite(value.Z);
}
