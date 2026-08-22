# 机械臂尺寸与 UI 适配治理方案

## 1. 结论

后续不要让算法尺寸、场景像素尺寸和 UI 布局尺寸继续混用。推荐建立三层适配：

1. **Robot profile**：机械臂真实或模型尺寸，作为 IK/FK 的唯一事实源。
2. **Scene rig calibration**：把模型单位映射到 Godot 场景单位，负责节点原点、方向、缩放、贴图 pivot 和视觉残差。
3. **UI layout adapter**：只负责控件响应式布局、缩放和显示格式，不参与运动学计算。

IK、FK、安全投影、关节限位、速度/加速度约束都应在 Robot profile 的模型单位中计算；Godot 场景只通过 adapter 接收已经验证过的姿态。

## 2. 当前风险

当前项目中“尺寸”至少有三种含义：

| 尺寸类型 | 当前位置 | 风险 |
| --- | --- | --- |
| 算法尺寸 | `RobotProfiles.cs`、各 Demo Controller 默认值 | 参与 IK/FK 与安全投影，必须可验证。 |
| 场景尺寸 | `.tscn` 中 Joint/EndEffector 的位置、pivot、贴图尺寸 | 会影响视觉机械臂是否和算法 profile 一致。 |
| UI 尺寸 | Control 节点、Slider、Label、窗口分辨率 | 不应反向影响算法，但当前容易和场景像素混在一起理解。 |

因此，适配问题不应该通过“在 Controller 里改几个长度常量”解决。那会让同一个尺寸同时承担机械定义、视觉补偿和 UI 缩放三种职责。

## 3. 推荐 module 与 seam

```mermaid
flowchart LR
	Profile[Robot profile] --> Kernel[Kinematics module]
	Scene[Scene rig calibration] --> Mapper[Visual pose mapper]
	Kernel --> Mapper
	Mapper --> Godot[Godot visualization adapter]
	UI[UI layout adapter] --> Godot
	Kernel --> Validation[Motion validation module]
	Scene --> Validation
```

| Module | Interface 应暴露的事实 | Implementation 负责隐藏的复杂度 |
| --- | --- | --- |
| Robot profile | 连杆长度、工具偏置、取片偏置、关节限位、速度/加速度约束、单位 | 不同型号机械臂的参数来源和兼容旧字段。 |
| Scene rig calibration | 场景原点、坐标轴、统一缩放、贴图 pivot、节点绑定、允许残差 | 从 `.tscn` 或导出资源读取视觉几何，并验证它是否匹配 profile。 |
| Visual pose mapper | `Pose -> Godot node transforms` | Y 轴方向、贴图偏心、节点层级旋转、视觉缩放补偿。 |
| UI layout adapter | 视口尺寸、DPI/缩放、面板布局、单位显示 | 响应式布局、Slider 显示范围、数值格式，不参与 IK。 |

这个 seam 的目标是获得 locality：改机械臂尺寸时只改 profile；改贴图或场景节点时只改 calibration；改 UI 响应式布局时不碰 IK/FK。

## 4. 场景到模型的适配算法

推荐使用二维相似变换校准，而不是散落的硬编码比例：

```text
p_scene = origin + scale * basis * p_model
```

其中：

- `p_model` 是算法坐标中的点，单位建议统一为 mm 或明确的 model unit。
- `p_scene` 是 Godot 场景坐标。
- `origin` 是 Joint2 或机械臂基座在 Godot 场景中的位置。
- `scale` 是 model unit 到 scene unit 的比例。
- `basis` 是二维正交基，显式处理 Godot Y 轴方向、场景旋转和镜像。

如果有多个标定点，可以用最小二乘相似变换：

```text
minimize Σ || scene_i - (origin + scale * basis * model_i) ||²
```

可用标定点包括 Joint2、Joint3、Joint4、EndEffector pickup anchor。求得 `origin/scale/basis` 后，必须记录最大残差：

```text
maxResidual <= tolerance
```

残差超过阈值时应阻断场景运行或给出明确降级状态，不能静默使用错误视觉几何。

## 5. 运行时流程

推荐的运行链路：

1. UI 或 Demo 状态机提出目标位姿，目标先转换到模型单位。
2. IK 在模型单位中求解，保留不可达投影、关节限位和残差结果。
3. 动画层只在关节空间插值目标角，避免每帧重新独立 IK 导致分支跳变。
4. FK 用当前关节角计算模型位姿，作为视觉姿态和验收残差的事实源。
5. Visual pose mapper 把模型位姿映射到 Godot 节点。
6. UI layout adapter 只显示状态、数值和告警，不修改运动学结果。

