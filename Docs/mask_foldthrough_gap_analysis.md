# TransferMaskDemo 完全折叠穿越差距分析

> 本文记录实施前基线差距。Arm2 “全程保持 Front”的数据不代表当前
> 实现；实施后结果见 `Docs/foldthrough_implementation_validation.md`。

## 当前结论

TransferMask 的两臂不是同一种实现状态：

- Arm1 已经在工位局部 Radial 中使用 `1:-2:1` 显式关节段；
- Arm2 仍使用 TCP 极坐标采样和逐样本 Exact IK；
- Arm1 当前生产循环确实经过完全折叠邻域；
- Arm2 当前生产循环全程保持 Front，没有真实穿越。

## 直接比较

| 对比项 | Procedural | TransferMask Arm1 | TransferMask Arm2 | 结论 |
|---|---|---|---|---|
| Radial 真值 | unwrapped joint | unwrapped joint | TCP/radius | Arm2 缺显式关节段 |
| 是否逐帧 IK | Radial 否 | Radial 否；Transition/Inline 是 | 全部 Polar 样本是 | 奇异穿越不能继续交给 Arm2 IK |
| 是否保存 unwrapped joint | 是 | 是，运行时 `UnwrapNear` | 求解结果连续化但路径真值不是 joint | Arm2 无法声明 `-170→-190` |
| 是否可穿越 ±180° | 是 | 是 | 当前保护/IK 不支持计划穿越 | 需要显式 FoldThrough |
| 穿越后如何接 IK | Radial 终点为 reference | Radial 终点为 reference | 不适用 | 共享 Planner 应暴露终点真实 pose |
| Retract | 同路径 `1-t` | 同 StationPath `1-t` | Polar 段反向采样但重新 IK | FoldThrough 必须反采样 joint path |
| 拓扑诊断 | 主要是关节连续性 | trace 记录 Rear/Singular/Front | Guard 记录但普通路径全 Front | 升级为计划穿越允许、意外进入阻断 |

## Arm1 现状

### 已具备的能力

`TransferStationMotionPlanner`：

- `FindRadialPose()` 使用 `home+(s,-2s,s)`；
- Radial Segment 带 `HasJointPose`；
- `TransferStationMotionPath.Sample()` 直接插值 raw joint；
- `ApplyArm1StationPathSample()` 对 joint sample 不调用 IK；
- 后续 Transition / Inline 通过 `PlanarArmKinematics.Solve()` 接管；
- Extend / Retract 分别使用 `t` 和 `1-t`。

因此 Arm1 不需要重新设计 FoldThrough 算法，只需要：

1. 把重复的私有 Radial 求解收口到共享 Planner；
2. 保持当前数值；
3. 增加计划穿越统计和迟滞；
4. 验证共享实现没有改变现有 StationPath。

### 当前真实穿越

现有只读 trace：

| 指标 | Arm1 |
|---|---:|
| 最小腕点距离 | 0.012 px |
| Rear 帧 | 1951 |
| Singular 帧 | 14 |
| Front 帧 | 738 |
| 拓扑区域切换 | 30 |
| J3 折弯范围 | 74.075°–179.993° |
| 最大单帧关节步长 | 11.544° |

逐段检查显示：

- 约 16 次真实穿越；
- 其中 14 次离散采样命中 Singular 区；
- 2 次因一帧跨过 0.5 px 区域，直接记录 Front→Rear；
- 30 是“区域边界变化次数”，不是 30 次物理穿越；
- 当前证据没有显示在同一方向附近反复 Rear/Front 抖动，但诊断缺少迟滞，仍需补强。

### 风险

- `FindRadialPose()` 是 480 点搜索，职责与 Procedural 私有搜索重复；
- `SmoothRadialTargetRadius()` 的注释和实际“允许显式穿越”语义容易混淆；
- trace 以单阈值分类，不能区分穿越与边界噪声；
- 最大单帧 11.544°仍需通过共享路径和帧率回归确认来源。

## Arm2 现状

### 当前路径

```text
SourceRadial：Action Zero Front → Source station Front
RetractFromPick：Source station Front → Action Zero Front
Rotation：固定 Action Zero Front 半径
TargetRadial：Action Zero Front → Target station Front
```

当前 Action Zero：

```text
TargetBend = 170°
WristSide = Front
signed wrist distance = +17.605 px
TCP radius = 174.605 px
```

当前 trace：

| 指标 | Arm2 |
|---|---:|
| 最小腕点距离 | 17.605 px |
| Front 帧 | 2703 |
| Singular / Rear | 0 |
| 最大单帧关节步长 | 1.883° |
| 径向和旋转同帧发生 | 0 |

### 为什么不能直接改 WristSide

把 Action Zero 从 Front 改为 Rear 会把旋转半径改为：

\[
R_{\text{rear}}=157-17.605=139.395\text{ px}
\]

而现有 SourceRadial/TargetRadial 仍通过 TCP+IK 求解。Front station 到 Rear rotation pose 必须经过腕点零半径，通用 IK 会在该处退化。

### 推荐生产分段

对需要在折叠侧旋转的 Arm2 传输：

```text
Source station Front
→ 普通 SourceRadial 到 Front Action Zero
→ Planned FoldThrough: Front → Rear
→ Rear 半径纯旋转
→ Planned FoldThrough: Rear → Front
→ 普通 TargetRadial 到 Target station Front
```

这样：

- 普通 Station Radial 继续使用现有 Polar Motion；
- 径向与旋转不同时执行；
- FoldThrough 仅出现在明确阶段；
- Rotation 使用更紧凑的 Rear TCP 半径；
- 两次穿越均使用同一 joint path 正向/反向采样。

## 保护策略

保留：

- 有限值；
- Exact IK（非 FoldThrough 段）；
- 腔室边界；
- Polar radial/rotation 互锁；
- 普通路径 BendSign 连续；
- 关节单步连续；
- Action Zero Profile fingerprint。

调整：

```text
FoldThrough 内：
允许进入 Singular
禁止调用 IK
要求 unwrapped joint 单调
要求恰好一次 Rear↔Front

FoldThrough 外：
意外进入 Singular 立即阻断
```

## 不应修改

- `TransferExecutionPhase` 的既有取放语义；
- Wafer 归属；
- Arm1 A–B 基座轴；
- Station 中心、Inline Marker、Route；
- 普通 Arm1 Transition / Inline；
- Arm2 普通 SourceRadial / TargetRadial；
- UI 和工位进度。
