# TransferMaskVisualCapture.cs

> Git HEAD：`c018426147a37a41c68347e378edeff76e2b37d2`；行号与内容基于审计结束时的最终工作区；源文件：`Scripts/Demos/Transfer/Mask/Diagnostics/TransferMaskVisualCapture.cs`。

## 1. 一句话作用

[代码事实] 在预定 Action Zero 和合法径向姿态下驱动场景并保存视觉验收截图。

## 2. 文件在项目中的位置

- [代码事实] 路径：`Scripts/Demos/Transfer/Mask/Diagnostics/TransferMaskVisualCapture.cs`。
- [代码事实] 物理行数：255；语法树行数：256。末尾空行可能使两者相差 1。
- [代码事实] 审计层级：核心范围。
- [工程推断] 分层定位：诊断与验证层。

## 3. 该文件解决什么问题

[代码事实] 在预定 Action Zero 和合法径向姿态下驱动场景并保存视觉验收截图。
[工程推断] 它把共享含义从主控制器中分离出来，减少路由、UI 与规划代码对同一概念的重复定义。

## 4. using 与命名空间

- [代码事实] 显式命名空间：`(global)`。
- [代码事实] 文件没有 `namespace` 声明，因此类型位于 C# 全局命名空间；不能依据目录名虚构命名空间。

| 行 | using | 用途 | 静态检查 |
|---:|---|---|---|
| 1 | `using Godot;` | [代码事实] 使用 Godot 节点、Resource、Vector2、Mathf、Signal 和场景 API。 | 语法文本中检测到相关标识符 |
| 2 | `using System;` | [代码事实] 使用 .NET 基础类型、数学、字符串或异常 API。 | 语法文本中检测到相关标识符 |
| 3 | `using System.IO;` | [代码事实] 读写诊断输出目录与报告文件。 | 语法文本中检测到相关标识符 |

## 5. 定义的类型

| 类型 | 种类 | 修饰符 | 基类/接口 | 行号 | 主要职责 |
|---|---|---|---|---:|---|
| `TransferMaskVisualCapture` | class | `public, partial` | `Node` | 5-255 | [代码事实] 验证/诊断类型，驱动目标场景并收集可判定结果。 |
| `CaptureStage` | enum | `private` | 无显式基类/接口 | 9-22 | [代码事实] 验证/诊断类型，驱动目标场景并收集可判定结果。 |

### `TransferMaskVisualCapture`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `TransferMaskVisualCapture` |
| 所在文件 | `Scripts/Demos/Transfer/Mask/Diagnostics/TransferMaskVisualCapture.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | `Node` |
| partial | 是 |
| Godot 节点类型 | `Node`，参与场景树生命周期 |
| 生命周期 | 覆写 `_Ready()`、`_Process()` |
| 主要职责 | [代码事实] 验证/诊断类型，驱动目标场景并收集可判定结果。 |
| 创建方式 | [场景事实] 通常由 `.tscn` 实例化，或由脚本运行时创建 |
| 保存运行状态 | [代码事实] 声明 7 个字段或属性；具体读写见成员表 |
| 数学计算 | [代码事实] 不是主要数学计算类型 |
| 直接写关节 | [代码事实] 否；输出数据或验证结果交给控制器 |
| 可独立测试性 | [工程推断] 依赖场景树或 NodePath，宜用 Godot headless/场景契约测试 |

### `CaptureStage`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `CaptureStage` |
| 所在文件 | `Scripts/Demos/Transfer/Mask/Diagnostics/TransferMaskVisualCapture.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | 无显式声明 |
| partial | 否 |
| Godot 节点类型 | 不是 Godot 节点类型 |
| 生命周期 | 无 Godot 生命周期覆写，按构造/调用者控制 |
| 主要职责 | [代码事实] 验证/诊断类型，驱动目标场景并收集可判定结果。 |
| 创建方式 | [代码事实] 由构造函数、静态工厂或包含类型创建 |
| 保存运行状态 | [代码事实] 没有字段/属性状态 |
| 数学计算 | [代码事实] 不是主要数学计算类型 |
| 直接写关节 | [代码事实] 否；输出数据或验证结果交给控制器 |
| 可独立测试性 | [工程推断] 纯数据/纯函数比例较高，可用单元测试直接构造 |

#### 枚举成员

