# ProceduralInlinePlannerBaselineProbe.cs

> Git HEAD：`c018426147a37a41c68347e378edeff76e2b37d2`；行号与内容基于审计结束时的最终工作区；源文件：`Scripts/Demos/Transfer/Procedural/Diagnostics/ProceduralInlinePlannerBaselineProbe.cs`。

## 1. 一句话作用

[代码事实] 扫描程序化单叉参数并输出旧版与优化版直排规划的可视化基线。

## 2. 文件在项目中的位置

- [代码事实] 路径：`Scripts/Demos/Transfer/Procedural/Diagnostics/ProceduralInlinePlannerBaselineProbe.cs`。
- [代码事实] 物理行数：619；语法树行数：620。末尾空行可能使两者相差 1。
- [代码事实] 审计层级：核心范围。
- [工程推断] 分层定位：诊断与验证层。

## 3. 该文件解决什么问题

[代码事实] 扫描程序化单叉参数并输出旧版与优化版直排规划的可视化基线。
[工程推断] 它把共享含义从主控制器中分离出来，减少路由、UI 与规划代码对同一概念的重复定义。

## 4. using 与命名空间

- [代码事实] 显式命名空间：`(global)`。
- [代码事实] 文件没有 `namespace` 声明，因此类型位于 C# 全局命名空间；不能依据目录名虚构命名空间。

| 行 | using | 用途 | 静态检查 |
|---:|---|---|---|
| 1 | `using Godot;` | [代码事实] 使用 Godot 节点、Resource、Vector2、Mathf、Signal 和场景 API。 | 语法文本中检测到相关标识符 |
| 2 | `using System;` | [代码事实] 使用 .NET 基础类型、数学、字符串或异常 API。 | 语法文本中检测到相关标识符 |
| 3 | `using System.Collections;` | [代码事实] 引用 `System.Collections` 中的类型或扩展方法。 | 语法文本中检测到相关标识符 |
| 4 | `using System.Globalization;` | [代码事实] 使用与区域无关的数值格式化。 | 语法文本中检测到相关标识符 |
| 5 | `using System.IO;` | [代码事实] 读写诊断输出目录与报告文件。 | 语法文本中检测到相关标识符 |
| 6 | `using System.Reflection;` | [代码事实] 引用 `System.Reflection` 中的类型或扩展方法。 | 语法文本中检测到相关标识符 |
| 7 | `using System.Text;` | [代码事实] 构建 CSV、Markdown 或日志文本。 | 语法文本中检测到相关标识符 |
| 8 | `using System.Threading.Tasks;` | [代码事实] 引用 `System.Threading.Tasks` 中的类型或扩展方法。 | 语法文本中检测到相关标识符 |

## 5. 定义的类型

| 类型 | 种类 | 修饰符 | 基类/接口 | 行号 | 主要职责 |
|---|---|---|---|---:|---|
| `ProceduralInlinePlannerBaselineProbe` | class | `public, partial` | `Node` | 10-619 | [代码事实] 验证/诊断类型，驱动目标场景并收集可判定结果。 |
| `JointPose` | struct | `private, readonly` | 无显式基类/接口 | 420-447 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `ProbeResult` | class | `internal, sealed` | 无显式基类/接口 | 486-618 | [代码事实] 验证/诊断类型，驱动目标场景并收集可判定结果。 |

### `ProceduralInlinePlannerBaselineProbe`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `ProceduralInlinePlannerBaselineProbe` |
| 所在文件 | `Scripts/Demos/Transfer/Procedural/Diagnostics/ProceduralInlinePlannerBaselineProbe.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | `Node` |
| partial | 是 |
| Godot 节点类型 | `Node`，参与场景树生命周期 |
| 生命周期 | 覆写 `_Ready()` |
| 主要职责 | [代码事实] 验证/诊断类型，驱动目标场景并收集可判定结果。 |
| 创建方式 | [场景事实] 通常由 `.tscn` 实例化，或由脚本运行时创建 |
| 保存运行状态 | [代码事实] 声明 2 个字段或属性；具体读写见成员表 |
| 数学计算 | [代码事实] 不是主要数学计算类型 |
| 直接写关节 | [代码事实] 否；输出数据或验证结果交给控制器 |
| 可独立测试性 | [工程推断] 依赖场景树或 NodePath，宜用 Godot headless/场景契约测试 |

### `JointPose`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `JointPose` |
| 所在文件 | `Scripts/Demos/Transfer/Procedural/Diagnostics/ProceduralInlinePlannerBaselineProbe.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | 无显式声明 |
| partial | 否 |
| Godot 节点类型 | 不是 Godot 节点类型 |
| 生命周期 | 无 Godot 生命周期覆写，按构造/调用者控制 |
| 主要职责 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| 创建方式 | [代码事实] 由构造函数、静态工厂或包含类型创建 |
| 保存运行状态 | [代码事实] 声明 3 个字段或属性；具体读写见成员表 |
| 数学计算 | [代码事实] 不是主要数学计算类型 |
| 直接写关节 | [代码事实] 否；输出数据或验证结果交给控制器 |
| 可独立测试性 | [工程推断] 纯数据/纯函数比例较高，可用单元测试直接构造 |

