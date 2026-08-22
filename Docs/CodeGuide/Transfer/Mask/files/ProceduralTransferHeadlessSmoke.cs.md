# ProceduralTransferHeadlessSmoke.cs

> Git HEAD：`c018426147a37a41c68347e378edeff76e2b37d2`；行号与内容基于审计结束时的最终工作区；源文件：`Scripts/Demos/Transfer/Procedural/ProceduralTransferHeadlessSmoke.cs`。

## 1. 一句话作用

[代码事实] 无界面加载程序化单叉场景并完成一次往返，用于快速发现入口和状态机故障。

## 2. 文件在项目中的位置

- [代码事实] 路径：`Scripts/Demos/Transfer/Procedural/ProceduralTransferHeadlessSmoke.cs`。
- [代码事实] 物理行数：138；语法树行数：139。末尾空行可能使两者相差 1。
- [代码事实] 审计层级：核心范围。
- [工程推断] 分层定位：诊断与验证层。

## 3. 该文件解决什么问题

[代码事实] 无界面加载程序化单叉场景并完成一次往返，用于快速发现入口和状态机故障。
[工程推断] 它提供可重复证据，但验证范围受测试入口和断言限制，不能替代全部视觉或硬件验证。

## 4. using 与命名空间

- [代码事实] 显式命名空间：`(global)`。
- [代码事实] 文件没有 `namespace` 声明，因此类型位于 C# 全局命名空间；不能依据目录名虚构命名空间。

| 行 | using | 用途 | 静态检查 |
|---:|---|---|---|
| 1 | `using Godot;` | [代码事实] 使用 Godot 节点、Resource、Vector2、Mathf、Signal 和场景 API。 | 语法文本中检测到相关标识符 |
| 2 | `using System;` | [代码事实] 使用 .NET 基础类型、数学、字符串或异常 API。 | [待确认] 简单文本检查未确认使用；编译器语义检查为准 |

## 5. 定义的类型

| 类型 | 种类 | 修饰符 | 基类/接口 | 行号 | 主要职责 |
|---|---|---|---|---:|---|
| `ProceduralTransferHeadlessSmoke` | class | `public, partial` | `Node` | 4-138 | [代码事实] 验证/诊断类型，驱动目标场景并收集可判定结果。 |

### `ProceduralTransferHeadlessSmoke`

| 项目 | 内容 |
|---|---|
| 类/类型名 | `ProceduralTransferHeadlessSmoke` |
| 所在文件 | `Scripts/Demos/Transfer/Procedural/ProceduralTransferHeadlessSmoke.cs` |
| 命名空间 | `(global)` |
| 基类/接口 | `Node` |
| partial | 是 |
| Godot 节点类型 | `Node`，参与场景树生命周期 |
| 生命周期 | 覆写 `_Ready()`、`_Process()` |
| 主要职责 | [代码事实] 验证/诊断类型，驱动目标场景并收集可判定结果。 |
| 创建方式 | [场景事实] 通常由 `.tscn` 实例化，或由脚本运行时创建 |
| 保存运行状态 | [代码事实] 声明 11 个字段或属性；具体读写见成员表 |
| 数学计算 | [代码事实] 不是主要数学计算类型 |
| 直接写关节 | [代码事实] 否；输出数据或验证结果交给控制器 |
| 可独立测试性 | [工程推断] 依赖场景树或 NodePath，宜用 Godot headless/场景契约测试 |

## 6. 继承、组合和引用关系

- [代码事实] `ProceduralTransferHeadlessSmoke` 继承或实现 `Node`。
- [代码事实] 字段/属性直接持有或暴露的项目类型包括：`ProceduralTransferController`。
- [工程推断] 此文件通过参数、返回值或字段与主控制器协作；组合关系与继承关系需要分开理解。

## 7. 字段、属性、事件与常量

