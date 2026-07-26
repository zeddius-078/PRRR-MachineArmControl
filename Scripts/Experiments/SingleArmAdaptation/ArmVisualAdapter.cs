using Godot;
using System.Collections.Generic;

/// <summary>
/// UI 素材适配层。把 Visual Kit 的 Source Marker 映射到 Rig 逻辑锚点，不参与 IK 或动作编排。
/// </summary>
public partial class ArmVisualAdapter : Node
{
    // 素材切换与标定失败通过信号反馈给实验入口。
    [Signal] public delegate void VisualKitChangedEventHandler(string resourcePath);
    [Signal] public delegate void VisualValidationFailedEventHandler(string reason);

    // 退化锚点直接拒绝；WaferSocket 允许的模型坐标残差与 Rig 验收门槛一致。
    private const float AnchorEpsilon = 0.0001f;
    private const float SocketTolerance = 0.5f;

    // 当前 Kit 拆出的视觉部件，切换 Kit 时统一释放。
    private readonly List<Node2D> _visualNodes = new();
    private Node2D _link1;
    private Node2D _link2;
    private Node2D _wrist;
    private Node2D _endEffector;
    private Marker2D _endSourceMount;
    private Marker2D _endSourceTcp;
    private Marker2D _endSourceWaferSocket;

    public SingleArmRig Rig { get; private set; }
    public PackedScene CurrentKit { get; private set; }
    public bool IsValid { get; private set; }
    public string LastError { get; private set; } = string.Empty;
    public float VisualEndpointResidual { get; private set; }
    public float WaferSocketResidual { get; private set; }

    /// <summary>绑定视觉需要跟随的逻辑 Rig。</summary>
    public void Configure(SingleArmRig rig)
    {
        Rig = rig;
    }

    /// <summary>实例化完整 Visual Kit，验证必需部件后挂接到相应逻辑 Joint。</summary>
    public bool SetVisualKit(PackedScene kit)
    {
        if (Rig == null || !Rig.IsConfigured)
            return Fail("ArmVisualAdapter requires a configured SingleArmRig.");
        if (kit == null)
            return Fail("Visual Kit is missing.");

        Node2D instance = kit.InstantiateOrNull<Node2D>();
        if (instance == null)
            return Fail("Visual Kit root must be Node2D.");

        // Kit 契约固定，缺少任一部件都不允许以半装配状态运行。
        string[] required =
        {
            "Base", "Joint2Cap", "Joint3Cap", "Joint4Cap",
            "Link1", "Link2", "Wrist", "EndEffector"
        };
        foreach (string name in required)
        {
            if (instance.GetNodeOrNull<Node2D>(name) == null)
            {
                instance.Free();
                return Fail($"Visual Kit is missing required part '{name}'.");
            }
        }

        ClearVisuals();
        CurrentKit = kit;

        // Reparent 后视觉只跟随逻辑节点；视觉变换不会反向写入 Joint。
        TakePart(instance, "Base", Rig);
        TakePart(instance, "Joint2Cap", Rig.Joint2);
        TakePart(instance, "Joint3Cap", Rig.Joint3);
        TakePart(instance, "Joint4Cap", Rig.Joint4);
        _link1 = TakePart(instance, "Link1", Rig.Joint2);
        _link2 = TakePart(instance, "Link2", Rig.Joint3);
        _wrist = TakePart(instance, "Wrist", Rig.Joint4);
        _endEffector = TakePart(instance, "EndEffector", Rig.ToolMount);
        instance.Free();

        _endSourceMount = _endEffector.GetNodeOrNull<Marker2D>("SourceMount");
        _endSourceTcp = _endEffector.GetNodeOrNull<Marker2D>("SourceTcp");
        _endSourceWaferSocket = _endEffector.GetNodeOrNull<Marker2D>("SourceWaferSocket");

        if (!RefreshVisuals())
            return false;

        EmitSignal(SignalName.VisualKitChanged, kit.ResourcePath);
        return true;
    }

    /// <summary>根据当前逻辑长度重新标定全部视觉部件并检查端点残差。</summary>
    public bool RefreshVisuals()
    {
        if (Rig == null || !Rig.IsConfigured || _link1 == null || _link2 == null || _wrist == null || _endEffector == null)
            return Fail("Visual Kit has not been instantiated.");

        // 每段连杆只把 SourceStart/SourceEnd 映射到逻辑起终点。
        VisualEndpointResidual = 0f;
        if (!FitPart(_link1, "SourceStart", "SourceEnd", new Vector2(Rig.Arm.ShoulderLength, 0f), out float link1Residual) ||
            !FitPart(_link2, "SourceStart", "SourceEnd", new Vector2(Rig.Arm.ForearmLength, 0f), out float link2Residual) ||
            !FitPart(_wrist, "SourceStart", "SourceEnd", Rig.Arm.WristToMount, out float wristResidual))
            return false;

        VisualEndpointResidual = Mathf.Max(link1Residual, Mathf.Max(link2Residual, wristResidual));
        if (_endSourceMount == null || _endSourceTcp == null || _endSourceWaferSocket == null)
            return Fail("EndEffector must contain SourceMount, SourceTcp and SourceWaferSocket Marker2D nodes.");

        // 末端以 SourceMount→SourceTcp 标定，再独立检查 SourceWaferSocket 残差。
        if (!TryComputeAnchorTransform(
                _endSourceMount.Position,
                _endSourceTcp.Position,
                Vector2.Zero,
                Rig.EndEffector.MountToTcp,
                out Transform2D endTransform))
            return Fail("EndEffector source or logical Mount-to-TCP anchors are degenerate.");

        _endEffector.Transform = endTransform;
        float mountResidual = (endTransform * _endSourceMount.Position).Length();
        float tcpResidual = (endTransform * _endSourceTcp.Position).DistanceTo(Rig.EndEffector.MountToTcp);
        VisualEndpointResidual = Mathf.Max(VisualEndpointResidual, Mathf.Max(mountResidual, tcpResidual));
        WaferSocketResidual = (endTransform * _endSourceWaferSocket.Position)
            .DistanceTo(Rig.EndEffector.MountToWaferSocket);

        // 多 Socket 不能同时满足时显式失败，不向动作算法加入素材补丁。
        if (VisualEndpointResidual > 0.01f)
            return Fail($"Visual endpoint residual exceeds tolerance: {VisualEndpointResidual:F4}.");
        if (WaferSocketResidual > SocketTolerance)
            return Fail($"Wafer socket residual exceeds tolerance: {WaferSocketResidual:F3}.");

        IsValid = true;
        LastError = string.Empty;
        return true;
    }

