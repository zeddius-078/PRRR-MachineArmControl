using Godot;

/// <summary>
/// 平面逆运动学 Autoload。
/// 权威入口 Solve() 返回精确/投影/限位失败状态、有效目标与残差。
/// </summary>
public partial class IkController : Node
{
    public static IkController Instance { get; private set; }
    public PlanarIkResult LastResult { get; private set; }

    private RobotData _robotData;

    public override void _Ready()
    {
        Instance = this;
        _robotData = GetNodeOrNull<RobotData>("/root/RobotData");
        if (_robotData == null)
            GD.PrintErr("IkController: RobotData autoload not found. IK computations will be unavailable.");
    }

    public PlanarIkResult Solve(
        Vector2 requestedTarget,
        float toolAngle,
        Vector2 basePosition,
        PlanarJointPose? reference = null,
        int preferredBendSign = 1,
        bool enforceJointLimits = true,
        Vector2 fallbackDirection = default,
        bool forcePreferredBend = false)
    {
        if (_robotData == null)
        {
            PlanarJointPose fallbackPose = reference ?? PlanarJointPose.Zero;
            LastResult = new PlanarIkResult(
                PlanarIkStatus.InvalidInput,
                PlanarIkProjectionReason.None,
                requestedTarget,
                requestedTarget,
                fallbackPose,
                0f,
                float.PositiveInfinity,
                PlanarArmKinematics.PhysicalBendSign(fallbackPose.Theta2));
            return LastResult;
        }

        PlanarJointPose referencePose = reference ?? _robotData.PlanarPose;
        LastResult = PlanarArmKinematics.Solve(
            _robotData.PlanarGeometry,
            requestedTarget,
            basePosition,
            toolAngle,
            referencePose,
            preferredBendSign,
            enforceJointLimits ? _robotData.RotationLimits : PlanarJointLimits.Unbounded,
            fallbackDirection,
            forcePreferredBend);
        return LastResult;
    }

    /// <summary>
    /// 旧版兼容入口。保持“工具朝向沿目标径向、elbowUp 选择物理弯折侧”的语义。
    /// 新代码应使用 Solve() 获取投影状态和残差。
    /// </summary>
    public bool ComputeIK(Vector2 target, bool elbowUp, out float theta2, out float theta3, out float theta4)
    {
        PlanarJointPose reference = _robotData?.PlanarPose ?? PlanarJointPose.Zero;
        float toolAngle = target.LengthSquared() > 0.000001f ? target.Angle() : reference.ToolAngle;
        int bendSign = elbowUp ? -1 : 1;
        PlanarIkResult result = Solve(
            target,
            toolAngle,
            Vector2.Zero,
            reference,
            bendSign,
            enforceJointLimits: true,
            fallbackDirection: AngleVector(toolAngle),
            forcePreferredBend: true);

        theta2 = result.Pose.Theta1;
        theta3 = result.Pose.Theta2;
        theta4 = result.Pose.Theta3;
        return result.Success;
    }

    public static float WrapAngle(float angle) => PlanarArmKinematics.WrapAngle(angle);

    private static Vector2 AngleVector(float angle) => new(Mathf.Cos(angle), Mathf.Sin(angle));
}
