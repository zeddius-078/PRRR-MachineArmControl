# 新增工程应用章节提纲

审计日期：2026-07-26  
计划章节标题：移动基座机械臂在掩膜传输装备中的工程应用  
计划标签：`\label{chap:mask-transfer-application}`  
插入位置：当前第 7 章之后、当前第 8 章之前  
目标读者：机械设计制造及自动化、机械电子工程等专业本科生

## 1. 本章定位

本章不重复推导固定基座单臂 RRR 的全部运动学，而是回答：

1. 固定基座单臂模型如何扩展到真实多工位装备；
2. 移动基座增加了什么受约束自由度；
3. Arm1 与 Arm2 为什么采用不同工位切换策略；
4. 局部取放片与跨工位切换为什么必须分层；
5. 单臂 Radial/Transition/Inline 思想在工程 Demo 中复用了哪些部分；
6. 工程 Demo 新增了哪些标定、权限、互锁和状态约束；
7. 如何用代码、场景 Marker、自动测试和运行日志共同验证结论。

本章必须持续区分：

- 【源码事实】：当前 C#、场景、Resource 或测试可以直接确认；
- 【建模假设】：为建立经典数学坐标和符号而引入；
- 【改进方案】：当前工程尚未实现或尚未统一的能力。

## 2. 章节结构

### 8.1 工程背景与系统组成

#### 教学目标

先让读者理解“为什么要传输”和“设备里有哪些对象”，再进入自由度和公式。

#### 内容顺序

1. 使用现有 `PRRR_Arm/TransferMaskDemo/00_Full_Preview.png` 展示系统布局；
2. 解释 EFEM、FOUP、Load Lock、真空腔室、工位、机械臂和承片点；
3. 解释 Arm1、Arm2、基座导轨、Dock A/B 和 Action Zero；
4. 说明该场景是 Godot 程序化仿真，不是硬件实验照片；
5. 给出实际完整路由。

#### 必须写清的事实

- Arm1 位于 EFEM/FOUP 一侧，基座可以沿 Dock A/B 标定轴平移；
- Arm2 固定在腔体中心附近；
- S03 同时允许 Arm1 和 Arm2，是当前路由中的明确交接点；
- F01、F02、EA、EB 只允许 Arm1；
- S04 至 S09 只允许 Arm2，S03 除外；
- 完整路由为  
  `F01→EA→EB→S03→S08→S07→S06→S03→F01`。

#### 图

`fig:mask-system-layout`：系统布局图。  
源文件：现有 `00_Full_Preview.png`。  
图题必须说明它是“项目批准布局资源”，不冒充真实硬件照片或测量数据。

### 8.2 从单臂基础模型到工程系统

#### 教学目标

建立“继承关系”：工程系统不是推翻单臂，而是在其外层增加基座轴、工位、路由和互锁。

#### 对比表

| 项目 | 单臂 `ProceduralTransferDemo` | `TransferMaskDemo` |
|---|---|---|
| 基座 | 固定 | Arm1 水平移动，Arm2 固定 |
| 旋转机构 | 一套 RRR | 两套 RRR |
| 工位 | UI 参数化单目标 | 11 个场景工位和两套路由 |
| 局部路径 | Centered 或 Radial/五次 Transition/Inline | Arm1 Centered 或 Radial/三次 Transition/Inline |
| 跨工位 | 单目标动作后回 Home | Action Zero 间切换 |
| Arm2 路径 | 不适用 | 径向/定半径回转/径向 |
| 任务控制 | 单次取放片循环 | 路由步、手臂权限和交接 |
| 时间模型 | 全路径弧长半余弦速度 | Arm1 局部弧长速度；Action Zero/Arm2 分阶段时间 |
| 新约束 | 可达性、连续性 | 再增加 Dock、基座轴、工位能力、极坐标互锁和允许区域 |

#### 必须声明的差异

TransferMask 的 Arm1 `TransferStationMotionPlanner` 当前是独立的三次 Bézier实现。它复用了：

- RRR 运动学内核；
- Centered/Radial/Transition/Inline 分段思想；
- \(1:-2:1\) 径向耦合；
- 分段弧长 LUT；
- 正向路径和反向路径。

它尚未复用最新单臂控制器的：

- 五次 G2 Transition；
- 径向角和裁切搜索；
- C 形候选优先；
- 详细曲率/拐点综合评分。

