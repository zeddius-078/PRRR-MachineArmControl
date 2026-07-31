# 源码审计与论文变更记录

## 审计基线

- Git 分支：`codex/transfer-mask-algorithm-paper`
- 起始 Commit：`27919c2917fda261ebdf24182106ba817be8b81e`
- Godot 技术路径：Godot 4.5 Mono、C#、.NET 8
- 运行代码修改：无

核心哈希已写入论文附录。主场景 SHA-256 为 `AE4A32A5265E41D8A0FCC6EF6DD9D48510B4DD54155D86E9485EF2878FB2BFF3`；控制器 SHA-256 为 `59DAE6BCFD6EF4D1EB2CB1ECEA26823177DCFEE7057A20C2615D6CB23F514285`。

## 全量遍历范围

`PRRR_Arm/TransferMaskDemo` 共检查 25 个文件，包括 807 行主场景、24 个外部资源、131 个场景节点、2 条路由、UI 场景/主题、9 张 PNG 及其导入描述、Figma 清单和说明文件。

`Scripts/Demos/Transfer/Mask` 共检查 18 个 C# 文件及对应 UID，覆盖根控制器、工位、路由、PathEdge、基座轴、Arm1 Action Zero、Arm2 标定、极坐标路径、FoldThrough、状态快照、UI、headless 和可视诊断。共享依赖继续追踪到 `Scripts/Demos/Transfer/Shared/TransferJointSpaceRadialPath.cs`、`PlanarArmKinematics`、`ArcLengthMotionProfile` 与 Action Zero Resource。

## 关键调用链

```text
transfer_mask_demo.tscn
→ TransferMaskDemoController._Ready()
→ 节点/Resource/Marker/Route 校验
→ Arm1 StationMotion 或 Arm2 Polar/FoldedHome 路径构建
→ ArcLengthMotionProfile / smoothstep 时间推进
→ TickTransferPhase()
→ 运行守卫与 FK 残差
→ Node2D 关节和 Arm1BaseMover 写回
→ TransferProgressSnapshot / UI
```

## 本轮论文变更

1. 新建独立论文工程，不覆盖既有单臂论文。
2. 建立 Arm1 移动基座 PRRR 与 Arm2 固定基座 RRR 的统一运动学解释。
3. 完整描述工位 Marker、路由资源、局部路径、Action Zero、FoldThrough、时间律、八阶段状态机和 Carrier。
4. 新增 17 张 TikZ 图、3 个算法环境、符号/工位/代码/公式追踪表和术语附录。
5. 完成三轮本科生视角审计并据此修订正文。
6. 纠正证据边界：现有 Legacy headless 只覆盖 Arm1，不作为 Arm2 兼容回转端到端证据。

## 回退

删除本论文目录及发布 PDF 即可回退本轮文档成果；Godot 代码、场景、资源、测试和 `project.godot` 均未修改。
