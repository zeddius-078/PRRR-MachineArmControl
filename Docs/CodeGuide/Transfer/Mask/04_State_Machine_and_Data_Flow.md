# 状态机与数据流

## 1. Mask Demo 状态机

真实枚举定义：`TransferMaskContracts.cs:L62-L73`。

```mermaid
stateDiagram-v2
    [*] --> Idle
    Idle --> ExtendToPick: StartNextTransfer 成功
    ExtendToPick --> PickDwell: 到达源工位
    PickDwell --> RetractFromPick: PickDwellDuration
    RetractFromPick --> HomeTransfer: 回到源动作零位
    HomeTransfer --> ExtendToPlace: 完成跨工位切换
    ExtendToPlace --> PlaceDwell: 到达目标工位
    PlaceDwell --> RetractFromPlace: PlaceDwellDuration
    RetractFromPlace --> Idle: CompleteTransfer
    Idle --> ReturnToGlobalDefault: 路线空闲超过延时
    ReturnToGlobalDefault --> Idle: 到达全局默认姿态
```

可复用 Mermaid 源见 [state_machine.mmd](diagrams/state_machine.mmd)。

## 2. 每个状态的条件与副作用

| 状态 | 进入条件 | 时间/完成条件 | 主要副作用 | 晶圆归属 |
|---|---|---|---|---|
| `Idle` | 初始化、一次搬运完成或 Reset | Run/连续模式/全局默认延时 | 等待或准备下一路线腿 | 位于当前路线工位 |
| `ExtendToPick` | 路径准备成功 | 局部路径/源径向到 100% | 空叉伸向源工位 | 仍在源工位 |
| `PickDwell` | 到达源工位 | `PickDwellDuration` | 锁定终点，设置 carrier | 转移到活动机械臂 |
| `RetractFromPick` | 取片停留完成 | 反向路径到动作零位 | 携片缩回 | 活动机械臂 |
| `HomeTransfer` | 源缩回完成 | Arm1 计划、Arm2 Planned FoldThrough 或兼容极坐标旋转完成 | 跨工位切换 | 活动机械臂 |
| `ExtendToPlace` | 跨工位完成 | 目标局部路径到 100% | 携片伸向目标 | 活动机械臂 |
| `PlaceDwell` | 到达目标工位 | `PlaceDwellDuration` | 锁定终点 | 在阶段结束时转给目标工位 |
| `RetractFromPlace` | 放片停留完成 | 反向路径到动作零位 | 空叉缩回 | 目标工位 |
| `ReturnToGlobalDefault` | 路线完成且空闲延时满足 | 默认姿态计划完成 | Arm1 回全局视觉默认位 | 不改变 |

[代码事实] `TickTransferPhase()` 在 `TransferMaskDemoController.cs:L1821-L1965` 实现上述分派。

## 3. 晶圆归属不变量

运行时由两个字段表达：

- `_waferStation`：晶圆位于哪个工位；
- `_waferCarrier`：晶圆由哪台机械臂承载。

应满足：

```text
AtStation: _waferCarrier == None && _waferStation == 有效工位
OnArm:     _waferCarrier == Arm1/Arm2
```

[代码事实] `StartNextTransfer()` 在 `L1720-L1726` 验证开始时晶圆必须位于路线源工位且无人承载。

[代码事实] `PickDwell` 在 `L1860` 把 `_waferCarrier` 设为活动机械臂；`EnterPhase()`（`L2645-L2666`）与 `CompleteTransfer()`（`L2668-L2695`）在阶段边界提交工位归属。视觉位置由 `RefreshWafer()`（`L3802-L3821`）根据逻辑归属计算。

[工程推断] 逻辑归属与 Sprite 父子关系是两层概念：代码可通过全局位置让晶圆跟随 TCP，而无需在场景树中频繁重挂父节点。

## 4. Pause、Continuous 与 Reset

### Pause

- [代码事实] `TogglePause()` / `Pause()` 改变暂停标志。
- [代码事实] Pause 时不推进 `_phaseTime`，当前路径、路线游标和晶圆归属保留。
- [工程推断] 因为路径对象没有重建，恢复时不会改变 IK 分支或路径几何。

### Continuous

- [代码事实] `SetContinuousEnabled()` 只控制空闲时是否自动发起下一段路线。
- [代码事实] 路线完整结束后，控制器可先回全局默认姿态，再根据设置开始下一轮。

