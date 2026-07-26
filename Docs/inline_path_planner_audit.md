# Inline 路径规划器审计报告

## 1. 审计范围与真实运行文件

本次审计以场景实际引用为准：

- 场景：`PRRR_Arm/Procedural_transfer_Demo/procedural_transfer_demo.tscn`
- 控制器：`Scripts/Demos/Transfer/Procedural/ProceduralTransferController.cs`

场景的脚本资源明确指向上述 `Scripts/Demos/...` 路径。仓库 HEAD 中旧路径
`PRRR_Arm/Procedural_transfer_Demo/ProceduralTransferController.cs`
已处于删除状态，不是当前运行源文件。旧路径与当前路径的主要差异是：当前版本已经
包含五次贝塞尔 G2 过渡、全局弧长速度模型、连续多圈 IK 和新的目录组织。因此本轮只
修改当前实际运行脚本，不恢复或编辑旧副本。

## 2. 修改前基线

基线生成时间：2026-07-25。

| 项目 | 基线证据 |
|---|---|
| 控制器 SHA-256 | `3851C68F16580EE349629D3FCDEED26B7C3C8F244D865551F3D7F0DF67714D0C` |
| 场景 SHA-256 | `3F53EB03037A6087AA682BADFDAF6210207076BB6F45965194B4DCB83036AAEB` |
| 基线管理 | 当前实现作为工程主线基线；历史过程补丁已删除，后续由 Git 提交管理 |
| 编译 | `dotnet build PRRR-Arm.csproj`：0 警告、0 错误 |
| 运行烟测 | 100/500/1200 px/s × 5 个预设，共 15 轮完成 |
| 问题截图 | `output/inline_planner/baseline_problem_station_legacy.png` |
| 数值记录 | `output/inline_planner/validation_results.csv` 中 `problem_right_negative,Legacy` 行 |

问题工位参数为：

```text
Side=Right
AxisDistance=500
LateralOffset=-160
InlineStroke=145
HomeRadius=180
EndEffectorSpeed=500 px/s
```

基线关键指标：

| 指标 | Legacy 基线 |
|---|---:|
| 总路径长度 | 357.44 px |
| 过渡段长度 | 111.55 px |
| 过渡弦长 | 107.70 px |
| Inline 直线长度 | 96.00 px |
| 最大曲率 | 0.025413 px^-1 |
| 曲率变化量 | 0.095837 px^-1 |
| 曲率反号次数 | 1 |
| 最小真实腕点可达余量 | 0.15 px |
| 不可达采样点 | 0 |
| 最大相邻关节变化量（512 等分） | 0.276 deg |
| 旧径向角 | -17.74 deg |
| 基座指向 Inline 起点角 | -21.61 deg |

截图和解析曲率均显示一次真实 S 形反曲。它不是绘制采样不足造成的视觉锯齿。

## 3. 调用链审计

```text
UI / Preset
  -> ClampStationParameters()
  -> BuildPath()
  -> BuildG2BezierControls()
  -> RebuildPathLengthCache()
  -> SamplePath()
  -> SampleSegment()
  -> ApplyPose()
  -> SolveIk() / SolveContinuousIk()
```

| 模块/函数 | 当前职责 | 发现的问题 | 是否修改 | 修改理由 |
|---|---|---|---|---|
| UI / Preset | 写入工位侧向、距离、偏移、Inline 行程 | 无路径算法缺陷 | 否 | 保持 UI 语义与交互 |
| `ClampStationParameters()` | 对 UI 参数做工作空间粗约束 | 只约束最终目标，不能证明整条候选路径可达 | 仅增加规划参数钳制 | 不改变现有 UI 参数 |
| `BuildPath()` | 确定目标、径向方向、A/B 和三段路径 | 非对心径向方向固定为 `base -> target`；A/B 由投影与固定裁切产生 | 是 | 根因所在 |
| `BuildG2BezierControls()` | 固定 A/B/两端切向，搜索 h0/h1 | 只能优化控制柄长度，不能修复错误径向线和连接点 | 小幅扩展返回指标 | 复用现有五次曲线 |
| `TryScoreG2Transition()` | 拒绝退化、倒退、自交和两次以上反曲 | 允许一次反曲；没有真实可达、奇异区和关节连续性检查 | 是 | 候选硬约束不足 |
| `RebuildPathLengthCache()` | 建立 FK/贝塞尔/直线弧长表 | 未发现缺陷 | 否 | 当前段间速度连续性的基础 |
| `SegmentParameterAtDistance()` | 弧长反查局部参数 | 未发现缺陷 | 否 | 不属于几何根因 |
| `SamplePath()` | 使用全局弧长距离选择路径段 | 未发现段界重新计时 | 否 | 时间模型不是根因 |
| `SampleSegment()` | 采样位置与工具朝向 | 位置沿曲线，朝向独立使用五次 smoothstep | 保留 Legacy；优化模式可选切向跟随 | 需对比视觉侧滑和可达性 |
| `ApplyPose()` | 关节路径直写或调用 IK | 未发现状态跳变 | 否 | 执行层保持冻结 |
| `SolveIk()` | 将承片点转换为腕点并求解 | 超出可达环时会投影到边界 | 否 | 运行安全行为保留，但不能用于规划验收 |
| `SolveContinuousIk()` | 在多圈等价解中选择连续解 | 基线最大相邻变化仅 0.276 deg | 否 | 当前问题不是 IK 分支跳变 |
| `RunState/_Process()` | Extend/Dwell/Retract 状态流 | Retract 已反向采样同一路径 | 否 | 明确冻结 |
| `ArcLengthMotionProfile` | 全路径速度坡道与弧长推进 | 基线烟测通过 | 否 | 当前问题不是时间参数 |

