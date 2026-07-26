using Godot;
using Godot.Collections;
using System;
using System.IO;

/// <summary>参考程序化传片路径中的最小运动段类型。</summary>
public enum SingleArmPathSegmentKind
{
    Centered,
    Radial,
    Transition,
    Inline
}

/// <summary>
/// 一段已经规划完成的单臂路径。径向/对心段保存关节姿态，
/// 过渡/直排段保存 TCP 端点和片叉朝向，由执行层逐帧求解 IK。
/// </summary>
public readonly struct SingleArmPathSegment
{
    public SingleArmPathSegmentKind Kind { get; }
    public Vector2 A { get; }
    public Vector2 B { get; }
    public float AngleA { get; }
    public float AngleB { get; }
    public float Duration { get; }
    public bool HasJointPose { get; }
    public PlanarJointPose PoseA { get; }
    public PlanarJointPose PoseB { get; }
    public float Length => A.DistanceTo(B);

    public SingleArmPathSegment(
        SingleArmPathSegmentKind kind,
        Vector2 a,
        Vector2 b,
        float angleA,
        float angleB,
        float duration)
    {
        Kind = kind;
        A = a;
        B = b;
        AngleA = angleA;
        AngleB = angleB;
        Duration = duration;
        HasJointPose = false;
        PoseA = PlanarJointPose.Zero;
        PoseB = PlanarJointPose.Zero;
    }

    public SingleArmPathSegment(
        SingleArmPathSegmentKind kind,
        Vector2 a,
        Vector2 b,
        float angleA,
        float angleB,
        float duration,
        PlanarJointPose poseA,
        PlanarJointPose poseB)
    {
        Kind = kind;
        A = a;
        B = b;
        AngleA = angleA;
        AngleB = angleB;
        Duration = duration;
        HasJointPose = true;
        PoseA = poseA;
        PoseB = poseB;
    }
}

/// <summary>
/// 一个工位伸出路径的不可变结果。缩回过程直接反向采样同一组 Segments，
/// 从数据结构上保证“缩回是伸出的完整逆过程”。
/// </summary>
public readonly struct SingleArmReferencePath
{
    public bool IsCentered { get; }
    public Vector2 TargetLocal { get; }
    public Vector2 InlineStartLocal { get; }
    public Vector2 HomeLocal { get; }
    public SingleArmPathSegment[] Segments { get; }
    public float TotalDuration { get; }
    public float TotalLength { get; }

    public SingleArmReferencePath(
        bool isCentered,
        Vector2 targetLocal,
        Vector2 inlineStartLocal,
        Vector2 homeLocal,
        SingleArmPathSegment[] segments)
    {
        IsCentered = isCentered;
        TargetLocal = targetLocal;
        InlineStartLocal = inlineStartLocal;
        HomeLocal = homeLocal;
        Segments = segments ?? System.Array.Empty<SingleArmPathSegment>();
        TotalDuration = 0f;
        TotalLength = 0f;
        foreach (SingleArmPathSegment segment in Segments)
        {
            TotalDuration += segment.Duration;
            TotalLength += segment.Length;
        }
    }
}

/// <summary>
/// 可在纯 .NET 测试中使用的参考阶段时长快照。
/// Godot 场景从 AnimationProfile 生成它，数学层因此不需要实例化 Resource。
/// </summary>
public readonly struct SingleArmReferenceTiming
{
    public static SingleArmReferenceTiming Default => new(0.85f, 0.72f, 1.15f, 1.65f, 90f, 90f);

    public float RadialDuration { get; }
    public float TransitionDuration { get; }
    public float InlineDuration { get; }
    public float CenteredDuration { get; }
    public float BaselineJointSpeed { get; }
    public float CurrentJointSpeed { get; }

    public SingleArmReferenceTiming(
        float radialDuration,
        float transitionDuration,
        float inlineDuration,
        float centeredDuration,
        float baselineJointSpeed,
        float currentJointSpeed)
    {
        RadialDuration = radialDuration;
        TransitionDuration = transitionDuration;
        InlineDuration = inlineDuration;
        CenteredDuration = centeredDuration;
        BaselineJointSpeed = baselineJointSpeed;
        CurrentJointSpeed = currentJointSpeed;
    }

    public bool IsValid =>
        IsPositiveFinite(RadialDuration) && IsPositiveFinite(TransitionDuration) &&
        IsPositiveFinite(InlineDuration) && IsPositiveFinite(CenteredDuration) &&
        IsPositiveFinite(BaselineJointSpeed) && IsPositiveFinite(CurrentJointSpeed);

    public float Resolve(float baseDuration) =>
        Mathf.Max(0.001f, baseDuration) * (BaselineJointSpeed / Mathf.Max(CurrentJointSpeed, 0.001f));

    private static bool IsPositiveFinite(float value) => float.IsFinite(value) && value > 0f;
}

/// <summary>
/// 单臂素材适配实验的场景入口。
/// 负责连接逻辑骨架、视觉适配器、动画执行器和实验面板，本身不实现运动学算法。
/// </summary>
public partial class SingleArmDemo : Node2D
{
    private const float ReferenceCenterLineTolerance = 8f;
    private const float ReferenceRadialClearance = 35f;
    private const float ReferenceRadialEndMargin = 8f;
    private const float ReferenceRadialSearchStep = 0.05f;
    private const int ReferenceRadialSearchIterations = 200;

    // 固定验证目标均使用 Rig 局部模型坐标，避免父节点位置或缩放进入运动学计算。
    // 两个非对心目标沿 +X 工位方向布置，用于验证参考 Demo 的三段式伸出与完整逆向撤回。
    private static readonly Vector2 TargetALocal = new(500f, -160f);
    private static readonly Vector2 TargetBLocal = new(500f, 160f);
    private const float TargetAAngle = 0f;
    private const float TargetBAngle = 0f;
    private const float ReferenceInlineStroke = 180f;
    private const float ReferenceHomeRadius = 180f;
    private const float TcpTolerance = 0.5f;

