# 资料归档说明

本目录保存历史分析材料，目的是保留设计演进脉络，不代表当前代码的权威说明。

## 当前归档

- [ProceduralTransferController 历史分析稿](ProceduralTransferController_Analysis_原始稿.md)

## 使用规则

- 当前算法与源码映射以 [核心 Demo 算法](../02_核心Demo算法/README.md) 为准。
- 当前模块关系与产品化判断以 [系统架构设计](../01_软件架构设计/系统架构设计.md) 为准。
- 历史稿中的函数、路径、参数或结论若与源码冲突，以当前源码为准。

## 审查后可疑点

1. 历史稿引用过 `Scripts/SimpleControl/ProceduralTransferController.cs`，当前实现实际位于 `Scripts/Demos/Transfer/Procedural/ProceduralTransferController.cs`。
2. 历史稿主要解释单个控制器，未覆盖基础 Autoload 与 Demo 私有运动学并存、五份算法复制、关节限位缺失、碰撞覆盖不足等产品化问题。
3. 历史稿将运行时告警描述为验证能力，但告警并不等于自动化断言，也不会阻止所有不安全路径执行。
4. “不可达目标投影到可达边界”是用户确认的既定安全机制；历史稿没有定义投影状态、投影后目标和残差如何向 UI、Wafer 与测试传播。
