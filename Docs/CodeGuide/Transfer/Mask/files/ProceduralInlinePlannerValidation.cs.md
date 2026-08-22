# ProceduralInlinePlannerValidation.cs

> Git HEAD：`c018426147a37a41c68347e378edeff76e2b37d2`；行号与内容基于审计结束时的最终工作区；源文件：`Scripts/Demos/Transfer/Procedural/Diagnostics/ProceduralInlinePlannerValidation.cs`。

## 1. 一句话作用

[代码事实] 对程序化直排规划器执行参数矩阵、几何连续性和可达性验证。

## 2. 文件在项目中的位置

- [代码事实] 路径：`Scripts/Demos/Transfer/Procedural/Diagnostics/ProceduralInlinePlannerValidation.cs`。
- [代码事实] 物理行数：889；语法树行数：890。末尾空行可能使两者相差 1。
- [代码事实] 审计层级：核心范围。
- [工程推断] 分层定位：诊断与验证层。

## 3. 该文件解决什么问题

[代码事实] 对程序化直排规划器执行参数矩阵、几何连续性和可达性验证。
[工程推断] 它提供可重复证据，但验证范围受测试入口和断言限制，不能替代全部视觉或硬件验证。

## 4. using 与命名空间

- [代码事实] 显式命名空间：`(global)`。
- [代码事实] 文件没有 `namespace` 声明，因此类型位于 C# 全局命名空间；不能依据目录名虚构命名空间。

| 行 | using | 用途 | 静态检查 |
|---:|---|---|---|
| 1 | `using Godot;` | [代码事实] 使用 Godot 节点、Resource、Vector2、Mathf、Signal 和场景 API。 | 语法文本中检测到相关标识符 |
| 2 | `using System;` | [代码事实] 使用 .NET 基础类型、数学、字符串或异常 API。 | 语法文本中检测到相关标识符 |
| 3 | `using System.Collections;` | [代码事实] 引用 `System.Collections` 中的类型或扩展方法。 | 语法文本中检测到相关标识符 |
| 4 | `using System.Collections.Generic;` | [代码事实] 使用 List、Dictionary、HashSet 等泛型集合。 | 语法文本中检测到相关标识符 |
| 5 | `using System.Globalization;` | [代码事实] 使用与区域无关的数值格式化。 | 语法文本中检测到相关标识符 |
| 6 | `using System.IO;` | [代码事实] 读写诊断输出目录与报告文件。 | 语法文本中检测到相关标识符 |
| 7 | `using System.Reflection;` | [代码事实] 引用 `System.Reflection` 中的类型或扩展方法。 | 语法文本中检测到相关标识符 |
| 8 | `using System.Text;` | [代码事实] 构建 CSV、Markdown 或日志文本。 | 语法文本中检测到相关标识符 |
| 9 | `using System.Threading.Tasks;` | [代码事实] 引用 `System.Threading.Tasks` 中的类型或扩展方法。 | 语法文本中检测到相关标识符 |

## 5. 定义的类型

| 类型 | 种类 | 修饰符 | 基类/接口 | 行号 | 主要职责 |
|---|---|---|---|---:|---|
| `ProceduralInlinePlannerValidation` | class | `public, partial` | `Node` | 11-889 | [代码事实] 验证/诊断类型，驱动目标场景并收集可判定结果。 |
| `Scenario` | struct | `private, readonly` | 无显式基类/接口 | 727-757 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| `BoundaryMetrics` | struct | `private` | 无显式基类/接口 | 759-767 | [代码事实] 一次计算或运行时刻的结构化数据快照。 |
| `RadialMobilityMetrics` | struct | `private` | 无显式基类/接口 | 769-777 | [代码事实] 一次计算或运行时刻的结构化数据快照。 |
| `ValidationRow` | class | `private, sealed` | 无显式基类/接口 | 779-888 | [代码事实] 验证/诊断类型，驱动目标场景并收集可判定结果。 |

### `ProceduralInlinePlannerValidation`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `ProceduralInlinePlannerValidation` |
| 所在文件 | `Scripts/Demos/Transfer/Procedural/Diagnostics/ProceduralInlinePlannerValidation.cs` |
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

### `Scenario`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `Scenario` |
| 所在文件 | `Scripts/Demos/Transfer/Procedural/Diagnostics/ProceduralInlinePlannerValidation.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | 无显式声明 |
| partial | 否 |
| Godot 节点类型 | 不是 Godot 节点类型 |
| 生命周期 | 无 Godot 生命周期覆写，按构造/调用者控制 |
| 主要职责 | [代码事实] 当前文件内部使用的数据、枚举或辅助类型。 |
| 创建方式 | [代码事实] 由构造函数、静态工厂或包含类型创建 |
| 保存运行状态 | [代码事实] 声明 8 个字段或属性；具体读写见成员表 |
| 数学计算 | [代码事实] 不是主要数学计算类型 |
| 直接写关节 | [代码事实] 否；输出数据或验证结果交给控制器 |
| 可独立测试性 | [工程推断] 纯数据/纯函数比例较高，可用单元测试直接构造 |

### `BoundaryMetrics`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `BoundaryMetrics` |
| 所在文件 | `Scripts/Demos/Transfer/Procedural/Diagnostics/ProceduralInlinePlannerValidation.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | 无显式声明 |
| partial | 否 |
| Godot 节点类型 | 不是 Godot 节点类型 |
| 生命周期 | 无 Godot 生命周期覆写，按构造/调用者控制 |
| 主要职责 | [代码事实] 一次计算或运行时刻的结构化数据快照。 |
| 创建方式 | [代码事实] 由构造函数、静态工厂或包含类型创建 |
| 保存运行状态 | [代码事实] 声明 6 个字段或属性；具体读写见成员表 |
| 数学计算 | [代码事实] 不是主要数学计算类型 |
| 直接写关节 | [代码事实] 否；输出数据或验证结果交给控制器 |
| 可独立测试性 | [工程推断] 纯数据/纯函数比例较高，可用单元测试直接构造 |

### `RadialMobilityMetrics`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `RadialMobilityMetrics` |
| 所在文件 | `Scripts/Demos/Transfer/Procedural/Diagnostics/ProceduralInlinePlannerValidation.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | 无显式声明 |
| partial | 否 |
| Godot 节点类型 | 不是 Godot 节点类型 |
| 生命周期 | 无 Godot 生命周期覆写，按构造/调用者控制 |
| 主要职责 | [代码事实] 一次计算或运行时刻的结构化数据快照。 |
| 创建方式 | [代码事实] 由构造函数、静态工厂或包含类型创建 |
| 保存运行状态 | [代码事实] 声明 6 个字段或属性；具体读写见成员表 |
| 数学计算 | [代码事实] 不是主要数学计算类型 |
| 直接写关节 | [代码事实] 否；输出数据或验证结果交给控制器 |
| 可独立测试性 | [工程推断] 纯数据/纯函数比例较高，可用单元测试直接构造 |

### `ValidationRow`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `ValidationRow` |
| 所在文件 | `Scripts/Demos/Transfer/Procedural/Diagnostics/ProceduralInlinePlannerValidation.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | 无显式声明 |
| partial | 否 |
| Godot 节点类型 | 不是 Godot 节点类型 |
| 生命周期 | 无 Godot 生命周期覆写，按构造/调用者控制 |
| 主要职责 | [代码事实] 验证/诊断类型，驱动目标场景并收集可判定结果。 |
| 创建方式 | [代码事实] 由构造函数、静态工厂或包含类型创建 |
| 保存运行状态 | [代码事实] 声明 10 个字段或属性；具体读写见成员表 |
| 数学计算 | [代码事实] 不是主要数学计算类型 |
| 直接写关节 | [代码事实] 否；输出数据或验证结果交给控制器 |
| 可独立测试性 | [工程推断] 纯数据/纯函数比例较高，可用单元测试直接构造 |

## 6. 继承、组合和引用关系

