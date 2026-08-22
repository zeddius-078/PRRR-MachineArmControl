# 运动学与数学概念

## 1. 坐标、单位与符号

| 符号 | 含义 | 单位 |
|---|---|---|
| \(\mathbf B\) | 机械臂基座全局位置 | Godot 像素坐标 px |
| \(L_1,L_2\) | 两段主连杆长度 | px |
| \(\theta_1,\theta_2,\theta_3\) | 代码中的三旋转关节角，对应场景 Joint2/3/4 | rad |
| \(\phi\) | 工具全局方向角 | rad |
| \(\mathbf t\) | `ToolLocalOffset`，Joint4 腕点到 TCP 的工具局部向量 | px |
| \(\mathbf W\) | 腕点全局位置 | px |
| \(\mathbf P\) | TCP 或取片点全局位置 | px |
| \(s\) | 路径累计弧长 | px |
| \(v\) | 演示末端速度 | px/s |
| \(\kappa\) | 平面曲线有符号曲率 | 1/px |

[场景事实] 当前 Action Zero Resource 使用 \(L_1=L_2=101\) px、\(\mathbf t=(157,0)\) px。这里的 px 是演示坐标单位，不是设备毫米。

## 2. PRRR

**一句话定义**  
[数学解释] PRRR 表示一个移动关节 P（Prismatic）加三个旋转关节 R（Revolute）。

**机械直观**  
Arm1 的整个基座可沿 DockA-DockB 轴平移，随后 Joint2、Joint3、Joint4 在 2D 平面旋转。Arm2 的场景基座固定，因此运行时只使用 RRR 部分。

**数学表达**

\[
\mathbf q =
\begin{bmatrix}
d & \theta_1 & \theta_2 & \theta_3
\end{bmatrix}^{\mathsf T}
\]

其中 \(d\) 是基座在标定轴上的位置参数；Arm2 可视为 \(d\) 固定。

**代码位置**

- `TransferBaseAxis.cs`：Arm1 的 P 关节。
- `PlanarArmKinematics.cs:L190-L414`：RRR 的平面正逆运动学。
- `TransferMaskDemoController.cs:L278-L297`：Arm1/Arm2 节点组装。

**常见误解**  
[代码事实] `PlanarJointPose.Theta1/2/3` 对应场景名称 Joint2/3/4；编号差一来自设备命名，不表示缺少一个旋转关节。

## 3. P 关节与移动基座

**一句话定义**  
P 关节沿一条直线改变基座位置，不改变基座自身朝向。

**机械直观**  
Arm1 在 EFEM 的两个 Dock 之间横移，使同一套 RRR 机构服务不同工位。

**数学表达**

\[
\mathbf B(u)=\mathbf D_A+u(\mathbf D_B-\mathbf D_A),\qquad 0\le u\le1
\]

其中 \(\mathbf D_A,\mathbf D_B\) 是 Dock Marker 的全局位置。

**代码位置**  
`TransferBaseAxis.TryInterpolate()`、`TryConstrain()` 和 `TryResolveDock()`。

**常见误解**  
[场景事实] `TransferBaseAxis` 不是任意二维平移；偏离标定轴或超出端点容差会被拒绝。

## 4. R 关节与 Joint2/3/4

**一句话定义**  
R 关节用角度描述相邻连杆之间的旋转。

**机械直观**

- Joint2：第一连杆相对基座的角度 \(\theta_1\)；
- Joint3：第二连杆相对第一连杆的弯折角 \(\theta_2\)；
- Joint4：工具相对第二连杆的补偿角 \(\theta_3\)。

工具角满足：

\[
\phi=\theta_1+\theta_2+\theta_3
\]

**代码位置**  
`PlanarJointPose.ToolAngle`。

**常见误解**  
[数学解释] Joint4 不是独立决定 TCP 位置的第三根主连杆；本模型中它主要决定工具方向，TCP 位置还包含固定 `ToolLocalOffset`。

## 5. TCP 与 ToolLocalOffset

### TCP

**一句话定义**  
TCP（Tool Center Point，工具中心点）是规划器要求与工位/晶圆中心对准的末端参考点。

**机械直观**  
片叉图片的原点、Joint4 和晶圆中心不一定重合，所以不能直接拿 Joint4 位置当取片点。

### ToolLocalOffset

**一句话定义**  
`ToolLocalOffset` 是在工具局部坐标系中从腕点 Joint4 指向 TCP 的向量。

二维旋转矩阵为：

