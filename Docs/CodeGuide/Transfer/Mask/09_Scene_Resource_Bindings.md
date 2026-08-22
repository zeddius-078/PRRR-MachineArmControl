# 场景、Resource 与代码绑定

## 1. Mask 主场景

文件：`PRRR_Arm/TransferMaskDemo/transfer_mask_demo.tscn`

[场景事实] 根节点 `TransferMaskDemo` 在 `L80-L108` 挂载 `TransferMaskDemoController.cs`。

### 1.1 控制器 NodePath

| Export 字段 | 场景路径/Resource | 使用目的 |
|---|---|---|
| `Arm1BaseMover` | `Equipment/Arm1` | 写 Arm1 移动基座全局位置 |
| `Arm1BaseOrigin` | `Equipment/Arm1/BasePlate` | Arm1 运动学基座原点 |
| `Arm1Joint2/3/4` | `.../ArmAssembly/Joint2/...` | 写三个旋转关节 |
| `Arm1EndEffector` | `.../Joint4/EndEffector` | 工具几何和取片点 |
| `Arm1DockA/B` | `Calibration/Arm1BaseAxis/DockA/B` | 建立 P 关节标定轴 |
| `Arm1ParkTcpA/B` | `Calibration/Arm1ParkPoseA/B/Tcp` | Dock 对应收回 TCP 标定 |
| `Arm1ParkDirectionA/B` | `.../ToolDirection` | Dock 对应工具方向标定 |
| `Arm1ActionZeroTcpReference` | `Calibration/Arm1ActionZeroReference/Tcp` | Arm1 Action Zero TCP 复核 |
| `Arm1ActionZeroDirectionReference` | `.../ToolDirection` | Arm1 Action Zero 工具方向复核 |
| `Arm2BaseOrigin` | `Equipment/Arm2/BasePlate` | Arm2 固定基座原点 |
| `Arm2Joint2/3/4` | `.../ArmAssembly/Joint2/...` | 写 Arm2 三旋转关节 |
| `Arm2EndEffector` | `.../Joint4/EndEffector` | Arm2 工具几何 |
| `Arm2ActionZeroTcp` | `Calibration/Arm2ActionZeroTcp` | Arm2 Action Zero 场景 Marker |
| `StationsRoot` | `Stations` | 发现所有 `TransferStationNode` |
| `PathsRoot` | `TransferPaths` | 发现所有 `TransferPathEdge` |
| `Arm2AllowedMotionArea` | `Arm2AllowedMotionArea` | Arm2 TCP 允许运动多边形 |
| `Wafer` | `Wafer` | 晶圆 Sprite |
| `ActionZeroProfile` | `transfer_action_zero_profile.tres` | 双臂共用动作零位事实源 |
| `Routes` | Full route + Shuttle route | 可切换搬运路线 |

[代码事实] `ValidateRequiredNodes()` 和 `ValidateConfiguration()` 在 `_Ready()` 中检查这些绑定。缺失必需节点会使 `CanRun=false`。

## 2. 工位节点

| StationId | 场景位置 | 可达机械臂 | Arm1 BaseAnchor | Arm1 HomeTcp 局部位置 | InlineStart 局部位置 |
|---|---:|---|---|---:|---:|
| F01 | (983, 892) | Arm1 | DockA | (0, -63.2814) | (0, -60) |
| F02 | (1088, 891) | Arm1 | DockB | (0, -62.2814) | (0, -60) |
| EA | (783, 662) | Arm1 | DockA | (99.9773, 30.993) | (12, 0) |
| EB | (783, 788) | Arm1 | DockB | (202.5135, -42.4946) | (60, 0) |
| S03 | (999, 532) | Arm1 + Arm2 | DockA | (-7.3036, 87.6432) | (-5, 60) |
| S04 | (807, 403) | Arm2 | - | - | - |
| S05 | (701, 292) | Arm2 | - | - | - |
| S06 | (808, 181) | Arm2 | - | - | - |
| S07 | (999, 71) | Arm2 | - | - | - |
| S08 | (1190, 182) | Arm2 | - | - | - |
| S09 | (1191, 402) | Arm2 | - | - | - |

