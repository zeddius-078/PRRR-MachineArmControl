# Figma 可视化导读索引

> Figma 文件：[`AnimationDesigner`](https://www.figma.com/design/3KRD95EGoM5i88JiPGfXP4/AnimationDesigner?node-id=157-2)  
> 新增 Section：[`Transfer Code Guide / Mask + Procedural`](https://www.figma.com/design/3KRD95EGoM5i88JiPGfXP4/AnimationDesigner?node-id=340-63)  
> Git HEAD：`c018426147a37a41c68347e378edeff76e2b37d2`；内容同步到审计结束时的最终工作区

## 1. 作用与边界

[代码事实] Figma Section 不参与 Godot 运行，也不改变任何源码、场景或 Resource。

[工程推断] Figma 适合用来建立跨文件的结构认知、进行设计与工程评审；Markdown 更适合保存逐文件、逐成员、逐方法和真实行号。两者的事实源优先级为：

1. 源码、场景与 Resource；
2. 本目录逐文件 Markdown 导读；
3. 索引与 Mermaid 图；
4. Figma 可视化评审视图。

## 2. 画板清单

| 画板 | Figma 节点 | 对应 Markdown | 覆盖内容 |
|---|---|---|---|
| 01 Overview and Audit Baseline | [`340:64`](https://www.figma.com/design/3KRD95EGoM5i88JiPGfXP4/AnimationDesigner?node-id=340-64) | `README.md`、`00_Audit_Scope.md` | 审计范围、基线、文件/类型/方法/成员总量和阅读顺序 |
| 02 Architecture and File Layers | [`340:65`](https://www.figma.com/design/3KRD95EGoM5i88JiPGfXP4/AnimationDesigner?node-id=340-65) | `02_Namespace_Inheritance_Dependency.md`、`11_External_Direct_Dependencies.md` | 场景、控制器、路径、Core 数学和诊断验证分层 |
| 03 Arm1 and Arm2 Call Chains | [`340:66`](https://www.figma.com/design/3KRD95EGoM5i88JiPGfXP4/AnimationDesigner?node-id=340-66) | `03_Runtime_Flow.md` | Arm1 工位局部路径、Arm2 极坐标径向/FoldThrough 及主要行号入口 |
| 04 State Machine and Wafer Ownership | [`340:67`](https://www.figma.com/design/3KRD95EGoM5i88JiPGfXP4/AnimationDesigner?node-id=340-67) | `04_State_Machine_and_Data_Flow.md` | 九个执行阶段、取放提交点和晶圆所有权时间线 |
| 05 Data Flow and Scene Bindings | [`340:68`](https://www.figma.com/design/3KRD95EGoM5i88JiPGfXP4/AnimationDesigner?node-id=340-68) | `09_Scene_Resource_Bindings.md` | Scene/Resource 到路径、弧长、IK、关节和晶圆可视的管线 |
| 06 Robotics and Mathematical Model | [`340:69`](https://www.figma.com/design/3KRD95EGoM5i88JiPGfXP4/AnimationDesigner?node-id=340-69) | `05_Robotics_and_Math_Concepts.md` | PRRR 正逆运动学、共享径向耦合/FoldThrough、五次 Bézier、弧长反参数化和连续 IK |
| 07 File Type Method Coverage | [`340:70`](https://www.figma.com/design/3KRD95EGoM5i88JiPGfXP4/AnimationDesigner?node-id=340-70) | `01_File_Type_Index.md`、`06_Class_Method_Index.md`、`10_Coverage_Matrix.md` | 23 个核心文件、5 个直接依赖和语法扫描统计 |
| 08 Verification and Engineering Boundaries | [`340:71`](https://www.figma.com/design/3KRD95EGoM5i88JiPGfXP4/AnimationDesigner?node-id=340-71) | `08_Unresolved_Questions.md`、`13_Verification_Results.md` | 冒烟测试定义、验证矩阵、演示与硬件边界 |
| 09 Document Navigation and Source of Truth | [`340:72`](https://www.figma.com/design/3KRD95EGoM5i88JiPGfXP4/AnimationDesigner?node-id=340-72) | 本目录全部入口 | 文档导航、事实源顺序和 Figma/Markdown 映射 |

## 3. 视觉系统

[场景事实] 画板沿用 Figma 文件中现有 `Equipment Diagram` 的浅灰画布、白色工作面、深色正文、蓝色运行态、紫色强调态和工程图式布局。

[工程推断] 当前可视化没有新增可复用 UI 组件，因为文件内未找到与“代码导读卡片、状态标签、工程文档标题”直接匹配的本地组件。画板使用基础图形构建，但颜色、字重和信息密度与既有工程图保持一致。

## 4. 同步规则

- [代码事实] 当前画板内容绑定本页顶部所列 Git 基线。
- [工程推断] 源码方法、行号、类型数量或状态机改变后，应先更新 Markdown，再同步 Figma。
- [待确认] 项目尚未指定 Figma 与 Markdown 的长期维护责任人和版本发布流程。
- [代码事实] Figma 中的公式是理解摘要；完整变量定义、适用条件和代码位置仍以 `05_Robotics_and_Math_Concepts.md` 为准。
