# Shared Joint-space Radial Planner 规格

## 目标

抽取 Procedural 和 TransferMask Arm1 已经使用的：

```text
ΔJ2 : ΔJ3 : ΔJ4 = 1 : -2 : 1
```

形成无 Node、无状态机、无 UI、无关节写入职责的纯计算模块。

建议类型：

```text
TransferJointSpaceRadialPlanner
TransferJointSpaceRadialPath
TransferJointSpaceRadialSample
TransferJointSpaceRadialSettings
```

位置：

```text
Scripts/Demos/Transfer/Shared/TransferJointSpaceRadialPath.cs
```

## 真值和派生量

真值：

- Geometry；
- Base；
- StartJointPose（raw / unwrapped）；
- RadialAxis；
- ToolDirection；
- TargetSignedWristDistance 或 TargetTcpRadius；
- 允许的参数方向；
- JointLimits；
- Motion / validation settings。

派生量：

- EndJointPose；
- TCP；
- Wrist；
- signed wrist distance；
- topology；
- TCP arc length；
- singular crossing count。

TCP、Wrist 不可反向控制 joint trajectory。

## 适用条件

必须全部满足：

1. \(L_1=L_2\)，误差在配置容差内；
2. 工具方向固定；
3. 径向轴固定；
4. StartJointPose 的工具角与 ToolDirection 一致；
5. \(J_2+J_3/2\) 与径向轴一致；
6. 工具偏移旋转后与径向轴共线；
7. Joint3 允许使用 raw angle 穿过 ±180°；
8. 目标在 `1:-2:1` 可达区间；
9. JointLimits 对整段成立。

不满足时返回错误，不回退到通用 IK。

## 轨迹

\[
\mathbf q(s)=
\begin{bmatrix}J_{2,0}\\J_{3,0}\\J_{4,0}\end{bmatrix}
+
s
\begin{bmatrix}1\\-2\\1\end{bmatrix}
\]

约束：

\[
J_2+\frac{J_3}{2}=\text{constant}
\]

\[
J_2+J_3+J_4=\text{constant}
\]

目标解通过现有语义在允许的 \(s\) 区间内搜索，并保留明确的 travel direction；不得只根据 Wrapped BendSign 选择。

## 采样

`SampleByParameter(t)`：

- 线性采样 raw joint；
- FK 派生 Wrist/TCP；
- 计算 signed wrist distance；
- 分类 Rear / Singular / Front。

`SampleByNormalizedDistance(u)`：

- 使用内部 TCP arc-length table；
- 将距离反解为 parameter；
- 供 `ArcLengthMotionProfile` 驱动。

反向：

```text
SampleByNormalizedDistance(1-u)
```

不得重新求端点或 IK。

## 时间参数

复用 `ArcLengthMotionProfile`：

- Planner 同时提供 TCP arc-length table，供以末端距离为真值的调用方使用；
- Arm2 FoldThrough 以最大关节行程（rad）作为 profile PathLength，
  以现有关节速度（rad/s）驱动，确保 J2/J3/J4 均不超过共享速度；
- Arm1 仍由既有 StationPath 末端弧长速度驱动；
- ramp 使用当前 half-cosine；
- 不创建 Tween/Timer；
- Pause 只冻结 elapsed；
- Resume 继续同一 elapsed。

验证：

- q 连续；
- q_dot 连续；
- q_ddot 在阶段边界无明显跳变；
- TCP speed 无尖峰；
- 奇异点不重置时间。

## 迟滞

配置：

```text
SingularEnterDistance
SingularExitDistance
```

要求：

```text
0 ≤ Enter < Exit
```

状态机：

```text
Rear
→ distance≤Enter: Singular
→ signed distance≥Exit: Front
```

反向同理。

一次单调 Planned FoldThrough 必须记录且只记录一次 Rear↔Front。

## 计划穿越验证

`RequireTopologyCrossing=true` 时：

- 起终点必须是相反非奇异侧；
- 必须恰好一次进入 Singular；
- 必须恰好一次离开 Singular；
- signed wrist distance 单调；
- raw J3 单调穿过 ±180°；
- tool angle 残差合格；
- axis lateral residual 合格。

普通 joint-space Radial 可设置 `RequireTopologyCrossing=false`。

## 诊断

错误至少包含：

- context；
- start/end raw joints；
- target signed wrist distance；
- sample index；
- TCP/Wrist；
- signed wrist distance；
- topology；
- tool angle residual；
- axis residual；
- joint-limit result。

前缀：

```text
[JointSpaceRadialInvalid]
[PlannedFoldThroughViolation]
[UnexpectedSingularEntry]
```

## 机械安全边界

Planner 只证明二维运动学。生产接入还需用场景 Polygon 对：

- Joint3；
- Joint4；
- Tool/TCP；
- 连杆分段采样点

执行近似二维净空检查。该检查不能称为真实机械碰撞认证。
