using Godot;
using System;

/// <summary>
/// 平面正运动学 Autoload。所有公开计算均委托给 PlanarArmKinematics。
/// </summary>
public partial class FkController : Node
{
    public static FkController Instance { get; private set; }

    private RobotData _robotData;
    private Vector2 _joint2Origin;
    private Vector2 _joint3Origin;
    private Vector2 _joint4Origin;
    private Vector2 _pickupPoint;

    public override void _Ready()
    {
        Instance = this;
        _robotData = GetNodeOrNull<RobotData>("/root/RobotData");
        if (_robotData == null)
            GD.PrintErr("FkController: RobotData autoload not found. FK computations will be unavailable.");
    }

    public void RecalcJointOrigins()
    {
        if (_robotData == null)
            return;

        PlanarJointPose pose = _robotData.PlanarPose;
        PlanarArmGeometry geometry = _robotData.PlanarGeometry;
        _joint2Origin = Vector2.Zero;
        _joint3Origin = AngleVector(pose.Theta1) * geometry.Link1Length;
        _joint4Origin = PlanarArmKinematics.WristPosition(geometry, pose, Vector2.Zero);
        _pickupPoint = PlanarArmKinematics.Forward(geometry, pose, Vector2.Zero);
    }

    /// <summary>兼容入口：返回实际取片点相对 Joint2 的 XY 位置。</summary>
    public Vector2 ComputeForwardKinematics(float theta2, float theta3, float theta4)
    {
        if (_robotData == null)
            return Vector2.Zero;

        return PlanarArmKinematics.Forward(
            _robotData.PlanarGeometry,
            new PlanarJointPose(theta2, theta3, theta4),
            Vector2.Zero);
    }

    public Vector2 ComputeForwardKinematics(PlanarJointPose pose, Vector2 basePosition)
    {
        if (_robotData == null)
            return basePosition;
        return PlanarArmKinematics.Forward(_robotData.PlanarGeometry, pose, basePosition);
    }

    public Vector2 ComputeWristPosition(PlanarJointPose pose, Vector2 basePosition)
    {
        if (_robotData == null)
            return basePosition;
        return PlanarArmKinematics.WristPosition(_robotData.PlanarGeometry, pose, basePosition);
    }

    /// <summary>
    /// 旧版“第三段指向基座”诊断。它不是搬运 Demo 的通用运动不变量，仅为兼容保留。
    /// </summary>
    public bool CheckL3ProjectionConstraint(float theta2, float theta3, float theta4)
    {
        if (_robotData == null)
            return false;

        PlanarJointPose pose = new(theta2, theta3, theta4);
        Vector2 wrist = PlanarArmKinematics.WristPosition(_robotData.PlanarGeometry, pose, Vector2.Zero);
        Vector2 pickup = PlanarArmKinematics.Forward(_robotData.PlanarGeometry, pose, Vector2.Zero);
        Vector2 toolVector = pickup - wrist;
        Vector2 toOrigin = -pickup;
        if (toolVector.LengthSquared() < 0.000001f || toOrigin.LengthSquared() < 0.000001f)
            return false;
        return toolVector.Normalized().Dot(toOrigin.Normalized()) > 0.999f;
    }

    private static Vector2 AngleVector(float angle) => new(Mathf.Cos(angle), Mathf.Sin(angle));
}
