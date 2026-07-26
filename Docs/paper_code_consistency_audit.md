# 论文—最新代码一致性审计

审计日期：2026-07-26  
审计阶段：第一阶段，只读审计  
论文对象：`Docs/02_核心Demo算法/程序化机械臂动画生成算法论文`  
单臂事实来源：当前工作树中的 `ProceduralTransferDemo` 场景和 C# 控制器  
工程应用事实来源：当前工作树中的 `TransferMaskDemo` 场景、C# 控制器、路径类、校准类、路由资源和测试

## 1. 审计基线

| 对象 | 当前文件 | SHA-256 |
|---|---|---|
| 最新单臂控制器 | `Scripts/Demos/Transfer/Procedural/ProceduralTransferController.cs` | `6B1B6D9DBCC1D28A201CAA20A9A7E48E795F542D57E7A371BBCEABC0F1F0D423` |
| 最新单臂场景 | `PRRR_Arm/Procedural_transfer_Demo/procedural_transfer_demo.tscn` | `69A2AB31FC106B61991D17A264DE0FF7C644C4A7F7AB8C00940AC5337B2045F7` |
| 工程应用控制器 | `Scripts/Demos/Transfer/Mask/TransferMaskDemoController.cs` | `78F9047E6BE68086C30828997CC1FA407A236C9A21286D4710E39EBB1513B619` |
| 工程应用场景 | `PRRR_Arm/TransferMaskDemo/transfer_mask_demo.tscn` | `A3FE41BCB28A0DC78B998D8E7896F3071B1B0BC618257E719C6814268971C76A` |

上述哈希用于第二阶段判断源码是否在写作过程中再次变化。工程应用场景曾在第一阶段审计期间更新；表中记录的是 2026-07-26 19:23 更新后的最终只读复核值，相关 Action Zero Marker 也已按该版本重算。

现有论文记录的单臂控制器哈希是：

```text
9151DAE8EFF15DE156621796D1F47A6A3631BEEA1DE2EF0FF830F01134EB6DFF
```

该哈希与当前工作树不同，因此旧论文不能继续作为当前代码事实说明书使用。

## 2. 机械构型与术语判断

### 2.1 最新单臂 Demo

【源码事实】场景中 Joint2、Joint3、Joint4 均为 `Node2D` 旋转节点，三个角度均被控制器写入 `Rotation`。Joint3 是 Joint2 的子节点，Joint4 是 Joint3 的子节点。两段主臂长度分别是 168，Joint4 到 EndEffector 为 193，EndEffector 到承片点为 69。

因此固定基座单臂的标准构型仍是：

```text
平面 RRR 串联机构
```

数学变量与项目节点的固定映射为：

| 数学变量 | 项目节点 | 机械含义 |
|---|---|---|
| \(q_1\) | Joint2 | 第一旋转关节 |
| \(q_2\) | Joint3 | 第二旋转关节/物理弯折角 |
| \(q_3\) | Joint4 | 工具姿态补偿关节 |

项目名称 `PRRR-Arm` 不能单独作为构型证据。

### 2.2 TransferMask Arm1

Arm1 在同一 RRR 串联链外增加了一个受约束水平平移轴：

```text
P + RRR
```

平移量只能沿 Dock A `(983,724)` 到 Dock B `(1088,724)` 的标定轴变化。`TransferBaseAxis` 明确拒绝轴外写入和区间外写入。它不是平面内任意移动基座。

### 2.3 TransferMask Arm2

Arm2 基座固定在 `(1000,293)`，仍是固定基座 RRR。它使用独立的极坐标互锁路径：

```text
源工位径向运动
→ 固定 Action Zero 半径回转
→ 目标工位径向运动
```

Arm1 和 Arm2 不能在论文中写成相同运动策略。

## 3. 坐标、单位与显示像素

论文保持经典笛卡尔约定：

```text
x 向右
y 向上
逆时针为正
```

Godot 画布中 y 向下、正角视觉方向与经典数学系相反。以基座为参考，论文坐标采用：