    // 场景节点引用由 Inspector 绑定，运行时不按图片尺寸查找或推导机构节点。
    [ExportGroup("Runtime nodes")]
    [Export] public SingleArmRig Rig { get; set; }
    [Export] public ArmVisualAdapter VisualAdapter { get; set; }
    [Export] public MotionExecutor Motion { get; set; }
    [Export] public Marker2D TargetA { get; set; }
    [Export] public Marker2D TargetB { get; set; }
    [Export] public Sprite2D Wafer { get; set; }

    // 逻辑结构与动画参数分别使用独立 Resource，启动时会深复制为会话配置。
    [ExportGroup("Definitions")]
    [Export] public ArmDefinition DefaultArmDefinition { get; set; }
    [Export] public EndEffectorDefinition DefaultEndEffectorDefinition { get; set; }
    [Export] public AnimationProfile DefaultAnimationProfile { get; set; }
    [Export] public AnimationProfile SlowAnimationProfile { get; set; }

    // Visual Kit 是可整体替换的视觉场景，不参与关节角和 TCP 的求解。
    [ExportGroup("Visual kits")]
    [Export] public PackedScene BaselineVisualKit { get; set; }
    [Export] public PackedScene CalibrationVisualKit { get; set; }

    // 以下三个对象都是运行时副本，面板调参不会写回项目中的 .tres 设计资产。
    private ArmDefinition _armDefinition;
    private EndEffectorDefinition _endEffectorDefinition;
    private AnimationProfile _animationProfile;

    // 实验面板控件缓存。
    private OptionButton _visualKitOption;
    private OptionButton _animationProfileOption;
    private SpinBox _shoulderLength;
    private SpinBox _forearmLength;
    private SpinBox _wristX;
    private SpinBox _wristY;
    private SpinBox _tcpX;
    private SpinBox _tcpY;
    private SpinBox _waferX;
    private SpinBox _waferY;
    private Button _applyButton;
    private Button _runButton;
    private Button _pauseButton;
    private Button _resetButton;
    private CheckButton _debugCheck;
    private Label _statusLabel;
    private Label _phaseLabel;
    private Label _residualLabel;

    // 固定验证序列及残差统计状态。
    private bool _debugVisible = true;
    private bool _waferAttached;
    private bool _sequenceRunning;
    private int _sequenceStep;
    private bool _expectTcpResidual;
    private Vector2 _expectedTcp;
    private float _maxTcpResidual;
    private bool _validationFinished = true;
    private bool _validationSuccess;
    private string _validationError = string.Empty;
    private SingleArmReferencePath _sourcePath;
    private SingleArmReferencePath _destinationPath;

    // C# Headless 自检状态；不依赖 GDScript 测试入口。
    private bool _headlessSmoke;
    private int _headlessCase;
    private int _headlessPauseState;
    private int _headlessPauseFrames;
    private Vector2 _headlessPausedTcp;
    private bool _headlessOverallSuccess = true;

    /// <summary>
    /// 把参考 Demo 的“对心径向”或“径向→过渡→直排”几何转换为可播放路径。
    /// 本方法只依赖逻辑几何和 AnimationProfile，不读取 Sprite、纹理尺寸或透明边界。
    /// </summary>
    public static bool TryBuildReferencePath(
        PlanarArmGeometry geometry,
        Vector2 targetLocal,
        float inlineStroke,
        float homeRadius,
        AnimationProfile profile,
        PlanarJointPose referencePose,
        PlanarJointLimits limits,
        out SingleArmReferencePath path,
        out string error)
    {
        if (profile == null)
        {
            error = "Reference path requires an AnimationProfile.";
            path = default;
            return false;
        }
        if (!profile.TryValidate(out error))
        {
            path = default;
            return false;
        }

        SingleArmReferenceTiming timing = new(
            profile.ReferenceRadialDuration,
            profile.ReferenceTransitionDuration,
            profile.ReferenceInlineDuration,
            profile.ReferenceCenteredDuration,
            profile.ReferenceSpeedBaselineDegPerSecond,
            profile.MaxJointSpeedDegPerSecond);
        return TryBuildReferencePath(
            geometry,
            targetLocal,
            inlineStroke,
            homeRadius,
            timing,
            referencePose,
            limits,
            out path,
            out error);
    }

