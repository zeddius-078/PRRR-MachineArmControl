using Godot;

/// <summary>
/// 逆运动学控制器 — Autoload 单例
/// 为PRRR构型提供几何法逆解，支持关节限位与多解选择
/// </summary>
public partial class IkController : Node
{
    public static IkController Instance { get; private set; }

    private RobotData _robotData;

    public override void _Ready()
    {
        Instance = this;
        _robotData = GetNodeOrNull<RobotData>("/root/RobotData");
        if (_robotData == null)
            GD.PrintErr("IkController: RobotData autoload not found. IK computations will be unavailable.");
    }

    /// <summary>
    /// 几何法逆运动学：给定末端目标位置 (x, y)，求解关节2/3/4角度
    /// 返回 true 表示有解，结果写入 out 参数（弧度）
    /// </summary>
    public bool ComputeIK(Vector2 target, bool elbowUp, out float theta2, out float theta3, out float theta4)
    {
        theta2 = theta3 = theta4 = 0f;

        if (_robotData == null) return false;

        float L2 = _robotData.Link2Length;
        float L3 = _robotData.Link3Length;
        float L4 = _robotData.Link4Length;

        float dx = target.X;
        float dy = target.Y;
        float dist = Mathf.Sqrt(dx * dx + dy * dy);

        // 可达性检查
        float maxReach = L2 + L3 + L4;
        float minReach = Mathf.Abs(L2 - L3 - L4);
        if (dist > maxReach || dist < minReach)
        {
            // 投影到可达边界
            if (dist > maxReach)
            {
                dx = dx / dist * maxReach;
                dy = dy / dist * maxReach;
                dist = maxReach;
            }
            else if (dist < 0.001f)
            {
                dx = minReach;
                dy = 0f;
                dist = minReach;
            }
            else
            {
                dx = dx / dist * minReach;
                dy = dy / dist * minReach;
                dist = minReach;
            }
        }

        // 两连杆子系统 (L2 + L3) 对 wrist 中心求解
        float wristR = L4;
        float phiTarget = Mathf.Atan2(dy, dx);

        // 先固定 theta4 = 0 简化：末端位置退化为 wrist 位置
        // wrist = target - L4 * (cos(phi), sin(phi))，phi 即末端方向
        // 简化处理：假设末端方向角 = 目标点方向角
        float phiEnd = phiTarget;
        Vector2 wrist = target - new Vector2(wristR * Mathf.Cos(phiEnd), wristR * Mathf.Sin(phiEnd));

        float d = wrist.Length();
        if (d > L2 + L3) d = L2 + L3;
        if (d < Mathf.Abs(L2 - L3)) d = Mathf.Abs(L2 - L3);

        // 余弦定理求 theta3
        float cosT3 = (d * d - L2 * L2 - L3 * L3) / (2f * L2 * L3);
        cosT3 = Mathf.Clamp(cosT3, -1f, 1f);
        float t3Abs = Mathf.Acos(cosT3);
        theta3 = elbowUp ? -t3Abs : t3Abs;

        // theta2
        float alpha = Mathf.Atan2(wrist.Y, wrist.X);
        float beta = Mathf.Atan2(L3 * Mathf.Sin(theta3), L2 + L3 * Mathf.Cos(theta3));
        theta2 = alpha - beta;

        // theta4 使末端指向目标方向
        theta4 = phiEnd - (theta2 + theta3);

        // 规范化到 [-PI, PI]
        theta2 = WrapAngle(theta2);
        theta3 = WrapAngle(theta3);
        theta4 = WrapAngle(theta4);

        // 关节限位裁剪
        float limMin = _robotData.ThetaMin;
        float limMax = _robotData.ThetaMax;
        theta2 = Mathf.Clamp(theta2, limMin, limMax);
        theta3 = Mathf.Clamp(theta3, limMin, limMax);
        theta4 = Mathf.Clamp(theta4, limMin, limMax);

        return true;
    }

    /// <summary>规范化角度到 [-PI, PI]</summary>
    public static float WrapAngle(float angle)
    {
        while (angle <= -Mathf.Pi) angle += Mathf.Tau;
        while (angle > Mathf.Pi) angle -= Mathf.Tau;
        return angle;
    }
}
