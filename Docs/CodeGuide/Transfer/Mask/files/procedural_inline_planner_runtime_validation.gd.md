# procedural_inline_planner_runtime_validation.gd

> Git HEAD：`c018426147a37a41c68347e378edeff76e2b37d2`；行号与内容基于审计结束时的最终工作区；源文件：`Scripts/Demos/Transfer/Procedural/Diagnostics/procedural_inline_planner_runtime_validation.gd`。

## 1. 一句话作用

[代码事实] 从 Godot 运行时加载程序化单叉场景，分别执行 Legacy 与 Optimized 模式并汇总验证结果。

## 2. 文件在项目中的位置

- [代码事实] 核心范围 GDScript，物理行数 130。
- [代码事实] 文件继承 `SceneTree`，用作命令行入口而不是场景中的可视节点。

## 3. 该文件解决什么问题

[代码事实] 它在真实 Godot 运行时加载程序化场景，切换规划模式并检查结果，补足纯 C# 静态测试无法覆盖的场景装配。

## 4. using 与命名空间

[代码事实] GDScript 没有 C# `using` 或命名空间；`extends SceneTree` 决定其运行入口。

## 5. 定义的类型

| 类型 | 基类 | 行号 | 职责 |
|---|---|---:|---|
| 脚本类 | `SceneTree` | 1-130 | [代码事实] 命令行运行时验证器。 |

## 6. 继承、组合和引用关系

[代码事实] 通过 `load()` 和实例化场景组合 `ProceduralTransferController`，不继承控制器。

## 7. 字段、属性、事件与常量

| 名称 | 类型 | 默认值 | 作用 | 生命周期 |
|---|---|---|---|---|

## 8. 方法索引

| 方法 | 行号 | 参数 | 作用 |
|---|---:|---|---|
| `_init` | 7-9 | `` | [代码事实] 实现 `_init` 对应的局部计算、状态转换或辅助操作。 |
| `_run` | 10-127 | `` | [代码事实] 实现 `_run` 对应的局部计算、状态转换或辅助操作。 |
| `_fail` | 128-130 | `message: String` | [代码事实] 实现 `_fail` 对应的局部计算、状态转换或辅助操作。 |

## 9. 逐段代码说明

### `_init()`

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 7-9 | `func _init() -> void: / call_deferred("_run")` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `_run()`

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 10-15 | `func _run() -> void: / Engine.time_scale = 4.0 / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 17-19 | `var scene: Node = packed.instantiate() / root.add_child(scene) / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 21-32 | `var run_button := scene.get_node_or_null("CanvasLayer/ControlPanel/RunButton") as Button / var auto_loop := scene.get_node_or_null("CanvasLayer/Contr…` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 33-37 | `axis_slider == null or offset_slider == null or inline_slider == null or \ / speed_slider == null or phase_label == null or joint2 == null or \ / …` | [代码事实] 返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 39-44 | `side_slider.value = 0 / axis_slider.value = 500 / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |
| 46-53 | `var completed_cycles := 0 / for mode in [MODE_LEGACY, MODE_OPTIMIZED]: / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 55-66 | `for cycle in range(10): / var expected_next_button := "Run place" if run_button.text == "Run pick" else "Run pick" / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 67-78 | `_fail("non-finite joint angle, mode=%s cycle=%s" % [mode, cycle]) / return / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 79-82 | `if phase_label.text.find("Idle") == -1: / saw_motion = true / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 84-95 | `if not saw_motion or phase_label.text.find("Idle") == -1: / _fail("cycle timeout, mode=%s cycle=%s phase=%s" % [mode, cycle, phase_label.text]) / …` | [代码事实] 检查条件并选择失败或分支路径；计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 96-98 | `[mode, cycle, (returned_home - home).length()]) / return / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 将本层结果交给调用者，保持规划、执行和显示职责分离。 |
| 100-111 | `# Auto Loop覆盖：在优化模式下观察至少3个完整往返，再主动关闭。 / scene.set("InlinePlanner", MODE_OPTIMIZED) / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 112-120 | `auto_frames += 1 / var is_idle := phase_label.text.find("Idle") != -1 / …` | [代码事实] 计算并写入局部变量、缓存或节点属性；返回计算结果或提前终止当前路径。 | [代码事实] 显式控制分支和循环边界，使非法配置在产生关节写入前被识别。 |
| 122-127 | `print(( / "[InlinePlannerRuntimeValidation] COMPLETE manual_cycles=%s auto_cycles=%s " + / …` | [代码事实] 计算并写入局部变量、缓存或节点属性。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

### `_fail(message: String)`

| 行号 | 代码摘要 | 解释 | 为什么这样写 |
|---:|---|---|---|
| 128-130 | `func _fail(message: String) -> void: / push_error("[InlinePlannerRuntimeValidation] FAIL: %s" % message) / …` | [代码事实] 声明参数/成员或调用辅助函数完成当前局部步骤。 | [工程推断] 将相关步骤放在同一局部块，便于保持状态更新顺序和定位运行证据。 |

## 10. 运行时调用流程

[代码事实] `_init()` 启动 `_run()`；`_run()` 加载场景、执行两种模式并在失败时调用 `_fail()`，最终退出 SceneTree。

## 11. 机械或数学含义

[工程推断] 本文件不实现运动学；它把规划模式、工位参数和运行结果串成系统级验证。

## 12. 本科生容易误解的地方

- [代码事实] Headless 通过只说明场景和逻辑可运行，不等于视觉效果、曲率或真实硬件安全已验证。
- [代码事实] GDScript 的动态调用依赖节点方法名，静态 C# 编译无法发现所有拼写错误。

## 13. 证据与行号

- [代码事实] 全部说明基于 `Scripts/Demos/Transfer/Procedural/Diagnostics/procedural_inline_planner_runtime_validation.gd:L1-L130`。
