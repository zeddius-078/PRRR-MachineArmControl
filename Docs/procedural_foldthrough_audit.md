# ProceduralTransferController 完全折叠穿越审计

## 结论

`ProceduralTransferController` 并未避开完全折叠位。它把 Radial 段建模为显式关节空间轨迹：

\[
J_2(s)=J_{2,0}+s,\qquad
J_3(s)=J_{3,0}-2s,\qquad
J_4(s)=J_{4,0}+s
\]

因此：

\[
\Delta J_2:\Delta J_3:\Delta J_4=1:-2:1
\]

\[
\Delta(J_2+J_3+J_4)=0
\]

工具方向保持不变。对于两段等长主连杆：

\[
J_2+\frac{J_3}{2}=\text{constant}
\]

腕点沿固定径向轴运动。`J3` 可以保存为连续原始角度并经过：

```text
-170° → -180° → -190°
```

完全折叠位置不调用通用 IK；穿越结束后，Transition / Inline 才由连续 IK 接管。

## 当前仓库证据

当前审计基于：

- `Scripts/Demos/Transfer/Procedural/ProceduralTransferController.cs`
- `PRRR_Arm/Procedural_transfer_Demo/procedural_transfer_demo.tscn`
- `Scripts/Demos/Transfer/Procedural/ProceduralTransferHeadlessSmoke.cs`
- `Scripts/Demos/Transfer/Procedural/Diagnostics/ProceduralInlinePlannerValidation.cs`
- `Tests/ProceduralInlinePlanner/procedural_inline_planner_validation.tscn`
- `Tests/Headless/ProceduralTransfer/procedural_transfer_headless_smoke.tscn`

关键代码位置以当前提交 `c018426147a37a41c68347e378edeff76e2b37d2` 为准：

| 机制 | 当前行号 | 证据 |
|---|---:|---|
| 路径构建入口 | 960 | `BuildPath()` |
| 对心 Radial 终点 | 997–999 | `home + (s,-2s,s)` |
| 偏心 Radial 终点 | 1103–1105 | 相同 `1:-2:1` |
| Radial 奇异穿越说明 | 2059–2061 | 明确不调用通用 IK |
| HasJointPose 采样 | 2682–2690 | 原始关节线性插值 |
| HasJointPose 写关节 | 2711–2722 | 直接写 J2/J3/J4 |
| 连续 IK 多解枚举 | 2781–2800 | BendSign × 多圈候选 |
| 多圈展开 | 3265 | `UnwrapNear` |
| Retract 反向采样 | 514–520 | `SamplePath(1-t)` |

## 数据流

```text
工位几何参数
→ BuildPath
→ Radial HasJointPose
→ Transition / Inline Cartesian samples
→ ArcLengthMotionProfile
→ SamplePath
→ ApplyPose
```

### Radial

`PathSegment.HasJointPose=true`，TCP 只作为正运动学派生结果：

```text
unwrapped J2/J3/J4
→ Forward Kinematics
→ Wrist/TCP
```

这一段不执行 IK，不会在腕点零半径处重新选择 Joint2 方向或 BendSign。

### Transition / Inline

连续 IK：

1. 枚举正负 BendSign；
2. 枚举 `-2..+2` 圈等价解；
3. 使用 `UnwrapNear(previous,candidate)`；
4. 使用原始关节角差评分；
5. 以 Radial 终点真实关节姿态作为 reference；
6. 拒绝 Transition / Inline 中途换支。

因此 `-204°` 不会在接管首帧跳回几何等价的 `+156°`。

### Retract

Retract 不重新规划：

```text
forward: SamplePath(t)
reverse: SamplePath(1-t)
```

正反路径严格使用同一组数据和同一组关节空间端点。

## 多工位为什么不构成额外奇异风险

Procedural 的“多工位”是一个连续参数空间：

- StationSide；
- AxisDistance；
- LateralOffset；
- InlineStroke。

复杂性由几何参数和 `Radial → Transition → Inline` 分段承担，不是每个工位各自拥有一套折叠算法。Radial 的奇异穿越语义不随工位数量改变。

## 可直接抽取

- `1:-2:1` 关节轨迹表达；
- unwrapped joint interpolation；
- HasJointPose / Cartesian sample 分流；
- FK 派生 TCP；
- 相同路径 `1-t` 反向采样；
- Radial 结束后以真实关节姿态接续 IK 的原则；
- 对等长连杆、固定工具方向、固定径向轴的适用条件。

## 只能参考、不能整体复制

- Procedural 控制器的 UI 和预设；
- 单臂 `Idle/Extend/Dwell/Retract` 状态机；
- Inline Planner 的候选搜索；
- Procedural 专用工位参数；
- 其私有 `PathSegment` 和私有 IK 实现；
- 未包含真实关节限位和实体碰撞包络的 Demo 安全假设。

## 回归实测

2026-07-31 使用 Godot 4.5 Mono、60 FPS：

| 验证 | 结果 |
|---|---|
| Inline Planner 多工况 | 41/41 PASS |
| Headless smoke | PASS |
| 默认 Extend | 0.800 s |
| TCP 路径长度 | 352.09 px |
| 最大 TCP 速度 | 500.02 px/s |
| 基座位移 | 0.000 px |

日志和 CSV 已保存到仓库外基线目录：

```text
C:\Users\ZYC\.codex\backups\PRRR-Arm\before-procedural-foldthrough-reuse-20260731
```

## 边界

该实现证明动画、数值和运动学连续，不等于真实设备安全认证。仍缺：

- 实际 Joint 限位；
- 速度、加速度、Jerk 和伺服周期；
- 连杆、关节罩、线缆和腔体实体包络；
- 完全折叠装配间隙。
