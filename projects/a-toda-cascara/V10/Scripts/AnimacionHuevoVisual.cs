using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(CapsuleCollider2D))]
public class AnimacionHuevoVisual : MonoBehaviour
{
    [SerializeField] private Animator animador;
    private MovimientoHuevo movimiento;

    private static readonly int Estado = Animator.StringToHash("Estado");

    private Rigidbody2D cuerpo;
    private CapsuleCollider2D capsula;
    private ContactFilter2D filtroPiso;

    private bool tieneLecturaAnterior;
    private bool estabaEnPiso;
    private float tiempoAterrizaje;

    private void Awake()
    {
        movimiento = GetComponent<MovimientoHuevo>();
        cuerpo = GetComponent<Rigidbody2D>();
        capsula = GetComponent<CapsuleCollider2D>();

        filtroPiso.SetNormalAngle(45f, 135f);
        filtroPiso.useTriggers = false;

        if (animador == null)
        {
            animador = GetComponentInChildren<Animator>();
        }

        if (animador == null)
        {
            Debug.LogError("Asigna el Animator del dibujo del huevo.", this);
            enabled = false;
        }
    }

    private void OnEnable()
    {
        tieneLecturaAnterior = false;
        estabaEnPiso = false;
        tiempoAterrizaje = 0f;
    }

    private void Update()
    {
        if (!cuerpo.simulated)
        {
            animador.SetInteger(Estado, 0);
            tieneLecturaAnterior = false;
            tiempoAterrizaje = 0f;
            return;
        }

        Vector2 velocidad = cuerpo.linearVelocity;
        bool enPiso = capsula.IsTouching(filtroPiso);

        if (tieneLecturaAnterior && enPiso && !estabaEnPiso)
        {
            tiempoAterrizaje = 0.24f;
        }

        int estadoActual;

        if (movimiento != null && movimiento.ImpulsoActivo)
        {
            estadoActual = 2;
            tiempoAterrizaje = 0f;
        }
        else if (!enPiso)
        {
            estadoActual = velocidad.y > 0.1f ? 3 : 4;
            tiempoAterrizaje = 0f;
        }
        else if (tiempoAterrizaje > 0f)
        {
            estadoActual = 5;
        }
        else if (Mathf.Abs(velocidad.x) < 0.05f)
        {
            estadoActual = 0;
        }
        else
        {
            estadoActual = 1;
        }

        animador.SetInteger(Estado, estadoActual);

        tiempoAterrizaje = Mathf.Max(
            0f,
            tiempoAterrizaje - Time.deltaTime
        );

        estabaEnPiso = enPiso;
        tieneLecturaAnterior = true;
    }
}