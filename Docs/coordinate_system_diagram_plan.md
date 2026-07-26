# 多坐标系总体图设计方案

## 1. 设计目标

本方案为第二阶段的 TikZ 插图和正文修订提供统一坐标约定。它解决三个问题：

1. 避免把机械数学坐标、Godot 画布坐标和设备像素混为同一空间；
2. 避免使用同一个下标同时表示 Screen、Station 或 Prismatic；
3. 让正运动学、工位参数化和渲染映射共享一套可追踪符号。

## 2. 坐标系命名

建议用下表替换当前分散的 \(\Sigma_0,\Sigma_1,\Sigma_2,\Sigma_3,\Sigma_P,\Sigma_S\) 表述。

| 坐标系 | 中文名称 | 原点与方向 | 固定/随动属性 | 主要用途 | 当前代码对应 |
|---|---|---|---|---|---|
| \(\Sigma_W\) | 机械世界坐标系 | 选定场景参考原点；\(x\) 向右、\(y\) 向上 | 固定在设备场地 | 设备布局、工位和基座位姿 | Godot 全局位置经 \(y\) 轴反射后的数学表示 |
| \(\Sigma_C\) | Godot Canvas 坐标系 | 画布原点；\(x\) 向右、\(y\) 向下 | 固定在 Godot 画布 | Node2D 全局变换和绘制 | `Node2D.GlobalTransform` |
| \(\Sigma_V\) | Viewport 坐标系 | 当前视口左上角；\(x\) 向右、\(y\) 向下 | 随 Camera2D 观察变换变化 | 画布到视口的可见区域 | 根 `Window` / `Viewport.canvas_transform` |
| \(\Sigma_D\) | 设备像素坐标系 | 显示设备输出区域左上角 | 受窗口、系统缩放和显示设备影响 | 最终显示像素 | 操作系统和显示设备，不进入运动学 |
| \(\Sigma_B\) | 机械臂基座坐标系 | Joint2 转轴中心 | 基础 Demo 固定；Arm1 随 P 导轨平移 | 串联链根坐标 | `BaseOrigin` / `Arm1BaseMover` |
| \(\Sigma_2\) | Joint2 坐标系 | Joint2 转轴中心 | 随基座和平移关节运动，并随 \(q_2\) 转动 | 第一段主臂 | `Joint2` |
| \(\Sigma_3\) | Joint3 坐标系 | Joint3 转轴中心 | 随上游关节运动，并随 \(q_3\) 相对转动 | 第二段主臂 | `Joint3` |
| \(\Sigma_4\) | Joint4 坐标系 | Joint4 转轴中心（腕点） | 随上游关节运动，并随 \(q_4\) 相对转动 | 工具姿态补偿 | `Joint4` |
| \(\Sigma_T\) | 工具安装坐标系 | 末端执行器安装原点 | 随全部关节运动 | 片叉视觉与安装定义 | `EndEffector` |
| \(\Sigma_{\mathrm{TCP}}\) | 承片点坐标系 | 实际取放片点 | 随工具运动 | 轨迹目标、正逆运动学验收 | `PickupGlobalPosition` |
| \(\Sigma_K\) | 工位坐标系 | 工位取放目标或标定原点 | 固定在设备场景 | 工位进出方向、Inline 和偏置 | `TransferStationNode` / Marker |

### 2.1 命名兼容策略

- \(\Sigma_B\) 取代旧 \(\Sigma_0\)，使“基座”语义直接可见。
- \(\Sigma_2,\Sigma_3,\Sigma_4\) 与项目节点 Joint2/3/4 对齐。
- \(\Sigma_{\mathrm{TCP}}\) 取代旧 \(\Sigma_P\)，避免下标 P 与平移关节 P 混淆。
- \(\Sigma_K\) 表示工位，避免 \(\Sigma_S\) 同时被理解为 Screen 或 Station。
- \(\Sigma_C,\Sigma_V,\Sigma_D\) 只用于渲染链，不参与机械臂连杆长度和关节变量定义。

## 3. 统一方向、单位与角度约定

- 机械数学空间 \(\Sigma_W,\Sigma_B,\Sigma_2,\Sigma_3,\Sigma_4,\Sigma_T,\Sigma_{\mathrm{TCP}},\Sigma_K\)：\(x\) 向右、\(y\) 向上、逆时针为正。
- Godot Canvas、Viewport 和设备像素空间：默认 \(x\) 向右、\(y\) 向下；Godot `Node2D.Rotation` 的数值方向与数学正角需要通过 \(y\) 轴反射关系解释。
- 长度统一使用项目逻辑长度 MU。它是 Godot 2D 场景中的模型单位，不宣称为毫米。
- 角度推导使用 rad；界面显示可使用 degree，但不得在公式中混用。

## 4. 总体图内容

### 4.1 图题与插入位置

- 图题：`PRRR 机械臂的机械坐标系、工具坐标系与工位坐标系`
- 标签：`\label{fig:coordinate-system-overview}`
- 建议位置：第二章坐标系定义之后、Godot 映射小节之前。
- 生成方式：纯 TikZ 矢量图；不需要 Image Generation 底图。

### 4.2 图中机械对象

图中绘制：

- 一条受约束 P 导轨；
- 基座和 Joint2、Joint3、Joint4；
- 两段主臂和片叉；
- TCP；
- 一个工位及其进出方向；
- Dock A / Dock B 的示意位置；
- 基座平移量 \(s_1\)；
- 关节角 \(q_2,q_3,q_4\)；
- 连杆长度 \(l_1,l_2\)；
- 工具局部偏移 \(\mathbf r_{\mathrm{tool}}\)；
- 基座位置 \(\mathbf p_B\) 和承片点位置 \(\mathbf p_{\mathrm{TCP}}\)；
- 工位运动方向 \(\mathbf e_m\) 与切向 \(\mathbf e_t\)。

