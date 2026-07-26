# TransferMaskDemo 动作零位修复验证

> 当前实现已被接受为工程主线基线。本文件保留本轮运行证据；历史回退补丁、
> 修复前快照和过程审计稿已在基线收口时删除，后续回退统一依赖正式 Git 提交。

验证日期：2026-07-25

## 修改前后核心对比

| 项目 | 修改前 | 修改后 |
|---|---|---|
| Action Zero 切换 | Mover + J2/J3/J4 普通 Lerp | Mover + J2 最短角同步；J3/J4 常量 |
| EB → S03 最大 ΔJ3 | 30.55° | 0.0000° |
| EB → S03 最大 ΔJ4 | 179.72° | 0.0000° |
| J2 角度域 | 原始值直接 Lerp | `PlanarArmKinematics.UnwrapNear` |
| 基座 | Dock B → Dock A，合法但与三关节扭转叠加 | 同一路径，仍由 `TransferBaseAxis` 和唯一写入口约束 |
| 工位 Action Zero | 各工位独立 Home IK、正反分支混用 | J3=-175°、J4=-92.5° 的统一 canonical fold |
| S03 局部动作 | 已是 Centered，但入口姿态错误 | 保持 Centered 单段纯 Radial，入口姿态正确 |
| 循环角状态 | 可能累积等价圈 | 每个 Arm1 工位动作完成后在安全静止点归一化等价圈 |

## 工位间 Action Zero 计划矩阵

下表由 `Arm1ActionZeroTransferPlanTests.RequiredStationPairMatrixIsReversibleAndKeepsTheCanonicalFold` 对全部样本验证。轴外误差为纯计划采样值；实际场景另由 headless 每帧验证。

| 路径 | 模式 | ΔJ2 | 最大ΔJ3 | 最大ΔJ4 | 基座位移 | 轴外误差 | β方向 | \|β\| | 结果 |
|---|---|---:|---:|---:|---:|---:|---:|---:|---|
| EA→EB | Constrained | -29.074° | 0° | 0° | 105 px | 0 px | - | 175° | 通过 |
| EB→EA | Constrained | +29.074° | 0° | 0° | 105 px | 0 px | - | 175° | 通过 |
| EA→F01 | Constrained | -107.223° | 0° | 0° | 0 px | 0 px | - | 175° | 通过 |
| EB→F01 | Constrained | -78.149° | 0° | 0° | 105 px | 0 px | - | 175° | 通过 |
| F01→EA | Constrained | +107.223° | 0° | 0° | 0 px | 0 px | - | 175° | 通过 |
| F01→EB | Constrained | +78.149° | 0° | 0° | 105 px | 0 px | - | 175° | 通过 |
| EA→F02 | Constrained | -107.223° | 0° | 0° | 105 px | 0 px | - | 175° | 通过 |
| EB→F02 | Constrained | -78.149° | 0° | 0° | 0 px | 0 px | - | 175° | 通过 |
| F02→EA | Constrained | +107.223° | 0° | 0° | 105 px | 0 px | - | 175° | 通过 |
| F02→EB | Constrained | +78.149° | 0° | 0° | 0 px | 0 px | - | 175° | 通过 |
| F01→F02 | Constrained | 0° | 0° | 0° | 105 px | 0 px | - | 175° | 通过 |
| F02→F01 | Constrained | 0° | 0° | 0° | 105 px | 0 px | - | 175° | 通过 |
| EA→S03 | Constrained | +77.540° | 0° | 0° | 0 px | 0 px | - | 175° | 通过 |
| EB→S03 | Constrained | +106.614° | 0° | 0° | 105 px | 0 px | - | 175° | 通过 |
| F01→S03 | Constrained | -175.236° | 0° | 0° | 0 px | 0 px | - | 175° | 通过 |
| F02→S03 | Constrained | -175.236° | 0° | 0° | 105 px | 0 px | - | 175° | 通过 |
| S03→EA | Constrained | -77.540° | 0° | 0° | 0 px | 0 px | - | 175° | 通过 |
| S03→EB | Constrained | -106.614° | 0° | 0° | 105 px | 0 px | - | 175° | 通过 |
| S03→F01 | Constrained | +175.236° | 0° | 0° | 0 px | 0 px | - | 175° | 通过 |
| S03→F02 | Constrained | +175.236° | 0° | 0° | 105 px | 0 px | - | 175° | 通过 |
| EB→S03 | Legacy（修改前复现） | -58.32° 原始端点差 | 30.55° | 179.72° | 105 px | 0 px | 中途换支 | 164.54°→164.90° | 失败 |

