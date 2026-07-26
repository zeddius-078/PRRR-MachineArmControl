# 第三章正运动学与腕点推导修订方案

## 1. 当前内容定位

| 内容 | 文件 | Section / Label | 当前 PDF 页 | 当前状态 |
|---|---|---|---:|---|
| 第三章入口 | `chapters/03_kinematics.tex` | `chap:kinematics` | 物理页 24，正文页 12 | 运动学章节总述 |
| 2D 旋转与齐次变换 | 同上 | 3.2.1 / `eq:rotation2d`、`eq:full-transform` | 物理页 24—25，正文页 12—13 | 已有矩阵，缺少几何图和 P 关节统一入口 |
| 正运动学 | 同上 | 3.2.2 / `eq:fk-general` | 物理页 25，正文页 13 | 已有最终向量式，缺少逐步变换和基座平移 |
| 腕点反算 | 同上 | 3.2.3 / `eq:wrist-inverse` | 物理页 25，正文页 13 | 已有最终公式，缺少图解和代码边界 |

当前公式在固定基座 RRR 主动链下成立，但存在以下可读性和一致性问题：

- 直接从矩阵定义跳到 TCP 最终式；
- 使用 \(q_1,q_2,q_3\)，与项目 Joint2/3/4 名称错位；
- 没有把锁定或激活的 P 关节放入统一变换链；
- \({}^{3}\mathbf T_P\) 中的 P 容易与平移关节 P 混淆；
- 缺少单步变换、向量叠加和腕点几何图；
- 没有明确说明 `ToolLocalOffset` 是 Joint4 到 TCP 的局部向量，而不是图片宽度。

## 2. 修订后的推导顺序

第三章 3.2 建议按下列顺序局部扩写，不整章重写：

1. 机械结构和符号回顾；
2. 单个二维齐次变换的几何意义；
3. 基座平移和三个转动关节的变换链；
4. 矩阵乘积展开为 TCP 向量叠加；
5. TCP 姿态角；
6. TCP 到腕点的反算；
7. Godot/C# 实现映射；
8. 适用条件、数值边界和验证方法。

## 3. 统一符号

| 符号 | 物理意义 | 单位 | 当前代码 |
|---|---|---|---|
| \(s_1\) | 基座沿标定 P 轴的位移 | MU | `Arm1BaseMover` / `TransferBaseAxis` |
| \(\mathbf e_P\) | P 轴在机械世界中的单位方向 | 1 | Dock A 到 Dock B 的单位向量 |
| \(\mathbf p_B^0\) | \(s_1=0\) 时基座位置 | MU | 基座标定位置 |
| \(q_2,q_3,q_4\) | Joint2/3/4 的相对转角 | rad | 对应节点 `Rotation` |
| \(l_1,l_2\) | Joint2—Joint3、Joint3—Joint4 的逻辑长度 | MU | `L1`、`L2` |
| \(\mathbf r_{\mathrm{tool}}\) | Joint4 到 TCP、在 \(\Sigma_4\) 中表达的局部偏移 | MU | `ToolLocalOffset` |
| \(\mathbf p_{\mathrm{TCP}}\) | TCP 在机械世界中的位置 | MU | `PickupGlobalPosition` |
| \(\phi\) | 工具全局姿态角 | rad | \(q_2+q_3+q_4\) |
| \(\mathbf p_{\mathrm w}\) | Joint4 腕点目标 | MU | `wrist` 局部变量 |

MU 是项目逻辑长度。只有在相机、Viewport 和窗口缩放均为 1:1 时，它才可能与窗口像素在数值上相等；当前没有 MU 到毫米的设备标定。

## 4. 单步二维齐次变换

第二阶段建议先定义

\[
\mathbf T(\theta,d_x,d_y)
=
\begin{bmatrix}
\cos\theta & -\sin\theta & d_x\\
\sin\theta &  \cos\theta & d_y\\
0 & 0 & 1
\end{bmatrix}.
\]

它表示：先把子坐标中的向量按 \(\theta\) 旋转到父坐标方向，再把子坐标原点平移到父坐标中的 \((d_x,d_y)\)。正文应配一张单步变换图，避免把矩阵视为纯代数符号。

图 A：

