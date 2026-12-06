# A Toda Cáscara

A 2D platformer about an egg escaping a farm. I integrated running, jumping and rolling, then built the kitchen level around the momentum needed to clear obstacles. [Download the Windows V10 build on itch.io](https://rina21.itch.io/a-toda-cascara).

![Kitchen sprint web adaptation showing the running and rolling targets](../../docs/kitchen-sprint.png)

## Choose an entry point

| Goal | Start here |
| --- | --- |
| Play the original | [Windows x64 on itch.io](https://rina21.itch.io/a-toda-cascara). Extract the archive before launching the executable. |
| Compare two speeds in a browser | Open [Web/index.html](Web/index.html) locally and choose **Compare runs**. Runs offline without a server. |
| Inspect a small scene in Unity 6 | [Movement lab](Unity/README.md) generates a course with two platforms and a gap. Includes eight checks for speed changes. |
| Read the original implementation | [V10 runtime scripts](V10/Scripts). These files use the original scene wiring and are presented for code review. |

## From input to a jump

[MovimientoHuevo.cs](V10/Scripts/MovimientoHuevo.cs) records a press in `Update`, then consumes the request on the next physics step. A capsule contact whose normal falls between 45° and 135° counts as floor. The jump only changes vertical velocity if that test passes. A child sprite rotates as the egg travels, leaving the collider upright.

| Setting | V10 value | Why it matters |
| --- | ---: | --- |
| Running target | 8 units/s | Baseline traversal speed |
| Rolling target | 14 units/s | A 75% increase in the target speed |
| Rolling acceleration | 50 units/s² | Starting at 8, a 0.02 s step adds up to 1 unit/s |
| Jump velocity | 10 units/s | Same initial vertical speed in either movement mode |

The controller uses `Mathf.MoveTowards` to approach the selected speed. With no external forces, going from 8 to 14 takes six steps at 50 Hz. The run-up matters because rolling just before the edge gives less horizontal speed at takeoff.

## Systems worth reviewing

- [Attempt timer](V10/Scripts/CronometroNivel.cs) and [leaderboard](V10/Scripts/TablaTiempos.cs). Failed runs remain in the history. Only completions qualify for the fastest three times in each level. The timer guards against recording two failures on the same frame.
- [Enemy timing](V10/Scripts/EnemigoAtaque2D.cs). A repeating clock coordinates advance warning, animation and the active collider.
- [Kitchen exit](V10/Scripts/SalidaCocina.cs). A guard prevents repeated trigger events during the scene transition.
- [Pause menu](V10/Scripts/MenuPausaV10.cs) and [main menu](V10/Scripts/MenuPrincipal.cs). Level selection and tutorial progress share the scene flow.

## Check the level design

Try jumping from the same marker on the three-unit gap at each speed. Watch the landing position. Then start the roll closer to the edge. In the web adaptation, press **R** to reset. For a player study, log the launch position, speed and retries before moving the platform or the tutorial prompt.

## Scope and credits

The files under `V10/` preserve the project’s Spanish names and original runtime logic. Scene references, art, audio, full Unity project settings, editor tools and third-party examples are omitted. Use the separate Unity sample for an isolated scene. The web version uses simplified collisions and its own drawings. Its timings describe that version only.

As disclosed on itch.io, the project used AI assistance for code, visuals, audio and text. The standalone samples, documentation and checks were also prepared with AI assistance.
