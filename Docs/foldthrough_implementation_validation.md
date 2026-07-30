# TransferMaskDemo 计划关节穿越实施与验证

## 结论

本轮已把 `ProceduralTransferController` 中经过验证的显式径向关节关系抽取为共享纯计算规划器，并接入：

- Arm1 原有工位局部 Radial：保持既有路径语义；
- Arm2 `HomeTransfer`：新增 Front → 完全折叠 → Rear → J2-only 换向 → 完全折叠 → Front；
- 独立 `ActionZeroTopologyLab`：可运行、暂停、恢复、复位并截图验证；
- 只读运动追踪：分开记录 Wrapped 步长、Raw 步长和真实 Front/Rear 穿越次数。

生产场景中的普通取放径向段仍保持 Front、Exact IK 和既有极坐标互锁。只有明确的 FoldThrough 子段允许进入完全折叠邻域；该子段不调用 IK，也不执行角度 Wrap。

## 为什么 Procedural 多工位却没有该问题

问题不在“工位数量”，而在完全折叠邻域使用了哪一种运动真值。

`ProceduralTransferController` 把 Radial 段直接定义为：

\[
\mathbf q(s)=
\begin{bmatrix}J_{2,0}\\J_{3,0}\\J_{4,0}\end{bmatrix}
+s
\begin{bmatrix}1\\-2\\1\end{bmatrix}
\]

因此：

\[
\Delta J_2:\Delta J_3:\Delta J_4=1:-2:1
\]

\[
J_2+\frac{J_3}{2}=\text{constant}
\]

\[
J_2+J_3+J_4=\phi=\text{constant}
\]

第一式保持等长两连杆的腕点沿固定径向轴运动，第二式保持片叉方向 \(\phi\) 不变。原始角可以连续保存为：

```text
J3: -170° → -180° → -190°
```

在 `-180°` 处，腕点方向从笛卡尔几何上不可唯一确定，但关节轨迹本身仍已知，所以不需要让 IK 重新选解。Procedural 的 Transition / Inline 只在离开该显式 Radial 后接管，并以前一段真实原始关节姿态为 reference。

旧 Arm2 则把整个 Polar Motion 都表达为 TCP 采样后逐帧 Exact IK。它可以稳定保持 Front，却无法在腕点零半径处证明应该从哪一组原始关节角继续，因此不能直接承担计划跨越。

## 修改后的生产数据流

```text
现有 RouteStep / Station
→ 现有 SourceRadial（Front，Exact IK）
→ Shared Joint-space FoldThrough（Front→Rear，无 IK）
→ Rear 安全半径换向（只写 J2）
→ 同一类 FoldThrough 反向（Rear→Front，无 IK）
→ 现有 TargetRadial（Front，Exact IK）
→ 现有 Place / Retract / Wafer 状态
```

状态机仍使用既有 `HomeTransfer`；三段组合在该阶段内部执行，没有创建第二个生产控制器，也没有增加一条独立动画时间线。

## 共享规划器

新增：

```text
Scripts/Demos/Transfer/Shared/TransferJointSpaceRadialPath.cs
```

职责：

- 输入机械臂几何、原始关节起点、径向轴、工具方向和目标有符号腕点距离；
- 搜索满足 `1:-2:1` 的终点参数；
- 逐样本用 FK 派生 Wrist / TCP；
- 验证等长连杆、共线性、工具方向、有限值、关节限位和单调性；
- 以不同的 `SingularEnterDistance` / `SingularExitDistance` 提供迟滞分类；
- 正反采样不重新执行 IK。

它不持有 Godot Node、不推进状态机、不写关节，所以不是平行动画控制器。

## Arm2 HomeTransfer

新增：

```text
Scripts/Demos/Transfer/Mask/TransferArm2FoldedHomeMotion.cs
```

组合时长：

\[
T_{\text{home}}=
T_{\text{source-fold}}+
T_{\text{rear-rotation}}+
T_{\text{target-fold}}
\]