    /// <summary>纯 C# 路径构建入口，供数学单元测试和 Godot 运行时共同复用。</summary>
    public static bool TryBuildReferencePath(
        PlanarArmGeometry geometry,
        Vector2 targetLocal,
        float inlineStroke,
        float homeRadius,
        SingleArmReferenceTiming timing,
        PlanarJointPose referencePose,
        PlanarJointLimits limits,
        out SingleArmReferencePath path,
        out string error)
    {
        path = default;
        if (!geometry.IsValid)
        {
            error = "Reference path requires valid arm geometry.";
            return false;
        }
        if (!IsFinite(targetLocal) || !float.IsFinite(inlineStroke) || inlineStroke <= 0f ||
            !float.IsFinite(homeRadius) || homeRadius <= 0f)
        {
            error = "Reference path target, inline stroke and home radius must be finite and valid.";
            return false;
        }
        if (!timing.IsValid)
        {
            error = "Reference path timing values must be finite and greater than zero.";
            return false;
        }

        Vector2 motionDirection = DominantAxisDirection(targetLocal);
        Vector2 sideTangent = new(-motionDirection.Y, motionDirection.X);
        float lateralOffset = targetLocal.Dot(sideTangent);
        bool centered = Mathf.Abs(lateralOffset) <= ReferenceCenterLineTolerance;
        Vector2 radialDirection = centered
            ? motionDirection
            : SafeNormalize(targetLocal, motionDirection);
        Vector2 inlineStart = targetLocal - motionDirection * inlineStroke;
        Vector2 home = radialDirection * homeRadius;
        float radialAngle = radialDirection.Angle();
        float inlineAngle = motionDirection.Angle();
        float homeToolAngle = centered ? inlineAngle : radialAngle;

        float targetRadius;
        if (centered)
        {
            targetRadius = targetLocal.Length();
        }
        else
        {
            float inlineStartRadius = inlineStart.Length();
            float inlineStartProjection = inlineStart.Dot(radialDirection);
            float radialUpper = Mathf.Max(homeRadius + ReferenceRadialClearance, inlineStartRadius - ReferenceRadialEndMargin);
            targetRadius = Mathf.Clamp(
                inlineStartProjection,
                homeRadius + ReferenceRadialClearance,
                radialUpper);
        }

        // 参考径向关系固定使用 ΔJ2:ΔJ3:ΔJ4=1:-2:1。
        // 因此 Home 的折叠分支不能只按“离当前角度最近”选择，还必须能沿正向参数到达径向终点。
        float side = Cross(motionDirection, radialDirection);
        int preferredSign = Mathf.Abs(side) > 0.001f
            ? (side >= 0f ? 1 : -1)
            : PlanarArmKinematics.PhysicalBendSign(referencePose.Theta2);
        PlanarIkResult homeResult = default;
        PlanarJointPose radialEndPose = PlanarJointPose.Zero;
        Vector2 radialEnd = Vector2.Zero;
        bool radialFound = false;

        for (int attempt = 0; attempt < 2; attempt++)
        {
            int bendSign = attempt == 0 ? preferredSign : -preferredSign;
            PlanarIkResult candidateHome = PlanarArmKinematics.Solve(
                geometry,
                home,
                Vector2.Zero,
                homeToolAngle,
                referencePose,
                bendSign,
                limits,
                radialDirection,
                forcePreferredBend: true);
            if (candidateHome.Status != PlanarIkStatus.Exact)
                continue;
            if (!TryFindRadialPose(
                    geometry,
                    candidateHome.Pose,
                    radialDirection,
                    targetRadius,
                    limits,
                    out radialEndPose,
                    out radialEnd))
                continue;

            homeResult = candidateHome;
            radialFound = true;
            break;
        }

        if (!radialFound)
        {
            error = "Reference radial segment cannot reach its target without violating joint limits.";
            return false;
        }

        if (centered)
        {
            SingleArmPathSegment centeredSegment = new(
                SingleArmPathSegmentKind.Centered,
                home,
                radialEnd,
                homeResult.Pose.ToolAngle,
                radialEndPose.ToolAngle,
                timing.Resolve(timing.CenteredDuration),
                homeResult.Pose,
                radialEndPose);
            path = new SingleArmReferencePath(true, targetLocal, inlineStart, home, new[] { centeredSegment });
            error = string.Empty;
            return true;
        }

        SingleArmPathSegment radial = new(
            SingleArmPathSegmentKind.Radial,
            home,
            radialEnd,
            radialAngle,
            radialAngle,
            timing.Resolve(timing.RadialDuration),
            homeResult.Pose,
            radialEndPose);
        SingleArmPathSegment transition = new(
            SingleArmPathSegmentKind.Transition,
            radialEnd,
            inlineStart,
            radialAngle,
            inlineAngle,
            timing.Resolve(timing.TransitionDuration));
        SingleArmPathSegment inline = new(
            SingleArmPathSegmentKind.Inline,
            inlineStart,
            targetLocal,
            inlineAngle,
            inlineAngle,
            timing.Resolve(timing.InlineDuration));
        path = new SingleArmReferencePath(false, targetLocal, inlineStart, home, new[] { radial, transition, inline });
        error = string.Empty;
        return true;
    }

    private static bool TryFindRadialPose(
        PlanarArmGeometry geometry,
        PlanarJointPose homePose,
        Vector2 radialDirection,
        float targetRadius,
        PlanarJointLimits limits,
        out PlanarJointPose bestPose,
        out Vector2 bestTcp)
    {
        bestPose = homePose;
        bestTcp = PlanarArmKinematics.Forward(geometry, homePose, Vector2.Zero);
        float bestDifference = float.PositiveInfinity;
        float previousExtension = 0f;
        float previousRadialDistance = bestTcp.Dot(radialDirection);
        bool hasPrevious = limits.Contains(homePose);
        bool found = false;

        for (int index = 0; index < ReferenceRadialSearchIterations; index++)
        {
            float extension = index * ReferenceRadialSearchStep;
            PlanarJointPose candidate = new(
                homePose.Theta1 + extension,
                homePose.Theta2 - 2f * extension,
                homePose.Theta3 + extension);
            if (!limits.Contains(candidate))
                continue;

            Vector2 tcp = PlanarArmKinematics.Forward(geometry, candidate, Vector2.Zero);
            float radialDistance = tcp.Dot(radialDirection);
            float difference = Mathf.Abs(radialDistance - targetRadius);
            if (difference < bestDifference)
            {
                found = true;
                bestDifference = difference;
                bestPose = candidate;
                bestTcp = tcp;
            }
            if (radialDistance >= targetRadius)
            {
                // 在首次跨过目标半径时做二分细化，避免 0.05rad 粗步长留下明显端点误差。
                if (hasPrevious && previousRadialDistance <= targetRadius)
                {
                    float low = previousExtension;
                    float high = extension;
                    for (int refine = 0; refine < 24; refine++)
                    {
                        float middle = (low + high) * 0.5f;
                        PlanarJointPose refinedPose = new(
                            homePose.Theta1 + middle,
                            homePose.Theta2 - 2f * middle,
                            homePose.Theta3 + middle);
                        Vector2 refinedTcp = PlanarArmKinematics.Forward(geometry, refinedPose, Vector2.Zero);
                        float refinedDistance = refinedTcp.Dot(radialDirection);
                        float refinedDifference = Mathf.Abs(refinedDistance - targetRadius);
                        if (limits.Contains(refinedPose) && refinedDifference < bestDifference)
                        {
                            bestDifference = refinedDifference;
                            bestPose = refinedPose;
                            bestTcp = refinedTcp;
                        }
                        if (refinedDistance < targetRadius)
                            low = middle;
                        else
                            high = middle;
                    }
                }
                break;
            }

            previousExtension = extension;
            previousRadialDistance = radialDistance;
            hasPrevious = true;
        }

        // 不能再把“搜索过程里最接近的任意合法姿态”误当作已到达径向终点。
        return found && bestDifference <= Mathf.Max(geometry.ReachEpsilon, 0.01f);
    }