\[
\mathbf p^{M}
=
\begin{bmatrix}
1&0\\
0&-1
\end{bmatrix}
\left(\mathbf p^{G}-\mathbf p_B^{G}\right),
\qquad
q^{M}=-q^{G}.
\]

反射变换保持欧氏距离，因此连杆长度、路径长度和 TCP 残差数值不变。

【源码事实】最新单臂 UI 把速度显示为 `px/s`，实际计算使用 Godot 2D Canvas 坐标数值。

【建模约定】论文统一把该数值称为 model unit（MU）。只有在当前世界缩放、Camera 和 Viewport 映射均为 1 时，1 MU 才与一个最终显示像素数值相同。屏幕缩放属于渲染变换，不进入 FK、IK、弧长或工位几何。

## 4. 最新单臂控制器执行链

```text
_Ready
→ 配置 UI、绑定事件、装载预设
→ BuildPath
   → 对心：关节耦合径向段
   → 非对心：优化规划器或 Legacy/失败保持路径
→ RebuildPathLengthCache
→ ArcLengthMotionProfile.TryCreate
→ ApplyHomePose

_Process
→ Idle
→ Extend：按全局弧长距离正向采样
→ Dwell：锁定终点并切换 wafer 归属
→ Retract：按 1-t 反向采样同一路径
→ Idle/Home
```

### 4.1 路径几何

对心工位：

- 只有一个 `Centered` 关节段；
- 使用 \(1:-2:1\) 关节耦合；
- 工具角和保持不变；
- 根据目标半径搜索耦合参数。

非对心工位：

```text
Radial
→ QuinticBezier Transition
→ Inline
```

最新优化规划器包含：

1. 径向方向粗搜索；
2. 径向线与工位进出线切线交点；
3. 径向端和 Inline 端裁切组合；
4. 优先搜索零拐点 C 形路径；
5. 全部 C 形候选失败后才允许单拐点；
6. 五次 Bézier 控制柄搜索；
7. 单调性、自交、曲率、曲率变化、拐点数检查；
8. 腕点可达余量、IK 分支连续性和最大关节采样步长检查；
9. 路径长度、曲率、关节行程等加权评分；
10. 优化失败时按配置 Legacy 回退或生成原地保持失败路径。

### 4.2 连续性

最新五次 Bézier 使用以下端点控制关系：

\[
\mathbf P_1=\mathbf P_0+h_0\mathbf t_0,\quad
\mathbf P_2=\mathbf P_0+2h_0\mathbf t_0,
\]

\[
\mathbf P_4=\mathbf P_5-h_1\mathbf t_1,\quad
\mathbf P_3=\mathbf P_5-2h_1\mathbf t_1.
\]

由此：

- 一阶导数与相邻直线方向一致；
- 曲线端点二阶导数为零；
- 非退化一阶导数条件下，Transition 与零曲率直线达到 \(G^2\)；
- 因为相邻段的参数速度未强制相等，不能据此无条件宣称 \(C^1\)；
- 也不能无条件宣称参数二阶导数匹配的 \(C^2\)。

### 4.3 弧长与时间

每个段都建立累计弧长表：

- 五次 Bézier：128 个离散区间；
- 关节端点段：96 个离散区间；
- 普通直线：1 个区间。

`SegmentParameterAtDistance()` 通过二分查找和区间线性插值完成距离到曲线参数的近似反解。

全路径时间由共享的 `ArcLengthMotionProfile` 决定。速度采用半余弦加速/减速：

\[
v(t)=\frac{v_p}{2}
\left(1-\cos\frac{\pi t}{T_r}\right),
\qquad 0\le t\le T_r.
\]

对应累计距离由 `HalfCosineRampDistance()` 计算。长路径包含加速、匀速、减速；短路径退化为两个对称半余弦速度段。

注意：上式保证速度连续且加速度在阶段连接点归零，但端点跃度不为零，不是严格 jerk-limited S-curve。

## 5. 论文—代码映射表

