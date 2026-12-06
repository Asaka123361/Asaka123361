# A Toda Cáscara • Unity movement lab

A small, AI-assisted adaptation of the V10 controller from [A Toda Cáscara](https://rina21.itch.io/a-toda-cascara). This sample isolates running, rolling and jumping on a three-unit gap. It draws its own platforms and egg at runtime. The full game has separate audio, effects, menus, collectibles and timing code.

## Run in the Unity Editor

1. Create a clean Unity 6 **2D** project with default 2D physics and a keyboard input backend. V10 used Unity 6000.5.9f1. Both the Input System and the legacy Input Manager are supported.
2. Copy this folder into the project's `Assets` directory, preserving the nested `Editor` folder. Wait for scripts to compile.
3. Select **Tools → A Toda Cáscara → New movement lab**. This opens a new, unsaved scene. Save any existing work if prompted.
4. Press **Play** and focus the Game view. The course appears when Play mode starts. You can save the scene to reuse it.

| Input | Action |
| --- | --- |
| A / D or left / right | Move |
| Shift while moving | Roll and accelerate |
| Space | Jump from the floor |
| R | Return to the start |

## What to inspect

[EggMotor.cs](EggMotor.cs) queues the jump in `Update` and consumes it once in `FixedUpdate`. The floor filter accepts surface normals between 45° and 135°. A wall alone cannot grant a jump. The visual rotates with horizontal displacement while the 0.7 × 1 capsule stays upright.

The target changes from 8 to 14 units/s when rolling. At the default 0.02 s physics step, rolling adds up to 1 unit/s each step. At full running speed, six steps reach the rolling target before collision response. The HUD reports actual horizontal velocity, so contact friction can lower the displayed value.

[MovementLab.cs](MovementLab.cs) owns the generated geometry and readout. [MovementLabMenu.cs](Editor/MovementLabMenu.cs) creates the scene and checks the controller's speed function.

## Checks

Select **Tools → A Toda Cáscara → Run speed checks**. The Console reports eight passing cases or throws on the first mismatch. These checks cover the horizontal speed calculation, independently of a scene.

For the physics checks, use Play mode with the default gravity of –9.81 and fixed timestep of 0.02 seconds.

- Hold D, then Shift. Watch the speed rise toward 8 and then 14. Release D while holding Shift to coast. Release both to brake more quickly.
- Jump near the first edge. Tap Space in the air. The second input should not give the egg another upward impulse.
- Walk off the edge without jumping. Falling below y = –4 should reset the egg. Release the direction key to stay at the start.
- Press R mid-jump. The egg should return to its starting position with its visual rotation reset.

The checks above are provided for local verification in Unity. They do not require an external test package.
