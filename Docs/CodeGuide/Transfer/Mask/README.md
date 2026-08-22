# Transfer Mask / Procedural 代码导读

> **快照状态（2026-08-22）**：本目录仍绑定 2026-07-30、commit `c018426` 附近的源码。当前 HEAD/工作区已新增 Mask Adaptive、Station Layer、Showcase 等实现，控制器行数和方法位置已变化；已抽查发现多处行号超出当前源码长度。重新生成前，本目录只作为历史源码快照，不作为当前行号证据。当前事实先查阅 [文档现状审计与迁移基线](../../../文档现状审计与迁移基线.md)。

> Git HEAD：`c018426147a37a41c68347e378edeff76e2b37d2`  
> Git 分支：`codex/action-zero-profile-topology`  
> 审计日期：2026-07-30  
> 行号口径：审计结束时的最终工作区实际内容，包含并行出现但尚未提交的 FoldThrough 相关改动。

## 1. 项目作用

[代码事实] 本导读覆盖两套相互关联、用途不同的 Godot 4 C# 搬运实现：

- `Scripts/Demos/Transfer/Mask`：面向完整 Mask 搬运设备布局的双机械臂、多工位、可配置路线演示。
- `Scripts/Demos/Transfer/Procedural`：面向单臂单叉路径规划的参数化演示及其规划器验证工具。

[工程推断] `ProceduralTransferController` 更适合学习“单个工位路径如何生成”；`TransferMaskDemoController` 更适合学习“路径、路线、双机械臂、晶圆归属和 UI 如何组成完整系统”。

## 2. 推荐阅读顺序

1. [审计范围](00_Audit_Scope.md)：先确认哪些文件属于事实来源。
2. [文件与类型索引](01_File_Type_Index.md)：找到类、枚举和文件。
3. [运行流程](03_Runtime_Flow.md)：理解场景从加载到完成一次搬运的调用顺序。
4. [状态机与数据流](04_State_Machine_and_Data_Flow.md)：理解阶段切换和晶圆归属。
5. [运动学与数学概念](05_Robotics_and_Math_Concepts.md)：把 PRRR、TCP、腕点、IK、弧长与代码对应起来。
6. [主控制器导读](files/TransferMaskDemoController.cs.md)：进入完整 Mask Demo。
7. [Arm1 工位路径导读](files/TransferStationMotionPath.cs.md)、[Arm2 极坐标路径导读](files/TransferPolarMotionPath.cs.md)与[Arm2 FoldThrough 导读](files/TransferArm2FoldedHomeMotion.cs.md)。
8. [程序化单叉控制器导读](files/ProceduralTransferController.cs.md)：对照五次 Bézier 和统一弧长推进。
9. [类与方法索引](06_Class_Method_Index.md)：按方法名回查全部 public/private 方法。
10. [Figma 可视化导读](12_Figma_Visualization_Index.md)：用于架构、状态机、数学模型和验证边界的评审。

## 3. 文件地图

| 层 | 主要文件 | 责任边界 |
|---|---|---|
| 场景编排 | `TransferMaskDemoController.cs` | 发现节点、校验配置、推进路线和状态机、写关节、刷新晶圆与 UI |
| Arm1 局部规划 | `TransferStationMotionPath.cs`、`TransferBaseAxis.cs`、`TransferArm1ActionZeroPlan.cs` | 移动基座、工位 Radial/Transition/Inline 路径、受约束 Action Zero 切换；径向段复用共享关节空间规划器 |
| Arm2 局部规划 | `TransferPolarMotionPath.cs`、`TransferArm2FoldedHomeMotion.cs`、`TransferArm2ActionZeroCalibration.cs` | 工位 Front 径向段、Front→Rear FoldThrough、Rear 区 J2 旋转、Rear→Front 展开和 Action Zero 标定 |
| 共同约束 | `TransferActionZeroConstraint.cs`、`TransferWristTopologyGuard.cs` | 腕点侧别、弯折角、奇异区和正运动学残差 |
| 路由数据 | `TransferMaskContracts.cs`、`TransferRouteDefinition.cs`、`TransferRouteStep.cs`、`TransferPathEdge.cs` | 工位、机械臂、路线步骤、阶段和连线规则 |
| 场景工位 | `TransferStationNode.cs` | 将场景 Marker 与工位语义暴露给规划器 |
| 状态呈现 | `TransferProgressPanel.cs`、`StationProgressItem.cs` | 将进度快照绘制为路线和工位状态 |
| 程序化单叉 | `ProceduralTransferController.cs` | 参数化工位、优化路径、连续 IK 与单次往返状态机 |
| 验证诊断 | `*Smoke*`、`*Validation*`、`*Probe*`、`*Trace*`、`*Capture*` | 场景冒烟、数值扫描、运动轨迹和视觉证据 |

完整清单见 [01_File_Type_Index.md](01_File_Type_Index.md)，逐文件文档见 [`files/`](files/)。

## 4. 系统架构

