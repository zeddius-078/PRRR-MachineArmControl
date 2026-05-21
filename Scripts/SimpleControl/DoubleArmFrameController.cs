using Godot;

/// <summary>
/// 蛙腿型双臂并联机械手 — 程序动画控制器
///
/// 工作原理：
///   Motor1 驱动 Joint2（左驱动臂）
///   Motor2 驱动 Joint5（右驱动臂）
///
///   ① 两电机同向旋转 → 末端执行器做整体旋转运动 φ
///   ② 两电机反向旋转 → 末端执行器做径向伸缩运动 R
///
/// 运动学分解：
///   φ = (θ₂ + θ₅) / 2       整体旋转角
///   α = (θ₂ - θ₅) / 2       半开合角
///   r = 2 · L · cos(α)      末端径向距离
///
/// 伸缩规律：
///   α 减小 → cos(α) 增大 → 机械臂伸出
///   α 增大 → 机械臂缩回 / 折叠
///
/// 注意：
///   在 0° ~ 90° 范围内：
///     α 越大，末端越接近基座中心。
///
///   当 α 超过 90° 后：
///     cos(α) 为负，表示机构进入“折叠越过中心”的另一侧分支。
///     对纯视觉动画来说可以继续使用；
///     对真实机构来说，应根据实际机械限位设置 MaxRetractAlphaDeg。
/// </summary>
public partial class DoubleArmFrameController : Node2D
{
    #region UI控件导出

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

    #endregion

    #region 视觉节点导出

    [Export] private TextureRect basePlate;
    [Export] private TextureRect armAssembly;

    [Export] private TextureRect joint2;
    [Export] private TextureRect joint3;
    [Export] private TextureRect joint4;

    [Export] private TextureRect joint5;
    [Export] private TextureRect joint6;

    [Export] private TextureRect endEffector;

    #endregion

    #region Inspector 可编辑控制参数

    [ExportGroup("Motion Control Parameters")]

    /// <summary>
    /// 最大伸出工位对应的半开合角 α。
    ///
    /// 作用：
    ///   限制机械臂最多能伸出到哪里。
    ///
    /// 重要规律：
    ///   α 越小，机械臂越伸出；
    ///   α 越大，机械臂越缩回 / 折叠。
    ///
    /// 因此：
    ///   数值越小 → 允许伸出越多；
    ///   数值越大 → 限制伸出越明显。
    ///
    /// 示例：
    ///   5°  ：非常接近完全伸出，不推荐真实机构使用；
    ///   20° ：允许较大伸出；
    ///   35° ：限制伸出范围，更符合实际机械手；
    ///   45° ：伸出范围更保守。
    ///
    /// 建议：
    ///   真实机械手通常不应设置得过小，
    ///   否则会接近完全伸直的奇异状态。
    /// </summary>
    [Export(PropertyHint.Range, "1.0,120.0,0.5")]
    public float MaxExtensionAlphaDeg = 30f;

    /// <summary>
    /// 最大缩回工位对应的半开合角 α。
    ///
    /// 作用：
    ///   限制机械臂最多能缩回 / 折叠到哪里。
    ///
    /// 重要规律：
    ///   α 越大，机械臂越缩回 / 越折叠。
    ///
    /// 之前如果限制在 85°，会导致缩回范围较小；
    /// 本版本允许超过 90°，例如 120°、135°、150°。
    ///
    /// 注意：
    ///   α = 90° 时，r = 2Lcos(α) = 0，
    ///   末端理论上接近基座中心，是一个特殊折叠状态。
    ///
    ///   α > 90° 后，cos(α) 为负，
    ///   表示机构进入越过中心后的折叠分支。
    ///
    /// 对视觉动画：
    ///   可以使用较大值，例如 120° ~ 150°。
    ///
    /// 对真实机械：
    ///   应根据实际机械限位、碰撞关系、连杆干涉情况设置。
    /// </summary>
    [Export(PropertyHint.Range, "30.0,170.0,0.5")]
    public float MaxRetractAlphaDeg = 135f;

    /// <summary>
    /// 伸缩运动速度。
    ///
    /// 单位：
    ///   α角度 / 秒。
    ///
    /// 控制内容：
    ///   Extending  状态下，α 每秒减小多少度；
    ///   Retracting 状态下，α 每秒增大多少度。
    ///
    /// 数值越大：
    ///   伸出 / 缩回越快。
    ///
    /// 数值越小：
    ///   运动越慢、越平滑。
    /// </summary>
    [Export(PropertyHint.Range, "1.0,240.0,1.0")]
    public float ExtendSpeedDeg = 35f;