[代码事实] `CaptureStage` 表示 有限的离散配置或结果集合。

| 成员 | 显式值 | 含义 | 进入/离开或使用条件 |
|---|---:|---|---|
| `Disabled` | 按声明顺序 | [代码事实] `CaptureStage` 中名为 `Disabled` 的离散值；具体转换由读取该枚举的分支决定。 | [代码事实] 见 `TransferMaskVisualCapture.cs:L24`；进入/离开条件由这些分支决定。 |
| `InitialActionZero` | 按声明顺序 | [代码事实] `CaptureStage` 中名为 `InitialActionZero` 的离散值；具体转换由读取该枚举的分支决定。 | [代码事实] 见 `TransferMaskVisualCapture.cs:L55`；进入/离开条件由这些分支决定。 |
| `WaitingForArm2Radial` | 按声明顺序 | [代码事实] `CaptureStage` 中名为 `WaitingForArm2Radial` 的离散值；具体转换由读取该枚举的分支决定。 | [代码事实] 见 `TransferMaskVisualCapture.cs:L94`；进入/离开条件由这些分支决定。 |
| `Arm2RadialPaused` | 按声明顺序 | [代码事实] `CaptureStage` 中名为 `Arm2RadialPaused` 的离散值；具体转换由读取该枚举的分支决定。 | [代码事实] 见 `TransferMaskVisualCapture.cs:L113`；进入/离开条件由这些分支决定。 |
| `WaitingForFoldThroughSingular` | 按声明顺序 | [代码事实] `CaptureStage` 中名为 `WaitingForFoldThroughSingular` 的离散值；具体转换由读取该枚举的分支决定。 | [代码事实] 见 `TransferMaskVisualCapture.cs:L128`；进入/离开条件由这些分支决定。 |
| `FoldThroughSingularPaused` | 按声明顺序 | [代码事实] `CaptureStage` 中名为 `FoldThroughSingularPaused` 的离散值；具体转换由读取该枚举的分支决定。 | [代码事实] 见 `TransferMaskVisualCapture.cs:L143`；进入/离开条件由这些分支决定。 |
| `WaitingForFoldThroughRear` | 按声明顺序 | [代码事实] `CaptureStage` 中名为 `WaitingForFoldThroughRear` 的离散值；具体转换由读取该枚举的分支决定。 | [代码事实] 见 `TransferMaskVisualCapture.cs:L159`；进入/离开条件由这些分支决定。 |
| `FoldThroughRearPaused` | 按声明顺序 | [代码事实] `CaptureStage` 中名为 `FoldThroughRearPaused` 的离散值；具体转换由读取该枚举的分支决定。 | [代码事实] 见 `TransferMaskVisualCapture.cs:L173`；进入/离开条件由这些分支决定。 |
| `WaitingForTargetFront` | 按声明顺序 | [代码事实] `CaptureStage` 中名为 `WaitingForTargetFront` 的离散值；具体转换由读取该枚举的分支决定。 | [代码事实] 见 `TransferMaskVisualCapture.cs:L188`；进入/离开条件由这些分支决定。 |
| `TargetFrontPaused` | 按声明顺序 | [代码事实] `CaptureStage` 中名为 `TargetFrontPaused` 的离散值；具体转换由读取该枚举的分支决定。 | [代码事实] 见 `TransferMaskVisualCapture.cs:L201`；进入/离开条件由这些分支决定。 |
| `Complete` | 按声明顺序 | [代码事实] `CaptureStage` 中名为 `Complete` 的离散值；具体转换由读取该枚举的分支决定。 | [代码事实] 见 `TransferMaskVisualCapture.cs:L66`；进入/离开条件由这些分支决定。 |

## 6. 继承、组合和引用关系

- [代码事实] `TransferMaskVisualCapture` 继承或实现 `Node`。
- [代码事实] `CaptureStage` 没有显式基类或接口。
- [代码事实] 字段/属性直接持有或暴露的项目类型包括：`TransferMaskDemoController`、`TransferProgressSnapshot`。
- [工程推断] 此文件通过参数、返回值或字段与主控制器协作；组合关系与继承关系需要分开理解。

## 7. 字段、属性、事件与常量

