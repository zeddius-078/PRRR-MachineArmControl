using Godot;

/// <summary>
/// PRRR 三连杆平面机械臂 UI 控制器。
/// 关节角/末端位置双模操控：通过滑条手动调节各关节角度或末端笛卡尔位置，
/// 支持连续底座旋转和径向伸出/缩回动画。
/// 所有运动学计算基于几何 FK/IK，关键段落有中文注释。
/// </summary>
public partial class SimpleUiController : Node2D
{
    // ── Robot 场景节点 ──
    [ExportGroup("Robot")]
    [Export] private Slider joint2Slider;
    [Export] private Label joint2_Arg;
    [Export] private Slider joint3Slider;
    [Export] private Label joint3_Arg;
    [Export] private Slider joint4Slider;
    [Export] private Label joint4_Arg;
    [Export] private Button rotateButton;
    [Export] private Button extendButton;

    [Export] private Slider effectorX_Slider;
    [Export] private Label effectorX_Pos;
    [Export] private Slider effectorY_Slider;
    [Export] private Label effectorY_Pos;

    [Export] private TextureRect basePlate;
    [Export] private TextureRect armAssembly;
    [Export] private TextureRect joint2;
    [Export] private TextureRect joint3;
    [Export] private TextureRect joint4;
    [Export] private TextureRect endEffector;

    // ── 旧 Simple UI 的独立三段视觉模型；不与 RobotData/搬运 Demo profile 共用 ──
    [ExportGroup("Geometry")]
    [Export] private float link2Length = 168f;
    [Export] private float link3Length = 168f;
    [Export] private float link4Length = 168f;

    // ── Motion 运动参数 ──
    [ExportGroup("Motion")]
    [Export] private float extendDistance = 150f;
    [Export] private float animDuration = 0.85f;
    [Export] private float baseRotSpeedDeg = 45f;
    [Export] private float maxReachableRadius = 500f;

    // ── Visual 绘制参数 ──
    [ExportGroup("Visual")]
    [Export] private Color workspaceColor = new(0.23f, 0.7f, 0.55f, 0.18f);
    [Export] private Color reachBoundaryColor = new(0.88f, 0.94f, 0.98f, 0.22f);

    // ── 内部类型 ──

    /// <summary>状态机：空闲 / 径向伸出 / 径向缩回</summary>
    private enum RunState { Idle, Extend, Retract }

    /// <summary>一次 IK 求解的候选结果</summary>
    private readonly struct IkCandidate
    {
        public readonly float T2, T3, T4;
        public IkCandidate(float t2, float t3, float t4) { T2 = t2; T3 = t3; T4 = t4; }
    }

    // ── 内部状态（弧度制，与 ProceduralTransferController 保持一致）──
    private float _theta2;
    private float _theta3;
    private float _theta4;

    private RunState _state = RunState.Idle;
    private float _stateTime;
    private Vector2 _fromEndPos;
    private Vector2 _toEndPos;
    private bool _extended;
    private int _preferredBendSign = 1;
    private bool _rotating;

    private float MaxReach => link2Length + link3Length + link4Length;
    private float MinReach => Mathf.Abs(link2Length - link3Length - link4Length) + 0.5f;

    // ════════════════════════════════════════════════════════════════
    //  生命周期
    // ════════════════════════════════════════════════════════════════

    public override void _Ready()
    {
        // 空值守卫，匹配 ProceduralTransferController 风格
        if (joint2Slider == null || joint3Slider == null || joint4Slider == null)
            GD.PrintErr("SimpleUiController: 关节滑条未绑定。");

        if (joint2 == null || joint3 == null || joint4 == null)
            GD.PrintErr("SimpleUiController: 机器人视觉节点未绑定。");

        ConfigureSliders();
        WireUi();

        // 从场景初始 Rotation 反向读取当前关节角（弧度）
        if (joint2 != null) _theta2 = joint2.Rotation;
        if (joint3 != null) _theta3 = joint3.Rotation;
        if (joint4 != null) _theta4 = joint4.Rotation;

        var initEnd = ComputeFK(_theta2, _theta3, _theta4);
        _fromEndPos = initEnd;
        _toEndPos = initEnd;

        SyncAllSliders();
        SyncLabels();
        QueueRedraw();
    }

