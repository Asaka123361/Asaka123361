using ATodaCascara.Arte;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

[RequireComponent(typeof(Rigidbody2D), typeof(CapsuleCollider2D))]
public class MovimientoHuevo : MonoBehaviour
{
    [SerializeField] private float velocidadMaxima = 8f;
    [SerializeField] private float aceleracion = 55f;
    [SerializeField] private float velocidadSalto = 10f;

    [Header("Rodada")]
    [SerializeField] private float velocidadRodada = 14f;
    [SerializeField] private float aceleracionRodada = 50f;
    [SerializeField] private float frenadoRodada = 8f;
    [SerializeField] private Transform spriteHuevo;

    [Header("Reinicio")]
    [SerializeField] private float alturaDeCaida = -4f;

    private EfectosDelHuevo efectos;
    private float tiempoEnElAire;
    private Rigidbody2D cuerpo;
    private CapsuleCollider2D capsula;
    private ContactFilter2D filtroPiso;
    private Quaternion rotacionInicialSprite = Quaternion.identity;
    private Vector2 posicionInicial;
    private float posicionAnteriorX;
    private float direccion;
    private bool saltoPendiente;
    private bool rodarPresionado;
    private bool rodando;

    public bool ImpulsoActivo => isActiveAndEnabled && rodando;

    private void Awake()
    {
        efectos = GetComponent<EfectosDelHuevo>();
        cuerpo = GetComponent<Rigidbody2D>();
        capsula = GetComponent<CapsuleCollider2D>();
        posicionInicial = cuerpo.position;

        // La normal de un piso plano apunta hacia arriba, a 90 grados.
        filtroPiso.SetNormalAngle(45f, 135f);
        filtroPiso.useTriggers = false;

        posicionAnteriorX = posicionInicial.x;
        if (spriteHuevo != null)
        {
            rotacionInicialSprite = spriteHuevo.localRotation;
        }
    }

    private void Update()
    {
        if (Time.timeScale <= 0f || MenuPausaV10.BloqueaControles)
        {
            direccion = 0f;
            rodarPresionado = false;
            saltoPendiente = false;
            return;
        }

#if ENABLE_INPUT_SYSTEM
        Keyboard teclado = Keyboard.current;
        if (teclado == null)
        {
            direccion = 0f;
            rodarPresionado = false;
            return;
        }

        bool izquierda = teclado.aKey.isPressed || teclado.leftArrowKey.isPressed;
        bool derecha = teclado.dKey.isPressed || teclado.rightArrowKey.isPressed;
        bool salto = teclado.spaceKey.wasPressedThisFrame;
        rodarPresionado = teclado.shiftKey.isPressed;
#else
        bool izquierda = Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow);
        bool derecha = Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow);
        bool salto = Input.GetKeyDown(KeyCode.Space);
        rodarPresionado = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
#endif

        direccion = (derecha ? 1f : 0f) - (izquierda ? 1f : 0f);

        // Guarda la pulsación hasta el siguiente paso de física.
        if (salto)
        {
            saltoPendiente = true;
        }
    }

    private void FixedUpdate()
    {
        if (cuerpo.position.y <= alturaDeCaida)
        {
            AudioHuevoV10.Sonar("Caer_Al_Hueco");
            Reaparecer();
            return;
        }

#if UNITY_6000_0_OR_NEWER
        Vector2 velocidad = cuerpo.linearVelocity;
#else
        Vector2 velocidad = cuerpo.velocity;
#endif

        bool enPiso = capsula.IsTouching(filtroPiso);
        if (!enPiso)
        {
            tiempoEnElAire += Time.fixedDeltaTime;
        }
        if (enPiso)
        {
            if (tiempoEnElAire >= 0.12f)
            {
                AudioHuevoV10.Aterrizar();
                if (efectos != null) efectos.Aterrizar(new Vector3(capsula.bounds.center.x, capsula.bounds.min.y, transform.position.z));
            }

            tiempoEnElAire = 0f;
        }

        bool hayMovimiento = direccion != 0f || Mathf.Abs(velocidad.x) > 0.05f;
        bool quiereImpulso = rodarPresionado && hayMovimiento;
        if (quiereImpulso && !rodando && efectos != null && enPiso)
        {
            float sentido = direccion != 0f ? direccion : Mathf.Sign(velocidad.x);
            Bounds forma = capsula.bounds;
            efectos.Acelerar(new Vector3(forma.center.x - sentido * forma.extents.x,
                forma.min.y, transform.position.z), sentido < 0f);
        }
        if (quiereImpulso && !rodando) AudioHuevoV10.Sonar("Impulso_Madera");
        rodando = quiereImpulso;
        AudioHuevoV10.Rodar(Mathf.Abs(velocidad.x), enPiso && !saltoPendiente);

        // Shift cambia la velocidad, manteniendo el tamaño del huevo y su colisión.
        float limiteVelocidad = rodando ? velocidadRodada : velocidadMaxima;
        float aceleracionActual = aceleracion;
        if (rodando) aceleracionActual = direccion == 0f ? frenadoRodada : aceleracionRodada;
        velocidad.x = Mathf.MoveTowards(velocidad.x, direccion * limiteVelocidad,
            aceleracionActual * Time.fixedDeltaTime);

        if (saltoPendiente && enPiso)
        {
            AudioHuevoV10.Sonar("Salto_Madera");
            velocidad.y = velocidadSalto;
        }

        saltoPendiente = false;

#if UNITY_6000_0_OR_NEWER
        cuerpo.linearVelocity = velocidad;
#else
        cuerpo.velocity = velocidad;
#endif
    }

    private void LateUpdate()
    {
        float posicionX = transform.position.x;
        float distanciaHorizontal = posicionX - posicionAnteriorX;
        posicionAnteriorX = posicionX;

        if (spriteHuevo == null)
        {
            return;
        }

        float giro = -distanciaHorizontal * 120f;
        spriteHuevo.Rotate(0f, 0f, giro);
    }

    private void OnDisable()
    {
        direccion = 0f;
        rodando = false;
        rodarPresionado = false;
        saltoPendiente = false;
    }

    public void Reaparecer()
    {
        if (TryGetComponent<RecolectorMonedas>(out var recolector))
        {
            recolector.ReiniciarIntento();
        }
        if (CronometroNivel.Instancia != null)
        {
            CronometroNivel.Instancia.RegistrarFallo();
        }
        AudioHuevoV10.Sonar("Reaparecer_Madera");
        AudioHuevoV10.Rodar(0f,false);
        cuerpo.position = posicionInicial;
        tiempoEnElAire = 0f;
        if (efectos != null)
            efectos.Reaparecer(new Vector3(posicionInicial.x, posicionInicial.y, transform.position.z));
#if UNITY_6000_0_OR_NEWER
        cuerpo.linearVelocity = Vector2.zero;
#else
        cuerpo.velocity = Vector2.zero;
#endif
        cuerpo.angularVelocity = 0f;

        saltoPendiente = false;
        rodando = false;
        posicionAnteriorX = posicionInicial.x;

        if (spriteHuevo != null)
        {
            spriteHuevo.localRotation = rotacionInicialSprite;
        }
    }
}