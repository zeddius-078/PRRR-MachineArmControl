# 直接外部依赖

## 1. `PlanarArmKinematics.cs`

位置：`Scripts/Core/Kinematics/PlanarArmKinematics.cs`

### 与本系统相关的公开接口

| 接口 | 输入 | 输出 | 副作用 | 调用位置 |
|---|---|---|---|---|
| `Forward()` | 几何、关节姿态、基座 | TCP 全局位置 | 无 | 路径验证、残差、晶圆位置 |
| `WristPosition()` | 几何、关节姿态、基座 | 腕点全局位置 | 无 | Action Zero 与拓扑复核 |
| `Solve()` | TCP、基座、工具角、参考姿态、分支、限位 | `PlanarIkResult` | 无 | 两个控制器、Action Zero Resolver |
| `ValidateSceneGeometry()` | 配置长度与场景局部节点位置 | 几何误差 | 无 | 场景装配校验 |
| `Rotate()` | 向量、角度 | 旋转后向量 | 无 | 工具偏置与局部/全局转换 |
| `WrapAngle()` / `UnwrapNear()` | 角度、参考角 | 标准/连续角 | 无 | 关节连续性 |
| `PhysicalBendSign()` | Joint3 数学弯折角 | ±1 | 无 | 肘部分支保护 |

[代码事实] `Solve()` 会生成等价多圈候选并按参考姿态评分；调用者仍须决定是否允许 Projected 结果。

详细导读：[external__PlanarArmKinematics.cs.md](files/external__PlanarArmKinematics.cs.md)。

## 2. `ArcLengthMotionProfile.cs`

位置：`Scripts/Core/Motion/ArcLengthMotionProfile.cs`

| 接口 | 输入 | 输出 | 副作用 |
|---|---|---|---|
| `TryCreate()` | 路径长度、巡航速度、坡道时间 | Profile 或错误 | 无 |
| `DistanceAtElapsed()` | 已过时间 | 累计距离 | 无 |
| `NormalizedDistanceAtElapsed()` | 已过时间 | 0-1 距离进度 | 无 |

[代码事实] 路径较短、无法达到巡航速度时，Profile 自动使用对称三角形速度形态；较长时使用加速-巡航-减速。

详细导读：[external__ArcLengthMotionProfile.cs.md](files/external__ArcLengthMotionProfile.cs.md)。

## 3. `TransferActionZeroProfile.cs`

位置：`Scripts/Demos/Transfer/ActionZero/TransferActionZeroProfile.cs`

| 类型/接口 | 作用 |
|---|---|
| `TransferActionZeroProfile` | Godot Resource，保存共享几何和拓扑参数 |
| `TransferActionZeroProfileValue` | 从 Resource 取得的不可变值快照 |
| `TransferActionZeroProfileFingerprint` | 检测运行期间配置变化 |
| `TransferActionZeroCompatibilityOverride` | 明确启用的兼容覆盖，不静默改 Profile |
| `TransferActionZeroResolver.TryResolve()` | 由 TargetBend/WristSide 求局部 TCP、腕点和关节姿态 |
| `TransferActionZeroSolution` | 求解后的完整局部几何与关节结果 |

[代码事实] Resolver 最终以 FK 复核腕点和 TCP，并要求目标弯折角与精确 IK 一致。

详细导读：[external__TransferActionZeroProfile.cs.md](files/external__TransferActionZeroProfile.cs.md)。

## 4. `TransferWristTopologyGuard.cs`

位置：`Scripts/Demos/Transfer/ActionZero/TransferWristTopologyGuard.cs`

| 接口 | 作用 |
|---|---|
| `TryEvaluate()` | 由 TCP、工具方向和完整 ToolOffset 求真实腕点并分类拓扑 |
| `TryRequireSide()` | 要求拓扑保持 Front 或 Rear，拒绝 Lateral/Singular/反侧 |

[代码事实] 该类型不拥有节点、不推进动画、不选择另一 IK 分支，也不写关节。

详细导读：[external__TransferWristTopologyGuard.cs.md](files/external__TransferWristTopologyGuard.cs.md)。

## 5. `TransferJointSpaceRadialPath.cs`

位置：`Scripts/Demos/Transfer/Shared/TransferJointSpaceRadialPath.cs`

| 类型/接口 | 作用 |
|---|---|
| `TransferJointSpaceRadialSettings` | 保存等长连杆、对齐、位置、最大关节行程、采样和奇异区阈值 |
| `TransferJointSpaceRadialPath` | 以未包角的 `1:-2:1` 关节耦合生成径向路径，并建立 TCP 弧长表 |
| `SampleByParameter()` | 按关节参数采样 J2/J3/J4、腕点、TCP 和拓扑 |
| `SampleByNormalizedDistance()` | 通过弧长表反查参数，按 TCP 距离均匀采样 |
| `TransferJointSpaceRadialPlanner` | 为目标 TCP 半径或 Front/Rear 拓扑穿越搜索合法终点 |

[代码事实] 该文件不运行 IK、不拥有 Godot 节点、不推进状态机，也不写关节；腕点和 TCP 均由正运动学导出。

[数学解释] 路径保持 `Δθ1:Δθ2:Δθ3 = 1:-2:1`，因此工具总角不变；当端点位于腕点轴两侧时，可显式记录一次 Front/Rear 拓扑穿越。

详细导读：[external__TransferJointSpaceRadialPath.cs.md](files/external__TransferJointSpaceRadialPath.cs.md)。

## 6. 为什么只追踪到这一层

[工程推断] 上述 5 个文件已经提供当前调用链所需的数学输入、输出和失败语义；继续展开 Godot/.NET 库实现不会增加对 Mask 搬运业务的关键理解。
