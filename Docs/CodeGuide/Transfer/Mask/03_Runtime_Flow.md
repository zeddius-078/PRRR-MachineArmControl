# 运行流程与主要调用链

## 1. Mask Demo 场景初始化

```text
transfer_mask_demo.tscn
  -> Godot 反序列化 Export 属性
  -> TransferMaskDemoController._Ready()             L278
  -> 创建 Arm1 / Arm2 RobotRig
  -> ValidateRequiredNodes() / ValidateConfiguration()
  -> 缓存初始关节角与标定值
  -> DiscoverSceneData()                              L651
  -> SelectRoute()
  -> ResetDemo()                                      L503
  -> PublishProgress()
```

[场景事实] 控制器挂载在 `transfer_mask_demo.tscn:L80-L108` 的根 `Node2D`，两套机械臂、Marker、工位根、路径根、晶圆与路线 Resource 均由场景绑定。

[代码事实] `_Ready()` 位于 `TransferMaskDemoController.cs:L278-L321`。配置无效时 `_configurationValid` 为 false，UI 可显示诊断，但不会进入正常搬运。

## 2. 每帧入口

`TransferMaskDemoController._Process()`：`L323-L392`

```text
_Process(delta)
  -> 若 Pause：不累计运动时间
  -> 检查 Action Zero Profile 是否在运行中被修改
  -> Idle：
       连续运行延时 / 下一段传输
       Arm1 全局默认姿态延时
  -> 非 Idle：
       _phaseTime += delta
       TickTransferPhase()
  -> RefreshWafer()
  -> PublishProgress()
```

[代码事实] Pause 不是销毁路径或重新规划，而是暂停阶段时间推进。恢复后继续采样同一个运动对象。

## 3. 一次 Mask 搬运的准备

`StartNextTransfer()`：`TransferMaskDemoController.cs:L1691-L1819`

1. [代码事实] 确认当前处于 `Idle` 且路线游标对齐。
2. [代码事实] 复核运行中的 Action Zero Profile 未发生变更。
3. [代码事实] 验证路线索引和晶圆确实位于源工位。
4. [代码事实] 解析源/目标 `TransferStationNode`、执行机械臂和 `TransferPathEdge`。
5. [代码事实] Arm1 调用 `TryPrepareArm1TransferMotion()`；Arm2 先调用 `TryCreateArm2PolarMotion()`，默认再调用 `TryCreateArm2FoldedHomeMotion()`。
6. [代码事实] 设置路径阶段、工位进度、运行标志。
7. [代码事实] 进入 `ExtendToPick`，并先把机械臂写到路径起始姿态。

[代码事实] 任一校验失败都会设置 `_running=false`、调用 `ReportError()` 并在关节动作前返回。

## 4. 阶段分派

`TickTransferPhase()`：`L1821-L1965`

| 阶段 | Arm1 调用 | Arm2 调用 | 下一阶段 |
|---|---|---|---|
| `ExtendToPick` | `TickArm1LocalMotion(sourceSide:true, extending:true)` | `TickArm2PolarMotion(SourceRadial, 0->1)` | `PickDwell` |
| `PickDwell` | 锁定源路径终点 | 锁定 SourceRadial 终点 | `RetractFromPick` |
| `RetractFromPick` | 同一路径反向采样 | `SourceRadial, 1->0` | `HomeTransfer` |
| `HomeTransfer` | `TickArm1HomeTransfer()` | 默认 `TickArm2FoldedHomeTransfer()`；兼容模式为 `Rotation, 0->1` | `ExtendToPlace` |
| `ExtendToPlace` | 目标路径正向采样 | `TargetRadial, 0->1` | `PlaceDwell` |
| `PlaceDwell` | 锁定目标路径终点 | 锁定 TargetRadial 终点 | `RetractFromPlace` |
| `RetractFromPlace` | 目标路径反向采样 | `TargetRadial, 1->0` | `Idle` |
| `ReturnToGlobalDefault` | `TickArm1GlobalDefaultReturn()` | 不参与 | `Idle` |

[代码事实] Pick/Place Dwell 每帧重新写终点姿态，是为避免停留期间因其他状态或浮点残差产生视觉漂移。

## 5. Arm1 主要调用链

### 5.1 路径准备

```text
StartNextTransfer()                                  L1691
  -> TryPrepareArm1TransferMotion()                  L1967
     -> TryBuildArm1StationPath(source)
        -> TransferStationMotionPlanner.TryBuild()   TransferStationMotionPath.cs:L303
     -> TryBuildArm1StationPath(target)
     -> TransferArm1ActionZeroPlan.TryCreate()
     -> ValidateArm1ActionZeroPlanBaseSamples()
     -> Arm1TransferMotion
```

[代码事实] `TransferStationMotionPlanner.TryBuild()` 对非对心工位构建 `Radial -> Transition -> Inline`；对心工位简化为 Radial。径向段由 `TransferJointSpaceRadialPlanner` 按 `1:-2:1` 关节耦合生成，构建后继续检查残差和相邻关节步长。

### 5.2 工位局部动作

```text
TickArm1LocalMotion()                                L2058
  -> ArcLengthMotionProfile.SampleDistance(time)
  -> TransferStationMotionPath.Sample(normalizedDistance)
  -> ApplyArm1StationPathSample()
  -> 写 BaseMover.GlobalPosition
  -> 写 Joint2/Joint3/Joint4.Rotation
  -> RefreshWafer()
```