## 4. 核心假设验证

### 4.1 径向方向和连接点是主要根因

证据成立。非对心路径在 `BuildPath()` 中直接执行：

```text
radialDir = normalize(target - base)
```

径向终点随后只根据原 Inline 起点在该方向上的投影和固定
`TransitionTrimDistance` 计算。径向角、交点和两侧裁切量都没有进入候选搜索。

### 4.2 贝塞尔采样数量不是根因

证据成立。过渡段弧长缓存使用 128 个采样点，审计探针使用五次贝塞尔解析一阶、
二阶导数仍测得一次反曲。增加采样只会更准确地显示同一条 S 曲线。

### 4.3 五次贝塞尔本身不是主要根因

证据成立。现有控制点结构可保证两端真实切向与零曲率。问题在于 A、B 和起始切向
先被固定，`BuildG2BezierControls()` 只能搜索 h0/h1，无法改变错误的几何骨架。

### 4.4 规划阶段缺少真实可达性验证

证据成立。`TryScoreG2Transition()` 没有计算工具偏置后的腕点可达余量。
`SolveIk()` 会把越界腕点投影到二连杆可达边界。问题工位虽未出现负余量，但最小
余量仅 0.15 px，远低于当前 `WristSingularityMargin=72 px`，说明旧候选贴近奇异边界。

### 4.5 工具朝向与路径切向不同步

证据成立。过渡位置使用五次贝塞尔，工具朝向使用
`LerpAngle(AngleA, AngleB, QuinticSmoothStep(t))`。两者只在端点对齐，
中间不保证片叉朝向等于曲线切向。此问题会产生视觉侧滑，但不是 S 形位置路径的根因。

### 4.6 时间参数或连续 IK 是否为根因

证据不支持。全局弧长模型没有在段界重新减速；问题工位 512 等分下最大相邻关节变化
为 0.276 deg，没有分支跳变证据。因此本轮不修改时间模型和连续 IK。

## 5. 根因结论

根因是非对心工位的几何边界条件过早固定：

1. 径向线固定指向最终工位中心，而不是根据工位轴线和自然 Home 姿态选择。
2. A/B 由投影和固定裁切产生，没有以两条延长线交点为骨架。
3. 贝塞尔层只优化控制柄，无法纠正径向线、交点和裁切量。
4. 旧候选只做曲线几何检查，没有无钳制腕点可达性和关节连续性硬检查。

## 6. 局部修改方案

只在非对心路径构建区域增加：

- `InlinePlannerMode`：`Legacy` / `TangentIntersectionOptimized`。
- 有限候选径向角粗搜索与局部细化，且包含旧算法角度。
- 径向延长线与工位轴线稳定求交。
- 交点两侧对称裁切候选，生成 A/B。
- 复用现有五次贝塞尔 G2 控制点搜索。
- 无钳制腕点可达性、奇异余量、单调性、反曲和关节连续性硬检查。
- 软评分选择路径较短、曲率较稳、出发角自然的候选。
- 失败时输出原因并完整回退 Legacy。
- 可关闭的选中方案调试绘制。

## 7. 明确冻结的模块

- `RunState` 与 `_Process()` 状态流。
- Extend / Dwell / Retract 时序。
- Retract 对正向路径的 `1-t` 反向采样。
- `ArcLengthMotionProfile`。
- `RebuildPathLengthCache()`。
- `SegmentParameterAtDistance()`。
- `ApplyPose()` 与运行时 `SolveIk()`。
- `SolveContinuousIk()`。
- 晶圆跟随、取片和放片状态。
- UI Slider 的现有语义。
- 对心工位单段径向路径。
- 场景节点树和素材。

## 8. 风险与回退

- 候选过严可能没有可行解：允许明确日志后回退 Legacy。
- 切向跟随可能降低腕点可达余量：默认先保留 Legacy 朝向插值，量化比较后再决定。
- 候选角变化可能改变折叠偏好：规划阶段必须无副作用，只在选中方案后写入路径。
- 工作区已有大量未提交迁移修改：不得执行 reset/checkout；运行时兼容性验证可将
  `InlinePlannerMode` 切到 `Legacy`，版本回退在基线提交后统一交由 Git 管理。

## 9. 最终范围决策（2026-07-25）

用户选择“动画演示优先”。解析径向段继续采用固定 `1:-2:1` 关节联动，并以该方向上
有限的雅可比速度增益、关节比例和正反向连续性作为验收依据。完整二维雅可比在折叠点
降秩仍被明确记录，但不阻断本 Demo；真实设备的奇异穿越许可、关节限速和伺服安全
需要另行使用机械参数验证，不能由本二维动画结论替代。
