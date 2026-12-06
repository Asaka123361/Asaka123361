using UnityEngine;
using ATodaCascara.Arte;

public class SalidaTutorial : MonoBehaviour
{
    private bool saliendo;

    private void OnTriggerEnter2D(Collider2D otro)
    {
        MovimientoHuevo huevo =
            otro.GetComponentInParent<MovimientoHuevo>();

        if (saliendo || huevo == null)
        {
            return;
        }

        saliendo = true;
        AudioHuevoV10.Sonar("11_Jingle_Tutorial");

        PlayerPrefs.SetInt(
            IntroTutorial.ClaveProgreso,
            IntroTutorial.TutorialCompleto
        );

        PlayerPrefs.Save();
        LluviaDeHuevos.CargarDesde(this, "Cocina_Prototipo");
    }
}