    private static Vector2 DominantAxisDirection(Vector2 target)
    {
        if (Mathf.Abs(target.X) >= Mathf.Abs(target.Y))
            return target.X < 0f ? Vector2.Left : Vector2.Right;
        return target.Y < 0f ? Vector2.Up : Vector2.Down;
    }

    private static Vector2 SafeNormalize(Vector2 vector, Vector2 fallback) =>
        vector.LengthSquared() > 0.000001f ? vector.Normalized() : fallback.Normalized();

    private static float Cross(Vector2 a, Vector2 b) => a.X * b.Y - a.Y * b.X;

    private static bool IsFinite(Vector2 value) =>
        float.IsFinite(value.X) && float.IsFinite(value.Y);

    public override void _Ready()
    {
        // 初始化顺序固定为：校验场景绑定 → 深复制配置 → 构建 Rig → 装配视觉 → 配置动画。
        if (!ValidateExports())
        {
            if (IsHeadlessSmokeRequested())
                QuitHeadless(false, "Exported bindings are incomplete.");
            return;
        }

        BindUi();
        PopulateOptions();
        WireSignals();

        _armDefinition = (ArmDefinition)DefaultArmDefinition.Duplicate(true);
        _endEffectorDefinition = (EndEffectorDefinition)DefaultEndEffectorDefinition.Duplicate(true);
        _animationProfile = (AnimationProfile)DefaultAnimationProfile.Duplicate(true);

        if (!Rig.Configure(_armDefinition, _endEffectorDefinition))
        {
            SetError(Rig.LastError);
            return;
        }

        VisualAdapter.Configure(Rig);
        if (!VisualAdapter.SetVisualKit(BaselineVisualKit))
        {
            SetError(VisualAdapter.LastError);
            return;
        }

        if (!Motion.Configure(Rig, _animationProfile))
        {
            SetError(Motion.LastError);
            return;
        }

        UpdateTargetMarkers();
        SyncUiFromDefinitions();
        ResetLab();

        if (IsHeadlessSmokeRequested())
        {
            _headlessSmoke = true;
            Engine.TimeScale = 4.0;
            // _Ready 末尾所有依赖均已配置完成；Headless 直接启动可避免无窗口实例丢失延迟调用。
            StartHeadlessSmoke();
        }
    }

    public override void _Process(double delta)
    {
        // wafer 被夹持后只跟随逻辑 WaferSocket；视觉素材长度不会改变跟随位置。
        if (_waferAttached && Wafer != null && Rig?.WaferSocket != null)
        {
            Wafer.GlobalPosition = Rig.WaferSocket.GlobalPosition;
            Wafer.GlobalRotation = Rig.WaferSocket.GlobalRotation;
        }

        RunHeadlessPauseCheck();
        if (_debugVisible)
            QueueRedraw();
    }

    public override void _Draw()
    {
        // 调试骨架直接读取 Joint/Marker 的世界位置，用于对比逻辑点和 Sprite 是否对齐。
        if (!_debugVisible || Rig == null || !Rig.IsConfigured)
            return;

        Vector2 joint2 = ToLocal(Rig.Joint2.GlobalPosition);
        Vector2 joint3 = ToLocal(Rig.Joint3.GlobalPosition);
        Vector2 joint4 = ToLocal(Rig.Joint4.GlobalPosition);
        Vector2 mount = ToLocal(Rig.ToolMount.GlobalPosition);
        Vector2 tcp = ToLocal(Rig.Tcp.GlobalPosition);
        Vector2 waferSocket = ToLocal(Rig.WaferSocket.GlobalPosition);
        Color skeleton = new(0.15f, 0.86f, 0.95f, 0.75f);

        DrawLine(joint2, joint3, skeleton, 2f);
        DrawLine(joint3, joint4, skeleton, 2f);
        DrawLine(joint4, mount, skeleton, 2f);
        DrawLine(mount, tcp, new Color(1f, 0.72f, 0.2f, 0.9f), 2f);
        DrawCircle(joint2, 6f, Colors.Cyan);
        DrawCircle(joint3, 6f, Colors.Cyan);
        DrawCircle(joint4, 6f, Colors.Cyan);
        DrawCircle(mount, 5f, Colors.Orange);
        DrawCircle(tcp, 7f, Colors.LimeGreen);
        DrawCircle(waferSocket, 4f, Colors.Gold);
        DrawCircle(ToLocal(TargetA.GlobalPosition), 9f, new Color(0.4f, 0.8f, 1f, 0.8f), false, 2f);
        DrawCircle(ToLocal(TargetB.GlobalPosition), 9f, new Color(1f, 0.5f, 0.7f, 0.8f), false, 2f);
    }

