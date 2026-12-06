# Caracol • Wall climbing in Unity 6

A snail crosses a ledge in two steps. It clears the top of the wall vertically, then moves horizontally onto the surface and regains gravity. Holding back or down interrupts the transition. There is no jump button.

## Follow a physics tick

| Component | Responsibility |
| --- | --- |
| [EntradaCaracol](EntradaCaracol.cs) | Read the horizontal and vertical axes in Update. |
| [DetectorParedesCaracol](DetectorParedesCaracol.cs) | Probe beside the box with OverlapBox and a layer mask. Reject platforms already underfoot. |
| [EscaladaCaracol](EscaladaCaracol.cs) | Calculate climbing, ledge clearance and cancellation. |
| [MovimientoCaracol](MovimientoCaracol.cs) | Apply the requested velocity and gravity to the body in FixedUpdate. |
| [AnimacionCaracol](AnimacionCaracol.cs) | Optional. Flip the sprite and update the Animator using the movement state. |

## Build a test scene

1. Copy these scripts into a Unity 6 2D project. Set **Active Input Handling** to **Both** or **Input Manager (Old)** so the default Horizontal and Vertical axes are available.
2. Use a square sprite with a dynamic Rigidbody2D, gravity scale 1, frozen Z rotation and a solid BoxCollider2D. Attach the first four components above to this object.
3. Create a solid floor and a taller rectangular wall with BoxCollider2D components. Assign only the wall to a new layer called **Pared**. Select this layer in the detector's **Paredes** field. Keep the floor and player on Default.
4. Use the defaults of 5 units/s on the floor, 2 units/s on the wall and 0.05 units of probe depth. If using the optional animation, provide a SpriteRenderer and an Animator Controller with a **Moviendo** boolean.

## Manual checks

- A/D moves across the floor. W in open space has no effect.
- At either side of the wall, W/S climbs or descends. Let go to hold position.
- Move away to recover gravity. Climb again, then move away during the ledge transition to cancel it.
- Climb over both edges and walk on top. The floor should not count as another wall.

This sample targets upright, rectangular colliders. It does not check headroom under a low ceiling or solve climbing around curved surfaces.
