# PRRR 平面运动学、投影与连续 IK

> 当前适用性（2026-08-22）：公式和安全投影契约继续作为 C++ 迁移输入。文中“五个 Demo”指 Procedural、Bezier、DualFork、TransWafer、MovingBase 五个早期实现；TransferMask 已直接使用共享 `PlanarArmKinematics` 与共享关节空间规划器，需要单独判断。

## 1. 当前 Demo 的实际模型

搬运 Demo 在 XY 平面内求三个旋转角。设基座/`Joint2` 为 `O`，两段主臂长度为 `L1,L2`，`Joint4` 到取片点的局部偏置为 `r_t`，关节角为 `θ1,θ2,θ3`，工具朝向为 `φ`。

```text
R(α) = [ cos α  -sin α ]
	   [ sin α   cos α ]

p(q) = O
	 + L1 [cos θ1, sin θ1]ᵀ
	 + L2 [cos(θ1+θ2), sin(θ1+θ2)]ᵀ
	 + R(θ1+θ2+θ3) r_t
```

当前单叉/Bezier/双叉场景使用 `L1=L2=168`，场景中 `EndEffector.Position=(193,0)`，单叉取片偏置 `(69,0)`，故单叉 `r_t=(262,0)`。多臂场景使用 `L1=L2=101`，`EndEffector.Position=(116,0)`，取片偏置 `(41,0)`，故 `r_t=(157,0)`。

基础 `FkController.ComputeForwardKinematics()` 已改为委托 `PlanarArmKinematics.Forward()`，并使用与标准搬运场景一致的 profile：

```text
p = L1 u(θ1) + L2 u(θ1+θ2) + R(θ1+θ2+θ3)((193,0)+(69,0))
```

代码中等价地先计算 `ToolRootLocalOffset + PickupLocalOffset=(262,0)`。数学语义因此已经统一；五个早期 Demo Controller 仍调用各自的私有 IK，尚未共享同一段实现。当前 TransferMask 已直接调用共享内核和专用规划器，但部分兼容求解路径及无界关节配置仍需收口。紧凑多臂使用独立的 `101/101/(116+41)` profile，不能由标准 profile 覆盖。

## 2. 腕点 IK 推导

给定请求取片点 `p_r` 与工具朝向 `φ`，先反推二连杆腕点：

```text
w_r = p_r - R(φ) r_t
v   = w_r - O
d   = ||v||
```

二连杆腕点的可达环：

```text
d_min = |L1-L2| + ε
d_max = L1+L2-ε
```

其中当前源码取 `ε=0.5` 场景单位。

## 3. 安全可达域投影

投影是既定安全机制，用于避免 `acos` 越界和可达边缘连续跳动：

```text
d_e = clamp(d, d_min, d_max)
v_e = normalize_or_fallback(v) d_e
w_e = O + v_e
p_e = w_e + R(φ) r_t
projection_residual = ||p_e-p_r||
```

五个 Demo 的私有 `SolveIk()` 目前仍只修改 `toWrist` 和 `dist`：

```csharp
if (dist > maxReach) {
	toWrist = toWrist.Normalized() * maxReach;
	dist = maxReach;
} else if (dist < minReach) {
	toWrist = SafeNormalize(toWrist, toolDir) * minReach;
	dist = minReach;
}
```

该写法保证三角函数稳定，但 Demo 调用者拿不到 `p_e`、残差或投影原因。基础 Autoload 已通过 `PlanarIkResult` 返回这些字段。以单叉当前参数、`φ=0`、请求点 `(586,111)` 为例：腕点距离约 `342.486`，上界 `335.5`；投影后实际取片点约 `(579.391,108.736)`，残差约 `6.986`。这不是投影策略错误，而是说明 Demo interface 也必须区分请求目标与有效目标。

## 4. 几何解

对有效腕点 `v_e=(x,y)`，由余弦定理：

```text
c2 = (d_e²-L1²-L2²)/(2L1L2)
θ2 = ±acos(clamp(c2,-1,1))
α  = atan2(y,x)
β  = atan2(L2 sin θ2, L1+L2 cos θ2)
θ1 = α-β
θ3 = φ-θ1-θ2
```

最后一个式保证：

```text
θ1+θ2+θ3 = φ
```

源码对应 `ComputeIkCandidateRaw()`：

