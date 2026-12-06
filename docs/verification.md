# Credits and reproducible checks

## Where the code comes from

- The 31 C# files in [V10](../projects/a-toda-cascara/V10/) are a selection of unchanged runtime files from the Unity 6000.5.9f1 version of [A Toda Cáscara](https://rina21.itch.io/a-toda-cascara). The downloadable Windows build is on itch.io. Art, scene files, audio clips and third-party packages are excluded from this source selection.
- The [standalone Unity lab](../projects/a-toda-cascara/Unity/) and [browser study](../projects/a-toda-cascara/Web/) are portfolio adaptations. The kitchen image on the profile is a frame from the browser demo. The Unity lab uses procedural geometry.
- [Caracol](../projects/snail-climb/) contains the modular version of the climbing prototype and its optional animation component. [Unity UI](../projects/unity-ui/) comes from a separate clicker prototype. The [console RPG](../projects/turn-based-rpg/) is an independent exercise with input handling added for automated runs.
- Team games are linked with individual contributions on the [profile](../README.md). Their source code is not included. AI assistance was used for parts of the development, portfolio samples, documentation and tests.

## What to run

| Sample | Check | Expected result |
| --- | --- | --- |
| Web | Run `node projects/a-toda-cascara/Web/test.mjs` from the repository root with Node 18+ | Both routes finish. A continuous run without a jump falls. The rolling route wins. |
| Unity | Copy just the [Unity folder](../projects/a-toda-cascara/Unity/) into Assets in a clean Unity 6 2D project. Run **Tools → A Toda Cáscara → Run speed checks**. | Eight deterministic checks complete. Open **New movement lab** for the interactive trial. |
| Console | From [turn-based-rpg](../projects/turn-based-rpg/), run `python smoke-test.py` with the .NET 10 SDK | Five sessions cover victory, defeat, potions, invalid choices and end-of-input. |
| Caracol | Follow the [scene setup](../projects/snail-climb/README.md). Climb a rectangular wall from either side. | The body clears the ledge, moves onto the top, then regains gravity. |
| Unity UI | Attach [InflarTeto](../projects/unity-ui/InflarTeto.cs) to an interactive Button and count callbacks. | A left and a right click trigger two callbacks in total. Neither scores after Finalizar. |

The offline web test exercises the code embedded in the demo. A reference run took 4.38 s at the walking target and 2.60 s at the rolling target. These are simulated times from the browser study with a fixed 0.02 s step. Unity uses its own contact solver. The checks for Unity and .NET require their respective runtimes.
