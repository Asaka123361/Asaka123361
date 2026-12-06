using ATodaCascara.Arte;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class SalidaCocina : MonoBehaviour
{
    private const string EscenaEstablo = "Establo";

    [SerializeField] private GameObject mensajeSalida;

    private bool cargandoEscena;

    private void Awake()
    {
        if (mensajeSalida != null)
        {
            mensajeSalida.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D otro)
    {
        MovimientoHuevo huevo = otro.GetComponentInParent<MovimientoHuevo>();

        if (huevo == null || cargandoEscena)
        {
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(EscenaEstablo))
        {
            Debug.LogError("Agrega y marca la escena Establo en Scene List.", this);
            return;
        }

        cargandoEscena = true;
        AudioHuevoV10.Sonar("12_Jingle_Ventana");

        if (CronometroNivel.Instancia != null)
        {
            CronometroNivel.Instancia.Completar();
        }

        if (mensajeSalida != null)
        {
            mensajeSalida.SetActive(true);
        }

        huevo.gameObject.SetActive(false);
        StartCoroutine(CargarEstablo());
    }

    private IEnumerator CargarEstablo()
    {
        yield return new WaitForSecondsRealtime(1f);
        LluviaDeHuevos.CargarDesde(this, EscenaEstablo);
    }
}