# Autoload 运动学统一与 Godot 场景契约

## 1. 本轮结论

基础 `RobotData`、`FkController`、`IkController` 已统一为与搬运 Demo 相同的数学语义：两段主臂到达腕点，第三旋转关节保持工具姿态，工具根偏置与取片偏置显式相加。P 轴继续作为独立升降自由度保存，不再混入 XY 平面 IK。

这次统一解决的是“基础 Autoload 自身前后写法不一致”。五个搬运 Demo 仍保留各自的私有 IK，尚未迁移到共享内核；因此数学契约已经统一，运行时调用链还没有完全收口。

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

`PRRR_Arm/BasicExploration/main_ui.tscn` 的 `PRRR_Arm_Control` 会调用 Autoload 做启动时 FK→IK 自检，但它的旧 Control/TextureRect 机械臂节点没有绑定给求解器，不能当作标准 Node2D profile 的几何来源。旧 `simple_*` / `Samples_robot*` 场景已归入 `PRRR_Arm/BasicExploration`，其独立 Controller 已归入 `Scripts/Demos/Legacy`，不能用核心 Demo 的场景测试替代其视觉几何验证。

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

当前 31 个自动化测试覆盖 FK、IK 往返、250 组确定性随机姿态、外/内边界投影、退化方向、极端输入溢出、横向工具偏置、关节限位失败、可达环参数合法性、全部 Godot 脚本资源/UID 挂载、基础探索场景归类，以及 profile 与七套实际 `.tscn` 装配一致性。构建与测试命令见仓库解决方案。

仍需后续处理：

1. 将五个 Demo 的私有 `SolveIk/SolveContinuousIk` 迁入共享内核，并保持各自 profile 与场景节点绑定；
2. 把 `EffectiveTarget` 和残差传播到 Wafer、UI、日志与 Pick/Place 状态机；
3. 为旧 `simple_*`、`Samples_robot*` 和 `main_ui` 的视觉节点建立几何契约或完成迁移；
4. 增加真实 Godot headless 场景周期、连续碰撞、速度/加速度/jerk 与设备单位验证。
