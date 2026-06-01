using Godot;

/// <summary>
/// 正运动学控制器 — Autoload 单例
/// 提供PRRR构型的正运动学计算及L3投影约束校验
/// </summary>
public partial class FkController : Node
{
    public static FkController Instance { get; private set; }

    private RobotData _robotData;

    public override void _Ready()
    {
        Instance = this;
        _robotData = GetNodeOrNull<RobotData>("/root/RobotData");
        if (_robotData == null)
            GD.PrintErr("FkController: RobotData autoload not found. FK computations will be unavailable.");
    }

    // 各关节原点 (XY平面，Z隐含)
    private Vector2 _o1, _o2, _o3, _o4;

    /// <summary>根据当前RobotData状态重新计算各关节原点</summary>
    public void RecalcJointOrigins()
    {
        if (_robotData == null) return;

        var js = _robotData.GetJointState();
        float d1 = js[1];
        float t2 = js[2], t3 = js[3], t4 = js[4];

        float L2 = _robotData.Link2Length;
        float L3 = _robotData.Link3Length;
        float L4 = _robotData.Link4Length;
        float d2 = _robotData.Joint2Offset;
        float d3 = _robotData.Joint3Offset;

        _o1 = Vector2.Zero;
        _o2 = new Vector2(L2 * Mathf.Cos(t2), L2 * Mathf.Sin(t2));
        _o3 = new Vector2(
            L2 * Mathf.Cos(t2) + L3 * Mathf.Cos(t2 + t3),
            L2 * Mathf.Sin(t2) + L3 * Mathf.Sin(t2 + t3)
        );
        _o4 = new Vector2(
            _o3.X + L4 * Mathf.Cos(t2 + t3 + t4),
            _o3.Y + L4 * Mathf.Sin(t2 + t3 + t4)
        );
    }

    /// <summary>
    /// 计算末端执行器的XY位置（2D正运动学）
    /// 注意：所有角度均为弧度
    /// </summary>
    public Vector2 ComputeForwardKinematics(float theta2, float theta3, float theta4)
    {
        if (_robotData == null) return Vector2.Zero;

        float L2 = _robotData.Link2Length;
        float L3 = _robotData.Link3Length;
        float L4 = _robotData.Link4Length;

        float t23 = theta2 + theta3;
        float t234 = theta2 + theta3 + theta4;

        return new Vector2(
            L2 * Mathf.Cos(theta2) + L3 * Mathf.Cos(t23) + L4 * Mathf.Cos(t234),
            L2 * Mathf.Sin(theta2) + L3 * Mathf.Sin(t23) + L4 * Mathf.Sin(t234)
        );
    }

    /// <summary>
    /// 检查L3连杆投影是否指向基座圆心（平面约束）
    /// 即O₃→O₄的XY投影向量与O₄→原点向量同向
    /// </summary>
    public bool CheckL3ProjectionConstraint(float theta2, float theta3, float theta4)
    {
        if (_robotData == null) return false;

        float L2 = _robotData.Link2Length;
        float L3 = _robotData.Link3Length;
        float L4 = _robotData.Link4Length;

        float t23 = theta2 + theta3;
        float phi = theta2 + theta3 + theta4;

        Vector2 o3 = new(L2 * Mathf.Cos(theta2) + L3 * Mathf.Cos(t23),
                         L2 * Mathf.Sin(theta2) + L3 * Mathf.Sin(t23));
        Vector2 o4 = new(o3.X + L4 * Mathf.Cos(phi),
                         o3.Y + L4 * Mathf.Sin(phi));

        Vector2 l3Proj = o4 - o3;
        Vector2 toOrigin = -o4;

        if (l3Proj.LengthSquared() < 0.000001f || toOrigin.LengthSquared() < 0.000001f)
            return false;

        l3Proj = l3Proj.Normalized();
        toOrigin = toOrigin.Normalized();
        return l3Proj.Dot(toOrigin) > 0.999f;
    }
}