| 论文位置 | 当前论文结论 | 最新代码事实 | 是否一致 | 第二阶段处理建议 |
|---|---|---|---|---|
| 摘要 | 当前使用三次 Bézier | 当前 Transition 为五次 Bézier | 否 | 重写摘要与关键词 |
| 摘要 | 当前用 cubic smoothstep 驱动动画 | 当前 TCP 时间律为半余弦弧长速度模型 | 否 | 区分 TCP 时间律与姿态插值 |
| 第 1 章源码哈希 | 记录 `9151...B6DFF` | 当前为 `6B1B...D423` | 否 | 更新哈希和审计日期 |
| 第 1 章控制器模块 | 列出旧诊断函数 | 旧速度/加速度诊断函数已删除 | 否 | 按当前 Region 和方法重建模块表 |
| 第 1 章路径事实 | 只确认 C0 | 最新五次过渡在条件满足时达到 G2 | 部分不一致 | 给出严格条件，不夸大 C1/C2 |
| 第 2 章构型 | 固定基座 RRR | 仍为固定基座 RRR | 是 | 保留主体，刷新代码位置 |
| 第 2 章节点映射 | Joint2/3/4 对应 \(q_1,q_2,q_3\) | 当前仍成立 | 是 | 保留 |
| 第 2 章长度 | 168、168、193+69 | 当前场景仍一致 | 是 | 保留，补充场景哈希 |
| 第 2 章单位 | MU 与显示关系说明不足 | 代码标注 px/s，但计算是 Canvas 单位 | 部分不一致 | 增加 Canvas→Viewport 映射说明 |
| 第 3 章 FK | 2R 腕点 + 第三关节工具姿态 | 当前仍成立 | 是 | 保留公式 |
| 第 3 章 IK | 两分支、多圈、连续贪心 | 当前仍成立 | 是 | 补充规划期无副作用 IK |
| 第 3 章不可达投影 | 运行时投影后继续 | 当前 `SolveIk` 仍投影 | 是 | 同时补充规划候选会拒绝不可达 |
| 第 3 章 IK 内核映射 | 暗示主控制器使用共享 `PlanarArmKinematics` | 最新单臂仍有私有 IK 实现 | 否 | 分清单臂控制器与实验/工程共享内核 |
| 第 4 章 Transition | 三次 Bézier | 五次 Bézier | 否 | 重写方程、一二阶导数和曲率 |
| 第 4 章控制点 | `BuildStableBezierControls` | 当前是 `BuildG2BezierControls` / `TryBuildG2BezierControls` | 否 | 更新代码映射 |
| 第 4 章路径规划 | 固定启发式控制柄 | 已加入角度、交点、裁切、约束和评分搜索 | 否 | 新增优化规划器小节 |
| 第 4 章弧长 | 建议未来实现 LUT | LUT 已实现 | 否 | 从“改进方案”提升为“源码事实” |
| 第 5 章当前时间律 | cubic smoothstep | 半余弦速度曲线 | 否 | 以半余弦为当前实现，保留方案比较 |
| 第 5 章 quintic | 仅推荐方案 | 用于过渡姿态插值，但不驱动全局 TCP 时间 | 部分不一致 | 精确限定作用域 |
| 第 5 章主动约束 | 尚未控制加速度和跃度 | 当前仍无完整关节主动约束 | 是 | 保留未来 S-curve/约束迭代 |
| 第 6 章段选择 | 按估计段长度分配 | 按 LUT 弧长定位和反解参数 | 否 | 重写采样公式 |
| 第 6 章反向 | 几何倒放但 IK 不一定严格倒放 | 当前仍在线反解 Cartesian 段 | 是 | 保留风险，补充分段事实 |
| 第 6 章状态机 | Idle/Extend/Dwell/Retract | 当前仍一致 | 是 | 保留并刷新时间律 |
| 第 7 章路径结构 | 实验 Transition 仍是直线 | 当前参考 Demo 已有五次过渡 | 否 | 区分参考 Demo 与 SingleArmAdaptation |
| 第 7 章推荐能力 | LUT、五次过渡仍待实现 | 参考 Demo 已部分实现 | 否 | 调整为“已实现/仍待实现”矩阵 |
| 第 8 章证据表 | G2 未证明、LUT 未实现 | 当前源码已有对应结构和验证数据 | 否 | 刷新后成为第 9 章 |
| 符号表 | \(s=\sigma(t)\) 映射到 `Ease` | 当前映射为 `ArcLengthMotionProfile.DistanceAtElapsed` | 否 | 更新符号表 |
| 符号表 | 速度、加速度映射到已删除诊断函数 | 函数不存在 | 否 | 改为数学量/待实现约束 |
| 全局代码映射表 | 包含多个已删除方法 | 当前方法名和职责已变化 | 否 | 重建整张表 |
| 参考文献 | 内部源码条目仍是旧哈希 | 当前源码已变化 | 否 | 更新内部源码文献 |