论文只能写“模型和分段思想复用”，不能写“规划器代码完全共用”。

#### 图

`fig:single-vs-engineering`：单臂基础模型和工程模型对比图。  
源文件：`figures/mask_single_vs_engineering.tex`。

### 8.3 移动基座机械臂运动学

#### 8.3.1 坐标与变量

继续采用全论文统一的经典笛卡尔坐标：

```text
x 向右
y 向上
逆时针为正
```

数学变量不改用项目节点编号，避免同一个 \(q_2\) 在不同章节代表不同关节：

\[
\mathbf q_m
=
\begin{bmatrix}
s_b&q_1&q_2&q_3
\end{bmatrix}^{\mathrm T}.
\]

映射表：

| 数学符号 | 项目变量/节点 |
|---|---|
| \(s_b\) | Arm1 基座沿 A-B 轴的位置 |
| \(q_1\) | Joint2.Rotation |
| \(q_2\) | Joint3.Rotation |
| \(q_3\) | Joint4.Rotation |

#### 8.3.2 Godot 到数学坐标

\[
\mathbf p^{M}
=
\mathbf S(\mathbf p^{G}-\mathbf p_B^{G}),
\qquad
\mathbf S=\operatorname{diag}(1,-1),
\]

\[
q_i^{M}=-q_i^{G}.
\]

#### 8.3.3 基座轴

定义 Dock A 为轴原点，标定方向为：

\[
\mathbf e_b
=
\frac{\mathbf p_{D_B}-\mathbf p_{D_A}}
{\|\mathbf p_{D_B}-\mathbf p_{D_A}\|}.
\]

当前场景中：

\[
\mathbf p_{D_A}^{G}=(983,724),\quad
\mathbf p_{D_B}^{G}=(1088,724),\quad
L_b=105\ \mathrm{MU}.
\]

基座 Mover：

\[
\mathbf p_m(s_b)
=
\mathbf p_{D_A}+s_b\mathbf e_b,
\qquad
s_b\in[0,L_b].
\]

考虑 `BaseOffsetFromMover`：

\[
\mathbf p_b(s_b)
=
\mathbf p_m(s_b)+\mathbf r_{b/m}.
\]

当前场景中该偏移由运行时根据节点全局位置计算，不在论文中假设恒为零。

#### 8.3.4 扩展正运动学

\[
\begin{aligned}
\mathbf p_e
= {}&
\mathbf p_b(s_b)
+\mathbf R(q_1)
\begin{bmatrix}L_1\\0\end{bmatrix}\\
&+\mathbf R(q_1+q_2)
\begin{bmatrix}L_2\\0\end{bmatrix}
+\mathbf R(q_1+q_2+q_3)\mathbf d .
\end{aligned}
\]

其中工程场景：

\[
L_1=L_2=101\ \mathrm{MU},
\qquad
\mathbf d=[157,0]^{\mathrm T}\ \mathrm{MU}.
\]

固定基座是 \(s_b=\text{const}\) 的特例。移动基座没有新增平面 y 向自由度。

#### 小型数值例

Dock A 到 Dock B 的完整移动是：

\[
\Delta s_b=105\ \mathrm{MU},
\qquad
\Delta y_b=0.
\]

`TransferBaseAxis` 对轴外残差超过 `0.5 MU` 的请求返回失败。

#### 图

`fig:moving-base-frame`：移动基座坐标系与 `BaseOffsetFromMover`。  
源文件：`figures/mask_moving_base_frame.tex`。

### 8.4 Action Zero 与跨工位切换

#### 8.4.1 两层运动

局部取放片：

```text
Action Zero
→ Radial
→ Transition（非对心）
→ Inline
→ Station
```

跨工位：

```text
Source Action Zero
→ 基座平移 + Joint2 回转
→ Target Action Zero
```

#### 8.4.2 canonical 约束

用数学关节编号表达：

\[
q_2(t)=q_2^0,\qquad
q_3(t)=q_3^0.
\]

对应项目节点：

```text
Joint3 固定
Joint4 固定
只有 Joint2 回转
```

当前 Godot 场景的 wrapped 角标定为：

```text
Joint3 = -175°
Joint4 = -92.5°
```

这些是 Godot 角，正文不得不经符号转换直接代入经典数学正角公式。

#### 8.4.3 同步时间规律