[代码事实] 伸出和缩回共用一个路径对象；缩回通过反向进度得到原路返回，不重新解另一条几何路径。

### 5.3 跨工位 Action Zero

```text
TickArm1HomeTransfer()                               L2100
  -> ConstrainedActionZero:
       TransferArm1ActionZeroPlan.Sample()
       基座沿 TransferBaseAxis 插值
       Joint2 连续旋转
       Joint3 / Joint4 固定
  -> LegacyJointLerp:
       对旧关节姿态做插值
  -> ApplyArm1ActionZero()
```

[代码事实] 默认场景使用 `ConstrainedActionZero`。Legacy 分支保留用于兼容/对照，不应与默认受约束方案混为一谈。

## 6. Arm2 主要调用链

### 6.1 路径准备

```text
StartNextTransfer()
  -> TryCreateArm2PolarMotion()
     -> TransferPolarMotionPath.TryCreate()
     -> ValidateArm2PolarMotionSamples()
     -> 验证允许运动多边形与腕点拓扑
```

`TransferPolarMotionPath` 仍提供：

1. 源工位 Front 拓扑径向缩回或伸出；
2. 兼容模式使用的固定半径旋转；
3. 目标工位 Front 拓扑径向伸出或缩回。

[数学解释] 每段只改变半径或角度中的一个量，因此“径向”和“切向”语义可被单独验证。

### 6.2 默认 FoldThrough 跨工位路径

```text
TryCreateArm2FoldedHomeMotion()                      L1092
  -> TransferArm2FoldedHomeMotion.TryCreate()
     -> source Front-to-Rear joint-space radial path
     -> Rear topology J2-only rotation
     -> target Rear-to-Front joint-space radial path
     -> three ArcLengthMotionProfile objects
  -> ValidateArm2FoldedHomeMotionSamples()

TickArm2FoldedHomeTransfer()                         L2480
  -> ApplyArm2FoldedHomePose()                       L2511
  -> raw unwrapped joint-step guard
  -> FK residual / motion envelope / topology guard
  -> write Joint2/Joint3/Joint4
```

[代码事实] 默认 `Arm2UsePlannedFoldThrough=true`。普通工位径向段必须保持 Front；HomeTransfer 才允许受控穿越 Singular，并要求 source 与 target 各恰好一次 Front/Rear 拓扑跨越。

[数学解释] Rear 区旋转只改变 Joint2，Joint3/Joint4 保持不变；这与“固定半径旋转后每帧重新 IK”不同，避免运行中选择另一等价分支。

### 6.3 工位径向逐帧关节写入

```text
TickArm2PolarMotion()
  -> TransferPolarMotionPath.Sample(segment, t)
  -> ApplyArm2PolarPose()                            L2818
     -> 验证基座/Marker 标定未变化
     -> 检查段拓扑和允许区域
     -> TrySolvePose(projection:false)
        -> PlanarArmKinematics.Solve()
     -> TransferWristTopologyGuard.TryEvaluate()
     -> 检查 Action Zero / BendSign / 残差 / 相邻步长
     -> 写 Joint2/Joint3/Joint4
```

[代码事实] `ApplyArm2PolarPose()` 现在要求普通站点动作保持 Front 腕点拓扑。非法姿态会停止当前动作；只有单独规划的 FoldThrough 阶段可以穿越 Singular/Rear。

## 7. 路线与 UI 调用链

```text
TransferProgressPanel._Ready()
  -> 订阅 Run / Pause / Route / Continuous 控件
  -> 订阅 Controller.ProgressChanged

TransferMaskDemoController.PublishProgress()
  -> new TransferProgressSnapshot(...)
  -> ProgressChanged(snapshot)
  -> TransferProgressPanel.ApplySnapshot()
  -> StationProgressItem.SetState()
  -> QueueRedraw()
```

[代码事实] UI 通过控制器公开方法 `RunNext()`、`TogglePause()`、`SetContinuousEnabled()` 发出命令；它不直接写关节或晶圆归属。

## 8. Procedural 单叉调用链

### 8.1 初始化与路径构建

```text
procedural_transfer_demo.tscn
  -> ProceduralTransferController._Ready()           L441
  -> 解析 UI / 机械臂节点
  -> 连接 Slider 与按钮
  -> BuildPath()                                      L960
     -> 对心：解析径向路径
     -> 非对心：Legacy 或 TangentIntersectionOptimized
     -> 五次 Bézier Transition
     -> 重建分段/全局弧长表
     -> 创建 ArcLengthMotionProfile
  -> ApplyHomePose()
```

### 8.2 运行状态

`ProceduralTransferController._Process()`：`L464-L530`

```text
Idle
  -> StartCycle()
Extend
  -> SamplePath(t) L2623
  -> ApplyPose()   L2711
Dwell
  -> 锁定 SamplePath(1)
Retract
  -> SamplePath(1-t)
  -> ApplyHomePose()
Idle
```

[代码事实] 单叉 Demo 的整条伸出路径只使用一个全局弧长速度曲线；中间段界不会重新计时或执行局部 Ease。

## 9. 错误停止

[代码事实] 两套控制器都遵循“先验证、后写节点”：

- `Try*` 方法以 bool 与 `out error` 报告可预期失败；
- Godot 错误/警告保留上下文；
- Mask 控制器把诊断放入 `TransferProgressSnapshot`；
- Headless smoke 以退出码 0/1 表示成功/失败。

[工程推断] 调试时应先找最早的约束错误，而不是只看后续“路径未推进”现象；后者通常是保护逻辑的结果。
