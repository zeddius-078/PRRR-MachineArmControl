# Arm1 / Arm2 动作零位统一150°验证

## 结论

按机械臂结构一致性的要求，两臂动作零位统一为：

$$
\beta_{\mathrm{Arm1}}=\beta_{\mathrm{Arm2}}=-150^\circ
$$

对应视觉开口：

$$
\gamma=180^\circ-|\beta|=30^\circ
$$

实际 Godot 运行日志确认：

```text
Arm1 Action Zero J3 = -150.00°
Arm2 Action Zero J3 = -150.00°
```

## 场景标定

两臂连杆长度均为 `101 px`，工具偏移为 `157 px`。目标腕点半径为：

$$
d_w=2(101)\cos75^\circ=52.281447\text{ px}
$$

由于两臂工具腕点位于 TCP 的不同侧：

$$
R_{\mathrm{Arm1}}=157-d_w=104.718553\text{ px}
$$

$$
R_{\mathrm{Arm2}}=157+d_w=209.281447\text{ px}
$$

本次运行时只修改：

```text
Arm2MinimumActionZeroBendDegrees: 169.9° → 149.9°
Calibration/Arm2ActionZeroTcp:
    (1174.6055, 293) → (1209.2814, 293)
```

Arm1、控制器、IK、Polar Path、状态机、速度、工位、路径与 UI 均未修改。

## 风险边界

当前路线中最近的 S08 工位半径约为 `220.048 px`，因此 Arm2 旋转前的
径向行程仅约：

$$
220.048-209.281\approx10.77\text{ px}
$$

这仍满足原有 Polar Path 的约束：

$$
R_{\text{safe}}\le
\min(R_{\text{source}},R_{\text{target}})
$$

但应准确理解：

- 两臂视觉折叠形态现在一致；
- Arm2 仍执行“径向缩回→定半径旋转→径向伸出”；
- Arm2 的实际径向缩回距离明显小于之前170°方案的约45.45 px；
- 当前验证不等于有厚度连杆的三维刚体碰撞证明；
- 若未来加入半径小于209.281 px的新S工位，路径构建会明确拒绝启动。

## 验证

```text
统一150°专项测试：2/2 PASS
dotnet build：0 warning，0 error
完整测试：96/96 PASS
```

Godot Mono，60 Hz，10个自动循环：

```text
PASS
validated HomeTransfer = 47
Arm1 Action Zero J3 = -150.00°
Arm2 Action Zero J3 = -150.00°
EB→S03 max ΔJ3 = 0.0001°
EB→S03 max ΔJ4 = 0.0001°
max joint frame step = 11.54°
max base frame step = 1.64 px
```

Godot Mono，240 Hz，1个自动循环：

```text
PASS
max joint frame step = 2.91°
max base frame step = 0.41 px
```

Pause/Resume、中途Reset、自动循环、Arm1 A—B轴、Arm2径向/旋转互锁、
Mask工位旋转和长期回全局Park均通过。

## 回退到Arm2 170°

```powershell
& .\patches\baseline-arm1-150-arm2-170-before-unification\restore-arm2-170.ps1
```

同时恢复对应测试：

```powershell
& .\patches\baseline-arm1-150-arm2-170-before-unification\restore-arm2-170.ps1 -IncludeTests
```
