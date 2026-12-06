using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(SpriteRenderer), typeof(BoxCollider2D))]
public class FuegoIntermitente : MonoBehaviour
{
    [SerializeField] private SpriteRenderer aviso;

    [SerializeField, Min(0f)]
    private float tiempoApagado = 1.5f;

    [SerializeField, Min(0.05f)]
    private float tiempoAviso = 0.7f;

    [SerializeField, Min(0.05f)]
    private float tiempoEncendido = 1f;

    [SerializeField, Min(0f)]
    private float desfaseInicial = 0f;

    private SpriteRenderer dibujo;
    private BoxCollider2D zona;
    private float tiempo;
    private bool encendido;
    private bool avisoAnterior;

    private void Awake()
    {
        dibujo = GetComponent<SpriteRenderer>();
        zona = GetComponent<BoxCollider2D>();
        zona.isTrigger = true;
    }

    private void OnEnable()
    {
        tiempo = desfaseInicial;
        ActualizarEstado();
    }

    private void Update()
    {
        tiempo += Time.deltaTime;
        ActualizarEstado();
    }

    private void ActualizarEstado()
    {
        float duracion = Mathf.Max(
            0.1f,
            tiempoApagado + tiempoAviso + tiempoEncendido
        );

        tiempo = Mathf.Repeat(tiempo, duracion);

        float inicioFuego = tiempoApagado + tiempoAviso;

        bool avisando =
            tiempo >= tiempoApagado &&
            tiempo < inicioFuego;

        if (avisando && !avisoAnterior) AudioHuevoV10.Cerca("Quemador_Aviso", transform.position);
        if (!encendido && tiempo >= inicioFuego) AudioHuevoV10.Cerca("Quemador_Encender", transform.position);
        avisoAnterior = avisando;
        encendido = tiempo >= inicioFuego;

        dibujo.enabled = encendido;
        zona.enabled = encendido;

        if (aviso != null)
        {
            float tiempoDelAviso = tiempo - tiempoApagado;

            bool parpadeo =
                Mathf.FloorToInt(tiempoDelAviso * 4f) % 2 == 0;

            aviso.enabled = avisando && parpadeo;
        }
    }

    private void OnTriggerEnter2D(Collider2D otro)
    {
        IntentarQuemar(otro);
    }

    private void OnTriggerStay2D(Collider2D otro)
    {
        IntentarQuemar(otro);
    }

    private void IntentarQuemar(Collider2D otro)
    {
        if (!isActiveAndEnabled || !encendido || otro.isTrigger)
        {
            return;
        }

        MovimientoHuevo huevo =
            otro.GetComponentInParent<MovimientoHuevo>();

        if (huevo != null && huevo.isActiveAndEnabled)
        {
            AudioHuevoV10.Sonar("Golpe_Quemadura");
            huevo.Reaparecer();
        }
    }

    private void OnDisable()
    {
        encendido = false;

        if (dibujo != null)
        {
            dibujo.enabled = false;
        }

        if (zona != null)
        {
            zona.enabled = false;
        }

        if (aviso != null)
        {
            aviso.enabled = false;
        }
    }
}