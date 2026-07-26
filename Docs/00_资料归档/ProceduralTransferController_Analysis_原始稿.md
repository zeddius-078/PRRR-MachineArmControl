# ProceduralTransferController 脚本分析

> 归档提示：本文为历史分析稿，保留原有内容。当前实现与风险判断请阅读 [归档说明](README.md) 和 [核心 Demo 算法](../02_核心Demo算法/README.md)。

本文档分析 `Scripts/SimpleControl/ProceduralTransferController.cs` 的整体设计。该脚本服务于 `PRRR_Arm/procedural_transfer_demo.tscn`，核心目标是用 Godot + C# 程序化演示 PRRR 型晶圆机械手在对心和非对心工位上的取放片过程。

## 1. 脚本职责

`ProceduralTransferController` 是一个挂在演示场景根节点上的 `Node2D` 控制器，承担以下职责：

1. 读取机械臂节点、晶圆节点、工位贴图节点和 UI 控件。
2. 用 UI 参数或鼠标点击确定工位位置。
3. 将工位参数转换为末端取片点轨迹。
4. 对非对心工位生成“径向伸出 -> 过渡对齐 -> 直排伸出”的分段路径。
5. 对对心工位生成简化的单段径向伸缩路径。
6. 每帧采样路径，并通过平面二连杆 + 末端姿态补偿的逆运动学求出三个旋转关节角。
7. 用状态机控制伸出、取放片停留、反向缩回和自动循环。
8. 同步 Wafer、StationVisual、轨迹绘制和 UI 文本。

这个脚本不是纯物理仿真，而是一个可交互的程序化动画控制器。它更关注演示效果、路径连续性和工位几何约束。

## 2. 场景节点依赖

脚本通过 `[Export]` 字段绑定场景节点。

关键机器人节点：

| 字段 | 含义 |
| --- | --- |
| `BaseOrigin` | 基座中心，路径构建时的坐标原点 |
| `Joint2` | 第一旋转关节，作为 IK 求解的基座点 |
| `Joint3` | 第二旋转关节 |
| `Joint4` | 第三旋转关节，用于补偿片叉朝向 |
| `EndEffector` | 片叉根节点 |
| `Wafer` | 演示中的晶圆贴图 |
| `StationVisual` | FOUP/工位视觉贴图 |

UI 节点：

| 字段 | 控制内容 |
| --- | --- |
| `StationSideSlider` | 工位所在侧：右、上、左、下 |
| `AxisDistanceSlider` | 工位沿主轴方向距离 |
| `LateralOffsetSlider` | 工位相对主轴的侧向偏移 |
| `InlineStrokeSlider` | 直排进入工位的伸出行程 |
| `RetractRadiusSlider` | 机械臂缩回位置的半径 |
| `RunButton` | 取片/放片动作 |
| `CenterLineButton` | 将工位置为对心 |
| `PresetButton` | 切换预设工位 |
| `AutoLoopButton` | 自动循环取放片 |

## 3. 坐标与工位参数模型

脚本使用 Godot 2D 全局坐标，且以 `BaseOrigin.GlobalPosition` 作为机械臂基座中心。

工位通过三个主要参数描述：

| 参数 | 含义 |
| --- | --- |
| `_stationSide` | 工位分布在哪个主方向侧 |
| `_axisDistance` | 沿工位主方向距离基座多远 |
| `_lateralOffset` | 垂直于工位主方向的偏移 |

脚本通过两个方向向量组织工位坐标：

```text
_motionDir   = 工位取放片进出方向
_sideTangent = 工位排布偏移方向
```

例如右侧工位：

```text
_motionDir   = +X
_sideTangent = +Y
targetOffset = +X * axisDistance + +Y * lateralOffset
```

上侧工位：

```text
_motionDir   = -Y
_sideTangent = +X
targetOffset = -Y * axisDistance + +X * lateralOffset
```

最终工位取片点：

```text
_targetGlobal = BaseOrigin.GlobalPosition + _targetOffset
```

直排段起点：

```text
_inlineStartGlobal = _targetGlobal - _motionDir * _inlineStroke
```

这套模型把“工位位置”和“工位进出方向”分开表示，适合模拟实际晶圆设备中沿 X/Y 轴两侧排布的直排工位。

## 4. 路径规划