证据：`transfer_mask_demo.tscn:L323-L643`。

[场景事实] 只有 Arm1 可达工位声明 `Arm1BaseAnchor`、`Arm1HomeTcp`、`Arm1InlineStart`；Arm2 工位径向段由固定基座极坐标规划取得，不需要这些 Marker。Arm2 HomeTransfer 的 FoldThrough 使用工位角、Action Zero 与共享关节空间规划器，同样不读取 Arm1 Marker。

[代码事实] `Arm2UsePlannedFoldThrough` 的脚本默认值为 `true`；当前场景没有覆盖该 Export，因此 Arm2 默认 HomeTransfer 走 Planned FoldThrough，关闭后才使用 `TransferPolarMotionSegment.Rotation`。

### PlacementOrientation

`TransferStationNode.PlacementGlobalRotation` 的优先级：

```text
PlacementOrientation.GlobalRotation
  -> Visual.GlobalRotation
  -> StationNode.GlobalRotation
```

[代码事实] 该方向决定工具进入工位的轴向；视觉 Sprite 旋转与数学取放方向应保持一致。

## 3. TransferPathEdge

| Path2D | From -> To | Arm | 双向 | Curve2D 作用 |
|---|---|---|---|---|
| `F01_EA` | F01 -> EA | Arm1 | 否 | 拓扑/视觉跨工位连线 |
| `EA_EB` | EA -> EB | Arm1 | 是 | 支持 shuttle 往返 |
| `EB_S03` | EB -> S03 | Arm1 | 否 | Arm1 入 Chamber 接口 |
| `S03_F01` | S03 -> F01 | Arm1 | 否 | Arm1 返回 F01 |
| `S03_S08` | S03 -> S08 | Arm2 | 否 | Arm2 入站第一腿 |
| `S08_S07` | S08 -> S07 | Arm2 | 否 | 到 Turnaround |
| `S07_S06` | S07 -> S06 | Arm2 | 否 | 返回第一腿 |
| `S06_S03` | S06 -> S03 | Arm2 | 否 | 返回 LoadLock |

证据：`transfer_mask_demo.tscn:L645-L703`。

[代码事实] `TryMatch()` 检查执行机械臂与方向；只有 `Bidirectional=true` 才允许反向匹配。

## 4. 路线 Resource

### Full transfer cycle

文件：`Routes/full_transfer_cycle.tres`

| 步骤 | 工位 | ArrivalArm | Marker |
|---:|---|---|---|
| 0 | F01 | None | - |
| 1 | EA | Arm1 | - |
| 2 | EB | Arm1 | - |
| 3 | S03 | Arm1 | - |
| 4 | S08 | Arm2 | - |
| 5 | S07 | Arm2 | Turnaround |
| 6 | S06 | Arm2 | - |
| 7 | S03 | Arm2 | - |
| 8 | F01 | Arm1 | - |

[代码事实] `.tres` 保存枚举整数；上表按 `TransferStationId` 和 `TransferArmId` 声明顺序还原，不按节点名称猜测。

### EA / EB shuttle

```text
EA --Arm1--> EB --Arm1--> EA
```

[代码事实] Shuttle route 不允许 `Turnaround`。

## 5. Action Zero Resource

文件：`PRRR_Arm/ActionZero/transfer_action_zero_profile.tres`

| 字段 | 值 | 进入代码 |
|---|---:|---|
| `Link1Length` | 101 | `PlanarArmGeometry` |
| `Link2Length` | 101 | `PlanarArmGeometry` |
| `ToolLocalOffset` | (157, 0) | 腕点/TCP 转换 |
| `ReachEpsilon` | 0.5 | 可达环边界 |
| `BendSign` | -1 | 强制 Action Zero 肘部分支 |
| `TargetBendDegrees` | 150 | Action Zero 腕点半径 |
| `DefaultWristSide` | Rear (-1) | 腕点局部侧别 |
| `LocalToolDirection` | (1, 0) | Action Zero 局部工具轴 |
| `WristSingularityMargin` | 0.5 | 内奇异区保护 |

