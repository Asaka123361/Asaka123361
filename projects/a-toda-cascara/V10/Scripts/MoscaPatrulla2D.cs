using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class MoscaPatrulla2D : MonoBehaviour
{
    [SerializeField] private bool vueloEnZigzag;
    [SerializeField, Min(0f)]
    private float recorridoHorizontal = 3.2f;

    [SerializeField, Min(0.1f)]
    private float segundosPorVuelta = 5f;

    [SerializeField, Min(0f)]
    private float balanceoVertical = 0.15f;

    [SerializeField, Range(0f, 1f)]
    private float faseInicial = 0f;

    private Rigidbody2D cuerpo;
    private Vector2 posicionInicial;
    private float tiempo;

    private void Awake()
    {
        cuerpo = GetComponent<Rigidbody2D>();
        cuerpo.bodyType = RigidbodyType2D.Kinematic;
        cuerpo.gravityScale = 0f;

        GetComponent<BoxCollider2D>().isTrigger = true;

        posicionInicial = cuerpo.position;
    }

    private void FixedUpdate()
    {
        float duracion = Mathf.Max(0.1f, segundosPorVuelta);

        tiempo = Mathf.Repeat(
            tiempo + Time.fixedDeltaTime,
            duracion
        );

        float angulo =
            (tiempo / duracion + faseInicial) * Mathf.PI * 2f;

        float desplazamientoX =
            Mathf.Sin(angulo) * recorridoHorizontal;

        float desplazamientoY =
            Mathf.Sin(angulo * 2f) * balanceoVertical;
        if (vueloEnZigzag)
        {
            float alturaDelVuelo = Mathf.Sin(angulo);
            desplazamientoX = Mathf.Lerp(
                recorridoHorizontal,
                -recorridoHorizontal,
                Mathf.Abs(alturaDelVuelo)
            );
            desplazamientoY = alturaDelVuelo * balanceoVertical;
        }
        Vector2 destino = posicionInicial + new Vector2(
            desplazamientoX,
            desplazamientoY
        );

        cuerpo.MovePosition(destino);
    }

    private void OnTriggerEnter2D(Collider2D otro)
    {
        IntentarDanar(otro);
    }

    private void OnTriggerStay2D(Collider2D otro)
    {
        IntentarDanar(otro);
    }

    private void IntentarDanar(Collider2D otro)
    {
        if (!isActiveAndEnabled || otro.isTrigger)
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
}