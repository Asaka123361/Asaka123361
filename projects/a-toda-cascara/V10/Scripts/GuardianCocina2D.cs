using UnityEngine;

// Guardia aérea de la primera encimera. Todos los radios se miden en unidades del mundo.
[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class GuardianCocina2D : MonoBehaviour
{
    private enum Estado { Guardia, Aviso, Persecucion, Regreso }

    [SerializeField] private MovimientoHuevo objetivo;
    [SerializeField] private SpriteRenderer dibujo;
    [SerializeField, Min(0.1f)] private float rangoDeteccion = 4.5f;
    [SerializeField, Min(0.1f)] private float rangoPerdida = 6f;
    [SerializeField, Min(0.1f)] private float limiteDesdeOrigen = 6.5f;
    [SerializeField, Min(0.1f)] private float velocidadCaza = 2.8f;
    [SerializeField, Min(0.1f)] private float velocidadRegreso = 4.5f;
    [SerializeField, Min(0f)] private float duracionAviso = 0.35f;

    private Rigidbody2D cuerpo;
    private Rigidbody2D cuerpoObjetivo;
    private Color colorOriginal;
    private Vector2 origen;
    private Estado estado;
    private float avisoRestante;

    private void Awake()
    {
        cuerpo = GetComponent<Rigidbody2D>();
        cuerpo.bodyType = RigidbodyType2D.Kinematic;
        cuerpo.gravityScale = 0f;
        GetComponent<BoxCollider2D>().isTrigger = true;
        origen = cuerpo.position;
        if (objetivo != null) cuerpoObjetivo = objetivo.GetComponent<Rigidbody2D>();
        if (dibujo != null) colorOriginal = dibujo.color;
    }

    private void FixedUpdate()
    {
        bool objetivoActivo = objetivo != null && objetivo.isActiveAndEnabled &&
            cuerpoObjetivo != null && cuerpoObjetivo.simulated;
        if (estado == Estado.Guardia)
        {
            if (objetivoActivo && Vector2.Distance(origen, cuerpoObjetivo.position) <= rangoDeteccion)
            {
                estado = Estado.Aviso;
                avisoRestante = duracionAviso;
                if (dibujo != null) dibujo.color = new Color(1f, 0.75f, 0.3f, colorOriginal.a);
                AudioHuevoV10.AlertaPersecucion();
            }
            return;
        }

        if (estado == Estado.Regreso)
        {
            Vector2 paso = Vector2.MoveTowards(cuerpo.position, origen, velocidadRegreso * Time.fixedDeltaTime);
            cuerpo.MovePosition(paso);
            if (paso == origen) estado = Estado.Guardia;
            return;
        }

        if (!objetivoActivo ||
            Vector2.Distance(cuerpo.position, cuerpoObjetivo.position) > rangoPerdida ||
            Vector2.Distance(origen, cuerpoObjetivo.position) > limiteDesdeOrigen)
        {
            Regresar();
            return;
        }

        if (estado == Estado.Aviso)
        {
            avisoRestante -= Time.fixedDeltaTime;
            if (avisoRestante > 0f) return;
            estado = Estado.Persecucion;
            if (dibujo != null) dibujo.color = colorOriginal;
        }

        Vector2 siguiente = Vector2.MoveTowards(cuerpo.position, cuerpoObjetivo.position,
            velocidadCaza * Time.fixedDeltaTime);
        cuerpo.MovePosition(siguiente);
    }

    private void Regresar()
    {
        estado = Estado.Regreso;
        if (dibujo != null) dibujo.color = colorOriginal;
    }

    private void OnTriggerEnter2D(Collider2D otro)
    {
        IntentarAtrapar(otro);
    }

    private void OnTriggerStay2D(Collider2D otro)
    {
        IntentarAtrapar(otro);
    }

    private void IntentarAtrapar(Collider2D otro)
    {
        if (estado != Estado.Persecucion || otro.isTrigger || objetivo == null ||
            !objetivo.isActiveAndEnabled || otro.attachedRigidbody != cuerpoObjetivo)
            return;

        Regresar();
        objetivo.Reaparecer();
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 centro = Application.isPlaying ? (Vector3)origen : transform.position;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(centro, rangoDeteccion);
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(centro, limiteDesdeOrigen);
    }
}