路径由 `BuildPath()` 生成，结果保存在 `_segments` 中。每个 `PathSegment` 包含：

| 字段 | 含义 |
| --- | --- |
| `A` / `B` | 末端取片点的起点和终点，全局坐标 |
| `AngleA` / `AngleB` | 片叉在该段起止时的朝向 |
| `Duration` | 该段持续时间 |
| `Kind` | 路径段类型 |

### 4.1 对心工位

当 `_lateralOffset` 的绝对值小于 `CenterLineTolerance` 时，认为工位对心。此时工位取放片方向延长线经过基座中心，机械臂不需要额外过渡：

```text
home -> target
```

脚本生成一个 `Centered` 段：

```csharp
_segments.Add(new PathSegment(home, _targetGlobal, inlineAngle, inlineAngle, CenteredDuration, SegmentKind.Centered));
```

对心段的片叉朝向始终等于工位进出方向。

### 4.2 非对心工位

非对心工位需要三段运动：

```text
home -> radialEnd -> inlineStart -> target
```

三段含义：

| 段 | 含义 |
| --- | --- |
| `Radial` | 先沿基座指向目标点的径向方向伸出 |
| `Transition` | 从径向方向逐渐对齐到工位直排方向 |
| `Inline` | 沿工位进出方向直线伸入，最终到达晶圆 |

径向方向：

```csharp
Vector2 radialDir = SafeNormalize(_targetOffset, _motionDir);
```

回收点：

```csharp
Vector2 home = basePos + radialDir * HomeRadius;
```

径向段终点半径当前按直排起点在径向方向上的投影收敛，让过渡段保持较短：

```csharp
Vector2 inlineStartOffset = _inlineStartGlobal - basePos;
float inlineStartProjection = inlineStartOffset.Dot(radialDir);
float targetRadialRadius = Mathf.Clamp(inlineStartProjection, HomeRadius + 35f, radialUpper);
```

这里的约束目标是：径向段不能伸得过长，否则会挤压过渡段；也不能太短，否则径向段表现不明显。

径向段还有一个重要实现细节：它不是每帧用末端点重新做 IK，而是在 `BuildPath()` 中先计算 Home 关节角和 RadialEnd 关节角，然后把这两组三关节角保存到 `PathSegment` 中。播放径向段时，`SamplePath()` 直接插值 `J2/J3/J4`，因此径向伸出和原路返回会使用同一条关节空间轨迹，不会在中间帧切换到另一组肘上/肘下解。

### 4.3 路径采样

`SamplePath(float normalizedT)` 接收 `0..1` 的归一化进度，先映射到总时间 `_totalDuration`，再落入具体路径段。

段内插值使用 `Ease()`：

```csharp
t = t * t * (3f - 2f * t);
```

这是 smoothstep 曲线，段首段尾速度为 0。它让演示动画更柔和，但也意味着每段之间会有短暂速度变化。如果未来要做更真实的速度连续轨迹，可以考虑统一做 S 曲线或梯形速度规划。

## 5. 状态机控制

状态机由 `RunState` 表示：

```text
Idle -> Extend -> Dwell -> Retract -> Idle
```

### 5.1 Idle

`Idle` 是唯一允许 UI 改写工位参数的状态。原因是路径参数改变后，IK目标和状态时间都会变化，如果在运动中直接改写，容易造成瞬时跳变。

自动循环也只在 `Idle` 中触发：

```csharp
if (AutoLoopButton != null && AutoLoopButton.ButtonPressed)
{
    _autoLoopDelay -= dt;
    if (_autoLoopDelay <= 0f)
        StartCycle();
}
```

### 5.2 Extend

`Extend` 是正向伸出阶段：

```csharp
float t = Mathf.Clamp(_stateTime / _totalDuration, 0f, 1f);
ApplyPose(SamplePath(t));
```

当 `t >= 1` 时进入 `Dwell`。同时切换晶圆归属：

```csharp
_carryingWafer = !_placing;
```

若本轮是取片，则晶圆从工位变成跟随片叉；若本轮是放片，则晶圆从片叉变成留在工位。

### 5.3 Dwell

停留阶段锁定在路径终点：

```csharp
ApplyPose(SamplePath(1f));
```

它模拟机械手到位后的取放片停顿，并避免浮点时间继续增长导致姿态轻微偏移。

### 5.4 Retract

