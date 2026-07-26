# Basic Exploration Scenes

This folder keeps the early PRRR arm exploration scenes that were used before the transfer demos became separate runnable scenarios.

These scenes are intentionally treated as baseline drafts:

- `main_ui.tscn`: basic Autoload/FK/IK entry scene.
- `simple_ui.tscn`: early single-arm UI exploration.
- `simple_EndControl.tscn`: early end-effector control exploration.
- `Samples_robot.tscn`: multi-sample visual exploration, including mirrored arm control.
- `Director_EndControl.tscn`: early inline/director control exploration.
- `CombineAnimation_EndControl.tscn`: early combined animation exploration.

Do not place new production transfer demos here. New wafer transfer demos should live in their own scenario folder under `PRRR_Arm/`, with their runtime scripts under `Scripts/Demos/Transfer/`.
