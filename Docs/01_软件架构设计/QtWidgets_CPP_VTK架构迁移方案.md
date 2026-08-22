# Qt Widgets C++ + VTK 架构迁移方案

更新日期：2026-08-22
状态：迁移讨论基线；尚未创建 C++ 工程，尚未完成 Qt/VTK 环境验证。

## 1. 推荐结论

建议采用“行为保持式渐进迁移”，不做一次性重写：

1. 保留当前 Godot 4.5 + C# 工程作为可运行参考实现和结果校验器；
2. 先将运动学、路径规划、运动采样、状态机与验证规则迁入不依赖 Qt、VTK 的 C++ 核心库；
3. Qt Widgets 负责桌面界面、用户输入、状态列表和应用生命周期；
4. VTK 负责机械臂、Wafer、工位和路径的可视化，不参与 IK、路径规划或业务状态判定；
5. 第一条纵向切片选择 TransferMask 的 `EA ↔ EB` shuttle：覆盖路由、单臂取放、状态进度、Wafer 归属和画面更新，但范围足够小；
6. 第一阶段用 VTK 正交相机复现当前二维空间关系，不在框架迁移时同时引入三维动力学、真实毫米标定或设备控制。

当前算法可以作为迁移基线，但“算法成熟”与“当前工作区全部契约通过”需要分开表述。2026-08-22 实测主项目能够编译；156 项纯 C# 测试中 153 项通过，3 项失败均与主场景切换及 GDScript 资源检查规则未同步有关，尚未发现这 3 项直接否定 FK/IK 或 TransferMask 路径算法。

## 2. 已确认的当前事实

| 事实 | 当前证据 | 迁移含义 |
| --- | --- | --- |
| 当前技术栈为 Godot 4.5、C#、.NET 8 | `project.godot`、`PRRR-Arm.csproj` | 不能直接复用二进制；需要移植 C# 算法并保留对照验证。 |
| 默认入口已改为 DemoShowcase | `run/main_scene="res://PRRR_Arm/DemoShowcase/demo_showcase.tscn"` | 旧文档和测试仍假定 `BasicExploration/main_ui.tscn`，需先修复基线。 |
| TransferMask 已使用共享运动学与共享径向规划器 | `TransferMaskDemoController.cs`、`TransferStationMotionPath.cs`、`TransferJointSpaceRadialPath.cs` | TransferMask 比五个早期 Demo 更适合作为 C++ 迁移主线。 |
| 五个早期搬运 Demo 仍保留私有 IK/采样实现 | Procedural、Bezier、DualFork、TransWafer、MovingBase Controller | 这些实现用于回归参考，不应逐份原样搬进 C++。 |
| 所谓“Core”仍依赖 Godot 类型 | `PlanarArmKinematics.cs`、`ArcLengthMotionProfile.cs` 使用 `Godot.Vector2/Mathf` | C++ 迁移前需先抽取平台无关数学类型和接口契约。 |
| 当前场景单位是像素式模型单位 | 现有算法文档和 `.tscn` 节点 | 迁移不能直接把数值标成 mm；需要独立的单位/标定层。 |
| 本机尚未发现 CMake、Ninja、MSVC、Qt SDK、VTK 或 vcpkg 命令 | 2026-08-22 环境探测 | 目标技术栈尚未建立，当前只能完成架构和迁移设计，不能声称 Qt/VTK 已可构建。 |

## 3. 目标架构

```mermaid
flowchart LR
    Input[Qt Widgets 输入与命令] --> App[Application / Simulation Engine]
    Config[Robot / Station / Route 配置] --> App
    App --> Core[C++ Domain Core]
    Core --> Kinematics[FK / IK / 投影 / 连续分支]
    Core --> Motion[轨迹 / 弧长 / 关节空间采样]
    Core --> Validation[限位 / 残差 / 拓扑 / 状态门控]
    App --> Snapshot[Simulation Snapshot]
    Snapshot --> QtModel[Qt ViewModel / QAbstractItemModel]
    Snapshot --> VtkAdapter[VTK Visualization Adapter]
    QtModel --> Widgets[QMainWindow / Dock / Panel]
    VtkAdapter --> Scene[Actors / Transforms / Paths]
```