每段以 `ArcLengthMotionProfile` 驱动。FoldThrough 的路径标量采用该段最大关节行程（rad），速度采用现有 `MotionSpeedDegPerSecond`；Rear rotation 的路径标量采用 \(|\Delta J_2|\)。每段的半余弦 ramp 在首尾速度、加速度均回到 0，因此径向穿越和基座回转不会同时执行。

运行时约束：

- FoldThrough 直接写规划的 Raw J2/J3/J4；
- Rear rotation 保持 J3/J4 不变，只写 J2；
- 普通 Source/Target radial 仍执行 Exact IK，并强制保持 Front；
- 写入前检查速度推导的 Raw 单帧步长；
- 使用场景 `Arm2AllowedMotionArea` 对主连杆中心线和工具中心线采样；
- Profile、Marker 或固定基座运行中变化时立即停止；
- Pause 只冻结 `_phaseTime`，Resume 从同一进度继续；
- Reset 清除组合路径并恢复现有 waiting pose。

## Arm1

`TransferStationMotionPath` 的私有重复搜索已改为调用共享规划器。现有 Radial / Transition / Inline 分段、工位 Marker、基座 A—B 轴和连续 IK 均未改变。

另移除了 `CompleteTransfer()` 中把等价原始角瞬时 Wrap 到 \((-\pi,\pi]\) 的写入。该写入造成真实追踪中的 `345° → -15°`、单帧 Raw J2 步长约 `360°`。移除后，后续规划继续通过 `UnwrapNear` 选择离当前状态最近的等价圈数，十循环无累计漂移。

## 新增可配置参数

所有新增生产参数均为 `[Export]`，默认值不覆盖场景现有数据：

| 参数 | 默认值 | 用途 |
|---|---:|---|
| `Arm2UsePlannedFoldThrough` | `true` | 生产兼容开关；`false` 可回到旧 Front 半径直接旋转 |
| `Arm2FoldThroughRampDuration` | `0.08 s` | 每个穿越/换向子段的半余弦 ramp |
| `Arm2FoldThroughMaxJointTravelDegrees` | `45°` | 限制共享规划器搜索范围 |
| `Arm2FoldThroughEqualLinkTolerance` | `0.01 px` | 验证 `L1≈L2` |
| `Arm2FoldThroughAlignmentToleranceDegrees` | `0.1°` | 验证工具与径向轴共线 |
| `Arm2FoldThroughSingularEnterDistance` | `0.5 px` | 进入完全折叠事件区 |
| `Arm2FoldThroughSingularExitDistance` | `1.0 px` | 离开事件区，形成迟滞 |
| Search / Validation / ArcLength samples | `2048 / 512 / 512` | 搜索、预验证和弧长表精度 |
| `Arm2FoldThroughRuntimeStepToleranceDegrees` | `0.5°` | 帧离散误差余量，不代替速度约束 |

Lab 的速度、ramp 和采样数也使用 `[Export]`，只影响隔离实验场景。

## 自动测试

环境：Godot 4.5 Mono，.NET 8。

| 检查 | 结果 |
|---|---|
| `dotnet build PRRR-Arm.sln --no-restore` | PASS |
| 全量 xUnit | 142 / 142 PASS |
| Shared Planner + Arm2 composite + Lab 定向测试 | 21 / 21 PASS |
| Procedural Inline Planner | 41 / 41 PASS；保留既有 fallback warning |
| Procedural C# headless smoke | PASS |
| TransferMask 60 FPS、10 自动循环 | PASS |
| TransferMask 240 FPS、1 完整循环 | PASS |
| Pause / Resume / 中途 Reset / Auto Loop | PASS（由现有综合 smoke 覆盖） |
| Lab 自动 FoldThrough | PASS |
| 只读完整路线追踪 | PASS，2722 帧 / 45.367 s |

## 实测运动数据

来源：

```text
output/arm_motion_trace/latest/
```

