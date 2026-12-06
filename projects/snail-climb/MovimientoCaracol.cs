using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(EntradaCaracol), typeof(DetectorParedesCaracol), typeof(EscaladaCaracol))]
public class MovimientoCaracol : MonoBehaviour
{
    // Conservamos el nombre Speed para mantener el valor del script anterior.
    [SerializeField, Min(0.001f)] private float Speed = 5f;

    private Rigidbody2D cuerpo;
    private EntradaCaracol entrada;
    private DetectorParedesCaracol detector;
    private EscaladaCaracol escalada;
    private float gravedadOriginal;
    private bool sinGravedadAnterior;

    private void Awake()
    {
        cuerpo = GetComponent<Rigidbody2D>();
        entrada = GetComponent<EntradaCaracol>();
        detector = GetComponent<DetectorParedesCaracol>();
        escalada = GetComponent<EscaladaCaracol>();
        gravedadOriginal = cuerpo.gravityScale;

        if (entrada == null || detector == null || escalada == null)
        {
            Debug.LogError(
                "Añade EntradaCaracol, DetectorParedesCaracol y EscaladaCaracol al mismo objeto del caracol.",
                this
            );
            enabled = false;
        }
    }

    private void FixedUpdate()
    {
        Vector2 direccion = entrada.Direccion;
        Vector2 velocidad;
        bool sinGravedad;

        if (detector.isActiveAndEnabled && escalada.isActiveAndEnabled)
        {
            detector.ActualizarDeteccion(escalada.NecesitaDetectarParedes(direccion));
            velocidad = escalada.CalcularVelocidad(
                direccion, detector, Speed, cuerpo.linearVelocity.y
            );
            sinGravedad = escalada.SinGravedad;
        }
        else
        {
            // Si desactivas la escalada o su detector, conserva caminar y caer.
            escalada.ReiniciarEstado();
            float velocidadY = sinGravedadAnterior ? 0f : cuerpo.linearVelocity.y;
            velocidad = new Vector2(direccion.x * Speed, velocidadY);
            sinGravedad = false;
        }

        // Este es el único componente que aplica el movimiento al Rigidbody2D.
        cuerpo.gravityScale = sinGravedad ? 0f : gravedadOriginal;
        cuerpo.linearVelocity = velocidad;
        sinGravedadAnterior = sinGravedad;
    }

    private void OnDisable()
    {
        if (cuerpo != null)
        {
            cuerpo.gravityScale = gravedadOriginal;

            if (sinGravedadAnterior)
            {
                cuerpo.linearVelocity = new Vector2(cuerpo.linearVelocity.x, 0f);
            }
        }

        if (escalada != null)
        {
            escalada.ReiniciarEstado();
        }
        sinGravedadAnterior = false;
    }
}