### 3.1 C++ Domain Core

目标是一个可在命令行和单元测试中运行的普通 C++ 库，不包含 `QObject`、`QWidget`、`vtkActor` 或 OpenGL 类型。

建议职责：

- `geometry`：`Vec2`、角度、坐标系、长度单位和容差；
- `kinematics`：`PlanarArmGeometry`、`PlanarJointPose`、FK/IK、可达域投影、等价角选择；
- `motion`：弧长速度曲线、关节空间 `1:-2:1` 径向运动、FoldThrough；
- `planning`：工位局部路径、Arm1/Arm2 路径与路由规则；
- `validation`：残差、关节限位、拓扑、输入有限性和执行门控；
- `domain`：机械臂、工位、路线步骤、Wafer 归属与执行阶段。

迁移时建议把算法标量由 `float` 提升为 `double`，但验收应使用明确容差，不用逐位相等。可达域投影继续保留，并沿用结构化结果：请求目标、有效目标、投影原因、关节解、FK 回代残差和执行状态都必须可观测。

### 3.2 Application / Simulation Engine

该层推进搬运状态机，输入为命令和时间步，输出单一的 `SimulationSnapshot`。它不直接操作 QWidget 或 VTK actor。

```text
Command + dt
→ Route/Station lookup
→ Planner
→ Motion sampling
→ Validation gate
→ Wafer ownership / execution phase
→ SimulationSnapshot
```

Qt 的 `QTimer` 只负责调度刷新。仿真时间必须由独立时钟或固定步长推进，避免窗口阻塞、屏幕刷新率或 VSync 改变算法结果。

### 3.3 Qt Widgets Adapter

- `QMainWindow`：应用壳、菜单、工具栏和停靠面板；
- `QAbstractItemModel`：路线、工位、当前阶段和诊断列表；
- `QWidget/QDockWidget`：参数、控制、状态和调试面板；
- Qt signal/slot：用户命令与快照通知；
- 不在 slot 中写 IK 公式，不从控件像素值直接推导机械尺寸。

### 3.4 VTK Visualization Adapter

VTK adapter 只把 `SimulationSnapshot` 映射为可视对象：

- 关节角 → `vtkTransform`；
- 连杆、基座、片叉、Wafer、工站 → `vtkActor`；
- 路径 → `vtkPolyData/vtkPolyLine`；
- 当前、完成、等待、异常状态 → actor 属性或独立 overlay；
- 相机与窗口尺寸 → 视图配置，不回写算法尺寸。

Qt Widgets 中建议使用 `QVTKOpenGLNativeWidget` 承载 `vtkGenericOpenGLRenderWindow`。应用创建 `QApplication` 前设置 `QVTKOpenGLNativeWidget::defaultFormat()`；实际版本需要在目标机器上编译验证。

## 4. Godot 到 Qt/VTK 的映射

| 当前 Godot/C# 概念 | Qt/VTK 目标 | 迁移规则 |
| --- | --- | --- |
| `Godot.Vector2/Mathf` | 核心自有 `Vec2` + `<cmath>` | 不让 Qt/VTK 数学类型进入核心。 |
| `Node2D` 关节层级 | VTK actor + transform 层级 | 只消费关节姿态，不在 actor 中求 IK。 |
| `_Process(delta)` | SimulationClock + Qt 调度器 | 时间推进与窗口刷新解耦。 |
| `.tres` profile/route | 版本化 JSON 或其他显式配置 | 含 schema 版本、单位、坐标系和默认值；加载后转成强类型对象。 |
| `.tscn` Marker | `SceneCalibration` 配置 | 工位、基座、Home、Inline 点不再隐含在画面节点中。 |
| CanvasLayer/Control | QWidget/QDockWidget/Model-View | UI 状态来自 snapshot，不直接读取 renderer 内部状态。 |
| Sprite2D/Polygon2D/Path2D | VTK actors/polydata 或 Qt overlay | 第一阶段使用正交视图保持二维空间关系。 |
| Godot signal | Qt signal/slot | 只存在于 adapter/application 边界。 |
| `GD.PushWarning/Error` | 结构化诊断 + 日志 sink + UI 状态 | 告警必须带代码、对象、阶段和可执行处理。 |