| 指标 | Arm1 | Arm2 |
|---|---:|---:|
| Front / Rear 实际穿越 | 16 | 8 |
| 最小腕点距离 | 0.010 px | 0.030 px |
| Singular 帧 | 12 | 6 |
| 最大 Wrapped 单帧关节步长 | 11.715° | 1.713° |
| 最大 Raw 单帧关节步长 | 11.715° | 1.713° |
| 径向与切向同帧变化 | 274* | 0 |
| 非命令期关节漂移 | 0° | 0° |

\* Arm1 的计数来自既有 Radial / Transition / Inline 混合路径，只作诊断；本轮刚性互锁验收对象是 Arm2。

Arm2 四条 S 工位腿每条执行一次 Front→Rear 和一次 Rear→Front，所以完整路线共 8 次实际侧别穿越。追踪未发现 J2 约 180°跳转、J4 单帧反向补偿或 360° Raw Wrap。

对 CSV 中 Arm2 `HomeTransfer` 相邻帧进一步核验：

- FoldThrough 有效运动帧的 `1:-2:1` 最大比例残差为 `0.00261°`
  （包含 CSV 六位小数舍入）；
- 工具角相邻帧最大残差为 `0.00131°`；
- Rear rotation 共 253 个相邻帧对，J3/J4 最大变化均为 `0°`。

## 实际渲染验证

截图目录：

```text
output/foldthrough_visual_validation/
```

重点截图：

- `transfer_mask/transfer_mask_arm2_foldthrough_singular.png`
- `transfer_mask/transfer_mask_arm2_foldthrough_rear.png`
- `transfer_mask/transfer_mask_arm2_foldthrough_front_restored.png`
- `lab/lab_planned_foldthrough_front.png`
- `lab/lab_planned_foldthrough_singular.png`
- `lab/lab_planned_foldthrough_rear.png`

人工检查结果：

- Singular 帧两段主连杆真实回到同一径向中心线；
- Rear 姿态下片叉方向保持不变；
- Rear 换向期间主连杆折叠量保持，只有 J2 改变；
- 返回 Front 后正常进入目标工位；
- Mask 始终跟随 Arm2 TCP，目标站旋转未退化；
- 中心重复圆点修复仍有效；
- Lab 画布为 1920×1080，控制、中文解释、实时派生量和动作按钮均可见；
- 没有观察到腔室边界视觉穿透。

## 风险与工程边界

1. **真实关节限位未知。** 当前 Demo 允许 Raw J3 从 `-170°` 连续到 `-190°`。真实控制器若把 `-180°` 设为硬限位，该方案不能直接下发。
2. **完全折叠装配间隙未知。** 二维中心线连续不证明连杆外壳、线缆、轴承罩和片叉在实体设备中可穿越。
3. **Polygon 不是碰撞认证。** 生产预验证只采样中心线，没有连杆宽度、Z 高度和动态挠曲。
4. **速度约束仍是 Demo 级。** 当前使用共享角速度和 half-cosine ramp；没有 J2/J3/J4 各自速度、加速度、Jerk、扭矩和伺服周期参数。
5. **等长连杆是严格前提。** 若以后 L1/L2 改为不等长，`1:-2:1` 不再保证纯径向，规划器会拒绝而不会静默退回 IK。
6. **Arm1 仍有 11.715° 最大单帧步长。** 该值不再来自 Wrap，但来自既有复杂局部路径边界，后续应独立审计，不在本轮扩大修改范围。
7. **视觉通过不等于设备通过。** 本轮结论只覆盖软件、二维运动学、状态机和实际渲染。

## 未修改模块

- `ProceduralTransferController.cs` 与参考场景；
- `PlanarArmKinematics`；
- `TransferExecutionPhase` 枚举和取放片状态顺序；
- Arm1 基座 A—B 轴；
- 工位坐标、路线和路径资源；
- Transition / Inline / Bezier；
- Wafer 归属逻辑；
- UI 工位进度模型；
- Joint2/3/4 节点结构、连杆长度和工具偏移。