| 名称 | 类型 | 种类/可见性 | 默认值 | 作用 | 谁读取 | 谁写入 | 生命周期 |
|---|---|---|---|---|---|---|---|
| `Demo` | `TransferMaskDemoController` | `property` / `public`<br>`[Export]` | 未显式初始化 | [代码事实] 由 Godot Inspector 配置的 `Demo`；改变它会影响场景绑定、规划阈值或显示参数。 | `TransferMaskVisualCapture._Ready@L31, TransferMaskVisualCapture._ExitTree@L58, TransferMaskVisualCapture._Process@L64` | [待确认] 静态扫描未定位 | 场景/Resource 反序列化后在 `_Ready()` 前可用 |
| `_stage` | `CaptureStage` | `field` / `private` | `CaptureStage.Disabled` | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskVisualCapture._Ready@L31, TransferMaskVisualCapture._Process@L64` | `TransferMaskVisualCapture._Ready@L31, TransferMaskVisualCapture._Process@L64` | 节点或对象实例运行期 |
| `_captureDirectory` | `string` | `field` / `private` | `string.Empty` | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskVisualCapture._Ready@L31, TransferMaskVisualCapture.Capture@L231` | `TransferMaskVisualCapture._Ready@L31` | 节点或对象实例运行期 |
| `_snapshot` | `TransferProgressSnapshot` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskVisualCapture._Process@L64, TransferMaskVisualCapture.OnProgressChanged@L226` | `TransferMaskVisualCapture.OnProgressChanged@L226` | 节点或对象实例运行期 |
| `_warmupFrames` | `int` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskVisualCapture._Process@L64` | `TransferMaskVisualCapture._Process@L64` | 节点或对象实例运行期 |
| `_arm2RadialSeconds` | `double` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `TransferMaskVisualCapture._Process@L64` | `TransferMaskVisualCapture._Process@L64` | 节点或对象实例运行期 |
| `_elapsedSeconds` | `double` | `field` / `private` | 未显式初始化 | [代码事实] 保存阶段或动画累计时间，用于时间参数化。 | `TransferMaskVisualCapture._Process@L64` | `TransferMaskVisualCapture._Process@L64` | 节点或对象实例运行期 |

## 8. 方法索引

| 方法 | 行号 | 访问/实例性 | 返回值 | 主要作用 |
|---|---:|---|---|---|
| `public override void _Ready()` | 31-56 | `public` / instance | `void` | [代码事实] 解析场景绑定、校验配置并建立初始运行状态。 |
| `public override void _ExitTree()` | 58-62 | `public` / instance | `void` | [代码事实] 实现 `_ExitTree` 对应的局部计算、状态转换或辅助操作。 |
| `public override void _Process(double delta)` | 64-224 | `public` / instance | `void` | [代码事实] 按帧推进当前状态机、路径采样和可视状态。 |
| `private void OnProgressChanged(TransferProgressSnapshot snapshot)` | 226-229 | `private` / instance | `void` | [代码事实] 响应 Signal、按钮或状态变化回调并更新控制状态。 |
| `private bool Capture(string fileName)` | 231-254 | `private` / instance | `bool` | [代码事实] 实现 `Capture` 对应的局部计算、状态转换或辅助操作。 |

## 9. 逐段代码说明

以下逻辑块均基于当前工作区真实行号；单块不超过 12 个物理行。纯空行和单独花括号并入相邻说明。

### 文件级声明与成员

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1-4 | `using Godot; / using System; / …` | [代码事实] 引入本块所需命名空间。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 5-6 | `public partial class TransferMaskVisualCapture : Node` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 7-8 | `[Export] public TransferMaskDemoController Demo { get; set; }` | [代码事实] 暴露 Inspector 配置/节点绑定。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 9-20 | `private enum CaptureStage / Disabled, / …` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 21-23 | `Complete` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 24-24 | `private CaptureStage _stage = CaptureStage.Disabled;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 25-25 | `private string _captureDirectory = string.Empty;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 26-26 | `private TransferProgressSnapshot _snapshot;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 27-27 | `private int _warmupFrames;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 28-28 | `private double _arm2RadialSeconds;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 29-30 | `private double _elapsedSeconds;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public override void _Ready()`

| 项目 | 内容 |
|---|---|
| 方法名 | `_Ready` |
| 行号 | `TransferMaskVisualCapture.cs:L31-L56` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 解析场景绑定、校验配置并建立初始运行状态。 |
| 前置条件 | [场景事实] 节点已进入相应 Godot 生命周期；Export NodePath/Resource 由场景提供。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_captureDirectory, Demo.ProgressChanged, _stage` |
| 调用的方法 | [代码事实] `OS.GetCmdlineUserArgs, argument.StartsWith, string.IsNullOrWhiteSpace, GD.PrintErr, GetTree().Quit, GetTree, Directory.CreateDirectory, Demo.SetContinuousEnabled, Demo.ResetDemo` |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理工位局部路径之间的标准折叠/切换姿态。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 31-42 | `public override void _Ready() / foreach (string argument in OS.GetCmdlineUserArgs()) / …` | [代码事实] 检查条件并选择失败或分支路径；遍历候选、采样或场景集合；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 43-49 | `if (Demo == null \|\| string.IsNullOrWhiteSpace(_captureDirectory)) / GD.PrintErr( / …` | [代码事实] 检查条件并选择失败或分支路径；结束节点或 headless 进程；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 51-56 | `Directory.CreateDirectory(_captureDirectory); / Demo.ProgressChanged += OnProgressChanged; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public override void _ExitTree()`

