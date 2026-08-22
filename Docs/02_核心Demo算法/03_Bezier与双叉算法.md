# Bezier 过渡与双叉搬运

> 当前适用性（2026-08-22）：本文保留 Bezier 与双叉探索的数学和风险记录。两者不是第一阶段 Qt/VTK 主线，只有经产品范围确认的独有能力才进入后续 C++ Core。

## 1. 三次 Bezier 推导

`BezierTransitionController` 用三次 Bezier 连接径向段终点 `P0` 与直排段起点 `P3`：

```text
B(t)=(1-t)³P0+3(1-t)²tP1+3(1-t)t²P2+t³P3

B'(t)=3(1-t)²(P1-P0)
      +6(1-t)t(P2-P1)
      +3t²(P3-P2)

B''(t)=6(1-t)(P2-2P1+P0)+6t(P3-2P2+P1)
```

控制点：

```text
P1=P0+h0 T0
P2=P3-h1 T1
```

因此 `B'(0)=3h0T0`、`B'(1)=3h1T1`，曲线在几何上与两侧路径切向一致（G1；若导数大小也匹配才是参数 C1）。

`BuildStableBezierControls()` 逐步缩短 handle，并采样：

```text
sign(cross(B'(t),B''(t)))
```

以排除曲率符号中途翻转的控制点组合。

## 2. Bezier 当前源码写法

```csharp
BuildStableBezierControls(radialEnd, inlineStart,
    bezierStartTangent, motionDir,
    out Vector2 controlA, out Vector2 controlB);

segments.Add(new PathSegment(radialEnd, controlA, controlB,
    inlineStart, homeToolAngle, inlineAngle,
    ScaledTransitionDuration(TransitionDuration), Transition));
```

位置采样是 `B(e(t))`。Bezier 段的工具角不是普通端点角插值，而是优先取 `arg(B'(t))` 并用 `UnwrapNear()` 保持角度连续；只有导数退化时才回退到 `LerpAngle`：

```csharp
Vector2 tangent = CubicBezierDerivative(..., t);
float tangentAngle = tangent.Angle();
return UnwrapNear(Mathf.LerpAngle(segment.AngleA, segment.AngleB, t),
                  tangentAngle);
```

每个段都单独应用 smoothstep，故几何切线连续不等于时间速度连续：段连接处 `e'(0)=e'(1)=0`，机械臂会在边界降速到零。当前 Bezier 的主要收益是消除折线路径形状并让工具方向跟随曲线切线，不是建立全程连续速度/加速度规划。

源码包含 `ValidatePlannedPath()`，但 `BuildPath()` 中调用被注释；`_Process()` 中三处 `CheckJointVelocity()` 也均被注释：

```csharp
StretchSegmentDurationsForJointSpeed();
// ValidatePlannedPath();

ApplyPose(pose);
// CheckJointVelocity(dt, pose, pathT);
```

因此 `PlannerDiagnosticsEnabled=true` 和 `JointVelocityWarningsEnabled=true` 目前都不能保证对应运行时诊断实际执行。

## 3. 双叉几何

设叉间距为 `pitch`，活动叉局部偏置：

```text
r_A = r_0 + (0,-pitch/2)
r_B = r_0 + (0,+pitch/2)
w_f = p_target - R(φ) r_f
```

双叉路线：

```text
PickExtend(B)
→ PickRetractToSwitch(B)
→ ForkSwitch(B→A)
→ PlaceExtend(A)
→ PlaceRetract(A)
```

该场景模拟的是两片 Wafer 的 swap：初始一片在 Station、一片在 ForkA，ForkB 为空；取片后 Station Wafer 归 ForkB，换叉后 ForkA Wafer 放到 Station。`ForkOffset` 连续插值，但 `ActiveFork` 在换叉段中点离散从 B 切到 A。

`BuildRoute()` 先增加切换净空，再枚举正负 yaw；找到通过 `ValidateAllLegs()` 的候选即采用。若所有候选失败，当前实现保留最后一条路线、设置 `_avoidanceViolation=true` 并告警。

## 4. 双叉净空检查

每段离散 32 步，对非活动叉计算 heel、pickup、tip 三点，并判断是否落入工位口矩形：

```csharp
return IsInStationMouth(pickup)
    || IsInStationMouth(tip)
    || IsInStationMouth(heel);
```

这能发现大量明显侵入，但不是叉体与矩形的完整相交测试：线段可能穿过矩形而三个点都在外部；叉宽、Wafer 半径和两采样时刻之间的连续扫掠也未建模。更重要的是碰撞点由 `sample.Target` 反推；若 IK 发生安全投影，校验几何仍可能是请求轨迹而非实际 FK 轨迹。

`StretchLegDurationsForJointSpeed()` 对每段正反向各采样 128 点，估算峰值关节位移率，再乘经验系数 `1.5` 延长时长。它是保守启发式，不是基于加速度/jerk 的严格时间最优轨迹。

## 5. 应补验证

- Bezier：端点、切向、曲率符号、实际 FK 轨迹、IK 残差和全程速度/加速度。
- 双叉：叉体胶囊/多边形与工位口连续相交、Wafer 占用、有效目标残差、失败路线执行阻断。
- 参数域：在 UI 全域做属性测试/扫描，并保存失败参数为回归样例。

## 6. 审查后可疑点

### P0

1. 双叉规划已知净空失败后仍允许 `StartSwapCycle()` 进入 `Moving`；告警没有形成安全门。
2. 三点×32 步的碰撞近似无法证明叉体、Wafer 或机械臂不碰撞。

### P1

1. Bezier 的 `ValidatePlannedPath()` 及三处 `CheckJointVelocity()` 调用被注释，规划/运行时诊断都未闭环。
2. Bezier 只保证几何切向，分段 smoothstep 仍在连接处停速；不满足产品级速度/加速度连续性。
3. 工具角沿 `B'(t)`，需要验证曲率较大处的角速度峰值；当前运行时速度检查恰好被禁用。
4. 双叉参数扫描只有 4×3×3×3=108 个离散组合，不是连续参数域证明。

### P2

1. `BuildStableBezierControls()` 的回退控制点即使曲率仍不稳定也会返回，没有显式失败结果。
2. 速度时长估算使用经验倍率；相同 interface 下应返回验证报告，而不是只改写 Duration。
3. 曲率稳定性通过有限采样判断，不是解析证明；窄小的反曲区间可能被漏采。
