# Action Zero Topology Lab 规格

## 隔离原则

Lab 使用独立机械臂节点和独立 Controller：

```text
PRRR_Arm/ActionZeroTopologyLab/action_zero_topology_lab.tscn
Scripts/Demos/Transfer/ActionZeroLab/ActionZeroTopologyLabController.cs
```

它不引用 TransferMaskDemo 生产机械臂，不参与生产路线，也不与生产
Controller 同时写任何 Joint。加载共享 Profile 后立即深拷贝，运行时
修改不得污染生产 Resource。

候选配置只允许显式保存到 `user://action_zero_lab/`。

## 参数与显示

可编辑：

- BendSign；
- TargetBend；
- WristSide；
- Link1/Link2；
- ToolLocalOffset；
- LocalToolDirection；
- WristSingularityMargin。

显示：

- Base、Joint2/3/4、Wrist、TCP；
- ToolDirection、WristSide；
- `|β|`、腕点距离、TCP 半径；
- Lateral/Singular 区域；
- IK 状态和诊断。

## 实验路径

1. `RadialFixedDirection`：证明 Front→Rear 的纯径向路径必然进入腕点
   零半径，预期被 Guard 阻断。
2. `WristArcClockwise`：腕点以固定非零半径顺时针绕基座半圆。
3. `WristArcCounterClockwise`：相反方向绕行。

弧线实验允许经过 Lateral，但腕点距离必须始终高于安全余量。

每条候选记录：

- 最小腕点距离；
- 最大单样本关节步长；
- Joint2 连续性；
- Joint3 分支；
- Joint4 补偿；
- TCP 路径长度；
- 未建模的设备碰撞风险。

Lab 只输出实验结论。未经单独批准，不得把前后腕点切换路径接入
TransferMaskDemo。

## 截图

必须输出并人工检查：

- Front / 150°；
- Front / 170°；
- Rear / 150°；
- Rear / 170°；
- Singular 拦截；
- 顺/逆时针绕行。

检查连杆交叠、TCP 回缩、腕点位置、片叉方向和奇异区标识。