| 项目 | 内容 |
|---|---|
| 方法名 | `_ExitTree` |
| 行号 | `TransferMaskVisualCapture.cs:L58-L62` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 实现 `_ExitTree` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `Demo.ProgressChanged` |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 58-62 | `public override void _ExitTree() / if (Demo != null) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `public override void _Process(double delta)`

| 项目 | 内容 |
|---|---|
| 方法名 | `_Process` |
| 行号 | `TransferMaskVisualCapture.cs:L64-L224` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | `double delta` |
| 主要作用 | [代码事实] 按帧推进当前状态机、路径采样和可视状态。 |
| 前置条件 | [场景事实] 节点已进入相应 Godot 生命周期；Export NodePath/Resource 由场景提供。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_elapsedSeconds, _stage, _arm2RadialSeconds, _warmupFrames` |
| 调用的方法 | [代码事实] `GD.PrintErr, GetTree().Quit, GetTree, Capture, Demo.SetContinuousEnabled, Demo.RunNext, Demo.Pause, Demo.Resume, Mathf.RadToDeg, GD.Print` |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理工位局部路径之间的标准折叠/切换姿态。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 64-67 | `public override void _Process(double delta) / if (_stage is CaptureStage.Disabled or CaptureStage.Complete) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 69-76 | `_elapsedSeconds += delta; / if (_elapsedSeconds > 120d) / …` | [代码事实] 检查条件并选择失败或分支路径；结束节点或 headless 进程；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 78-83 | `switch (_stage) / case CaptureStage.InitialActionZero: / …` | [代码事实] 检查条件并选择失败或分支路径；按枚举/阶段分派处理逻辑；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 85-90 | `if (!Capture("transfer_mask_arm1_action_zero.png") \|\| / !Capture("transfer_mask_arm2_action_zero.png")) / …` | [代码事实] 检查条件并选择失败或分支路径；结束节点或 headless 进程；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 92-95 | `Demo.SetContinuousEnabled(true); / Demo.RunNext(); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 97-105 | `case CaptureStage.WaitingForArm2Radial: / if (_snapshot == null \|\| / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 107-109 | `_arm2RadialSeconds += delta; / if (_arm2RadialSeconds < 0.08d) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 111-114 | `Demo.Pause(); / _warmupFrames = 0; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 116-119 | `case CaptureStage.Arm2RadialPaused: / _warmupFrames++; / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 121-125 | `if (!Capture("transfer_mask_arm2_legal_radial.png")) / GetTree().Quit(3); / …` | [代码事实] 检查条件并选择失败或分支路径；结束节点或 headless 进程；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 127-129 | `Demo.Resume(); / _stage = CaptureStage.WaitingForFoldThroughSingular; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 131-139 | `case CaptureStage.WaitingForFoldThroughSingular: / if (_snapshot?.ActiveArm != TransferArmId.Arm2 \|\| / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 141-144 | `Demo.Pause(); / _warmupFrames = 0; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 146-149 | `case CaptureStage.FoldThroughSingularPaused: / _warmupFrames++; / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 151-156 | `if (!Capture( / "transfer_mask_arm2_foldthrough_singular.png")) / …` | [代码事实] 检查条件并选择失败或分支路径；结束节点或 headless 进程；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 158-160 | `Demo.Resume(); / _stage = CaptureStage.WaitingForFoldThroughRear; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 162-169 | `case CaptureStage.WaitingForFoldThroughRear: / if (_snapshot?.ActiveArm != TransferArmId.Arm2 \|\| / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 171-174 | `Demo.Pause(); / _warmupFrames = 0; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 176-179 | `case CaptureStage.FoldThroughRearPaused: / _warmupFrames++; / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 181-185 | `if (!Capture("transfer_mask_arm2_foldthrough_rear.png")) / GetTree().Quit(3); / …` | [代码事实] 检查条件并选择失败或分支路径；结束节点或 headless 进程；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 187-189 | `Demo.Resume(); / _stage = CaptureStage.WaitingForTargetFront; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 191-197 | `case CaptureStage.WaitingForTargetFront: / if (_snapshot?.ActiveArm != TransferArmId.Arm2 \|\| / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 199-202 | `Demo.Pause(); / _warmupFrames = 0; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 204-207 | `case CaptureStage.TargetFrontPaused: / _warmupFrames++; / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 209-214 | `if (!Capture( / "transfer_mask_arm2_foldthrough_front_restored.png")) / …` | [代码事实] 检查条件并选择失败或分支路径；结束节点或 headless 进程；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 216-224 | `GD.Print( / "[TransferMaskVisualCapture] PASS: captured Arm1/Arm2 " + / …` | [代码事实] 结束节点或 headless 进程；计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private void OnProgressChanged(TransferProgressSnapshot snapshot)`

| 项目 | 内容 |
|---|---|
| 方法名 | `OnProgressChanged` |
| 行号 | `TransferMaskVisualCapture.cs:L226-L229` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | `TransferProgressSnapshot snapshot` |
| 主要作用 | [代码事实] 响应 Signal、按钮或状态变化回调并更新控制状态。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_snapshot` |
| 调用的方法 | [代码事实] 未检测到方法调用。 |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 226-229 | `private void OnProgressChanged(TransferProgressSnapshot snapshot) / _snapshot = snapshot;` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `private bool Capture(string fileName)`

| 项目 | 内容 |
|---|---|
| 方法名 | `Capture` |
| 行号 | `TransferMaskVisualCapture.cs:L231-L254` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `bool` |
| 参数 | `string fileName` |
| 主要作用 | [代码事实] 实现 `Capture` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 返回 `bool` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `GetViewport, .GetTexture, .GetImage, image.IsEmpty, GD.PrintErr, Path.Combine, image.SavePng, GD.Print` |
| 被谁调用 | [代码事实] `TransferMaskVisualCapture._Process@L64` |
| 失败处理 | [代码事实] 布尔返回值表达成功/失败。 |
| 机械含义 | [代码事实] 把工位 Marker/方向转换为可执行或可视的搬运路径。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 231-242 | `private bool Capture(string fileName) / Texture2D viewportTexture = GetViewport()?.GetTexture(); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 243-250 | `string path = Path.Combine(_captureDirectory, fileName); / Error error = image.SavePng(path); / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] `Try*` 契约要求失败可被上游停止状态机并留下原因。 |
| 252-254 | `GD.Print($"[TransferMaskVisualCapture] {path}"); / return true;` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |

## 10. 运行时调用流程

[代码事实] 场景树调用 `_Ready()`、`_Process()`；这些入口再调用文件内的规划、采样、校验或显示方法。

## 11. 机械或数学含义

[数学解释] 文件中的 `Vector2` 采用 Godot 2D 全局/局部坐标；角度在 API 内通常用弧度，面向 UI/日志时才转为度。

## 12. 本科生容易误解的地方

- [代码事实] C# 文件路径不等于命名空间；本审计文件大多位于全局命名空间。
- [场景事实] `[Export]` 只让值可序列化/可在 Inspector 配置，不保证 NodePath 指向的节点存在或类型正确。

## 13. 证据与行号

- [代码事实] 类型声明范围来自 Roslyn 语法树，源文件为 `Scripts/Demos/Transfer/Mask/Diagnostics/TransferMaskVisualCapture.cs`。
- [代码事实] 方法、成员和逐段说明的行号以提交 `c018426147a37a41c68347e378edeff76e2b37d2` 的当前工作区内容为准。
- [代码事实] 语法诊断错误数：0。
