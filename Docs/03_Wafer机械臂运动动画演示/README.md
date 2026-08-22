# Wafer 机械臂运动动画演示

更新日期：2026-08-22

当前仓库在本目录下尚无归档视频、GIF 或帧序列；已有视觉输出散见 `output`，但它们是运行证据，不等同于正式演示资产。本目录负责登记场景角色、建议分镜、录制参数和验收条件。

## 1. 当前启动入口

默认入口：

```text
PRRR_Arm/DemoShowcase/demo_showcase.tscn
```

Showcase 提供两个当前对外展示入口：

- 工站传输：TransferMask；
- 单臂运动：Procedural。

每次切换都会创建新的场景实例，使演示从已知状态开始。

## 2. 演示与实验矩阵

| 类型 | 名称 | 场景 | 当前角色 | 必录/验证重点 |
| --- | --- | --- | --- | --- |
| 聚合入口 | DemoShowcase | `PRRR_Arm/DemoShowcase/demo_showcase.tscn` | 默认启动与演示切换 | 两 Demo 切换、旧实例释放、状态重新初始化。 |
| 产品候选 | TransferMask | `PRRR_Arm/TransferMaskDemo/transfer_mask_demo.tscn` | 双臂、多工位、路线、进度与诊断主线 | 完整 route、EA↔EB、Arm1 基座、Arm2 FoldThrough、Wafer 唯一归属、异常状态。 |
| 主展示/算法参考 | Procedural | `PRRR_Arm/Procedural_transfer_Demo/procedural_transfer_demo.tscn` | 单臂径向—过渡—直排路径 | 中心/偏置工位、取放片、路径预览、速度异常诊断。 |
| 历史探索 | Basic PRRR | `PRRR_Arm/BasicExploration/main_ui.tscn` | Autoload FK/IK 自检与旧 UI | 数学结果与旧视觉装配差异；不是默认入口。 |
| 历史探索 | Bezier | `PRRR_Arm/BezierTransition/bezier_transition_demo.tscn` | Bezier 姿态过渡研究 | 切线方向、曲率与 IK 连续性。 |
| 历史探索 | DualFork | `PRRR_Arm/DualForkTransfer_demo/dual_fork_transfer_demo.tscn` | 双叉换叉研究 | 活动叉、非活动叉净空与违规路线阻断。 |
| 历史探索 | TransWafer | `PRRR_Arm/TransWafer_demo/trans_wafer_demo.tscn` | 早期双臂搬运 | 多臂编排和 Wafer 归属。 |
| 历史探索 | MovingBase | `PRRR_Arm/MovingBaseTransfer_demo/moving_base_transfer_demo.tscn` | 早期移动基座 | 基座与关节姿态同步。 |
| 算法实验 | RTheta | `PRRR_Arm/RThetaTransferDemo/r_theta_transfer_demo.tscn` | 两自由度闭式径向模型 | 固定 branch、先旋转后径向伸缩、适用边界。 |
| 拓扑实验 | ActionZeroTopologyLab | `PRRR_Arm/ActionZeroTopologyLab/action_zero_topology_lab.tscn` | Front/Rear/FoldThrough 验证 | 奇异区、拓扑穿越次数和关节连续性。 |
| 适配实验 | TransferMaskAdaptive | `PRRR_Arm/TransferMaskAdaptiveDemo/transfer_mask_adaptive_station_demo.tscn` | 工站与参数尺寸适配 | 80/96/120 等视觉尺寸不改变核心路径语义。 |
| 适配实验 | SingleArmAdaptation | `PRRR_Arm/Experiments/SingleArmAdaptation/single_arm_adaptation_lab.tscn` | Robot/EndEffector/Animation profile 分层 | profile 切换、视觉 kit、UI 与模型解耦。 |

## 3. 当前运行证据边界

- DemoShowcase headless smoke 已完成 TransferMask → Procedural → TransferMask 切换；
- TransferMask 60 FPS、单循环与 10 自动循环已有通过记录；
- TransferMask 240 FPS 当前停在 `ContinuousRestart` watchdog，不能宣称任意帧率稳定；
- Procedural 单次往返可完成，但本轮两次观测最大 TCP 速度为 `4276.88–4845.30 px/s`，现有 smoke 未验证速度上限；
- RTheta 已完成 2 个循环和 8 个工位口方向检查，报告最大 pickup 误差 `0.0002` 场景单位；
- Adaptive 参数面板、120 px 工站适配和工站显示层 smoke 已通过；显示层场景退出时仍报告对象/资源未释放告警；
- headless 通过只证明被断言的运行链，不证明画面无穿模、真实设备安全或视觉质量；
- 正式录制前应以待提交的审计基线重新运行，并在视频旁记录 commit、场景、参数、帧率和告警。

## 4. 录制规范

1. 从 Reset/Home 开始，至少覆盖一次完整取放和回程；
2. 建议 1920×1080、30 fps、H.264 MP4；若验证帧率相关问题，另录 60/120/240 FPS trace，不把屏幕录制帧率当作仿真帧率；
3. 画面保留当前工站、下一工站、执行阶段、Wafer 归属、路径进度和异常信息；
4. 文件名：`YYYYMMDD_demo_场景_参数_版本.mp4`；
5. 视频旁增加同名 `.md`，记录 Git commit、场景路径、窗口尺寸、参数、运行 FPS、投影/限位状态和验收结论；
6. 失败或告警录像保留原状态，不剪掉诊断信息。

## 5. 推荐分镜

```mermaid
flowchart LR
    A[Home/Idle 2秒] --> B[路线与当前工站]
    B --> C[ExtendToPick]
    C --> D[PickDwell / 归属切换]
    D --> E[Retract + HomeTransfer]
    E --> F[ExtendToPlace]
    F --> G[PlaceDwell / 归属切换]
    G --> H[Return / 完成状态]
```

## 6. Qt/VTK 迁移演示要求

第一条迁移演示为 TransferMask `EA ↔ EB` shuttle。Godot 和 Qt/VTK 两端使用同一配置与 Golden Trace，至少对比：

- 状态阶段顺序；
- 当前/下一工站与路径进度；
- 三关节角、基座位置、TCP 与 Wafer 归属；
- 投影状态、有效目标和残差；
- 正交视图中的空间关系。

视觉风格可以随 Qt/VTK 调整，算法 trace 和状态语义不能因渲染框架改变。
