# FoldThrough 回退与补救

## 可恢复基线

实施前完整工作区已发布到：

```text
origin/codex/action-zero-full-worktree-baseline-20260731
commit 5198731
```

干净仓库基线：

```text
origin/codex/before-procedural-foldthrough-reuse-20260731
commit c018426147a37a41c68347e378edeff76e2b37d2
```

仓库外备份：

```text
C:\Users\ZYC\.codex\backups\PRRR-Arm\before-procedural-foldthrough-reuse-20260731
```

包含：

- `repository.bundle`
- `working-tree.patch`
- `action_zero_topology_lab.tscn`
- `CodeGuide/`
- Procedural 基线 CSV 和日志

## 最小运行时回退

如只需停止 Arm2 计划穿越，不恢复文件：

```text
TransferMaskDemoController
→ Arm2UsePlannedFoldThrough = false
```

效果：

- Arm2 回到原来的 Front Action Zero 半径直接旋转；
- Source / Target radial、取放片、路线和 UI 不变；
- Shared Planner、Lab 和测试文件仍保留，不参与旧运行路径。

这是首选现场补救手段。

## 文件级回退分组

### 1. 只回退 Lab

恢复：

```text
PRRR_Arm/ActionZeroTopologyLab/action_zero_topology_lab.tscn
Scripts/Demos/Transfer/ActionZeroLab/ActionZeroTopologyLabController.cs
Scripts/Demos/Transfer/ActionZeroLab/TransferActionZeroTransitionAnalyzer.cs
```

删除本轮新增 Lab 测试。生产 TransferMask 不受影响。

### 2. 只回退 Arm2 生产 FoldThrough

恢复：

```text
Scripts/Demos/Transfer/Mask/TransferMaskDemoController.cs
Scripts/Demos/Transfer/Mask/Diagnostics/TransferMaskVisualCapture.cs
```

删除：

```text
Scripts/Demos/Transfer/Mask/TransferArm2FoldedHomeMotion.cs
Tests/PRRR-Arm.Tests/TransferArm2FoldedHomeMotionTests.cs
```

保留 Shared Planner 时，Arm1 仍可继续使用共享 Radial 求解。

### 3. 只回退 Arm1 共享规划器接入

恢复：

```text
Scripts/Demos/Transfer/Mask/TransferStationMotionPath.cs
```

注意：如果同时恢复 `TransferMaskDemoController.cs`，旧的 `NormalizeEquivalentJointTurns()` 会重新引入约 360° Raw 数值跳变。

### 4. 完整回退

从远端完整基线分支创建新恢复分支，或按文件复制，不执行 `git reset --hard`：

```powershell
git switch -c codex/restore-before-foldthrough `
  origin/codex/action-zero-full-worktree-baseline-20260731
```

若 Git 远端不可用，可从 `repository.bundle` 恢复；若只需叠加实施前未提交工作区，使用 `working-tree.patch`。

## 决策补救点

| 决策 | 当前选择 | 事后补救 |
|---|---|---|
| Arm2 是否主动穿越 | 开启 | Inspector 关闭 `Arm2UsePlannedFoldThrough` |
| FoldThrough 速度 | 复用 `MotionSpeedDegPerSecond` | 修改场景导出值，不改算法 |
| ramp | `0.08 s` | 调整 `Arm2FoldThroughRampDuration` 后重跑 FPS 测试 |
| 奇异事件阈值 | Enter `0.5 px` / Exit `1.0 px` | 修改导出值；要求 `Exit > Enter` |
| Raw J3 越过 -180° | 允许 | 若硬件不允许，关闭生产开关，不得用 Wrap 替代 |
| Rear 换向 | 只写 J2 | 若设备包络不允许，在独立 Lab 研究路径；不要恢复三关节同时扭转 |
| 二维净空 | 场景 Polygon 中心线采样 | 接入真实连杆包络后替换验证器 |

## 回退后验证

任何回退至少执行：

```text
dotnet build
全量 xUnit
TransferMask 60 FPS 一完整循环
Pause / Resume
中途 Reset
目标路线连续运行
```

如恢复旧 Front 半径旋转，应明确记录：Arm2 将不再执行真实 Rear/FoldThrough；这属于功能降级，不应被描述为同等实现。
