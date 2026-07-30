# Action Zero Profile 迁移计划

## 单一事实源

新增 `TransferActionZeroProfile : Resource`，只保存源参数：

- Link1Length、Link2Length；
- ToolLocalOffset、ReachEpsilon；
- BendSign、TargetBendDegrees；
- DefaultWristSide、LocalToolDirection；
- WristSingularityMargin。

Local Wrist、TCP、关节姿态、TCP 半径和腕点距离全部由纯计算解析器
生成，不允许作为第二套可编辑数据。

解析必须调用现有 `PlanarArmKinematics`，要求 Exact IK、禁止投影并
强制 BendSign。

## 默认 Profile 与兼容覆盖

共享 Profile 默认保持 Arm1 当前生产表现：

```text
L1/L2 = 101/101
ToolLocalOffset = (157, 0)
BendSign = -1
TargetBend = 150°
WristSide = Rear
LocalToolDirection = +X
ReachEpsilon = 0.5 px
WristSingularityMargin = 0.5 px
```

Arm2 使用明确的迁移覆盖：

```text
TargetBend = 170°
WristSide = Front
```

覆盖不复制连杆或工具参数，且必须在启动日志中显示。只有独立实验
场景完成、用户批准共同姿态并通过视觉与完整循环回归后，才能删除。

## Marker 迁移规则

以下 Marker 暂时保留，但只作为只读兼容参考：

- Arm1 canonical Action Zero；
- Arm1 各工位 Home；
- Arm2 ActionZeroTcp。

运行姿态来自 Profile 派生结果。派生值与 Marker 不一致时，在任何
关节写入前停止。这样既能保持当前画面，又消除 Marker 与角度各自
成为运动真值的问题。

## 冻结范围

本轮不修改：

- TransferExecutionPhase；
- Arm1 全局长期 Park；
- Arm1 基座 A—B；
- Radial / Transition / Inline；
- Arm2 正常 Front 极坐标路径；
- 速度、加减速和停留；
- Wafer 跟随、路线和 UI；
- 中心重复圆点修复。

## 删除与保留

删除重复的 Arm1/Arm2 Action Zero BendSign、TargetBend、WristSide
导出字段，以及工位级 Arm1BendSign。Controller 如需继续向测试公开
机械长度，只提供读取 Profile 的只读兼容属性。

保留：

- `Arm1ParkBendSign`：全局长期 Park 的独立概念；
- `Arm1WristSingularityMargin=20 px`：Arm1 路径净空；
- `PickupLocalOffset`：EndEffector 到承片点的视觉分解，并校验
  `EndEffector.Position + PickupLocalOffset == Profile.ToolLocalOffset`。