- 图题：`二维齐次变换中旋转与平移的几何意义`
- 标签：`\label{fig:se2-single-transform}`
- 内容：父坐标、子坐标、平移向量 \(\mathbf d\)、旋转角 \(\theta\) 和一个局部点。

## 5. PRRR 变换链

基座沿任意已标定单位轴 \(\mathbf e_P\) 的位置为

\[
\mathbf p_B(s_1)
=
\mathbf p_B^0+s_1\mathbf e_P.
\]

当前 TransferMask 的 \(\mathbf e_P\) 由 Dock A 指向 Dock B；代码要求该轴在 Godot 场景中水平。基础 Demo 中 \(s_1=s_1^0\)。

定义各步变换：

\[
{}^W\mathbf T_B(s_1)
=
\begin{bmatrix}
\mathbf I_2 & \mathbf p_B(s_1)\\
\mathbf 0^{\mathrm T} & 1
\end{bmatrix},
\]

\[
{}^B\mathbf T_2
=
\mathbf T(q_2,0,0),
\qquad
{}^2\mathbf T_3
=
\mathbf T(q_3,l_1,0),
\]

\[
{}^3\mathbf T_4
=
\mathbf T(q_4,l_2,0),
\qquad
{}^4\mathbf T_{\mathrm{TCP}}
=
\mathbf T(0,r_x,r_y),
\]

其中 \(\mathbf r_{\mathrm{tool}}=[r_x,r_y]^{\mathrm T}\)。

完整变换链为

\[
{}^W\mathbf T_{\mathrm{TCP}}
=
{}^W\mathbf T_B(s_1)
{}^B\mathbf T_2(q_2)
{}^2\mathbf T_3(q_3)
{}^3\mathbf T_4(q_4)
{}^4\mathbf T_{\mathrm{TCP}}.
\]

图 B：

- 图题：`PRRR 机械臂从基座平移到 TCP 的齐次变换链`
- 标签：`\label{fig:prrr-transform-chain}`
- 内容：五个变换块及其对应的 P、Joint2、Joint3、Joint4 和工具偏移。

## 6. 正运动学展开

令

\[
\mathbf R(\theta)
=
\begin{bmatrix}
\cos\theta & -\sin\theta\\
\sin\theta &  \cos\theta
\end{bmatrix}.
\]

逐段累加可得

\[
\mathbf p_{\mathrm{TCP}}
=
\mathbf p_B(s_1)
+
\mathbf R(q_2)
\begin{bmatrix}
l_1\\0
\end{bmatrix}
+
\mathbf R(q_2+q_3)
\begin{bmatrix}
l_2\\0
\end{bmatrix}
+
\mathbf R(q_2+q_3+q_4)
\mathbf r_{\mathrm{tool}}.
\]

工具全局姿态为

\[
\phi=q_2+q_3+q_4.
\]

该式的机械意义是：从基座位置出发，依次加上第一连杆、第二连杆和已旋转工具偏移三个向量。它适用于固定基座和单轴移动基座；固定基座仅令 \(s_1\) 为常数。

图 C：

- 图题：`PRRR 正运动学的向量逐段叠加`
- 标签：`\label{fig:fk-vector-sum}`
- 内容：\(\mathbf p_B\)、两段连杆向量、工具偏移和最终 \(\mathbf p_{\mathrm{TCP}}\)。

## 7. 腕点计算

逆运动学的二连杆部分不能直接把 TCP 当作 Joint4。已知目标 TCP 位置 \(\mathbf p_{\mathrm{TCP}}^d\) 和工具目标姿态 \(\phi_d\)，应先扣除已经按工具姿态旋转的局部偏移：

\[
\mathbf p_{\mathrm w}
=
\mathbf p_{\mathrm{TCP}}^d
-
\mathbf R(\phi_d)
\mathbf r_{\mathrm{tool}}.
\]

得到腕点后，才对 \(\mathbf p_{\mathrm w}-\mathbf p_B\) 求二连杆的正弯折/负弯折分支。随后使用

\[
q_4=\phi_d-q_2-q_3
\]

补偿工具方向。

图 D：

- 图题：`TCP 目标、工具偏移与 Joint4 腕点的几何关系`
- 标签：`\label{fig:tcp-wrist-geometry}`
- 内容：TCP、Joint4、\(\mathbf r_{\mathrm{tool}}\)、\(\phi_d\)、两段主臂和目标向量。

