using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D), typeof(SpriteRenderer))]
public class EnemigoAtaque2D : MonoBehaviour
{
    private const float InicioAviso = 1.4f;
    private const float InicioAtaque = 2.2f;
    private const float FinIda = 2.45f;
    private const float FinAtaque = 2.75f;
    private const float FinRegreso = 3.2f;
    private const float DuracionCiclo = 3.6f;

    [SerializeField] private Vector2 desplazamientoAtaque;
    [SerializeField] private GameObject sombra;
    [SerializeField, Range(0f, 1f)] private float cuantoSeAsoma;
    [SerializeField] private Animator animadorAtaqueV2;

    private Rigidbody2D cuerpo;
    private BoxCollider2D zonaAtaque;
    private SpriteRenderer dibujo;
    private Vector2 origen;
    private Color colorNormal;
    private float tiempo;

    private void Awake()
    {
        cuerpo = GetComponent<Rigidbody2D>();
        cuerpo.bodyType = RigidbodyType2D.Kinematic;
        origen = cuerpo.position;

        zonaAtaque = GetComponent<BoxCollider2D>();
        zonaAtaque.isTrigger = true;
        zonaAtaque.enabled = false;

        dibujo = GetComponent<SpriteRenderer>();
        colorNormal = dibujo.color;

        if (sombra != null)
        {
            sombra.SetActive(false);
        }
    }

    private void FixedUpdate()
    {
        float anterior = tiempo;
        tiempo = Mathf.Repeat(tiempo + Time.fixedDeltaTime, DuracionCiclo);
        if (anterior < InicioAviso && tiempo >= InicioAviso)
            AudioHuevoV10.Cerca(sombra ? "Aviso_Corto" : "Aviso_Siseo", cuerpo.position);
        if (anterior < InicioAtaque && tiempo >= InicioAtaque)
            AudioHuevoV10.Cerca(sombra ? "Picada" : "Embestida", cuerpo.position);

        if (animadorAtaqueV2 != null)
        {
            int estadoVisual;

            if (tiempo < InicioAviso || tiempo >= 3.2f)
            {
                estadoVisual = 0;
            }
            else if (tiempo < InicioAtaque)
            {
                estadoVisual = 1;
            }
            else if (tiempo < FinAtaque)
            {
                estadoVisual = 2;
            }
            else
            {
                estadoVisual = 3;
            }

            animadorAtaqueV2.SetInteger("Estado", estadoVisual);
        }

        bool avisando = tiempo >= InicioAviso && tiempo < InicioAtaque;
        bool atacando = tiempo >= InicioAtaque && tiempo < FinAtaque;

        float asomo = Mathf.InverseLerp(InicioAviso, InicioAviso + 0.2f, tiempo)
    * cuantoSeAsoma;
        float ida = Mathf.InverseLerp(InicioAtaque, FinIda, tiempo);
        float regreso = Mathf.InverseLerp(FinAtaque, FinRegreso, tiempo);

        float avance = Mathf.Lerp(asomo, 1f, ida) - regreso;
        cuerpo.MovePosition(origen + desplazamientoAtaque * avance);

        zonaAtaque.enabled = atacando;

        if (sombra != null)
        {
            sombra.SetActive(avisando || atacando);
        }
        else
        {
            dibujo.color = colorNormal;
        }
    }

    private void OnTriggerEnter2D(Collider2D otro)
    {
        MovimientoHuevo huevo = otro.GetComponentInParent<MovimientoHuevo>();

        if (huevo != null)
        {
            huevo.Reaparecer();
        }
    }
}