\[
\mathbf R(\phi)=
\begin{bmatrix}
\cos\phi & -\sin\phi\\
\sin\phi & \cos\phi
\end{bmatrix}
\]

TCP 与腕点关系：

\[
\mathbf P=\mathbf W+\mathbf R(\phi)\mathbf t
\]

反解腕点：

\[
\boxed{\mathbf W=\mathbf P-\mathbf R(\phi)\mathbf t}
\]

**代码位置**

- `PlanarArmKinematics.Solve()`：`L227-L229` 先旋转工具偏置再求腕点。
- `PlanarArmKinematics.Forward()`：`L190-L195` 最后加回工具偏置。

**常见误解**  
[数学解释] 若只减去工具长度标量而忽略 \(\mathbf t\) 的 Y 分量，工具旋转后会产生系统性 TCP 偏差；代码使用完整向量。

## 6. 正运动学 FK

**一句话定义**  
正运动学由基座和关节角计算 TCP。

第一主连杆端点：

\[
\mathbf J_3=\mathbf B+
L_1
\begin{bmatrix}
\cos\theta_1\\
\sin\theta_1
\end{bmatrix}
\]

腕点：

\[
\mathbf W=\mathbf J_3+
L_2
\begin{bmatrix}
\cos(\theta_1+\theta_2)\\
\sin(\theta_1+\theta_2)
\end{bmatrix}
\]

TCP：

\[
\mathbf P=\mathbf W+\mathbf R(\theta_1+\theta_2+\theta_3)\mathbf t
\]

**代码位置**  
`PlanarArmKinematics.Forward()`：`L190-L195`；`WristPosition()`：`L197-L201`。

**验证用途**  
[代码事实] IK 后再次调用 FK，计算 `PositionResidual`，防止“角度有限但 TCP 不对”的结果进入场景。

## 7. 逆运动学 IK

**一句话定义**  
逆运动学由目标 TCP、工具方向和基座求关节角。

### 7.1 先求腕点

\[
\mathbf r=\mathbf W-\mathbf B
=\mathbf P-\mathbf R(\phi)\mathbf t-\mathbf B,\qquad
r=\|\mathbf r\|
\]

### 7.2 余弦定理解弯折角

\[
\cos\theta_2=
\frac{r^2-L_1^2-L_2^2}{2L_1L_2}
\]

\[
\theta_2=\pm\arccos(\operatorname{clamp}(\cos\theta_2,-1,1))
\]

正负对应两个物理肘部分支。

### 7.3 解第一关节

令：

\[
\alpha=\operatorname{atan2}(r_y,r_x)
\]

\[
\beta=\operatorname{atan2}
\left(
L_2\sin\theta_2,
L_1+L_2\cos\theta_2
\right)
\]

则：

\[
\theta_1=\alpha-\beta
\]

### 7.4 解工具补偿关节

\[
\theta_3=\phi-\theta_1-\theta_2
\]

**代码位置**  
`PlanarArmKinematics.Solve()`：`L203-L378`，核心公式位于 `L278-L302`。

**常见误解**

- [数学解释] IK 返回两支并不代表运行时可以逐帧任意选支；机械臂会发生上下翻折闪现。
- [代码事实] 求解器把每个主值加上 \(-2\ldots2\) 圈等价角，按与参考姿态的总角差评分。
- [代码事实] Mask 执行链要求精确解并检查残差、弯折分支和相邻步长；投影解不会静默当作正常工位姿态。

## 8. 肘上/肘下与 BendSign

**一句话定义**  
`BendSign` 表示二连杆弯折的物理朝向。

代码用：

\[
\operatorname{BendSign}(\theta_2)
=\operatorname{sign}(\sin\theta_2)
\]

而不是直接使用 \(\operatorname{sign}(\theta_2)\)。

**原因**  
\(+156^\circ\) 与 \(-204^\circ\) 相差一整圈但表示同一物理姿态；其正弦同号。

**代码位置**

- `PlanarArmKinematics.PhysicalBendSign()`。
- `ProceduralTransferController.cs:L3235-L3243`。

**常见误解**  
[数学解释] Wrap 后角度的数值正负和物理肘上/肘下不是永远一一对应。

## 9. WristSide 与腕点拓扑

**一句话定义**  
`WristSide` 描述真实腕点沿工具方向位于 TCP 的前侧还是后侧。

令归一化工具方向为 \(\hat{\mathbf d}\)，则：

\[
d_w=(\mathbf W-\mathbf B)\cdot\hat{\mathbf d}
\]

