# Unity UI • Two inputs, one action

[InflarTeto.cs](InflarTeto.cs) lets the same Unity UI button accept a right click without duplicating its left-click callback. This component comes from a clicker prototype.

1. Add a Canvas, an EventSystem with the appropriate input module, and a Unity UI Button.
2. Attach the script to the Button. Add the scoring function to **On Click** once.
3. In Play mode, left-click once and right-click once. Check for two points, one per click.
4. Call `Finalizar()` or mark the button non-interactable. Neither mouse button should score after that.

The standard Button handles left clicks. The script forwards right clicks only when the component and the Button are active and interactable.