| 名称 | 类型 | 种类/可见性 | 默认值 | 作用 | 谁读取 | 谁写入 | 生命周期 |
|---|---|---|---|---|---|---|---|
| `_controller` | `ProceduralTransferController` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `ProceduralTransferHeadlessSmoke._Ready@L18, ProceduralTransferHeadlessSmoke._Process@L37, ProceduralTransferHeadlessSmoke.ValidateExtendMeasurement@L95, ProceduralTransferHeadless…` | `ProceduralTransferHeadlessSmoke._Ready@L18` | 节点或对象实例运行期 |
| `_previousTcp` | `Vector2` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `ProceduralTransferHeadlessSmoke._Process@L37` | `ProceduralTransferHeadlessSmoke._Process@L37` | 节点或对象实例运行期 |
| `_initialBase` | `Vector2` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `ProceduralTransferHeadlessSmoke._Process@L37` | `ProceduralTransferHeadlessSmoke._Process@L37` | 节点或对象实例运行期 |
| `_elapsed` | `float` | `field` / `private` | 未显式初始化 | [代码事实] 保存阶段或动画累计时间，用于时间参数化。 | `ProceduralTransferHeadlessSmoke._Process@L37` | `ProceduralTransferHeadlessSmoke._Process@L37` | 节点或对象实例运行期 |
| `_extendElapsed` | `float` | `field` / `private` | 未显式初始化 | [代码事实] 保存阶段或动画累计时间，用于时间参数化。 | `ProceduralTransferHeadlessSmoke._Process@L37, ProceduralTransferHeadlessSmoke.ValidateExtendMeasurement@L95` | `ProceduralTransferHeadlessSmoke._Process@L37` | 节点或对象实例运行期 |
| `_extendDistance` | `float` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `ProceduralTransferHeadlessSmoke._Process@L37, ProceduralTransferHeadlessSmoke.ValidateExtendMeasurement@L95` | `ProceduralTransferHeadlessSmoke._Process@L37` | 节点或对象实例运行期 |
| `_maximumTcpSpeed` | `float` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `ProceduralTransferHeadlessSmoke._Process@L37, ProceduralTransferHeadlessSmoke.ValidateExtendMeasurement@L95` | `ProceduralTransferHeadlessSmoke._Process@L37` | 节点或对象实例运行期 |
| `_maximumBaseDisplacement` | `float` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `ProceduralTransferHeadlessSmoke._Process@L37` | `ProceduralTransferHeadlessSmoke._Process@L37` | 节点或对象实例运行期 |
| `_warmupFrames` | `int` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `ProceduralTransferHeadlessSmoke._Process@L37` | `ProceduralTransferHeadlessSmoke._Process@L37` | 节点或对象实例运行期 |
| `_started` | `bool` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `ProceduralTransferHeadlessSmoke._Process@L37` | `ProceduralTransferHeadlessSmoke._Process@L37` | 节点或对象实例运行期 |
| `_reachedDwell` | `bool` | `field` / `private` | 未显式初始化 | [代码事实] 私有实现状态或缓存，仅由本类型维护。 | `ProceduralTransferHeadlessSmoke._Process@L37` | `ProceduralTransferHeadlessSmoke._Process@L37` | 节点或对象实例运行期 |

## 8. 方法索引

| 方法 | 行号 | 访问/实例性 | 返回值 | 主要作用 |
|---|---:|---|---|---|
| `public override void _Ready()` | 18-35 | `public` / instance | `void` | [代码事实] 解析场景绑定、校验配置并建立初始运行状态。 |
| `public override void _Process(double delta)` | 37-93 | `public` / instance | `void` | [代码事实] 按帧推进当前状态机、路径采样和可视状态。 |
| `private void ValidateExtendMeasurement()` | 95-124 | `private` / instance | `void` | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| `private Vector2 PickupGlobalPosition()` | 126-131 | `private` / instance | `Vector2` | [代码事实] 实现 `PickupGlobalPosition` 对应的局部计算、状态转换或辅助操作。 |
| `private void Fail(string message)` | 133-137 | `private` / instance | `void` | [代码事实] 实现 `Fail` 对应的局部计算、状态转换或辅助操作。 |

## 9. 逐段代码说明

以下逻辑块均基于当前工作区真实行号；单块不超过 12 个物理行。纯空行和单独花括号并入相邻说明。

### 文件级声明与成员

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 1-3 | `using Godot; / using System;` | [代码事实] 引入本块所需命名空间。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 4-5 | `public partial class ProceduralTransferHeadlessSmoke : Node` | [代码事实] 声明类型或离散状态域。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 6-6 | `private ProceduralTransferController _controller;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 7-7 | `private Vector2 _previousTcp;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 8-8 | `private Vector2 _initialBase;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 9-9 | `private float _elapsed;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 10-10 | `private float _extendElapsed;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 11-11 | `private float _extendDistance;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 12-12 | `private float _maximumTcpSpeed;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 13-13 | `private float _maximumBaseDisplacement;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 14-14 | `private int _warmupFrames;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 15-15 | `private bool _started;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 16-17 | `private bool _reachedDwell;` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `public override void _Ready()`