令：

\[
\sigma(\tau)=3\tau^2-2\tau^3,
\qquad \tau=t/T.
\]

则：

\[
s_b(t)
=(1-\sigma)s_{b,0}
+\sigma s_{b,1},
\]

\[
q_1(t)
=q_{1,0}+\sigma\Delta q_1,
\]

\[
\Delta q_1
=\operatorname{unwrapNear}(q_{1,0},q_{1,1})-q_{1,0}.
\]

持续时间：

\[
T
=
\max
\left(
T_{\mathrm{base}},
\frac{|\Delta q_1|}{\dot q_{1,\max}}
\right).
\]

`TransferArm1ActionZeroPlan` 的实际作用：

1. 验证源/目标 Joint3、Joint4 都匹配 canonical；
2. 对 Joint2 进行最短等价角展开；
3. 同步采样基座与 Joint2；
4. 保持 Joint3/Joint4 固定；
5. 以基座和 Joint2 较慢者决定总时长；
6. 任何 canonical 冲突都失败，不自动退回 Legacy。

#### 为什么不能直接插值全部关节

- Joint3/Joint4 同时插值会破坏统一折叠状态；
- 等价圈未展开会产生不必要的大角度转动；
- 基座平移与三关节扭转叠加会放大末端摆动；
- 机械手没有先退回安全公共姿态时，跨工位路径难以解释和验证。

#### 图

`fig:action-zero-switch`：局部路径与 Action Zero 切换的两层流程。  
源文件：`figures/mask_action_zero_switch.tex`。

### 8.5 工位几何参数化

#### 8.5.1 定义

设：

- \(\mathbf p_b\)：该工位 Dock 对应的基座点；
- \(\mathbf p_s\)：工位目标点；
- \(\mathbf p_i\)：Inline 起点；
- \(\mathbf e_m\)：从 Inline 起点指向工位的运动方向；
- \(\mathbf e_t=[-e_{m,y},e_{m,x}]^{\mathrm T}\)：运动方向的左法向。

定义：

\[
\mathbf e_m
=
\frac{\mathbf p_s-\mathbf p_i}
{\|\mathbf p_s-\mathbf p_i\|},
\]

\[
d_{\mathrm{axis}}
=(\mathbf p_s-\mathbf p_b)\cdot\mathbf e_m,
\]

\[
d_{\mathrm{offset}}
=(\mathbf p_s-\mathbf p_b)\cdot\mathbf e_t,
\]

\[
l_{\mathrm{inline}}
=(\mathbf p_s-\mathbf p_i)\cdot\mathbf e_m.
\]

“Axis Distance” 指工位进出轴方向距离，不是 Arm1 移动基座导轨的 \(s_b\)。两种 Axis 必须在术语表中分开。

#### 8.5.2 实际工位例

| 工位 | Dock | \(d_{\mathrm{axis}}\) | \(d_{\mathrm{offset}}\) | \(l_{\mathrm{inline}}\) | 类型 |
|---|---|---:|---:|---:|---|
| F01 | A | 168.00 | 0.00 | 60.00 | Centered |
| F02 | B | 167.00 | 0.00 | 60.00 | Centered |
| EA | A | 200.00 | +62.00 | 12.00 | 非对心 |
| EB | B | 305.00 | -64.00 | 60.00 | 非对心 |
| S03 | A | 约 192.67 | 约 0 | 约 60.21 | Centered |

#### EA 数值演示

Godot 场景数据：

```text
Base = (983,724)
Target = (783,662)
Inline Start = (795,662)
```

在 Godot 坐标中：

\[
\mathbf e_m=(-1,0),\qquad
\mathbf e_t=(0,-1),
\]

\[
d_{\mathrm{axis}}=200,\qquad
d_{\mathrm{offset}}=62,\qquad
l_{\mathrm{inline}}=12.
\]

这解释了 EA 为什么需要 Radial/Transition/Inline，而不是纯对心径向动作。

#### 图

`fig:station-parameters`：Station Target、Base、Home TCP、Inline Start 和局部轴。  
源文件：`figures/mask_station_parameters.tex`。

### 8.6 Arm1 与 Arm2 的不同策略

#### 8.6.1 Arm1

【源码事实】