    public override void _Process(double delta)
    {
        float dt = (float)delta;

        // ── Idle：响应旋转模式，允许手动滑条输入 ──
        if (_state == RunState.Idle)
        {
            if (_rotating)
            {
                // 底座旋转：仅改变 θ₂，保持 θ₃/θ₄ 相对构型不变
                _theta2 += Mathf.DegToRad(baseRotSpeedDeg) * dt;
                _theta2 = WrapAngle(_theta2);
                ApplyJointRotations();
                SyncJointSliders();
                SyncEffectorSliders();
                SyncLabels();
                QueueRedraw();
            }
            return;
        }

        // ── Extend / Retract：径向动画，每帧 IK 求解 ──
        _stateTime += dt;
        float rawT = Mathf.Clamp(_stateTime / animDuration, 0f, 1f);
        float t = Ease(rawT);
        Vector2 currentPos = _fromEndPos.Lerp(_toEndPos, t);

        if (SolveIk(currentPos, out float t2, out float t3, out float t4))
        {
            _theta2 = t2;
            _theta3 = t3;
            _theta4 = t4;
            ApplyJointRotations();
            SyncJointSliders();
            SyncEffectorSliders();
            SyncLabels();
        }

        if (rawT >= 1f)
        {
            _state = RunState.Idle;
            _stateTime = 0f;
            SyncLabels();
        }

        QueueRedraw();
    }

    // ════════════════════════════════════════════════════════════════
    //  UI 绑定与同步（仿 ProceduralTransferController 的 WireUi / Sync 模式）
    // ════════════════════════════════════════════════════════════════

    private void ConfigureSliders()
    {
        if (joint2Slider != null)
        {
            joint2Slider.MinValue = -170f;
            joint2Slider.MaxValue = 170f;
            joint2Slider.Step = 0.1;
        }
        if (joint3Slider != null)
        {
            joint3Slider.MinValue = -170f;
            joint3Slider.MaxValue = 170f;
            joint3Slider.Step = 0.1;
        }
        if (joint4Slider != null)
        {
            joint4Slider.MinValue = -170f;
            joint4Slider.MaxValue = 170f;
            joint4Slider.Step = 0.1;
        }
        if (effectorX_Slider != null)
        {
            effectorX_Slider.MinValue = -maxReachableRadius;
            effectorX_Slider.MaxValue = maxReachableRadius;
            effectorX_Slider.Step = 0.5;
        }
        if (effectorY_Slider != null)
        {
            effectorY_Slider.MinValue = -maxReachableRadius;
            effectorY_Slider.MaxValue = maxReachableRadius;
            effectorY_Slider.Step = 0.5;
        }
    }

    private void WireUi()
    {
        if (joint2Slider != null)
            joint2Slider.ValueChanged += _ => OnJointSliderChanged();
        if (joint3Slider != null)
            joint3Slider.ValueChanged += _ => OnJointSliderChanged();
        if (joint4Slider != null)
            joint4Slider.ValueChanged += _ => OnJointSliderChanged();

        if (effectorX_Slider != null)
            effectorX_Slider.ValueChanged += _ => OnEffectorSliderChanged();
        if (effectorY_Slider != null)
            effectorY_Slider.ValueChanged += _ => OnEffectorSliderChanged();

        if (rotateButton != null)
            rotateButton.Pressed += ToggleRotate;
        if (extendButton != null)
            extendButton.Pressed += ToggleExtend;
    }

    private void SyncJointSliders()
    {
        if (joint2Slider != null) joint2Slider.SetValueNoSignal(Mathf.RadToDeg(_theta2));
        if (joint3Slider != null) joint3Slider.SetValueNoSignal(Mathf.RadToDeg(_theta3));
        if (joint4Slider != null) joint4Slider.SetValueNoSignal(Mathf.RadToDeg(_theta4));
    }