## 折弯优化

目标公式：

```text
desiredMagnitude = min(2 × magnitudeBefore, 175°)
```

所有修改前 Action Zero 的两倍值都超过 175°，因此物理目标是 175°，不是 329°～340°。Wrapped 物理角不允许超过 180°。

| 对象 | β before | \|β\| before | β after | \|β\| after | 提升 | 目标 | 结果 |
|---|---:|---:|---:|---:|---:|---:|---|
| F01 | +164.64° | 164.64° | -175.00° | 175.00° | +6.29% | 175° cap | 通过；统一为反折弯 |
| F02 | +164.64° | 164.64° | -175.00° | 175.00° | +6.29% | 175° cap | 通过；统一为反折弯 |
| EA | +164.46° | 164.46° | -175.00° | 175.00° | +6.41% | 175° cap | 通过；统一为反折弯 |
| EB | -164.54° | 164.54° | -175.00° | 175.00° | +6.36% | 175° cap | 通过 |
| S03 | +164.90° | 164.90° | -175.00° | 175.00° | +6.12% | 175° cap | 通过；统一为反折弯 |
| Arm2 | -169.78° | 169.78° | -175.00° | 175.00° | +3.07% | 175° cap | 通过 |

Dock A/B 的 `(60°,-120°,60°)` 是长期空闲全局默认姿态，不是工位 Action Zero；本次按职责边界保留不变。

## S03 纯 Radial

验证：

```text
Offset from Axis = 0（浮点容差内）
path.IsCentered = true
全部 101 个采样点 Kind = Centered
全部采样点 HasJointPose = true
ΔJ2 : ΔJ3 : ΔJ4 = 1 : -2 : 1
终点 TCP residual ≤ 2 px
缩回使用同一路径的 1 - pathT
局部动作期间 Mover 固定在 Dock A
```

测试：`S03CanonicalActionZeroBuildsOnePureRadialSegment`，通过。

## 编译与自动测试

```text
dotnet build PRRR-Arm.sln --no-restore
结果：成功，0 error；一次完整重建显示 1 个既有 Godot 测试生成代码 CS0436 警告

dotnet test Tests/PRRR-Arm.Tests/PRRR-Arm.Tests.csproj --no-restore
结果：95/95 通过
```

Godot Mono headless：

```text
Godot_v4.5-stable_mono_win64.exe
  --headless
  --fixed-fps 240
  --path F:\GodotProject\PRRR-Arm
  --scene res://Tests/Headless/TransferMask/transfer_mask_headless_smoke.tscn
```

结果：

```text
PASS
10 个自动完整循环
47 次 Arm1 HomeTransfer
全 HomeTransfer max ΔJ3 = 0.0000°
全 HomeTransfer max ΔJ4 = 0.0002°
EB→S03 max ΔJ3 = 0.0000°
EB→S03 max ΔJ4 = 0.0000°
Arm1 Action Zero J3 = -175.00°
Arm2 Action Zero J3 = -175.00°
最大物理关节单帧步长 = 3.84°
最大基座单帧步长 = 0.41 px
Pause/Resume 通过
中途 Reset 通过
Mask 工位位置/旋转通过
Arm2 径向/旋转互锁通过
长期空闲返回全局默认通过
```

另以 `--fixed-fps 60` 重跑同一套 10 循环，结果同样通过：最大物理关节单帧步长 14.87°、最大基座单帧步长 1.64 px；EB→S03 的 J3/J4 变化仍均为 0.0000°。

Legacy 开关另用
`res://Tests/Headless/TransferMask/transfer_mask_legacy_headless_smoke.tscn`
执行 1 个自动完整循环，结果通过。它验证旧执行分支仍可人工启用；由于场景 canonical 标定已经统一，Legacy smoke 不会重新制造修改前的混合折弯分支。Legacy 的 Shuttle 完成时间为 8.833 s，新模式为 6.754 s。