## 5. 建议的工程目录

第一阶段建议在同一仓库新增隔离目录，保留 Godot 实现直到迁移验收：

```text
NativeApp/
├─ CMakeLists.txt
├─ cmake/
├─ config/
├─ src/
│  ├─ core/
│  │  ├─ geometry/
│  │  ├─ kinematics/
│  │  ├─ motion/
│  │  ├─ planning/
│  │  └─ validation/
│  ├─ domain/
│  ├─ application/
│  ├─ adapters/
│  │  ├─ qt/
│  │  └─ vtk/
│  └─ ui/
├─ resources/
└─ tests/
   ├─ core/
   ├─ contracts/
   ├─ integration/
   └─ visual/
```

本轮只确定目录职责，不创建空架构或占位类。第一批文件应围绕一个可运行纵向切片产生。

## 6. 分阶段迁移

### M0：冻结参考基线

输入：当前 Godot 工作区。
输出：可追溯 commit/tag、绿色或有解释的测试基线、Golden Fixture。
完成条件：

- 修复 3 项因主场景/资源规则过时而失败的测试，或明确更改契约；
- 导出固定输入的 FK/IK、投影、FoldThrough、路径采样和状态机快照；
- 不使用 C# `Random` 与 C++ 随机数生成器分别生成样本，而是冻结同一组显式数值 fixture；
- 记录场景单位、角度单位、坐标轴方向和容差。

### M1：C++ Headless Core

输入：Golden Fixture 和现有算法说明。
输出：无 Qt/VTK 依赖的 `prrr_core` 与自动测试。
完成条件：

- FK/IK、投影、限位、解缠和退化输入结果与参考实现一致；
- 关节空间径向路径和 FoldThrough 满足同一不变量；
- 测试可由 CTest 独立运行；
- 任何失败返回结构化结果，不使用渲染层状态作为判断依据。

### M2：Qt + VTK 最小可视闭环

输入：一个固定 `SimulationSnapshot`。
输出：QMainWindow、QVTKOpenGLNativeWidget、正交相机与可更新机械臂。
完成条件：

- 窗口缩放和 DPI 改变不影响模型坐标与关节角；
- 一组固定关节角的 TCP 位置与核心 FK 一致；
- VTK 只读 snapshot，不拥有算法状态。

### M3：EA ↔ EB 纵向切片

输入：`ea_eb_shuttle.tres` 的语义化等价配置。
输出：Qt 控制、路线状态、单臂取放、Wafer 归属和 VTK 动画。
完成条件：

- 状态顺序与当前 TransferMask 一致；
- 取片/放片只在残差和状态门控通过后切换归属；
- 路径、关节角、TCP、执行阶段和进度可导出并与 Godot trace 对比；
- 至少完成一次自动化闭环，不依赖人工观察判断成功。

### M4：完整 TransferMask

依次迁移 Arm1 基座轴与 Action Zero、Arm2 Front/Rear/FoldThrough、完整 route、工位层、适配参数与诊断。每增加一类能力，先增加契约 fixture 和失败路径，再接 UI。

### M5：切换主实现

只有当 Qt/VTK 版本完成核心、集成、视觉和打包验收后，才讨论停用 Godot。Godot 工程在此之前是可回退参考，不应提前删除。

## 7. 验证矩阵

| 层级 | 主要验证 | 通过条件 |
| --- | --- | --- |
| 数值核心 | fixture、边界、退化输入、属性测试 | 状态一致；数值误差在已定义容差内。 |
| 路径 | 端点、单调性、连续性、拓扑、弧长 | 不变量成立；错误路线明确失败。 |
| 状态机 | 命令/时间序列与 Wafer 归属 | 阶段顺序和归属转换一致；异常不继续执行。 |
| Qt adapter | model/view、命令、线程边界 | UI 不拥有算法真值；无跨线程直接操作 QWidget。 |
| VTK adapter | actor/transform/路径映射 | FK 位置一致；缩放/DPI 不改变模型结果。 |
| 集成 | EA↔EB 和完整路线 | 可自动完成；trace 与参考基线一致。 |
| 视觉 | 正交截图、状态层、异常反馈 | 关键对象可辨识；不把像素差异当算法差异。 |
| 发布 | 安装、DLL、许可证清单 | 干净机器可运行；依赖版本与许可证可追溯。 |