    /// <summary>
    /// 整体旋转速度。
    ///
    /// 单位：
    ///   角度 / 秒。
    ///
    /// 控制内容：
    ///   两台电机同向旋转时的速度。
    ///
    /// 数值越大：
    ///   整个机械臂绕中心旋转越快。
    ///
    /// 数值越小：
    ///   整体旋转越慢、越稳定。
    /// </summary>
    [Export(PropertyHint.Range, "1.0,360.0,1.0")]
    public float RotateSpeedDeg = 45f;

    #endregion

    #region 电机与机构参数

    /// <summary>
    /// Motor1 对应 θ₂。
    /// </summary>
    private float _motor1Deg = 60f;

    /// <summary>
    /// Motor2 对应 θ₅。
    /// </summary>
    private float _motor2Deg = -60f;

    /// <summary>
    /// 连杆长度，单位 px。
    ///
    /// 理论径向距离：
    ///   r = 2 · L · cos(α)
    /// </summary>
    private const float LinkLength = 168f;

    /// <summary>
    /// 边界判断容差。
    /// 用于避免浮点误差导致到达边界后仍然抖动。
    /// </summary>
    private const float BoundaryEpsilon = 0.05f;

    #endregion

    #region 动画状态

    /// <summary>
    /// 是否处于整体旋转模式。
    /// true 时，两电机同向同速旋转。
    /// </summary>
    private bool _rotating = false;

    /// <summary>
    /// 伸缩运动状态机。
    /// </summary>
    private enum ExtendState
    {
        Idle,       // 静止
        Extending,  // 正在伸出
        Retracting  // 正在缩回
    }

    private ExtendState _extendState = ExtendState.Idle;

    /// <summary>
    /// 静止状态下，下一次点击伸缩按钮时的默认方向。
    ///
    /// true  = 伸出
    /// false = 缩回
    /// </summary>
    private bool _nextExtendDirection = true;

    #endregion

    #region Godot 生命周期

    public override void _Ready()
    {
        ValidateMotionParameters();
        NormalizeAlphaIfNeeded();

        SetupSliders();
        BindEvents();
        ApplyKinematics();
    }

    public override void _Process(double delta)
    {
        float dt = (float)delta;

        ValidateMotionParameters();

        UpdateRotateMotion(dt);
        UpdateExtendMotion(dt);
    }

    #endregion

    #region 初始化

    private void SetupSliders()
    {
        if (joint2Slider != null)
        {
            joint2Slider.MinValue = -360f;
            joint2Slider.MaxValue = 360f;
            joint2Slider.Step = 0.5f;
            joint2Slider.Value = _motor1Deg;
        }

        if (joint3Slider != null)
        {
            joint3Slider.MinValue = -360f;
            joint3Slider.MaxValue = 360f;
            joint3Slider.Step = 0.5f;
            joint3Slider.Value = _motor2Deg;
        }

        if (joint4Slider != null)
        {
            joint4Slider.MinValue = -MaxRetractAlphaDeg;
            joint4Slider.MaxValue = MaxRetractAlphaDeg;
            joint4Slider.Step = 0.5f;
            joint4Slider.Value = HalfSpreadDeg;
        }

        if (effectorX_Slider != null)
        {
            effectorX_Slider.MinValue = -520f;
            effectorX_Slider.MaxValue = 520f;
        }

        if (effectorY_Slider != null)
        {
            effectorY_Slider.MinValue = -520f;
            effectorY_Slider.MaxValue = 520f;
        }
    }

    private void BindEvents()
    {
        if (joint2Slider != null)
            joint2Slider.ValueChanged += v => OnMotor1SliderChanged((float)v);

        if (joint3Slider != null)
            joint3Slider.ValueChanged += v => OnMotor2SliderChanged((float)v);

        if (joint4Slider != null)
            joint4Slider.ValueChanged += v => OnSpreadSliderChanged((float)v);

        if (rotateButton != null)
            rotateButton.Pressed += ToggleRotate;

        if (extendButton != null)
            extendButton.Pressed += ToggleExtend;
    }

    #endregion

    #region 参数安全校验