### Reset

- [代码事实] `ResetDemo()` 清除当前路径/计划、阶段时间、错误和活动对象，恢复路线首工位晶圆及机械臂初值。
- [场景事实] Reset 的初值来自场景节点、路线 Resource 和 `_Ready()` 缓存，不是凭空生成。

## 5. 错误状态

[代码事实] 没有单独的 `Error` 枚举状态。错误通过以下组合表达：

```text
_running = false
_diagnostic = error text
当前阶段停止推进或回到 Idle
ProgressSnapshot.CanRun / Diagnostic 更新
```

[工程推断] 这属于“状态 + 诊断字段”设计，而不是显式 Error state。阅读日志时应同时看 `ExecutionPhase`、`CanRun` 和 `Diagnostic`。

## 6. 路线数据流

```text
full_transfer_cycle.tres
  -> TransferRouteDefinition
  -> TransferRouteStep[]
  -> TransferMaskRouteRules.TryValidate()
  -> _sourceStepIndex
  -> sourceStep / targetStep
  -> StationId + ArrivalArm
  -> TransferStationNode + TransferPathEdge
  -> Arm1/Arm2 motion
```

[场景事实] Full route 的逻辑序列为：

```text
F01 --Arm1--> EA --Arm1--> EB --Arm1--> S03
S03 --Arm2--> S08 --Arm2--> S07(Turnaround)
S07 --Arm2--> S06 --Arm2--> S03
S03 --Arm1--> F01
```

[代码事实] `TransferMaskRouteRules` 要求 InboundReturnCycle 从 F01 开始并回到 F01，且 S07 恰有一个 `Turnaround`。

## 7. 工位到关节的数据流

```mermaid
flowchart LR
    A["Scene Marker / Resource"] --> B["TransferStationNode"]
    B --> C["Motion Settings"]
    C --> D["Station / Polar / FoldThrough Planner"]
    D --> E["Motion Path"]
    E --> F["Arc-length Sample"]
    F --> G["TCP + Tool Direction or Planned Joints"]
    G --> H["IK branch or Joint-space guards"]
    H --> I["Joint2 / Joint3 / Joint4"]
    I --> J["EndEffector Global Pose"]
    J --> K["Wafer Visual"]
```

### 坐标和姿态

1. [场景事实] Marker 的 `GlobalPosition` 提供 TCP、InlineStart、基座锚点或方向参考。
2. [代码事实] 规划器把 Marker 转成统一全局坐标的路径段。
3. [代码事实] 路径采样返回 TCP、工具角和可选连续关节姿态；共享径向/FoldThrough 路径直接返回未包角关节姿态。
4. [代码事实] 普通笛卡尔路径由 IK 先减去旋转后的 `ToolLocalOffset` 得到腕点，再解二连杆；FoldThrough 阶段不运行 IK。
5. [代码事实] 两条分支都通过 FK 残差、拓扑与相邻步长验证后才写关节。

## 8. Action Zero 数据流

```text
transfer_action_zero_profile.tres
  -> TransferActionZeroProfile
     Link1 / Link2 / ToolLocalOffset
     BendSign / TargetBend / WristSide
  -> ResolveLocalPose()
  -> base Transform
  -> TCP / Wrist 世界姿态
  -> 场景 Marker 校验
  -> Arm1 Plan 或 Arm2 Calibration
```

[代码事实] 控制器缓存 Profile 指纹，并在运行中复核；配置被改动时不会默默继续使用旧计划。

## 9. UI 数据流

```text
Controller state
  -> TransferProgressSnapshot (immutable view)
  -> ProgressChanged event
  -> TransferProgressPanel
  -> StationProgressItem
  -> Label / ProgressBar / Custom Draw
```

[代码事实] `TransferProgressSnapshot` 构造时把 `ArrivalProgress` 限制在 `[0,1]`，并携带两台机械臂的腕点拓扑快照和诊断文本。

## 10. Procedural Demo 状态机

```mermaid
stateDiagram-v2
    [*] --> Idle
    Idle --> Extend: StartCycle
    Extend --> Dwell: pathT = 1
    Dwell --> Retract: DwellDuration
    Retract --> Idle: pathT = 0
```

[代码事实] `Retract` 使用 `pathT = 1 - t`（`ProceduralTransferController.cs:L514-L520`），因此返回路径是伸出路径的严格逆序采样。