## 8. 工具链建议与待验证项

建议新工程采用 CMake + C++20 + MSVC 2022 x64。Qt 建议优先 Qt 6，而不是新建 Qt 5 工程；Qt 官方已将 Qt 5.15 列为标准支持结束。若公司具备商业许可与长期维护要求，可评估 Qt 6.8 LTS；若使用开源许可，需要由项目与法务共同确认 LGPL/GPL 义务、动态链接和部署方式。

VTK 侧需要包含 `GUISupportQt`，并通过 CMake 对 Qt major、编译器、运行库和架构做统一锁定。典型目标为 `QVTKOpenGLNativeWidget + vtkGenericOpenGLRenderWindow`，并使用 `vtk_module_autoinit()`。

当前尚未解决的工具链决策：

1. Qt 商业版还是开源版；
2. Windows 是否是唯一发布平台；
3. Qt/VTK 具体版本与二进制来源（官方安装、源码构建或 vcpkg）；
4. 目标画面长期保持二维，还是第二阶段进入真实三维设备模型；
5. 配置格式及 schema 版本治理方式。

官方资料：

- [Qt Widgets](https://doc.qt.io/qt-6/qtwidgets-index.html)
- [Qt CMake 入门](https://doc.qt.io/qt-6/cmake-get-started.html)
- [Qt 支持版本](https://doc.qt.io/qt-6/qt-releases.html)
- [VTK QVTKOpenGLNativeWidget](https://vtk.org/doc/nightly/html/classQVTKOpenGLNativeWidget.html)
- [VTK Minimal Qt App](https://examples.vtk.org/site/Cxx/Qt/MinimalQtVTKApp/)
- [VTK Qt 双窗口与 CMake 示例](https://examples.vtk.org/site/Cxx/Qt/SideBySideRenderWindowsQt/)
- [VTK 许可证](https://vtk.org/about/)
- [Qt 许可证说明](https://doc.qt.io/qt-6/licensing.html)

## 9. 主要风险

| 风险 | 机制 | 控制方式 |
| --- | --- | --- |
| 迁移时“顺便重写算法” | 无法区分框架差异与算法差异 | Golden Fixture 先行，逐层等价迁移。 |
| Godot 像素坐标直接变成 VTK/mm | 视觉尺寸被误当物理尺寸 | 独立模型单位、标定和视图缩放。 |
| Qt/VTK 类型侵入核心 | 测试困难，后续再换渲染层成本高 | Core 禁止依赖 Qt/VTK。 |
| QTimer/VSync 改变运动结果 | UI 卡顿导致状态跳跃或时序漂移 | 独立仿真时钟与确定性采样。 |
| 只对比截图 | 数学偏差可能被视觉掩盖 | 先比 trace，再做视觉验收。 |
| 一次搬完全部 Demo | 复制现有多事实源和技术债 | 先迁 TransferMask 纵向切片，其他 Demo 只作参考。 |
| 依赖与许可证晚处理 | 工业部署阶段返工 | M0 确认版本、链接方式和许可证。 |

## 10. 当前决策记录

- **CONFIRMED**：目标技术方向为 Qt Widgets C++ + VTK。
- **CONFIRMED**：当前算法作为迁移基础，不在本轮重新设计核心数学思想。
- **PROPOSED**：渐进迁移，Godot 在验收前保留为参考与回退实现。
- **PROPOSED**：第一纵向切片为 TransferMask `EA ↔ EB` shuttle。
- **PROPOSED**：第一阶段保持二维正交表达，之后再决定是否升级真实三维。
- **UNRESOLVED**：Qt 版本/许可、VTK 版本/依赖来源和最终发布平台。
