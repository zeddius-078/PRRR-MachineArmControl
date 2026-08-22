# 图示源文件登记

全部数学与软件关系图直接由 LaTeX `\input{}` 引入 TikZ 源文件，不存在只有 PNG、无法修改的中间稿。

| 图示主题 | 源文件 | 生成方式 |
|---|---|---|
| 场景依赖树 | `figures/tikz/scene_dependency_tree.tex` | TikZ |
| 运行数据流 | `figures/tikz/runtime_data_flow.tex` | TikZ |
| 双臂构型 | `figures/tikz/dual_arm_configuration.tex` | TikZ |
| 坐标系 | `figures/tikz/coordinate_frames.tex` | TikZ |
| FK、腕点与 TCP | `figures/tikz/fk_wrist_tcp.tex` | TikZ |
| 腕点拓扑 | `figures/tikz/wrist_topology.tex` | TikZ |
| 工位参数 | `figures/tikz/station_parameters.tex` | TikZ |
| 路由图 | `figures/tikz/route_graph.tex` | TikZ |
| 1:-2:1 径向运动 | `figures/tikz/joint_space_radial.tex` | TikZ |
| Arm1 局部路径 | `figures/tikz/arm1_local_path.tex` | TikZ |
| Arm1 Action Zero 切换 | `figures/tikz/arm1_action_zero_switch.tex` | TikZ |
| Arm2 工位局部跨侧路径 | `figures/tikz/arm2_polar_segments.tex` | TikZ；文件名为历史兼容名，图义已按当前算法更新 |
| Arm2 完整路由腿 | `figures/tikz/arm2_foldthrough.tex` | TikZ；文件名为历史兼容名，图义已按当前算法更新 |
| 半余弦弧长轮廓 | `figures/tikz/arc_length_profile.tex` | TikZ |
| 八阶段状态机 | `figures/tikz/state_machine.tex` | TikZ |
| C# 类关系 | `figures/tikz/class_diagram.tex` | TikZ |
| 验证分层 | `figures/tikz/verification_pyramid.tex` | TikZ |
| 设备总览 | `../../../PRRR_Arm/TransferMaskDemo/00_Full_Preview.png` | 既有项目视觉基线，只读引用 |

本轮未使用 Image Generation、Python 绘图或 Graphviz。旧版 Godot 运行关键帧不作为本轮当前算法事实的验证依据；当前验证以 2026-08-15 的 .NET、headless 日志和可追踪 TikZ 图源为准。
