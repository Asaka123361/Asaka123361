using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class PisotonAlterno2D : MonoBehaviour
{
    [SerializeField] private SpriteRenderer aviso;
    [SerializeField] private bool segundoTurno;

    [SerializeField] private SpriteRenderer dibujoPezuna;
    [SerializeField] private Sprite[] posesPezuna;
    [SerializeField] private Vector3[] anclajesPezuna;

    private int poseAnterior = -1;
    private const float DuracionCiclo = 4f;
    private const float InicioBajada = 0.8f;
    private const float Impacto = 1.1f;
    private const float InicioSubida = 1.5f;
    private const float FinSubida = 2f;

    private Rigidbody2D cuerpo;
    private Vector2 arriba;
    private Vector2 abajo;
    private float tiempo;

    private void Awake()
    {
        cuerpo = GetComponent<Rigidbody2D>();
        BoxCollider2D casco = GetComponent<BoxCollider2D>();

        arriba = cuerpo.position;
        float alturaSuelo = transform.parent.position.y;
        float recorrido = Mathf.Max(0f, casco.bounds.min.y - alturaSuelo);
        abajo = arriba + Vector2.down * recorrido;

        tiempo = segundoTurno ? DuracionCiclo / 2f : 0f;

        if (aviso != null)
            aviso.enabled = tiempo < InicioBajada;
    }

    private void FixedUpdate()
    {
        float anterior = tiempo;
        tiempo = Mathf.Repeat(tiempo + Time.fixedDeltaTime, DuracionCiclo);
        if (anterior == 0f || tiempo < anterior)
            AudioHuevoV10.Cerca("Aviso_Cencerro", abajo);
        if (anterior < Impacto && tiempo >= Impacto)
            AudioHuevoV10.Cerca(segundoTurno ? "Pisoton_02" : "Pisoton_01", abajo);

        if (aviso != null)
            aviso.enabled = tiempo < InicioBajada;

        ActualizarPezuna();

        if (tiempo < InicioSubida)
        {
            float bajada = Mathf.InverseLerp(InicioBajada, Impacto, tiempo);
            cuerpo.MovePosition(Vector2.Lerp(arriba, abajo, bajada));
        }
        else
        {
            float subida = Mathf.InverseLerp(InicioSubida, FinSubida, tiempo);
            cuerpo.MovePosition(Vector2.Lerp(abajo, arriba, subida));
        }
    }

    // Cada pose conserva la suela alineada con el borde de la caja física.
    private void ActualizarPezuna()
    {
        if (dibujoPezuna == null || posesPezuna == null || posesPezuna.Length != 6 ||
            anclajesPezuna == null || anclajesPezuna.Length != 6)
            return;

        int pose = 0;
        if (tiempo >= 0.60f && tiempo < InicioBajada) pose = 1;
        else if (tiempo >= InicioBajada && tiempo < Impacto) pose = 2;
        else if (tiempo >= Impacto && tiempo < Impacto + 0.14f) pose = 3;
        else if (tiempo >= Impacto + 0.14f && tiempo < InicioSubida) pose = 4;
        else if (tiempo >= InicioSubida && tiempo < FinSubida) pose = 5;

        if (pose == poseAnterior) return;
        poseAnterior = pose;
        dibujoPezuna.sprite = posesPezuna[pose];
        dibujoPezuna.transform.localPosition = anclajesPezuna[pose];
    }

    private void OnDisable()
    {
        if (aviso != null)
            aviso.enabled = false;
    }
}