# Action Zero Profile 与腕点拓扑保护验证

## 1. 验证结论

本轮已将三个原本容易混淆的参数拆开：

| 参数 | 单一语义 | 当前生产值 |
|---|---|---|
| `BendSign` | Joint3 采用哪一侧 IK 折叠分支 | Arm1/Arm2 均为 `-1` |
| `TargetBendDegrees` | 折弯程度 \(\lvert\beta\rvert\) | Profile 为 \(150^\circ\)，Arm2 兼容覆盖为 \(170^\circ\) |
| `WristSide` | 腕点沿工具方向位于基座前侧或后侧 | Arm1 `Rear`，Arm2 兼容覆盖为 `Front` |

生产画面和数值保持原状：

| 机械臂 | BendSign | TargetBend | WristSide | 局部姿态 \((J2,J3,J4)\) |
|---|---:|---:|---|---|
| Arm1 | -1 | \(150^\circ\) | Rear | \((-105^\circ,-150^\circ,-105^\circ)\) |
| Arm2 | -1 | \(170^\circ\) | Front | \((85^\circ,-170^\circ,85^\circ)\) |

Arm2 的 `Arm2ActionZeroTcp=(1174.6055,293)` 未改变。Arm1/Arm2 的工位、路径、速度、状态机、基座轴、Radial/Transition/Inline 和 Polar Motion 均未重写。

## 2. 共享 Profile

唯一机械参数源为：

`PRRR_Arm/ActionZero/transfer_action_zero_profile.tres`

源参数：

| 参数 | 值 |
|---|---:|
| \(L_1\) | 101 px |
| \(L_2\) | 101 px |
| 工具局部偏移 | \((157,0)\) px |
| ReachEpsilon | 0.5 px |
| BendSign | -1 |
| TargetBend | \(150^\circ\) |
| DefaultWristSide | Rear |
| LocalToolDirection | \(+X\) |
| WristSingularityMargin | 0.5 px |

TCP、真实腕点、关节姿态和半径均由 `TransferActionZeroResolver` 派生，不再作为可独立编辑的第二份真值。

真实腕点使用完整向量计算：

\[
\mathbf W
=
\mathbf P_{\mathrm{TCP}}
-
\mathbf R(\phi)\mathbf t
\]

腕点距离为：

\[
d_w
=
\sqrt{L_1^2+L_2^2+2L_1L_2\cos\lvert\beta\rvert}
\]

当前等长连杆可化为：

\[
d_w=2L\cos\left(\frac{\lvert\beta\rvert}{2}\right)
\]

“腕点位于哪一侧”作为数学模型的显式有符号变量：

\[
\sigma_w=
\begin{cases}
-1,&\text{Rear，腕点位于工具反方向}\\
+1,&\text{Front，腕点位于工具正方向}
\end{cases}
\]

定义有符号腕点距离：

\[
s_w
=
\sigma_w d_w
=
(\mathbf W-\mathbf B)\cdot\mathbf e_\phi
\]

因此腕点位置统一写为：

\[
\mathbf W
=
\mathbf B+s_w\mathbf e_\phi
\]

TCP 位置为：

\[
\mathbf P_{\mathrm{TCP}}
=
\mathbf W+\mathbf R(\phi)\mathbf t
\]

在 TCP、腕点和基座共线，且工具偏移为
\(\mathbf t=(t,0)\) 时：

\[
R_{\mathrm{TCP}}=t+\sigma_w d_w
\]

这意味着 `WristSide` 不只是文本标签，而是明确参与腕点和 TCP
位置计算的离散侧向变量。解析结果同时输出 `WristSideSign`
与 `SignedWristDistance`，用于日志、Lab 和测试核验。

数值核验：

| \(\lvert\beta\rvert\) | \(d_w\) | Rear TCP 半径 | Front TCP 半径 |
|---:|---:|---:|---:|
| \(150^\circ\) | 52.281 px | 104.719 px | 209.281 px |
| \(170^\circ\) | 17.605 px | 139.395 px | 174.605 px |

因此，同样把折弯角从 \(150^\circ\) 增加到 \(170^\circ\)：

- Rear 拓扑的 TCP 反而向外移动约 34.676 px；
- Front 拓扑的 TCP 向内回缩约 34.676 px。

这解释了此前“相同 β 调整却出现相反视觉趋势”的根因。

奇异位置本阶段只作为 \(\sigma_w=0\)、\(s_w=0\) 的预留标记。
不在本轮继续讨论跨越方式或生产路径约束。

TransferMaskDemo 使用同一模型发布两臂的实时侧向状态：

```text
Arm1 / Arm2
→ 当前 TCP 与工具方向
→ 真实腕点 W
→ σ_w、s_w、d_w 与侧向区域
→ TransferProgressSnapshot
→ 左侧只读状态显示
```