- [代码事实] `ProceduralInlinePlannerValidation` 继承或实现 `Node`。
- [代码事实] `Scenario` 没有显式基类或接口。
- [代码事实] `BoundaryMetrics` 没有显式基类或接口。
- [代码事实] `RadialMobilityMetrics` 没有显式基类或接口。
- [代码事实] `ValidationRow` 没有显式基类或接口。
- [代码事实] 字段/属性直接持有或暴露的项目类型包括：`ProceduralInlinePlannerBaselineProbe.ProbeResult`、`ProceduralTransferController.InlinePlannerMode`。
- [代码事实] 方法中显式创建：`InvalidOperationException`、`MissingFieldException`、`MissingMethodException`、`UTF8Encoding`、`ValidationRow`。
- [工程推断] 此文件通过参数、返回值或字段与主控制器协作；组合关系与继承关系需要分开理解。

## 7. 字段、属性、事件与常量

| 名称 | 类型 | 种类/可见性 | 默认值 | 作用 | 谁读取 | 谁写入 | 生命周期 |
|---|---|---|---|---|---|---|---|
| `DemoScenePath` | `string` | `constant` / `private` | `"res://PRRR_Arm/Procedural_transfer_Demo/procedural_transfer_demo.tscn"` | [代码事实] 保存 `DemoScenePath` 对应的配置、结构化结果或运行数据。 | `ProceduralInlinePlannerValidation._Ready@L43` | [待确认] 静态扫描未定位 | 编译期常量 |
| `OutputPath` | `string` | `constant` / `private` | `"res://output/inline_planner/validation_results.csv"` | [代码事实] 保存 `OutputPath` 对应的配置、结构化结果或运行数据。 | `ProceduralInlinePlannerValidation._Ready@L43, ProceduralInlinePlannerValidation.SaveCsv@L539` | [待确认] 静态扫描未定位 | 编译期常量 |
| `PrivateInstance` | `BindingFlags` | `field` / `private` | `BindingFlags.Instance \| BindingFlags.NonPublic` | [代码事实] 保存 `PrivateInstance` 对应的配置、结构化结果或运行数据。 | `ProceduralInlinePlannerValidation.RequireMethod@L721` | [待确认] 静态扫描未定位 | 对象实例生命周期 |
| `_scenarios` | `Scenario[]` | `field` / `private` | `{         new("center_right", 0, 500, 0, 180, 180),         new("center_top", 1, 480, 0, 180, 180),…` | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `ProceduralInlinePlannerValidation._Ready@L43` | [待确认] 静态扫描未定位 | 节点或对象实例运行期 |
| `Name` | `string` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `Name` 对应的配置、结构化结果或运行数据。 | `ProceduralInlinePlannerValidation.ValidateProblemStationImprovement@L517, Scenario.Scenario@L738, ValidationRow.ToLogLine@L814, ValidationRow.ToCsv@L843` | `Scenario.Scenario@L738` | 对象实例生命周期 |
| `Side` | `int` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `Side` 对应的配置、结构化结果或运行数据。 | `ProceduralInlinePlannerValidation.EvaluateScenario@L100, ProceduralInlinePlannerValidation.SetControllerScenario@L211, Scenario.Scenario@L738, ValidationRow.ToCsv@L843` | `ProceduralInlinePlannerValidation.EvaluateScenario@L100, Scenario.Scenario@L738` | 对象实例生命周期 |
| `AxisDistance` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `AxisDistance` 对应的配置、结构化结果或运行数据。 | `ProceduralInlinePlannerValidation.EvaluateScenario@L100, ProceduralInlinePlannerValidation.SetControllerScenario@L211, Scenario.Scenario@L738, ValidationRow.ToCsv@L843` | `ProceduralInlinePlannerValidation.EvaluateScenario@L100, Scenario.Scenario@L738` | 对象实例生命周期 |
| `Offset` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `Offset` 对应的配置、结构化结果或运行数据。 | `ProceduralInlinePlannerValidation.EvaluateScenario@L100, ProceduralInlinePlannerValidation.SetControllerScenario@L211, Scenario.Scenario@L738, ValidationRow.ToCsv@L843` | `Scenario.Scenario@L738` | 对象实例生命周期 |
| `InlineStroke` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `InlineStroke` 对应的配置、结构化结果或运行数据。 | `ProceduralInlinePlannerValidation.EvaluateScenario@L100, ProceduralInlinePlannerValidation.SetControllerScenario@L211, Scenario.Scenario@L738, ValidationRow.ToCsv@L843` | `ProceduralInlinePlannerValidation.EvaluateScenario@L100, Scenario.Scenario@L738` | 对象实例生命周期 |
| `HomeRadius` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `HomeRadius` 对应的配置、结构化结果或运行数据。 | `ProceduralInlinePlannerValidation.EvaluateScenario@L100, ProceduralInlinePlannerValidation.SetControllerScenario@L211, Scenario.Scenario@L738` | `ProceduralInlinePlannerValidation.EvaluateScenario@L100, ProceduralInlinePlannerValidation.SetControllerScenario@L211, Scenario.Scenario@L738` | 对象实例生命周期 |
| `ExpectOptimizedFallback` | `bool` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `ExpectOptimizedFallback` 对应的配置、结构化结果或运行数据。 | `ProceduralInlinePlannerValidation.EvaluateScenario@L100, Scenario.Scenario@L738` | `Scenario.Scenario@L738` | 对象实例生命周期 |
| `AllowSingleInflection` | `bool` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `AllowSingleInflection` 对应的配置、结构化结果或运行数据。 | `ProceduralInlinePlannerValidation.EvaluateScenario@L100, Scenario.Scenario@L738` | `Scenario.Scenario@L738` | 对象实例生命周期 |
| `MaximumPositionGap` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存场景坐标或计算得到的位置。 | `ProceduralInlinePlannerValidation.EvaluateScenario@L100, ProceduralInlinePlannerValidation.EvaluateBoundaries@L230, ValidationRow.ToCsv@L843` | `ProceduralInlinePlannerValidation.EvaluateBoundaries@L230` | 对象实例生命周期 |
| `MaximumTangentErrorDeg` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存失败原因或诊断文本，供停止流程和测试断言读取。 | `ProceduralInlinePlannerValidation.EvaluateScenario@L100, ProceduralInlinePlannerValidation.EvaluateBoundaries@L230, ProceduralInlinePlannerValidation.EvaluateRadialDirectionalMobi…` | `ProceduralInlinePlannerValidation.EvaluateBoundaries@L230, ProceduralInlinePlannerValidation.EvaluateRadialDirectionalMobility@L325` | 对象实例生命周期 |
| `MaximumEndpointCurvature` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `MaximumEndpointCurvature` 对应的配置、结构化结果或运行数据。 | `ProceduralInlinePlannerValidation.EvaluateScenario@L100, ProceduralInlinePlannerValidation.EvaluateBoundaries@L230, ValidationRow.ToCsv@L843` | `ProceduralInlinePlannerValidation.EvaluateBoundaries@L230` | 对象实例生命周期 |
| `MaximumToolTangentMismatchDeg` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `MaximumToolTangentMismatchDeg` 对应的配置、结构化结果或运行数据。 | `ProceduralInlinePlannerValidation.EvaluateScenario@L100, ProceduralInlinePlannerValidation.EvaluateBoundaries@L230, ProceduralInlinePlannerValidation.ValidateOrientationModes@L468…` | `ProceduralInlinePlannerValidation.EvaluateBoundaries@L230` | 对象实例生命周期 |
| `SelfIntersects` | `bool` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `SelfIntersects` 对应的配置、结构化结果或运行数据。 | `ProceduralInlinePlannerValidation.EvaluateScenario@L100, ProceduralInlinePlannerValidation.EvaluateBoundaries@L230, ValidationRow.ToCsv@L843` | `ProceduralInlinePlannerValidation.EvaluateBoundaries@L230` | 对象实例生命周期 |
| `MonotonicTowardStation` | `bool` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `MonotonicTowardStation` 对应的配置、结构化结果或运行数据。 | `ProceduralInlinePlannerValidation.EvaluateScenario@L100, ProceduralInlinePlannerValidation.EvaluateBoundaries@L230, ValidationRow.ToCsv@L843` | `ProceduralInlinePlannerValidation.EvaluateBoundaries@L230` | 对象实例生命周期 |
| `HasAnalyticRadialSegment` | `bool` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `HasAnalyticRadialSegment` 对应的配置、结构化结果或运行数据。 | `ProceduralInlinePlannerValidation.EvaluateScenario@L100, ProceduralInlinePlannerValidation.EvaluateRadialDirectionalMobility@L325` | `ProceduralInlinePlannerValidation.EvaluateRadialDirectionalMobility@L325` | 对象实例生命周期 |
| `MinimumDirectionalGain` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `MinimumDirectionalGain` 对应的配置、结构化结果或运行数据。 | `ProceduralInlinePlannerValidation.EvaluateScenario@L100, ProceduralInlinePlannerValidation.EvaluateRadialDirectionalMobility@L325, ValidationRow.ToLogLine@L814, ValidationRow.ToCs…` | `ProceduralInlinePlannerValidation.EvaluateRadialDirectionalMobility@L325` | 对象实例生命周期 |
| `MaximumTangentErrorDeg` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存失败原因或诊断文本，供停止流程和测试断言读取。 | `ProceduralInlinePlannerValidation.EvaluateScenario@L100, ProceduralInlinePlannerValidation.EvaluateBoundaries@L230, ProceduralInlinePlannerValidation.EvaluateRadialDirectionalMobi…` | `ProceduralInlinePlannerValidation.EvaluateBoundaries@L230, ProceduralInlinePlannerValidation.EvaluateRadialDirectionalMobility@L325` | 对象实例生命周期 |
| `MaximumJointRatioError` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存失败原因或诊断文本，供停止流程和测试断言读取。 | `ProceduralInlinePlannerValidation.EvaluateScenario@L100, ProceduralInlinePlannerValidation.EvaluateRadialDirectionalMobility@L325, ValidationRow.ToCsv@L843` | `ProceduralInlinePlannerValidation.EvaluateRadialDirectionalMobility@L325` | 对象实例生命周期 |
| `MaximumJointRateAt500DegPerSecond` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `MaximumJointRateAt500DegPerSecond` 对应的配置、结构化结果或运行数据。 | `ProceduralInlinePlannerValidation.EvaluateRadialDirectionalMobility@L325, ValidationRow.ToLogLine@L814, ValidationRow.ToCsv@L843` | `ProceduralInlinePlannerValidation.EvaluateRadialDirectionalMobility@L325` | 对象实例生命周期 |
| `MaximumJointRateAt1200DegPerSecond` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `MaximumJointRateAt1200DegPerSecond` 对应的配置、结构化结果或运行数据。 | `ProceduralInlinePlannerValidation.EvaluateRadialDirectionalMobility@L325, ValidationRow.ToCsv@L843` | `ProceduralInlinePlannerValidation.EvaluateRadialDirectionalMobility@L325` | 对象实例生命周期 |
| `Scenario` | `Scenario` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `Scenario` 对应的配置、结构化结果或运行数据。 | `ProceduralInlinePlannerValidation._Ready@L43, ProceduralInlinePlannerValidation.ValidateModeSwitchReproducibility@L430, ProceduralInlinePlannerValidation.ValidateOrientationModes@…` | `ValidationRow.ValidationRow@L792` | 对象实例生命周期 |
| `Mode` | `ProceduralTransferController.InlinePlannerMode` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `Mode` 对应的配置、结构化结果或运行数据。 | `ProceduralInlinePlannerValidation.EvaluateScenario@L100, ProceduralInlinePlannerValidation.ValidateProblemStationImprovement@L517, ValidationRow.ValidationRow@L792, ValidationRow.…` | `ProceduralInlinePlannerValidation.EvaluateScenario@L100, ValidationRow.ValidationRow@L792` | 对象实例生命周期 |
| `Probe` | `ProceduralInlinePlannerBaselineProbe.ProbeResult` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `Probe` 对应的配置、结构化结果或运行数据。 | `ProceduralInlinePlannerValidation.ValidateModeSwitchReproducibility@L430, ProceduralInlinePlannerValidation.ValidateOrientationModes@L468, ProceduralInlinePlannerValidation.Valida…` | `ValidationRow.ValidationRow@L792` | 对象实例生命周期 |
| `Boundary` | `BoundaryMetrics` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `Boundary` 对应的配置、结构化结果或运行数据。 | `ProceduralInlinePlannerValidation.ValidateOrientationModes@L468, ValidationRow.ValidationRow@L792, ValidationRow.ToLogLine@L814, ValidationRow.ToCsv@L843` | `ValidationRow.ValidationRow@L792` | 对象实例生命周期 |
| `RadialMobility` | `RadialMobilityMetrics` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `RadialMobility` 对应的配置、结构化结果或运行数据。 | `ValidationRow.ValidationRow@L792, ValidationRow.ToLogLine@L814, ValidationRow.ToCsv@L843` | `ValidationRow.ValidationRow@L792` | 对象实例生命周期 |
| `UsedFallback` | `bool` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `UsedFallback` 对应的配置、结构化结果或运行数据。 | `ValidationRow.ValidationRow@L792, ValidationRow.ToLogLine@L814, ValidationRow.ToCsv@L843` | `ValidationRow.ValidationRow@L792` | 对象实例生命周期 |
| `PlannerIkReachMargin` | `float` | `field` / `public` | 未显式初始化 | [代码事实] 数值容差/安全边界，用于把浮点误差与真实违规区分开。 | `ValidationRow.ValidationRow@L792, ValidationRow.ToLogLine@L814, ValidationRow.ToCsv@L843` | `ValidationRow.ValidationRow@L792` | 对象实例生命周期 |
| `Orientation` | `string` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `Orientation` 对应的配置、结构化结果或运行数据。 | `ValidationRow.ValidationRow@L792, ValidationRow.ToLogLine@L814, ValidationRow.ToCsv@L843` | `ValidationRow.ValidationRow@L792` | 对象实例生命周期 |
| `Failures` | `List<string>` | `field` / `public` | 未显式初始化 | [代码事实] 保存 `Failures` 对应的配置、结构化结果或运行数据。 | `ProceduralInlinePlannerValidation.ValidateModeSwitchReproducibility@L430, ProceduralInlinePlannerValidation.ValidateOrientationModes@L468, ProceduralInlinePlannerValidation.Valida…` | `ValidationRow.ValidationRow@L792` | 对象实例生命周期 |
| `Passed` | `bool` | `property` / `public` | `Failures.Count == 0` | [代码事实] 保存 `Passed` 对应的配置、结构化结果或运行数据。 | `ProceduralInlinePlannerValidation._Ready@L43, ValidationRow.ToLogLine@L814, ValidationRow.ToCsv@L843` | [待确认] 静态扫描未定位 | 对象实例生命周期 |

