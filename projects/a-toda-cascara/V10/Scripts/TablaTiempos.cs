using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TablaTiempos : MonoBehaviour
{
    [SerializeField] private GameObject panelMenu;
    [SerializeField] private TMP_Text tituloTiempos;
    [SerializeField] private TMP_Text mejoresTiempos;
    [SerializeField] private TMP_Text segundoTiempo;
    [SerializeField] private TMP_Text tercerTiempo;
    [SerializeField] private TMP_Text historialIntentos;
    [SerializeField] private ScrollRect scrollHistorial;

    private void OnEnable()
    {
        MostrarCocina();
    }

    public void Abrir()
    {
        if (panelMenu != null)
            panelMenu.SetActive(false);

        gameObject.SetActive(true);
    }

    public void VolverAlMenu()
    {
        if (panelMenu != null)
            panelMenu.SetActive(true);

        gameObject.SetActive(false);
    }

    public void MostrarCocina()
    {
        Mostrar("Cocina_Prototipo", "COCINA");
    }

    public void MostrarEstablo()
    {
        Mostrar("Establo", "ESTABLO");
    }

    private void Mostrar(string escena, string nombre)
    {
        if (tituloTiempos == null ||
            mejoresTiempos == null ||
            historialIntentos == null)
        {
            Debug.LogWarning(
                "Asigna los tres textos de TablaTiempos en el Inspector.",
                this
            );

            return;
        }

        bool tableroIlustrado = segundoTiempo != null && tercerTiempo != null;
        tituloTiempos.text = tableroIlustrado ? nombre : "TIEMPOS - " + nombre;

        string claveNivel = "ATC_" + escena;
        int cantidad = PlayerPrefs.GetInt(claveNivel + "_Intentos", 0);

        List<float> mejores = new List<float>();
        StringBuilder historial = new StringBuilder();

        for (int numero = cantidad; numero >= 1; numero--)
        {
            string claveTiempo = claveNivel + "_Tiempo_" + numero;

            if (!PlayerPrefs.HasKey(claveTiempo))
                continue;

            float tiempo = PlayerPrefs.GetFloat(claveTiempo);

            bool completado = PlayerPrefs.GetInt(
                claveNivel + "_Completado_" + numero, 0
            ) == 1;

            if (completado)
                mejores.Add(tiempo);

            string resultado = completado ? "Completado" : "Fallido";

            historial.AppendLine(
                $"Intento {numero}  |  {Formatear(tiempo)}  |  {resultado}"
            );
        }

        historialIntentos.text = historial.Length > 0
            ? historial.ToString().TrimEnd()
            : "Todavía no hay intentos guardados en este nivel.";

        mejores.Sort();

        string[] podio = new string[3];

        for (int i = 0; i < podio.Length; i++)
        {
            string tiempoMostrar = i < mejores.Count
                ? Formatear(mejores[i])
                : "--:--.--";

            podio[i] = tableroIlustrado ? tiempoMostrar : $"{i + 1}. {tiempoMostrar}";
        }

        if (tableroIlustrado)
        {
            mejoresTiempos.text = podio[0];
            segundoTiempo.text = podio[1];
            tercerTiempo.text = podio[2];
        }
        else
        {
            mejoresTiempos.text = string.Join("\n", podio);
        }

        Canvas.ForceUpdateCanvases();

        if (scrollHistorial != null)
        {
            scrollHistorial.StopMovement();
            scrollHistorial.verticalNormalizedPosition = 1f;
        }
    }

    private static string Formatear(float tiempo)
    {
        int totalCentesimas = Mathf.FloorToInt(tiempo * 100f);

        int minutos = totalCentesimas / 6000;
        int segundos = (totalCentesimas / 100) % 60;
        int centesimas = totalCentesimas % 100;

        return $"{minutos:00}:{segundos:00}.{centesimas:00}";
    }
}