- 基座可沿 A-B 水平轴移动；
- F01、F02、EA、EB、S03 具有 Arm1 标定；
- 同 Dock 切换可只回转 Joint2；
- 跨 Dock 切换同步执行基座平移和 Joint2 回转；
- Joint3、Joint4 在 constrained Action Zero 切换中固定；
- 工位局部路径按 Station Marker 动态生成；
- 正向伸出和反向缩回复用同一局部路径；
- 局部路径使用弧长速度模型。

#### 8.6.2 Arm2

【源码事实】

- 基座固定；
- 以 `Arm2ActionZeroTcp` 标定安全回转半径；
- SourceRadial/TargetRadial 保持方位角；
- Rotation 保持半径；
- 互锁拒绝同时出现径向变化和切向变化；
- 进入关节写回前检查固定基座、Marker、允许区域、精确 IK、Action Zero 弯折和 TCP 残差；
- 工具方向始终使用基座到 TCP 的径向方向。

#### Arm2 路径公式

源径向：

\[
\mathbf p(t)
=
\mathbf p_b
+r(t)\mathbf e(\alpha_s).
\]

回转：

\[
\mathbf p(t)
=
\mathbf p_b
+r_0\mathbf e(\alpha(t)).
\]

目标径向：

\[
\mathbf p(t)
=
\mathbf p_b
+r(t)\mathbf e(\alpha_t).
\]

其中：

\[
\Delta\alpha
=
\operatorname{wrap}(\alpha_t-\alpha_s).
\]

#### 图

`fig:arm-responsibility`：Arm1/Arm2 工位能力与 S03 交接关系。  
源文件：`figures/mask_arm_responsibility.tex`。

`fig:station-local-path`：Arm1 分段和 Arm2 极坐标分段对照。  
源文件：`figures/mask_station_local_path.tex`。

### 8.7 软件结构与代码映射

#### 数据流

```text
Scene Marker / Route Resource
→ 配置与路由验证
→ Station/Polar Path 构建
→ Action Zero 计划
→ 状态机阶段
→ FK/IK 与互锁
→ Joint/Base/Wafer 写回
→ ProgressChanged
```

#### 类与职责

| 数学/机械概念 | C# 类型 | 作用 |
|---|---|---|
| 总流程 | `TransferMaskDemoController` | 路由、状态机、wafer、节点写回 |
| 基座轴 | `TransferBaseAxis` | A-B 标定、插值、轴内约束 |
| 工位 | `TransferStationNode` | 工位能力和 Marker |
| 路由 | `TransferRouteDefinition` / `TransferRouteStep` | 工位顺序和执行机械臂 |
| Arm1 局部规划 | `TransferStationMotionPlanner` | 构建 Centered 或 Radial/Transition/Inline |
| Arm1 局部路径 | `TransferStationMotionPath` | 分段数据、LUT 和采样 |
| Arm1 跨工位 | `TransferArm1ActionZeroPlan` | 基座+Joint2，同步且固定 Joint3/4 |
| Arm2 Action Zero | `TransferArm2ActionZeroCalibration` | 安全回转半径和折弯校准 |
| Arm2 路径 | `TransferPolarMotionPath` | 径向/回转互锁轨迹 |
| 公共运动学 | `PlanarArmKinematics` | FK、IK、投影状态、多圈和连续解 |

#### 图

`fig:mask-software-flow`：类关系和运行数据流图。  
源文件：`figures/mask_software_flow.tex`。  
该图同时承担本章类图职责。

### 8.8 仿真验证与结果

#### 证据分级

| 标签 | 含义 |
|---|---|
| 本轮重新验证 | 第二阶段重新执行并保存日志 |
| 既有验证记录 | 2026-07-25 文档或 CSV，必须注明日期 |
| 静态测试 | 单元测试或场景契约测试 |
| 待实测 | 当前没有自动采集证据，不填写数值 |

#### 第一阶段当前基线

- .NET：96/96 通过；
- 最新单臂 headless：通过；
- TransferMask 默认 60 FPS：通过，10 自动循环；
- TransferMask Legacy：通过，1 自动循环；
- TransferMask 默认 240 FPS：`GlobalDefaultReturn` 阶段 watchdog 超时，当前标为“未通过/待诊断”，不得包装成成功结果。

240 FPS 失败只能说明当前验证门槛未满足。新章中应把它列入验证证据与局限性；在没有诊断前，不把它直接归因于轨迹数学、引擎性能或 watchdog 配置中的任何一项。

