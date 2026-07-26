using Godot;

/// <summary>
/// 基础 Autoload 自检入口：验证统一 FK/IK 的往返残差与投影状态。
/// </summary>
public partial class PRRR_Arm_Control : Node2D
{
    private FkController _fk;
    private IkController _ik;
    private RobotData _robotData;

    public override void _Ready()
    {
        _fk = GetNodeOrNull<FkController>("/root/FkController");
        _ik = GetNodeOrNull<IkController>("/root/IkController");
        _robotData = GetNodeOrNull<RobotData>("/root/RobotData");

        if (_fk == null)
            GD.PrintErr("PRRR_Arm_Control: FkController autoload not found.");
        if (_ik == null)
            GD.PrintErr("PRRR_Arm_Control: IkController autoload not found.");
        if (_robotData == null)
            GD.PrintErr("PRRR_Arm_Control: RobotData autoload not found.");

        ValidateUnifiedKinematics();
    }

    private void ValidateUnifiedKinematics()
    {
        if (_fk == null || _ik == null || _robotData == null)
            return;

        PlanarJointPose reference = _robotData.PlanarPose;
        Vector2 target = _fk.ComputeForwardKinematics(reference, Vector2.Zero);
        PlanarIkResult result = _ik.Solve(
            target,
            reference.ToolAngle,
            Vector2.Zero,
            reference,
            PlanarArmKinematics.PhysicalBendSign(reference.Theta2),
            enforceJointLimits: true,
            fallbackDirection: Vector2.Right);

        if (!result.Success || result.WasProjected || result.PositionResidual > 0.001f)
        {
            GD.PrintErr(
                "PRRR_Arm_Control: unified FK/IK self-check failed. " +
                $"status={result.Status}, projection={result.ProjectionReason}, " +
                $"positionResidual={result.PositionResidual:F6}, projectionResidual={result.ProjectionResidual:F6}");
            return;
        }

        GD.Print(
            "PRRR unified kinematics ready. " +
            $"pickup=({target.X:F2}, {target.Y:F2}), toolAngle={Mathf.RadToDeg(reference.ToolAngle):F2}deg, " +
            $"P-axis={_robotData.D1Offset:F2} (retained, not part of XY solve)");
    }
}