    private void SyncEffectorSliders()
    {
        Vector2 ee = ComputeFK(_theta2, _theta3, _theta4);
        if (effectorX_Slider != null) effectorX_Slider.SetValueNoSignal(ee.X);
        if (effectorY_Slider != null) effectorY_Slider.SetValueNoSignal(ee.Y);
    }

    /// <summary>SetValueNoSignal 同时回写所有滑条，避免 UI 反馈死循环</summary>
    private void SyncAllSliders()
    {
        SyncJointSliders();
        SyncEffectorSliders();
    }

    private void SyncLabels()
    {
        if (joint2_Arg != null) joint2_Arg.Text = $"{Mathf.RadToDeg(_theta2):F2}°";
        if (joint3_Arg != null) joint3_Arg.Text = $"{Mathf.RadToDeg(_theta3):F2}°";
        if (joint4_Arg != null) joint4_Arg.Text = $"{Mathf.RadToDeg(_theta4):F2}°";

        Vector2 ee = ComputeFK(_theta2, _theta3, _theta4);
        if (effectorX_Pos != null) effectorX_Pos.Text = $"X:{ee.X:F1}";
        if (effectorY_Pos != null) effectorY_Pos.Text = $"Y:{ee.Y:F1}";
    }

    // ════════════════════════════════════════════════════════════════
    //  事件处理器
    // ════════════════════════════════════════════════════════════════

    /// <summary>关节滑条手动拖拽：仅在 Idle 状态响应，直接设置关节角后用 FK 更新 XY 滑条</summary>
    private void OnJointSliderChanged()
    {
        if (_state != RunState.Idle) return;

        _theta2 = Mathf.DegToRad((float)joint2Slider.Value);
        _theta3 = Mathf.DegToRad((float)joint3Slider.Value);
        _theta4 = Mathf.DegToRad((float)joint4Slider.Value);

        ApplyJointRotations();
        SyncEffectorSliders();
        SyncLabels();
        QueueRedraw();
    }

    /// <summary>末端位置滑条手动拖拽：仅在 Idle 状态响应，通过 IK 反解关节角后回写关节滑条</summary>
    private void OnEffectorSliderChanged()
    {
        if (_state != RunState.Idle) return;

        Vector2 target = new((float)(effectorX_Slider?.Value ?? 0d), (float)(effectorY_Slider?.Value ?? 0d));

        // 裁剪到可达工作空间
        float r = target.Length();
        if (r > MaxReach)
            target = target / r * (MaxReach - 0.5f);

        if (SolveIk(target, out float t2, out float t3, out float t4))
        {
            _theta2 = t2;
            _theta3 = t3;
            _theta4 = t4;
            ApplyJointRotations();
            SyncJointSliders();
            SyncLabels();
        }
        QueueRedraw();
    }

    private void ToggleRotate()
    {
        _rotating = !_rotating;
        if (_rotating)
        {
            // 开始旋转时取消正在进行的动画
            _state = RunState.Idle;
            _stateTime = 0f;
        }
    }

    /// <summary>
    /// 伸出/缩回按钮：计算当前末端位置 → 沿径向方向计算目标位置 →
    /// 通过 IK 求解目标关节角 → 启动动画插值。
    /// 动画期间按钮无效（状态机互斥）。
    /// </summary>
    private void ToggleExtend()
    {
        if (_state != RunState.Idle) return;

        Vector2 currentEnd = ComputeFK(_theta2, _theta3, _theta4);
        float currentRadius = currentEnd.Length();

        // 径向单位向量：末端在基座原点时默认沿 +X 方向
        Vector2 radialDir = SafeNormalize(currentEnd, Vector2.Right);

        _extended = !_extended;

        if (_extended)
        {
            // 伸出：末端沿径向远离基座
            float targetRadius = Mathf.Min(currentRadius + extendDistance, MaxReach - 5f);
            _toEndPos = radialDir * targetRadius;
            _state = RunState.Extend;
        }
        else
        {
            // 缩回：末端沿径向靠近基座
            float targetRadius = Mathf.Max(currentRadius - extendDistance, 30f);
            _toEndPos = radialDir * targetRadius;
            _state = RunState.Retract;
        }

        _fromEndPos = currentEnd;
        _stateTime = 0f;
        SyncLabels();
    }