    /// <summary>切换整套 UI 素材，不修改逻辑结构或动作函数。</summary>
    public bool SelectVisualKit(int index)
    {
        if (Motion.IsBusy)
            return SetError("Visual Kit cannot change while motion is running.");
        PackedScene kit = index == 1 ? CalibrationVisualKit : BaselineVisualKit;
        if (!VisualAdapter.SetVisualKit(kit))
            return SetError(VisualAdapter.LastError);
        _visualKitOption?.Select(index);
        UpdateResidualLabel();
        SetStatus(index == 1 ? "Calibration Visual Kit active" : "Baseline Visual Kit active");
        QueueRedraw();
        return true;
    }

    /// <summary>切换动画设计资产，并用深复制隔离本次实验的运行时修改。</summary>
    public bool SelectAnimationProfile(int index)
    {
        if (Motion.IsBusy)
            return SetError("Animation Profile cannot change while motion is running.");
        AnimationProfile source = index == 1 ? SlowAnimationProfile : DefaultAnimationProfile;
        AnimationProfile candidate = (AnimationProfile)source.Duplicate(true);
        if (!Motion.SetProfile(candidate))
            return SetError(Motion.LastError);
        _animationProfile = candidate;
        _animationProfileOption?.Select(index);
        SetStatus(index == 1 ? "Slow Precision profile active" : "Default profile active");
        return true;
    }

    /// <summary>
    /// 应用会话级结构参数。验证通过后同时刷新 Rig、视觉映射和动画执行器。
    /// </summary>
    public bool ApplyLabConfiguration(
        float shoulderLength,
        float forearmLength,
        Vector2 wristToMount,
        Vector2 mountToTcp,
        Vector2 mountToWaferSocket)
    {
        if (Motion.IsBusy)
            return SetError("Structure cannot change while motion is running.");

        // 先在副本上完成验证，避免无效参数污染当前可运行状态。
        ArmDefinition arm = (ArmDefinition)_armDefinition.Duplicate(true);
        EndEffectorDefinition endEffector = (EndEffectorDefinition)_endEffectorDefinition.Duplicate(true);
        arm.ShoulderLength = shoulderLength;
        arm.ForearmLength = forearmLength;
        arm.WristToMount = wristToMount;
        endEffector.MountToTcp = mountToTcp;
        endEffector.MountToWaferSocket = mountToWaferSocket;

        if (!arm.TryValidate(out string armError))
            return SetError(armError);
        if (!endEffector.TryValidate(out string toolError))
            return SetError(toolError);
        if (!Rig.Configure(arm, endEffector))
            return SetError(Rig.LastError);

        _armDefinition = arm;
        _endEffectorDefinition = endEffector;
        if (!VisualAdapter.RefreshVisuals())
            return SetError(VisualAdapter.LastError);
        if (!Motion.Configure(Rig, _animationProfile))
            return SetError(Motion.LastError);

        UpdateTargetMarkers();
        SyncUiFromDefinitions();
        ResetLab();
        SetStatus("Logical geometry applied; animation code unchanged");
        return true;
    }

    /// <summary>为 C# Headless 回归组合结构、末端、素材和动画配置。</summary>
    public bool ConfigureForHeadlessValidation(
        float shoulderLength,
        float forearmLength,
        Vector2 wristToMount,
        Vector2 mountToTcp,
        int visualKitIndex,
        int animationProfileIndex)
    {
        return SelectAnimationProfile(animationProfileIndex) &&
               ApplyLabConfiguration(
                   shoulderLength,
                   forearmLength,
                   wristToMount,
                   mountToTcp,
                   mountToTcp) &&
               SelectVisualKit(visualKitIndex);
    }

    /// <summary>
    /// 执行固定实验序列：Home → TargetA 取片 → TargetB 放片 → Home。
    /// 该序列只验证单臂执行能力，不承担工站规划或任务调度。
    /// </summary>
    public void RunValidationSequence()
    {
        if (_sequenceRunning || Motion.IsBusy)
            return;
        if (!VisualAdapter.IsValid)
        {
            SetError(VisualAdapter.LastError);
            return;
        }
        if (!TryPrepareReferencePaths())
        {
            if (_headlessSmoke)
                QuitHeadless(false, _validationError);
            return;
        }

        _sequenceRunning = true;
        _validationFinished = false;
        _validationSuccess = false;
        _validationError = string.Empty;
        _maxTcpResidual = 0f;
        _sequenceStep = 0;
        _waferAttached = false;
        PlaceWaferAt(TargetA.GlobalPosition, 0f);
        SetConfigurationControlsEnabled(false);
        StartSequenceStep();
    }

    public void PauseMotion() => Motion.Pause();
    public void ResumeMotion() => Motion.Resume();
    public bool IsValidationFinished() => _validationFinished;
    public bool IsMotionBusy() => Motion.IsBusy;
    public Vector2 GetTcpLocalPosition() => Rig.TcpLocalPosition;

    /// <summary>返回当前实验的完成状态和三类关键残差。</summary>
    public Dictionary GetValidationReport()
    {
        Dictionary report = new();
        report["success"] = _validationSuccess;
        report["finished"] = _validationFinished;
        report["max_tcp_residual"] = _maxTcpResidual;
        report["visual_endpoint_residual"] = VisualAdapter.VisualEndpointResidual;
        report["wafer_socket_residual"] = VisualAdapter.WaferSocketResidual;
        report["error"] = _validationError;
        return report;
    }

    /// <summary>
    /// 启动第一组 C# Headless 用例：标准几何、Baseline 素材和默认动画配置。
    /// </summary>
    public void StartHeadlessSmoke()
    {
        _headlessCase = 0;
        _headlessPauseState = 0;
        _headlessOverallSuccess = ConfigureForHeadlessValidation(
            168f, 168f, new Vector2(193f, 0f), new Vector2(69f, 0f), 0, 0);
        if (!_headlessOverallSuccess)
        {
            GD.PushError($"SingleArm C# smoke setup failed: {_validationError}");
            QuitHeadless(false, _validationError);
            return;
        }
        RunValidationSequence();
    }