    /// <summary>
    /// 校验 Inspector 中公开的运动控制参数。
    ///
    /// 主要约束：
    ///   1. 最大伸出角 MaxExtensionAlphaDeg 必须大于 0°
    ///   2. 最大缩回角 MaxRetractAlphaDeg 必须大于最大伸出角
    ///   3. 最大缩回角允许超过 90°，但不建议接近 180°
    ///   4. 速度必须大于 0
    ///
    /// 为什么允许 MaxRetractAlphaDeg > 90°？
    ///   因为实际机械手可能存在更深的折叠缩回工位。
    ///   对视觉动画而言，超过 90° 可以表示越过中心后的折叠分支。
    ///
    /// 为什么仍然不建议接近 180°？
    ///   因为 α 接近 180° 时，机构会接近另一种完全折叠 / 反向伸直状态，
    ///   也可能产生新的机械奇异或干涉。
    /// </summary>
    private void ValidateMotionParameters()
    {
        MaxExtensionAlphaDeg = Mathf.Clamp(
            MaxExtensionAlphaDeg,
            1f,
            170f
        );

        MaxRetractAlphaDeg = Mathf.Clamp(
            MaxRetractAlphaDeg,
            MaxExtensionAlphaDeg + 1f,
            175f
        );

        ExtendSpeedDeg = Mathf.Max(
            ExtendSpeedDeg,
            0.1f
        );

        RotateSpeedDeg = Mathf.Max(
            RotateSpeedDeg,
            0.1f
        );
    }

    #endregion

    #region 基础运动学属性

    /// <summary>
    /// 半开合角 α = (θ₂ - θ₅) / 2。
    ///
    /// 该值是伸缩控制的核心参数。
    /// </summary>
    private float HalfSpreadDeg => (_motor1Deg - _motor2Deg) * 0.5f;

    /// <summary>
    /// 整体旋转角 φ = (θ₂ + θ₅) / 2。
    ///
    /// 该值是整体旋转控制的核心参数。
    /// </summary>
    private float RotationDeg => (_motor1Deg + _motor2Deg) * 0.5f;

    /// <summary>
    /// 理论有符号径向距离。
    ///
    /// r = 2Lcos(α)
    ///
    /// 当 α < 90°：
    ///   r 为正，末端位于正向径向分支。
    ///
    /// 当 α = 90°：
    ///   r = 0，末端接近基座中心。
    ///
    /// 当 α > 90°：
    ///   r 为负，表示越过中心后的折叠分支。
    /// </summary>
    private float SignedRadialDistance
    {
        get
        {
            float alphaRad = Mathf.DegToRad(HalfSpreadDeg);
            return 2f * LinkLength * Mathf.Cos(alphaRad);
        }
    }

    /// <summary>
    /// 理论径向距离绝对值。
    ///
    /// 用于 UI 显示更直观的“离中心距离”。
    /// </summary>
    private float AbsRadialDistance => Mathf.Abs(SignedRadialDistance);

    /// <summary>
    /// 根据 φ 和 α 反推出两个电机角度：
    ///
    /// θ₂ = φ + α
    /// θ₅ = φ - α
    ///
    /// 这样可以稳定地控制：
    ///   1. 保持 φ 不变，只改变 α → 伸缩
    ///   2. 保持 α 不变，只改变 φ → 旋转
    /// </summary>
    private void SetMotorByPhiAlpha(float phiDeg, float alphaDeg)
    {
        _motor1Deg = phiDeg + alphaDeg;
        _motor2Deg = phiDeg - alphaDeg;
    }

    #endregion

    #region 滑块回调

    private void OnMotor1SliderChanged(float degrees)
    {
        StopAutoMotion();

        _motor1Deg = degrees;
        NormalizeAlphaIfNeeded();

        ApplyKinematics();
    }

    private void OnMotor2SliderChanged(float degrees)
    {
        StopAutoMotion();

        _motor2Deg = degrees;
        NormalizeAlphaIfNeeded();

        ApplyKinematics();
    }

    /// <summary>
    /// 通过调节 α 改变伸缩，保持当前 φ 不变。
    ///
    /// 这里会把 α 限制在：
    ///   [MaxExtensionAlphaDeg, MaxRetractAlphaDeg]
    ///
    /// 如果输入为负值，则保持负分支：
    ///   [-MaxRetractAlphaDeg, -MaxExtensionAlphaDeg]
    /// </summary>
    private void OnSpreadSliderChanged(float targetAlphaDeg)
    {
        StopAutoMotion();

        float phiDeg = RotationDeg;

        float sign = Mathf.Sign(targetAlphaDeg);
        if (Mathf.IsZeroApprox(sign))
            sign = 1f;

        float absAlpha = Mathf.Abs(targetAlphaDeg);

        absAlpha = Mathf.Clamp(
            absAlpha,
            MaxExtensionAlphaDeg,
            MaxRetractAlphaDeg
        );

        float alphaDeg = sign * absAlpha;

        SetMotorByPhiAlpha(phiDeg, alphaDeg);
        ApplyKinematics();
    }

    #endregion

    #region 按钮控制