安全投影也必须发生在模型空间。不要在屏幕坐标或贴图坐标里投影不可达目标，否则机械可达域会随 UI 缩放变化。

## 6. UI 适配策略

UI 的治理原则是“布局适配，不驱动算法适配”：

- 机械臂视图放在独立 viewport 或 Node2D rig 中，可缩放、平移、居中。
- 控制面板使用 Godot Control/Container/Anchor 响应式布局。
- Slider 范围来自 Robot profile 的单位和限位，不来自贴图尺寸。
- 显示单位要明确，例如 `mm`、`deg`、`model unit`，避免把 scene pixel 当作真实长度。
- 录制/演示分辨率变化时，只改变 viewport scale 和 UI layout，不改变 profile。

## 7. 推荐落地顺序

1. 新增 `RobotProfileResource` 或等价配置资源，把标准臂、紧凑臂、基础探索臂参数从 Controller 默认值中抽离。
2. 新增 `SceneRigCalibration`，让每个可运行场景声明 profile、基座节点、关节节点、工具节点、单位比例和残差阈值。
3. 扩展 `SceneAssemblyContractTests`：读取 `.tscn`，验证 Joint 间距、工具偏置和 calibration 残差。
4. 把五个 Transfer Demo 的私有长度常量迁到 profile，Controller 只选择 profile 和提交目标位姿。
5. 把基础探索场景单独标记为 legacy/basic profile，不要求它们立即满足产品化 Wafer profile，但必须在文档中可区分。
6. 最后再做 UI 响应式改造，避免把视觉重排和算法迁移混在同一轮变更里。

## 8. 验收门槛

后续每次改尺寸至少要过以下检查：

- `dotnet test` 中的 profile/FK/IK 往返测试通过。
- 场景装配测试确认 `.tscn` 节点几何与 profile/calibration 匹配。
- Godot headless 能加载相关场景，无脚本绑定和 NullReference 错误。
- 不可达目标投影状态可观测：请求目标、有效目标、残差、投影原因都有记录。
- UI 缩放前后，同一模型目标得到的关节角一致。

这套方案的核心是把尺寸适配做成一个 deep module：调用者只需要知道“我选择哪个 profile 和哪个 scene calibration”，而不需要在每个 Controller 里理解贴图 pivot、坐标轴、缩放比例和 UI 分辨率。

## 9. Qt Widgets + VTK 迁移补充

迁移后继续保留“模型—标定—视图”三层，不能把 Godot 的像素值直接替换为 QWidget 或 VTK 窗口像素：

| 层 | 目标数据 | 禁止耦合 |
| --- | --- | --- |
| Robot/Profile | 连杆长度、工具偏置、关节限位、容差，使用明确模型单位 | QWidget 尺寸、DPI、actor bounds |
| SceneCalibration | 基座、工位、Home、Inline、坐标系与模型单位到设备单位换算 | 相机缩放、屏幕分辨率 |
| ViewProfile | VTK 相机、正交范围、actor 视觉比例、Qt 响应式布局、DPI | 回写运动学长度或目标位置 |

第一阶段为保持与 Godot 参考实现可比，允许把现有场景单位作为 `model_unit` 导入，但 UI 不得显示为 mm。建立真实设备标定后再显式提供 `model_unit_to_mm`，并通过同一组姿态验证换算前后关节角不变。

VTK 坐标转换必须集中在 `WorldToVtkTransform`：至少声明原点、X/Y/Z 方向、Godot 屏幕 Y 向下到目标右手坐标的符号转换，以及弧度角方向。Qt 的 High-DPI 缩放和窗口 resize 只影响相机/布局，不影响 `SimulationSnapshot`。

迁移验收增加：

- 同一 profile、calibration 和目标位姿在 C# 与 C++ 中产生同状态、同投影原因和容差内一致的关节解；
- 调整 QWidget 尺寸、系统缩放率或 VTK 相机后，核心关节角和 TCP 不变；
- VTK actor 的末端位置与 C++ FK 结果在模型坐标容差内一致；
- 任何显示比例变化均不能改变路径规划、可达性或 Pick/Place 判定。
