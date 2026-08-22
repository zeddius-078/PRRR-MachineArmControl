# 未解析问题与待确认项

本页只记录当前证据不能完全回答的问题，不把推断写成事实。

## 1. 场景像素与真实设备单位

[代码事实] 当前几何、路径长度和末端速度以 Godot 场景 px / px/s 表示。

[待确认] 仓库范围内没有找到从 px 到真实毫米、伺服编码器或设备坐标的标定矩阵。因此本文不能给出真实速度、加速度或硬件安全结论。

最小补证：设备机械图纸、基座/工位标定点的毫米坐标，以及像素到设备坐标的统一变换定义。

## 2. 关节硬限位的设备来源

[代码事实] `PlanarJointLimits` 支持硬限位；部分调用可使用 `Unbounded`，控制器还通过分支、残差和相邻步长保护路径。

[待确认] 当前 Demo 中使用的角度边界是否对应某一真实机械手型号，资料不足。

最小补证：J2/J3/J4 的机械限位、软限位与允许连续旋转声明。

## 3. `CurveApproachFraction` 的当前用途

[代码事实] `TransferMaskDemoController.CurveApproachFraction` 被 Export，但静态成员使用扫描未找到读取位置。

[工程推断] 它可能是旧版 Path2D 采样策略遗留配置；没有代码证据时不应声称仍参与运动。

建议确认：是否保留用于回归/未来功能，或后续单独治理。本文未修改源码。

## 4. Path2D 视觉连线与执行路径的语义

[代码事实] 场景 `TransferPathEdge` 保存 Curve2D、工位端点和执行机械臂；Arm2 工位径向姿态由 `TransferPolarMotionPath` 生成，默认 HomeTransfer 由 `TransferArm2FoldedHomeMotion` 生成，Arm1 工位局部路径由 Marker 和 `TransferStationMotionPlanner` 生成。

[待确认] Curve2D 对产品需求而言究竟是“拓扑与视觉引导”还是未来需要成为真实跨工位 TCP 路径。当前代码两者并不等价。

## 5. Legacy Arm1 HomeTransfer 的保留周期

[代码事实] `Arm1HomeTransferMode.LegacyJointLerp` 仍可通过测试场景启用；默认使用 `ConstrainedActionZero`。

[待确认] Legacy 模式是长期兼容能力还是仅用于回归对照。若后续删除，需要先确认测试和文档的历史比较需求。

## 6. 全局命名空间治理

[代码事实] 核心 C# 类型均在全局命名空间。

[工程推断] 项目继续扩展时会增加类型重名风险，但当前编译和场景脚本类引用依赖这种结构。

[待确认] 团队是否计划引入命名空间迁移；这会影响 `.tscn` 脚本类、测试和 Resource 迁移，不应在文档任务中顺手修改。

## 7. 视觉验收覆盖

[代码事实] 仓库有 `TransferMaskVisualCapture` 与现有截图输出。

[待确认] Headless 和截图只能验证既定姿态/断言，无法自动证明所有路线阶段不存在遮挡、穿模或 UI 重叠。需要明确的人工视觉检查表或图像差异基线。

## 8. `.NET --info` 环境异常

[代码事实] `.NET SDK 10.0.300` 可由 `dotnet --version` 读取；`dotnet --info` 在 workload 信息阶段出现 `InstallerBase` 异常。

[待确认] 该异常是否来自 SDK 10 预览/安装器 workload 元数据。项目 build/test 结果应独立记录，不能用此异常代替编译证据。

## 9. Figma 与代码文档的同步责任

[场景事实] `export-manifest.json` 指向 Figma 文件 `AnimationDesigner` 的页面 `157:2`，并记录设备图导出节点。

[待确认] Figma 可视化导读后续由谁在代码变更时同步更新。建议以 Markdown 行号文档为事实源，Figma 保持架构与概念层，不复制全部易过期的逐方法行号。

## 10. Arm2 FoldThrough 的段界速度策略

[代码事实] `TransferArm2FoldedHomeMotion` 为源 FoldThrough、Rear J2-only rotation 和目标 FoldThrough 分别创建 `ArcLengthMotionProfile`。

[工程推断] 该设计让三个子段在边界停稳，便于拓扑与约束检查，但会形成“减速到零再起步”，不是整个 HomeTransfer 的非零速度连续。

[待确认] 产品演示希望保留可辨识的三段停稳，还是希望后续采用统一时间参数化并仅限制关节加速度/jerk。两者会改变视觉节奏和运动约束，需单独定义验收标准。
