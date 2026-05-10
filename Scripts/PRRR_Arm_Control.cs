using Godot;

/// <summary>
/// 主控制器 — 场景节点
/// 在_Ready中验证正运动学及L3投影约束
/// </summary>
public partial class PRRR_Arm_Control : Node2D
{
    private FkController _fk;
    private RobotData _robotData;

    public override void _Ready()
    {
        _fk = GetNode<FkController>("/root/FkController");
        _robotData = GetNode<RobotData>("/root/RobotData");
        ResetToInitialState();
    }

    private void ResetToInitialState()
    {
        float t2 = _robotData.Theta2; // 80° → 弧度
        float t3 = _robotData.Theta3; // -160° → 弧度
        float t4 = _robotData.Theta4; // 80° → 弧度

        if (_fk.CheckL3ProjectionConstraint(t2, t3, t4))
            GD.Print("满足L3投影指向基座圆心的约束");
        else
            GD.Print("不满足约束，需要调整关节角度");

        Vector2 endPos = _fk.ComputeForwardKinematics(t2, t3, t4);
        GD.Print($"末端位置: X={endPos.X:F2}, Y={endPos.Y:F2}");
    }
}