    /// <summary>
    /// 旋转按钮：
    ///
    /// 两电机同向同速旋转。
    ///
    /// 数学含义：
    ///   θ₂ += speed
    ///   θ₅ += speed
    ///
    /// 因此：
    ///   φ 改变
    ///   α 不变
    ///
    /// 表现为：
    ///   整个机械臂绕中心旋转，但伸缩长度不变。
    /// </summary>
    private void ToggleRotate()
    {
        _rotating = !_rotating;

        if (_rotating)
        {
            // 开始旋转时，停止伸缩状态机
            _extendState = ExtendState.Idle;
        }
    }

    /// <summary>
    /// 伸缩按钮：
    ///
    /// 点按一次：
    ///   开始伸出 / 缩回。
    ///
    /// 运动中再次点按：
    ///   自动切换方向。
    ///
    /// 到达最大伸出工位：
    ///   自动停止。
    ///
    /// 到达最大缩回工位：
    ///   自动停止。
    /// </summary>
    private void ToggleExtend()
    {
        // 伸缩时停止整体旋转
        _rotating = false;

        float absAlpha = Mathf.Abs(HalfSpreadDeg);

        // 正在伸出时，再按一次切换为缩回
        if (_extendState == ExtendState.Extending)
        {
            _extendState = ExtendState.Retracting;
            _nextExtendDirection = true;
            return;
        }

        // 正在缩回时，再按一次切换为伸出
        if (_extendState == ExtendState.Retracting)
        {
            _extendState = ExtendState.Extending;
            _nextExtendDirection = false;
            return;
        }

        // 当前静止，并且已经在最大伸出工位，只能缩回
        if (absAlpha <= MaxExtensionAlphaDeg + BoundaryEpsilon)
        {
            _extendState = ExtendState.Retracting;
            _nextExtendDirection = true;
            return;
        }

        // 当前静止，并且已经在最大缩回工位，只能伸出
        if (absAlpha >= MaxRetractAlphaDeg - BoundaryEpsilon)
        {
            _extendState = ExtendState.Extending;
            _nextExtendDirection = false;
            return;
        }

        // 当前静止且不在边界，根据默认方向启动
        _extendState = _nextExtendDirection
            ? ExtendState.Extending
            : ExtendState.Retracting;
    }

    /// <summary>
    /// 手动拖动滑块时，停止自动运动。
    /// </summary>
    private void StopAutoMotion()
    {
        _rotating = false;
        _extendState = ExtendState.Idle;
    }

    #endregion

    #region 每帧运动更新

    /// <summary>
    /// 整体旋转模式：
    ///
    /// dθ₂/dt = dθ₅/dt
    ///
    /// 因此：
    ///   φ 变化
    ///   α 不变
    /// </summary>
    private void UpdateRotateMotion(float dt)
    {
        if (!_rotating)
            return;

        _motor1Deg += RotateSpeedDeg * dt;
        _motor2Deg += RotateSpeedDeg * dt;

        ApplyKinematics();
    }

    /// <summary>
    /// 连续伸缩状态机：
    ///
    /// Extending：
    ///   α 减小
    ///   机械臂伸出
    ///   到达 MaxExtensionAlphaDeg 后停止
    ///
    /// Retracting：
    ///   α 增大
    ///   机械臂缩回 / 折叠
    ///   到达 MaxRetractAlphaDeg 后停止
    /// </summary>
    private void UpdateExtendMotion(float dt)
    {
        if (_extendState == ExtendState.Idle)
            return;

        float phiDeg = RotationDeg;
        float alphaDeg = HalfSpreadDeg;

        float sign = Mathf.Sign(alphaDeg);
        if (Mathf.IsZeroApprox(sign))
            sign = 1f;

        float absAlpha = Mathf.Abs(alphaDeg);
        float deltaAlpha = ExtendSpeedDeg * dt;

        if (_extendState == ExtendState.Extending)
        {
            // 伸出：α 减小
            absAlpha -= deltaAlpha;

            if (absAlpha <= MaxExtensionAlphaDeg)
            {
                absAlpha = MaxExtensionAlphaDeg;
                _extendState = ExtendState.Idle;

                // 到达最大伸出工位后，下次默认缩回
                _nextExtendDirection = false;
            }
        }
        else if (_extendState == ExtendState.Retracting)
        {
            // 缩回：α 增大
            absAlpha += deltaAlpha;

            if (absAlpha >= MaxRetractAlphaDeg)
            {
                absAlpha = MaxRetractAlphaDeg;
                _extendState = ExtendState.Idle;

                // 到达最大缩回工位后，下次默认伸出
                _nextExtendDirection = true;
            }
        }

        float newAlphaDeg = sign * absAlpha;

        SetMotorByPhiAlpha(phiDeg, newAlphaDeg);
        ApplyKinematics();
    }

