using TMPro;
using UnityEngine;

public class CronometroNivel : MonoBehaviour
{
    [SerializeField] private TMP_Text textoTiempo;

    public static CronometroNivel Instancia { get; private set; }

    public float TiempoActual => tiempo;

    private float tiempo;
    private bool contando;
    private int ultimoFrameDeFallo = -1;

    private void Awake()
    {
        Instancia = this;
    }

    private void Start()
    {
        Reiniciar();
    }

    private void Update()
    {
        if (!contando)
            return;

        tiempo += Time.deltaTime;
        ActualizarTexto();
    }

    private void OnDestroy()
    {
        if (Instancia == this)
            Instancia = null;
    }

    public void Reiniciar()
    {
        tiempo = 0f;
        contando = true;
        ActualizarTexto();
    }

    public void Detener()
    {
        contando = false;
    }

    public void RegistrarFallo()
    {
        if (!contando || ultimoFrameDeFallo == Time.frameCount)
            return;

        ultimoFrameDeFallo = Time.frameCount;

        GuardarIntento(false);
        Reiniciar();
    }

    public void Completar()
    {
        if (!contando)
            return;

        contando = false;
        GuardarIntento(true);
    }

    private void GuardarIntento(bool completado)
    {
        string claveNivel = "ATC_" + gameObject.scene.name;

        int numero =
            PlayerPrefs.GetInt(claveNivel + "_Intentos", 0) + 1;

        PlayerPrefs.SetFloat(
            claveNivel + "_Tiempo_" + numero,
            tiempo
        );

        PlayerPrefs.SetInt(
            claveNivel + "_Completado_" + numero,
            completado ? 1 : 0
        );

        PlayerPrefs.SetInt(
            claveNivel + "_Intentos",
            numero
        );

        PlayerPrefs.Save();

        string resultado = completado ? "Completado" : "Fallido";

        Debug.Log(
            $"Intento {numero} guardado: {resultado}, {tiempo:F2} s."
        );
    }

    private void ActualizarTexto()
    {
        if (textoTiempo == null)
            return;

        int totalCentesimas = Mathf.FloorToInt(tiempo * 100f);

        int minutos = totalCentesimas / 6000;
        int segundos = (totalCentesimas / 100) % 60;
        int centesimas = totalCentesimas % 100;

        textoTiempo.text =
            $"{minutos:00}:{segundos:00}.{centesimas:00}";
    }
}