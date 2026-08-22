# TransferArm2FoldedHomeMotion.cs

> Git HEAD：`c018426147a37a41c68347e378edeff76e2b37d2`；行号与内容基于审计结束时的最终工作区；源文件：`Scripts/Demos/Transfer/Mask/TransferArm2FoldedHomeMotion.cs`。

## 1. 一句话作用

[代码事实] 把 Arm2 的 Front-to-Rear 折叠、Rear 区域 Joint2 旋转和 Rear-to-Front 展开组织为可采样的复合 HomeTransfer 路径。

## 2. 文件在项目中的位置

- [代码事实] 路径：`Scripts/Demos/Transfer/Mask/TransferArm2FoldedHomeMotion.cs`。
- [代码事实] 物理行数：438；语法树行数：439。末尾空行可能使两者相差 1。
- [代码事实] 审计层级：核心范围。
- [工程推断] 分层定位：场景数据与共享契约层。

## 3. 该文件解决什么问题

[代码事实] 把 Arm2 的 Front-to-Rear 折叠、Rear 区域 Joint2 旋转和 Rear-to-Front 展开组织为可采样的复合 HomeTransfer 路径。
[工程推断] 它把共享含义从主控制器中分离出来，减少路由、UI 与规划代码对同一概念的重复定义。

## 4. using 与命名空间

- [代码事实] 显式命名空间：`(global)`。
- [代码事实] 文件没有 `namespace` 声明，因此类型位于 C# 全局命名空间；不能依据目录名虚构命名空间。

| 行 | using | 用途 | 静态检查 |
|---:|---|---|---|
| 1 | `using Godot;` | [代码事实] 使用 Godot 节点、Resource、Vector2、Mathf、Signal 和场景 API。 | 语法文本中检测到相关标识符 |
| 2 | `using System;` | [代码事实] 使用 .NET 基础类型、数学、字符串或异常 API。 | 语法文本中检测到相关标识符 |

## 5. 定义的类型

| 类型 | 种类 | 修饰符 | 基类/接口 | 行号 | 主要职责 |
|---|---|---|---|---:|---|
| `TransferArm2FoldedHomeSegment` | enum | `public` | 无显式基类/接口 | 4-9 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `TransferArm2FoldedHomeSample` | struct | `public, readonly` | 无显式基类/接口 | 11-41 | [代码事实] 一次计算或运行时刻的结构化数据快照。 |
| `TransferArm2FoldedHomeMotion` | class | `public, sealed` | 无显式基类/接口 | 48-438 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |

### `TransferArm2FoldedHomeSegment`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `TransferArm2FoldedHomeSegment` |
| 所在文件 | `Scripts/Demos/Transfer/Mask/TransferArm2FoldedHomeMotion.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | 无显式声明 |
| partial | 否 |
| Godot 节点类型 | 不是 Godot 节点类型 |
| 生命周期 | 无 Godot 生命周期覆写，按构造/调用者控制 |
| 主要职责 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| 创建方式 | [代码事实] 由构造函数、静态工厂或包含类型创建 |
| 保存运行状态 | [代码事实] 没有字段/属性状态 |
| 数学计算 | [代码事实] 不是主要数学计算类型 |
| 直接写关节 | [代码事实] 否；输出数据或验证结果交给控制器 |
| 可独立测试性 | [工程推断] 纯数据/纯函数比例较高，可用单元测试直接构造 |

#### 枚举成员

[代码事实] `TransferArm2FoldedHomeSegment` 表示 机械臂身份、可达能力或运动模式。

| 成员 | 显式值 | 含义 | 进入/离开或使用条件 |
|---|---:|---|---|
| `SourceFoldThrough` | 按声明顺序 | [代码事实] `TransferArm2FoldedHomeSegment` 中名为 `SourceFoldThrough` 的离散值；具体转换由读取该枚举的分支决定。 | [代码事实] 见 `TransferArm2FoldedHomeMotion.cs:L312`；进入/离开条件由这些分支决定。 |
| `Rotation` | 按声明顺序 | [代码事实] `TransferArm2FoldedHomeSegment` 中名为 `Rotation` 的离散值；具体转换由读取该枚举的分支决定。 | [代码事实] 见 `TransferArm2FoldedHomeMotion.cs:L330, TransferMaskDemoController.cs:L1192`；进入/离开条件由这些分支决定。 |
| `TargetFoldThrough` | 按声明顺序 | [代码事实] `TransferArm2FoldedHomeSegment` 中名为 `TargetFoldThrough` 的离散值；具体转换由读取该枚举的分支决定。 | [代码事实] 见 `TransferArm2FoldedHomeMotion.cs:L340`；进入/离开条件由这些分支决定。 |

### `TransferArm2FoldedHomeSample`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `TransferArm2FoldedHomeSample` |
| 所在文件 | `Scripts/Demos/Transfer/Mask/TransferArm2FoldedHomeMotion.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | 无显式声明 |
| partial | 否 |
| Godot 节点类型 | 不是 Godot 节点类型 |
| 生命周期 | 无 Godot 生命周期覆写，按构造/调用者控制 |
| 主要职责 | [代码事实] 一次计算或运行时刻的结构化数据快照。 |
| 创建方式 | [代码事实] 由构造函数、静态工厂或包含类型创建 |
| 保存运行状态 | [代码事实] 声明 8 个字段或属性；具体读写见成员表 |
| 数学计算 | [代码事实] 不是主要数学计算类型 |
| 直接写关节 | [代码事实] 否；输出数据或验证结果交给控制器 |
| 可独立测试性 | [工程推断] 纯数据/纯函数比例较高，可用单元测试直接构造 |

