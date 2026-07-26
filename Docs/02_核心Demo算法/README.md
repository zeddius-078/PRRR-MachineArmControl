# 核心 Demo 算法总览

## 1. 当前算法链

```text
工位参数/搬运路由
→ 末端取片点路径（径向 / Bezier 或线性过渡 / 直排 / 基座移动）
→ 安全可达域投影
→ 连续 IK 或关节空间 1:-2:1 径向采样
→ Joint2/Joint3/Joint4
→ Wafer 归属、场景节点和诊断输出
```

算法文档统一按“数学推导 → 当前源码写法 → 已有验证 → 审查后可疑点”组织。公式以当前 2D 搬运 Demo 为准；场景单位是像素式仿真单位，不是毫米。

## 2. 文档与源码

| 文档 | 数学重点 | 当前源码入口 |
| --- | --- | --- |
| [01 PRRR 平面运动学与验证](01_PRRR平面运动学与验证.md) | FK、腕点 IK、可达域投影、连续分支 | 各 Demo 的 `SolveIk()`；基础 `FkController/IkController` |
| [02 单叉程序化搬运](02_单叉程序化搬运.md) | 工位参数化、1:-2:1 径向不变量、状态机 | `ProceduralTransferController.BuildPath/SamplePath` |
| [03 Bezier 与双叉](03_Bezier与双叉算法.md) | 三次 Bezier、几何连续、双叉换叉与净空 | `BezierTransitionController`、`DualForkTransferController` |
| [04 双机械臂与移动基座](04_双机械臂与移动基座搬运.md) | 多臂路由、Home 迁移、移动基座 FK | `TransWaferDemoController`、`MovingBaseTransferController` |
| [05 三轮审查结论与风险清单](05_三轮审查结论与风险清单.md) | 已证实风险、接受的设计决策、验证缺口 | 全项目 |

## 3. 事实口径

- `RobotData/FkController/IkController` 已通过 `PlanarArmKinematics` 统一基础场景的 FK/IK 语义；五个搬运 Demo 仍没有调用共享 `IkController.Solve()`，其私有实现是下一步迁移范围。
- 搬运 Demo 使用“平面 2R 到腕点 + 第三 R 补偿工具姿态”，不是完整 P 轴仿真。
- 不可达目标投影到可达边界是既定安全机制，目的是避免 `acos` 越界和边界附近换解跳动。
- Demo 私有 IK 的投影仍是隐式的：求解结果没有携带“是否投影、实际目标、残差”；基础 Autoload 已通过 `PlanarIkResult` 显式返回。这是 Demo 产品化 interface 缺口，不是否定投影策略。
- `GD.PushWarning()` 是诊断，不是证明；只有带断言和退出码的自动化测试才能形成回归门槛。

## 4. 统一验证口径

| 维度 | 建议断言 |
| --- | --- |
| FK/IK 往返 | 未投影：`||FK(q)-p_requested|| ≤ εp`；投影：`||FK(q)-p_effective|| ≤ εp`。 |
| 姿态 | `|wrap(θ1+θ2+θ3-φ)| ≤ εφ`。 |
| 连续性 | 使用解缠角验证相邻帧 `Δθ`，并记录换分支事件。 |
| 关节安全 | `q_min ≤ q(t) ≤ q_max`，且满足速度、加速度和 jerk 上限。 |
| 路径 | 检查实际 FK 轨迹，不只检查 `PathSegment.A/B` 或绘制线。 |
| 碰撞 | 对全部几何体做连续或保守采样验证，并阻断失败路线。 |

阈值必须来自产品需求或设备规格；当前文档中的 `1` 场景单位、`10^-3 rad` 只能作为原型建议，不能直接作为设备验收标准。