    private void StartSecondHeadlessCase()
    {
        // 第二组同时覆盖父节点非等比缩放、修改后的逻辑长度、Calibration 素材和慢速配置。
        Rig.Scale = new Vector2(1.15f, 0.85f);
        UpdateTargetMarkers();
        bool configured = ConfigureForHeadlessValidation(
            210f, 140f, new Vector2(175f, 0f), new Vector2(92f, 0f), 1, 1);
        _headlessOverallSuccess &= configured;
        if (!configured)
        {
            GD.PushError($"SingleArm C# smoke alternate setup failed: {_validationError}");
            QuitHeadless(false, _validationError);
            return;
        }
        RunValidationSequence();
    }

    private void StartSequenceStep()
    {
        // MotionExecutor 完成一个阶段后再推进一步，避免在 Demo 内并行操作多个 Tween。
        _expectTcpResidual = false;
        bool started = _sequenceStep switch
        {
            0 => StartPose(PathHomePose(_sourcePath), SingleArmMotionPhase.Home),
            1 => StartPath(_sourcePath, false, SingleArmMotionPhase.Align),
            2 => StartPickDwell(),
            3 => StartPath(_sourcePath, true, SingleArmMotionPhase.Retract),
            4 => StartPose(PathHomePose(_destinationPath), SingleArmMotionPhase.Transfer),
            5 => StartPath(_destinationPath, false, SingleArmMotionPhase.Transfer),
            6 => StartPlaceDwell(),
            7 => StartPath(_destinationPath, true, SingleArmMotionPhase.Retract),
            8 => StartPose(Rig.HomePose, SingleArmMotionPhase.Home),
            _ => false
        };

        if (_sequenceStep >= 9)
        {
            FinishValidation();
            return;
        }
        if (!started && _sequenceRunning)
            FailValidation(Motion.LastError);
    }

    private bool TryPrepareReferencePaths()
    {
        PlanarJointPose reference = Rig.CurrentPose;
        if (!TryBuildReferencePath(
                Rig.Geometry,
                TargetALocal,
                ReferenceInlineStroke,
                ReferenceHomeRadius,
                _animationProfile,
                reference,
                Rig.Arm.JointLimits,
                out _sourcePath,
                out string sourceError))
            return SetError($"Source reference path failed: {sourceError}");

        reference = PathHomePose(_sourcePath);
        if (!TryBuildReferencePath(
                Rig.Geometry,
                TargetBLocal,
                ReferenceInlineStroke,
                ReferenceHomeRadius,
                _animationProfile,
                reference,
                Rig.Arm.JointLimits,
                out _destinationPath,
                out string destinationError))
            return SetError($"Destination reference path failed: {destinationError}");

        return true;
    }

    private bool StartPath(
        SingleArmReferencePath path,
        bool reverse,
        SingleArmMotionPhase completionPhase)
    {
        _expectedTcp = reverse ? path.HomeLocal : path.TargetLocal;
        _expectTcpResidual = true;
        return Motion.TryMoveAlongPath(path, reverse, completionPhase);
    }

    private bool StartPickDwell()
    {
        // 参考 Demo 在伸出完成、进入 Dwell 时立即切换 wafer 归属。
        _waferAttached = true;
        return Motion.TryDwell(SingleArmMotionPhase.Pick);
    }

    private bool StartPlaceDwell()
    {
        // 放片同样在 Dwell 开始时解除跟随，撤回阶段不再携带 wafer。
        _waferAttached = false;
        PlaceWaferAt(TargetB.GlobalPosition, TargetBAngle);
        return Motion.TryDwell(SingleArmMotionPhase.Place);
    }

    private static PlanarJointPose PathHomePose(SingleArmReferencePath path) =>
        path.Segments != null && path.Segments.Length > 0 && path.Segments[0].HasJointPose
            ? path.Segments[0].PoseA
            : PlanarJointPose.Zero;

    private bool StartTcp(Marker2D marker, float angle, SingleArmMotionPhase phase)
    {
        _expectedTcp = Rig.ToLocal(marker.GlobalPosition);
        _expectTcpResidual = true;
        return Motion.TryMoveToTcp(_expectedTcp, angle, phase);
    }

    private bool StartPose(PlanarJointPose pose, SingleArmMotionPhase phase)
    {
        _expectedTcp = PlanarArmKinematics.Forward(Rig.Geometry, pose, Vector2.Zero);
        _expectTcpResidual = true;
        return Motion.TryMoveToPose(pose, phase);
    }

    private void OnMotionCompleted(string phaseName)
    {
        if (!_sequenceRunning)
            return;

        // 只对改变姿态的阶段计算 TCP 残差；纯停顿阶段不重复统计。
        if (_expectTcpResidual)
        {
            float residual = Rig.TcpLocalPosition.DistanceTo(_expectedTcp);
            _maxTcpResidual = Mathf.Max(_maxTcpResidual, residual);
        }

        _sequenceStep++;
        Callable.From(StartSequenceStep).CallDeferred();
    }

    private void OnMotionFailed(string reason)
    {
        if (_sequenceRunning)
            FailValidation(reason);
        else
            SetError(reason);
    }

