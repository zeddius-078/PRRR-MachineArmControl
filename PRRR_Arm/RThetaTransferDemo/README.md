# R + theta 单叉程序化搬运 Demo

入口场景：`r_theta_transfer_demo.tscn`

该分支复用 `ProceduralTransferDemo` 的视觉素材和关节 Pivot 层级，但不复用其 Cartesian 路径分段、通用 IK 或多解搜索。控制层唯一连续状态为：

```text
MotionState = (R, theta, branch)
```

其中 `R` 为基座中心到承片点的径向距离，`theta` 为 Godot 2D 坐标中的径向角度，`branch` 为整次运动保持不变的折叠侧。

## 闭式运动学

两段等长主臂长度为 `L`，Joint4 到承片点的共线距离为 `T`：

```text
d = R - T
alpha = acos(d / 2L)
q2 = theta - branch * alpha
q3 = 2 * branch * alpha
q4 = -branch * alpha
```

因此：

```text
q2 + q3 + q4 = theta
pickup = base + R * u(theta)
```

`q2/q3/q4` 只作为派生输出，不作为状态机中的独立变量。

## 动作顺序

```text
Idle
  -> Rotating: R = SafeRadius，仅改变 theta
  -> Extending: theta = StationTheta，仅改变 R
  -> Dwell: Pick / Place
  -> Retracting: theta = StationTheta，仅改变 R
  -> Idle
```

工位目标位于 `base + WorkRadius * u(theta)`。`loadFoup.png` 的局部开口方向为 `+Y`，运行时将其旋转到 `-u(theta)`，所以任意方向工位的开口都朝向基座，并与径向取放线共线。

## 模型边界

严格的 `R + theta` 模型只有两个独立自由度，片叉方向恒有 `q2 + q3 + q4 = theta`。它适合径向工位；若要求非对心工位中片叉保持固定工位姿态并沿直线进入，则需要第三个独立姿态参数，不能继续声称是纯 `R + theta` 模型。

## 与 Vue 3 迁移工程的同步约束

对应 Web 工程：

```text
F:\GodotProject\prrr-arm-web
```

如果 `CoupledLinkLength、ToolRootOffset、PickupLocalOffset、ReachBoundaryMargin`、闭式公式、可达域、分支规则、最短角、速度时间律、MotionPhase、取放片归属或父子节点局部几何发生变化，必须在同一个变更任务中同步 Godot 与 Vue 3 实现。

Godot 端至少同步检查：

```text
RThetaKinematics.cs
RThetaTransferController.cs
r_theta_transfer_demo.tscn
RThetaTransferHeadlessSmoke.cs
r_theta_transfer_headless_smoke.tscn
README.md
```

Web 端至少同步检查：

```text
src/features/r-theta-transfer/domain/config.ts
src/features/r-theta-transfer/domain/kinematics.ts
src/features/r-theta-transfer/domain/robot-transforms.ts
src/features/r-theta-transfer/domain/motion-session.ts
src/features/r-theta-transfer/domain/validation.ts
tests/unit
tests/e2e
docs/RThetaTransfer/01_迁移基线.md
```

几何变更需要同时更新 Controller Export 默认值与 `.tscn` 中 Joint3、Joint4、EndEffector 的局部 position，避免编辑器场景和运行时脚本不一致。两端均完成 80 组网格、TCP 残差和 60/240 FPS 循环验证后，才能登记为已同步。

详细素材替换风险、操作路径和算法同步矩阵见 Web 工程：

```text
F:\GodotProject\prrr-arm-web\docs\RThetaTransfer\03_视觉素材替换风险与操作指南.md
```