| 项目 | 内容 |
|---|---|
| 方法名 | `_Ready` |
| 行号 | `ProceduralTransferHeadlessSmoke.cs:L18-L35` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 解析场景绑定、校验配置并建立初始运行状态。 |
| 前置条件 | [场景事实] 节点已进入相应 Godot 生命周期；Export NodePath/Resource 由场景提供。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_controller` |
| 调用的方法 | [代码事实] `GetNodeOrNull<ProceduralTransferController>, Fail` |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 18-26 | `public override void _Ready() / _controller = GetNodeOrNull<ProceduralTransferController>( / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 28-35 | `if (_controller.BaseOrigin == null \|\| / _controller.EndEffector == null \|\| / …` | [代码事实] 检查条件并选择失败或分支路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `public override void _Process(double delta)`

| 项目 | 内容 |
|---|---|
| 方法名 | `_Process` |
| 行号 | `ProceduralTransferHeadlessSmoke.cs:L37-L93` |
| 访问级别 | `public` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | `double delta` |
| 主要作用 | [代码事实] 按帧推进当前状态机、路径采样和可视状态。 |
| 前置条件 | [场景事实] 节点已进入相应 Godot 生命周期；Export NodePath/Resource 由场景提供。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] `_initialBase, _previousTcp, _started, _elapsed, _maximumTcpSpeed, _maximumBaseDisplacement, _extendElapsed, _extendDistance, _reachedDwell, _warmupFrames` |
| 调用的方法 | [代码事实] `PickupGlobalPosition, _controller.RunButton.EmitSignal, tcp.DistanceTo, Mathf.Max, _controller.BaseOrigin.GlobalPosition.DistanceTo, phase.Contains, ValidateExtendMeasurement, GD.Print, GetTree().Quit, GetTree, Fail` |
| 被谁调用 | [待确认] 静态语法扫描未定位调用者；可能由 Godot 生命周期、Signal 或反射调用。 |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 37-40 | `public override void _Process(double delta) / if (_controller == null) / …` | [代码事实] 检查条件并选择失败或分支路径；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 42-47 | `float dt = (float)delta; / if (!_started) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 49-54 | `_initialBase = _controller.BaseOrigin.GlobalPosition; / _previousTcp = PickupGlobalPosition(); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 56-64 | `_elapsed += dt; / Vector2 tcp = PickupGlobalPosition(); / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |
| 66-77 | `string phase = _controller.PhaseLabel.Text; / if (!_reachedDwell) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 78-89 | `else if (phase.Contains("Phase: Idle", StringComparison.Ordinal)) / GD.Print( / …` | [代码事实] 检查条件并选择失败或分支路径；结束节点或 headless 进程；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 90-93 | `_previousTcp = tcp; / if (_elapsed > 15f) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `private void ValidateExtendMeasurement()`

| 项目 | 内容 |
|---|---|
| 方法名 | `ValidateExtendMeasurement` |
| 行号 | `ProceduralTransferHeadlessSmoke.cs:L95-L124` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | 无 |
| 主要作用 | [代码事实] 检查输入或运行结果是否满足结构、数值与机械约束。 |
| 前置条件 | [代码事实] 调用者提供待校验输入；方法内部检查有限数、节点/配置存在性和几何约束。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `Mathf.Clamp, Mathf.Abs, Fail` |
| 被谁调用 | [代码事实] `ProceduralTransferHeadlessSmoke._Process@L37` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 使用路径弧长而非分段参数推进，目标是让 TCP 速度不因曲线参数密度而突变。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 95-106 | `private void ValidateExtendMeasurement() / float requestedSpeed = Mathf.Clamp( / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [数学解释] 把参数限制在定义域，防止插值越界或反三角函数输入漂移。 |
| 108-116 | `if (Mathf.Abs(_extendElapsed - expectedDuration) > / frameTolerance + 0.04f) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 118-124 | `if (_maximumTcpSpeed < requestedSpeed * 0.90f) / Fail( / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |

### `private Vector2 PickupGlobalPosition()`

| 项目 | 内容 |
|---|---|
| 方法名 | `PickupGlobalPosition` |
| 行号 | `ProceduralTransferHeadlessSmoke.cs:L126-L131` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `Vector2` |
| 参数 | 无 |
| 主要作用 | [代码事实] 实现 `PickupGlobalPosition` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 依赖对象已经建立的实例状态。 |
| 后置结果 | [代码事实] 返回 `Vector2` 结果；对象副作用见“修改的状态”。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `_controller.PickupLocalOffset.Rotated` |
| 被谁调用 | [代码事实] `TransferMaskDemoController.StopForArm2MotionError@L3083, TransferMaskDemoController.RefreshWafer@L3802, TransferMaskDemoController.BuildWristSideSnapshot@L3899, ProceduralTransferController.RefreshWafer@L2872, ProceduralTransferHeadlessSmoke._Process@L37` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [代码事实] 处理旋转关节角、方向或连续化；Godot 节点旋转使用弧度。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 126-131 | `private Vector2 PickupGlobalPosition() / float angle = _controller.EndEffector.GlobalRotation; / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [场景事实] 规划使用统一坐标系，避免父节点变换造成位置/方向混用。 |

### `private void Fail(string message)`

| 项目 | 内容 |
|---|---|
| 方法名 | `Fail` |
| 行号 | `ProceduralTransferHeadlessSmoke.cs:L133-L137` |
| 访问级别 | `private` |
| static / instance | 实例方法 |
| 返回值 | `void` |
| 参数 | `string message` |
| 主要作用 | [代码事实] 实现 `Fail` 对应的局部计算、状态转换或辅助操作。 |
| 前置条件 | [代码事实] 参数应符合声明类型；具体数值边界由方法内条件和上游校验决定。 |
| 后置结果 | [代码事实] 通过实例状态、节点写入或被调方法产生结果。 |
| 修改的状态 | [代码事实] 未检测到赋值目标；仍可能通过被调方法产生副作用。 |
| 调用的方法 | [代码事实] `GD.PrintErr, GetTree().Quit, GetTree` |
| 被谁调用 | [代码事实] `TransferMaskHeadlessSmoke._Ready@L56, TransferMaskHeadlessSmoke._Process@L83, TransferMaskHeadlessSmoke.TickShuttleOutbound@L153, TransferMaskHeadlessSmoke.TickShuttleReturnReset@L199, TransferMaskHeadlessSmoke.TickFullCycle@L223, TransferMaskHeadlessSmoke.TickGlobalDefaultReturn@L282, TransferMaskHeadlessSmoke.StartRoute@L363, TransferMaskHeadlessSmoke.OnProgressChanged@L824, ProceduralTransferHeadlessSmoke._Ready@L18, ProceduralTransferHeadlessSmoke._Process@L37, ProceduralTransferHeadlessSmoke.ValidateExtendMeasurement@L95` |
| 失败处理 | [代码事实] 本方法没有显式 throw/out error；失败可能由上游前置校验或被调方法处理。 |
| 机械含义 | [工程推断] 不是直接机械计算，主要支持编排、数据转换或诊断。 |

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 133-137 | `private void Fail(string message) / GD.PrintErr($"[ProceduralTransferHeadlessSmoke] FAIL: {message}"); / …` | [代码事实] 结束节点或 headless 进程。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

## 10. 运行时调用流程

[代码事实] 场景树调用 `_Ready()`、`_Process()`；这些入口再调用文件内的规划、采样、校验或显示方法。

## 11. 机械或数学含义

[数学解释] 文件中的 `Vector2` 采用 Godot 2D 全局/局部坐标；角度在 API 内通常用弧度，面向 UI/日志时才转为度。

## 12. 本科生容易误解的地方

- [代码事实] C# 文件路径不等于命名空间；本审计文件大多位于全局命名空间。
- [代码事实] 冒烟/数值测试通过只证明断言覆盖的范围，不等于视觉效果和真实设备安全已经验证。
- [场景事实] `GlobalPosition` 受父节点 Transform 影响；Marker 绑定错误会让数学正确但视觉位置错误。

## 13. 证据与行号

- [代码事实] 类型声明范围来自 Roslyn 语法树，源文件为 `Scripts/Demos/Transfer/Procedural/ProceduralTransferHeadlessSmoke.cs`。
- [代码事实] 方法、成员和逐段说明的行号以提交 `c018426147a37a41c68347e378edeff76e2b37d2` 的当前工作区内容为准。
- [代码事实] 语法诊断错误数：0。
