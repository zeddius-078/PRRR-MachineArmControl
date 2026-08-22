# Autoload 运动学统一、当前边界与迁移口径

更新日期：2026-08-22。本文保留 Autoload 统一的实现结论，但需要明确：当前默认入口是 DemoShowcase；Autoload 主要服务 BasicExploration 自检与兼容链，不是 TransferMask/Procedural 两个主展示场景的运行状态源。

## 1. 本轮结论

基础 `RobotData`、`FkController`、`IkController` 已统一为与搬运 Demo 相同的数学语义：两段主臂到达腕点，第三旋转关节保持工具姿态，工具根偏置与取片偏置显式相加。P 轴继续作为独立升降自由度保存，不再混入 XY 平面 IK。

这次统一解决的是“基础 Autoload 自身前后写法不一致”。Procedural、Bezier、DualFork、TransWafer、MovingBase 五个早期搬运 Demo 仍保留各自的私有 IK；当前产品候选 TransferMask 已直接使用 `PlanarArmKinematics`、共享弧长运动曲线和关节空间径向规划器。因此数学契约已部分收口，但全项目仍存在多套实现。

## 2. 统一后的职责

| 文件 | 职责 |
| --- | --- |
| `Scripts/Core/Kinematics/PlanarArmKinematics.cs` | 无状态 FK/IK、连续等价角候选、机械限位筛选、安全投影、残差与场景几何校验。 |
| `Scripts/Core/Kinematics/RobotProfiles.cs` | 标准 Wafer 臂与紧凑多臂的显式几何 profile。 |
| `Scripts/Runtime/Autoloads/RobotData.cs` | Autoload 配置与运行状态；P 轴独立；平面几何是 XY 算法事实源；旧 DH 数组仅作兼容视图。 |
| `Scripts/Runtime/Autoloads/FkController.cs` | Godot Autoload adapter，所有 FK 委托给共享数学内核。 |
| `Scripts/Runtime/Autoloads/IkController.cs` | Godot Autoload adapter，权威 `Solve()` 返回结构化结果；旧 `ComputeIK()` 仅作兼容入口。 |

统一模型为：

```text
p = O
  + L1 u(θ1)
  + L2 u(θ1+θ2)
  + R(θ1+θ2+θ3) (toolRootOffset + pickupOffset)
```

## 3. 场景装配不是代码默认值的附属品

Godot 场景节点位置直接参与机械臂几何，因此检查不能只看 C#。本轮测试直接读取下列 `.tscn`，定位 `Joint3`、`Joint4`、`EndEffector` 的 Node2D 块，再与代码 profile 比较：

| 场景组 | 被检查的场景/机械臂 | 场景装配与 profile |
| --- | --- | --- |
| 标准臂 | Procedural、Bezier、DualFork | `L1=168`、`L2=168`、`tool=193+69=262` |
| 紧凑臂 | TransWafer Arm1/Arm2、MovingBase Arm1/Arm2 | `L1=101`、`L2=101`、`tool=116+41=157` |

对应回归位于 `Tests/PRRR-Arm.Tests/SceneAssemblyContractTests.cs`。如果上述节点位置被修改而 profile 未同步，测试会失败。`Tests/PRRR-Arm.Tests/GodotSceneReferenceContractTests.cs` 递归检查全部 `.tscn/.tres` 脚本路径、`.cs.uid` 一致性、四个 Autoload、主场景与核心 Controller 挂载，以及 GDScript 的 `load/preload` 路径。这样可同时阻止“C# 数学正确，但 `.tscn` 装配已经漂移”和“脚本仍存在，但场景引用已断开”的静默回归。

`PRRR_Arm/BasicExploration/main_ui.tscn` 的 `PRRR_Arm_Control` 会调用 Autoload 做 FK→IK 自检，但它已不是默认主场景。其旧 Control/TextureRect 机械臂节点没有绑定给求解器，不能当作标准 Node2D profile 的几何来源。旧 `simple_*` / `Samples_robot*` 场景已归入 `PRRR_Arm/BasicExploration`，其独立 Controller 已归入 `Scripts/Demos/Legacy`，不能用 TransferMask 的场景测试替代其视觉几何验证。

## 4. 安全投影契约

不可达目标投影到可达环是保留的安全机制，不是错误修复时要移除的行为。统一后的 `PlanarIkResult` 显式给出：

- `Status`：精确、已投影、关节限位失败或无效输入；
- `RequestedTarget` 与 `EffectiveTarget`；
- `ProjectionReason` 与 `ProjectionResidual`；
- 求得的姿态、FK 回代位置残差和实际弯折侧。

旧版逐关节硬裁剪已移除。现在先枚举连续等价解，再用限位过滤；若没有候选满足限位，返回 `JointLimitViolation`，不会把一个裁剪后残差未知的姿态伪装成成功。

## 5. 几何 profile 与兼容边界

基础 Autoload 默认采用标准臂 profile：`168 / 168 / (193+69)`。紧凑多臂必须显式选择紧凑 profile，不能把标准臂的全局长度直接套入所有场景。

`RobotData` 中旧名称 `Link2Length/Link3Length/Link4Length/EndEffectorXOffset` 和 `GetDHParameters()` 暂时保留，避免旧场景/脚本引用立即断裂；新代码应使用 `ShoulderLinkLength`、`ForearmLinkLength`、`ToolRootLocalOffset`、`PickupLocalOffset` 与 `PlanarGeometry`。

## 6. 验证证据与剩余风险

2026-07-11 的 31 项测试是该轮 Autoload 统一的历史证据。截至 2026-08-22，测试项目已扩展到 156 项；本轮实测 153 项通过、3 项失败。失败来自旧主场景断言和脚本资源检查不接受合法 `.gd`，不是已确认的 Autoload 数值失败，但必须在 Qt/VTK 迁移 M0 冻结基线前修复。

仍需后续处理：

1. 以 TransferMask 已使用的共享核心为迁移事实源；五个早期 Demo 不逐份复制，只提取仍需保留的独有能力；
2. 把 `EffectiveTarget` 和残差传播到 Wafer、UI、日志与 Pick/Place 状态机；
3. 为旧 `simple_*`、`Samples_robot*` 和 `main_ui` 的视觉节点建立几何契约或完成迁移；
4. 增加真实 Godot headless 场景周期、连续碰撞、速度/加速度/jerk 与设备单位验证。

迁移到 Qt Widgets C++ + VTK 时，不应把四个 Autoload 直接翻译为 Qt 全局单例。推荐映射为显式装配的 `RobotDefinition/RobotState`、平台无关 `KinematicsService` 和 application composition root；Qt/VTK adapter 只消费结果。
