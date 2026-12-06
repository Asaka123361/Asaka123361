using System;
using System.Collections.Generic;
using ATodaCascara.AudioJuego;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[DefaultExecutionOrder(-200)]
public sealed class AudioHuevoV10 : MonoBehaviour
{
    [Serializable]
    private struct Sonido
    {
        public AudioClip clip;
        [Range(0f, 1f)] public float ganancia;
    }

    [SerializeField] private Sonido[] sonidos;
    [SerializeField] private FondoSonoroV8 menu, tutorial, cocina, establo;
    private static AudioHuevoV10 activo;
    private readonly Dictionary<string, Sonido> banco = new Dictionary<string, Sonido>();
    private readonly Dictionary<string, float> ultimaVez = new Dictionary<string, float>();
    private readonly AudioSource[] voces = new AudioSource[3];
    private AudioSource interfaz, rodar, patrulla;
    private FondoSonoroV8 fondo;
    private MoscaPatrulla2D[] enemigos = Array.Empty<MoscaPatrulla2D>();
    private Transform huevo;
    private float siguienteEscucha;
    private bool enEscena, esEstablo, mostrandoFinal;
    private int voz;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Reiniciar() { activo = null; AudioListener.pause = false; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Instalar()
    {
        if (activo) return;
        var plantilla = Resources.Load<GameObject>("AudioHuevoV10");
        if (plantilla) Instantiate(plantilla);
    }

    private void Awake()
    {
        if (activo && activo != this) { Destroy(gameObject); return; }
        activo = this;
        DontDestroyOnLoad(gameObject);
        foreach (var entrada in sonidos)
            if (entrada.clip) banco[entrada.clip.name] = entrada;
        for (int i = 0; i < voces.Length; i++) voces[i] = NuevoCanal(false);
        interfaz = NuevoCanal(false);
        interfaz.ignoreListenerPause = true;
        rodar = NuevoCanal(true);
        patrulla = NuevoCanal(true);
        SceneManager.sceneLoaded += AlCargar;
    }

    private AudioSource NuevoCanal(bool bucle)
    {
        var fuente = gameObject.AddComponent<AudioSource>();
        fuente.playOnAwake = false;
        fuente.loop = bucle;
        fuente.spatialBlend = 0f;
        fuente.dopplerLevel = 0f;
        return fuente;
    }

    private void AlCargar(Scene escena, LoadSceneMode modo)
    {
        if (modo == LoadSceneMode.Additive) return;
        AudioListener.pause = false;
        ultimaVez.Clear();
        foreach (var v in voces) v.Stop();
        patrulla.Stop();
        rodar.Stop();
        esEstablo = escena.name == "Establo";
        FondoSonoroV8 plantilla = esEstablo ? establo : escena.name == "MenuPrincipal" ? menu :
            escena.name == "Tutorial" ? tutorial : escena.name == "Cocina_Prototipo" ? cocina : null;
        enEscena = plantilla;
        mostrandoFinal = false;
        if (!enEscena) return;
        // Respeta una instancia que el usuario ya haya colocado en esta escena.
        fondo = FindFirstObjectByType<FondoSonoroV8>();
        if (!fondo) fondo = Instantiate(plantilla);
        var jugador = FindFirstObjectByType<MovimientoHuevo>(FindObjectsInactive.Include);
        huevo = jugador ? jugador.transform : null;
        enemigos = FindObjectsByType<MoscaPatrulla2D>(FindObjectsSortMode.None);
        foreach (var boton in FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (boton.GetComponentInParent<MenuPausaV10>(true)) continue;
            var nombre = boton.name;
            boton.onClick.AddListener(() => Clic(nombre));
        }
        siguienteEscucha = 0f;
    }

    public static void UI(string nombre) { if (activo) activo.Reproducir(nombre, 1f, true); }
    public static void Sonar(string nombre) { if (activo) activo.Reproducir(nombre, 1f, false); }
    public static void Cerca(string nombre, Vector3 posicion)
    {
        if (!activo || !activo.huevo || !activo.huevo.gameObject.activeInHierarchy) return;
        float distancia = Vector2.Distance(posicion, activo.huevo.position);
        if (distancia < 11f) activo.Reproducir(nombre, Mathf.InverseLerp(11f, 2f, distancia), false);
    }

    private void Reproducir(string nombre, float volumen, bool esUI)
    {
        if (!enEscena || volumen <= 0.01f || (!esUI && AudioListener.pause) ||
            !banco.TryGetValue(nombre, out var entrada)) return;
        float ahora = Time.unscaledTime;
        if (ultimaVez.TryGetValue(nombre,out float ultima) && ahora - ultima < .065f) return;
        ultimaVez[nombre] = ahora;
        var canal = interfaz;
        if (!esUI)
        {
            // Prefiere un canal libre antes de reemplazar el más antiguo.
            for (int i = 0; i < voces.Length; i++)
            {
                int j = (voz + i) % voces.Length;
                if (!voces[j].isPlaying) { voz = j; break; }
            }
            canal = voces[voz];
            voz = (voz + 1) % voces.Length;
        }
        canal.clip = entrada.clip;
        canal.volume = entrada.ganancia * volumen;
        canal.Play();
    }

    private void Bucle(AudioSource canal, string clave, float volumen)
    {
        if (volumen < .02f || !banco.TryGetValue(clave,out var entrada))
        {
            if (canal.isPlaying) canal.Stop();
            return;
        }
        canal.volume = entrada.ganancia * volumen;
        if (canal.clip == entrada.clip && canal.isPlaying) return;
        canal.clip = entrada.clip;
        canal.Play();
    }

    public static void Rodar(float velocidad, bool tocandoPiso)
    {
        if (!activo || !activo.enEscena || AudioListener.pause) return;
        string material = activo.esEstablo ? "Rodar_Heno_Loop" : "Rodar_Ceramica_Loop";
        activo.Bucle(activo.rodar, material, tocandoPiso ? Mathf.InverseLerp(.65f, 10f, velocidad) : 0f);
    }

    private void Update()
    {
        if (!enEscena || AudioListener.pause || Time.unscaledTime < siguienteEscucha) return;
        siguienteEscucha = Time.unscaledTime + .12f;
        string clip = "";
        float distancia = 8f;
        if (huevo && huevo.gameObject.activeInHierarchy && !mostrandoFinal)
        {
            foreach (var enemigo in enemigos)
            {
                if (!enemigo || !enemigo.isActiveAndEnabled) continue;
                float d = Vector2.Distance(huevo.position, enemigo.transform.position);
                if (d >= distancia) continue;
                distancia = d;
                clip = enemigo.name.StartsWith("Cerdo", StringComparison.OrdinalIgnoreCase) ? "Patrulla_Loop" :
                       enemigo.name.StartsWith("Cuervo", StringComparison.OrdinalIgnoreCase) ? "Vuelo_Loop" : "Zumbido_Loop";
            }
        }
        else rodar.Stop();
        Bucle(patrulla, clip, Mathf.InverseLerp(8f, 2f, distancia));
    }

    public static void Aterrizar() { Sonar(activo && activo.esEstablo ? "Aterrizar_Heno" : "Aterrizar_Ceramica"); }
    public static void Puntos(bool positivo) { Sonar(positivo ? "Podio_Tercero" : "Bloqueado"); }
    public static void AlertaPersecucion() { Sonar("Cruce"); }
    public static void Pausa(bool pausado)
    {
        if (AudioListener.pause == pausado) return;
        AudioListener.pause = pausado;
        UI(pausado ? "Abrir_Panel" : "Cerrar_Panel");
    }

    public static void Resultado(bool pollito)
    {
        if (!activo || activo.mostrandoFinal) return;
        activo.mostrandoFinal = true;
        Sonar(pollito ? "Eclosion" : "Olla_Salpicadura");
        if (activo.fondo && activo.banco.TryGetValue(pollito ? "09_Final_Pollito" : "08_Final_Huevo_Cocido",out var cancion))
            activo.fondo.TocarFinal(cancion.clip);
    }

    private void Clic(string nombre)
    {
        string baja = nombre.ToLowerInvariant();
        if (baja.Contains("pausa") || baja.Contains("continuar") || baja.Contains("reanudar")) return;
        if (baja == "botontiempos" || baja == "botonvolvertiempos")
        {
            bool entra = baja == "botontiempos";
            UI(entra ? "Tabla_Abrir" : "Regresar");
            if (!fondo) return;
            if (entra && banco.TryGetValue("07_Resultados_Podio_Loop",out var musica)) fondo.CambiarFondo(musica.clip);
            else fondo.VolverAlFondo();
        }
        else if (baja.Contains("tiempos")) UI("Tabla_Pestana");
        else if (baja == "return" || baja.Contains("volver") || baja.Contains("regresar")) UI("Regresar");
        else if (baja == "play" || baja == "botonaspectos") UI("Abrir_Panel");
        else if (baja.Contains("dorado")) UI("Aspecto_Dorado");
        else if (baja.Contains("original")) UI("Aspecto_Original");
        else if (baja == "exit" || baja == "salir") UI("Salir");
        else if (baja == "cocina" || baja == "establo") UI("Seleccion_Nivel");
        else if (baja.Contains("newgame") || baja.Contains("nueva")) UI("Nueva_Partida");
        else UI("Confirmar");
    }

    private void OnDestroy()
    {
        if (activo != this) return;
        SceneManager.sceneLoaded -= AlCargar;
        activo = null;
        AudioListener.pause = false;
    }
}