- \(d_w>0\)：Front；
- \(d_w<0\)：Rear；
- \(|d_w|\le\varepsilon_{\text{lateral}}\)：Lateral；
- 腕点半径进入内奇异边界：Singular。

**代码位置**  
`TransferWristTopologyGuard.TryEvaluate()`。

**常见误解**  
[代码事实] WristSide 与 BendSign 是不同维度：一个描述腕点相对工具方向的前后侧，一个描述二连杆肘部折叠侧。

## 10. TargetBend 与 Action Zero

**一句话定义**  
Action Zero 是由目标弯折角、腕点侧别、工具方向、工具偏置和连杆长度共同确定的标准姿态，不是“所有角度都为 0”。

给定目标弯折角 \(\theta_b\)，腕点半径由余弦定理得到：

\[
r_w^2=L_1^2+L_2^2+2L_1L_2\cos\theta_b
\]

侧别符号 \(\sigma_w\in\{-1,+1\}\)：

\[
\mathbf W_{\mathrm{local}}
=\sigma_w r_w\hat{\mathbf d}
\]

\[
\mathbf P_{\mathrm{local}}
=\mathbf W_{\mathrm{local}}
+\mathbf R(\phi)\mathbf t
\]

然后使用强制 `BendSign` 的精确 IK 求局部关节姿态。

**代码位置**  
`TransferActionZeroProfile.cs:L237-L338`。

**当前配置**

| 参数 | 值 |
|---|---:|
| `Link1Length` | 101 px |
| `Link2Length` | 101 px |
| `ToolLocalOffset` | (157, 0) px |
| `BendSign` | -1 |
| `TargetBendDegrees` | 150° |
| `DefaultWristSide` | Rear (-1) |
| `LocalToolDirection` | (1, 0) |
| `WristSingularityMargin` | 0.5 px |

**常见误解**  
[代码事实] Action Zero Resource 的值必须与场景 Marker 和机械臂视觉几何同时一致；Resource 可解析并不自动证明场景标定正确。

## 11. 可达域与奇异位

二连杆腕点的理论可达半径：

\[
|L_1-L_2|\le r\le L_1+L_2
\]

代码加入 `ReachEpsilon`：

\[
r_{\min}=|L_1-L_2|+\varepsilon_r
\]

\[
r_{\max}=L_1+L_2-\varepsilon_r
\]

**代码位置**  
`PlanarArmGeometry.MinWristReach/MaxWristReach`：`PlanarArmKinematics.cs:L30-L31`。

**奇异直观**

- 外奇异：两连杆近乎完全伸直；
- 内奇异：两连杆近乎完全折叠；
- 此时小幅 TCP 变化可能对应较大关节角变化，数值分支也更难稳定。

[代码事实] Action Zero Resolver 还要求腕点到内边界的距离大于 `WristSingularityMargin`。

## 12. Wrap 与 Unwrap

**一句话定义**  
Wrap 把角度折回标准区间；Unwrap 从等价角中选择最靠近参考角的表达。

\[
\operatorname{wrap}(\theta)\in(-\pi,\pi]
\]

\[
\operatorname{unwrapNear}(\theta_{\mathrm{ref}},\theta)
=
\theta_{\mathrm{ref}}
+
\operatorname{wrap}(\theta-\theta_{\mathrm{ref}})
\]

**代码位置**  
`PlanarArmKinematics.cs:L407-L414`。

**常见误解**  
[数学解释] 只 Wrap 每一帧可能在 \(-\pi/\pi\) 边界产生数值跳变；运动连续性需要相对上一帧 Unwrap。

## 13. Radial 径向运动

**一句话定义**  
TCP 沿基座到目标的径向方向伸缩，同时保持指定工具方向/折叠拓扑。

共享关节空间径向规划器使用：

\[
\theta_1(s)=\theta_{1,0}+s,\quad
\theta_2(s)=\theta_{2,0}-2s,\quad
\theta_3(s)=\theta_{3,0}+s
\]

因此：

\[
\Delta\theta_1+\Delta\theta_3=-\Delta\theta_2
\]

且工具总角：

\[
\phi(s)=\theta_1(s)+\theta_2(s)+\theta_3(s)=\phi_0
\]

**代码位置**  
`TransferJointSpaceRadialPath.cs:L175-L241`；Mask Arm1 由 `TransferStationMotionPath.cs:L587-L625` 调用该规划器。

**常见误解**  
[数学解释] 上述关系保证工具角不变，但规划器仍须搜索 \(s\)、用 FK 检查目标半径、关节限位、对齐误差和拓扑跨越；它不是任意目标都精确可达的线性公式。

