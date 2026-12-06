using ATodaCascara.Arte;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
#endif

[DefaultExecutionOrder(-9500)]
public sealed class MenuPausaV10 : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private GameObject acceso;
    [SerializeField] private Button reanudar;

    public static bool EstaPausado { get; private set; }
    private static int ultimoCierre = -1;
    public static bool BloqueaControles => EstaPausado || Time.frameCount == ultimoCierre;

    private MovimientoHuevo jugador;
    private bool tutorial;
    private bool navegando;
    private int frameDePausa;
    private float escalaAnterior;
    private GameObject seleccionAnterior;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ReiniciarEstado()
    {
        EstaPausado = false;
        ultimoCierre = -1;
        SceneManager.sceneLoaded -= AlCargarEscena;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Preparar()
    {
        SceneManager.sceneLoaded += AlCargarEscena;
    }

    private static void AlCargarEscena(Scene escena, LoadSceneMode modo)
    {
        if (modo != LoadSceneMode.Single)
            return;

        string nombre = escena.name;
        if (nombre != "Tutorial" && nombre != "Cocina_Prototipo" && nombre != "Establo")
            return;

        var prefab = Resources.Load<GameObject>("PausaV10");
        if (prefab == null)
        {
            Debug.LogError("Falta el prefab Resources/PausaV10.");
            return;
        }

        Instantiate(prefab);
    }

    private void Awake()
    {
        tutorial = gameObject.scene.name == "Tutorial";
        jugador = FindFirstObjectByType<MovimientoHuevo>(FindObjectsInactive.Include);
        PrepararEventSystem();
    }

    private static void PrepararEventSystem()
    {
        EventSystem eventos = EventSystem.current;
        if (!eventos)
            eventos = FindFirstObjectByType<EventSystem>();
        if (!eventos)
            eventos = new GameObject("EventSystem", typeof(EventSystem)).GetComponent<EventSystem>();

#if ENABLE_INPUT_SYSTEM
        if (eventos.TryGetComponent<StandaloneInputModule>(out var antiguo))
            antiguo.enabled = false;
        if (!eventos.TryGetComponent<InputSystemUIInputModule>(out var modulo))
            modulo = eventos.gameObject.AddComponent<InputSystemUIInputModule>();
        if (!modulo.actionsAsset)
            modulo.AssignDefaultActions();
#else
        // Las escenas V9 usan Input System. Admite también proyectos configurados en modo clásico.
        foreach (BaseInputModule otro in eventos.GetComponents<BaseInputModule>())
            if (!(otro is StandaloneInputModule))
                otro.enabled = false;
        if (!eventos.TryGetComponent<StandaloneInputModule>(out var modulo))
            modulo = eventos.gameObject.AddComponent<StandaloneInputModule>();
#endif
        modulo.enabled = true;
    }

    private bool PuedeAbrir()
    {
        return !navegando && !LluviaDeHuevos.EnCurso &&
            (tutorial || (jugador && jugador.gameObject.activeInHierarchy));
    }

    private void Update()
    {
        bool ofrecer = !EstaPausado && PuedeAbrir();
        if (acceso.activeSelf != ofrecer)
            acceso.SetActive(ofrecer);
#if ENABLE_INPUT_SYSTEM
        bool pulsada = Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
#else
        bool pulsada = Input.GetKeyDown(KeyCode.Escape);
#endif
        if (!pulsada)
            return;
        if (EstaPausado)
            Reanudar();
        else
            Abrir();
    }

    public void Abrir()
    {
        if (EstaPausado || !PuedeAbrir())
            return;

        seleccionAnterior = EventSystem.current ? EventSystem.current.currentSelectedGameObject : null;
        if (seleccionAnterior && seleccionAnterior.transform.IsChildOf(transform))
            seleccionAnterior = null;
        frameDePausa = Time.frameCount;
        escalaAnterior = Time.timeScale;
        EstaPausado = true;
        Time.timeScale = 0f;
        AudioHuevoV10.Pausa(true);
        acceso.SetActive(false);
        panel.SetActive(true);
        reanudar.Select();
    }

    public void Reanudar()
    {
        if (!EstaPausado || navegando || frameDePausa == Time.frameCount)
            return;

        Cerrar(false);
        acceso.SetActive(true);
        if (EventSystem.current)
            EventSystem.current.SetSelectedGameObject(seleccionAnterior);
    }

    public void Reiniciar()
    {
        Navegar(gameObject.scene.name);
    }

    public void IrAlMenu()
    {
        Navegar("MenuPrincipal");
    }

    private void Navegar(string destino)
    {
        if (!EstaPausado || navegando || frameDePausa == Time.frameCount)
            return;

        if (!Application.CanStreamedLevelBeLoaded(destino))
        {
            Debug.LogError("Activa la escena " + destino + " en la lista de escenas.", this);
            return;
        }
        navegando = true;
        Cerrar(true);
        SceneManager.LoadScene(destino, LoadSceneMode.Single);
    }

    private void Cerrar(bool cambioDeEscena)
    {
        EstaPausado = false;
        ultimoCierre = Time.frameCount;
        Time.timeScale = cambioDeEscena ? 1f : escalaAnterior;
        AudioHuevoV10.Pausa(false);
        panel.SetActive(false);
    }

    private void OnDisable()
    {
        if (EstaPausado)
            Cerrar(true);
    }
}
