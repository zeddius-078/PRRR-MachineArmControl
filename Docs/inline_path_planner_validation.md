# Inline 路径规划器验证报告

## 1. 验证范围

验证对象为实际场景引用的以下文件：

- `PRRR_Arm/Procedural_transfer_Demo/procedural_transfer_demo.tscn`
- `Scripts/Demos/Transfer/Procedural/ProceduralTransferController.cs`

本报告只评价本轮新增的非对心工位连接规划器，以及它与现有状态机、弧长运动、
连续 IK、晶圆取放和 UI 的集成结果。Legacy 分支和对心工位仍作为回归基准。

验证环境：

| 项目 | 结果 |
|---|---|
| Godot | `4.5.stable.mono.official.876b29033` |
| .NET | 项目当前 SDK，`dotnet build` 通过 |
| 控制器 SHA-256 | `6B1B6D9DBCC1D28A201CAA20A9A7E48E795F542D57E7A371BBCEABC0F1F0D423` |
| 场景 SHA-256 | `69A2AB31FC106B61991D17A26B79B991B8B9D907962BC7731D383AB6112E38A` |
| 数值矩阵 | `output/inline_planner/validation_results.csv` |
| 普通截图 | `output/inline_planner/baseline_problem_station.png` |
| 调试截图 | `output/inline_planner/optimized_problem_station_debug.png` |

## 2. 验证命令

```powershell
dotnet build .\PRRR-Arm.csproj --no-restore

& 'D:\Godot_v4.5-stable_mono_win64\Godot_v4.5-stable_mono_win64\Godot_v4.5-stable_mono_win64.exe' `
  --headless --verbose --path . `
  --log-file 'output/inline_planner/validation_run_final.log' `
  'res://Tests/ProceduralInlinePlanner/procedural_inline_planner_validation.tscn'

& 'D:\Godot_v4.5-stable_mono_win64\Godot_v4.5-stable_mono_win64\Godot_v4.5-stable_mono_win64.exe' `
  --headless --verbose --path . `
  --log-file 'output/inline_planner/runtime_validation_final.log' `
  --script 'res://Scripts/Demos/Transfer/Procedural/Diagnostics/procedural_inline_planner_runtime_validation.gd'

& 'D:\Godot_v4.5-stable_mono_win64\Godot_v4.5-stable_mono_win64\Godot_v4.5-stable_mono_win64.exe' `
  --headless --verbose --path . `
  --log-file 'output/inline_planner/smoke_final.log' `
  --script 'res://Scripts/procedural_transfer_headless_smoke.gd'