    // ════════════════════════════════════════════════════════════════
    //  正运动学 (Forward Kinematics)
    // ════════════════════════════════════════════════════════════════

    /// <summary>
    /// 平面三连杆正运动学：给定关节角（弧度），返回末端位置（相对于 Joint2 基座）。
    /// 公式：x = L₂cos(θ₂) + L₃cos(θ₂+θ₃) + L₄cos(θ₂+θ₃+θ₄)
    ///       y = L₂sin(θ₂) + L₃sin(θ₂+θ₃) + L₄sin(θ₂+θ₃+θ₄)
    /// </summary>
    private Vector2 ComputeFK(float t2, float t3, float t4)
    {
        float t23 = t2 + t3;
        float t234 = t2 + t3 + t4;
        return new Vector2(
            link2Length * Mathf.Cos(t2) + link3Length * Mathf.Cos(t23) + link4Length * Mathf.Cos(t234),
            link2Length * Mathf.Sin(t2) + link3Length * Mathf.Sin(t23) + link4Length * Mathf.Sin(t234)
        );
    }

    /// <summary>将当前内部关节角写入场景节点的 Rotation</summary>
    private void ApplyJointRotations()
    {
        if (joint2 != null) joint2.Rotation = _theta2;
        if (joint3 != null) joint3.Rotation = _theta3;
        if (joint4 != null) joint4.Rotation = _theta4;
    }

    // ════════════════════════════════════════════════════════════════
    //  逆运动学 (Inverse Kinematics) — 余弦定理几何法
    // ════════════════════════════════════════════════════════════════

    /// <summary>
    /// 三连杆余弦定理逆解。
    /// 将 L₂+L₃ 视为二连杆子系统，用余弦定理求弯折角 θ₃，
    /// 两个候选解（肘上/肘下）分别评估，选与上一帧角度连续性最优的解。
    /// θ₄ 补齐末端到目标的方向。
    /// </summary>
    private bool SolveIk(Vector2 target, out float t2, out float t3, out float t4)
    {
        t2 = _theta2; t3 = _theta3; t4 = _theta4;

        float dist = target.Length();
        float maxReach = MaxReach;
        float minReach = MinReach;

        // 腕点超出二连杆可达环时钳制到边界
        Vector2 wristTarget = target;
        if (dist > maxReach)
        {
            wristTarget = wristTarget / dist * (maxReach - 0.5f);
            dist = maxReach - 0.5f;
        }
        else if (dist < minReach)
        {
            wristTarget = SafeNormalize(wristTarget, Vector2.Right) * minReach;
            dist = minReach;
        }

        // 余弦定理求 L₂+L₃ 子系统的弯折角绝对值
        float cosBend = (dist * dist - link2Length * link2Length - link3Length * link3Length)
                        / (2f * link2Length * link3Length);
        cosBend = Mathf.Clamp(cosBend, -1f, 1f);
        float bendAbs = Mathf.Acos(cosBend);

        float bestScore = float.MaxValue;
        float bestT2 = t2, bestT3 = t3, bestT4 = t4;

        EvaluateCandidate(bendAbs, wristTarget, ref bestScore, ref bestT2, ref bestT3, ref bestT4);
        EvaluateCandidate(-bendAbs, wristTarget, ref bestScore, ref bestT2, ref bestT3, ref bestT4);

        if (bestScore >= float.MaxValue) return false;

        t2 = WrapAngle(bestT2);
        t3 = WrapAngle(bestT3);
        t4 = WrapAngle(bestT4);
        return true;
    }