## 14. Transition 过渡运动

**一句话定义**  
Transition 在径向路径与工位 Inline 轴之间同时调整 TCP 位置和工具方向。

### Mask 工位路径

[代码事实] `TransferStationMotionPath` 使用三次 Bézier：

\[
\mathbf B_3(t)=
(1-t)^3\mathbf P_0
+3(1-t)^2t\mathbf P_1
+3(1-t)t^2\mathbf P_2
+t^3\mathbf P_3
\]

控制点沿两端切线放置，见 `TransferStationMotionPath.cs:L634-L657`。

### Procedural 优化路径

[代码事实] `ProceduralTransferController` 使用五次 Bézier：

\[
\mathbf B_5(t)=
\sum_{i=0}^{5}
\binom{5}{i}(1-t)^{5-i}t^i\mathbf P_i
\]

代码实现：`ProceduralTransferController.cs:L3147-L3165`。

为使两端曲率为零，控制点采用：

\[
\mathbf P_1=\mathbf P_0+h_0\hat{\mathbf t}_0,\quad
\mathbf P_2=\mathbf P_0+2h_0\hat{\mathbf t}_0
\]

\[
\mathbf P_4=\mathbf P_5-h_1\hat{\mathbf t}_1,\quad
\mathbf P_3=\mathbf P_5-2h_1\hat{\mathbf t}_1
\]

这样端点二阶差分为零：

\[
\mathbf P_2-2\mathbf P_1+\mathbf P_0=\mathbf 0
\]

\[
\mathbf P_5-2\mathbf P_4+\mathbf P_3=\mathbf 0
\]

在端点速度非零时，曲率为零，从而与直线 Radial/Inline 形成 G2 几何连续。

**候选筛选**  
`TryScoreG2Transition()`（`L2397-L2474`）检查：

- 导数不能退化；
- 不能明显逆着弦方向回头；
- 最大曲率；
- 曲率总变化；
- 拐点数量；
- 折线近似不得自交；
- 轨迹长度相对弦长的代价。

**常见误解**  
[数学解释] G2 连续只约束段界的位置、切线和曲率，不代表整条过渡曲线没有拐点，也不自动保证关节速度/加速度最优。

## 15. Inline 直排运动

**一句话定义**  
Inline 是 TCP 严格沿工位取放轴直进直出的一段直线。

\[
\mathbf P(\lambda)
=
\mathbf P_{\mathrm{start}}
+\lambda
(\mathbf P_{\mathrm{target}}-\mathbf P_{\mathrm{start}}),
\quad 0\le\lambda\le1
\]

**机械直观**  
片叉进入工位口后不再横向扫动，避免晶圆或片叉“撞墙”。

**常见误解**  
[代码事实] 预览线中的径向段不代表工位口直排；真正靠近工位的严格轴向段由 `Inline` 表示。

## 16. Arm2 工位极坐标路径

相对固定基座：

\[
\mathbf P(r,\alpha)
=\mathbf B+
r
\begin{bmatrix}
\cos\alpha\\
\sin\alpha
\end{bmatrix}
\]

`TransferPolarMotionPath` 定义三个可用阶段：

| 阶段 | 约束 |
|---|---|
| SourceRadial | \(\alpha=\alpha_s\)，只改变 \(r\) |
| Rotation | \(r=r_{\mathrm{safe}}\)，只改变 \(\alpha\)；仅在关闭 Planned FoldThrough 时用于 HomeTransfer |
| TargetRadial | \(\alpha=\alpha_t\)，只改变 \(r\) |

最短包角：

\[
\Delta\alpha=
\operatorname{wrap}_{[-\pi,\pi)}
(\alpha_t-\alpha_s)
\]

**代码位置**  
`TransferPolarMotionPath.cs`。

**常见误解**  
[代码事实] 场景中的 Path2D 连线用于拓扑/视觉。默认模式下，Arm2 的源/目标工位径向动作来自极坐标路径和 IK，而跨工位 HomeTransfer 来自单独的关节空间 FoldThrough，不是沿 Curve2D 逐点走。

## 17. Arm2 Planned FoldThrough

**一句话定义**  
[代码事实] FoldThrough 是 Arm2 在关节空间中由 Front 腕点拓扑折叠穿过 Singular 到 Rear，在 Rear 区只转 Joint2，再反向展开回 Front 的复合路径。

### 17.1 源端 Front-to-Rear