    private void FinishValidation()
    {
        _sequenceRunning = false;
        _validationFinished = true;
        float waferResidual = Wafer.GlobalPosition.DistanceTo(TargetB.GlobalPosition);
        _validationSuccess = VisualAdapter.IsValid &&
                             _maxTcpResidual <= TcpTolerance &&
                             waferResidual <= TcpTolerance;
        if (!_validationSuccess && _validationError.Length == 0)
            _validationError = $"Validation residual exceeded tolerance: TCP={_maxTcpResidual:F3}, wafer={waferResidual:F3}.";
        SetConfigurationControlsEnabled(true);
        UpdateResidualLabel();
        SetStatus(_validationSuccess ? "Validation sequence complete" : _validationError);

        // 交互模式停留在结果界面；Headless 模式继续执行第二组配置和不可达测试。
        if (!_headlessSmoke)
            return;

        if (_headlessCase == 0)
        {
            _headlessOverallSuccess &= _validationSuccess && _headlessPauseState == 2;
            _headlessCase = 1;
            Callable.From(StartSecondHeadlessCase).CallDeferred();
            return;
        }

        bool unreachableRejected = !Motion.TryMoveToTcp(
            new Vector2(5000f, 5000f),
            0f,
            SingleArmMotionPhase.Align);
        _headlessOverallSuccess &= _validationSuccess && unreachableRejected;
        GD.Print(
            $"SingleArmAdaptationCSharpSmokeComplete success={_headlessOverallSuccess} " +
            $"maxTcpResidual={_maxTcpResidual:F4} visualResidual={VisualAdapter.VisualEndpointResidual:F4} " +
            $"waferSocketResidual={VisualAdapter.WaferSocketResidual:F4} unreachableRejected={unreachableRejected}");
        QuitHeadless(
            _headlessOverallSuccess,
            $"max_tcp_residual={_maxTcpResidual:F4}\n" +
            $"visual_endpoint_residual={VisualAdapter.VisualEndpointResidual:F4}\n" +
            $"wafer_socket_residual={VisualAdapter.WaferSocketResidual:F4}\n" +
            $"pause_verified={_headlessPauseState == 2}\n" +
            $"unreachable_rejected={unreachableRejected}");
    }

    private void FailValidation(string reason)
    {
        _sequenceRunning = false;
        _validationFinished = true;
        _validationSuccess = false;
        _validationError = reason;
        Motion.CancelAndReset();
        SetConfigurationControlsEnabled(true);
        SetError(reason);
        if (_headlessSmoke)
            QuitHeadless(false, reason);
    }

    private void RunHeadlessPauseCheck()
    {
        // 连续观察十帧，确认暂停期间 TCP 没有发生可见漂移后再恢复动画。
        if (!_headlessSmoke || _headlessCase != 0 || !_sequenceRunning)
            return;

        if (_headlessPauseState == 0 && Motion.IsBusy &&
            Motion.CurrentPhase is SingleArmMotionPhase.Radial or
                                   SingleArmMotionPhase.Transition or
                                   SingleArmMotionPhase.Inline or
                                   SingleArmMotionPhase.Centered)
        {
            Motion.Pause();
            _headlessPausedTcp = Rig.TcpLocalPosition;
            _headlessPauseFrames = 0;
            _headlessPauseState = 1;
        }
        else if (_headlessPauseState == 1)
        {
            _headlessPauseFrames++;
            if (_headlessPauseFrames >= 10)
            {
                float pauseDrift = Rig.TcpLocalPosition.DistanceTo(_headlessPausedTcp);
                _headlessOverallSuccess &= pauseDrift <= 0.001f;
                Motion.Resume();
                _headlessPauseState = 2;
            }
        }
    }

    private void ResetLab()
    {
        Motion.CancelAndReset();
        _sequenceRunning = false;
        _validationFinished = true;
        _validationSuccess = false;
        _validationError = string.Empty;
        _maxTcpResidual = 0f;
        _waferAttached = false;
        PlaceWaferAt(TargetA.GlobalPosition, 0f);
        SetConfigurationControlsEnabled(true);
        _phaseLabel.Text = "Phase: Idle";
        _pauseButton.Text = "Pause";
        UpdateResidualLabel();
        QueueRedraw();
    }

    private void ApplyFromUi()
    {
        ApplyLabConfiguration(
            (float)_shoulderLength.Value,
            (float)_forearmLength.Value,
            new Vector2((float)_wristX.Value, (float)_wristY.Value),
            new Vector2((float)_tcpX.Value, (float)_tcpY.Value),
            new Vector2((float)_waferX.Value, (float)_waferY.Value));
    }

    private void TogglePause()
    {
        if (!Motion.IsBusy)
            return;
        if (Motion.IsPaused)
        {
            Motion.Resume();
            _pauseButton.Text = "Pause";
        }
        else
        {
            Motion.Pause();
            _pauseButton.Text = "Resume";
        }
    }

    private void UpdateTargetMarkers()
    {
        TargetA.GlobalPosition = Rig.ToGlobal(TargetALocal);
        TargetA.GlobalRotation = Rig.GlobalRotation + TargetAAngle;
        TargetB.GlobalPosition = Rig.ToGlobal(TargetBLocal);
        TargetB.GlobalRotation = Rig.GlobalRotation + TargetBAngle;
    }

    private void PlaceWaferAt(Vector2 globalPosition, float globalRotation)
    {
        Wafer.GlobalPosition = globalPosition;
        Wafer.GlobalRotation = globalRotation;
    }