```

## 3. 问题工位定量对比

问题工位参数：

```text
Side=Right
AxisDistance=500
LateralOffset=-160
InlineStroke=145
HomeRadius=180
EndEffectorSpeed=500 px/s
```

| 指标 | Legacy | Optimized | 变化 |
|---|---:|---:|---:|
| 总路径长度 | 357.44 px | 352.10 px | -1.49% |
| 过渡段长度 | 111.55 px | 66.67 px | -40.23% |
| 过渡端点弦长 | 107.70 px | 66.12 px | -38.61% |
| Inline 直线长度 | 96.00 px | 96.00 px | 不变 |
| 最大曲率 | 0.025413 px^-1 | 0.007217 px^-1 | -71.60% |
| 曲率变化量 | 0.095837 px^-1 | 0.015075 px^-1 | -84.27% |
| 反曲次数 | 1 | 0 | 消除非必要 S 形 |
| 过渡/Inline 未钳制 IK 最小余量 | 未纳入 Legacy 规划 | 49.22 px | 通过 4 px 门槛 |
| 不可达采样数 | 0 | 0 | 不变 |
| 512 等分最大相邻关节变化 | 0.276 deg | 0.223 deg | -19.22% |
| 径向方向最小速度增益 | 326.03 px/rad | 318.68 px/rad | 均为有限正值 |
| 径向 `1:-2:1` 比例误差 | 0 | 0 | 精确保持 |
| 500 px/s 下径向关节峰值估算 | 175.74 deg/s | 179.79 deg/s | 动画速度，不是硬件安全速度 |
| 工具朝向/曲线切向最大偏差 | 39.85 deg | 0.000014 deg | 基本消除 |
| 自交 | 否 | 否 | 通过 |
| 工位方向单调 | 是 | 是 | 通过 |

优化轨迹的径向方向为 `-23.26 deg`，而旧算法为 `-17.74 deg`。新方向来自
“基座到原 Inline 起点”的有限角度搜索，不再固定指向最终工位中心。

## 4. 场景矩阵

表中 `总/过渡` 的单位均为 px；`余量` 是 Optimized 过渡段和 Inline 段通过
未钳制 IK 得到的最小腕点可达余量；`步长` 是 512 等分的最大相邻关节变化。

| 测试场景 | Legacy 结果 | Optimized 结果 | 关键指标 | 是否通过 |
|---|---|---|---|---|
| Right 对心 | 总/过渡 `323.84/0` | `323.84/0` | 行为完全一致 | 是 |
| Top 对心 | `299.35/0` | `299.35/0` | 行为完全一致 | 是 |
| Left 对心 | `299.35/0` | `299.35/0` | 行为完全一致 | 是 |
| Bottom 对心 | `323.84/0` | `323.84/0` | 行为完全一致 | 是 |
| 截图问题工位 Right -160 | `357.44/111.55` | `352.10/66.67` | 反曲 `1->0`，余量 `49.22`，步长 `0.223 deg` | 是 |
| Right +160 | `357.44/111.55` | `352.10/66.67` | 反曲 `1->0`，余量 `49.22`，步长 `0.157 deg` | 是 |
| Top +150 预设 | `335.91/90.01` | `329.85/67.60` | 反曲 `1->0`，余量 `71.38`，步长 `0.181 deg` | 是 |
| Top -150 | `335.91/90.01` | `329.85/67.60` | 反曲 `1->0`，余量 `71.38`，步长 `0.246 deg` | 是 |
| Left -150 预设 | `335.91/90.01` | `329.85/67.60` | 反曲 `1->0`，余量 `71.38`，步长 `0.181 deg` | 是 |
| Left +150 | `335.91/90.01` | `329.85/67.60` | 反曲 `1->0`，余量 `71.38`，步长 `0.246 deg` | 是 |
| Bottom +140 预设 | `349.24/103.35` | `345.26/71.51` | 反曲 `1->0`，余量 `59.88`，步长 `0.234 deg` | 是 |
| Bottom -140 | `349.24/103.35` | `345.26/71.51` | 反曲 `1->0`，余量 `59.88`，步长 `0.170 deg` | 是 |
| 接近最大可达半径 | `388.83/126.57` | `382.60/67.14` | 反曲 `1->0`，余量 `15.59`，步长 `0.226 deg` | 是 |
| 最小 Inline 行程 | `359.30/80.90` | `351.28/48.81` | 允许 1 次必要反曲，余量 `49.22`，步长 `0.449 deg` | 是 |
| 最大 Inline 行程 | `365.86/174.92` | `354.67/71.06` | 反曲 `1->0`，余量 `49.22`，步长 `0.290 deg` | 是 |
| 延长线接近平行 | `320.13/74.24` | 回退后同 Legacy | 明确记录回退原因，无半套新状态 | 是 |
| 交点靠近 Home | `272.36/143.42` | `255.50/42.80` | 反曲 `1->0`，余量 `35.18`，步长 `0.455 deg` | 是 |
| 交点靠近工位 | `391.41/97.11` | `377.38/61.31` | 允许 1 次必要反曲，余量 `11.90`，步长 `0.390 deg` | 是 |

数值测试共输出 `41` 行：上述 18 个场景的 Legacy/Optimized 对比，加上
Legacy -> Optimized -> Legacy 运行时切换，以及两种工具朝向模式的专项对比。
规划器几何、方向性径向雅可比与集成断言为 `41/41` 通过。全部矩阵中的径向
最小方向速度增益不低于 `234.51 px/rad`，最大切向误差不超过 `0.0273 deg`。

最小 Inline 与交点靠近工位的场景没有足够的交点两侧裁剪空间。规划器先穷尽
零反曲 C 形候选，失败后才允许一次平滑反曲，并输出
`[InlinePlanner] one inflection accepted only after C-shaped search failed`。

延长线接近平行时没有稳定交点，日志明确输出：

```text
[InlinePlannerFallback] ... reason=no feasible candidate ...
intersection behind radial home=30, planning lines near parallel=6
```

## 5. 朝向模式对比

| 模式 | 工具/路径切向最大偏差 | 最大相邻关节变化 | 结果 |
|---|---:|---:|---|
| `LegacySmoothStep` | 3.960717 deg | 0.243045 deg | 可运行，但有视觉侧滑 |
| `FollowPathTangent` | 0.000014 deg | 0.222555 deg | 采用 |

切向跟随没有降低腕点余量，也没有扩大关节相邻变化；工位入口处精确回到
`_motionDir`，因此只在 Optimized 模式下默认启用。Legacy 保留原姿态插值。

## 6. 状态机与速度回归

| 项目 | 结果 |
|---|---|
| 手动取片/放片循环 | `20` 次完成 |
| 自动循环 | `3` 次完成 |
| 模式覆盖 | Legacy、Optimized |
| 缩回路径 | 与伸出路径严格互逆 |
| 速度/预设烟测 | `100/500/1200 px/s × 5` 预设，共 `15` 轮 |
| Dwell | 保持现有时序 |
| 晶圆归属 | 取片、携带、放片均通过 |
| 日志异常 | 无 `ERROR`、`JointVelocityWarning`、`BezierPlannerWarning` |

`RunState`、`_Process()`、`ArcLengthMotionProfile`、`RebuildPathLengthCache()`、
`SegmentParameterAtDistance()` 和反向 `SamplePath(1-t)` 均未修改。

对修改前基线逐方法计算 SHA-256 后，`_Process()`、`RebuildPathLengthCache()`、
`SegmentParameterAtDistance()`、`ApplyPose()`、`SolveContinuousIk()` 和
`PathDistanceAtElapsed()` 的方法体哈希全部一致。当前场景删除四个新增规划器属性后，
SHA-256 精确恢复为基线值
`3F53EB03037A6087AA682BADFDAF6210207076BB6F45965194B4DCB83036AAEB`，
证明节点树、NodePath、素材和原 UI 配置没有被本轮规划器修改。

## 7. 可达性与奇异区说明

这里必须区分两种运动：

1. Optimized 的过渡与 Inline 段由未钳制 IK 逐点验证。问题工位最小余量为
   `49.22 px`，接近最大可达半径场景仍有 `15.59 px`，不存在先投影再伪装成功。
2. 既有径向段采用显式 `J2+s, J3-2s, J4+s` 联动，不调用运行时 IK。由于两条主臂
   等长且取片点工具偏移约为 `262 px`，当取片点半径从 `180 px` 向外伸出时，
   通用二连杆腕点必然经过内边界。问题工位的全路径通用 2R 余量仅 `0.121 px`。

对第二点还需要区分“完整二维雅可比降秩”和“指定径向方向不可运动”。设两段主臂
等长为 `L`，解析径向参数为：

```text
q2(s) = q2(0) + s
q3(s) = q3(0) - 2s
q4(s) = q4(0) + s
```

工具总角 `q2+q3+q4` 保持不变，腕点可以写成：

```text
w(s) = 2L cos(s - q3(0)/2) u(q2(0) + q3(0)/2)
```

因此它始终沿固定径向直线运动，并且：

```text
dw/ds = -2L sin(s - q3(0)/2) u(q2(0) + q3(0)/2)
```

在腕点经过基座、`w(s)=0` 时，恰有 `|dw/ds|=2L=336 px/rad`，并不等于零。
所以该点对任意二维运动是降秩点，但对当前严格限定的径向耦合方向仍有有限速度增益。
外部验证测得问题工位最小增益为 `318.68 px/rad`、切向误差 `0.0086 deg`，
`J2:J3:J4=1:-2:1` 比例误差为零。

有限增益不等于满足真实伺服限速。按当前最小增益估算，`500 px/s` 时最大关节速度
约为 `179.79 deg/s`，`1200 px/s` 时约为 `431.50 deg/s`。如果真实设备要求
`90 deg/s`，对应径向末端速度应不高于约 `250 px/s`：

```text
v_max = omega_limit * min(|dw/ds|) / max(|1|, |-2|, |1|)
```

曾验证过一个局部姿态绕避方案：保持径向几何直线，在中段加入两端为零的片叉姿态
偏置并用连续 IK 绕过内边界。它将余量提高到 `31.45 px`，但需要约 `7.5 deg`
姿态偏置，64 等分最大关节步长达到 `5.91 deg`，累计关节转动约 `601 deg`。
这会重新引入用户明确禁止的关节过量旋转，因此该实验已完整回退，未进入当前源码。

结论：本轮证明了新过渡/Inline 规划器真实可达且连续，也证明解析径向联动在指定
运动方向上没有速度增益退化；但它仍经过完整二维雅可比降秩点，并且高档动画速度
会超过假设的 `90 deg/s` 伺服限制。若要同时保持深度回收、纯径向直线、同一折叠侧
和真实硬件限速，需要设备允许穿越条件、关节限位和伺服参数；单靠当前二维演示模型
不能作硬件安全结论。

### 7.1 消除完整二维降秩点的可选条件

当前工具偏移为 `193 + 69 = 262 px`。片叉沿径向且朝向径向时，腕点半径为
`|r - 262|`。当前径向段从 `r=180 px` 伸到 `r>262 px`，依据介值定理必然存在
`r=262 px` 使腕点半径为零。只优化贝塞尔控制点无法改变这个事实。

| 方案 | 数学条件 | 当前影响 |
|---|---|---|
| 允许定向穿越 | 本 Demo 已采用：解析 `1:-2:1` 的方向速度增益有限 | 保持当前最短、最平稳动画 |
| 增大回收半径 | `HomeRadius >= ToolOffset + margin` | 4 px 余量需至少 `266 px`，不再深度回收 |
| 提前结束径向段 | `RadialEndRadius <= ToolOffset - margin` | 4 px 余量需不超过 `258 px`，过渡显著变长 |
| 缩短工具偏移 | `ToolOffset <= HomeRadius - margin` | 4 px 余量需不超过 `176 px`，需调整片叉素材和取片点 |
| 姿态绕避 | 工具角产生足够横向腕点偏移 | 实测同折叠侧需要约 `7.5 deg`，关节累计转动约 `601 deg` |

因此，在没有真实机械允许穿越条件前，“当前深度回收 + 当前工具长度 + 纯径向直线 +
同一折叠侧 + 不经过完整二维降秩点”是一组互相冲突的约束，而不是继续增加路径采样
或调整贝塞尔权重可以解决的问题。

### 7.2 最终决策：动画演示优先

2026-07-25 经用户确认，本 Demo 采用“允许定向穿越”方案。验收对象是既定解析径向
联动方向，而不是完整二维末端速度空间：

- 径向段继续使用 `J2:J3:J4 = 1:-2:1`，不在该段切换为通用 IK。
- 方向速度增益必须为有限正值，片叉径向切向误差与关节比例误差必须通过数值矩阵。
- Extend / Retract 必须严格复用同一路径，关节与片叉不得闪现、换支或在段界停顿。
- `100-1200 px/s` 是动画坐标速度，不是已按真实机构标定的硬件指令速度。

因此，完整 2R 雅可比降秩和假设的 `90 deg/s` 伺服上限不作为本动画 Demo 的阻断条件。
这项决策只说明当前定向轨迹可连续演示，不构成真实设备奇异穿越、关节限速或安全认证。

## 8. Legacy 回退

### 8.1 运行时快速回退

在场景根节点 `ProceduralTransferDemo` 上设置：

```text
InlinePlanner = Legacy
DebugDrawInlinePlanner = false
```

对应 `.tscn` 枚举值为：

```text
InlinePlanner = 0
```

Legacy 会完整执行修改前的非对心路径构造，不使用角度搜索、交点裁剪和切向跟随。

### 8.2 自动回退

保持：

```text
FallbackToLegacyOnPlannerFailure = true
```

Optimized 找不到可行候选时会清空候选派生状态，输出
`[InlinePlannerFallback]` 及拒绝统计，然后完整调用 `BuildLegacyOffsetPath()`。

### 8.3 版本基线

当前实现已被接受为工程主线基线，历史过程补丁不再保留。日常算法对照仍可使用
`InlinePlanner = Legacy`，它不会触碰任何用户文件；基线正式提交后，源码级回退
统一通过 Git 提交完成，避免继续维护与当前目录结构脱节的独立补丁。

## 9. 结论

- 根因是旧径向边界方向、交点和 A/B 裁剪在贝塞尔优化前已经固定，不是采样数不足。
- 新规划器把问题工位过渡段缩短 `40.23%`，最大曲率降低 `71.60%`，消除非必要反曲。
- Inline 安全直线保持 `96 px`，工具朝向在入口处与工位轴线对齐。
- Legacy、对心路径、状态机、弧长速度、晶圆逻辑、UI 和场景节点树均保持可回退。
- 过渡/Inline 的未钳制可达性已证明；解析径向联动按用户确认采用动画优先的定向穿越，
  其方向连续性已证明，真实硬件奇异与伺服安全不在本 Demo 验收范围内。