### `ProbeResult`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `ProbeResult` |
| 所在文件 | `Scripts/Demos/Transfer/Procedural/Diagnostics/ProceduralInlinePlannerBaselineProbe.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | 无显式声明 |
| partial | 否 |
| Godot 节点类型 | 不是 Godot 节点类型 |
| 生命周期 | 无 Godot 生命周期覆写，按构造/调用者控制 |
| 主要职责 | [代码事实] 验证/诊断类型，驱动目标场景并收集可判定结果。 |
| 创建方式 | [代码事实] 由构造函数、静态工厂或包含类型创建 |
| 保存运行状态 | [代码事实] 声明 20 个字段或属性；具体读写见成员表 |
| 数学计算 | [代码事实] 不是主要数学计算类型 |
| 直接写关节 | [代码事实] 否；输出数据或验证结果交给控制器 |
| 可独立测试性 | [工程推断] 纯数据/纯函数比例较高，可用单元测试直接构造 |

## 6. 继承、组合和引用关系

- [代码事实] `ProceduralInlinePlannerBaselineProbe` 继承或实现 `Node`。
- [代码事实] `JointPose` 没有显式基类或接口。
- [代码事实] `ProbeResult` 没有显式基类或接口。
- [代码事实] 未检测到明显的项目类型字段持有关系；基础类型或 Godot 节点引用仍见成员表。
- [代码事实] 方法中显式创建：`InvalidOperationException`、`JointPose`、`MissingFieldException`、`MissingMethodException`、`UTF8Encoding`。
- [工程推断] 此文件通过参数、返回值或字段与主控制器协作；组合关系与继承关系需要分开理解。

## 7. 字段、属性、事件与常量

| 名称 | 类型 | 种类/可见性 | 默认值 | 作用 | 谁读取 | 谁写入 | 生命周期 |
|---|---|---|---|---|---|---|---|
| `DemoScenePath` | `string` | `constant` / `private` | `"res://PRRR_Arm/Procedural_transfer_Demo/procedural_transfer_demo.tscn"` | [代码事实] 保存 `DemoScenePath` 对应的配置、结构化结果或运行数据。 | `ProceduralInlinePlannerBaselineProbe._Ready@L22` | [待确认] 静态扫描未定位 | 编译期常量 |
| `OutputDirectory` | `string` | `constant` / `private` | `"res://output/inline_planner"` | [代码事实] 保存 `OutputDirectory` 对应的配置、结构化结果或运行数据。 | `ProceduralInlinePlannerBaselineProbe.SaveResult@L377, ProceduralInlinePlannerBaselineProbe.SaveScreenshot@L387` | [待确认] 静态扫描未定位 | 编译期常量 |
| `PrivateInstance` | `BindingFlags` | `field` / `private` | `BindingFlags.Instance \| BindingFlags.NonPublic` | [代码事实] 保存 `PrivateInstance` 对应的配置、结构化结果或运行数据。 | `ProceduralInlinePlannerBaselineProbe.RequireMethod@L361` | [待确认] 静态扫描未定位 | 对象实例生命周期 |
| `EnablePlannerDebugDraw` | `bool` | `field` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `EnablePlannerDebugDraw`；改变它会影响场景绑定、规划阈值或显示参数。 | `ProceduralInlinePlannerBaselineProbe._Ready@L22, ProceduralInlinePlannerBaselineProbe.SaveScreenshot@L387` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `J2` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `ProceduralInlinePlannerBaselineProbe.Evaluate@L69, JointPose.JointPose@L426, JointPose.DistanceTo@L433, JointPose.UnwrappedNear@L440` | `JointPose.JointPose@L426` | 对象实例生命周期 |
| `J3` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `ProceduralInlinePlannerBaselineProbe.Evaluate@L69, JointPose.JointPose@L426, JointPose.DistanceTo@L433, JointPose.UnwrappedNear@L440` | `JointPose.JointPose@L426` | 对象实例生命周期 |
| `J4` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存关节或工具方向角，单位由调用点决定（Godot 内部通常为弧度）。 | `ProceduralInlinePlannerBaselineProbe.Evaluate@L69, JointPose.JointPose@L426, JointPose.DistanceTo@L433, JointPose.UnwrappedNear@L440` | `JointPose.JointPose@L426` | 对象实例生命周期 |
| `Mode` | `string` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `Mode` 对应的配置、结构化结果或运行数据。 | `ProceduralInlinePlannerBaselineProbe.Evaluate@L69, ProbeResult.ToJson@L535` | `ProceduralInlinePlannerBaselineProbe.Evaluate@L69` | 对象实例生命周期 |
| `Side` | `string` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `Side` 对应的配置、结构化结果或运行数据。 | `ProceduralInlinePlannerBaselineProbe.Evaluate@L69, ProbeResult.ToJson@L535` | `ProceduralInlinePlannerBaselineProbe.Evaluate@L69` | 对象实例生命周期 |
| `AxisDistance` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `AxisDistance` 对应的配置、结构化结果或运行数据。 | `ProceduralInlinePlannerBaselineProbe.Evaluate@L69, ProbeResult.ToJson@L535` | `ProceduralInlinePlannerBaselineProbe.Evaluate@L69` | 对象实例生命周期 |
| `LateralOffset` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `LateralOffset` 对应的配置、结构化结果或运行数据。 | `ProceduralInlinePlannerBaselineProbe.Evaluate@L69, ProbeResult.ToJson@L535` | `ProceduralInlinePlannerBaselineProbe.Evaluate@L69` | 对象实例生命周期 |
| `InlineStroke` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `InlineStroke` 对应的配置、结构化结果或运行数据。 | `ProceduralInlinePlannerBaselineProbe.Evaluate@L69, ProbeResult.ToJson@L535` | `ProceduralInlinePlannerBaselineProbe.Evaluate@L69` | 对象实例生命周期 |
| `HomeRadius` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `HomeRadius` 对应的配置、结构化结果或运行数据。 | `ProceduralInlinePlannerBaselineProbe.Evaluate@L69, ProbeResult.ToJson@L535` | `ProceduralInlinePlannerBaselineProbe.Evaluate@L69` | 对象实例生命周期 |
| `SegmentCount` | `int` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `SegmentCount` 对应的配置、结构化结果或运行数据。 | `ProceduralInlinePlannerBaselineProbe.Evaluate@L69, ProbeResult.ToJson@L535` | `ProceduralInlinePlannerBaselineProbe.Evaluate@L69` | 对象实例生命周期 |
| `TotalPathLength` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `TotalPathLength` 对应的配置、结构化结果或运行数据。 | `ProceduralInlinePlannerBaselineProbe.Evaluate@L69, ProbeResult.ToLogLine@L509, ProbeResult.ToJson@L535` | `ProceduralInlinePlannerBaselineProbe.Evaluate@L69` | 对象实例生命周期 |
| `TransitionLength` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `TransitionLength` 对应的配置、结构化结果或运行数据。 | `ProceduralInlinePlannerBaselineProbe.Evaluate@L69, ProbeResult.ToLogLine@L509, ProbeResult.ToJson@L535` | `ProceduralInlinePlannerBaselineProbe.Evaluate@L69` | 对象实例生命周期 |
| `TransitionChord` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `TransitionChord` 对应的配置、结构化结果或运行数据。 | `ProceduralInlinePlannerBaselineProbe.Evaluate@L69, ProbeResult.ToLogLine@L509, ProbeResult.ToJson@L535` | `ProceduralInlinePlannerBaselineProbe.Evaluate@L69` | 对象实例生命周期 |
| `InlineLength` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `InlineLength` 对应的配置、结构化结果或运行数据。 | `ProceduralInlinePlannerBaselineProbe.Evaluate@L69, ProbeResult.ToLogLine@L509, ProbeResult.ToJson@L535` | `ProceduralInlinePlannerBaselineProbe.Evaluate@L69` | 对象实例生命周期 |
| `MaximumCurvature` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `MaximumCurvature` 对应的配置、结构化结果或运行数据。 | `ProceduralInlinePlannerBaselineProbe.Evaluate@L69, ProbeResult.ToLogLine@L509, ProbeResult.ToJson@L535` | `ProceduralInlinePlannerBaselineProbe.Evaluate@L69` | 对象实例生命周期 |
| `CurvatureVariation` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `CurvatureVariation` 对应的配置、结构化结果或运行数据。 | `ProceduralInlinePlannerBaselineProbe.Evaluate@L69, ProbeResult.ToLogLine@L509, ProbeResult.ToJson@L535` | `ProceduralInlinePlannerBaselineProbe.Evaluate@L69` | 对象实例生命周期 |
| `InflectionCount` | `int` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `InflectionCount` 对应的配置、结构化结果或运行数据。 | `ProceduralInlinePlannerBaselineProbe.Evaluate@L69, ProbeResult.ToLogLine@L509, ProbeResult.ToJson@L535` | `ProceduralInlinePlannerBaselineProbe.Evaluate@L69` | 对象实例生命周期 |
| `MinimumReachMargin` | `float` | `field` / `public` | `float.PositiveInfinity` | [代码事实] 数值容差/安全边界，用于把浮点误差与真实违规区分开。 | `ProceduralInlinePlannerBaselineProbe.Evaluate@L69, ProbeResult.ToLogLine@L509, ProbeResult.ToJson@L535` | `ProceduralInlinePlannerBaselineProbe.Evaluate@L69` | 对象实例生命周期 |
| `UnreachableSampleCount` | `int` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `UnreachableSampleCount` 对应的配置、结构化结果或运行数据。 | `ProceduralInlinePlannerBaselineProbe.Evaluate@L69, ProbeResult.ToLogLine@L509, ProbeResult.ToJson@L535` | `ProceduralInlinePlannerBaselineProbe.Evaluate@L69` | 对象实例生命周期 |
| `MaximumAdjacentJointDeltaDeg` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `MaximumAdjacentJointDeltaDeg` 对应的配置、结构化结果或运行数据。 | `ProceduralInlinePlannerBaselineProbe.Evaluate@L69, ProbeResult.ToLogLine@L509, ProbeResult.ToJson@L535` | `ProceduralInlinePlannerBaselineProbe.Evaluate@L69` | 对象实例生命周期 |
| `RadialDirectionDeg` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `RadialDirectionDeg` 对应的配置、结构化结果或运行数据。 | `ProceduralInlinePlannerBaselineProbe.Evaluate@L69, ProbeResult.ToLogLine@L509, ProbeResult.ToJson@L535` | `ProceduralInlinePlannerBaselineProbe.Evaluate@L69` | 对象实例生命周期 |
| `InlineStartDirectionDeg` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `InlineStartDirectionDeg` 对应的配置、结构化结果或运行数据。 | `ProceduralInlinePlannerBaselineProbe.Evaluate@L69, ProbeResult.ToLogLine@L509, ProbeResult.ToJson@L535` | `ProceduralInlinePlannerBaselineProbe.Evaluate@L69` | 对象实例生命周期 |
| `DirectionMismatchDeg` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `DirectionMismatchDeg` 对应的配置、结构化结果或运行数据。 | `ProceduralInlinePlannerBaselineProbe.Evaluate@L69, ProbeResult.ToLogLine@L509, ProbeResult.ToJson@L535` | `ProceduralInlinePlannerBaselineProbe.Evaluate@L69` | 对象实例生命周期 |

## 8. 方法索引

| 方法 | 行号 | 访问/实例性 | 返回值 | 主要作用 |
|---|---:|---|---|---|
| `public override async void _Ready()` | 22-50 | `public` / instance | `void` | [代码事实] 解析场景绑定、校验配置并建立初始运行状态。 |
| `private async Task ProcessFrames(int count)` | 52-56 | `private` / instance | `Task` | [代码事实] 实现 `ProcessFrames` 对应的局部计算、状态转换或辅助操作。 |
| `private static void ConfigureProblemStation( ProceduralTransferController controller)` | 58-67 | `private` / static | `void` | [代码事实] 实现 `ConfigureProblemStation` 对应的局部计算、状态转换或辅助操作。 |
| `internal static ProbeResult Evaluate( ProceduralTransferController controller)` | 69-281 | `internal` / static | `ProbeResult` | [代码事实] 实现 `Evaluate` 对应的局部计算、状态转换或辅助操作。 |
| `private static bool TrySolveUnclamped( ProceduralTransferController controller, Vector2 target, float toolAngle, Vector2 toolOffset, JointPose? previous, out JointPose solution)` | 283-332 | `private` / static | `bool` | [代码事实] 尝试求解运动学或约束方程，并以布尔值与错误文本报告结果。 |
| `private static Vector2 InvokeSegmentPosition( ProceduralTransferController controller, MethodInfo method, object segment, float t)` | 334-343 | `private` / static | `Vector2` | [代码事实] 实现 `InvokeSegmentPosition` 对应的局部计算、状态转换或辅助操作。 |
| `private static T GetField<T>(object instance, string name)` | 345-349 | `private` / static | `T` | [代码事实] 根据标识、几何或缓存取得目标对象或计算值。 |
| `private static FieldInfo RequireField(Type type, string name)` | 351-359 | `private` / static | `FieldInfo` | [代码事实] 实现 `RequireField` 对应的局部计算、状态转换或辅助操作。 |
| `private static MethodInfo RequireMethod(Type type, string name)` | 361-365 | `private` / static | `MethodInfo` | [代码事实] 实现 `RequireMethod` 对应的局部计算、状态转换或辅助操作。 |
| `private static float AngleDelta(float from, float to)` | 367-370 | `private` / static | `float` | [代码事实] 实现 `AngleDelta` 对应的局部计算、状态转换或辅助操作。 |
| `private static float Cross(Vector2 a, Vector2 b)` | 372-375 | `private` / static | `float` | [代码事实] 实现 `Cross` 对应的局部计算、状态转换或辅助操作。 |
| `private static void SaveResult(ProbeResult result)` | 377-385 | `private` / static | `void` | [代码事实] 把诊断或运行结果序列化到输出介质。 |
| `private void SaveScreenshot()` | 387-418 | `private` / instance | `void` | [代码事实] 把诊断或运行结果序列化到输出介质。 |
| `public JointPose(float j2, float j3, float j4)` | 426-431 | `public` / instance | `(constructor)` | [代码事实] 实现 `JointPose` 对应的局部计算、状态转换或辅助操作。 |
| `public float DistanceTo(JointPose other)` | 433-438 | `public` / instance | `float` | [代码事实] 实现 `DistanceTo` 对应的局部计算、状态转换或辅助操作。 |
| `public JointPose UnwrappedNear(JointPose reference)` | 440-446 | `public` / instance | `JointPose` | [代码事实] 实现 `UnwrappedNear` 对应的局部计算、状态转换或辅助操作。 |
| `private static Vector2 QuinticDerivative( Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4, Vector2 p5, float t)` | 449-467 | `private` / static | `Vector2` | [代码事实] 实现 `QuinticDerivative` 对应的局部计算、状态转换或辅助操作。 |
| `private static Vector2 QuinticSecondDerivative( Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4, Vector2 p5, float t)` | 469-484 | `private` / static | `Vector2` | [代码事实] 实现 `QuinticSecondDerivative` 对应的局部计算、状态转换或辅助操作。 |
| `public string ToLogLine(string prefix)` | 509-533 | `public` / instance | `string` | [代码事实] 在坐标、角度或表示形式之间转换。 |
| `public string ToJson()` | 535-577 | `public` / instance | `string` | [代码事实] 在坐标、角度或表示形式之间转换。 |
| `private static void Append( StringBuilder builder, string name, string value, bool comma)` | 579-591 | `private` / static | `void` | [代码事实] 实现 `Append` 对应的局部计算、状态转换或辅助操作。 |
| `private static void Append( StringBuilder builder, string name, float value, bool comma)` | 593-604 | `private` / static | `void` | [代码事实] 实现 `Append` 对应的局部计算、状态转换或辅助操作。 |
| `private static void Append( StringBuilder builder, string name, int value, bool comma)` | 606-617 | `private` / static | `void` | [代码事实] 实现 `Append` 对应的局部计算、状态转换或辅助操作。 |

## 9. 逐段代码说明

以下逻辑块均基于当前工作区真实行号；单块不超过 12 个物理行。纯空行和单独花括号并入相邻说明。

### 文件级声明与成员

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1-9 | `using Godot; / using System; / …` | [代码事实] 引入本块所需命名空间。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 10-11 | `public partial class ProceduralInlinePlannerBaselineProbe : Node` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 12-13 | `private const string DemoScenePath = / "res://PRRR_Arm/Procedural_transfer_Demo/procedural_transfer_demo.tscn";` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 14-16 | `private const string OutputDirectory = / "res://output/inline_planner";` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 17-19 | `private static readonly BindingFlags PrivateInstance = / BindingFlags.Instance \| BindingFlags.NonPublic;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 20-21 | `[Export] public bool EnablePlannerDebugDraw;` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 420-421 | `private readonly struct JointPose` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 422-422 | `public readonly float J2;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 423-423 | `public readonly float J3;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 424-425 | `public readonly float J4;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 486-487 | `internal sealed class ProbeResult` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 488-488 | `public string Mode;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 489-489 | `public string Side;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 490-490 | `public float AxisDistance;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 491-491 | `public float LateralOffset;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 492-492 | `public float InlineStroke;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 493-493 | `public float HomeRadius;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 494-494 | `public int SegmentCount;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 495-495 | `public float TotalPathLength;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 496-496 | `public float TransitionLength;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 497-497 | `public float TransitionChord;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 498-498 | `public float InlineLength;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 499-499 | `public float MaximumCurvature;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 500-500 | `public float CurvatureVariation;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 501-501 | `public int InflectionCount;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 502-502 | `public float MinimumReachMargin = float.PositiveInfinity;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 503-503 | `public int UnreachableSampleCount;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 504-504 | `public float MaximumAdjacentJointDeltaDeg;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 505-505 | `public float RadialDirectionDeg;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 506-506 | `public float InlineStartDirectionDeg;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 507-508 | `public float DirectionMismatchDeg;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public override async void _Ready()`