    /// <summary>评估一个 IK 候选解，综合连续性评分选取最优</summary>
    private void EvaluateCandidate(float bend, Vector2 target,
        ref float bestScore, ref float bestT2, ref float bestT3, ref float bestT4)
    {
        // 标准二连杆逆解：alpha = atan2(target)，beta = atan2(L₃sin(bend), L₂+L₃cos(bend))
        float alpha = target.Angle();
        float beta = Mathf.Atan2(link3Length * Mathf.Sin(bend), link2Length + link3Length * Mathf.Cos(bend));
        float t2 = alpha - beta;
        float t3 = bend;

        // 腕点（L₂+L₃ 末端）
        Vector2 wrist = new(
            link2Length * Mathf.Cos(t2) + link3Length * Mathf.Cos(t2 + t3),
            link2Length * Mathf.Sin(t2) + link3Length * Mathf.Sin(t2 + t3)
        );

        // θ₄ 使 L₄ 指向目标方向
        Vector2 toTarget = target - wrist;
        float totalAngle = toTarget.Angle();
        float t4 = totalAngle - (t2 + t3);

        // 连续性评分：三个关节角相对上一帧变化越小越好
        float score =
            Mathf.Abs(AngleDelta(_theta2, t2)) +
            Mathf.Abs(AngleDelta(_theta3, t3)) +
            Mathf.Abs(AngleDelta(_theta4, t4));

        // 跨弯折侧加大惩罚，避免非必要的肘部跳变
        if (BendSign(bend) != _preferredBendSign)
            score += 100f;

        if (score < bestScore)
        {
            bestScore = score;
            bestT2 = t2;
            bestT3 = t3;
            bestT4 = t4;
            _preferredBendSign = BendSign(bend);
        }
    }

    // ════════════════════════════════════════════════════════════════
    //  可视化绘制（仿 ProceduralTransferController 的 _Draw 风格）
    // ════════════════════════════════════════════════════════════════

    public override void _Draw()
    {
        if (joint2 == null) return;

        // 基座中心在控制器本地坐标中的位置
        Vector2 baseLocal = ToLocal(joint2.GlobalPosition);
        float maxReach = MaxReach;
        float minReach = MinReach;

        // 工作空间可达环
        DrawArc(baseLocal, maxReach, 0f, Mathf.Tau, 128, workspaceColor, 2f);
        DrawArc(baseLocal, minReach, 0f, Mathf.Tau, 128, new Color(1f, 0.3f, 0.3f, 0.12f), 1.5f);

        // X/Y 轴参考线
        DrawLine(baseLocal + Vector2.Left * maxReach, baseLocal + Vector2.Right * maxReach, reachBoundaryColor, 1.5f);
        DrawLine(baseLocal + Vector2.Up * maxReach, baseLocal + Vector2.Down * maxReach, reachBoundaryColor, 1.5f);

        // 基座中心
        DrawCircle(baseLocal, 5f, new Color(0.95f, 0.95f, 1f, 0.95f));

        // 当前末端位置
        Vector2 eeLocal = ToLocal(joint2.GlobalPosition + ComputeFK(_theta2, _theta3, _theta4));
        DrawCircle(eeLocal, 6f, new Color(1f, 0.45f, 0.25f, 0.95f));
    }

    // ════════════════════════════════════════════════════════════════
    //  静态辅助方法（与 ProceduralTransferController 一致）
    // ════════════════════════════════════════════════════════════════

    /// <summary>规范化角度到 [-π, π]</summary>
    private static float WrapAngle(float a)
    {
        while (a <= -Mathf.Pi) a += Mathf.Tau;
        while (a > Mathf.Pi) a -= Mathf.Tau;
        return a;
    }

    /// <summary>两角度之间的最短差（带符号）</summary>
    private static float AngleDelta(float from, float to) => WrapAngle(to - from);

    /// <summary>弯折方向：正=肘上，负=肘下</summary>
    private static int BendSign(float bend) => bend >= 0f ? 1 : -1;

    /// <summary>安全归一化：向量过短时回退到 fallback</summary>
    private static Vector2 SafeNormalize(Vector2 v, Vector2 fallback)
    {
        return v.LengthSquared() < 0.000001f ? fallback.Normalized() : v.Normalized();
    }

    /// <summary>Smoothstep 缓动函数：t²(3 - 2t)，使动画首尾平滑</summary>
    private static float Ease(float t)
    {
        t = Mathf.Clamp(t, 0f, 1f);
        return t * t * (3f - 2f * t);
    }
}
