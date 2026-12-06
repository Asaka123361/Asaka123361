using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FinalEstablo : MonoBehaviour
{
    [SerializeField] private TMP_Text mensajeFinal;
    [SerializeField] private bool esIncubadora;
    [SerializeField] private GameObject botonVolverMenu;

    [SerializeField] private Image retrato;
    [SerializeField] private Sprite[] cuadrosResultado;
    [SerializeField] private Animator animacionIncubadora;
    private bool terminado;

    private void OnTriggerEnter2D(Collider2D otro)
    {
        MovimientoHuevo huevo = otro.GetComponentInParent<MovimientoHuevo>();

        if (terminado || huevo == null || mensajeFinal == null)
        {
            return;
        }

        terminado = true;
        AudioHuevoV10.Resultado(esIncubadora);
        if (CronometroNivel.Instancia != null)
        {
            CronometroNivel.Instancia.Completar();
        }
        mensajeFinal.text = esIncubadora
            ? "¡Naciste como pollito!"
            : "¡Te convertiste en huevo cocido!";

        huevo.gameObject.SetActive(false);
        StartCoroutine(PresentarResultado());

        if (botonVolverMenu != null)
        {
            botonVolverMenu.SetActive(true);
        }
    }

    private IEnumerator PresentarResultado()
    {
        if (animacionIncubadora != null)
        {
            animacionIncubadora.enabled = true;
            animacionIncubadora.Play("Base Layer.Incubadora_Nace", 0, 0f);
        }

        if (retrato == null || cuadrosResultado == null || cuadrosResultado.Length == 0)
            yield break;

        retrato.gameObject.SetActive(true);
        float paso = esIncubadora ? 1f / 7f : 1f / 6f;
        foreach (Sprite cuadro in cuadrosResultado)
        {
            retrato.sprite = cuadro;
            yield return new WaitForSecondsRealtime(paso);
        }
    }
}
