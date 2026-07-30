# FoldThrough 集成计划

> 实施结果：采用 `HomeTransfer` 内部组合器，而未扩展
> `TransferPolarMotionSegment`。这样保留了生产状态枚举和普通 Polar
> Motion 的职责边界。最终验证见
> `Docs/foldthrough_implementation_validation.md`。

## 推荐方案

分三步完成，但不再因人工确认暂停：

1. 抽取共享 Planner 并通过纯计算测试；
2. 在独立 ActionZeroTopologyLab 验证；
3. 生产接入 Arm1（数值保持）和 Arm2（显式计划穿越）。

## 第一部分：共享 Planner

新增：

```text
Scripts/Demos/Transfer/Shared/TransferJointSpaceRadialPath.cs
Tests/PRRR-Arm.Tests/TransferJointSpaceRadialPathTests.cs
```

纯计算覆盖：

- `-170→-180→-190`；
- `q2+q3/2` 恒定；
- `q2+q3+q4` 恒定；
- Wrist/TCP 沿轴；
- Front→Rear 和 Rear→Front；
- 正反采样严格互逆；
- 不等长连杆拒绝；
- 非共线工具偏移拒绝；
- Joint limit、NaN、错误方向拒绝；
- 单次拓扑穿越和迟滞统计。

## 第二部分：Lab

修改：

```text
Scripts/Demos/Transfer/ActionZeroLab/ActionZeroTopologyLabController.cs
Scripts/Demos/Transfer/ActionZeroLab/TransferActionZeroTransitionAnalyzer.cs
PRRR_Arm/ActionZeroTopologyLab/action_zero_topology_lab.tscn
```

增加：

- Planned `1:-2:1` 模式；
- Front→Rear / Rear→Front；
- Run / Pause / Resume / Reset / Loop；
- speed/ramp 输入；
- raw/wrapped J2/J3/J4；
- velocity/acceleration；
- TCP/Wrist/signed distance/topology；
- 不同 FPS headless；
- 前/中/后截图。

保留原有静态 Front/Rear 参数对比和非零腕点圆弧诊断。

## 第三部分：Arm1

修改：

```text
Scripts/Demos/Transfer/Mask/TransferStationMotionPath.cs
```

操作：

- 用共享 Planner 替换内部 `FindRadialPose()`；
- 保持当前搜索范围、端点和容差；
- `TransferStationMotionPath.Segment` 继续存 joint endpoints；
- Transition/Inline 和状态机不变；
- 比较旧/新路径采样，必须在当前容差内数值一致。

诊断：

- 在只读 trace 中增加迟滞后的真实穿越次数；
- 分开报告合法往返、计划穿越、阈值抖动。

## 第四部分：Arm2

推荐路径：

```text
SourceRadial Front station → Front Action Zero
SourceFoldThrough Front → Rear
Rotation at Rear Action Zero radius
TargetFoldThrough Rear → Front
TargetRadial Front Action Zero → Front station
```

生产配置由现有 Profile 派生：

- Front pose：Arm2 compatibility solution；
- Rear pose：相同机械参数、BendSign、TargetBend，WristSide=Rear；
- 不能硬编码 `(85,-170,85)` 等示例；
- 旋转半径来自 Rear solution 的 TCP radius。

FoldThrough 作为既有 `HomeTransfer` 内部的三个纯计算子段表达：

```text
SourceFoldThrough → Rear J2-only Rotation → TargetFoldThrough
```

没有增加生产状态机，也没有修改普通 `TransferPolarMotionSegment`。

### 写入规则

- FoldThrough：只写 Planner sample joint；
- Source/Target Radial：维持现有 Exact IK；
- Rotation：维持现有固定半径和只旋转互锁；
- FoldThrough 后首个 IK 以最后真实 raw joint 为 reference；
- 普通非 FoldThrough 模式保留兼容开关。

### 保护

- FoldThrough 允许 Singular；
- 非 FoldThrough 进入 Singular 立即停止；
- FoldThrough 的工具角、轴向、关节限位、Polygon 近似净空必须预验证；
- 两次穿越各只允许一个 topology crossing。

## 预计文件

| 文件 | 修改 |
|---|---|
| `TransferJointSpaceRadialPath.cs` | 新增共享纯计算 |
| `TransferStationMotionPath.cs` | Arm1 复用 |
| `TransferPolarMotionPath.cs` | Arm2 folded rotation 几何 |
| `TransferMaskDemoController.cs` | 阶段编排和唯一写入 |
| `ActionZeroTopologyLabController.cs` | 动态 Lab |
| `TransferActionZeroTransitionAnalyzer.cs` | 调用共享 Planner |
| `action_zero_topology_lab.tscn` | 控件和显示 |
| `transfer_mask_demo.tscn` | 仅新增可回退配置 |
| tests | 纯计算、契约、headless |
| diagnostics | 迟滞与真实穿越统计 |

## 验收门槛

1. build 和全量单元测试通过；
2. Procedural 41/41 和 smoke 不退化；
3. Lab 双向穿越、正反、FPS、Pause/Reset/Loop 通过；
4. Arm1 当前路线数值和视觉不退化；
5. Arm2 J3 raw 连续跨越 ±180°；
6. 无 J2 约 180°单帧突转；
7. 无 J4 单帧反向补偿；
8. Radial/Rotation 不同帧；
9. 完整路线 10 循环；
10. 实际渲染截图检查完成。

## 回退

实施前基线：

```text
远端分支：
origin/codex/before-procedural-foldthrough-reuse-20260731

仓库外：
C:\Users\ZYC\.codex\backups\PRRR-Arm\before-procedural-foldthrough-reuse-20260731
```

回退按独立提交执行：

1. shared planner；
2. Lab；
3. Arm1；
4. Arm2；
5. diagnostics/visual。

不使用 `git reset --hard`。
