# 命名空间、继承与依赖

## 1. 命名空间结论

[代码事实] 本次核心 C# 文件均未声明显式 `namespace`，类型处于 C# 全局命名空间。目录 `Scripts/Demos/Transfer/Mask` 与 `Scripts/Demos/Transfer/Procedural` 是文件组织方式，不是命名空间。

[工程推断] 全局命名空间降低了 Godot 场景脚本类名的引用复杂度，但增加了仓库扩大后类型重名的风险。此处是结构事实，不把个人偏好写成缺陷结论。

常见 using：

| using | 主要用途 |
|---|---|
| `Godot` | Node/Node2D/Control/Resource、Vector2、Mathf、Signal、场景和绘制 API |
| `System` | 数学、字符串、异常和基础类型 |
| `System.Collections.Generic` | 路线、工位、路径段和采样集合 |
| `System.Linq` | 诊断与验证中的筛选、排序和聚合 |
| `System.IO` / `System.Text` / `System.Text.Json` | Trace、CSV、Markdown 和 JSON 报告 |

每个文件的 using 使用证据见对应 [`files/*.md`](files/)。

## 2. Godot 继承关系

```text
GodotObject
  ├─ Node
  │   ├─ Node2D
  │   │   ├─ TransferMaskDemoController
  │   │   ├─ TransferStationNode
  │   │   ├─ TransferPathEdge (Path2D)
  │   │   └─ ProceduralTransferController
  │   └─ 诊断/Headless Node
  ├─ CanvasItem
  │   └─ Control
  │       ├─ TransferProgressPanel
  │       └─ StationProgressItem
  ├─ Resource
  │   ├─ TransferRouteDefinition
  │   ├─ TransferRouteStep
  │   └─ TransferActionZeroProfile
  └─ RefCounted
      └─ TransferPolarMotionPath

Plain C# objects
  ├─ TransferStationMotionPath
  ├─ TransferArm2FoldedHomeMotion
  └─ TransferJointSpaceRadialPath
```

[代码事实] 精确关系见 [class_inheritance.mmd](diagrams/class_inheritance.mmd)。`TransferPathEdge` 的直接基类是 `Path2D`，`Path2D` 再继承 `Node2D`。

## 3. `partial`、`[GlobalClass]` 与 `[Export]`

- [代码事实] Godot C# 节点脚本通常声明 `partial`，以便 Godot Source Generator 生成绑定代码；它不表示本项目一定还有另一个手写 partial 文件。
- [代码事实] `[GlobalClass]` 让自定义 Resource/Node 类型可在 Godot Editor 中按类名创建或识别。
- [代码事实] `[Export]` 让字段/属性参与场景或 Resource 序列化，并显示在 Inspector。
- [场景事实] `[Export]` 不保证值有效；`TransferMaskDemoController._Ready()` 仍调用节点与配置校验。
- [代码事实] `[Flags]` 用在 `TransferArmCapability`，允许同一工位用位标志表示 Arm1、Arm2 或二者可达。

## 4. 组合关系

[代码事实] 系统主要通过组合协作：

- `TransferMaskDemoController` 持有两套 RobotRig、工位字典、边集合、路线 Resource、当前路径/计划和 UI 事件。
- `TransferStationNode` 持有工位视觉、放片方向、Arm1 基座锚点和局部路径 Marker。
- `TransferRouteDefinition` 组合 `TransferRouteStep` 数组。
- `TransferStationMotionPath` 组合路径段、段长、弧长查找表和关节端点姿态。
- `TransferArm2FoldedHomeMotion` 组合两个关节空间 FoldThrough 路径、Rear 拓扑 Joint2 旋转及统一时间轴。
- `TransferJointSpaceRadialPath` 组合未包角的 `1:-2:1` 关节参数、TCP 弧长表和腕点拓扑统计。
- `TransferProgressPanel` 组合多个 `StationProgressItem`，消费控制器快照。

[工程推断] 这些是“has-a”关系，不应画成继承；例如控制器使用规划器，并不继承规划器。

## 5. 关键文件依赖

| 调用方 | 依赖 | 关系 | 用途 |
|---|---|---|---|
| `TransferMaskDemoController` | `TransferStationMotionPlanner` | 静态调用 | 构建 Arm1 工位局部路径 |
| `TransferMaskDemoController` | `TransferPolarMotionPath` | 创建/采样 | 构建 Arm2 源/目标工位 Front 径向路径；关闭 Planned FoldThrough 时也负责 Rotation |
| `TransferMaskDemoController` | `TransferArm2FoldedHomeMotion` | 创建/采样 | 默认 Arm2 HomeTransfer 的 Front→Rear、Rear 旋转、Rear→Front 复合运动 |
| `TransferStationMotionPlanner` / `TransferArm2FoldedHomeMotion` | `TransferJointSpaceRadialPlanner` | 静态调用 | 复用同一关节空间径向规划和奇异区穿越逻辑 |
| `TransferMaskDemoController` | `TransferArm1ActionZeroPlan` | 创建/采样 | Arm1 跨工位动作零位切换 |
| `TransferMaskDemoController` | `PlanarArmKinematics` | 静态调用 | FK、IK、角度连续化和工具偏置 |
| 两个主控制器 | `ArcLengthMotionProfile` | 创建/采样 | 时间到累计路径距离 |
| Mask 控制器/约束 | `TransferActionZeroProfile` | Resource/求解 | 共用 Action Zero 几何事实源 |
| Mask 控制器 | `TransferWristTopologyGuard` | 静态调用 | Arm2 腕点前后侧和奇异区保护 |
| `TransferProgressPanel` | `TransferProgressSnapshot` | 参数消费 | 只读呈现状态机结果 |

完整图见 [file_dependency.mmd](diagrams/file_dependency.mmd)。

## 6. 场景绑定依赖

[场景事实] `transfer_mask_demo.tscn:L80-L108` 将控制器 Export 属性绑定到：

- Arm1/Arm2 的 Base、Joint2、Joint3、Joint4、EndEffector
- Arm1 DockA/DockB 与 Park/ActionZero Marker
- Arm2 ActionZero Marker
- `Stations`、`TransferPaths`、`Arm2AllowedMotionArea`、`Wafer`
- 两个 `TransferRouteDefinition` Resource

[代码事实] 任一必需节点缺失会由 `ValidateRequiredNodes()` 或 `ValidateConfiguration()` 阻止路线运行，而不是等到中途空引用。

## 7. 依赖层次

```text
场景与 Resource
  -> 控制器与状态机
  -> 路由/工位/路径规划
  -> 运动学/拓扑/时间参数化
  -> Godot Node Transform
  -> 视觉与诊断
```

[工程推断] 该层次可用于定位问题：Marker 偏移属于场景输入，肘部分支跳变属于 IK/连续性，阶段卡顿属于时间参数化或状态机边界，UI 错位属于快照消费和场景布局。