缩回阶段不是重新生成路径，而是反向采样同一条路径：

```csharp
ApplyPose(SamplePath(1f - t));
```

这保证缩回过程是伸出过程的完整逆过程，也是当前演示稳定性的关键。

### 5.5 StartCycle 的防跳变设计

开始动作前会执行：

```csharp
BuildPath();
ApplyHomePose();
RefreshWafer();
```

这样做的原因是：UI参数可能刚被修改，或者上一轮动画结束后关节角缓存仍有历史状态。先重建路径并显式应用 Home 位，可以保证动画第一帧和路径起点一致。

## 6. 运动学求解

脚本中的运动学是平面 PRRR 简化模型：

```text
Joint2 -- Link1 -- Joint3 -- Link2 -- Joint4 -- ToolOffset -- PickupPoint
```

其中：

| 量 | 含义 |
| --- | --- |
| `theta1` | Joint2 旋转角 |
| `theta2` | Joint3 相对 Joint2 的旋转角 |
| `theta3` | Joint4 相对 Joint3 的旋转角，用于补齐片叉朝向 |
| `ToolLocalOffset()` | Joint4 到取片点的局部向量 |
| `targetGlobal` | 取片点目标，不是 Joint4 目标 |
| `toolDir` | 片叉目标朝向 |

### 6.1 取片点与腕点

IK 的输入是晶圆中心/承片点目标：

```csharp
SolveIk(pose.Position, dir, resetIkBranch, out _j2, out _j3, out _j4);
```

但二连杆 IK 实际要求的是腕点，也就是 Joint4 的目标位置。因此脚本先反推腕点：

```csharp
Vector2 wrist = targetGlobal - Rotate(ToolLocalOffset(), toolAngle);
```

`ToolLocalOffset()` 不是简单的片叉长度，而是：

```csharp
EndEffector.Position + PickupLocalOffset
```

当前 `PickupLocalOffset = (69, 0)`。Arm1/Arm2/Arm3 贴图高度统一后，Arm3 和 EndEffector 都重新对齐到关节局部 X 轴，因此不再需要旧版本的 Y 向装配补偿；X=69 用于让晶圆中心落在当前片叉开口槽的视觉中心附近。这一点对 Offset=0 的纯径向运动很关键，否则工具向量不在局部 X 轴上时，1:-2:1 的关节变化关系会被侧向工具偏移破坏。

这表示从 `Joint4` 到 `EndEffector` 根节点，再到片叉承片点的完整局部偏移。这样可以让 Wafer、片叉视觉和 IK 目标保持一致，避免出现“片叉叉过晶圆”或阶段切换跳变。

### 6.2 二连杆 IK

腕点相对 Joint2 的向量：

```csharp
Vector2 toWrist = wrist - basePos;
float dist = toWrist.Length();
```

先将距离限制在二连杆可达环内：

```text
minReach = |Link1Length - Link2Length| + 0.5
maxReach = Link1Length + Link2Length - 0.5
```

然后用余弦定理求第二关节弯折角：

```csharp
cosBend = (dist^2 - L1^2 - L2^2) / (2 * L1 * L2)
bendAbs = acos(cosBend)
```

二连杆平面 IK 存在两个候选解：

```text
bend = +bendAbs
bend = -bendAbs
```

可以理解为肘上和肘下两种折叠方向。

### 6.3 候选解计算

`ComputeIkCandidate()` 使用标准二连杆公式：

```csharp
alpha = toWrist.Angle();
beta = atan2(L2 * sin(bend), L1 + L2 * cos(bend));

theta1 = alpha - beta;
theta2 = bend;
theta3 = toolAngle - theta1 - theta2;
```

其中 `theta3` 的作用是补齐片叉方向：

```text
theta1 + theta2 + theta3 = toolAngle
```

这保证末端取片点沿路径移动时，片叉朝向也跟随路径段设定。

### 6.4 IK 解的连续性

为了避免动画中突然切换到另一个 IK 分支，脚本保存上一帧的关节角：

```csharp
_j2, _j3, _j4
```

运动中的 IK 不只评估主值域的肘上/肘下两个分支，而是调用 `SolveContinuousIk()` 枚举多圈等价解：

```csharp
bend = +/-bendAbs + turn * 2PI
```

