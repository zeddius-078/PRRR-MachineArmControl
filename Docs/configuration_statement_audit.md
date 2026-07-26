# PRRR 构型表述审计

## 1. 审计范围与结论

本文档仅用于第一阶段审计，不修改正式论文、图片、参考文献库或 Godot 运行代码。

核心结论如下：

- 【当前代码事实】`ProceduralTransferDemo` 的运行变量只有 Joint2、Joint3、Joint4 三个转角；其基座没有参与动画的平移变量。
- 【当前代码事实】`TransferMaskDemo` 的 Arm1 具有沿 Dock A—Dock B 标定导轨运动的一个受约束平移自由度，Arm2 基座固定。
- 【数学解释】基础单臂应描述为“平移关节锁定时的 PRRR 退化工作模式”，其主动运动链为 RRR；不能据此推出机械结构族中不存在 P 关节。
- 【未来扩展】平面双轴或 Z 向升降可以作为统一接口的扩展讨论，但不是当前代码事实。

## 2. 原文定位

| 定位项 | 文件 | Section / Label | 当前 PDF 页 | 原文摘要 |
|---|---|---|---:|---|
| 第二章入口 | `chapters/02_model_and_frames.tex` | `\chapter{机械构型、术语与坐标系}` / `chap:model-frames` | 物理页 18，正文页 6 | 定义机械构型、术语和坐标系 |
| 构型证明 | `chapters/02_model_and_frames.tex` | `\subsection{构型证明}` / `prop:rrr` | 物理页 18，正文页 6 | 将当前模型判定为平面 RRR，并否定项目名中的 P 对应平移变量 |
| 项目术语表 | `chapters/02_model_and_frames.tex` | `\subsection{项目术语与标准术语}` | 物理页 19，正文页 7 | 将 `PRRR-Arm` 仅解释为项目名称 |
| 第一章审计结论 | `chapters/01_source_audit.tex` | 构型审计相关段落 | 物理页 15 前后 | 强调仓库名称不能直接等同于当前主动关节序列 |
| 工程模型 | `chapters/08_mask_transfer_application.tex` | `\subsection{移动基座机械臂运动学}` / `eq:moving-generalized-coordinate` | 物理页 60，正文页 48 | 已将 Arm1 写为单轴移动基座加三个转动关节 |
| 总结结论 | `chapters/09_validation_conclusion.tex` | 构型总结相关段落 | 后续章节 | 将基础单臂概括为固定基座 RRR |

## 3. 需要修正的原文

当前第二章的关键原文为：

> 项目中的 ``P'' 没有对应广义平移变量，故不能把仓库名称解释为标准 PRR 构型。

### 3.1 问题

1. 该句把“基础 Demo 中没有激活平移变量”扩大成了“项目机械结构中不存在 P 关节”。
2. 它没有区分结构族、工作模式和当前主动自由度。
3. 结尾使用“标准 PRR”，与项目当前讨论的 P–R–R–R 四关节结构族不一致。
4. 它与第八章已确认的 Arm1 单轴移动基座事实产生语义冲突。
5. `ProceduralTransferController.cs` 顶部注释仍出现“PRR 平面逆运动学”，而可执行代码实际写回三个转动关节；该处属于注释术语不严谨，不能作为机构只有两个 R 的证据。

## 4. 当前代码事实

