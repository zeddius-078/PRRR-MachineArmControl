# 源码审计与论文变更记录

## 审计基线

- Git 分支：`codex/transfer-mask-centerline-arm2-unification`
- 审计 Commit：`11e1f27719c5a12166d76f30b46216d294c6f076`
- Godot 技术路径：Godot 4.5 Mono、C#、.NET 8
- 运行代码修改：无

核心哈希已写入论文附录。当前工作树主场景 SHA-256 为 `90CE57DC5FF29BEDBBBE4B3E6AC7FC1D3E70821075131C08D75A0E374B6B67A3`；控制器 SHA-256 为 `597202E0EEE6F3E3EA77465035D07E9C13EE76FC98824EC8CE0344FE6927CC77`。哈希描述的是本轮论文实际审计对象，不等同于 Git HEAD 中的版本。

## 全量遍历范围

`PRRR_Arm/TransferMaskDemo` 共检查 25 个文件；主场景当前为 918 行、25 个外部资源、9 个子资源和 145 个节点，并继续追踪 2 条路由、UI 场景/主题、PNG 及其导入描述和说明文件。

`Scripts/Demos/Transfer/Mask` 递归检查 31 个 C# 文件，覆盖根控制器、工位、路由、PathEdge、基座轴、共享 Action Zero、Arm2 标定、工位显示层、保留算法资产、状态快照、UI、headless、可视诊断和 Adaptive 实验代码。共享依赖继续追踪到 `Scripts/Demos/Transfer/Shared/TransferJointSpaceRadialPath.cs`、`PlanarArmKinematics`、`ArcLengthMotionProfile` 与 Action Zero Resource；Adaptive 目录只用于识别边界，不纳入本文当前生产算法。

## 关键调用链

```text
transfer_mask_demo.tscn
→ TransferMaskDemoController._Ready()
→ 节点/Resource/Marker/Route 校验
→ 两臂 TransferStationMotionPath 局部路径构建
→ TransferArm1ActionZeroPlan 跨工位切换构建
→ 局部 ArcLengthMotionProfile / Action Zero cubic smoothstep 时间推进
→ TickTransferPhase()
→ 运行守卫与 FK 残差
→ Node2D 关节和 Arm1BaseMover 写回
→ TransferProgressSnapshot / UI
```

## 本轮论文变更

1. 保留独立论文工程，不覆盖既有单臂论文。
2. 以当前场景树和 3580 行控制器重新梳理节点、Resource、Marker、路由、局部规划、时间推进、状态机与节点写回。
3. 将 Arm2 正式改写为“共享 StationMotion 局部跨侧 + 固定基座 Joint2-only Action Zero 切换”，旧 Polar/FoldedHome 降为保留算法资产。
4. 明确两臂共享 $150^\circ$、Rear、负弯折 Action Zero，并清除旧版 Arm2 $170^\circ$/Front 兼容覆盖表述。
5. 补充 S10/S11 只属于显示层、不参与工位枚举、路由和运动规划的边界。
6. 完成三轮读者理解与维护视角审计并据此修订正文；称谓统一为“读者”“开发者”和“维护者”。
7. 重新运行 156 项 .NET 与四类 Godot headless；如实保留 240 FPS 连续重启 watchdog 失败。

## 回退

删除本论文目录及发布 PDF 即可回退本轮文档成果；Godot 代码、场景、资源、测试和 `project.godot` 均未修改。