## 8. 方法索引

| 方法 | 行号 | 访问/实例性 | 返回值 | 主要作用 |
|---|---:|---|---|---|
| `public override async void _Ready()` | 43-92 | `public` / instance | `void` | [代码事实] 解析场景绑定、校验配置并建立初始运行状态。 |
| `private async Task ProcessFrames(int count)` | 94-98 | `private` / instance | `Task` | [代码事实] 实现 `ProcessFrames` 对应的局部计算、状态转换或辅助操作。 |
| `private static ValidationRow EvaluateScenario( ProceduralTransferController controller, Scenario scenario, ProceduralTransferController.InlinePlannerMode mode)` | 100-209 | `private` / static | `ValidationRow` | [代码事实] 实现 `EvaluateScenario` 对应的局部计算、状态转换或辅助操作。 |
| `private static void SetControllerScenario( ProceduralTransferController controller, Scenario scenario, ProceduralTransferController.InlinePlannerMode mode)` | 211-228 | `private` / static | `void` | [代码事实] 更新配置或运行状态，并同步必要的派生显示/缓存。 |
| `private static BoundaryMetrics EvaluateBoundaries( ProceduralTransferController controller)` | 230-323 | `private` / static | `BoundaryMetrics` | [代码事实] 实现 `EvaluateBoundaries` 对应的局部计算、状态转换或辅助操作。 |
| `private static RadialMobilityMetrics EvaluateRadialDirectionalMobility( ProceduralTransferController controller)` | 325-428 | `private` / static | `RadialMobilityMetrics` | [代码事实] 实现 `EvaluateRadialDirectionalMobility` 对应的局部计算、状态转换或辅助操作。 |
| `private static void ValidateModeSwitchReproducibility( ProceduralTransferController controller, List<ValidationRow> rows)` | 430-466 | `private` / static | `void` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| `private static void ValidateOrientationModes( ProceduralTransferController controller, List<ValidationRow> rows)` | 468-515 | `private` / static | `void` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| `private static void ValidateProblemStationImprovement( List<ValidationRow> rows)` | 517-537 | `private` / static | `void` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| `private static void SaveCsv(List<ValidationRow> rows)` | 539-555 | `private` / static | `void` | [代码事实] 把诊断或运行结果序列化到输出介质。 |
| `private static Vector2 QuinticPoint( Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4, Vector2 p5, float t)` | 557-575 | `private` / static | `Vector2` | [代码事实] 实现 `QuinticPoint` 对应的局部计算、状态转换或辅助操作。 |
| `private static Vector2 QuinticDerivative( Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4, Vector2 p5, float t)` | 577-595 | `private` / static | `Vector2` | [代码事实] 实现 `QuinticDerivative` 对应的局部计算、状态转换或辅助操作。 |
| `private static Vector2 QuinticSecondDerivative( Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4, Vector2 p5, float t)` | 597-612 | `private` / static | `Vector2` | [代码事实] 实现 `QuinticSecondDerivative` 对应的局部计算、状态转换或辅助操作。 |
| `private static float Curvature(Vector2 derivative, Vector2 secondDerivative)` | 614-620 | `private` / static | `float` | [代码事实] 实现 `Curvature` 对应的局部计算、状态转换或辅助操作。 |
| `private static bool PolylineSelfIntersects(Vector2[] points)` | 622-636 | `private` / static | `bool` | [代码事实] 实现 `PolylineSelfIntersects` 对应的局部计算、状态转换或辅助操作。 |
| `private static bool SegmentsIntersectStrict(Vector2 a, Vector2 b, Vector2 c, Vector2 d)` | 638-646 | `private` / static | `bool` | [代码事实] 实现 `SegmentsIntersectStrict` 对应的局部计算、状态转换或辅助操作。 |
| `private static float Cross(Vector2 a, Vector2 b)` | 648-651 | `private` / static | `float` | [代码事实] 实现 `Cross` 对应的局部计算、状态转换或辅助操作。 |
| `private static float AngleDelta(float from, float to)` | 653-656 | `private` / static | `float` | [代码事实] 实现 `AngleDelta` 对应的局部计算、状态转换或辅助操作。 |
| `private static string SideName(int side)` | 658-668 | `private` / static | `string` | [代码事实] 实现 `SideName` 对应的局部计算、状态转换或辅助操作。 |
| `private static object SegmentField(object segment, string name)` | 670-673 | `private` / static | `object` | [代码事实] 实现 `SegmentField` 对应的局部计算、状态转换或辅助操作。 |
| `private static Vector2 SegmentVector(object segment, string name)` | 675-678 | `private` / static | `Vector2` | [代码事实] 实现 `SegmentVector` 对应的局部计算、状态转换或辅助操作。 |
| `private static Vector2 InvokeSegmentPosition( ProceduralTransferController controller, MethodInfo method, object segment, float t)` | 680-687 | `private` / static | `Vector2` | [代码事实] 实现 `InvokeSegmentPosition` 对应的局部计算、状态转换或辅助操作。 |
| `private static T GetField<T>(object instance, string name)` | 689-692 | `private` / static | `T` | [代码事实] 根据标识、几何或缓存取得目标对象或计算值。 |
| `private static float GetSelectedPlannerMetric(object controller, string name)` | 694-701 | `private` / static | `float` | [代码事实] 根据标识、几何或缓存取得目标对象或计算值。 |
| `private static void SetField(object instance, string name, object value)` | 703-709 | `private` / static | `void` | [代码事实] 更新配置或运行状态，并同步必要的派生显示/缓存。 |
| `private static FieldInfo RequireField(Type type, string name)` | 711-719 | `private` / static | `FieldInfo` | [代码事实] 实现 `RequireField` 对应的局部计算、状态转换或辅助操作。 |
| `private static MethodInfo RequireMethod(Type type, string name)` | 721-725 | `private` / static | `MethodInfo` | [代码事实] 实现 `RequireMethod` 对应的局部计算、状态转换或辅助操作。 |
| `public Scenario( string name, int side, float axisDistance, float offset, float inlineStroke, float homeRadius, bool expectOptimizedFallback = false, bool allowSingleInflection = false)` | 738-756 | `public` / instance | `(constructor)` | [代码事实] 实现 `Scenario` 对应的局部计算、状态转换或辅助操作。 |
| `public ValidationRow( Scenario scenario, ProceduralTransferController.InlinePlannerMode mode, ProceduralInlinePlannerBaselineProbe.ProbeResult probe, BoundaryMetrics boundary, RadialMobilityMetrics radialMobility, bool usedFallback, float plannerIkReachMargin, string orientation, List<string> failures)` | 792-812 | `public` / instance | `(constructor)` | [代码事实] 实现 `ValidationRow` 对应的局部计算、状态转换或辅助操作。 |
| `public string ToLogLine()` | 814-841 | `public` / instance | `string` | [代码事实] 在坐标、角度或表示形式之间转换。 |
| `public string ToCsv()` | 843-877 | `public` / instance | `string` | [代码事实] 在坐标、角度或表示形式之间转换。 |
| `private static string Number(float value)` | 879-882 | `private` / static | `string` | [代码事实] 实现 `Number` 对应的局部计算、状态转换或辅助操作。 |
| `private static string Csv(string value)` | 884-887 | `private` / static | `string` | [代码事实] 实现 `Csv` 对应的局部计算、状态转换或辅助操作。 |

