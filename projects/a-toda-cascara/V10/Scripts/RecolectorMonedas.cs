using TMPro;
using UnityEngine;

[DisallowMultipleComponent]
public class RecolectorMonedas : MonoBehaviour
{
    [SerializeField] private Transform grupoMonedas;
    [SerializeField] private TMP_Text textoMonedas;

    [SerializeField] private Transform grupoPuntos;
    [SerializeField] private TMP_Text textoPuntos;

    private int recogidas;
    private int puntaje;

    private void Start()
    {
        ReiniciarIntento();
    }

    private void OnTriggerEnter2D(Collider2D otro)
    {
        if (!isActiveAndEnabled || !otro.isTrigger || !otro.gameObject.activeInHierarchy)
        {
            return;
        }

        if (grupoPuntos != null && otro.transform.parent == grupoPuntos &&
            otro.TryGetComponent<ObjetoPuntuacion>(out var objeto))
        {
            objeto.gameObject.SetActive(false);
            puntaje += objeto.Valor;
            ActualizarTexto();
            AudioHuevoV10.Puntos(objeto.Valor > 0);
            return;
        }

        GameObject moneda = otro.gameObject;

        if (grupoMonedas == null || moneda.transform.parent != grupoMonedas)
        {
            return;
        }

        if (TryGetComponent<ATodaCascara.Arte.EfectosDelHuevo>(out var efectos))
        {
            efectos.RecogerMoneda(moneda.transform.position);
        }

        moneda.SetActive(false);
        recogidas++;
        AudioHuevoV10.Sonar(recogidas == grupoMonedas.childCount ? "Monedas_Todas" :
            recogidas % 2 == 1 ? "Moneda_01" : "Moneda_02");
        ActualizarTexto();
    }

    public void ReiniciarIntento()
    {
        recogidas = 0;
        puntaje = 0;
        ReactivarObjetos(grupoMonedas);
        ReactivarObjetos(grupoPuntos);
        ActualizarTexto();
    }

    private static void ReactivarObjetos(Transform grupo)
    {
        if (grupo == null) return;
        foreach (Transform objeto in grupo)
        {
            objeto.gameObject.SetActive(true);
        }
    }

    private void ActualizarTexto()
    {
        if (textoPuntos != null)
        {
            textoPuntos.text = $"Puntos {puntaje}";
        }

        if (textoMonedas != null && grupoMonedas != null)
        {
            textoMonedas.text = $"Monedas {recogidas}/{grupoMonedas.childCount}";
        }
    }
}