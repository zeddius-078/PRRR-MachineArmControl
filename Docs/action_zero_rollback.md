# Action Zero Profile / Topology 改造回退说明

## 1. 恢复点

远端与本地基线：

```text
branch: codex/action-zero-pre-profile-baseline-20260730
commit: 6cf8af3941cc4f7060126d7fd09f81dc1044d733
remote: origin/codex/action-zero-pre-profile-baseline-20260730
```

仓库外备份：

```text
F:\GodotProject\Backups\PRRR-Arm-action-zero-before-profile-20260730
```

关键文件：

```text
PRRR-Arm-action-zero-baseline.bundle
prebaseline-worktree.binary.patch
untracked-manifest.txt
```

校验：

```text
Bundle SHA256:
029A35D1E29171786300D73C13BB591B251E54AE5138F1A30A58092C00B6EB8A

Patch SHA256:
6473D4BBE8F92BC1810D554B5478860F66D8A0BAB61C6B51FEBD4FAAFAB5553A
```

## 2. 推荐的功能级回退

必须按依赖相反顺序执行，不使用 `git reset --hard`：

```powershell
git revert 2228e57  # 独立 Lab、截图辅助与实验测试
git revert 1aef179  # Arm2 腕点拓扑保护
git revert 783a576  # 共享 Profile 与生产兼容绑定
```

每一步回退后执行：

```powershell
dotnet build PRRR-Arm.sln --no-restore
dotnet test Tests/PRRR-Arm.Tests/PRRR-Arm.Tests.csproj --no-build
```

原因：

- Lab 依赖共享 Profile 和拓扑计算，必须先移除；
- Arm2 拓扑保护依赖 Profile 派生几何，第二步移除；
- 最后恢复原控制器字段和场景绑定。

## 3. 单独关闭兼容覆盖

当前不建议直接关闭。若后续已经批准共享 TargetBend/WristSide，可在场景中显式设置：

```text
Arm2UseCompatibilityTargetBendOverride = false
Arm2UseCompatibilityWristSideOverride = false
```

关闭后控制器会用共享 Profile 的 Rear/150° 重新派生 Arm2。由于现有 Arm2 工位纯径向路径会改变拓扑，必须先通过 Lab 与设备净空评审；否则配置校验会阻断，不能用静默换解绕过。

## 4. 仅回退视觉截图或 Lab

只需回退 `2228e57`。生产 Demo 的 Profile 与拓扑保护不会受影响。

## 5. 完整恢复基线

如需在独立目录检查原状态，可从 Bundle 克隆，不覆盖当前工作区：

```powershell
git clone `
  F:\GodotProject\Backups\PRRR-Arm-action-zero-before-profile-20260730\PRRR-Arm-action-zero-baseline.bundle `
  <new-directory>
```

也可以从远端基线分支创建新的检查分支。不得在当前含用户工作的目录执行破坏性重置。

## 6. 未修改模块及原因

| 模块 | 未修改原因 |
|---|---|
| `ProceduralTransferDemo` | 仅作为坐标约定和连续 IK 参考；修改会扩大生产回归范围 |
| `MovingBaseTransferDemo` | 当前仅复用其基座语义；A—B 轴已经稳定 |
| `PlanarArmKinematics` | 现有 Exact IK 能表达两种拓扑；根因是参数语义混用，不是 IK 公式错误 |
| `TransferExecutionPhase` | 状态机不是本轮根因，且 60 FPS 十循环已稳定 |
| Arm1 station planner | Radial/Transition/Inline 已达到既有效果，本轮只迁移 Action Zero 真值来源 |
| Arm2 Polar Motion 生成算法 | 当前 Front 路径合法；新增的是输入/样本保护，不重写路径 |
| 工位、UI、速度曲线 | 与 BendSign/TargetBend/WristSide 拆分无直接关系 |

## 7. 风险补充

1. **二维模型边界**：当前只验证平面运动学，不能替代真实机械厚度、Z 向间隙、线缆和腔体碰撞认证。
2. **兼容覆盖债务**：Arm2 仍有临时 TargetBend/WristSide override；未经第三阶段批准不能删除。
3. **Marker 双重存在**：Marker 仍保留用于迁移校验，但 Profile 是真值。二者不一致会阻断启动，这是有意的安全失败。
4. **高帧率 watchdog**：240 FPS 十循环仍受 120000 帧预算限制；不能靠放宽运动约束或加速动画掩盖。
5. **实验路径误用**：CW/CCW 圆弧只证明运动学不穿内奇异区，未证明设备无碰撞，禁止直接复制到生产。
