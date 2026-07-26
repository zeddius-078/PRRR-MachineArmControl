# PRRR 构型、坐标系与正运动学论文修订记录

日期：2026-07-26

## 1. 回溯基线

| 项目 | 值 |
|---|---|
| 修改前分支 | `codex/baseline-2026-07-26` |
| 修改前 Commit | `d73bfca8071a67623b55cd632772ea45075e2742` |
| 保护分支 | `baseline/paper-before-configuration-coordinate-revision` |
| 工作分支 | `codex/paper-prrr-coordinate-revision` |
| 第一阶段审计 Commit | `311424b` |
| 修改前 PDF 页数 | 89 |
| 修改前 PDF SHA-256 | `FC934E15C4FDC023B50DBAAFEC5CE25C90431191AAE461F28A4B5BBCB3B42A82` |

保护分支直接指向修改前 Commit，没有清理、覆盖或重写原历史。

## 2. 正文修订

### 2.1 构型证明

- 将项目定义为平面 PRRR 结构族；
- 明确 P 表示基座或承载平台的受约束平移关节；
- 基础 `ProceduralTransferDemo` 采用 \(s_1(t)=s_1^0\) 的 P 锁定模式，
  当前主动关节为 Joint2、Joint3、Joint4；
- `TransferMaskDemo` Arm1 激活 Dock A—Dock B 之间的单轴 P，
  Arm2 保持固定基座；
- 平面双轴与 Z 向升降仅作为未来接口，不写成当前代码事实。

### 2.2 符号与坐标系

- 统一使用 \(s_1,q_2,q_3,q_4\)；
- 增加 \(\Sigma_W,\Sigma_B,\Sigma_2,\Sigma_3,\Sigma_4,\Sigma_T,
  \Sigma_{\mathrm{TCP}},\Sigma_K\)；
- 渲染链单独使用 \(\Sigma_C,\Sigma_V,\Sigma_D\)，避免 Screen 与 Station
  共用同一符号；
- 工具偏移统一为 \(\mathbf r_{\mathrm{tool}}\)，机械长度单位统一为 MU。

### 2.3 Godot 映射

- 读取并记录 `project.godot` 的 1920×1080、borderless 与未显式配置 Stretch 的事实；
- 区分 Node2D 父子变换、Canvas、Camera2D、Viewport、Window Stretch 与 DPI；
- 明确基础 Demo 没有 Camera2D，TransferMask 有默认缩放/旋转的 Camera2D；
- 保留经典笛卡尔 \(y\) 向上、Godot Canvas \(y\) 向下的反射关系；
- 明确显示变换不回写连杆长度、关节角、TCP 残差或 MU 到毫米的标定。

### 2.4 正运动学和腕点

- 从单个二维齐次变换开始建立完整 PRRR 变换链；
- 推导基座平移、两段主臂与工具偏移的向量叠加；
- 给出 TCP 位置、姿态和标量展开；
- 从目标 TCP 减去已旋转的工具偏移，得到 Joint4 腕点；
- 统一正/逆运动学分支符号并更新雅可比奇异性表达；
- 增加与 `PlanarArmKinematics`、`ProceduralTransferController`、
  `TransferBaseAxis` 和 Node2D 写回的追踪表。

## 3. 图示变更

新增 7 个可编辑 TikZ 源文件：

1. PRRR 构型三种工作模式；
2. 多坐标系总体图；
3. Godot 坐标映射链；
4. 单个二维齐次变换；
5. PRRR 齐次变换链；
6. 正运动学向量叠加；
7. TCP 与腕点关系。

没有使用图像生成模型，没有新增不可编辑的数学位图，也没有引入 Python、
Graphviz、PGFPlots 或新字体依赖。

## 4. 参考文献

- 将 Godot 文档固定到 4.5 版本；
- 增加 Node2D、CanvasItem、Camera2D、2D 坐标系、多分辨率和
  ProjectSettings 官方条目；
- 增加已核验 DOI 的晶圆搬运机器人运动学中文论文条目；
- 保持既有 `biblatex/biber` 数字顺序制，不引入第二套参考文献系统。

## 5. 影响边界

本次只修改：

- 论文正文、符号表、代码映射表和术语附录；
- 论文 TikZ 图源与参考文献库；
- 发布 PDF；
- 本变更记录、图示登记和构建验证报告。

未修改 Godot C#、GDScript、场景、Marker、Resource、路由或测试。

## 6. 验证结果

| 项目 | 结果 |
|---|---|
| PDF 构建 | 通过，退出码 0 |
| 最终页数 | 94 |
| 最终 PDF SHA-256 | `E400965446074A1BC9F6A489E11DFA040CCB935141C64E57D2E51F75D86FFA65` |
| 未解析引用/引文 | 0/0 |
| 重复标签/缺图/Overfull | 0/0/0 |
| 全页渲染 | 94/94 已检查 |
| .NET | 96/96 通过 |
| ProceduralTransfer headless | 通过 |
| TransferMask 60 FPS headless | 通过 |
| TransferMask Legacy headless | 通过 |
| TransferMask 240 FPS | 未宣称通过，保留既有 watchdog 边界 |

## 7. 回退方式

完整修改前状态可从以下保护分支读取：

```text
baseline/paper-before-configuration-coordinate-revision
```

建议通过切换分支或对比 Commit 回溯，不对当前工作树执行破坏性重置。