```text
.tscn / .tres
  -> Export 节点与配置
  -> TransferMaskDemoController
  -> Route + Station + Edge
  -> Arm1 StationMotion / Arm2 PolarMotion + FoldThrough
  -> TransferJointSpaceRadialPath
  -> PlanarArmKinematics
  -> Joint2 / Joint3 / Joint4
  -> Wafer + TransferProgressSnapshot
  -> Scene Visual + UI
```

[代码事实] 主控制器拥有运行状态，但具体几何对象由规划器构建；UI 只消费 `TransferProgressSnapshot`，不推进状态机。依赖图见 [file_dependency.mmd](diagrams/file_dependency.mmd)。

## 5. Arm1 与 Arm2 的区别

| 对比项 | Arm1 | Arm2 |
|---|---|---|
| 基座 | P 关节沿 DockA-DockB 标定轴移动 | 固定基座 |
| 工位局部路径 | `Radial -> Transition -> Inline`，对心工位可简化；径向段由共享关节空间规划器生成 | 源/目标工位仍采用 Front 拓扑径向路径 |
| 跨工位动作 | `TransferArm1ActionZeroPlan` 约束 Joint3/Joint4，联动基座与 Joint2 | 默认 `Front -> FoldThrough -> Rear J2-only rotation -> FoldThrough -> Front`；可关闭后回到极坐标 Rotation |
| Action Zero | 由共享 Profile、场景 Marker 和计划共同校验 | 由共享 Profile 与 Arm2 Marker 校验 |
| 主要保护 | 基座轴、Marker、IK 分支、残差、关节相邻步长 | 可运动多边形、腕点侧别、弯折符号、奇异区、IK 残差 |

## 6. 一次传输流程

```text
StartNextTransfer
  -> 源工位 ExtendToPick
  -> PickDwell：晶圆归属 Station -> Arm
  -> RetractFromPick
  -> HomeTransfer
  -> ExtendToPlace
  -> PlaceDwell：晶圆归属 Arm -> Station
  -> RetractFromPlace
  -> CompleteTransfer
  -> 可选 ReturnToGlobalDefault
```

[代码事实] 缩回使用已构建路径的反向采样，而不是重新规划另一条路径。错误发生时，控制器停止推进并把诊断写入快照；详情见 [03_Runtime_Flow.md](03_Runtime_Flow.md)。

## 7. 关键数学概念

- PRRR：一个移动基座 P 关节加三个平面旋转 R 关节。
- TCP：路径规划和工位对准使用的工具中心点。
- 腕点：`TCP - R(toolAngle) * ToolLocalOffset`，先去掉工具偏置再解二连杆 IK。
- BendSign / WristSide：分别描述肘部折叠分支与腕点位于工具前后侧的拓扑。
- Radial / Transition / Inline：径向伸缩、路径/姿态过渡、工位轴向直进直出。
- 弧长参数化：把时间先映射为累计路径距离，再反查曲线参数，减少分段速度不均。
- FoldThrough：在关节空间中规划 Front/Rear 腕点拓扑的受控穿越；Rear 区跨工位段只改变 Joint2。
- Wrap / Unwrap：在等价角中选择与上一帧接近的表达，避免无意义整圈旋转。

公式、单位、适用条件与代码位置见 [05_Robotics_and_Math_Concepts.md](05_Robotics_and_Math_Concepts.md)。

## 8. 文档索引

- [审计范围](00_Audit_Scope.md)
- [文件与类型索引](01_File_Type_Index.md)
- [命名空间、继承与依赖](02_Namespace_Inheritance_Dependency.md)
- [运行流程](03_Runtime_Flow.md)
- [状态机与数据流](04_State_Machine_and_Data_Flow.md)
- [运动学与数学概念](05_Robotics_and_Math_Concepts.md)
- [类与方法索引](06_Class_Method_Index.md)
- [术语表](07_Glossary.md)
- [未解析问题](08_Unresolved_Questions.md)
- [场景与 Resource 绑定](09_Scene_Resource_Bindings.md)
- [覆盖矩阵](10_Coverage_Matrix.md)
- [直接外部依赖](11_External_Direct_Dependencies.md)
- [Figma 可视化导读](12_Figma_Visualization_Index.md)
- [编译与测试结果](13_Verification_Results.md)

## 9. Git 基线

[代码事实] 审计开始时：

- 分支：`codex/action-zero-profile-topology`
- Commit：`c018426147a37a41c68347e378edeff76e2b37d2`
- 工作区已有或并行出现未提交的源码、场景、文档和测试改动。
- 本任务没有修改任何源码、场景、Resource、测试或项目设置；只读审计以最终工作区重新扫描。

## 10. 已知边界

- [代码事实] Headless smoke 验证场景入口和断言覆盖的运行链，不等同于视觉验收。
- [工程推断] 像素坐标和动画速度用于演示，不能直接当作真实设备毫米、伺服速度或安全等级。
- [代码事实] 大多数 C# 类型位于全局命名空间；文档不会依据目录补造命名空间。
- [待确认] 场景美术尺寸和真实设备几何标定之间没有在本范围内建立单位换算。
- [代码事实] 文档行号绑定当前基线；源码变化后应重新生成索引和逐段说明。
