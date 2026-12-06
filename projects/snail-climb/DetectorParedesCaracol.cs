using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(BoxCollider2D))]
public class DetectorParedesCaracol : MonoBehaviour
{
    [SerializeField, Min(0.001f)] private float distanciaPared = 0.05f;
    [SerializeField] private LayerMask paredes;

    private BoxCollider2D caja;

    public Bounds Limites { get; private set; }
    public Collider2D ParedDerecha { get; private set; }
    public Collider2D ParedIzquierda { get; private set; }

    private void Awake()
    {
        caja = GetComponent<BoxCollider2D>();
    }

    // El controlador decide cuándo consultar; este componente no mueve el cuerpo.
    public void ActualizarDeteccion(bool consultarParedes = true)
    {
        Limites = caja.bounds;
        ParedDerecha = null;
        ParedIzquierda = null;

        if (!consultarParedes)
        {
            return;
        }

        ParedDerecha = BuscarPared(Vector2.right);
        ParedIzquierda = BuscarPared(Vector2.left);
    }

    private Collider2D BuscarPared(Vector2 direccion)
    {
        Vector2 centro = Limites.center;
        centro.x += direccion.x * (
            Limites.extents.x + distanciaPared / 2f
        );

        Vector2 tamanio = new Vector2(distanciaPared, Limites.size.y);
        Collider2D pared = Physics2D.OverlapBox(
            centro, tamanio, 0f, paredes
        );

        if (pared == null)
        {
            return null;
        }

        // Estar encima de la plataforma no cuenta como estar a su lado.
        Bounds limitesPared = pared.bounds;
        bool estaAlLado = direccion.x > 0f
            ? Limites.center.x < limitesPared.min.x
            : Limites.center.x > limitesPared.max.x;

        return estaAlLado ? pared : null;
    }
}