生产路径不再把 `Front` 或 `Rear` 相等性当作动作开关。
`TryRequireSide` 已从 Arm2 路径准备和运行时关节写入链中移除；
侧别变化和奇异位置只作为可观测标记。有限数值、腔室边界、
Exact IK、Joint 分支连续性，以及径向/旋转互锁仍然是硬性执行条件。

## 3. Compatibility Override

Arm2 当前仍使用迁移兼容覆盖：

```text
Arm2UseCompatibilityTargetBendOverride = true
Arm2CompatibilityTargetBendDegrees = 170
Arm2UseCompatibilityWristSideOverride = true
Arm2CompatibilityWristSide = Front
```

覆盖只改变 TargetBend 和 WristSide，不复制 \(L_1\)、\(L_2\)、工具偏移或 BendSign。启动日志会输出覆盖状态。Profile 或覆盖参数在运行动画期间发生变化时，控制器会在关节写入前停止，并要求重置场景。

移除覆盖的前提是：

1. 在独立 Lab 中批准两臂共同的 TargetBend 和 WristSide；
2. 为 Front/Rear 切换选定有设备净空证据的非奇异路径；
3. 完成设备碰撞包络验证；
4. 再进入第三阶段生产接入。

## 4. TransferMaskDemo 实时腕点侧向模型

逐样本计算：

\[
d_w(t)=\left\|\mathbf W(t)-\mathbf B\right\|
\]

\[
s_w(t)=
\left(\mathbf W(t)-\mathbf B\right)\cdot\mathbf e_\phi(t)
\]

控制器逐帧派生：

\[
\sigma_w(t)=
\begin{cases}
-1,&s_w(t)<-\epsilon\\
0,&\lvert s_w(t)\rvert\le\epsilon\\
+1,&s_w(t)>\epsilon
\end{cases}
\]

并通过 `TransferProgressSnapshot` 将两臂当前的 `Region`、
\(\sigma_w\) 和 \(s_w\) 发送给左侧只读状态区。

`Front`、`Rear`、`Lateral` 和 `Singular` 不再作为路径切换命令，
也不要求运行状态始终等于 Action Zero 的初始侧别。`Singular`
只显示为诊断标记。

仍然阻断执行的条件包括：

- 输入出现 NaN/Infinity；
- TCP 离开腔室边界；
- Exact IK 失败或发生投影；
- BendSign 或关节连续性发生异常；
- 径向运动和基座旋转互锁失败。

因此侧向模型只描述“当前腕点位于工具轴哪一侧”，不反向控制运动。

## 5. 自动验证结果

环境：

```text
Godot 4.5 stable Mono
.NET 8 test project
NVIDIA GeForce RTX 5090 / Vulkan Forward+
```

| 验证 | 结果 | 关键证据 |
|---|---|---|
| `dotnet build PRRR-Arm.sln --no-restore` | PASS | 0 errors；保留 1 个既有测试程序集类型冲突 warning |
| xUnit 全量 | PASS | 124/124 |
| TransferMask 60 FPS | PASS | 完整流程、Pause/Resume、中途 Reset、10 个自动循环 |
| TransferMask 240 FPS，1 循环 | PASS | 最大关节单步 2.91°，最大基座单步 0.41 px |
| TransferMask 240 FPS，10 循环 | 既有 watchdog 未通过 | `ContinuousRestart` 阶段达到 120000 帧预算 |
| Lab headless smoke | PASS | 场景加载、Profile 解析、UI/独立机械臂绑定无错误 |
| Lab 真实 Vulkan 渲染 | PASS | 五组场景均输出 PNG |
| TransferMask 真实 Vulkan 渲染 | PASS | 两臂 Action Zero 和 Arm2 合法径向关键帧均输出 PNG |

60 FPS 十循环的最终关键量：

```text
validatedHomeTransfers = 47
maxHomeTransferDeltaJ3 = 0.0000 deg
maxHomeTransferDeltaJ4 = 0.0001 deg
EB→S03 DeltaJ3 = 0.0000 deg
EB→S03 DeltaJ4 = 0.0000 deg
Arm1 Action Zero J3 = -150.00 deg
Arm2 Action Zero J3 = -170.00 deg
maxJointStep = 11.54 deg
maxBaseStep = 1.64 px
```

240 FPS 十循环失败来自既有“按帧数” watchdog；同一代码在 240 FPS 单循环通过，不能把十循环结果包装成运动学通过，也不能仅凭该结果判定轨迹错误。

## 6. 未扩展的边界

- 非零半径 CW/CCW 腕点绕行只在 Lab 中计算，未接入生产。
- Lab 的“运动学安全”不等于设备刚体碰撞认证。
- 未修改 ProceduralTransferDemo、MovingBaseTransferDemo、全局 IK 评分、生产状态机和路径拓扑。
- Marker 暂时保留为兼容校验参考；Profile 派生值与 Marker 不一致时阻断启动。