这样做是为了解决径向关节空间段和后续 IK 段之间的分支衔接问题。例如 `Joint3 = -204°` 与 `Joint3 = +156°` 在几何上等价，但如果直接回到主值域，Arm1/Arm2 的折叠方向会在阶段边界突然翻面。

每个候选解都会通过 `UnwrapNear()` 展开到上一帧附近：

```csharp
theta1 = UnwrapNear(_j2, theta1);
theta2 = UnwrapNear(_j3, theta2);
theta3 = UnwrapNear(_j4, toolAngle - theta1 - theta2);
```

然后使用展开后的原始关节角差评分：

```csharp
score = |theta1 - _j2| + |theta2 - _j3| + |theta3 - _j4|
```

这让过渡段、直排段和反向缩回段都优先沿用上一帧所在的关节分支。`_preferredBendSign` 仍然作为极轻微的平局项保留，但不会压过关节连续性。

### 6.5 折叠方向偏好

脚本维护 `_preferredBendSign`。它由 `UpdateBendPreference()` 计算：

```csharp
float sideOfApproach = Cross(_motionDir, SafeNormalize(_targetOffset, _motionDir));
```

这个叉积表示“基座到目标方向”相对于“工位进出方向”位于哪一侧。根据这个符号选择机械臂更自然的折叠侧。

因此 IK 会保持自然折叠方向，减少极限工位或过渡段中的突然翻折。

### 6.6 Home 位初始化

`ApplyHomePose()` 调用：

```csharp
ApplyPose(SamplePath(0f), true);
```

`resetIkBranch = true` 时，IK 不再按历史角度评分，而是直接使用 `_preferredBendSign`：

```csharp
ComputeIkCandidate(bendAbs * _preferredBendSign, ...);
```

这个设计用于解决阶段起点/终点的跳变问题。每次进入一轮新动作，先把机械臂明确放到当前路径的 Home 姿态，后续帧再进行连续性评分。

## 7. UI 参数约束

`ClampStationParameters()` 是所有 UI 输入的统一约束入口。

主要约束：

1. `HomeRadius` 被限制在 `130..MaxRetractRadius()`。
2. `_axisDistance` 被限制在最大取片点可达范围内。
3. `_lateralOffset` 按当前轴向距离和可达圆截面反推最大偏移。
4. `_inlineStroke` 不允许超过目标距离和 Home 位之间的有效余量。

其中 `MaxEndReach()` 针对取片点计算：

```csharp
Link1Length + Link2Length + ToolLocalOffset().Length()
```

`MaxRetractRadius()` 则避免回收半径太大导致腕点靠近基座奇异位：

```csharp
Mathf.Max(150f, Mathf.Min(220f, ToolLocalOffset().Length() - 34f))
```

## 8. 晶圆与工位视觉同步

### 8.1 Wafer

晶圆位置由 `_carryingWafer` 决定：

```csharp
Wafer.GlobalPosition = _carryingWafer ? PickupGlobalPosition() : _targetGlobal;
```

当未取片时，晶圆固定在工位目标点；当已经取片时，晶圆跟随片叉承片点。

`PickupGlobalPosition()` 用当前片叉全局旋转计算承片点：

```csharp
EndEffector.GlobalPosition + Rotate(PickupLocalOffset, EndEffector.GlobalRotation)
```

### 8.2 StationVisual

`UpdateStationVisual()` 将工位贴图放在目标点外侧：

```csharp
StationVisual.GlobalPosition = _targetGlobal + _motionDir * Mathf.Max(0f, halfDepth - StationMouthInset);
```

贴图旋转：

```csharp
StationVisual.GlobalRotation = _motionDir.Angle() + DegToRad(StationVisualRotationOffsetDeg);
```

当前 `StationVisualRotationOffsetDeg = 90`，用于修正贴图本身的朝向，使工位口与直排运动方向一致。

## 9. 绘制调试信息

`_Draw()` 负责绘制：

1. 基座坐标轴。
2. 最大取片点可达圆。
3. 工位排布参考线。
4. 直排段。
5. 最终取片目标点。
6. 分段路径轨迹。
7. 径向段终点和直排起点标记。

绘制的是“末端取片点目标轨迹”，不是每个关节的真实轨迹。因此它主要用于验证取片点是否按期望走径向、过渡、直排路径。

## 10. 数据流总结

整体数据流如下：