### 4.3 坐标轴绘制层级

1. 左下角绘制固定的 \(\Sigma_W\)；
2. 基座中心绘制 \(\Sigma_B\)；
3. Joint2/3/4 分别绘制 \(\Sigma_2,\Sigma_3,\Sigma_4\)，轴随累计关节角旋转；
4. 工具安装点绘制 \(\Sigma_T\)；
5. 承片点绘制较小的 \(\Sigma_{\mathrm{TCP}}\)；
6. 工位目标绘制 \(\Sigma_K\)，其 \(x_K\) 轴与进出方向 \(\mathbf e_m\) 对齐。

渲染坐标 \(\Sigma_C,\Sigma_V,\Sigma_D\) 不叠加到这张机械图中，以免信息过载；它们单独出现在 Godot 映射图。

## 5. 坐标变换关系

第二阶段正文应在图后给出如下层级：

\[
{}^W\mathbf T_{\mathrm{TCP}}
=
{}^W\mathbf T_B
{}^B\mathbf T_2
{}^2\mathbf T_3
{}^3\mathbf T_4
{}^4\mathbf T_{\mathrm{TCP}}.
\]

其中：

- \({}^W\mathbf T_B\) 包含 P 导轨的平移；
- \({}^B\mathbf T_2\) 包含 \(q_2\)；
- \({}^2\mathbf T_3\) 包含 \(l_1\) 与 \(q_3\)；
- \({}^3\mathbf T_4\) 包含 \(l_2\) 与 \(q_4\)；
- \({}^4\mathbf T_{\mathrm{TCP}}\) 包含工具局部偏移。

基础单臂中 \({}^W\mathbf T_B\) 为常量；TransferMask Arm1 中其平移部分随 \(s_1\) 变化。

## 6. 固定与随动属性

| 对象 | 基础单臂 | TransferMask Arm1 | TransferMask Arm2 |
|---|---|---|---|
| \(\Sigma_W\) | 固定 | 固定 | 固定 |
| \(\Sigma_K\) | 固定 | 固定 | 固定 |
| \(\Sigma_B\) | 固定 | 沿 Dock A—B 轴平移 | 固定 |
| \(\Sigma_2\) | 随 \(q_2\) | 随 \(s_1,q_2\) | 随 \(q_2\) |
| \(\Sigma_3\) | 随 \(q_2,q_3\) | 随 \(s_1,q_2,q_3\) | 随 \(q_2,q_3\) |
| \(\Sigma_4,\Sigma_T,\Sigma_{\mathrm{TCP}}\) | 随全部转角 | 随 \(s_1\) 和全部转角 | 随全部转角 |

## 7. 代码映射

| 论文概念 | 数学符号 | 代码对象 | 文件 / 函数 | 说明 |
|---|---|---|---|---|
| 基座位置 | \(\mathbf p_B\) | `BaseOrigin.GlobalPosition` | `ProceduralTransferController.cs` | 基础 Demo 中为固定值 |
| 基座平移 | \(s_1\) | `Arm1BaseMover.GlobalPosition` | `TransferMaskDemoController.cs`，`TryWriteArm1BasePosition()` | 仅沿标定轴变化 |
| 基座轴 | \(\mathbf e_P\) | `TransferBaseAxis` | `TransferBaseAxis.TryCreate()`、`TryConstrain()` | 当前要求水平且限制在 Dock A—B |
| Joint2 | \(q_2\) | `Joint2.Rotation` | 两个 Demo 控制器的 `ApplyPose()` 或写回逻辑 | 第一转动关节 |
| Joint3 | \(q_3\) | `Joint3.Rotation` | 同上 | 第二转动关节 |
| Joint4 | \(q_4\) | `Joint4.Rotation` | 同上 | 工具姿态补偿关节 |
| TCP | \(\mathbf p_{\mathrm{TCP}}\) | `PickupGlobalPosition` | `ProceduralTransferController.cs` | 当前实际取放片位置 |
| 工具偏移 | \(\mathbf r_{\mathrm{tool}}\) | `ToolLocalOffset` | `ProceduralTransferController.cs` | Joint4 到 TCP 的局部向量 |
| 工位方向 | \(\mathbf e_m,\mathbf e_t\) | Station / Planner 数据 | `TransferStationNode`、`TransferStationMotionPlanner` | 用于局部路径参数化 |

## 8. 图注草案

> 图中 \(\Sigma_W\) 与工位坐标系 \(\Sigma_K\) 固定在设备场景中；\(\Sigma_B\) 在基础单臂和 Arm2 中固定，在 TransferMask Arm1 中随平移量 \(s_1\) 沿标定导轨移动。Joint2、Joint3 和 Joint4 坐标系依次随机械臂运动，工具坐标系 \(\Sigma_T\) 与承片点坐标系 \(\Sigma_{\mathrm{TCP}}\) 位于串联链末端。所有机械推导采用 \(x\) 向右、\(y\) 向上、逆时针为正的数学约定。

## 9. 第二阶段校验项

- 坐标系下标不再与 P 关节、Screen 或 Station 冲突；
- 图中累计角与正文正运动学一致；
- 工具偏移起点必须是 Joint4 腕点，而不是图片边界；
- 工位方向与第八章 Motion Axis / Inline 定义一致；
- 图中 P 轴只绘制当前已验证的单轴模式；
- 所有坐标轴文字在 A4 打印尺寸下可辨认；
- 正文和图中单位统一为 MU 与 rad。