\[
\mathbf q_s(u)=
\begin{bmatrix}
\theta_{1,s}+u\sigma_s \\
\theta_{2,s}-2u\sigma_s \\
\theta_{3,s}+u\sigma_s
\end{bmatrix},
\qquad 0\le u\le1
\]

\(\sigma_s\) 由目标有符号腕点距离
\(-d_{\mathrm{front}}\) 求得。路径保持工具角不变，并要求记录一次 Front/Rear 拓扑跨越。

### 17.2 Rear 区 J2-only rotation

\[
\Delta\alpha =
\operatorname{wrap}_{[-\pi,\pi)}
(\alpha_t-\alpha_s)
\]

\[
\mathbf q_r(v)=
\begin{bmatrix}
\theta_{1,\mathrm{rear}}+v\Delta\alpha \\
\theta_{2,\mathrm{rear}} \\
\theta_{3,\mathrm{rear}}
\end{bmatrix},
\qquad 0\le v\le1
\]

[数学解释] Joint3/Joint4 固定时，整套折叠机构随 Joint2 旋转；腕点半径保持不变，工具方向随工位角改变。

### 17.3 目标端 Rear-to-Front

[代码事实] 目标端先构建 Front-to-Rear 路径，运行时以 `1-progress` 反向采样，因此严格回到目标 Front Action Zero。

**代码位置**

- `TransferArm2FoldedHomeMotion.TryCreate()`：`L94-L266`。
- `TransferArm2FoldedHomeMotion.SampleAtElapsed()`：`L268-L309`。
- `TransferMaskDemoController.ApplyArm2FoldedHomePose()`：`L2511-L2613`。

[代码事实] 三个子段分别拥有 `ArcLengthMotionProfile`，且运行时检查未包角关节步长、FK 残差、Rear 旋转拓扑和允许区域。

[工程推断] 三个独立 Profile 会让每个子段边界速度回到零。它有利于拓扑切换与 J2-only 旋转的可解释停稳，但不等价于整个 HomeTransfer 的非零速度连续。

## 18. 弧长参数化

**一句话定义**  
弧长参数化用“沿路径实际走了多远”推进，而不是直接把时间当作 Bézier 参数 \(t\)。

曲线弧长：

\[
s(t)=\int_0^t \|\mathbf B'(u)\|\,du
\]

代码使用离散查找表近似：

\[
s_i=\sum_{k=1}^{i}
\|\mathbf B(t_k)-\mathbf B(t_{k-1})\|
\]

运行时先得到目标距离 \(s^\*\)，再在累计表中查找相邻区间并插值求 \(t\)。

**代码位置**

- `TransferStationMotionPath.BuildArcLengthTable()` / `SegmentParameterAtDistance()`。
- `ProceduralTransferController.cs:L2500-L2560` 附近。

**常见误解**  
[数学解释] Bézier 参数等步长通常不会产生等距离，因此直接 `localT = elapsed/duration` 会在高曲率处出现可见速度变化。

## 19. Easing 与全局速度坡道

`ArcLengthMotionProfile` 使用半余弦首尾坡道。设坡道时间 \(T_r\)、峰值速度 \(v_p\)，坡道累计距离：

\[
s_r(t)=
v_p
\left[
\frac{t}{2}
-
\frac{T_r}{2\pi}
\sin\left(\frac{\pi t}{T_r}\right)
\right],
\qquad 0\le t\le T_r
\]

速度为：

\[
v_r(t)=
\frac{v_p}{2}
\left[
1-\cos\left(\frac{\pi t}{T_r}\right)
\right]
\]

因此 \(v_r(0)=0\)、\(v_r(T_r)=v_p\)。

[代码事实] 中间路径段界不重置该 Profile，所以不会人为形成 Radial 高速、Transition 低速、Inline 高速的阶段性停顿。

**代码位置**  
`ArcLengthMotionProfile.cs:L73-L133`。

**边界**  
[工程推断] 这保证的是末端弧长速度意图连续；关节速度仍受 IK 雅可比、姿态变化和奇异区影响。

## 20. 状态机与数学规划的分工

- 路径规划回答“TCP 和工具方向沿什么几何走”。
- 时间参数化回答“沿几何在每个时刻走多远”。
- IK 回答“该 TCP/方向对应什么关节角”。
- 连续性与约束回答“这组关节角是否可以接着上一帧执行”。
- 状态机回答“何时取片、缩回、切换工位、放片与完成”。

[工程推断] 把这些层混成一个 `t` 插值函数，通常会让几何、速度、关节连续性和晶圆归属相互干扰；当前代码已在对象边界上做了部分分离。