```text
UI/鼠标输入
  -> 工位参数 _stationSide/_axisDistance/_lateralOffset/_inlineStroke/HomeRadius
  -> ClampStationParameters()
  -> BuildPath()
  -> _segments
  -> SamplePath(t)
  -> PoseSample(position, angle)
  -> SolveIk()
  -> Joint2/Joint3/Joint4.Rotation
  -> RefreshWafer()/UpdateStationVisual()/QueueRedraw()
```

状态机时间流：

```text
StartCycle()
  -> Extend: SamplePath(t)
  -> Dwell: SamplePath(1)
  -> Retract: SamplePath(1 - t)
  -> Idle
```

## 11. 当前设计优点

1. 末端轨迹和关节求解解耦，方便继续调整路径段。
2. 对心和非对心工位统一进入 `_segments` 采样流程。
3. 缩回复用同一条路径反采样，保证取放片往返一致。
4. IK 锁定同一折叠方向，并将角度展开到上一帧附近，减少换解和回绕跳变。
5. UI 输入集中约束，避免不可达目标直接进入运动学求解。
6. Wafer 绑定到承片点而不是片叉根部，视觉与运动学目标更一致。

## 12. 当前限制与后续可扩展方向

1. 速度规划仍是分段 smoothstep，段与段之间没有严格的速度/加速度连续约束。
2. IK 是演示用几何解，没有考虑真实电机限位、碰撞检测或加速度约束。
3. `_preferredBendSign` 是启发式规则，适合当前四侧工位模型，但如果未来加入任意角度工位，需要更完整的姿态规划策略。
4. `StationVisual` 的位置仍依赖贴图尺寸和 `StationMouthInset`，如果替换贴图，需要重新检查视觉入口对齐。
5. 当前没有单独绘制 Joint2/Joint3/Joint4 的角度曲线。如果后续要分析“各关节变化是否均匀”，可以增加角度历史曲线或实时数值面板。

## 13. 维护建议

修改运动效果时优先看这几个函数：

| 目标 | 主要函数 |
| --- | --- |
| 改工位参数范围 | `ConfigureSliders()`、`ClampStationParameters()` |
| 改路径几何 | `BuildPath()` |
| 改时间节奏 | `RadialDuration`、`TransitionDuration`、`InlineDuration`、`SamplePath()` |
| 改IK连续性 | `UpdateBendPreference()`、`SolveIk()`、`UnwrapNear()` |
| 改片叉与Wafer对齐 | `PickupLocalOffset`、`ToolLocalOffset()`、`PickupGlobalPosition()` |
| 改状态流程 | `_Process()`、`StartCycle()` |

## 14. 关节速度报警

脚本中新增了运行时关节速度监视器：

| 参数 | 含义 |
| --- | --- |
| `JointVelocityWarningsEnabled` | 是否启用关节速度报警 |
| `JointVelocityLimitDegPerSecond` | 单关节角速度阈值，默认 `60 deg/s` |

监视器只在 `Extend`、`Dwell`、`Retract` 状态中运行。每帧 `ApplyPose()` 写入 `Joint2/Joint3/Joint4.Rotation` 后，`CheckJointVelocity()` 会比较当前帧和上一帧的展开关节角差。如果任一关节超过阈值，会通过 `GD.PushWarning()` 输出一条 `[JointVelocityWarning]`。

这里故意使用展开后的原始角度差，而不是最短角差。这样 `-204° -> +156°` 这类几何等价但视觉分支突变的换解不会被监视器隐藏。

报警信息包含：

1. 当前状态：`state`。
2. 当前路径段：`segment`。
3. 当前路径进度：`pathT`。
4. 当前帧时间步长：`dt`。
5. 三个关节角速度：`speeds(deg/s)`。
6. 三个关节当前角度：`angles(deg)`。
7. 当前折叠方向符号：`foldSign`。
8. 当前采样是否来自关节空间路径：`poseHasJoint`。
9. 当前取片点、目标点、直排起点和径向终点。

这个报警不会改变运动逻辑，只用于定位关节角不连续、IK换解或阶段衔接异常。

如果后续继续优化真实晶圆机械手行为，建议先保持当前“末端取片点轨迹 -> IK -> 视觉同步”的数据流不变，在局部替换路径规划或IK评分策略。这样更容易判断每次修改影响的是路径、运动学还是视觉表现。