```csharp
float alpha = toWrist.Angle();
float beta = Mathf.Atan2(Link2Length * Mathf.Sin(bend),
						 Link1Length + Link2Length * Mathf.Cos(bend));
theta1 = alpha - beta;
theta2 = bend;
theta3 = toolAngle - theta1 - theta2;
```

## 5. Jacobian 与奇异性

令 `n(α)=(-sin α,cos α)ᵀ`，工具偏置对角度的导数为 `R(φ)Jr_t`，其中 `J=[[0,-1],[1,0]]`。完整三旋转平面链的位置 Jacobian 列为：

```text
∂p/∂θ1 = L1 n(θ1) + L2 n(θ1+θ2) + R(φ)Jr_t
∂p/∂θ2 =              L2 n(θ1+θ2) + R(φ)Jr_t
∂p/∂θ3 =                              R(φ)Jr_t
```

若把 `φ` 作为约束输出，姿态行是 `[1,1,1]`。当前腕点 IK 在固定 `φ` 后退化为二连杆位置问题，其 2×2 Jacobian 行列式：

```text
det(J_w)=L1L2 sin θ2
```

故 `θ2≈0`（完全伸直）或 `θ2≈π`（完全折叠）时接近奇异。源码的 `±0.5` 可达环余量避免精确奇异和 `acos` 越界，但不保证条件数足够好；产品验证需要设置奇异裕量并记录灵敏度。

## 6. 连续分支选择

两套肘部构型再叠加 `2π` 等价角。各 Demo 的 `SolveContinuousIk()`：

1. 枚举 `bend = ±bendAbs + 2kπ`，当前通常 `k∈[-2,2]`；
2. 用 `UnwrapNear(previous, candidate)` 把候选展开到上一帧附近；
3. 计算 `Σ|θ_i-θ_i,previous|`；
4. 对非首选物理弯折侧加入小惩罚；
5. 选择评分最小者。

物理弯折侧用 `sign(sin θ2)` 判断，因为 `156°` 与 `-204°` 是同一物理构型。

## 7. 当前验证写法

- 运行时速度诊断以解缠角差分计算 `|Δθ|/Δt`。
- 双叉有 headless smoke 与 108 组离散参数扫描脚本。
- Bezier/双叉含路径采样诊断代码；部分调用未启用或失败不阻断。
- 2026-07-11 新增的纯 C# 数学、Godot 引用与场景装配回归当时共 31 项，属于该轮历史证据。
- 2026-08-22 测试已扩展到 156 项：153 通过、3 项因旧主场景断言和 GDScript 资源规则未同步而失败；TransferMask 60 FPS 循环可完成，240 FPS 在 `ContinuousRestart` watchdog 超时。

建议自动化验证：对每个请求记录 `(p_r,p_e,q,projected,residual)`；用独立 FK 回代，不复用 IK 内部中间量；对投影和未投影样本分别断言。

## 8. 审查后可疑点

### P0

1. 五个早期 Demo 的私有 IK 不检查 `RobotData` 中的 `±170°` 关节限位；TransferMask 部分共享规划路径仍显式使用 `PlanarJointLimits.Unbounded`。多圈解可能在视觉连续但机械不可达。
2. 投影结果没有传播到 Wafer、UI 和状态机；到位时若视觉目标仍是 `p_r`，可能发生可见位置跳变。
3. 基础 Autoload 已移除逐关节硬裁剪并在无合法候选时返回限位失败；Demo 私有 IK 仍不读取机械关节限位。

### P1

1. 五个早期 Demo 各自复制连续 IK，已出现实现和诊断字段漂移；Qt/VTK 迁移不应逐份翻译。
2. 当前速度限制是角速度告警或时长估算，不含加速度和 jerk。
3. 接近完全伸直/折叠时，虽然 `ε` 避免数值奇异，雅可比条件数仍会恶化；应显式记录奇异裕量。

### P2

1. P 轴/移动基座需按场景判断：基础数据模型保存独立 P 轴，TransferMask Arm1 通过 `TransferBaseAxis` 使用移动基座，平面 IK 本身仍只求旋转链。
2. 基础 FK 已显式使用工具根与取片偏置；旧 `simple_*`、`Samples_robot*` 仍有各自硬编码几何和 Controller，需要另行迁移或建立场景契约。