#### 必须验证的场景

| 场景 | 预期 |
|---|---|
| 固定基座/移动基座对比 | Arm2 基座不动，Arm1 只在 A-B 轴内 |
| 同 Dock | 基座位移为 0，Joint2 可回转 |
| 跨 Dock | 基座平移与 Joint2 同步 |
| 仅基座平移 | F01↔F02 的 canonical J2 可相同 |
| 对心工位 | F01、F02、S03 为纯 Centered/Radial |
| 非对心工位 | EA、EB 包含 Radial/Transition/Inline |
| Arm2 极坐标路径 | 径向段不回转，回转段不伸缩 |
| 正反路径 | 缩回复用同一局部路径的反向进度 |
| TCP 残差 | 不超过当前配置阈值 |
| 关节连续性 | 不发生 IK 分支跳变 |
| 基座轴外误差 | 不超过 0.5 MU |
| 多循环 | 任务状态和 wafer 归属不漂移 |
| Pause/Resume/Reset | 暂停不推进，重置恢复一致状态 |

#### 第二阶段数据源

1. `dotnet test`；
2. 单臂 headless smoke；
3. TransferMask 默认 headless，固定 240 FPS；
4. TransferMask 默认 headless，固定 60 FPS；
5. TransferMask Legacy 一循环；
6. 现有 C# Inline Planner Validation；
7. 测试日志和 CSV；
8. 场景 Marker 静态值。

不得为了论文验证新增 GDScript。现有 GDScript 诊断不作为新增工程算法依赖。

#### 表

`tab:mask-validation`：当前验证证据表。  
没有重新测量的字段写“待实测”，不得从公式反推后冒充测量值。

### 8.9 本章小结

用四个本科生可理解的结论收束：

1. Arm1 只增加一个沿导轨的受约束平移自由度；
2. 机械臂内部仍使用固定基座单臂的 RRR 运动学；
3. 局部取放片和跨工位切换解决的是不同层次的问题；
4. 工位 Marker、路径计划、互锁、状态机和自动测试共同保证运动可解释、可回退、可验证。

## 3. 图表文件计划

| 图表 | 类型 | 计划源文件 | 新依赖 |
|---|---|---|---|
| 系统布局 | PNG | `PRRR_Arm/TransferMaskDemo/00_Full_Preview.png` | 无，复用 graphicx |
| 单臂/工程模型对比 | TikZ | `figures/mask_single_vs_engineering.tex` | 无 |
| 移动基座坐标系 | TikZ | `figures/mask_moving_base_frame.tex` | 无 |
| Action Zero 流程 | TikZ | `figures/mask_action_zero_switch.tex` | 无 |
| 局部分段对比 | TikZ | `figures/mask_station_local_path.tex` | 无 |
| Arm1/Arm2 职责 | TikZ | `figures/mask_arm_responsibility.tex` | 无 |
| 软件类图/数据流 | TikZ | `figures/mask_software_flow.tex` | 无 |
| 工位参数 | TikZ | `figures/mask_station_parameters.tex` | 无 |
| 验证结果 | LaTeX 表格 | 新章节内表格 | 无 |

全部 TikZ 图采用现有论文字体和颜色，不使用本机绝对路径，不嵌入不可编辑位图文字。

## 4. 术语附录增量

第二阶段在现有术语附录增加：

- EFEM；
- FOUP；
- Load Lock；
- Dock；
- Base Axis；
- Action Zero；
- canonical Action Zero；
- Axis Distance；
- Offset from Axis；
- Inline Stroke；
- Arm Capability；
- Polar Interlock；
- BaseOffsetFromMover；
- constrained Action Zero transfer。

每个术语按“机械含义—数学含义—代码映射—常见误解”解释。

## 5. 本章边界

本章不宣称：

- 仿真单位已经标定为毫米；
- 动画已经完成动力学、碰撞或真实伺服验证；
- Arm1 和 Arm2 使用同一规划器；
- TransferMask 的三次 Transition 已达到最新单臂五次规划器的 G2 能力；
- Path2D 曲线就是 Arm2 实际执行轨迹；
- 既有 2026-07-25 日志就是第二阶段重新实测结果；
- 所有 11 个工位均已进入当前完整路由；
- 当前系统已经实现工业级多机械臂冲突调度。