| 项目 | 内容 |
|---|---|
| 方法名 | `_Ready` |
| 行号 | `ProceduralInlinePlannerBaselineProbe.cs:L22-L50` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 解析场景绑定、校验配置并建立初始运行状态。 |
| 前置条件 | [场景事实] 节点已进入相应 Godot 生命周期；Export NodePath/Resource 由场景提供。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `controller.DebugDrawInlinePlanner` |
| 调用的方法 | [代码事实] `GD.Load<PackedScene>, packed.Instantiate<ProceduralTransferController>, AddChild, ProcessFrames, ConfigureProblemStation, Evaluate, SaveResult, SaveScreenshot, GD.Print, result.ToLogLine, GetTree().Quit, GetTree, GD.PrintErr` |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 包含 `throw` 路径。 |
| 机械含义 | [代码事实] 把工位 Marker/方向转换为可执行或可视的搬运路径。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 22-28 | `public override async void _Ready() / try / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 30-34 | `ProceduralTransferController controller = / packed.Instantiate<ProceduralTransferController>(); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 36-47 | `ConfigureProblemStation(controller); / await ProcessFrames(3); / …` | [代码事实] 结束节点或 headless 进程；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 48-50 | `GetTree().Quit(1);` | [代码事实] 结束节点或 headless 进程。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private async Task ProcessFrames(int count)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ProcessFrames` |
| 行号 | `ProceduralInlinePlannerBaselineProbe.cs:L52-L56` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `Task` |
| 参数 | `int count` |
| 主要作用 | [代码事实] 实现 `ProcessFrames` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `Task` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `i` |
| 调用的方法 | [代码事实] `ToSignal, GetTree` |
| 被谁调用 | [代码事实] `ProceduralInlinePlannerBaselineProbe._Ready@L22, ProceduralInlinePlannerValidation._Ready@L43` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 52-56 | `private async Task ProcessFrames(int count) / for (int i = 0; i < count; i++) / …` | [代码事实] 遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `private static void ConfigureProblemStation( ProceduralTransferController controller)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ConfigureProblemStation` |
| 行号 | `ProceduralInlinePlannerBaselineProbe.cs:L58-L67` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `void` |
| 参数 | `ProceduralTransferController controller` |
| 主要作用 | [代码事实] 实现 `ConfigureProblemStation` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `controller.StationSideSlider.Value, controller.AxisDistanceSlider.Value, controller.LateralOffsetSlider.Value, controller.InlineStrokeSlider.Value, controller.RetractRadiusSlider.Value, controller.MotionSpeedSlider.Value` |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [代码事实] `ProceduralInlinePlannerBaselineProbe._Ready@L22` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 58-67 | `private static void ConfigureProblemStation( / ProceduralTransferController controller) / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `internal static ProbeResult Evaluate( ProceduralTransferController controller)`

