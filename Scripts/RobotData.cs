using Godot;
using Godot.Collections;

/// <summary>
/// 机械臂数据模型 — Autoload 单例
/// 存储PRRR构型的DH参数、关节状态及物理参数
/// </summary>
public partial class RobotData : Node
{
    public static RobotData Instance { get; private set; }

    public override void _Ready()
    {
        Instance = this;
        InitializeDefaults();
    }

    #region 物理参数

    public float BaseHeight { get; private set; } = 5f;

    // 关节偏置 (px)
    public float Joint1Offset => d1Offset;
    public float Joint2Offset { get; private set; } = 40f;
    public float Joint3Offset { get; private set; } = 40f;
    public float Joint4Offset { get; private set; } = 40f;

    // 连杆长度 (px)
    public float Link2Length { get; private set; } = 168f;
    public float Link3Length { get; private set; } = 168f;
    public float Link4Length { get; private set; } = 168f;

    // 末端X偏移
    public float EndEffectorXOffset { get; private set; } = 0.200f;

    #endregion

    #region 关节状态（弧度）

    private float d1Offset;
    private const float D1Min = 0f;
    private const float D1Max = 45f;
    private const float ThetaMinDeg = -170f;
    private const float ThetaMaxDeg = 170f;

    public float D1Offset => d1Offset;
    public float Theta2 { get; private set; }
    public float Theta3 { get; private set; }
    public float Theta4 { get; private set; }

    public float ThetaMin => Mathf.DegToRad(ThetaMinDeg);
    public float ThetaMax => Mathf.DegToRad(ThetaMaxDeg);

    #endregion

    #region DH参数表 [theta, d, a, alpha, sigma, offset]

    private Array<float> j0_DH;
    private Array<float> j1_DH;
    private Array<float> j2_DH;
    private Array<float> j3_DH;
    private Array<float> j4_DH;
    private Array<float> end_DH;

    public Array<float> GetJointState()
    {
        return new Array<float> { 0, D1Offset, Theta2, Theta3, Theta4 };
    }

    public Array<Array<float>> GetDHParameters()
    {
        return new Array<Array<float>> { j0_DH, j1_DH, j2_DH, j3_DH, j4_DH, end_DH };
    }

    public Array<Vector2> GetJointLimits()
    {
        return new Array<Vector2>
        {
            Vector2.Zero,
            new Vector2(D1Min, D1Max),
            new Vector2(ThetaMin, ThetaMax),
            new Vector2(ThetaMin, ThetaMax),
            new Vector2(ThetaMin, ThetaMax),
            Vector2.Zero,
        };
    }

    #endregion

    #region 初始化

    private void InitializeDefaults()
    {
        j0_DH = new Array<float> { 0, BaseHeight, 0, 0, 0, 0 };
        j1_DH = new Array<float> { 0, 0, 0, 0, 1, 0 };
        j2_DH = new Array<float> { 0, Joint2Offset, 0, 0, 0, 0 };
        j3_DH = new Array<float> { 0, Joint3Offset, Link2Length, 0, 0, 0 };
        j4_DH = new Array<float> { 0, Joint4Offset, Link3Length, 0, 0, 0 };
        end_DH = new Array<float> { 0, 0, Link4Length + EndEffectorXOffset, 0, 0, 0 };

        Theta2 = Mathf.DegToRad(80f);
        Theta3 = Mathf.DegToRad(-160f);
        Theta4 = Mathf.DegToRad(80f);
        d1Offset = 0f;
    }

    #endregion

    #region 公共更新方法

    public void UpdateJointAngles(float t2, float t3, float t4)
    {
        Theta2 = t2;
        Theta3 = t3;
        Theta4 = t4;
        j2_DH[0] = Theta2;
        j3_DH[0] = Theta3;
        j4_DH[0] = Theta4;
    }

    public void UpdatePJointDisplacement(float displacement)
    {
        d1Offset = Mathf.Clamp(displacement, D1Min, D1Max);
        j1_DH[1] = d1Offset;
    }

    #endregion
}