[代码事实] `TransferActionZeroProfileFingerprint` 用于检测运行期间 Resource 参数变更。

## 6. 程序化单叉场景

文件：`PRRR_Arm/Procedural_transfer_Demo/procedural_transfer_demo.tscn`

### 6.1 机械臂绑定

| Export | NodePath |
|---|---|
| `BaseOrigin` | `PRRRAnimation/BasePlate` |
| `Joint2` | `.../ArmAssembly/Joint2` |
| `Joint3` | `.../Joint2/Joint3` |
| `Joint4` | `.../Joint3/Joint4` |
| `EndEffector` | `.../Joint4/EndEffector` |
| `Wafer` | `Wafer` |
| `StationVisual` | `StationVisual` |

### 6.2 UI 绑定

Slider：

- `StationSideSlider`
- `AxisDistanceSlider`
- `LateralOffsetSlider`
- `InlineStrokeSlider`
- `RetractRadiusSlider`
- `MotionSpeedSlider`

命令：

- `RunButton`
- `CenterLineButton`
- `PresetButton`
- `AutoLoopButton`
- `ResetButton`

[场景事实] 这些绑定位于 `procedural_transfer_demo.tscn:L13-L40`。Slider 改值后控制器在 Idle 中重建路径；运行中不允许随意替换当前路径。

## 7. UI PackedScene 与 Theme

`station_progress_item.tscn`：

- 根 `Control` 最小尺寸 298 x 58；
- 绑定 Station/Phase/State 三个 Label；
- 预留 44 x 44 指示器区域；
- 使用 `StationProgressItem` theme variation。

`transfer_mask_theme.tres`：

- 默认字号 16；
- 进度项圆角 6，边框 1；
- Completed 绿色、InProgress 蓝色、Neutral 浅灰；
- 圆环半径 12、线宽 3、采样 48 点。

[代码事实] `StationProgressItem._Draw()` 读取 Theme 色值/常量，而不是把全部视觉参数硬编码在脚本中。

## 8. Figma 导出清单

`export-manifest.json` 记录：

- Figma 文件：`3KRD95EGoM5i88JiPGfXP4`
- 页面：`157:2`
- Master：`239:4`
- 画布：1600 x 1000 px
- 工位素材：96 x 96 px
- Mask 素材：48 x 48 px

[场景事实] 这份清单说明视觉素材来源与尺寸，不是机械运动学标定文件。

## 9. Headless 与诊断场景

| 场景 | 挂载脚本 | 验证重点 |
|---|---|---|
| `transfer_mask_headless_smoke.tscn` | `TransferMaskHeadlessSmoke.cs` | 默认连续流程 |
| `transfer_mask_one_cycle_headless_smoke.tscn` | 同上 | 一次完整循环 |
| `transfer_mask_legacy_headless_smoke.tscn` | 同上 | Legacy Arm1 HomeTransfer |
| `procedural_transfer_headless_smoke.tscn` | `ProceduralTransferHeadlessSmoke.cs` | 单叉一次往返 |
| `transfer_mask_arm_motion_trace.tscn` | `TransferMaskArmMotionTrace.cs` | 双臂逐帧关节/TCP/事件报告 |
| `procedural_inline_planner_validation.tscn` | `ProceduralInlinePlannerValidation.cs` | 参数扫描与规划指标 |
| `transfer_mask_visual_capture.tscn` | `TransferMaskVisualCapture.cs` | 预定 Action Zero/径向姿态截图 |

[代码事实] Headless 场景通过实例化真实 Demo 补证 NodePath 与生命周期链；不代表视觉输出已人工确认。