图中必须从 Joint4 指向 TCP 绘制工具偏移，不能从 EndEffector 图片边界或 Sprite 中心起算。

## 8. 与当前代码的对应关系

| 论文概念 | 数学符号 | 代码对象 | 实现位置 | 一致性说明 |
|---|---|---|---|---|
| 第一、第二连杆 | \(l_1,l_2\) | `L1`、`L2` | `ProceduralTransferController.cs` | 当前均为 168 MU |
| 基座点 | \(\mathbf p_B\) | `BaseOrigin.GlobalPosition` | `ComputeEndEffectorPosition()` | 基础 Demo 固定 |
| 基座平移 | \(s_1\) | `Arm1BaseMover.GlobalPosition` | `TransferMaskDemoController.TryWriteArm1BasePosition()` | 仅工程 Arm1 激活 |
| 基座轴 | \(\mathbf e_P\) | `TransferBaseAxis` | `TryCreate()`、`TryConstrain()` | Dock A—B 单位向量 |
| 三个关节角 | \(q_2,q_3,q_4\) | `_j2`、`_j3`、`_j4` / Joint2/3/4 | `ApplyPose()` | 直接写回节点旋转 |
| 工具偏移 | \(\mathbf r_{\mathrm{tool}}\) | `ToolLocalOffset` | `ProceduralTransferController.cs` | `EndEffector.Position + PickupLocalOffset` |
| 正运动学 | \(\mathbf p_{\mathrm{TCP}}\) | `ComputeEndEffectorPosition()` | 同文件 | 与向量叠加式一致 |
| 承片点 | \(\mathbf p_{\mathrm{TCP}}\) | `PickupGlobalPosition` | 同文件 | 实际取放片目标 |
| 腕点 | \(\mathbf p_{\mathrm w}\) | `wrist` | `SolveIk()` | `target - Rotate(ToolLocalOffset, toolAngle)` |
| 共享求解 | 同上 | `PlanarArmKinematics` | `Forward()`、`WristPosition()`、`Solve()` | `Theta1/2/3` 是数学序号，不是项目 Joint1/2/3 |

当前基础场景中：

- Joint2 到 Joint3：168 MU；
- Joint3 到 Joint4：168 MU；
- Joint4 到 EndEffector 安装点：193 MU；
- EndEffector 安装点到取片点：69 MU；
- 因而当前 Joint4 到 TCP 的局部偏移为 `(262, 0)` MU。

这些量来自逻辑节点位置和控制器配置，不应从 PNG 像素宽度反推。

## 9. 适用条件和边界

- 机构运动被限制在二维平面；
- Joint2/3/4 为理想转动关节；
- 工具偏移在 Joint4 局部坐标中为固定向量；
- P 轴为已标定直线，不表示平面任意移动；
- 公式采用经典笛卡尔 \(y\) 向上、逆时针为正；Godot 写回需经过方向约定映射；
- 正运动学本身不保证目标可达，也不解决 IK 分支连续性；
- 当前项目使用 MU，未建立真实毫米标定；
- 不把 240 FPS watchdog 未通过项写成已全面验证。

## 10. 第二阶段局部修改策略

1. 保留现有 `eq:rotation2d`、`eq:full-transform`、`eq:fk-general`、`eq:wrist-inverse` 标签，更新公式内容；
2. 在 3.2.1—3.2.3 之间插入四张 TikZ 图；
3. 在公式后添加“机械意义、单位、代码位置、验证边界”短段；
4. 同步更新第三章后续 IK 公式中的角度下标；
5. 不修改 C# 运行代码；
6. 编译后逐页检查矩阵、图题和长公式是否溢出。

## 11. 数学与实现验证

第二阶段应执行：

- 选择至少三组关节角，以论文公式和 `PlanarArmKinematics.Forward()` 计算 TCP，比较残差；
- 对工具偏移非零的目标验证腕点反算；
- 验证固定 \(s_1\) 时退化为基础 Demo；
- 验证沿 Dock A—B 改变 \(s_1\) 时，TCP 随基座等量平移；
- 检查图中累计角 \(q_2\)、\(q_2+q_3\)、\(q_2+q_3+q_4\) 与代码一致；
- 保留现有 96/96 测试和 headless 验证边界，不伪造新增实测数据。
