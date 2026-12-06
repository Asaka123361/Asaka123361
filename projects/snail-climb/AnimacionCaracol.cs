using UnityEngine;

// Añadir al mismo GameObject que tiene los cuatro componentes del caracol.
// El Animator Controller debe tener un parámetro Bool llamado Moviendo.
[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody2D), typeof(SpriteRenderer), typeof(Animator))]
public class AnimacionCaracol : MonoBehaviour
{
    [SerializeField, Min(0.001f)] private float umbralMovimiento = 0.01f;

    private static readonly int MoviendoId = Animator.StringToHash("Moviendo");

    private Rigidbody2D cuerpo;
    private SpriteRenderer imagen;
    private Animator animador;
    private EscaladaCaracol escalada;
    private EntradaCaracol entrada;

    private void Awake()
    {
        cuerpo = GetComponent<Rigidbody2D>();
        imagen = GetComponent<SpriteRenderer>();
        animador = GetComponent<Animator>();
        escalada = GetComponent<EscaladaCaracol>();
        entrada = GetComponent<EntradaCaracol>();
    }

    private void Update()
    {
        Vector2 velocidad = cuerpo.linearVelocity;

        bool caminando = Mathf.Abs(velocidad.x) > umbralMovimiento;
        bool trepando = escalada != null && escalada.isActiveAndEnabled &&
            escalada.SinGravedad && Mathf.Abs(velocidad.y) > umbralMovimiento;

        if (animador.runtimeAnimatorController != null)
        {
            animador.SetBool(MoviendoId, caminando || trepando);
        }

        // Al avanzar automáticamente sobre una cima, mira hacia el avance.
        // Si está detenido, puede mirar hacia la tecla horizontal que pulses.
        float direccionX = caminando
            ? velocidad.x
            : (entrada != null ? entrada.Direccion.x : 0f);

        if (Mathf.Abs(direccionX) > umbralMovimiento)
        {
            // Los dibujos originales de esta hoja miran hacia la derecha.
            imagen.flipX = direccionX < 0f;
        }
    }

    private void OnDisable()
    {
        if (animador != null && animador.runtimeAnimatorController != null)
        {
            animador.SetBool(MoviendoId, false);
        }
    }
}