## 6. TransferMask 工程调用关系

```text
TransferRouteDefinition / TransferRouteStep
                    │
                    ▼
TransferMaskDemoController
├─ TransferStationNode：工位能力与 Marker
├─ TransferBaseAxis：Dock A/B 平移轴约束
├─ TransferArm1ActionZeroPlan：Mover + Joint2，Joint3/4 固定
├─ TransferStationMotionPlanner：Arm1 局部路径
├─ TransferStationMotionPath：分段采样与弧长 LUT
├─ TransferArm2ActionZeroCalibration：Arm2 安全回转半径
├─ TransferPolarMotionPath：Arm2 径向/回转互锁
├─ PlanarArmKinematics：共享 FK/IK、投影状态、多解连续选择
└─ Joint Node2D / Wafer：最终场景写回
```

重要边界：

- `TransferStationMotionPlanner` 是 `TransferStationMotionPath.cs` 内部静态类，不是单独文件；
- Arm1 路由腿不使用场景 `Path2D` 作为实际局部运动轨迹，而是根据 Station Marker 动态构建；
- Arm2 路由腿要求存在匹配的 `Path2D` 用于拓扑和端点校验，但实际执行路径由 `TransferPolarMotionPath` 生成；
- TransferMask 的 Arm1 Transition 当前仍为三次 Bézier，不是最新单臂五次优化规划器；
- TransferMask 的 Arm1 局部路径与最新单臂共享的是机械思想和 `PlanarArmKinematics`，不是完整规划器实现。

## 7. TransferMask 场景事实

### 7.1 机械几何

| 项目 | 数值 |
|---|---:|
| Arm1/Arm2 第一主臂 | 101 MU |
| Arm1/Arm2 第二主臂 | 101 MU |
| Joint4 到 EndEffector | 116 MU |
| EndEffector 到承片点 | 41 MU |
| 总工具偏移 | 157 MU |
| Dock A | `(983,724)` Godot 全局坐标 |
| Dock B | `(1088,724)` Godot 全局坐标 |
| Arm1 基座轴长度 | 105 MU |
| Arm1 canonical Action Zero TCP 半径 | 121.9231 MU |
| Arm2 固定基座 | `(1000,293)` |
| Arm2 Action Zero TCP | `(1192.0769,293)` |
| Arm2 Action Zero TCP 半径 | 192.0769 MU |

### 7.2 Arm1 工位

| 工位 | Arm1 Dock | Axis Distance | Offset from Axis | Inline Stroke | Action Zero | 局部路径 |
|---|---|---:|---:|---:|---:|---|
| F01 | A | 168.00 | 0.00 | 60.00 | 121.9231 | Centered |
| F02 | B | 167.00 | 0.00 | 60.00 | 121.9231 | Centered |
| EA | A | 200.00 | +62.00 | 12.00 | 121.9231 | Radial/Transition/Inline |
| EB | B | 305.00 | -64.00 | 60.00 | 121.9231 | Radial/Transition/Inline |
| S03 | A | 约 192.67 | 约 0 | 约 60.21 | 121.9231 | Centered |

这些值来自 `.tscn` Marker，不是论文人工设定。

### 7.3 路由

完整路由资源的实际顺序：