| 项目 | 内容 |
|---|---|
| 方法名 | `Evaluate` |
| 行号 | `ProceduralInlinePlannerBaselineProbe.cs:L69-L281` |
| 访问级别 | `internal` |
| static / instance | `static` |
| 返回值 | `ProbeResult` |
| 参数 | `ProceduralTransferController controller` |
| 主要作用 | [代码事实] 实现 `Evaluate` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `ProbeResult` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `Mode, Side, AxisDistance, LateralOffset, InlineStroke, HomeRadius, SegmentCount, actualRadialDirection, result.TotalPathLength, result.TransitionLength, result.MaximumCurvature, result.CurvatureVariation, previousCurvatureSign, previousCurvature, result.MinimumReachMargin, result.MaximumAdjacentJointDeltaDeg, previousPose, hasPreviousPose, previousPoint, result.InlineLength, result.RadialDirectionDeg, result.InlineStartDirectionDeg, result.DirectionMismatchDeg, result.TransitionChord, i, result.InflectionCount, result.UnreachableSampleCount` |
| 调用的方法 | [代码事实] `GetField<IList>, RequireMethod, RequireMethod(             typeof(ProceduralTransferController),             "ToolLocalOffset").Invoke, controller.InlinePlanner.ToString, segment.GetType, RequireField(segmentType, "Kind")                 .GetValue(segment)                 .ToString, RequireField(segmentType, "Kind")                 .GetValue, RequireField, RequireField(segmentType, "A")                 .GetValue, RequireField(segmentType, "Control1")                 .GetValue, RequireField(segmentType, "Control2")                 .GetValue, RequireField(segmentType, "Control3")                 .GetValue, RequireField(segmentType, "Control4")                 .GetValue, RequireField(segmentType, "B")                 .GetValue, InvokeSegmentPosition, (p5 - p0).Normalized, sampleSegment.Invoke, RequireField(                     poseSample.GetType(),                     "Angle").GetValue, poseSample.GetType, previousPoint.DistanceTo, QuinticDerivative, QuinticSecondDerivative, first.Length, Cross, Mathf.Max, Mathf.Abs, Math.Sign, toolOffset.Rotated, wrist.DistanceTo, Mathf.Min, TrySolveUnclamped, Mathf.RadToDeg, RequireField(segmentType, "A")                     .GetValue, RequireField(segmentType, "B")                     .GetValue, a.DistanceTo, GetField<Vector2>, (target - basePosition).Normalized, actualRadialDirection.LengthSquared, (inlineStart - basePosition).Normalized, actualRadialDirection.Angle, inlineStartDirection.Angle, AngleDelta, radialEnd.DistanceTo` |
| 被谁调用 | [代码事实] `ProceduralInlinePlannerBaselineProbe._Ready@L22, ProceduralInlinePlannerValidation.EvaluateScenario@L100` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 69-80 | `internal static ProbeResult Evaluate( / ProceduralTransferController controller) / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 81-92 | `"ToolLocalOffset").Invoke(controller, null); / ProbeResult result = new() / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 94-96 | `JointPose previousPose = default; / bool hasPreviousPose = false; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 98-109 | `foreach (object segment in segments) / Type segmentType = segment.GetType(); / …` | [代码事实] 遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 110-121 | `.GetValue(segment); / Vector2 p2 = (Vector2)RequireField(segmentType, "Control2") / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 122-125 | `segment, / 0); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 127-138 | `const int steps = 512; / for (int i = 0; i <= steps; i++) / …` | [代码事实] 遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 139-141 | `float angle = (float)RequireField( / poseSample.GetType(), / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 143-149 | `if (i > 0) / float stepLength = previousPoint.DistanceTo(point); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 151-162 | `if (isTransition && i > 0 && i < steps) / Vector2 first = QuinticDerivative( / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 163-174 | `p1, / p2, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 175-182 | `result.MaximumCurvature = Mathf.Max( / result.MaximumCurvature, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 184-191 | `if (Mathf.Abs(curvature) > 0.00005f) / int sign = Math.Sign(curvature); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 193-198 | `previousCurvatureSign = sign; / previousCurvature = curvature;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 200-211 | `Vector2 wrist = / point - toolOffset.Rotated(angle); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 212-215 | `result.MinimumReachMargin, / reachMargin); / …` | [代码事实] 检查条件并选择失败或分支路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 217-228 | `if (TrySolveUnclamped( / controller, / …` | [代码事实] 检查条件并选择失败或分支路径；执行逆运动学/可达性求解；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 229-235 | `Mathf.Max( / Mathf.Abs(solved.J3 - previousPose.J3), / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 237-239 | `previousPose = solved; / hasPreviousPose = true;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 241-252 | `previousPoint = point; / if (kind == "Inline") / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 254-265 | `Vector2 radialEnd = GetField<Vector2>( / controller, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 266-277 | `actualRadialDirection = legacyDirection; / Vector2 inlineStartDirection = / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 278-281 | `result.TransitionChord = / radialEnd.DistanceTo(inlineStart); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static bool TrySolveUnclamped( ProceduralTransferController controller, Vector2 target, float toolAngle, Vector2 toolOffset, JointPose? previous, out JointPose solution)`

| 项目 | 内容 |
|---|---|
| 方法名 | `TrySolveUnclamped` |
| 行号 | `ProceduralInlinePlannerBaselineProbe.cs:L283-L332` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `bool` |
| 参数 | `ProceduralTransferController controller`<br>`Vector2 target`<br>`float toolAngle`<br>`Vector2 toolOffset`<br>`JointPose? previous`<br>`out JointPose solution` |
| 主要作用 | [代码事实] 尝试求解运动学或约束方程，并以布尔值与错误文本报告结果。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 成功时返回 true 并填充 out 结果；失败时返回 false 并提供错误信息（若声明）。 |
| 修改的状态 | [代码事实] `solution, sign, bestScore` |
| 调用的方法 | [代码事实] `toolOffset.Rotated, toWrist.Length, Mathf.Abs, Mathf.Acos, Mathf.Clamp, Mathf.Atan2, Mathf.Sin, Mathf.Cos, candidate.DistanceTo, candidate.UnwrappedNear` |
| 被谁调用 | [代码事实] `ProceduralInlinePlannerBaselineProbe.Evaluate@L69` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 283-294 | `private static bool TrySolveUnclamped( / ProceduralTransferController controller, / …` | [代码事实] 执行逆运动学/可达性求解；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 295-302 | `float l2 = controller.Link2Length; / float minimumReach = Mathf.Abs(l1 - l2); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 304-308 | `float cosine = (distance * distance - l1 * l1 - l2 * l2) / / (2f * l1 * l2); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 310-321 | `for (int sign = -1; sign <= 1; sign += 2) / float bend = bendAbsolute * sign; / …` | [代码事实] 遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 322-329 | `if (score >= bestScore) / continue; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [数学解释] 同一姿态可相差整周角度；连续化避免视觉上无意义的整圈旋转。 |
| 331-332 | `return true;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static Vector2 InvokeSegmentPosition( ProceduralTransferController controller, MethodInfo method, object segment, float t)`

| 项目 | 内容 |
|---|---|
| 方法名 | `InvokeSegmentPosition` |
| 行号 | `ProceduralInlinePlannerBaselineProbe.cs:L334-L343` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `Vector2` |
| 参数 | `ProceduralTransferController controller`<br>`MethodInfo method`<br>`object segment`<br>`float t` |
| 主要作用 | [代码事实] 实现 `InvokeSegmentPosition` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `Vector2` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `method.Invoke` |
| 被谁调用 | [代码事实] `ProceduralInlinePlannerBaselineProbe.Evaluate@L69, ProceduralInlinePlannerValidation.EvaluateRadialDirectionalMobility@L325` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 334-343 | `private static Vector2 InvokeSegmentPosition( / ProceduralTransferController controller, / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static T GetField<T>(object instance, string name)`

| 项目 | 内容 |
|---|---|
| 方法名 | `GetField` |
| 行号 | `ProceduralInlinePlannerBaselineProbe.cs:L345-L349` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `T` |
| 参数 | `object instance`<br>`string name` |
| 主要作用 | [代码事实] 根据标识、几何或缓存取得目标对象或计算值。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `T` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `RequireField(instance.GetType(), name)             .GetValue, RequireField, instance.GetType` |
| 被谁调用 | [代码事实] `ProceduralInlinePlannerBaselineProbe.RequireField@L351, ProceduralInlinePlannerValidation.RequireField@L711` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 345-349 | `private static T GetField<T>(object instance, string name) / return (T)RequireField(instance.GetType(), name) / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static FieldInfo RequireField(Type type, string name)`

| 项目 | 内容 |
|---|---|
| 方法名 | `RequireField` |
| 行号 | `ProceduralInlinePlannerBaselineProbe.cs:L351-L359` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `FieldInfo` |
| 参数 | `Type type`<br>`string name` |
| 主要作用 | [代码事实] 实现 `RequireField` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `FieldInfo` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `type.GetField` |
| 被谁调用 | [代码事实] `ProceduralInlinePlannerBaselineProbe.Evaluate@L69, ProceduralInlinePlannerBaselineProbe.GetField@L345, ProceduralInlinePlannerValidation.EvaluateBoundaries@L230, ProceduralInlinePlannerValidation.SegmentField@L670, ProceduralInlinePlannerValidation.GetField@L689, ProceduralInlinePlannerValidation.GetSelectedPlannerMetric@L694, ProceduralInlinePlannerValidation.SetField@L703` |
| 失败处理 | [代码事实] 包含 `throw` 路径。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 351-359 | `private static FieldInfo RequireField(Type type, string name) / return type.GetField( / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static MethodInfo RequireMethod(Type type, string name)`

| 项目 | 内容 |
|---|---|
| 方法名 | `RequireMethod` |
| 行号 | `ProceduralInlinePlannerBaselineProbe.cs:L361-L365` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `MethodInfo` |
| 参数 | `Type type`<br>`string name` |
| 主要作用 | [代码事实] 实现 `RequireMethod` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `MethodInfo` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `type.GetMethod` |
| 被谁调用 | [代码事实] `ProceduralInlinePlannerBaselineProbe.Evaluate@L69, ProceduralInlinePlannerValidation.SetControllerScenario@L211, ProceduralInlinePlannerValidation.EvaluateBoundaries@L230, ProceduralInlinePlannerValidation.EvaluateRadialDirectionalMobility@L325` |
| 失败处理 | [代码事实] 包含 `throw` 路径。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 361-365 | `private static MethodInfo RequireMethod(Type type, string name) / return type.GetMethod(name, PrivateInstance) ?? / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static float AngleDelta(float from, float to)`

| 项目 | 内容 |
|---|---|
| 方法名 | `AngleDelta` |
| 行号 | `ProceduralInlinePlannerBaselineProbe.cs:L367-L370` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `float` |
| 参数 | `float from`<br>`float to` |
| 主要作用 | [代码事实] 实现 `AngleDelta` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `float` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `Mathf.Wrap` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.ValidateArm2PolarMotionSamples@L1333, TransferMaskDemoController.ValidatePathSamples@L1524, TransferMaskDemoController.ApplyArm2PolarPose@L2818, TransferMaskDemoController.UnwrapNear@L3999, ProceduralInlinePlannerBaselineProbe.Evaluate@L69, JointPose.DistanceTo@L433, JointPose.UnwrappedNear@L440, ProceduralInlinePlannerValidation.EvaluateBoundaries@L230, ProceduralInlinePlannerValidation.EvaluateRadialDirectionalMobility@L325, ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448, ProceduralTransferController.AddUniquePlannerAngle@L1786, ProceduralTransferController.ScoreHomeJointPose@L1911, ProceduralTransferController.HomeBendScore@L2602, ProceduralTransferController.UnwrapNear@L3265` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 367-370 | `private static float AngleDelta(float from, float to) / return Mathf.Wrap(to - from, -Mathf.Pi, Mathf.Pi);` | [代码事实] 返回计算结果或提前终止当前路径。 | [数学解释] 同一姿态可相差整周角度；连续化避免视觉上无意义的整圈旋转。 |

### `private static float Cross(Vector2 a, Vector2 b)`

| 项目 | 内容 |
|---|---|
| 方法名 | `Cross` |
| 行号 | `ProceduralInlinePlannerBaselineProbe.cs:L372-L375` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `float` |
| 参数 | `Vector2 a`<br>`Vector2 b` |
| 主要作用 | [代码事实] 实现 `Cross` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `float` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [代码事实] `TransferActionZeroConstraint.TryValidate@L33, TransferMaskDemoController.TryBuildArm1CanonicalActionZeroPose@L3484, TransferStationMotionPlanner.TryBuild@L303, ProceduralInlinePlannerBaselineProbe.Evaluate@L69, ProceduralInlinePlannerValidation.Curvature@L614, ProceduralInlinePlannerValidation.SegmentsIntersectStrict@L638, ProceduralTransferController.TryEvaluateInlineJunctionCandidate@L1448, ProceduralTransferController.TryIntersectPlanningLines@L1635, ProceduralTransferController.PreferredBendSignForStation@L1858, ProceduralTransferController.TryScoreG2Transition@L2397, ProceduralTransferController.SegmentsIntersectStrict@L2490, ProceduralTransferController.UpdateBendPreference@L2554, TransferJointSpaceRadialPlanner.TryCreateForTargetTcpRadius@L263, TransferJointSpaceRadialPlanner.TryValidateCommon@L496, TransferJointSpaceRadialPlanner.ValidatePath@L627` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 372-375 | `private static float Cross(Vector2 a, Vector2 b) / return a.X * b.Y - a.Y * b.X;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static void SaveResult(ProbeResult result)`

| 项目 | 内容 |
|---|---|
| 方法名 | `SaveResult` |
| 行号 | `ProceduralInlinePlannerBaselineProbe.cs:L377-L385` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `void` |
| 参数 | `ProbeResult result` |
| 主要作用 | [代码事实] 把诊断或运行结果序列化到输出介质。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `ProjectSettings.GlobalizePath, Directory.CreateDirectory, Path.Combine, File.WriteAllText, result.ToJson` |
| 被谁调用 | [代码事实] `ProceduralInlinePlannerBaselineProbe._Ready@L22` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 把工位 Marker/方向转换为可执行或可视的搬运路径。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 377-385 | `private static void SaveResult(ProbeResult result) / string directory = ProjectSettings.GlobalizePath(OutputDirectory); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `private void SaveScreenshot()`

| 项目 | 内容 |
|---|---|
| 方法名 | `SaveScreenshot` |
| 行号 | `ProceduralInlinePlannerBaselineProbe.cs:L387-L418` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 把诊断或运行结果序列化到输出介质。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `DisplayServer.GetName().Equals, DisplayServer.GetName, GD.Print, ProjectSettings.GlobalizePath, Directory.CreateDirectory, GetViewport().GetTexture, GetViewport, .GetImage, image.IsEmpty, GD.PushWarning, image.SavePng, Path.Combine` |
| 被谁调用 | [代码事实] `ProceduralInlinePlannerBaselineProbe._Ready@L22` |
| 失败处理 | [代码事实] 会输出 Godot 错误/警告。 |
| 机械含义 | [代码事实] 把工位 Marker/方向转换为可执行或可视的搬运路径。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 387-393 | `private void SaveScreenshot() / if (DisplayServer.GetName().Equals("headless", StringComparison.OrdinalIgnoreCase)) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 395-406 | `string directory = ProjectSettings.GlobalizePath(OutputDirectory); / Directory.CreateDirectory(directory); / …` | [代码事实] 检查条件并选择失败或分支路径；发布可追踪的错误/警告；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 407-418 | `Error error = image.SavePng( / Path.Combine( / …` | [代码事实] 检查条件并选择失败或分支路径；发布可追踪的错误/警告；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `public JointPose(float j2, float j3, float j4)`

| 项目 | 内容 |
|---|---|
| 方法名 | `JointPose` |
| 行号 | `ProceduralInlinePlannerBaselineProbe.cs:L426-L431` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `(constructor)` |
| 参数 | `float j2`<br>`float j3`<br>`float j4` |
| 主要作用 | [代码事实] 实现 `JointPose` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `J2, J3, J4` |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 426-431 | `public JointPose(float j2, float j3, float j4) / J2 = j2; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public float DistanceTo(JointPose other)`

| 项目 | 内容 |
|---|---|
| 方法名 | `DistanceTo` |
| 行号 | `ProceduralInlinePlannerBaselineProbe.cs:L433-L438` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `float` |
| 参数 | `JointPose other` |
| 主要作用 | [代码事实] 实现 `DistanceTo` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `float` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `Mathf.Abs, AngleDelta` |
| 被谁调用 | [代码事实] `TransferMaskArmMotionTrace.CaptureArm@L207, TransferMaskArmMotionTrace.WriteCsvRow@L462, ArmAggregate.Observe@L1133, TransferArm1ActionZeroPlan.TransferArm1ActionZeroPlan@L16, TransferArm1ActionZeroPlan.TryCreate@L51, TransferArm2ActionZeroCalibration.Matches@L112, TransferBaseAxis.MatchesCalibration@L62, TransferBaseAxis.TryResolveDock@L70, TransferBaseAxis.TryConstrain@L137, TransferMaskDemoController.ValidateConfiguration@L675, TransferMaskDemoController.ValidateRouteLeg@L964, TransferMaskDemoController.ValidateArm2FoldedHomeMotionSamples@L1141, TransferMaskDemoController.TryPrepareArm1TransferMotion@L1967, TransferMaskDemoController.TickArm1GlobalDefaultReturn@L2202, TransferMaskDemoController.ApplyArm1StationPathSample@L2249, TransferMaskDemoController.LegacyArm1ActionZeroTransferDuration@L2433, TransferMaskDemoController.ApplyArm2FoldedHomePose@L2511, TransferMaskDemoController.ApplyArm2PolarPose@L2818, TransferMaskDemoController.IsArm2ActionZeroSample@L3039, TransferMaskDemoController.TryGetArm1ParkPoseForStation@L3306, TransferMaskDemoController.TryBuildArm1StationPath@L3350, TransferMaskDemoController.TryBuildArm1CanonicalActionZeroPose@L3484, TransferMaskDemoController.TrySolvePose@L3665, TransferMaskDemoController.PrintArm1ActionZeroPlan@L4004, TransferMaskHeadlessSmoke.TickShuttleReturnReset@L199, TransferMaskHeadlessSmoke.TickGlobalDefaultReturn@L282, TransferMaskHeadlessSmoke.ValidateArm1BaseOnAxis@L395, TransferMaskHeadlessSmoke.TrackArm1Continuity@L432, TransferMaskHeadlessSmoke.ValidateInitialArm2ActionZero@L611, TransferMaskHeadlessSmoke.ValidateParkedMaskPose@L671, TransferMaskHeadlessSmoke.ValidateIdleArm1ActionZero@L734, TransferPolarMotionPath.TransferPolarMotionPath@L41, TransferPolarMotionPath.TryCreate@L61, TransferStationMotionPath.BuildArcLengthTable@L236, TransferStationMotionPlanner.TryBuild@L303, TransferStationMotionPlanner.ValidatePath@L516, TransferStationMotionPlanner.BuildBezierControls@L652, ProceduralInlinePlannerBaselineProbe.Evaluate@L69, ProceduralInlinePlannerBaselineProbe.TrySolveUnclamped@L283, ProceduralInlinePlannerValidation.EvaluateBoundaries@L230, ProceduralTransferController.EstimateRadialJointPathLength@L2185, ProceduralTransferController.TryScoreG2Transition@L2397, ProceduralTransferController.RebuildPathLengthCache@L2500, ProceduralTransferHeadlessSmoke._Process@L37, PlanarArmKinematics.Solve@L203, PlanarArmKinematics.ValidateSceneGeometry@L379, TransferActionZeroProfileFingerprint.Matches@L112, TransferActionZeroResolver.TryResolve@L187, TransferJointSpaceRadialPath.TransferJointSpaceRadialPath@L110` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 433-438 | `public float DistanceTo(JointPose other) / return Mathf.Abs(AngleDelta(other.J2, J2)) + / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `public JointPose UnwrappedNear(JointPose reference)`

| 项目 | 内容 |
|---|---|
| 方法名 | `UnwrappedNear` |
| 行号 | `ProceduralInlinePlannerBaselineProbe.cs:L440-L446` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `JointPose` |
| 参数 | `JointPose reference` |
| 主要作用 | [代码事实] 实现 `UnwrappedNear` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `JointPose` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `AngleDelta` |
| 被谁调用 | [代码事实] `ProceduralInlinePlannerBaselineProbe.TrySolveUnclamped@L283` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 440-446 | `public JointPose UnwrappedNear(JointPose reference) / return new JointPose( / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [数学解释] 同一姿态可相差整周角度；连续化避免视觉上无意义的整圈旋转。 |

### `private static Vector2 QuinticDerivative( Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4, Vector2 p5, float t)`

| 项目 | 内容 |
|---|---|
| 方法名 | `QuinticDerivative` |
| 行号 | `ProceduralInlinePlannerBaselineProbe.cs:L449-L467` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `Vector2` |
| 参数 | `Vector2 p0`<br>`Vector2 p1`<br>`Vector2 p2`<br>`Vector2 p3`<br>`Vector2 p4`<br>`Vector2 p5`<br>`float t` |
| 主要作用 | [代码事实] 实现 `QuinticDerivative` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `Vector2` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [代码事实] `ProceduralInlinePlannerBaselineProbe.Evaluate@L69, ProceduralInlinePlannerValidation.EvaluateBoundaries@L230` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 449-460 | `private static Vector2 QuinticDerivative( / Vector2 p0, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 461-467 | `return 5f * ( / (p1 - p0) * (u2 * u2) + / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static Vector2 QuinticSecondDerivative( Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4, Vector2 p5, float t)`

| 项目 | 内容 |
|---|---|
| 方法名 | `QuinticSecondDerivative` |
| 行号 | `ProceduralInlinePlannerBaselineProbe.cs:L469-L484` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `Vector2` |
| 参数 | `Vector2 p0`<br>`Vector2 p1`<br>`Vector2 p2`<br>`Vector2 p3`<br>`Vector2 p4`<br>`Vector2 p5`<br>`float t` |
| 主要作用 | [代码事实] 实现 `QuinticSecondDerivative` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `Vector2` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [代码事实] `ProceduralInlinePlannerBaselineProbe.Evaluate@L69, ProceduralInlinePlannerValidation.EvaluateBoundaries@L230` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 469-480 | `private static Vector2 QuinticSecondDerivative( / Vector2 p0, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 481-484 | `(p3 - p2 * 2f + p1) * (3f * u * u * t) + / (p4 - p3 * 2f + p2) * (3f * u * t * t) + / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public string ToLogLine(string prefix)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ToLogLine` |
| 行号 | `ProceduralInlinePlannerBaselineProbe.cs:L509-L533` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `string` |
| 参数 | `string prefix` |
| 主要作用 | [代码事实] 在坐标、角度或表示形式之间转换。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `string` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `string.Format` |
| 被谁调用 | [代码事实] `ProceduralInlinePlannerBaselineProbe._Ready@L22, ProceduralInlinePlannerValidation._Ready@L43` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 509-520 | `public string ToLogLine(string prefix) / return string.Format( / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 521-532 | `TransitionLength, / TransitionChord, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 533-533 | `结构边界` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public string ToJson()`

| 项目 | 内容 |
|---|---|
| 方法名 | `ToJson` |
| 行号 | `ProceduralInlinePlannerBaselineProbe.cs:L535-L577` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `string` |
| 参数 | 无 |
| 主要作用 | [代码事实] 在坐标、角度或表示形式之间转换。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 返回 `string` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `json.AppendLine, Append, json.ToString` |
| 被谁调用 | [代码事实] `ProceduralInlinePlannerBaselineProbe.SaveResult@L377` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 535-546 | `public string ToJson() / StringBuilder json = new(); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 547-558 | `Append(json, "transitionLength", TransitionLength, true); / Append(json, "transitionChord", TransitionChord, true); / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 559-570 | `Append( / json, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 571-577 | `json, / "directionMismatchDeg", / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static void Append( StringBuilder builder, string name, string value, bool comma)`

| 项目 | 内容 |
|---|---|
| 方法名 | `Append` |
| 行号 | `ProceduralInlinePlannerBaselineProbe.cs:L579-L591` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `void` |
| 参数 | `StringBuilder builder`<br>`string name`<br>`string value`<br>`bool comma` |
| 主要作用 | [代码事实] 实现 `Append` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `builder.Append("  \"")                 .Append(name)                 .Append("\": \"")                 .Append(value.Replace("\"", "\\\""))                 .Append, builder.Append("  \"")                 .Append(name)                 .Append("\": \"")                 .Append, builder.Append("  \"")                 .Append(name)                 .Append, builder.Append("  \"")                 .Append, builder.Append, value.Replace, builder.AppendLine` |
| 被谁调用 | [代码事实] `TransferMaskArmMotionTrace.WriteCsvHeader@L414, TransferMaskArmMotionTrace.AppendArmHeader@L429, TransferMaskArmMotionTrace.Add@L570, TransferMaskArmMotionTrace.WriteAnalysis@L684, TransferMaskArmMotionTrace.AddMetric@L1009, TransferMaskArmMotionTrace.AddRangeMetric@L1021, ProbeResult.ToJson@L535, ProbeResult.Append@L579, ProbeResult.Append@L593, ProbeResult.Append@L606` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 579-590 | `private static void Append( / StringBuilder builder, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 591-591 | `结构边界` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private static void Append( StringBuilder builder, string name, float value, bool comma)`

| 项目 | 内容 |
|---|---|
| 方法名 | `Append` |
| 行号 | `ProceduralInlinePlannerBaselineProbe.cs:L593-L604` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `void` |
| 参数 | `StringBuilder builder`<br>`string name`<br>`float value`<br>`bool comma` |
| 主要作用 | [代码事实] 实现 `Append` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `builder.Append("  \"")                 .Append(name)                 .Append("\": ")                 .Append, builder.Append("  \"")                 .Append(name)                 .Append, builder.Append("  \"")                 .Append, builder.Append, value.ToString, builder.AppendLine` |
| 被谁调用 | [代码事实] `TransferMaskArmMotionTrace.WriteCsvHeader@L414, TransferMaskArmMotionTrace.AppendArmHeader@L429, TransferMaskArmMotionTrace.Add@L570, TransferMaskArmMotionTrace.WriteAnalysis@L684, TransferMaskArmMotionTrace.AddMetric@L1009, TransferMaskArmMotionTrace.AddRangeMetric@L1021, ProbeResult.ToJson@L535, ProbeResult.Append@L579, ProbeResult.Append@L593, ProbeResult.Append@L606` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 593-604 | `private static void Append( / StringBuilder builder, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private static void Append( StringBuilder builder, string name, int value, bool comma)`

| 项目 | 内容 |
|---|---|
| 方法名 | `Append` |
| 行号 | `ProceduralInlinePlannerBaselineProbe.cs:L606-L617` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `void` |
| 参数 | `StringBuilder builder`<br>`string name`<br>`int value`<br>`bool comma` |
| 主要作用 | [代码事实] 实现 `Append` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `builder.Append("  \"")                 .Append(name)                 .Append("\": ")                 .Append, builder.Append("  \"")                 .Append(name)                 .Append, builder.Append("  \"")                 .Append, builder.Append, value.ToString, builder.AppendLine` |
| 被谁调用 | [代码事实] `TransferMaskArmMotionTrace.WriteCsvHeader@L414, TransferMaskArmMotionTrace.AppendArmHeader@L429, TransferMaskArmMotionTrace.Add@L570, TransferMaskArmMotionTrace.WriteAnalysis@L684, TransferMaskArmMotionTrace.AddMetric@L1009, TransferMaskArmMotionTrace.AddRangeMetric@L1021, ProbeResult.ToJson@L535, ProbeResult.Append@L579, ProbeResult.Append@L593, ProbeResult.Append@L606` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 606-617 | `private static void Append( / StringBuilder builder, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

## 10. 运行时调用流程

[代码事实] 场景树调用 `_Ready()`；这些入口再调用文件内的规划、采样、校验或显示方法。

## 11. 机械或数学含义

[数学解释] 文件中的 `Vector2` 采用 Godot 2D 全局/局部坐标；角度在 API 内通常用弧度，面向 UI/日志时才转为度。

## 12. 本科生容易误解的地方

- [代码事实] C# 文件路径不等于命名空间；本审计文件大多位于全局命名空间。
- [场景事实] `[Export]` 只让值可序列化/可在 Inspector 配置，不保证 NodePath 指向的节点存在或类型正确。
- [场景事实] `GlobalPosition` 受父节点 Transform 影响；Marker 绑定错误会让数学正确但视觉位置错误。

## 13. 证据与行号

- [代码事实] 类型声明范围来自 Roslyn 语法树，源文件为 `Scripts/Demos/Transfer/Procedural/Diagnostics/ProceduralInlinePlannerBaselineProbe.cs`。
- [代码事实] 方法、成员和逐段说明的行号以提交 `c018426147a37a41c68347e378edeff76e2b37d2` 的当前工作区内容为准。
- [代码事实] 语法诊断错误数：0。
