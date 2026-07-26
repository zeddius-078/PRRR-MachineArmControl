using Godot;

/// <summary>可复用的基础时长档位，动作阶段只引用档位而不写死秒数。</summary>
public enum MotionDurationToken
{
    Instant,
    Short,
    Medium,
    Long
}

/// <summary>单臂实验支持的最小动作阶段集合，不包含工站或调度状态。</summary>
public enum SingleArmMotionPhase
{
    Idle,
    Align,
    Pick,
    Transfer,
    Place,
    Retract,
    Home,
    Gap,
    // 以下三个阶段对应参考 Demo 的径向、过渡和直排运动。
    // 追加在枚举末尾，避免改变既有场景中枚举字段的序号。
    Radial,
    Transition,
    Inline,
    Centered
}

/// <summary>
/// 单臂动画设计资产。集中管理时长、速度上限、缓动和停顿，与机械结构配置相互独立。
/// </summary>
[GlobalClass]
public partial class AnimationProfile : Resource
{
    // 设计 Token 便于统一调整同类动作节奏。
    [ExportGroup("Duration tokens")]
    [Export] public float InstantDuration { get; set; } = 0.12f;
    [Export] public float ShortDuration { get; set; } = 0.25f;
    [Export] public float MediumDuration { get; set; } = 0.60f;
    [Export] public float LongDuration { get; set; } = 1.20f;

    // 每个动作阶段映射到一个时长 Token，动作代码不直接持有秒数。
    [ExportGroup("Phase mapping")]
    [Export] public MotionDurationToken AlignToken { get; set; } = MotionDurationToken.Medium;
    [Export] public MotionDurationToken PickToken { get; set; } = MotionDurationToken.Short;
    [Export] public MotionDurationToken TransferToken { get; set; } = MotionDurationToken.Long;
    [Export] public MotionDurationToken PlaceToken { get; set; } = MotionDurationToken.Short;
    [Export] public MotionDurationToken RetractToken { get; set; } = MotionDurationToken.Medium;
    [Export] public MotionDurationToken HomeToken { get; set; } = MotionDurationToken.Long;

    // Token 是最低时长，速度上限会根据实际角差和 TCP 距离进一步拉长动画。
    [ExportGroup("Speed limits")]
    [Export] public float MaxJointSpeedDegPerSecond { get; set; } = 90f;
    [Export] public float MaxTcpSpeedUnitsPerSecond { get; set; } = 240f;

    // 参考 ProceduralTransferController 的程序化路径阶段时长。
    // 路径构建器只读取这里的设计资产，不在动作函数中写死秒数。
    [ExportGroup("Reference transfer timing")]
    [Export] public float ReferenceRadialDuration { get; set; } = 0.85f;
    [Export] public float ReferenceTransitionDuration { get; set; } = 0.72f;
    [Export] public float ReferenceInlineDuration { get; set; } = 1.15f;
    [Export] public float ReferenceCenteredDuration { get; set; } = 1.65f;
    [Export] public float ReferenceSpeedBaselineDegPerSecond { get; set; } = 90f;

    // 本轮只使用 Godot 的 Transition/Ease，不叠加第二套加减速模型。
    [ExportGroup("Easing")]
    [Export] public Tween.TransitionType Transition { get; set; } = Tween.TransitionType.Cubic;
    [Export] public Tween.EaseType Ease { get; set; } = Tween.EaseType.InOut;

    // Pick、Place 和相邻动作之间的纯停顿时间。
    [ExportGroup("Dwells")]
    [Export] public float PickDwellDuration { get; set; } = 0.35f;
    [Export] public float PlaceDwellDuration { get; set; } = 0.35f;
    [Export] public float ActionGapDuration { get; set; } = 0.08f;

    // 预留给状态/路径高亮的设计参数，不参与结构和 IK 计算。
    [ExportGroup("Visual timing")]
    [Export] public float StateHighlightDuration { get; set; } = 0.18f;
    [Export] public float PathHighlightPeriod { get; set; } = 0.60f;

