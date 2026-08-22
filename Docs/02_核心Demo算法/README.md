# 核心 Demo 算法总览

更新日期：2026-08-22

## 1. 当前算法主线

当前产品候选主线是 TransferMask，不再只是早期五个搬运 Demo 的并列集合：

```text
Robot / Station / Route / Action Zero 配置
→ 配置与场景标定校验
→ TCP 路径或显式关节空间路径
→ IK、投影、连续分支、拓扑与残差验证
→ 弧长时间曲线或关节空间路径采样
→ Joint2 / Joint3 / Joint4 / Base
→ FK 回代、Wafer 归属、状态机与进度快照
```

算法文档统一按“数学推导 → 当前源码写法 → 已有验证 → 审查后可疑点”组织。当前数值是 2D 仿真的场景单位，不是毫米。

## 2. 算法资产与实现线

| 资产/文档 | 主要内容 | 当前实现与角色 |
| --- | --- | --- |
| [01 PRRR 平面运动学与验证](01_PRRR平面运动学与验证.md) | 2R 腕点 + 第三 R 姿态、FK/IK、投影、连续解 | `PlanarArmKinematics` 是共享数学基线；文中旧测试数量按历史基线理解。 |
| [02 单叉程序化搬运](02_单叉程序化搬运.md) | 工位参数化、径向/过渡/直排、状态机 | Procedural 是 Showcase 的单臂展示，也是大型单体参考实现。 |
| [03 Bezier 与双叉](03_Bezier与双叉算法.md) | 三次 Bezier、双叉换叉与净空 | Bezier、DualFork 属于早期算法探索。 |
| [04 双机械臂与移动基座](04_双机械臂与移动基座搬运.md) | 多臂路由与移动基座 | TransWafer、MovingBase 属于早期多臂演进参考。 |
| [05 三轮审查结论](05_三轮审查结论与风险清单.md) | 2026-07-11 产品化风险基线 | 保留历史结论；最新差异见本文与文档审计基线。 |
| [06 完全折叠位主动跨越](06_完全折叠位主动跨越设计记录.md) | `1:-2:1` FoldThrough 与腕点拓扑 | 已形成共享 `TransferJointSpaceRadialPath` 并用于 TransferMask。 |
| TransferMask 双臂论文 | 工位图、路由、Action Zero、Arm1/Arm2 规划、状态机与验证 | 当前产品候选算法的主要研究工程；代码映射需按提交基线复核。 |
| [RTheta 算法论文草稿](RTheta径向机械臂程序化搬运算法论文/main.tex) | `R + theta` 两自由度闭式径向搬运 | 独立实验，适用于径向工位，不替代通用 2R+姿态模型；论文源码结构已完整并可构建 45 页 PDF，但当前仍有 32 处 Overfull、3 处 infinite glue 和字体替代告警，暂不是排版定稿。 |
| Adaptive Station | 工位尺寸与参数适配 | 适配实验，不改变核心运动学事实源。 |

## 3. 当前代码事实

- `RobotData/FkController/IkController` 通过 `PlanarArmKinematics` 统一 BasicExploration 的数学语义，但不是默认 Showcase 两个 Demo 的运行状态源；
- TransferMask 已使用共享 `PlanarArmKinematics`、`ArcLengthMotionProfile` 和 `TransferJointSpaceRadialPath`，并在规划/运行中检查几何、残差和拓扑；
- Procedural、Bezier、DualFork、TransWafer、MovingBase 仍保留各自的 `SolveIk/SolveContinuousIk` 或路径采样逻辑；
- TransferMask Arm1 使用移动基座 `TransferBaseAxis`，因此“P 轴只存在于基础数据模型”已不是全项目准确结论；
- 不可达目标投影到可达边界是安全机制，迁移时保留 `RequestedTarget/EffectiveTarget/ProjectionReason/Residual`，不能退化为静默成功；
- 部分 TransferMask 路径仍使用 `PlanarJointLimits.Unbounded`，适用于视觉仿真，不代表真实机械限位已经验证；
- VTK 只应消费关节姿态和状态快照，不能成为新的 IK 或路径规划事实源。

## 4. 动画实现口径

推荐表述：

> 目标姿态和路径由 IK 或受约束关节空间规划确定；动画阶段按连续关节姿态推进，并通过 FK 形成和校验实际末端运动，从而降低每帧独立逆解在多解与边界处造成的抖动。

边界：部分 Transition/Inline 路径仍会在逐帧路径采样时执行 IK；不能概括为“整个系统只在开始时做一次 IK”。

## 5. 统一验证口径

| 维度 | 断言 |
| --- | --- |
| FK/IK 往返 | 未投影：`norm(FK(q)-p_requested) <= epsilon_p`；投影：对 `p_effective` 校验。 |
| 姿态 | `abs(wrap(theta1+theta2+theta3-phi)) <= epsilon_phi`。 |
| 连续性 | 使用解缠角验证相邻样本 `delta theta`，记录换分支和拓扑穿越。 |
| 投影 | 状态、原因、请求/有效目标和残差必须可追溯。 |
| 关节安全 | 路径全程满足真实限位与速度、加速度、jerk；当前尚未形成设备级证明。 |
| 路径 | 检查实际 FK 轨迹与状态机端点，不只检查绘制线。 |
| 碰撞 | 对连杆、片叉、Wafer、工位和双臂做连续或保守验证；当前未完成。 |
| 时序 | 相同仿真时间输入应与渲染 FPS 无关；当前 240 FPS ContinuousRestart watchdog 仍失败。 |

阈值必须来自设备规格或经批准的仿真要求；历史文档中的 `1` 场景单位、`10^-3 rad` 等只能作为原型阈值。

## 6. Qt/VTK 迁移顺序

| 顺序 | 迁移内容 | 不迁移内容 |
| --- | --- | --- |
| 1 | 固定 JSON/CSV Golden Fixture | 不用 C# 与 C++ 各自随机生成样本。 |
| 2 | `PlanarArmGeometry/Pose/Limits/IkResult`、FK/IK、投影、角度工具 | 不带 `Godot.Vector2/Mathf`。 |
| 3 | 弧长曲线、关节空间径向、Action Zero 与拓扑保护 | 不引用 Qt/VTK。 |
| 4 | TransferMask route/station/state/Wafer ownership | 不直接操作 QWidget 或 actor。 |
| 5 | `SimulationSnapshot` | 不让 UI 成为状态事实源。 |
| 6 | Qt Widgets adapter 与 VTK presenter | 不在显示层重算算法。 |

第一条闭环选择 `EA ↔ EB` shuttle；其他早期 Demo 只在其独有能力仍有产品价值时迁移。