## 9. 逐段代码说明

以下逻辑块均基于当前工作区真实行号；单块不超过 12 个物理行。纯空行和单独花括号并入相邻说明。

### 文件级声明与成员

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1-10 | `using Godot; / using System; / …` | [代码事实] 引入本块所需命名空间。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 11-12 | `public partial class ProceduralInlinePlannerValidation : Node` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 13-14 | `private const string DemoScenePath = / "res://PRRR_Arm/Procedural_transfer_Demo/procedural_transfer_demo.tscn";` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 15-16 | `private const string OutputPath = / "res://output/inline_planner/validation_results.csv";` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 17-19 | `private static readonly BindingFlags PrivateInstance = / BindingFlags.Instance \| BindingFlags.NonPublic;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 20-31 | `private readonly Scenario[] _scenarios = / new("center_right", 0, 500, 0, 180, 180), / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 32-42 | `new("bottom_positive_preset", 3, 500, 140, 145, 180), / new("bottom_negative", 3, 500, -140, 145, 180), / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 727-728 | `private readonly struct Scenario` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 729-729 | `public readonly string Name;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 730-730 | `public readonly int Side;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 731-731 | `public readonly float AxisDistance;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 732-732 | `public readonly float Offset;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 733-733 | `public readonly float InlineStroke;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 734-734 | `public readonly float HomeRadius;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 735-735 | `public readonly bool ExpectOptimizedFallback;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 736-737 | `public readonly bool AllowSingleInflection;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 759-760 | `private struct BoundaryMetrics` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 761-761 | `public float MaximumPositionGap;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 762-762 | `public float MaximumTangentErrorDeg;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 763-763 | `public float MaximumEndpointCurvature;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 764-764 | `public float MaximumToolTangentMismatchDeg;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 765-765 | `public bool SelfIntersects;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 766-768 | `public bool MonotonicTowardStation;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 769-770 | `private struct RadialMobilityMetrics` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 771-771 | `public bool HasAnalyticRadialSegment;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 772-772 | `public float MinimumDirectionalGain;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 773-773 | `public float MaximumTangentErrorDeg;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 774-774 | `public float MaximumJointRatioError;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 775-775 | `public float MaximumJointRateAt500DegPerSecond;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 776-778 | `public float MaximumJointRateAt1200DegPerSecond;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 779-780 | `private sealed class ValidationRow` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 781-781 | `public readonly Scenario Scenario;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 782-782 | `public readonly ProceduralTransferController.InlinePlannerMode Mode;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 783-783 | `public readonly ProceduralInlinePlannerBaselineProbe.ProbeResult Probe;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 784-784 | `public readonly BoundaryMetrics Boundary;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 785-785 | `public readonly RadialMobilityMetrics RadialMobility;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 786-786 | `public readonly bool UsedFallback;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 787-787 | `public readonly float PlannerIkReachMargin;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 788-788 | `public readonly string Orientation;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 789-789 | `public readonly List<string> Failures;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 790-791 | `public bool Passed => Failures.Count == 0;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public override async void _Ready()`