    /// <summary>
    /// 实际时长取 Token、最大关节角差/关节速度、TCP 距离/TCP 速度三者的最大值。
    /// </summary>
    public float ResolveDuration(
        SingleArmMotionPhase phase,
        float maxJointDeltaRadians,
        float tcpDistance)
    {
        float tokenDuration = DurationFor(TokenFor(phase));
        float jointDuration = Mathf.RadToDeg(Mathf.Abs(maxJointDeltaRadians)) /
                              Mathf.Max(MaxJointSpeedDegPerSecond, 0.001f);
        float tcpDuration = Mathf.Abs(tcpDistance) / Mathf.Max(MaxTcpSpeedUnitsPerSecond, 0.001f);
        return Mathf.Max(tokenDuration, Mathf.Max(jointDuration, tcpDuration));
    }

    /// <summary>解析停顿阶段时长；非停顿阶段回退到其 Token 时长。</summary>
    public float DwellFor(SingleArmMotionPhase phase) => phase switch
    {
        SingleArmMotionPhase.Pick => PickDwellDuration,
        SingleArmMotionPhase.Place => PlaceDwellDuration,
        SingleArmMotionPhase.Gap => ActionGapDuration,
        _ => DurationFor(TokenFor(phase))
    };

    /// <summary>
    /// 将参考 Demo 在 90°/s 下的阶段时长按当前 Profile 的关节速度统一缩放。
    /// 该方法只改变整段节奏，不改变路径几何或 UI 素材标定。
    /// </summary>
    public float ResolveReferenceDuration(float baseDuration) =>
        Mathf.Max(0.001f, baseDuration) *
        (ReferenceSpeedBaselineDegPerSecond / Mathf.Max(MaxJointSpeedDegPerSecond, 0.001f));

    /// <summary>拒绝非有限值和非正数，防止 Tween 出现零时长或速度除零。</summary>
    public bool TryValidate(out string error)
    {
        float[] values =
        {
            InstantDuration, ShortDuration, MediumDuration, LongDuration,
            MaxJointSpeedDegPerSecond, MaxTcpSpeedUnitsPerSecond,
            ReferenceRadialDuration, ReferenceTransitionDuration,
            ReferenceInlineDuration, ReferenceCenteredDuration,
            ReferenceSpeedBaselineDegPerSecond,
            PickDwellDuration, PlaceDwellDuration, ActionGapDuration,
            StateHighlightDuration, PathHighlightPeriod
        };
        foreach (float value in values)
        {
            if (!float.IsFinite(value) || value <= 0f)
            {
                error = "AnimationProfile durations and speeds must be finite and greater than zero.";
                return false;
            }
        }

        error = string.Empty;
        return true;
    }

    // 动作阶段到设计 Token 的唯一映射位置。
    private MotionDurationToken TokenFor(SingleArmMotionPhase phase) => phase switch
    {
        SingleArmMotionPhase.Align => AlignToken,
        SingleArmMotionPhase.Pick => PickToken,
        SingleArmMotionPhase.Transfer => TransferToken,
        SingleArmMotionPhase.Place => PlaceToken,
        SingleArmMotionPhase.Retract => RetractToken,
        SingleArmMotionPhase.Home => HomeToken,
        SingleArmMotionPhase.Gap => MotionDurationToken.Instant,
        SingleArmMotionPhase.Radial => AlignToken,
        SingleArmMotionPhase.Transition => TransferToken,
        SingleArmMotionPhase.Inline => TransferToken,
        SingleArmMotionPhase.Centered => AlignToken,
        _ => MotionDurationToken.Instant
    };

    private float DurationFor(MotionDurationToken token) => token switch
    {
        MotionDurationToken.Short => ShortDuration,
        MotionDurationToken.Medium => MediumDuration,
        MotionDurationToken.Long => LongDuration,
        _ => InstantDuration
    };
}
