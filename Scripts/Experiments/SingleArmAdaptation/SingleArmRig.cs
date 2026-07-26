using Godot;

/// <summary>
/// 单臂逻辑骨架。维护 Joint 父子链、逻辑长度和 TCP/Socket，不读取 Sprite、纹理或透明边界。
/// </summary>
public partial class SingleArmRig : Node2D
{
    // 结构重新配置完成后通知视觉层刷新锚点映射。
    [Signal] public delegate void ConfigurationChangedEventHandler();

    // Node2D 承担逻辑旋转，Marker2D 只表示安装点和工具 Socket。
    [ExportGroup("Logical nodes")]
    [Export] public Node2D Joint2 { get; set; }
    [Export] public Node2D Joint3 { get; set; }
    [Export] public Node2D Joint4 { get; set; }
    [Export] public Marker2D ToolMount { get; set; }
    [Export] public Marker2D Tcp { get; set; }
    [Export] public Marker2D WaferSocket { get; set; }

    // 当前生效的逻辑 Resource，由上层 Demo 提供会话级副本。
    public ArmDefinition Arm { get; private set; }
    public EndEffectorDefinition EndEffector { get; private set; }
    public string LastError { get; private set; } = string.Empty;
    public bool IsConfigured { get; private set; }

    /// <summary>组合三段结构与 TCP 偏置，生成共享平面运动学内核的输入。</summary>
    public PlanarArmGeometry Geometry => IsConfigured
        ? new PlanarArmGeometry(
            Arm.ShoulderLength,
            Arm.ForearmLength,
            Arm.WristToMount + EndEffector.MountToTcp,
            Arm.ReachEpsilon)
        : default;

    /// <summary>从逻辑 Joint 节点读取当前弧度姿态。</summary>
    public PlanarJointPose CurrentPose => new(
        Joint2?.Rotation ?? 0f,
        Joint3?.Rotation ?? 0f,
        Joint4?.Rotation ?? 0f);

    // 对外统一暴露 Rig 局部模型坐标，父节点缩放只影响显示。
    public Vector2 TcpLocalPosition => Tcp == null ? Vector2.Zero : ToLocal(Tcp.GlobalPosition);
    public Vector2 WaferSocketLocalPosition => WaferSocket == null ? Vector2.Zero : ToLocal(WaferSocket.GlobalPosition);
    public PlanarJointPose HomePose => Arm?.HomePoseRadians ?? PlanarJointPose.Zero;

    /// <summary>校验并一次性更新 Joint、Mount、TCP 和 WaferSocket 的逻辑位置。</summary>
    public bool Configure(ArmDefinition arm, EndEffectorDefinition endEffector)
    {
        if (!ValidateNodeBindings(out string nodeError))
            return Fail(nodeError);
        if (arm == null)
            return Fail("ArmDefinition is missing.");
        if (!arm.TryValidate(out string armError))
            return Fail(armError);
        if (endEffector == null)
            return Fail("EndEffectorDefinition is missing.");
        if (!endEffector.TryValidate(out string toolError))
            return Fail(toolError);

        PlanarArmGeometry candidate = new(
            arm.ShoulderLength,
            arm.ForearmLength,
            arm.WristToMount + endEffector.MountToTcp,
            arm.ReachEpsilon);
        if (!candidate.IsValid)
            return Fail("The combined arm and end-effector geometry is invalid.");

        // 关节间距只来自逻辑定义，绝不使用对应图片的宽高。
        Arm = arm;
        EndEffector = endEffector;
        Joint2.Position = Vector2.Zero;
        Joint3.Position = new Vector2(Arm.ShoulderLength, 0f);
        Joint4.Position = new Vector2(Arm.ForearmLength, 0f);
        ToolMount.Position = Arm.WristToMount;
        Tcp.Position = EndEffector.MountToTcp;
        WaferSocket.Position = EndEffector.MountToWaferSocket;
        IsConfigured = true;
        LastError = string.Empty;
        ApplyPose(Arm.HomePoseRadians);
        EmitSignal(SignalName.ConfigurationChanged);
        return true;
    }

    /// <summary>在 Rig 局部坐标中求解 TCP，并只接受满足限位的精确解。</summary>
    public bool TrySolveTcp(Vector2 targetLocal, float toolAngleRadians, out PlanarIkResult result)
    {
        if (!IsConfigured)
        {
            result = default;
            LastError = "SingleArmRig is not configured.";
            return false;
        }

        // 以当前姿态和当前物理弯曲方向作为参考，减少解分支突然翻转。
        PlanarJointPose reference = CurrentPose;
        result = PlanarArmKinematics.Solve(
            Geometry,
            targetLocal,
            Vector2.Zero,
            toolAngleRadians,
            reference,
            PlanarArmKinematics.PhysicalBendSign(reference.Theta2),
            Arm.JointLimits,
            Vector2.Right);

        // 投影解或限位违规不会降级执行，防止 wafer 在未到位时切换归属。
        if (result.Status != PlanarIkStatus.Exact)
        {
            LastError = $"TCP target rejected: {result.Status}/{result.ProjectionReason}, residual={result.ProjectionResidual:F3}.";
            return false;
        }

        LastError = string.Empty;
        return true;
    }

    public bool IsPoseWithinLimits(PlanarJointPose pose) =>
        IsConfigured && Arm.JointLimits.Contains(pose);

    /// <summary>只写入三个逻辑 Joint 的旋转；视觉节点通过父子关系自然跟随。</summary>
    public void ApplyPose(PlanarJointPose pose)
    {
        if (Joint2 == null || Joint3 == null || Joint4 == null)
            return;
        Joint2.Rotation = pose.Theta1;
        Joint3.Rotation = pose.Theta2;
        Joint4.Rotation = pose.Theta3;
    }

    private bool ValidateNodeBindings(out string error)
    {
        if (Joint2 == null || Joint3 == null || Joint4 == null || ToolMount == null || Tcp == null || WaferSocket == null)
        {
            error = "SingleArmRig logical node bindings are incomplete.";
            return false;
        }

        error = string.Empty;
        return true;
    }

    private bool Fail(string error)
    {
        IsConfigured = false;
        LastError = error;
        GD.PushError(error);
        return false;
    }
}
