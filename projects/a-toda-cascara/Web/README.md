# Kitchen sprint

An offline JavaScript and Canvas adaptation of the movement in [A Toda Cáscara](https://rina21.itch.io/a-toda-cascara). Download the repository, extract it, then double-click [index.html](index.html). No packages, web server or account needed.

**Play** with A/D or arrows, Shift to roll, Space to jump, and R to restart. Touch controls appear on small screens. Jump near the yellow stripe to clear the sink. Choose **Compare runs** to watch both target speeds on one course.

The simulation steps at 50 Hz. It shares the targets and acceleration rules of the [Unity controller](../V10/Scripts/MovimientoHuevo.cs), while the track is a piecewise linear height field. Contact response and jump trajectories differ from Unity. The demo draws its own kitchen and characters.

To run the physics checks from this directory with Node 18+:

```sh
node test.mjs
```

Tests read the actual physics script from the HTML and exercise the idle state, speed cap, single jump, missed gap and finish order.