    private void BindUi()
    {
        // 控件路径只属于实验面板，不进入 SingleArmRig 或 MotionExecutor。
        const string root = "CanvasLayer/ControlPanel/Margin/VBox/";
        _statusLabel = GetNode<Label>(root + "StatusLabel");
        _phaseLabel = GetNode<Label>(root + "PhaseLabel");
        _residualLabel = GetNode<Label>(root + "ResidualLabel");
        _visualKitOption = GetNode<OptionButton>(root + "VisualKitOption");
        _animationProfileOption = GetNode<OptionButton>(root + "AnimationProfileOption");
        _shoulderLength = GetNode<SpinBox>(root + "GeometryGrid/ShoulderLength");
        _forearmLength = GetNode<SpinBox>(root + "GeometryGrid/ForearmLength");
        _wristX = GetNode<SpinBox>(root + "GeometryGrid/WristX");
        _wristY = GetNode<SpinBox>(root + "GeometryGrid/WristY");
        _tcpX = GetNode<SpinBox>(root + "GeometryGrid/TcpX");
        _tcpY = GetNode<SpinBox>(root + "GeometryGrid/TcpY");
        _waferX = GetNode<SpinBox>(root + "GeometryGrid/WaferX");
        _waferY = GetNode<SpinBox>(root + "GeometryGrid/WaferY");
        _applyButton = GetNode<Button>(root + "ConfigButtons/ApplyButton");
        _runButton = GetNode<Button>(root + "ConfigButtons/RunButton");
        _pauseButton = GetNode<Button>(root + "PlaybackButtons/PauseButton");
        _resetButton = GetNode<Button>(root + "PlaybackButtons/ResetButton");
        _debugCheck = GetNode<CheckButton>(root + "DebugCheck");
    }

    private void PopulateOptions()
    {
        _visualKitOption.Clear();
        _visualKitOption.AddItem("Baseline PNG snapshot");
        _visualKitOption.AddItem("Calibration SVG");
        _animationProfileOption.Clear();
        _animationProfileOption.AddItem("Default");
        _animationProfileOption.AddItem("Slow Precision");
    }

    private void WireSignals()
    {
        // Demo 只编排信号；具体求解、视觉映射和 Tween 分别由三个下层模块完成。
        _visualKitOption.ItemSelected += index => SelectVisualKit((int)index);
        _animationProfileOption.ItemSelected += index => SelectAnimationProfile((int)index);
        _applyButton.Pressed += ApplyFromUi;
        _runButton.Pressed += RunValidationSequence;
        _pauseButton.Pressed += TogglePause;
        _resetButton.Pressed += ResetLab;
        _debugCheck.Toggled += enabled =>
        {
            _debugVisible = enabled;
            QueueRedraw();
        };
        Motion.MotionCompleted += OnMotionCompleted;
        Motion.MotionFailed += OnMotionFailed;
        Motion.PhaseChanged += phase => _phaseLabel.Text = $"Phase: {phase}";
        Motion.MotionPaused += () => _phaseLabel.Text += " (Paused)";
        Motion.MotionResumed += () => _phaseLabel.Text = $"Phase: {Motion.CurrentPhase}";
        VisualAdapter.VisualValidationFailed += reason => SetError(reason);
    }

    private void SyncUiFromDefinitions()
    {
        _shoulderLength.Value = _armDefinition.ShoulderLength;
        _forearmLength.Value = _armDefinition.ForearmLength;
        _wristX.Value = _armDefinition.WristToMount.X;
        _wristY.Value = _armDefinition.WristToMount.Y;
        _tcpX.Value = _endEffectorDefinition.MountToTcp.X;
        _tcpY.Value = _endEffectorDefinition.MountToTcp.Y;
        _waferX.Value = _endEffectorDefinition.MountToWaferSocket.X;
        _waferY.Value = _endEffectorDefinition.MountToWaferSocket.Y;
    }

    private void SetConfigurationControlsEnabled(bool enabled)
    {
        // 运动期间锁定结构与素材参数，防止中途改变骨架导致姿态和视觉状态不一致。
        _visualKitOption.Disabled = !enabled;
        _animationProfileOption.Disabled = !enabled;
        _shoulderLength.Editable = enabled;
        _forearmLength.Editable = enabled;
        _wristX.Editable = enabled;
        _wristY.Editable = enabled;
        _tcpX.Editable = enabled;
        _tcpY.Editable = enabled;
        _waferX.Editable = enabled;
        _waferY.Editable = enabled;
        _applyButton.Disabled = !enabled;
        _runButton.Disabled = !enabled;
    }

    private void UpdateResidualLabel()
    {
        _residualLabel.Text =
            $"TCP max: {_maxTcpResidual:F3} | visual: {VisualAdapter.VisualEndpointResidual:F3} | " +
            $"wafer socket: {VisualAdapter.WaferSocketResidual:F3}";
    }

    private void SetStatus(string message)
    {
        _statusLabel.Text = message;
        _validationError = string.Empty;
    }

    private bool SetError(string message)
    {
        _validationError = message;
        _statusLabel.Text = $"ERROR: {message}";
        return false;
    }

    private bool ValidateExports()
    {
        bool valid = Rig != null && VisualAdapter != null && Motion != null &&
                     TargetA != null && TargetB != null && Wafer != null &&
                     DefaultArmDefinition != null && DefaultEndEffectorDefinition != null &&
                     DefaultAnimationProfile != null && SlowAnimationProfile != null &&
                     BaselineVisualKit != null && CalibrationVisualKit != null;
        if (!valid)
            GD.PushError("SingleArmDemo exported bindings are incomplete.");
        return valid;
    }

    private void QuitHeadless(bool success, string details)
    {
        // 报告写入 Godot 忽略目录，不产生新的可编辑项目资产。
        string reportPath = ProjectSettings.GlobalizePath("res://.godot/single_arm_smoke_result.txt");
        File.WriteAllText(
            reportPath,
            $"success={success}\n{details}\n",
            System.Text.Encoding.UTF8);
        GetTree().Quit(success ? 0 : 1);
    }

    private static bool IsHeadlessSmokeRequested() =>
        OS.GetEnvironment("PRRR_SINGLE_ARM_SMOKE") == "1" ||
        System.Array.Exists(OS.GetCmdlineUserArgs(), argument => argument == "--single-arm-smoke");
}
