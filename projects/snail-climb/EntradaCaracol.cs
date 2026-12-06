using UnityEngine;

[DisallowMultipleComponent]
public class EntradaCaracol : MonoBehaviour
{
    // Los otros componentes pueden leer la dirección, pero no modificarla.
    public Vector2 Direccion { get; private set; }

    private void Update()
    {
        Direccion = new Vector2(
            Input.GetAxisRaw("Horizontal"),
            Input.GetAxisRaw("Vertical")
        );
    }

    private void OnDisable()
    {
        Direccion = Vector2.zero;
    }
}