| 证据 | 实现位置 | 可确认事实 |
|---|---|---|
| 基础单臂节点链 | `PRRR_Arm/Procedural_transfer_Demo/procedural_transfer_demo.tscn` | `Joint2 → Joint3 → Joint4 → EndEffector`；根节点和基座位置固定 |
| 基础单臂关节写回 | `Scripts/Demos/Transfer/Procedural/ProceduralTransferController.cs`，`ApplyPose()` | 动画写入 Joint2、Joint3、Joint4 的 `Rotation` |
| 基础单臂正运动学 | 同文件，`ComputeEndEffectorPosition()` | 使用三转角与两段主臂、工具偏移计算承片点 |
| 共享数学内核 | `Scripts/Core/Kinematics/PlanarArmKinematics.cs`，`Forward()`、`Solve()` | 数学模型为“两转动关节求腕点 + 第三转动关节补偿工具姿态” |
| Arm1 移动基座 | `PRRR_Arm/TransferMaskDemo/transfer_mask_demo.tscn` | `Arm1BaseMover` 位于 Dock A—Dock B 导轨上 |
| 基座轴约束 | `Scripts/Demos/Transfer/Mask/TransferBaseAxis.cs`，`TryCreate()`、`TryConstrain()` | 当前只接受水平标定轴，并将位置投影、约束到 Dock A—Dock B 范围 |
| 动作零位切换 | `Scripts/Demos/Transfer/Mask/TransferArm1ActionZeroPlan.cs`，`SampleMover()`、`SampleJoints()` | 平移基座与 Joint2 可同步变化，Joint3、Joint4 保持动作零位 |
| Arm2 固定基座 | `TransferMaskDemoController.cs` 与对应场景 | Arm2 位于腔体中心附近，没有移动基座轴 |

当前场景标定值进一步说明 Arm1 的 P 关节是一维导轨：

- Dock A：Godot 全局坐标约为 `(983, 724)`；
- Dock B：Godot 全局坐标约为 `(1088, 724)`；
- 标定轴长度为 `105 MU`；
- 轴在 Godot 画布中水平，因此在本文采用的数学坐标中仍沿 \(+x\) 方向。

这些事实只能证明“当前实现启用了一个水平单轴 P”，不能证明项目已实现 X/Y/Z 多轴平台。

## 5. 正确的三层构型解释

### 5.1 广义机械结构

【建模定义】PRRR 表示一个平移关节和三个转动关节串联组成的结构族。P 关节可以由直线导轨、升降轴或多轴承载平台中的一个受控方向实现；具体方向必须由设备结构和标定数据确定。

### 5.2 基础单臂工作模式

【当前代码事实】`ProceduralTransferDemo` 没有基座平移状态量。用 \(s_1\) 表示广义 P 关节变量时，基础 Demo 满足

\[
s_1(t)=s_1^0,
\qquad
\dot{s}_1(t)=0.
\]

因此其主动广义坐标为

\[
\mathbf q_{\mathrm{fixed}}
=
\begin{bmatrix}
q_2 & q_3 & q_4
\end{bmatrix}^{\mathrm T}.
\]

这里“RRR”描述的是当前主动运动链，而不是对 PRRR 结构族的否定。

### 5.3 工程应用工作模式

【当前代码事实】`TransferMaskDemo` 的 Arm1 激活一个受约束的单轴 P 自由度，其广义坐标应统一写为

\[
\mathbf q_{\mathrm{mobile}}
=
\begin{bmatrix}
s_1 & q_2 & q_3 & q_4
\end{bmatrix}^{\mathrm T}.
\]

Arm2 的基座固定，可视为 \(s_1=s_1^0\) 的同类退化工作模式。

【未来扩展】若未来设备增加平面双轴或 Z 向升降，可在扩展讨论中写

\[
\mathbf q_{\mathrm{ext}}
=
\begin{bmatrix}
s_x & s_y & s_z & q_2 & q_3 & q_4
\end{bmatrix}^{\mathrm T},
\]

但必须紧邻说明：该式是统一建模接口，不代表当前代码已经启用全部平移自由度。

## 6. 推荐替换文本

建议将第二章构型命题和证明局部替换为下述正式文本，并保留原 `prop:rrr` 标签或将其重命名后同步更新引用：

> 本项目采用 PRRR 结构族的分层建模方式，其中 P 表示机械臂底座或承载平台的受约束平移关节，三个 R 分别对应项目节点 Joint2、Joint3 和 Joint4。基础 `ProceduralTransferDemo` 为突出三个转动关节的径向、过渡与直排运动规律，没有把基座平移量作为运行状态；其平移变量满足 \(s_1(t)=s_1^0\) 与 \(\dot{s}_1(t)=0\)，因而当前主动运动可按固定基座 RRR 串联链分析。P 被锁定不等于机构结构中不存在 P 关节。工程应用 `TransferMaskDemo` 的 Arm1 则启用了沿 Dock A—Dock B 标定导轨的一维平移，形成实际参与规划的 P–R–R–R 运动链；Arm2 仍采用固定基座工作模式。平面双轴或 Z 向升降只属于后续结构扩展，不是当前仓库已经实现的能力。