```text
F01
→ EA   (Arm1)
→ EB   (Arm1)
→ S03  (Arm1)
→ S08  (Arm2)
→ S07  (Arm2, Turnaround)
→ S06  (Arm2)
→ S03  (Arm2)
→ F01  (Arm1)
```

S03 的 `AccessibleArms=3`，是当前明确允许 Arm1/Arm2 交接的工位。

## 8. 动作时序差异

TransferMask 每个路由腿的状态机为：

```text
ExtendToPick
→ PickDwell
→ RetractFromPick
→ HomeTransfer
→ ExtendToPlace
→ PlaceDwell
→ RetractFromPlace
→ Idle
```

Arm1：

- 源/目标局部路径使用 `ArcLengthMotionProfile`；
- `HomeTransfer` 默认采用 `TransferArm1ActionZeroPlan`；
- `SampleMover()` 和 Joint2 用同一平滑进度；
- Joint3、Joint4 固定为 canonical Action Zero；
- 持续时间取基座平移需求和 Joint2 角速度需求的最大值。

Arm2：

- 各极坐标阶段使用配置时长；
- `Ease()` 使用 cubic smoothstep；
- 径向段禁止切向变化；
- 回转段禁止半径变化；
- 控制器在关节写回前验证安全区域、Action Zero、互锁、精确 IK 和 TCP 残差。

因此不能把论文中的一种全局时间模型笼统套用到 TransferMask 的全部阶段。

## 9. 验证证据

本轮重新执行：

```text
dotnet test PRRR-Arm.sln --no-restore
结果：96/96 通过
```

在 2026-07-26 19:23 的工程场景更新后，本轮重新执行 Godot 4.5 Mono headless：

| 场景 | 运行条件 | 结果 |
|---|---|---|
| `procedural_transfer_headless_smoke.tscn` | 默认 headless | 通过，退出码 0 |
| `transfer_mask_headless_smoke.tscn` | 固定 60 FPS | 通过，退出码 0；10 自动循环完成 |
| `transfer_mask_headless_smoke.tscn` | 固定 240 FPS | 失败，退出码 1；第二阶段重跑停在 `ContinuousRestart`；第一阶段曾停在 `GlobalDefaultReturn` |
| `transfer_mask_legacy_headless_smoke.tscn` | 默认 headless | 通过，退出码 0；1 自动循环完成 |

因此，当前不能写成“TransferMask 60/240 FPS 均已通过”。240 FPS 结果首先是测试/执行时限冲突的证据，不足以单独证明机械轨迹错误；第二阶段必须保存完整日志并判断是 watchdog 预算、固定帧推进成本，还是状态机未按预期完成。第一阶段不为论文修改 Godot 代码。

现有 `output/inline_planner/validation_results.csv` 的记录日期为 2026-07-25，共 41 行验证结果，失败 0 行。记录中的最大位置接缝误差为 0，最大切向误差约 `0.00015°`，最大端点曲率约 `1e-6`，最大相邻关节采样步长约 `1.191813°`。这些数据必须标注为既有验证记录，第二阶段重新运行后才能写成“本轮实测”。

现有 `Docs/transfer_mask_motion_validation.md` 记录了 2026-07-25 的 10 循环 headless 结果。第二阶段应重新采集日志；在重新采集前不得把其中数值冒充当前运行数据。

## 10. 第二阶段内容处理原则

1. 保留仍成立的 RRR 构型、坐标反射、FK/IK 和多解推导；
2. 用最新五次 Bézier替换“当前三次 Bézier”事实，但保留三次曲线作为 TransferMask 和方法比较；
3. 把弧长 LUT 从“改进方案”调整为“源码事实”；
4. 把当前时间律改写为半余弦速度模型；
5. 保留 quintic time scaling、S-curve、整轨迹 IK 动态规划作为改进方案；
6. 明确区分“最新单臂参考 Demo”“SingleArmAdaptation 实验”和“TransferMask 工程 Demo”；
7. 所有代码位置以当前类型和方法名为准；
8. 不修改 Godot 运行代码来迎合论文。