    /// <summary>
    /// 计算两点仿射标定：沿 Source 轴缩放到目标长度，垂直方向比例恒为 1。
    /// 因此透明画布、素材朝向和分辨率不会改变逻辑长度或连杆线宽。
    /// </summary>
    public static bool TryComputeAnchorTransform(
        Vector2 sourceStart,
        Vector2 sourceEnd,
        Vector2 targetStart,
        Vector2 targetEnd,
        out Transform2D transform)
    {
        transform = Transform2D.Identity;
        if (!IsFinite(sourceStart) || !IsFinite(sourceEnd) || !IsFinite(targetStart) || !IsFinite(targetEnd))
            return false;

        Vector2 sourceVector = sourceEnd - sourceStart;
        Vector2 targetVector = targetEnd - targetStart;
        float sourceLength = sourceVector.Length();
        float targetLength = targetVector.Length();
        if (sourceLength <= AnchorEpsilon || targetLength <= AnchorEpsilon)
            return false;

        // 分别建立 Source/Target 的轴向与法向基底，只在轴向应用长度比例。
        Vector2 sourceAxis = sourceVector / sourceLength;
        Vector2 sourceNormal = new(-sourceAxis.Y, sourceAxis.X);
        Vector2 targetAxis = targetVector / targetLength;
        Vector2 targetNormal = new(-targetAxis.Y, targetAxis.X);
        float axialScale = targetLength / sourceLength;

        Vector2 basisX = targetAxis * (axialScale * sourceAxis.X) + targetNormal * sourceNormal.X;
        Vector2 basisY = targetAxis * (axialScale * sourceAxis.Y) + targetNormal * sourceNormal.Y;
        Vector2 origin = targetStart - basisX * sourceStart.X - basisY * sourceStart.Y;
        transform = new Transform2D(basisX, basisY, origin);
        return true;
    }

    // 把单个视觉段的两个 Source Marker 映射到局部原点和逻辑终点。
    private bool FitPart(Node2D part, string startName, string endName, Vector2 targetEnd, out float residual)
    {
        residual = float.PositiveInfinity;
        Marker2D start = part.GetNodeOrNull<Marker2D>(startName);
        Marker2D end = part.GetNodeOrNull<Marker2D>(endName);
        if (start == null || end == null)
            return Fail($"Visual part '{part.Name}' must contain {startName} and {endName} Marker2D nodes.");

        if (!TryComputeAnchorTransform(start.Position, end.Position, Vector2.Zero, targetEnd, out Transform2D transform))
            return Fail($"Visual part '{part.Name}' has degenerate anchors.");

        part.Transform = transform;
        residual = Mathf.Max(
            (transform * start.Position).Length(),
            (transform * end.Position).DistanceTo(targetEnd));
        return true;
    }

    // 从临时 Kit 根节点取出部件，并挂到对应的逻辑父节点下。
    private Node2D TakePart(Node2D kit, string name, Node parent)
    {
        Node2D part = kit.GetNode<Node2D>(name);
        ClearOwnerRecursive(part);
        part.Reparent(parent, false);
        _visualNodes.Add(part);
        return part;
    }

    // 运行时重挂节点前清除场景 Owner，避免 Godot 对跨场景所有权发出警告。
    private static void ClearOwnerRecursive(Node node)
    {
        node.Owner = null;
        foreach (Node child in node.GetChildren())
            ClearOwnerRecursive(child);
    }

    private void ClearVisuals()
    {
        foreach (Node2D node in _visualNodes)
        {
            if (GodotObject.IsInstanceValid(node))
                node.Free();
        }
        _visualNodes.Clear();
        _link1 = null;
        _link2 = null;
        _wrist = null;
        _endEffector = null;
    }

    private bool Fail(string reason)
    {
        IsValid = false;
        LastError = reason;
        EmitSignal(SignalName.VisualValidationFailed, reason);
        GD.PushError(reason);
        return false;
    }

    private static bool IsFinite(Vector2 value) => float.IsFinite(value.X) && float.IsFinite(value.Y);
}