| 项目 | 内容 |
|---|---|
| 方法名 | `_Ready` |
| 行号 | `ProceduralInlinePlannerValidation.cs:L43-L92` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 解析场景绑定、校验配置并建立初始运行状态。 |
| 前置条件 | [场景事实] 节点已进入相应 Godot 生命周期；Export NodePath/Resource 由场景提供。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `failed` |
| 调用的方法 | [代码事实] `GD.Load<PackedScene>, packed.Instantiate<ProceduralTransferController>, AddChild, ProcessFrames, rows.Add, EvaluateScenario, ValidateModeSwitchReproducibility, ValidateOrientationModes, ValidateProblemStationImprovement, SaveCsv, GD.Print, row.ToLogLine, ProjectSettings.GlobalizePath, GetTree().Quit, GetTree, GD.PrintErr` |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 包含 `throw` 路径。 |
| 机械含义 | [代码事实] 把工位 Marker/方向转换为可执行或可视的搬运路径。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 43-49 | `public override async void _Ready() / try / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 51-54 | `ProceduralTransferController controller = / packed.Instantiate<ProceduralTransferController>(); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 56-67 | `List<ValidationRow> rows = new(); / foreach (Scenario scenario in _scenarios) / …` | [代码事实] 遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 69-72 | `ValidateModeSwitchReproducibility(controller, rows); / ValidateOrientationModes(controller, rows); / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 74-80 | `int failed = 0; / foreach (ValidationRow row in rows) / …` | [代码事实] 检查条件并选择失败或分支路径；遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 82-92 | `GD.Print( / $"[InlinePlannerValidation] COMPLETE rows={rows.Count}, failed={failed}, " + / …` | [代码事实] 结束节点或 headless 进程；计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `private async Task ProcessFrames(int count)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ProcessFrames` |
| 行号 | `ProceduralInlinePlannerValidation.cs:L94-L98` |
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
| 94-98 | `private async Task ProcessFrames(int count) / for (int i = 0; i < count; i++) / …` | [代码事实] 遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `private static ValidationRow EvaluateScenario( ProceduralTransferController controller, Scenario scenario, ProceduralTransferController.InlinePlannerMode mode)`

| 项目 | 内容 |
|---|---|
| 方法名 | `EvaluateScenario` |
| 行号 | `ProceduralInlinePlannerValidation.cs:L100-L209` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `ValidationRow` |
| 参数 | `ProceduralTransferController controller`<br>`Scenario scenario`<br>`ProceduralTransferController.InlinePlannerMode mode` |
| 主要作用 | [代码事实] 实现 `EvaluateScenario` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `ValidationRow` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `probe.Mode, probe.Side, probe.AxisDistance, probe.LateralOffset, probe.InlineStroke, probe.HomeRadius` |
| 调用的方法 | [代码事实] `SetControllerScenario, ProceduralInlinePlannerBaselineProbe.Evaluate, mode.ToString, SideName, EvaluateBoundaries, EvaluateRadialDirectionalMobility, GetField<bool>, GetSelectedPlannerMetric, Mathf.Abs, failures.Add, controller.OptimizedTransitionOrientation.ToString` |
| 被谁调用 | [代码事实] `ProceduralInlinePlannerValidation._Ready@L43, ProceduralInlinePlannerValidation.ValidateModeSwitchReproducibility@L430, ProceduralInlinePlannerValidation.ValidateOrientationModes@L468` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 100-111 | `private static ValidationRow EvaluateScenario( / ProceduralTransferController controller, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 112-123 | `probe.InlineStroke = scenario.InlineStroke; / probe.HomeRadius = scenario.HomeRadius; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 124-126 | `mode == ProceduralTransferController.InlinePlannerMode.TangentIntersectionOptimized && / scenario.ExpectOptimizedFallback; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 128-139 | `if (probe.UnreachableSampleCount != 0) / failures.Add($"unreachable={probe.UnreachableSampleCount}"); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 140-151 | `failures.Add( / $"radialDirectionalGain={radialMobility.MinimumDirectionalGain:F2}px/rad"); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 152-163 | `failures.Add( / $"radialJointRatioError={radialMobility.MaximumJointRatioError:F6}"); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 164-175 | `if (!centered && probe.SegmentCount != 3) / failures.Add($"offsetSegments={probe.SegmentCount}"); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 176-187 | `probe.InflectionCount > (scenario.AllowSingleInflection ? 1 : 0)) / failures.Add($"optimizedInflections={probe.InflectionCount}"); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 188-195 | `!usedFallback && / controller.OptimizedTransitionOrientation == / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 197-208 | `return new ValidationRow( / scenario, / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 209-209 | `结构边界` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private static void SetControllerScenario( ProceduralTransferController controller, Scenario scenario, ProceduralTransferController.InlinePlannerMode mode)`

| 项目 | 内容 |
|---|---|
| 方法名 | `SetControllerScenario` |
| 行号 | `ProceduralInlinePlannerValidation.cs:L211-L228` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `void` |
| 参数 | `ProceduralTransferController controller`<br>`Scenario scenario`<br>`ProceduralTransferController.InlinePlannerMode mode` |
| 主要作用 | [代码事实] 更新配置或运行状态，并同步必要的派生显示/缓存。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 目标对象或运行缓存被同步到输入对应状态。 |
| 修改的状态 | [代码事实] `controller.InlinePlanner, controller.HomeRadius` |
| 调用的方法 | [代码事实] `SetField, RequireMethod(typeof(ProceduralTransferController), "ClampStationParameters")             .Invoke, RequireMethod, RequireMethod(typeof(ProceduralTransferController), "BuildPath")             .Invoke, RequireMethod(typeof(ProceduralTransferController), "ApplyHomePose")             .Invoke` |
| 被谁调用 | [代码事实] `ProceduralInlinePlannerValidation.EvaluateScenario@L100` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 211-222 | `private static void SetControllerScenario( / ProceduralTransferController controller, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 223-228 | `.Invoke(controller, null); / RequireMethod(typeof(ProceduralTransferController), "BuildPath") / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private static BoundaryMetrics EvaluateBoundaries( ProceduralTransferController controller)`

| 项目 | 内容 |
|---|---|
| 方法名 | `EvaluateBoundaries` |
| 行号 | `ProceduralInlinePlannerValidation.cs:L230-L323` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `BoundaryMetrics` |
| 参数 | `ProceduralTransferController controller` |
| 主要作用 | [代码事实] 实现 `EvaluateBoundaries` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `BoundaryMetrics` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `MonotonicTowardStation, metrics.MaximumPositionGap, metrics.MaximumTangentErrorDeg, metrics.MaximumEndpointCurvature, points[0], metrics.MaximumToolTangentMismatchDeg, metrics.MonotonicTowardStation, previousAxis, points[step], metrics.SelfIntersects, i, step` |
| 调用的方法 | [代码事实] `GetField<IList>, GetField<Vector2>, RequireMethod, SegmentVector, Mathf.Max, previousEnd.DistanceTo, SegmentField(segment, "Kind").ToString, SegmentField, QuinticDerivative, (SegmentVector(segments[i - 1], "B") -                    SegmentVector(segments[i - 1], "A")).Normalized, startDerivative.Normalized, (SegmentVector(segments[i + 1], "B") -                    SegmentVector(segments[i + 1], "A")).Normalized, endDerivative.Normalized, Mathf.Abs, Mathf.RadToDeg, AngleDelta, startDirection.Angle, startDerivative.Angle, endDirection.Angle, endDerivative.Angle, QuinticSecondDerivative, Curvature, p0.Dot, QuinticPoint, sampleSegment.Invoke, RequireField(                     poseSample.GetType(),                     "Angle").GetValue, RequireField, poseSample.GetType, derivative.Angle, point.Dot, PolylineSelfIntersects` |
| 被谁调用 | [代码事实] `ProceduralInlinePlannerValidation.EvaluateScenario@L100` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 230-241 | `private static BoundaryMetrics EvaluateBoundaries( / ProceduralTransferController controller) / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 243-250 | `for (int i = 1; i < segments.Count; i++) / Vector2 previousEnd = SegmentVector(segments[i - 1], "B"); / …` | [代码事实] 遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 252-257 | `for (int i = 0; i < segments.Count; i++) / object segment = segments[i]; / …` | [代码事实] 检查条件并选择失败或分支路径；遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 259-270 | `Vector2 p0 = SegmentVector(segment, "A"); / Vector2 p1 = SegmentVector(segment, "Control1"); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 271-282 | `Vector2 endDirection = i + 1 < segments.Count / ? (SegmentVector(segments[i + 1], "B") - / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 284-291 | `Vector2 startSecond = QuinticSecondDerivative(p0, p1, p2, p3, p4, p5, 0f); / Vector2 endSecond = QuinticSecondDerivative(p0, p1, p2, p3, p4, p5, 1f);…` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 293-304 | `const int steps = 256; / Vector2[] points = new Vector2[steps + 1]; / …` | [代码事实] 遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 305-316 | `float toolAngle = (float)RequireField( / poseSample.GetType(), / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 317-320 | `metrics.SelfIntersects \|= PolylineSelfIntersects(points);` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 322-323 | `return metrics;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static RadialMobilityMetrics EvaluateRadialDirectionalMobility( ProceduralTransferController controller)`

| 项目 | 内容 |
|---|---|
| 方法名 | `EvaluateRadialDirectionalMobility` |
| 行号 | `ProceduralInlinePlannerValidation.cs:L325-L428` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `RadialMobilityMetrics` |
| 参数 | `ProceduralTransferController controller` |
| 主要作用 | [代码事实] 实现 `EvaluateRadialDirectionalMobility` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `RadialMobilityMetrics` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `MinimumDirectionalGain, metrics.HasAnalyticRadialSegment, metrics.MaximumJointRatioError, metrics.MinimumDirectionalGain, metrics.MaximumTangentErrorDeg, metrics.MaximumJointRateAt500DegPerSecond, metrics.MaximumJointRateAt1200DegPerSecond, i` |
| 调用的方法 | [代码事实] `GetField<IList>, RequireMethod, SegmentField(segment, "Kind").ToString, SegmentField, Mathf.Abs, Mathf.Max, InvokeSegmentPosition, (end - start).Normalized, Mathf.Min, derivativeByRadialParameter.Length, Mathf.RadToDeg, AngleDelta, radialDirection.Angle, derivativeByRadialParameter.Angle` |
| 被谁调用 | [代码事实] `ProceduralInlinePlannerValidation.EvaluateScenario@L100` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 325-336 | `private static RadialMobilityMetrics EvaluateRadialDirectionalMobility( / ProceduralTransferController controller) / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 337-342 | `foreach (object segment in segments) / string kind = SegmentField(segment, "Kind").ToString(); / …` | [代码事实] 检查条件并选择失败或分支路径；遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 344-352 | `float j2A = (float)SegmentField(segment, "J2A"); / float j3A = (float)SegmentField(segment, "J3A"); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 354-359 | `metrics.HasAnalyticRadialSegment = true; / float j3Ratio = (j3B - j3A) / radialParameterSpan; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 361-372 | `Vector2 start = InvokeSegmentPosition( / controller, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 373-382 | `const float differenceStep = 0.01f; / for (int i = 0; i <= steps; i++) / …` | [代码事实] 检查条件并选择失败或分支路径；遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 384-395 | `Vector2 before = InvokeSegmentPosition( / controller, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 396-407 | `derivativeByT / radialParameterSpan; / float directionalGain = derivativeByRadialParameter.Length(); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 408-419 | `float maximumRatio = Mathf.Max( / 1f, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 420-423 | `maximumRatio * 1200f / / Mathf.Max(metrics.MinimumDirectionalGain, 0.001f)); / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 425-428 | `if (!metrics.HasAnalyticRadialSegment) / metrics.MinimumDirectionalGain = float.NaN; / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |

### `private static void ValidateModeSwitchReproducibility( ProceduralTransferController controller, List<ValidationRow> rows)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ValidateModeSwitchReproducibility` |
| 行号 | `ProceduralInlinePlannerValidation.cs:L430-L466` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `void` |
| 参数 | `ProceduralTransferController controller`<br>`List<ValidationRow> rows` |
| 主要作用 | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `EvaluateScenario, Mathf.Abs, secondLegacy.Failures.Add, rows.Add` |
| 被谁调用 | [代码事实] `ProceduralInlinePlannerValidation._Ready@L43` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 把工位 Marker/方向转换为可执行或可视的搬运路径。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 430-441 | `private static void ValidateModeSwitchReproducibility( / ProceduralTransferController controller, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 442-453 | `controller, / problem, / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 454-461 | `firstLegacy.Probe.TotalPathLength - / secondLegacy.Probe.TotalPathLength) > 0.01f \|\| / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 463-466 | `rows.Add(firstLegacy); / rows.Add(optimized); / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private static void ValidateOrientationModes( ProceduralTransferController controller, List<ValidationRow> rows)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ValidateOrientationModes` |
| 行号 | `ProceduralInlinePlannerValidation.cs:L468-L515` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `void` |
| 参数 | `ProceduralTransferController controller`<br>`List<ValidationRow> rows` |
| 主要作用 | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `controller.OptimizedTransitionOrientation` |
| 调用的方法 | [代码事实] `EvaluateScenario, tangent.Failures.Add, rows.Add` |
| 被谁调用 | [代码事实] `ProceduralInlinePlannerValidation._Ready@L43` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 468-479 | `private static void ValidateOrientationModes( / ProceduralTransferController controller, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 480-484 | `ProceduralTransferController.TransitionOrientationMode.LegacySmoothStep; / ValidationRow smooth = EvaluateScenario( / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 486-497 | `Scenario tangentScenario = new( / "orientation_follow_tangent", / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 498-509 | `ProceduralTransferController.InlinePlannerMode.TangentIntersectionOptimized); / if (tangent.Boundary.MaximumToolTangentMismatchDeg > / …` | [代码事实] 检查条件并选择失败或分支路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 510-515 | `tangent.Failures.Add("tangentOrientationJointStepRegression"); / rows.Add(smooth); / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private static void ValidateProblemStationImprovement( List<ValidationRow> rows)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ValidateProblemStationImprovement` |
| 行号 | `ProceduralInlinePlannerValidation.cs:L517-L537` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `void` |
| 参数 | `List<ValidationRow> rows` |
| 主要作用 | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `rows.Find, optimized.Failures.Add` |
| 被谁调用 | [代码事实] `ProceduralInlinePlannerValidation._Ready@L43` |
| 失败处理 | [代码事实] 包含 `throw` 路径。 |
| 机械含义 | [代码事实] 把工位 Marker/方向转换为可执行或可视的搬运路径。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 517-528 | `private static void ValidateProblemStationImprovement( / List<ValidationRow> rows) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 529-537 | `if (optimized.Probe.TotalPathLength > legacy.Probe.TotalPathLength + 0.5f) / optimized.Failures.Add("optimizedTotalPathLonger"); / …` | [代码事实] 检查条件并选择失败或分支路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `private static void SaveCsv(List<ValidationRow> rows)`

| 项目 | 内容 |
|---|---|
| 方法名 | `SaveCsv` |
| 行号 | `ProceduralInlinePlannerValidation.cs:L539-L555` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `void` |
| 参数 | `List<ValidationRow> rows` |
| 主要作用 | [代码事实] 把诊断或运行结果序列化到输出介质。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `ProjectSettings.GlobalizePath, Directory.CreateDirectory, Path.GetDirectoryName, csv.AppendLine, row.ToCsv, File.WriteAllText, csv.ToString` |
| 被谁调用 | [代码事实] `ProceduralInlinePlannerValidation._Ready@L43` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 539-550 | `private static void SaveCsv(List<ValidationRow> rows) / string path = ProjectSettings.GlobalizePath(OutputPath); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 551-555 | `"orientation,fallback,passed,failures"); / foreach (ValidationRow row in rows) / …` | [代码事实] 遍历候选、采样或场景集合。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `private static Vector2 QuinticPoint( Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4, Vector2 p5, float t)`

| 项目 | 内容 |
|---|---|
| 方法名 | `QuinticPoint` |
| 行号 | `ProceduralInlinePlannerValidation.cs:L557-L575` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `Vector2` |
| 参数 | `Vector2 p0`<br>`Vector2 p1`<br>`Vector2 p2`<br>`Vector2 p3`<br>`Vector2 p4`<br>`Vector2 p5`<br>`float t` |
| 主要作用 | [代码事实] 实现 `QuinticPoint` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `Vector2` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [代码事实] `ProceduralInlinePlannerValidation.EvaluateBoundaries@L230` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 557-568 | `private static Vector2 QuinticPoint( / Vector2 p0, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 569-575 | `return p0 * (u2 * u2 * u) + / p1 * (5f * u2 * u2 * t) + / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static Vector2 QuinticDerivative( Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4, Vector2 p5, float t)`

| 项目 | 内容 |
|---|---|
| 方法名 | `QuinticDerivative` |
| 行号 | `ProceduralInlinePlannerValidation.cs:L577-L595` |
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
| 577-588 | `private static Vector2 QuinticDerivative( / Vector2 p0, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 589-595 | `return 5f * ( / (p1 - p0) * (u2 * u2) + / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static Vector2 QuinticSecondDerivative( Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4, Vector2 p5, float t)`

| 项目 | 内容 |
|---|---|
| 方法名 | `QuinticSecondDerivative` |
| 行号 | `ProceduralInlinePlannerValidation.cs:L597-L612` |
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
| 597-608 | `private static Vector2 QuinticSecondDerivative( / Vector2 p0, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 609-612 | `(p3 - p2 * 2f + p1) * (3f * u * u * t) + / (p4 - p3 * 2f + p2) * (3f * u * t * t) + / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private static float Curvature(Vector2 derivative, Vector2 secondDerivative)`

| 项目 | 内容 |
|---|---|
| 方法名 | `Curvature` |
| 行号 | `ProceduralInlinePlannerValidation.cs:L614-L620` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `float` |
| 参数 | `Vector2 derivative`<br>`Vector2 secondDerivative` |
| 主要作用 | [代码事实] 实现 `Curvature` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `float` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `derivative.Length, Cross` |
| 被谁调用 | [代码事实] `ProceduralInlinePlannerValidation.EvaluateBoundaries@L230` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 614-620 | `private static float Curvature(Vector2 derivative, Vector2 secondDerivative) / float speed = derivative.Length(); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static bool PolylineSelfIntersects(Vector2[] points)`

| 项目 | 内容 |
|---|---|
| 方法名 | `PolylineSelfIntersects` |
| 行号 | `ProceduralInlinePlannerValidation.cs:L622-L636` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `bool` |
| 参数 | `Vector2[] points` |
| 主要作用 | [代码事实] 实现 `PolylineSelfIntersects` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `bool` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] `i, j` |
| 调用的方法 | [代码事实] `SegmentsIntersectStrict` |
| 被谁调用 | [代码事实] `ProceduralInlinePlannerValidation.EvaluateBoundaries@L230, ProceduralTransferController.TryScoreG2Transition@L2397` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 622-633 | `private static bool PolylineSelfIntersects(Vector2[] points) / for (int i = 0; i < points.Length - 1; i++) / …` | [代码事实] 检查条件并选择失败或分支路径；遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 635-636 | `return false;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static bool SegmentsIntersectStrict(Vector2 a, Vector2 b, Vector2 c, Vector2 d)`

| 项目 | 内容 |
|---|---|
| 方法名 | `SegmentsIntersectStrict` |
| 行号 | `ProceduralInlinePlannerValidation.cs:L638-L646` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `bool` |
| 参数 | `Vector2 a`<br>`Vector2 b`<br>`Vector2 c`<br>`Vector2 d` |
| 主要作用 | [代码事实] 实现 `SegmentsIntersectStrict` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `bool` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `Cross` |
| 被谁调用 | [代码事实] `ProceduralInlinePlannerValidation.PolylineSelfIntersects@L622, ProceduralTransferController.PolylineSelfIntersects@L2476` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 638-646 | `private static bool SegmentsIntersectStrict(Vector2 a, Vector2 b, Vector2 c, Vector2 d) / float abC = Cross(b - a, c - a); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static float Cross(Vector2 a, Vector2 b)`

| 项目 | 内容 |
|---|---|
| 方法名 | `Cross` |
| 行号 | `ProceduralInlinePlannerValidation.cs:L648-L651` |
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
| 648-651 | `private static float Cross(Vector2 a, Vector2 b) / return a.X * b.Y - a.Y * b.X;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static float AngleDelta(float from, float to)`

| 项目 | 内容 |
|---|---|
| 方法名 | `AngleDelta` |
| 行号 | `ProceduralInlinePlannerValidation.cs:L653-L656` |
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
| 653-656 | `private static float AngleDelta(float from, float to) / return Mathf.Wrap(to - from, -Mathf.Pi, Mathf.Pi);` | [代码事实] 返回计算结果或提前终止当前路径。 | [数学解释] 同一姿态可相差整周角度；连续化避免视觉上无意义的整圈旋转。 |

### `private static string SideName(int side)`

| 项目 | 内容 |
|---|---|
| 方法名 | `SideName` |
| 行号 | `ProceduralInlinePlannerValidation.cs:L658-L668` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `string` |
| 参数 | `int side` |
| 主要作用 | [代码事实] 实现 `SideName` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `string` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [代码事实] `ProceduralInlinePlannerValidation.EvaluateScenario@L100, ValidationRow.ToCsv@L843, ProceduralTransferController.BuildPath@L960, ProceduralTransferController.TryPlanOptimizedInlineJunction@L1209, ProceduralTransferController.PrintSelectedPlannerDiagnostics@L2225, ProceduralTransferController.BuildG2BezierControls@L2262, ProceduralTransferController.RefreshUi@L2882` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 658-668 | `private static string SideName(int side) / return side switch / …` | [代码事实] 按枚举/阶段分派处理逻辑；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `private static object SegmentField(object segment, string name)`

| 项目 | 内容 |
|---|---|
| 方法名 | `SegmentField` |
| 行号 | `ProceduralInlinePlannerValidation.cs:L670-L673` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `object` |
| 参数 | `object segment`<br>`string name` |
| 主要作用 | [代码事实] 实现 `SegmentField` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `object` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `RequireField(segment.GetType(), name).GetValue, RequireField, segment.GetType` |
| 被谁调用 | [代码事实] `ProceduralInlinePlannerValidation.EvaluateBoundaries@L230, ProceduralInlinePlannerValidation.EvaluateRadialDirectionalMobility@L325, ProceduralInlinePlannerValidation.SegmentVector@L675` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 670-673 | `private static object SegmentField(object segment, string name) / return RequireField(segment.GetType(), name).GetValue(segment);` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static Vector2 SegmentVector(object segment, string name)`

| 项目 | 内容 |
|---|---|
| 方法名 | `SegmentVector` |
| 行号 | `ProceduralInlinePlannerValidation.cs:L675-L678` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `Vector2` |
| 参数 | `object segment`<br>`string name` |
| 主要作用 | [代码事实] 实现 `SegmentVector` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `Vector2` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `SegmentField` |
| 被谁调用 | [代码事实] `ProceduralInlinePlannerValidation.EvaluateBoundaries@L230` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 675-678 | `private static Vector2 SegmentVector(object segment, string name) / return (Vector2)SegmentField(segment, name);` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static Vector2 InvokeSegmentPosition( ProceduralTransferController controller, MethodInfo method, object segment, float t)`

| 项目 | 内容 |
|---|---|
| 方法名 | `InvokeSegmentPosition` |
| 行号 | `ProceduralInlinePlannerValidation.cs:L680-L687` |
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
| 680-687 | `private static Vector2 InvokeSegmentPosition( / ProceduralTransferController controller, / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static T GetField<T>(object instance, string name)`

| 项目 | 内容 |
|---|---|
| 方法名 | `GetField` |
| 行号 | `ProceduralInlinePlannerValidation.cs:L689-L692` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `T` |
| 参数 | `object instance`<br>`string name` |
| 主要作用 | [代码事实] 根据标识、几何或缓存取得目标对象或计算值。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `T` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `RequireField(instance.GetType(), name).GetValue, RequireField, instance.GetType` |
| 被谁调用 | [代码事实] `ProceduralInlinePlannerBaselineProbe.RequireField@L351, ProceduralInlinePlannerValidation.RequireField@L711` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 689-692 | `private static T GetField<T>(object instance, string name) / return (T)RequireField(instance.GetType(), name).GetValue(instance);` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static float GetSelectedPlannerMetric(object controller, string name)`

| 项目 | 内容 |
|---|---|
| 方法名 | `GetSelectedPlannerMetric` |
| 行号 | `ProceduralInlinePlannerValidation.cs:L694-L701` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `float` |
| 参数 | `object controller`<br>`string name` |
| 主要作用 | [代码事实] 根据标识、几何或缓存取得目标对象或计算值。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `float` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `RequireField(controller.GetType(), "_selectedInlinePlan")             .GetValue, RequireField, controller.GetType, RequireField(selected.GetType(), name).GetValue, selected.GetType` |
| 被谁调用 | [代码事实] `ProceduralInlinePlannerValidation.EvaluateScenario@L100` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 694-701 | `private static float GetSelectedPlannerMetric(object controller, string name) / object selected = RequireField(controller.GetType(), "_selectedInline…` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [数学解释] 浮点异常会污染后续 Transform 与 IK，因此必须在写节点前拦截。 |

### `private static void SetField(object instance, string name, object value)`

| 项目 | 内容 |
|---|---|
| 方法名 | `SetField` |
| 行号 | `ProceduralInlinePlannerValidation.cs:L703-L709` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `void` |
| 参数 | `object instance`<br>`string name`<br>`object value` |
| 主要作用 | [代码事实] 更新配置或运行状态，并同步必要的派生显示/缓存。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 目标对象或运行缓存被同步到输入对应状态。 |
| 修改的状态 | [代码事实] `value` |
| 调用的方法 | [代码事实] `RequireField, instance.GetType, Enum.ToObject, field.SetValue` |
| 被谁调用 | [代码事实] `ProceduralInlinePlannerValidation.SetControllerScenario@L211` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 703-709 | `private static void SetField(object instance, string name, object value) / FieldInfo field = RequireField(instance.GetType(), name); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `private static FieldInfo RequireField(Type type, string name)`

| 项目 | 内容 |
|---|---|
| 方法名 | `RequireField` |
| 行号 | `ProceduralInlinePlannerValidation.cs:L711-L719` |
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
| 711-719 | `private static FieldInfo RequireField(Type type, string name) / return type.GetField( / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static MethodInfo RequireMethod(Type type, string name)`

| 项目 | 内容 |
|---|---|
| 方法名 | `RequireMethod` |
| 行号 | `ProceduralInlinePlannerValidation.cs:L721-L725` |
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
| 721-725 | `private static MethodInfo RequireMethod(Type type, string name) / return type.GetMethod(name, PrivateInstance) ?? / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `public Scenario( string name, int side, float axisDistance, float offset, float inlineStroke, float homeRadius, bool expectOptimizedFallback = false, bool allowSingleInflection = false)`

| 项目 | 内容 |
|---|---|
| 方法名 | `Scenario` |
| 行号 | `ProceduralInlinePlannerValidation.cs:L738-L756` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `(constructor)` |
| 参数 | `string name`<br>`int side`<br>`float axisDistance`<br>`float offset`<br>`float inlineStroke`<br>`float homeRadius`<br>`bool expectOptimizedFallback = false`<br>`bool allowSingleInflection = false` |
| 主要作用 | [代码事实] 实现 `Scenario` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `Name, Side, AxisDistance, Offset, InlineStroke, HomeRadius, ExpectOptimizedFallback, AllowSingleInflection` |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 738-749 | `public Scenario( / string name, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 750-756 | `AxisDistance = axisDistance; / Offset = offset; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public ValidationRow( Scenario scenario, ProceduralTransferController.InlinePlannerMode mode, ProceduralInlinePlannerBaselineProbe.ProbeResult probe, BoundaryMetrics boundary, RadialMobilityMetrics radialMobility, bool usedFallback, float plannerIkReachMargin, string orientation, List<string> failures)`

| 项目 | 内容 |
|---|---|
| 方法名 | `ValidationRow` |
| 行号 | `ProceduralInlinePlannerValidation.cs:L792-L812` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `(constructor)` |
| 参数 | `Scenario scenario`<br>`ProceduralTransferController.InlinePlannerMode mode`<br>`ProceduralInlinePlannerBaselineProbe.ProbeResult probe`<br>`BoundaryMetrics boundary`<br>`RadialMobilityMetrics radialMobility`<br>`bool usedFallback`<br>`float plannerIkReachMargin`<br>`string orientation`<br>`List<string> failures` |
| 主要作用 | [代码事实] 实现 `ValidationRow` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `Scenario, Mode, Probe, Boundary, RadialMobility, UsedFallback, PlannerIkReachMargin, Orientation, Failures` |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 792-803 | `public ValidationRow( / Scenario scenario, / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 804-812 | `Mode = mode; / Probe = probe; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public string ToLogLine()`

| 项目 | 内容 |
|---|---|
| 方法名 | `ToLogLine` |
| 行号 | `ProceduralInlinePlannerValidation.cs:L814-L841` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `string` |
| 参数 | 无 |
| 主要作用 | [代码事实] 在坐标、角度或表示形式之间转换。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 返回 `string` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `string.Format, string.Join` |
| 被谁调用 | [代码事实] `ProceduralInlinePlannerBaselineProbe._Ready@L22, ProceduralInlinePlannerValidation._Ready@L43` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 814-825 | `public string ToLogLine() / return string.Format( / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 826-837 | `Probe.TotalPathLength, / Probe.TransitionLength, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 838-841 | `UsedFallback, / Passed, / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public string ToCsv()`

| 项目 | 内容 |
|---|---|
| 方法名 | `ToCsv` |
| 行号 | `ProceduralInlinePlannerValidation.cs:L843-L877` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `string` |
| 参数 | 无 |
| 主要作用 | [代码事实] 在坐标、角度或表示形式之间转换。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 返回 `string` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `string.Join, Csv, Mode.ToString, SideName, Number, Probe.InflectionCount.ToString, Probe.UnreachableSampleCount.ToString, Boundary.SelfIntersects.ToString, Boundary.MonotonicTowardStation.ToString, UsedFallback.ToString, Passed.ToString` |
| 被谁调用 | [代码事实] `ProceduralInlinePlannerValidation.SaveCsv@L539` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 843-854 | `public string ToCsv() / return string.Join(",", / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 855-866 | `Number(Probe.MaximumCurvature), / Number(Probe.CurvatureVariation), / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 867-877 | `Boundary.MonotonicTowardStation.ToString(), / Number(RadialMobility.MinimumDirectionalGain), / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private static string Number(float value)`

| 项目 | 内容 |
|---|---|
| 方法名 | `Number` |
| 行号 | `ProceduralInlinePlannerValidation.cs:L879-L882` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `string` |
| 参数 | `float value` |
| 主要作用 | [代码事实] 实现 `Number` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `string` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `value.ToString` |
| 被谁调用 | [代码事实] `ValidationRow.ToCsv@L843` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 879-882 | `private static string Number(float value) / return value.ToString("0.######", CultureInfo.InvariantCulture);` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

### `private static string Csv(string value)`

| 项目 | 内容 |
|---|---|
| 方法名 | `Csv` |
| 行号 | `ProceduralInlinePlannerValidation.cs:L884-L887` |
| 访问级别 | `private` |
| static / instance | `static` |
| 返回值 | `string` |
| 参数 | `string value` |
| 主要作用 | [代码事实] 实现 `Csv` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `string` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `value.Replace` |
| 被谁调用 | [代码事实] `ValidationRow.ToCsv@L843` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 884-887 | `private static string Csv(string value) / return $"\"{value.Replace("\"", "\"\"")}\"";` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

## 10. 运行时调用流程

[代码事实] 场景树调用 `_Ready()`；这些入口再调用文件内的规划、采样、校验或显示方法。

## 11. 机械或数学含义

[数学解释] 文件中的 `Vector2` 采用 Godot 2D 全局/局部坐标；角度在 API 内通常用弧度，面向 UI/日志时才转为度。

## 12. 本科生容易误解的地方

- [代码事实] C# 文件路径不等于命名空间；本审计文件大多位于全局命名空间。
- [代码事实] 冒烟/数值测试通过只证明断言覆盖的范围，不等于视觉效果和真实设备安全已经验证。

## 13. 证据与行号

- [代码事实] 类型声明范围来自 Roslyn 语法树，源文件为 `Scripts/Demos/Transfer/Procedural/Diagnostics/ProceduralInlinePlannerValidation.cs`。
- [代码事实] 方法、成员和逐段说明的行号以提交 `c018426147a37a41c68347e378edeff76e2b37d2` 的当前工作区内容为准。
- [代码事实] 语法诊断错误数：0。