    #endregion

    #region 运动学应用

    /// <summary>
    /// 将当前 θ₂ / θ₅ 应用到所有关节。
    /// </summary>
    private void ApplyKinematics()
    {
        float alphaDeg = HalfSpreadDeg;
        float phiDeg = RotationDeg;

        // 驱动关节
        if (joint2 != null)
            joint2.Rotation = Mathf.DegToRad(_motor1Deg);

        if (joint5 != null)
            joint5.Rotation = Mathf.DegToRad(_motor2Deg);

        // 被动关节
        if (joint3 != null)
            joint3.Rotation = Mathf.DegToRad(-2f * alphaDeg);

        if (joint6 != null)
            joint6.Rotation = Mathf.DegToRad(2f * alphaDeg);

        if (joint4 != null)
            joint4.Rotation = Mathf.DegToRad(alphaDeg);

        // EndEffector 相对 Joint4 不再额外旋转。
        // 其绝对朝向由父级 Transform 链决定。
        if (endEffector != null)
            endEffector.Rotation = 0f;

        UpdateLabels(alphaDeg, phiDeg);
        UpdateSliders();
        UpdateEndEffectorDisplay();
    }

    /// <summary>
    /// 如果手动拖动 Motor1 / Motor2 导致 α 超出安全工作范围，
    /// 则修正回：
    ///
    ///   [MaxExtensionAlphaDeg, MaxRetractAlphaDeg]
    ///
    /// 或负分支：
    ///
    ///   [-MaxRetractAlphaDeg, -MaxExtensionAlphaDeg]
    /// </summary>
    private void NormalizeAlphaIfNeeded()
    {
        float phiDeg = RotationDeg;
        float alphaDeg = HalfSpreadDeg;

        float sign = Mathf.Sign(alphaDeg);
        if (Mathf.IsZeroApprox(sign))
            sign = 1f;

        float absAlpha = Mathf.Abs(alphaDeg);

        absAlpha = Mathf.Clamp(
            absAlpha,
            MaxExtensionAlphaDeg,
            MaxRetractAlphaDeg
        );

        SetMotorByPhiAlpha(phiDeg, sign * absAlpha);
    }

    #endregion

    #region UI 更新

    private void UpdateLabels(float alphaDeg, float phiDeg)
    {
        if (joint2_Arg != null)
            joint2_Arg.Text = $"{_motor1Deg:F1}°";

        if (joint3_Arg != null)
            joint3_Arg.Text = $"{_motor2Deg:F1}°";

        if (joint4_Arg != null)
        {
            string stateText = _extendState switch
            {
                ExtendState.Extending => "伸出中",
                ExtendState.Retracting => "缩回中",
                _ => "静止"
            };

            string branchText = Mathf.Abs(alphaDeg) > 90f
                ? "折叠分支"
                : "常规分支";

            joint4_Arg.Text =
                $"α:{alphaDeg:F1}°  φ:{phiDeg:F1}°  " +
                $"R_abs:{AbsRadialDistance:F1}  R_signed:{SignedRadialDistance:F1}  " +
                $"{stateText}  {branchText}";
        }
    }

    private void UpdateSliders()
    {
        if (joint2Slider != null)
            joint2Slider.SetValueNoSignal(_motor1Deg);

        if (joint3Slider != null)
            joint3Slider.SetValueNoSignal(_motor2Deg);

        if (joint4Slider != null)
        {
            joint4Slider.MinValue = -MaxRetractAlphaDeg;
            joint4Slider.MaxValue = MaxRetractAlphaDeg;
            joint4Slider.SetValueNoSignal(HalfSpreadDeg);
        }
    }

    /// <summary>
    /// 从实际 Transform 链读取末端执行器全局位置。
    /// </summary>
    private void UpdateEndEffectorDisplay()
    {
        if (endEffector == null)
            return;

        Vector2 eeGlobal = endEffector.GlobalPosition;

        if (effectorX_Slider != null)
            effectorX_Slider.SetValueNoSignal(eeGlobal.X);

        if (effectorY_Slider != null)
            effectorY_Slider.SetValueNoSignal(eeGlobal.Y);

        if (effectorX_Pos != null)
            effectorX_Pos.Text = $"X:{eeGlobal.X:F1}";

        if (effectorY_Pos != null)
            effectorY_Pos.Text = $"Y:{eeGlobal.Y:F1}";
    }

    #endregion
}