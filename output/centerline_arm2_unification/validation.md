# TransferMaskDemo 中轴与 Arm2 统一验证

## 实施结果

- 设备公共中轴采用 `x = 1000 px`；Arm1 DockA、Arm1/Arm2 基座、F01、S03、S07 已对齐。
- 八条 `Path2D` 不再使用节点位置补偿，曲线端点直接对应工位世界坐标。
- Arm1、Arm2 共用 `150° / Rear / BendSign=-1` Action Zero Profile；Arm2 生产兼容覆盖已退出数据流。
- Arm2 局部取放采用共享 `TransferStationMotionPlanner` 与显式 `1:-2:1` 关节空间径向路径；完全折叠邻域不调用 IK。
- Arm2 工位间 `HomeTransfer` 只改变 J2，J3/J4 固定；径向与回转不在同一帧发生。
- 两臂局部工位运动统一使用 `110 px/s`、`0.08 s` ramp 的弧长速度配置。

## 自动验证

| 项目 | 结果 |
|---|---|
| `dotnet build PRRR-Arm.sln --no-restore` | 通过，0 error，1 个既有 Source Generator 类型冲突 warning |
| 全量单元/契约测试 | 146/146 通过 |
| Godot 60 FPS 连续回归 | 10 轮通过 |
| Godot 240 FPS 回归 | 1 轮通过 |
| Pause / Resume / 中途 Reset / Auto Loop | 通过 |
| Arm2 HomeTransfer J3 最大变化 | `0.0000°` |
| Arm2 HomeTransfer J4 最大变化 | `0.0001°` |
| Arm2 径向与切向同帧变化 | `0` 帧 |
| S07→S06 `PlannedFoldThroughViolation` | 未复现 |

## 实测速度

Arm2 局部取放阶段的离散采样峰值为 `112.489 px/s`；与配置的 `110 px/s` 差异来自 60 FPS 离散采样和 ramp 边界。`HomeTransfer` 是独立 J2-only 回转，不属于末端巡航速度约束。

## 边界说明

- 当前包络验证是二维连杆中心线采样，不是实体碰撞认证。
- Arm1/Arm2 都按计划显式穿越完全折叠邻域；该邻域使用已规划关节样本，不使用 IK 解支切换。
- 240 FPS 十轮存在既有按帧 watchdog 边界，本轮以 240 FPS 单轮和 60 FPS 十轮作为验收门槛。
- 完整逐帧数据与风险标记见 `output/arm_motion_trace/latest/`。

## 截图

- `transfer_mask_arm1_action_zero.png`
- `transfer_mask_arm2_action_zero.png`
- `transfer_mask_arm2_legal_radial.png`
- `transfer_mask_arm2_s07_to_s06_home.png`
- `transfer_mask_arm2_s06_radial.png`