### `TransferArm2FoldedHomeMotion`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `TransferArm2FoldedHomeMotion` |
| 所在文件 | `Scripts/Demos/Transfer/Mask/TransferArm2FoldedHomeMotion.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | 无显式声明 |
| partial | 否 |
| Godot 节点类型 | 不是 Godot 节点类型 |
| 生命周期 | 无 Godot 生命周期覆写，按构造/调用者控制 |
| 主要职责 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| 创建方式 | [代码事实] 由构造函数、静态工厂或包含类型创建 |
| 保存运行状态 | [代码事实] 声明 14 个字段或属性；具体读写见成员表 |
| 数学计算 | [代码事实] 是，包含几何、插值、运动学或约束计算 |
| 直接写关节 | [代码事实] 否；输出数据或验证结果交给控制器 |
| 可独立测试性 | [工程推断] 纯数据/纯函数比例较高，可用单元测试直接构造 |

## 6. 继承、组合和引用关系

- [代码事实] `TransferArm2FoldedHomeSegment` 没有显式基类或接口。
- [代码事实] `TransferArm2FoldedHomeSample` 没有显式基类或接口。
- [代码事实] `TransferArm2FoldedHomeMotion` 没有显式基类或接口。
- [代码事实] 字段/属性直接持有或暴露的项目类型包括：`ArcLengthMotionProfile`、`PlanarArmGeometry`、`TransferArm2FoldedHomeSegment`、`TransferJointSpaceRadialPath`、`TransferWristTopologyRegion`。
- [代码事实] 方法中显式创建：`PlanarJointPose`、`TransferArm2FoldedHomeMotion`、`TransferArm2FoldedHomeSample`。
- [工程推断] 此文件通过参数、返回值或字段与主控制器协作；组合关系与继承关系需要分开理解。

## 7. 字段、属性、事件与常量

| 名称 | 类型 | 种类/可见性 | 默认值 | 作用 | 谁读取 | 谁写入 | 生命周期 |
|---|---|---|---|---|---|---|---|
| `Segment` | `TransferArm2FoldedHomeSegment` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `Segment` 对应的配置、结构化结果或运行数据。 | `TransferArm2FoldedHomeSample.TransferArm2FoldedHomeSample@L22` | `TransferArm2FoldedHomeSample.TransferArm2FoldedHomeSample@L22` | 对象实例生命周期 |
| `SegmentProgress` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `SegmentProgress` 对应的配置、结构化结果或运行数据。 | `TransferArm2FoldedHomeSample.TransferArm2FoldedHomeSample@L22` | `TransferArm2FoldedHomeSample.TransferArm2FoldedHomeSample@L22` | 对象实例生命周期 |
| `Joints` | `PlanarJointPose` | `property` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `TransferArm2FoldedHomeSample.TransferArm2FoldedHomeSample@L22, TransferArm2FoldedHomeMotion.FromRadial@L380` | `TransferArm2FoldedHomeSample.TransferArm2FoldedHomeSample@L22` | 对象实例生命周期 |
| `WristGlobal` | `Vector2` | `property` / `public` | 未显式初始化 | [代码事实] 保存场景坐标或计算得到的位置。 | `TransferArm2FoldedHomeSample.TransferArm2FoldedHomeSample@L22, TransferArm2FoldedHomeMotion.FromRadial@L380` | `TransferArm2FoldedHomeSample.TransferArm2FoldedHomeSample@L22` | 对象实例生命周期 |
| `TcpGlobal` | `Vector2` | `property` / `public` | 未显式初始化 | [代码事实] 保存场景坐标或计算得到的位置。 | `TransferArm2FoldedHomeSample.TransferArm2FoldedHomeSample@L22, TransferArm2FoldedHomeMotion.FromRadial@L380` | `TransferArm2FoldedHomeSample.TransferArm2FoldedHomeSample@L22` | 对象实例生命周期 |
| `ToolDirection` | `Vector2` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `ToolDirection` 对应的配置、结构化结果或运行数据。 | `TransferArm2FoldedHomeSample.TransferArm2FoldedHomeSample@L22` | `TransferArm2FoldedHomeSample.TransferArm2FoldedHomeSample@L22` | 对象实例生命周期 |
| `SignedWristDistance` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `SignedWristDistance` 对应的配置、结构化结果或运行数据。 | `TransferArm2FoldedHomeSample.TransferArm2FoldedHomeSample@L22, TransferArm2FoldedHomeMotion.FromRadial@L380` | `TransferArm2FoldedHomeSample.TransferArm2FoldedHomeSample@L22` | 对象实例生命周期 |
| `Topology` | `TransferWristTopologyRegion` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `Topology` 对应的配置、结构化结果或运行数据。 | `TransferArm2FoldedHomeSample.TransferArm2FoldedHomeSample@L22, TransferArm2FoldedHomeMotion.FromRadial@L380` | `TransferArm2FoldedHomeSample.TransferArm2FoldedHomeSample@L22` | 对象实例生命周期 |
| `Geometry` | `PlanarArmGeometry` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `Geometry` 对应的配置、结构化结果或运行数据。 | `TransferArm2FoldedHomeMotion.TransferArm2FoldedHomeMotion@L68, TransferArm2FoldedHomeMotion.TryCreate@L120, TransferArm2FoldedHomeMotion.FromPose@L346` | `TransferArm2FoldedHomeMotion.TransferArm2FoldedHomeMotion@L68` | 对象实例生命周期 |
| `BaseGlobal` | `Vector2` | `property` / `public` | 未显式初始化 | [代码事实] 保存场景坐标或计算得到的位置。 | `TransferArm2FoldedHomeMotion.TransferArm2FoldedHomeMotion@L68, TransferArm2FoldedHomeMotion.FromPose@L346` | `TransferArm2FoldedHomeMotion.TransferArm2FoldedHomeMotion@L68` | 对象实例生命周期 |
| `SourceAngle` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `TransferArm2FoldedHomeMotion.TransferArm2FoldedHomeMotion@L68, TransferArm2FoldedHomeMotion.SampleAtElapsed@L304` | `TransferArm2FoldedHomeMotion.TransferArm2FoldedHomeMotion@L68` | 对象实例生命周期 |
| `TargetAngle` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `TransferArm2FoldedHomeMotion.TransferArm2FoldedHomeMotion@L68` | `TransferArm2FoldedHomeMotion.TransferArm2FoldedHomeMotion@L68` | 对象实例生命周期 |
| `RotationAngleDelta` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `TransferArm2FoldedHomeMotion.TransferArm2FoldedHomeMotion@L68, TransferArm2FoldedHomeMotion.SampleAtElapsed@L304` | `TransferArm2FoldedHomeMotion.TransferArm2FoldedHomeMotion@L68` | 对象实例生命周期 |
| `SourceFoldThrough` | `TransferJointSpaceRadialPath` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `SourceFoldThrough` 对应的配置、结构化结果或运行数据。 | `TransferArm2FoldedHomeMotion.TransferArm2FoldedHomeMotion@L68, TransferArm2FoldedHomeMotion.SampleAtElapsed@L304, TransferArm2FoldedHomeMotion.FromPose@L346` | `TransferArm2FoldedHomeMotion.TransferArm2FoldedHomeMotion@L68` | 对象实例生命周期 |
| `TargetFrontToRearPath` | `TransferJointSpaceRadialPath` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `TargetFrontToRearPath` 对应的配置、结构化结果或运行数据。 | `TransferArm2FoldedHomeMotion.TransferArm2FoldedHomeMotion@L68, TransferArm2FoldedHomeMotion.SampleAtElapsed@L304` | `TransferArm2FoldedHomeMotion.TransferArm2FoldedHomeMotion@L68` | 对象实例生命周期 |
| `SourceFoldProfile` | `ArcLengthMotionProfile` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `SourceFoldProfile` 对应的配置、结构化结果或运行数据。 | `TransferArm2FoldedHomeMotion.TransferArm2FoldedHomeMotion@L68, TransferArm2FoldedHomeMotion.SampleAtElapsed@L304` | `TransferArm2FoldedHomeMotion.TransferArm2FoldedHomeMotion@L68` | 对象实例生命周期 |
| `RotationProfile` | `ArcLengthMotionProfile` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `RotationProfile` 对应的配置、结构化结果或运行数据。 | `TransferArm2FoldedHomeMotion.TransferArm2FoldedHomeMotion@L68, TransferArm2FoldedHomeMotion.SampleAtElapsed@L304` | `TransferArm2FoldedHomeMotion.TransferArm2FoldedHomeMotion@L68` | 对象实例生命周期 |
| `TargetFoldProfile` | `ArcLengthMotionProfile` | `property` / `public` | 未显式初始化 | [代码事实] 保存 `TargetFoldProfile` 对应的配置、结构化结果或运行数据。 | `TransferArm2FoldedHomeMotion.TransferArm2FoldedHomeMotion@L68, TransferArm2FoldedHomeMotion.SampleAtElapsed@L304` | `TransferArm2FoldedHomeMotion.TransferArm2FoldedHomeMotion@L68` | 对象实例生命周期 |
| `Duration` | `float` | `property` / `public` | 未显式初始化 | [代码事实] 运动时间或速度配置，参与路径时间参数化。 | `TransferArm2FoldedHomeMotion.TransferArm2FoldedHomeMotion@L68, TransferArm2FoldedHomeMotion.SampleAtElapsed@L304` | `TransferArm2FoldedHomeMotion.TransferArm2FoldedHomeMotion@L68` | 对象实例生命周期 |
| `SourceRearJoints` | `PlanarJointPose` | `property` / `public` | `SourceFoldThrough.EndJoints` | [代码事实] 保存 `SourceRearJoints` 对应的配置、结构化结果或运行数据。 | `TransferArm2FoldedHomeMotion.SampleAtElapsed@L304` | [待确认] 静态扫描未定位 | 对象实例生命周期 |
| `TargetRearJoints` | `PlanarJointPose` | `property` / `public` | `TargetFrontToRearPath.EndJoints` | [代码事实] 保存 `TargetRearJoints` 对应的配置、结构化结果或运行数据。 | [待确认] 静态扫描未定位 | [待确认] 静态扫描未定位 | 对象实例生命周期 |
| `TargetFrontJoints` | `PlanarJointPose` | `property` / `public` | `TargetFrontToRearPath.StartJoints` | [代码事实] 保存 `TargetFrontJoints` 对应的配置、结构化结果或运行数据。 | [待确认] 静态扫描未定位 | [待确认] 静态扫描未定位 | 对象实例生命周期 |

## 8. 方法索引

| 方法 | 行号 | 访问/实例性 | 返回值 | 主要作用 |
|---|---:|---|---|---|
| `public TransferArm2FoldedHomeSample( TransferArm2FoldedHomeSegment segment, float segmentProgress, PlanarJointPose joints, Vector2 wristGlobal, Vector2 tcpGlobal, Vector2 toolDirection, float signedWristDistance, TransferWristTopologyRegion topology)` | 22-40 | `public` / instance | `(constructor)` | [代码事实] 实现 `TransferArm2FoldedHomeSample` 对应的局部计算、状态转换或辅助操作。 |
| `private TransferArm2FoldedHomeMotion( PlanarArmGeometry geometry, Vector2 baseGlobal, float sourceAngle, float targetAngle, float rotationAngleDelta, TransferJointSpaceRadialPath sourceFoldThrough, TransferJointSpaceRadialPath targetFrontToRearPath, ArcLengthMotionProfile sourceFoldProfile, ArcLengthMotionProfile rotationProfile, ArcLengthMotionProfile targetFoldProfile)` | 68-94 | `private` / instance | `(constructor)` | [代码事实] 实现 `TransferArm2FoldedHomeMotion` 对应的局部计算、状态转换或辅助操作。 |
| `public static bool TryCreate( TransferActionZeroSolution frontActionZero, Vector2 baseGlobal, float sourceAngle, float targetAngle, float jointSpeedRadiansPerSecond, float rampDuration, TransferJointSpaceRadialSettings foldSettings, out TransferArm2FoldedHomeMotion motion, out string error)` | 96-118 | `public` / static | `bool` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| `public static bool TryCreate( TransferActionZeroSolution frontActionZero, Vector2 baseGlobal, float sourceAngle, float targetAngle, float jointSpeedRadiansPerSecond, float rampDuration, TransferJointSpaceRadialSettings foldSettings, PlanarJointPose? sourceReferenceJoints, out TransferArm2FoldedHomeMotion motion, out string error)` | 120-302 | `public` / static | `bool` | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| `public TransferArm2FoldedHomeSample SampleAtElapsed(float elapsed)` | 304-344 | `public` / instance | `TransferArm2FoldedHomeSample` | [代码事实] 在给定进度或弧长位置读取路径/姿态样本。 |
| `private TransferArm2FoldedHomeSample FromPose( TransferArm2FoldedHomeSegment segment, float progress, PlanarJointPose joints, Vector2 direction)` | 346-378 | `private` / instance | `TransferArm2FoldedHomeSample` | [代码事实] 在坐标、角度或表示形式之间转换。 |
| `private static TransferArm2FoldedHomeSample FromRadial( TransferArm2FoldedHomeSegment segment, float progress, TransferJointSpaceRadialSample sample)` | 380-394 | `private` / static | `TransferArm2FoldedHomeSample` | [代码事实] 在坐标、角度或表示形式之间转换。 |
| `private static PlanarJointPose RotatePose( PlanarJointPose pose, float rotation)` | 396-404 | `private` / static | `PlanarJointPose` | [代码事实] 实现 `RotatePose` 对应的局部计算、状态转换或辅助操作。 |
| `private static PlanarJointPose UnwrapPoseNear( PlanarJointPose reference, PlanarJointPose pose)` | 406-420 | `private` / static | `PlanarJointPose` | [代码事实] 实现 `UnwrapPoseNear` 对应的局部计算、状态转换或辅助操作。 |
| `private static float MaximumJointDifference( PlanarJointPose a, PlanarJointPose b)` | 422-431 | `private` / static | `float` | [代码事实] 实现 `MaximumJointDifference` 对应的局部计算、状态转换或辅助操作。 |
| `private static bool IsFinite(Vector2 value)` | 433-437 | `private` / static | `bool` | [代码事实] 返回输入或当前状态是否满足指定谓词。 |

## 9. 逐段代码说明

以下逻辑块均基于当前工作区真实行号；单块不超过 12 个物理行。纯空行和单独花括号并入相邻说明。

### 文件级声明与成员

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1-3 | `using Godot; / using System;` | [代码事实] 引入本块所需命名空间。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 4-10 | `public enum TransferArm2FoldedHomeSegment / SourceFoldThrough, / …` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 11-12 | `public readonly struct TransferArm2FoldedHomeSample` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 13-13 | `public TransferArm2FoldedHomeSegment Segment { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 14-14 | `public float SegmentProgress { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 15-15 | `public PlanarJointPose Joints { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 16-16 | `public Vector2 WristGlobal { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 17-17 | `public Vector2 TcpGlobal { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 18-18 | `public Vector2 ToolDirection { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 19-19 | `public float SignedWristDistance { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 20-21 | `public TransferWristTopologyRegion Topology { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 48-49 | `public sealed class TransferArm2FoldedHomeMotion` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 50-50 | `public PlanarArmGeometry Geometry { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 51-51 | `public Vector2 BaseGlobal { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 52-52 | `public float SourceAngle { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 53-53 | `public float TargetAngle { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 54-54 | `public float RotationAngleDelta { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |
| 55-55 | `public TransferJointSpaceRadialPath SourceFoldThrough { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 56-56 | `public TransferJointSpaceRadialPath TargetFrontToRearPath { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 57-57 | `public ArcLengthMotionProfile SourceFoldProfile { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 58-58 | `public ArcLengthMotionProfile RotationProfile { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 59-59 | `public ArcLengthMotionProfile TargetFoldProfile { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 60-60 | `public float Duration { get; }` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 61-62 | `public PlanarJointPose SourceRearJoints => / SourceFoldThrough.EndJoints;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 63-64 | `public PlanarJointPose TargetRearJoints => / TargetFrontToRearPath.EndJoints;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 65-67 | `public PlanarJointPose TargetFrontJoints => / TargetFrontToRearPath.StartJoints;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public TransferArm2FoldedHomeSample( TransferArm2FoldedHomeSegment segment, float segmentProgress, PlanarJointPose joints, Vector2 wristGlobal, Vector2 tcpGlobal, Vector2 toolDirection, float signedWristDistance, TransferWristTopologyRegion topology)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TransferArm2FoldedHomeSample` |
| 行号 | `TransferArm2FoldedHomeMotion.cs:L22-L40` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `(constructor)` |
| 参数 | `TransferArm2FoldedHomeSegment segment`<br>`float segmentProgress`<br>`PlanarJointPose joints`<br>`Vector2 wristGlobal`<br>`Vector2 tcpGlobal`<br>`Vector2 toolDirection`<br>`float signedWristDistance`<br>`TransferWristTopologyRegion topology` |
| 主要作用 | [代码事实] 实现 `TransferArm2FoldedHomeSample` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `Segment, SegmentProgress, Joints, WristGlobal, TcpGlobal, ToolDirection, SignedWristDistance, Topology` |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 22-33 | `public TransferArm2FoldedHomeSample( / TransferArm2FoldedHomeSegment segment, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 34-40 | `Joints = joints; / WristGlobal = wristGlobal; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `private TransferArm2FoldedHomeMotion( PlanarArmGeometry geometry, Vector2 baseGlobal, float sourceAngle, float targetAngle, float rotationAngleDelta, TransferJointSpaceRadialPath sourceFoldThrough, TransferJointSpaceRadialPath targetFrontToRearPath, ArcLengthMotionProfile sourceFoldProfile, ArcLengthMotionProfile rotationProfile, ArcLengthMotionProfile targetFoldProfile)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TransferArm2FoldedHomeMotion` |
| 行号 | `TransferArm2FoldedHomeMotion.cs:L68-L94` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `(constructor)` |
| 参数 | `PlanarArmGeometry geometry`<br>`Vector2 baseGlobal`<br>`float sourceAngle`<br>`float targetAngle`<br>`float rotationAngleDelta`<br>`TransferJointSpaceRadialPath sourceFoldThrough`<br>`TransferJointSpaceRadialPath targetFrontToRearPath`<br>`ArcLengthMotionProfile sourceFoldProfile`<br>`ArcLengthMotionProfile rotationProfile`<br>`ArcLengthMotionProfile targetFoldProfile` |
| 主要作用 | [代码事实] 实现 `TransferArm2FoldedHomeMotion` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `Geometry, BaseGlobal, SourceAngle, TargetAngle, RotationAngleDelta, SourceFoldThrough, TargetFrontToRearPath, SourceFoldProfile, RotationProfile, TargetFoldProfile, Duration` |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 68-79 | `private TransferArm2FoldedHomeMotion( / PlanarArmGeometry geometry, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |
| 80-91 | `Geometry = geometry; / BaseGlobal = baseGlobal; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |
| 92-94 | `rotationProfile.Duration + / targetFoldProfile.Duration;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public static bool TryCreate( TransferActionZeroSolution frontActionZero, Vector2 baseGlobal, float sourceAngle, float targetAngle, float jointSpeedRadiansPerSecond, float rampDuration, TransferJointSpaceRadialSettings foldSettings, out TransferArm2FoldedHomeMotion motion, out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TryCreate` |
| 行号 | `TransferArm2FoldedHomeMotion.cs:L96-L118` |
| 访问级别 | `public` |
| static / instance | `static` |
| 返回值 | `bool` |
| 参数 | `TransferActionZeroSolution frontActionZero`<br>`Vector2 baseGlobal`<br>`float sourceAngle`<br>`float targetAngle`<br>`float jointSpeedRadiansPerSecond`<br>`float rampDuration`<br>`TransferJointSpaceRadialSettings foldSettings`<br>`out TransferArm2FoldedHomeMotion motion`<br>`out string error` |
| 主要作用 | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `TryCreate` |
| 被谁调用 | [代码事实] `TransferArm2FoldedHomeMotion.TryCreate@L96, TransferArm2FoldedHomeMotion.TryCreate@L120, TransferMaskDemoController.ValidateConfiguration@L675, TransferMaskDemoController.TryCreateArm2PolarMotion@L1046, TransferMaskDemoController.TryCreateArm2FoldedHomeMotion@L1092, TransferMaskDemoController.TryPrepareArm1TransferMotion@L1967, TransferMaskDemoController.TryCreateArm1StationMotionProfile@L2378, ProceduralTransferController.BuildPath@L960` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 处理工位局部路径之间的标准折叠/切换姿态。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 96-107 | `public static bool TryCreate( / TransferActionZeroSolution frontActionZero, / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 108-118 | `frontActionZero, / baseGlobal, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `public static bool TryCreate( TransferActionZeroSolution frontActionZero, Vector2 baseGlobal, float sourceAngle, float targetAngle, float jointSpeedRadiansPerSecond, float rampDuration, TransferJointSpaceRadialSettings foldSettings, PlanarJointPose? sourceReferenceJoints, out TransferArm2FoldedHomeMotion motion, out string error)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TryCreate` |
| 行号 | `TransferArm2FoldedHomeMotion.cs:L120-L302` |
| 访问级别 | `public` |
| static / instance | `static` |
| 返回值 | `bool` |
| 参数 | `TransferActionZeroSolution frontActionZero`<br>`Vector2 baseGlobal`<br>`float sourceAngle`<br>`float targetAngle`<br>`float jointSpeedRadiansPerSecond`<br>`float rampDuration`<br>`TransferJointSpaceRadialSettings foldSettings`<br>`PlanarJointPose? sourceReferenceJoints`<br>`out TransferArm2FoldedHomeMotion motion`<br>`out string error` |
| 主要作用 | [代码事实] 执行可能失败的查询、转换或计算，通过返回值和 out 参数报告结果。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。 |
| 修改的状态 | [代码事实] `motion, error` |
| 调用的方法 | [代码事实] `IsFinite, float.IsFinite, frontActionZero.LocalToolDirection.Angle, RotatePose, UnwrapPoseNear, Vector2.FromAngle, TransferJointSpaceRadialPlanner                 .TryCreateForTargetSignedWristDistance, Mathf.Wrap, Mathf.Abs, PlanarArmKinematics.UnwrapNear, MaximumJointDifference, Mathf.Max, ArcLengthMotionProfile.TryCreate` |
| 被谁调用 | [代码事实] `TransferArm2FoldedHomeMotion.TryCreate@L96, TransferArm2FoldedHomeMotion.TryCreate@L120, TransferMaskDemoController.ValidateConfiguration@L675, TransferMaskDemoController.TryCreateArm2PolarMotion@L1046, TransferMaskDemoController.TryCreateArm2FoldedHomeMotion@L1092, TransferMaskDemoController.TryPrepareArm1TransferMotion@L1967, TransferMaskDemoController.TryCreateArm1StationMotionProfile@L2378, ProceduralTransferController.BuildPath@L960` |
| 失败处理 | [代码事实] 通过 `out error` 返回失败原因；[代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 120-131 | `public static bool TryCreate( / TransferActionZeroSolution frontActionZero, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 132-143 | `motion = null; / if (!frontActionZero.Geometry.IsValid \|\| / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |
| 144-148 | `error = / "[PlannedFoldThroughViolation] Arm2 folded home input is invalid " + / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 150-161 | `float localToolAngle = / frontActionZero.LocalToolDirection.Angle(); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 同一姿态可相差整周角度；连续化避免视觉上无意义的整圈旋转。 |
| 162-173 | `sourceFront.Theta2 < 0f / ? TransferJointSpaceRadialTravelDirection.Positive / …` | [代码事实] 检查条件并选择失败或分支路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 174-182 | `foldSettings, / out TransferJointSpaceRadialPath sourceFold, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 184-195 | `float rotationDelta = Mathf.Wrap( / targetAngle - sourceAngle, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 196-207 | `PlanarJointPose expectedTargetFront = new( / sourceFront.Theta1 + rotationDelta, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 同一姿态可相差整周角度；连续化避免视觉上无意义的整圈旋转。 |
| 208-219 | `expectedTargetFront.Theta2, / targetFrontCanonical.Theta2), / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [数学解释] 同一姿态可相差整周角度；连续化避免视觉上无意义的整圈旋转。 |
| 220-231 | `targetDirection, / -frontActionZero.WristDistance, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 233-244 | `PlanarJointPose expectedTargetRear = new( / sourceFold.EndJoints.Theta1 + rotationDelta, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 245-248 | `"[PlannedFoldThroughViolation] J2-only rear rotation does not " + / "meet the target rear FoldThrough endpoint."; / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 250-261 | `if (!ArcLengthMotionProfile.TryCreate( / sourceFold.MaximumJointTravelRadians, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 263-274 | `if (!ArcLengthMotionProfile.TryCreate( / Mathf.Abs(rotationDelta), / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 276-287 | `if (!ArcLengthMotionProfile.TryCreate( / targetFold.MaximumJointTravelRadians, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 289-300 | `motion = new TransferArm2FoldedHomeMotion( / frontActionZero.Geometry, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 301-302 | `return true;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `public TransferArm2FoldedHomeSample SampleAtElapsed(float elapsed)`

| 项目 | 内容 |
|---|---|
| 方法名 | `SampleAtElapsed` |
| 行号 | `TransferArm2FoldedHomeMotion.cs:L304-L344` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `TransferArm2FoldedHomeSample` |
| 参数 | `float elapsed` |
| 主要作用 | [代码事实] 在给定进度或弧长位置读取路径/姿态样本。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `TransferArm2FoldedHomeSample` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `clamped` |
| 调用的方法 | [代码事实] `Mathf.Clamp, SourceFoldProfile.NormalizedDistanceAtElapsed, FromRadial, SourceFoldThrough.SampleByParameter, RotationProfile.NormalizedDistanceAtElapsed, Vector2.FromAngle, FromPose, TargetFoldProfile.NormalizedDistanceAtElapsed, TargetFrontToRearPath.SampleByParameter` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ValidateArm2FoldedHomeMotionSamples@L1141, TransferMaskDemoController.ApplyArm2FoldedHomePose@L2511` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 304-315 | `public TransferArm2FoldedHomeSample SampleAtElapsed(float elapsed) / float clamped = Mathf.Clamp(elapsed, 0f, Duration); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 317-328 | `clamped -= SourceFoldProfile.Duration; / if (clamped <= RotationProfile.Duration) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |
| 329-334 | `return FromPose( / TransferArm2FoldedHomeSegment.Rotation, / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 336-344 | `clamped -= RotationProfile.Duration; / float targetProgress = / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private TransferArm2FoldedHomeSample FromPose( TransferArm2FoldedHomeSegment segment, float progress, PlanarJointPose joints, Vector2 direction)`

| 项目 | 内容 |
|---|---|
| 方法名 | `FromPose` |
| 行号 | `TransferArm2FoldedHomeMotion.cs:L346-L378` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `TransferArm2FoldedHomeSample` |
| 参数 | `TransferArm2FoldedHomeSegment segment`<br>`float progress`<br>`PlanarJointPose joints`<br>`Vector2 direction` |
| 主要作用 | [代码事实] 在坐标、角度或表示形式之间转换。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `TransferArm2FoldedHomeSample` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `PlanarArmKinematics.WristPosition, PlanarArmKinematics.Forward, wristFromBase.Dot, wristFromBase.Length` |
| 被谁调用 | [代码事实] `TransferArm2FoldedHomeMotion.SampleAtElapsed@L304` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 由关节角和连杆长度重建 TCP，用于显示或残差校验。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 346-357 | `private TransferArm2FoldedHomeSample FromPose( / TransferArm2FoldedHomeSegment segment, / …` | [代码事实] 执行正运动学或残差复核；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 358-369 | `joints, / BaseGlobal); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 370-378 | `segment, / progress, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private static TransferArm2FoldedHomeSample FromRadial( TransferArm2FoldedHomeSegment segment, float progress, TransferJointSpaceRadialSample sample)`

| 项目 | 内容 |
|---|---|
| 方法名 | `FromRadial` |
| 行号 | `TransferArm2FoldedHomeMotion.cs:L380-L394` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `TransferArm2FoldedHomeSample` |
| 参数 | `TransferArm2FoldedHomeSegment segment`<br>`float progress`<br>`TransferJointSpaceRadialSample sample` |
| 主要作用 | [代码事实] 在坐标、角度或表示形式之间转换。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `TransferArm2FoldedHomeSample` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `Vector2.FromAngle` |
| 被谁调用 | [代码事实] `TransferArm2FoldedHomeMotion.SampleAtElapsed@L304` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 380-391 | `private static TransferArm2FoldedHomeSample FromRadial( / TransferArm2FoldedHomeSegment segment, / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 392-394 | `sample.SignedWristDistance, / sample.Topology);` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private static PlanarJointPose RotatePose( PlanarJointPose pose, float rotation)`

| 项目 | 内容 |
|---|---|
| 方法名 | `RotatePose` |
| 行号 | `TransferArm2FoldedHomeMotion.cs:L396-L404` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `PlanarJointPose` |
| 参数 | `PlanarJointPose pose`<br>`float rotation` |
| 主要作用 | [代码事实] 实现 `RotatePose` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `PlanarJointPose` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [代码事实] `TransferArm2FoldedHomeMotion.TryCreate@L120` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 396-404 | `private static PlanarJointPose RotatePose( / PlanarJointPose pose, / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static PlanarJointPose UnwrapPoseNear( PlanarJointPose reference, PlanarJointPose pose)`

| 项目 | 内容 |
|---|---|
| 方法名 | `UnwrapPoseNear` |
| 行号 | `TransferArm2FoldedHomeMotion.cs:L406-L420` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `PlanarJointPose` |
| 参数 | `PlanarJointPose reference`<br>`PlanarJointPose pose` |
| 主要作用 | [代码事实] 实现 `UnwrapPoseNear` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `PlanarJointPose` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `PlanarArmKinematics.UnwrapNear` |
| 被谁调用 | [代码事实] `TransferArm2FoldedHomeMotion.TryCreate@L120` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 406-417 | `private static PlanarJointPose UnwrapPoseNear( / PlanarJointPose reference, / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [数学解释] 同一姿态可相差整周角度；连续化避免视觉上无意义的整圈旋转。 |
| 418-420 | `reference.Theta3, / pose.Theta3));` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private static float MaximumJointDifference( PlanarJointPose a, PlanarJointPose b)`

| 项目 | 内容 |
|---|---|
| 方法名 | `MaximumJointDifference` |
| 行号 | `TransferArm2FoldedHomeMotion.cs:L422-L431` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `float` |
| 参数 | `PlanarJointPose a`<br>`PlanarJointPose b` |
| 主要作用 | [代码事实] 实现 `MaximumJointDifference` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `float` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `Mathf.Max, Mathf.Abs` |
| 被谁调用 | [代码事实] `TransferArm2FoldedHomeMotion.TryCreate@L120` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 422-431 | `private static float MaximumJointDifference( / PlanarJointPose a, / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static bool IsFinite(Vector2 value)`

| 项目 | 内容 |
|---|---|
| 方法名 | `IsFinite` |
| 行号 | `TransferArm2FoldedHomeMotion.cs:L433-L437` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `bool` |
| 参数 | `Vector2 value` |
| 主要作用 | [代码事实] 返回输入或当前状态是否满足指定谓词。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `bool` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `float.IsFinite` |
| 被谁调用 | [代码事实] `TransferMaskArmMotionTrace.Add@L598, TransferMaskArmMotionTrace.F@L1037, TransferActionZeroConstraint.TryValidate@L33, TransferActionZeroConstraint.IsFinite@L193, TransferArm1ActionZeroPlan.TryCreate@L51, TransferArm1ActionZeroPlan.IsFinite@L183, TransferArm1ActionZeroPlan.IsFinite@L188, TransferArm2ActionZeroCalibration.TryCreate@L30, TransferArm2ActionZeroCalibration.Matches@L112, TransferArm2ActionZeroCalibration.IsFinite@L131, TransferArm2FoldedHomeMotion.TryCreate@L120, TransferArm2FoldedHomeMotion.IsFinite@L433, TransferBaseAxis.TryCreate@L28, TransferBaseAxis.MatchesCalibration@L62, TransferBaseAxis.TryResolveDock@L70, TransferBaseAxis.TryInterpolate@L97, TransferBaseAxis.TryConstrain@L137, TransferBaseAxis.IsFinite@L180, TransferMaskDemoController.ValidateArm2FoldedHomeMotionSamples@L1141, TransferMaskDemoController.ApplyArm1JointPose@L2343, TransferMaskDemoController.IsFinite@L2467, TransferMaskDemoController.IsFinite@L2474, TransferMaskDemoController.ApplyArm2FoldedHomePose@L2511, TransferMaskDemoController.ApplyEdgePose@L3100, TransferMaskDemoController.TryBuildArm1Pose@L3248, TransferMaskDemoController.TrySolvePose@L3665, TransferPolarMotionPath.TryCreate@L61, TransferPolarMotionPath.TrySample@L111, TransferPolarMotionPath.TryValidateStep@L159, TransferPolarMotionPath.IsFinite@L217, TransferStationMotionPlanner.TryBuild@L303, TransferStationMotionPlanner.ValidatePath@L516, TransferStationMotionPlanner.IsFinite@L692, TransferStationMotionPlanner.IsFinite@L697, PlanarArmKinematics.Solve@L203, PlanarArmKinematics.IsFinite@L426, ArcLengthMotionProfile.TryCreate@L31, TransferActionZeroResolver.TryResolve@L187, TransferActionZeroResolver.IsFinitePositive@L341, TransferActionZeroResolver.IsFinite@L346, TransferWristTopologyGuard.TryEvaluate@L49, TransferWristTopologyGuard.IsFinite@L175, TransferJointSpaceRadialPlanner.TryCreateForTargetTcpRadius@L263, TransferJointSpaceRadialPlanner.TryCreateForTargetSignedWristDistance@L324, TransferJointSpaceRadialPlanner.TryValidateCommon@L496, TransferJointSpaceRadialPlanner.ValidatePath@L627, TransferJointSpaceRadialPlanner.IsFinite@L733, TransferJointSpaceRadialPlanner.IsFinite@L739` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 433-437 | `private static bool IsFinite(Vector2 value) / return float.IsFinite(value.X) && / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |

## 10. 运行时调用流程

[代码事实] 调用者通过 `TransferArm2FoldedHomeSample()`、`TryCreate()`、`SampleAtElapsed()` 等公开接口取得结果；内部私有方法分解计算和校验。

## 11. 机械或数学含义

[数学解释] 文件中的 `Vector2` 采用 Godot 2D 全局/局部坐标；角度在 API 内通常用弧度，面向 UI/日志时才转为度。

## 12. 本科生容易误解的地方

- [代码事实] C# 文件路径不等于命名空间；本审计文件大多位于全局命名空间。
- [数学解释] 曲线参数 `t` 等步长通常不对应等距离；弧长表用于把速度意图映射到真实路径距离。

## 13. 证据与行号

- [代码事实] 类型声明范围来自 Roslyn 语法树，源文件为 `Scripts/Demos/Transfer/Mask/TransferArm2FoldedHomeMotion.cs`。
- [代码事实] 方法、成员和逐段说明的行号以提交 `c018426147a37a41c68347e378edeff76e2b37d2` 的当前工作区内容为准。
- [代码事实] 语法诊断错误数：0。
