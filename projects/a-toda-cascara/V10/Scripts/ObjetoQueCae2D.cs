using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(
    typeof(Rigidbody2D),
    typeof(BoxCollider2D),
    typeof(SpriteRenderer)
)]
public class ObjetoQueCae2D : MonoBehaviour
{
    [SerializeField] private SpriteRenderer aviso;

    [SerializeField, Min(0f)]
    private float tiempoEntreCaidas = 1.5f;

    [SerializeField, Min(0.1f)]
    private float tiempoAviso = 1f;

    [SerializeField, Min(0.1f)]
    private float distanciaCaida = 5.1f;

    [SerializeField, Min(0.1f)]
    private float velocidadCaida = 8f;

    [SerializeField, Min(0f)]
    private float desfaseInicial = 0f;

    private Rigidbody2D cuerpo;
    private BoxCollider2D zona;
    private SpriteRenderer dibujo;

    private Vector2 posicionInicial;
    private float tiempo;
    private bool cayendo;
    private bool avisoAnterior;
    private bool esRodillo;

    private void Awake()
    {
        cuerpo = GetComponent<Rigidbody2D>();
        zona = GetComponent<BoxCollider2D>();
        dibujo = GetComponent<SpriteRenderer>();

        cuerpo.bodyType = RigidbodyType2D.Kinematic;
        cuerpo.gravityScale = 0f;
        zona.isTrigger = true;

        posicionInicial = cuerpo.position;
        esRodillo = transform.Find("Arte_Rodillo") != null;
        tiempo = desfaseInicial;

        dibujo.enabled = false;
        zona.enabled = false;

        if (aviso != null)
        {
            aviso.enabled = false;
        }
    }

    private void FixedUpdate()
    {
        float velocidad = Mathf.Max(0.1f, velocidadCaida);
        float distancia = Mathf.Max(0.1f, distanciaCaida);

        float inicioCaida = tiempoEntreCaidas + tiempoAviso;
        float duracionCaida = distancia / velocidad;
        float duracionCiclo = inicioCaida + duracionCaida;

        tiempo = Mathf.Repeat(
            tiempo + Time.fixedDeltaTime,
            duracionCiclo
        );

        bool estabaCayendo = cayendo;
        cayendo = tiempo >= inicioCaida;

        bool avisando =
            tiempo >= tiempoEntreCaidas && !cayendo;

        Vector2 impacto = posicionInicial + Vector2.down * distancia;
        if (avisando && !avisoAnterior) AudioHuevoV10.Cerca("Caida_Aviso", impacto);
        if (cayendo && !estabaCayendo) AudioHuevoV10.Cerca(esRodillo ? "Rodillo_Caida" : "Sarten_Aire", impacto);
        if (!cayendo && estabaCayendo) AudioHuevoV10.Cerca(esRodillo ? "Rodillo_Golpe" : "Sarten_Golpe", impacto);
        avisoAnterior = avisando;

        dibujo.enabled = cayendo;
        zona.enabled = cayendo;

        if (aviso != null)
        {
            float tiempoDelAviso = tiempo - tiempoEntreCaidas;

            bool parpadeo =
                Mathf.FloorToInt(tiempoDelAviso * 4f) % 2 == 0;

            aviso.enabled = avisando && parpadeo;
        }

        if (cayendo)
        {
            float recorrido = Mathf.Min(
                distancia,
                (tiempo - inicioCaida) * velocidad
            );

            Vector2 destino =
                posicionInicial + Vector2.down * recorrido;

            cuerpo.MovePosition(destino);
        }
        else
        {
            cuerpo.linearVelocity = Vector2.zero;
            cuerpo.position = posicionInicial;
        }
    }

    private void OnTriggerEnter2D(Collider2D otro)
    {
        IntentarGolpear(otro);
    }

    private void OnTriggerStay2D(Collider2D otro)
    {
        IntentarGolpear(otro);
    }

    private void IntentarGolpear(Collider2D otro)
    {
        if (!isActiveAndEnabled || !cayendo || otro.isTrigger)
        {
            return;
        }

        MovimientoHuevo huevo =
            otro.GetComponentInParent<MovimientoHuevo>();

        if (huevo != null && huevo.isActiveAndEnabled)
        {
            huevo.Reaparecer();
        }
    }

    private void OnDisable()
    {
        cayendo = false;

        if (cuerpo != null)
        {
            cuerpo.linearVelocity = Vector2.zero;
        }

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