建议把现有术语表中 `PRRR-Arm` 一行改为：

| 项目术语 | 标准解释 | 使用边界 |
|---|---|---|
| PRRR-Arm | P–R–R–R 机械结构族及项目名称 | 基础 Demo 锁定 P，Arm1 工程 Demo 激活单轴 P；不能仅凭名称推断 P 的方向或当前激活数量 |

## 7. 符号迁移建议

当前论文将数学角依次写成 \(q_1,q_2,q_3\)，而项目节点名为 Joint2、Joint3、Joint4。为降低本科生阅读时的错位成本，第二阶段建议统一为：

| 物理量 | 修订后符号 | 当前代码对象 | 当前论文旧符号 |
|---|---|---|---|
| 平移关节 | \(s_1\) | `Arm1BaseMover` / `TransferBaseAxis` | 第八章 \(s_b\) |
| 第一转动关节 | \(q_2\) | `Joint2.Rotation` | \(q_1\) |
| 第二转动关节 | \(q_3\) | `Joint3.Rotation` | \(q_2\) |
| 第三转动关节 | \(q_4\) | `Joint4.Rotation` | \(q_3\) |

这是一次跨章节符号迁移，不能只改第二章一句话。第二阶段必须同步更新第三章公式、第八章移动基座公式、符号表、代码映射表和结论章。

## 8. 构型证明图设计

- 图题：`PRRR 构型及其固定基座、单轴移动基座工作模式`
- 标签：`\label{fig:prrr-configuration-modes}`
- 形式：TikZ 三个并列子图，不使用生成式图片承担数学标注。

三个子图分别表达：

1. 广义 PRRR：P 导轨、Joint2/3/4、两段主臂、工具和 TCP；
2. P 锁定：在导轨处加锁定符号，标明主动自由度为 \(q_2,q_3,q_4\)；
3. P 激活：标出 \(s_1\)、Dock A/B 和单轴运动方向，主动自由度为 \(s_1,q_2,q_3,q_4\)。

图注应明确：子图 (a) 表示结构族；(b) 是基础 Demo 的工作模式；(c) 是 TransferMask Arm1 的当前工程模式。图中不得绘制当前并不存在的 Y/Z 基座轴。

## 9. 需要同步检查的正文

第二阶段应按以下范围增量修订：

- 第一章：将“项目名不能解释为 PRRR”改为“项目名不能单独证明具体轴向和当前激活自由度”；
- 第二章：替换构型命题、术语表和广义坐标；
- 第三章：将固定基座正运动学扩展为以 \(s_1\) 为可锁定参数的统一形式；
- 第八章：把 \(s_b,q_1,q_2,q_3\) 迁移为 \(s_1,q_2,q_3,q_4\)；
- 第九章：将“固定基座 RRR”表述为“P 锁定的 PRRR 工作模式，其主动链为 RRR”；
- 符号表和代码映射表：同步更新，避免同一符号表示不同物理量。

## 10. 风险与验证

- 符号迁移风险高于文字替换风险，必须通过全文检索检查所有 \(q_1,q_2,q_3\) 的上下文。
- `PlanarJointPose.Theta1/Theta2/Theta3` 是共享数学内核的序数命名，不能错误写成项目 Joint1/2/3。
- `TransferArm1ActionZeroPlan.SourceJ2` 中的 `J2` 是项目 Joint2，不是当前论文旧符号 \(q_2\)；正式论文必须用映射表消除歧义。
- 不修改控制器注释来“配合论文”；本任务只记录注释与可执行行为的差异。
- 第二阶段需复核正式 PDF 中构型图、符号表和第八章公式是否一致。
