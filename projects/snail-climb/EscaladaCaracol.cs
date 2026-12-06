using UnityEngine;

[DisallowMultipleComponent]
public class EscaladaCaracol : MonoBehaviour
{
    [SerializeField, Min(0.001f)] private float velocidadTrepar = 2f;
    [SerializeField, Min(0f)] private float margenCima = 0.1f;
    [SerializeField, Min(0.001f)] private float separacionCima = 0.04f;

    private bool trepando;
    private bool pasandoCima;
    private int direccionCima;
    private float alturaCima;
    private float centroCimaX;

    public bool SinGravedad { get; private set; }

    public bool NecesitaDetectarParedes(Vector2 entrada)
    {
        // Durante el paso de la cima usamos el objetivo ya calculado.
        return !pasandoCima || QuiereCancelarCima(entrada);
    }

    public Vector2 CalcularVelocidad(
        Vector2 entrada,
        DetectorParedesCaracol detector,
        float velocidadCaminar,
        float velocidadVerticalActual
    )
    {
        if (pasandoCima)
        {
            if (QuiereCancelarCima(entrada))
            {
                pasandoCima = false;
            }
            else
            {
                return CalcularPasoCima(detector.Limites, entrada, velocidadCaminar);
            }
        }

        Collider2D derecha = detector.ParedDerecha;
        Collider2D izquierda = detector.ParedIzquierda;

        if (derecha != null && IniciarPasoCima(derecha, 1, detector.Limites, entrada))
        {
            return CalcularPasoCima(detector.Limites, entrada, velocidadCaminar);
        }
        if (izquierda != null && IniciarPasoCima(izquierda, -1, detector.Limites, entrada))
        {
            return CalcularPasoCima(detector.Limites, entrada, velocidadCaminar);
        }

        float velocidadX = entrada.x * velocidadCaminar;

        // Permite apartarse de una pared, pero evita empujar hacia su interior.
        if ((derecha != null && velocidadX > 0f) ||
            (izquierda != null && velocidadX < 0f))
        {
            velocidadX = 0f;
        }

        if (derecha != null || izquierda != null)
        {
            SinGravedad = true;
            trepando = true;
            return new Vector2(velocidadX, entrada.y * velocidadTrepar);
        }

        SinGravedad = false;

        // Al dejar la pared cancelamos la velocidad vertical de trepar.
        float velocidadY = trepando ? 0f : velocidadVerticalActual;
        trepando = false;
        return new Vector2(velocidadX, velocidadY);
    }

    private bool QuiereCancelarCima(Vector2 entrada)
    {
        return entrada.x * direccionCima < 0f || entrada.y < 0f;
    }

    private bool IniciarPasoCima(
        Collider2D pared,
        int direccion,
        Bounds limites,
        Vector2 entrada
    )
    {
        Bounds limitesPared = pared.bounds;
        bool cercaDeCima = limites.min.y >= limitesPared.max.y - margenCima;
        bool quiereContinuar = entrada.y > 0f || entrada.x * direccion > 0f;
        bool quiereApartarse = entrada.x * direccion < 0f || entrada.y < 0f;

        if (!cercaDeCima || !quiereContinuar || quiereApartarse)
        {
            return false;
        }

        direccionCima = direccion;
        alturaCima = limitesPared.max.y + separacionCima;

        // El centro de una pared estrecha también sirve como punto de apoyo.
        centroCimaX = direccion > 0
            ? Mathf.Min(
                limitesPared.min.x + limites.extents.x + separacionCima,
                limitesPared.center.x
            )
            : Mathf.Max(
                limitesPared.max.x - limites.extents.x - separacionCima,
                limitesPared.center.x
            );

        pasandoCima = true;
        trepando = true;
        return true;
    }

    private Vector2 CalcularPasoCima(
        Bounds limites,
        Vector2 entrada,
        float velocidadCaminar
    )
    {
        SinGravedad = true;

        // Primero eleva los pies por encima del borde.
        float faltaSubir = alturaCima - limites.min.y;
        if (faltaSubir > 0.005f)
        {
            float velocidadY = Mathf.Min(
                velocidadTrepar, faltaSubir / Time.fixedDeltaTime
            );
            return new Vector2(0f, velocidadY);
        }

        // Después avanza hasta el punto de apoyo calculado.
        float faltaAvanzar = centroCimaX - limites.center.x;
        if (Mathf.Abs(faltaAvanzar) > 0.005f)
        {
            float velocidadX = Mathf.Sign(faltaAvanzar) * Mathf.Min(
                velocidadCaminar, Mathf.Abs(faltaAvanzar) / Time.fixedDeltaTime
            );
            return new Vector2(velocidadX, 0f);
        }

        ReiniciarEstado();
        return new Vector2(entrada.x * velocidadCaminar, 0f);
    }

    public void ReiniciarEstado()
    {
        trepando = false;
        pasandoCima = false;
        SinGravedad = false;
    }

    private void OnDisable()
    {
        ReiniciarEstado();
    }
}
