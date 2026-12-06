using UnityEngine;
using UnityEngine.EventSystems;
using ATodaCascara.Arte;

public class MenuPrincipal : MonoBehaviour
{
    [SerializeField] private GameObject panelMenu;
    [SerializeField] private GameObject panelNiveles;

    private AsyncOperation carga;

    private void Start()
    {
        MostrarNiveles(false);

        if (EventSystem.current != null)
        {
            EventSystem.current.sendNavigationEvents = false;
        }
    }

    public void MostrarNiveles(bool mostrar)
    {
        if (panelMenu == null || panelNiveles == null)
        {
            Debug.LogError("Asigna Panel Menu y Panel Niveles en el Inspector.", this);
            return;
        }

        panelMenu.SetActive(!mostrar);
        panelNiveles.SetActive(mostrar);
    }

    public void CargarNivel(string escena)
    {
        if (carga != null)
        {
            return;
        }

        if (string.IsNullOrEmpty(escena) || !Application.CanStreamedLevelBeLoaded(escena))
        {
            Debug.LogError($"Revisa el nombre «{escena}» y agrégalo a Scene List.", this);
            return;
        }

        carga = LluviaDeHuevos.CargarDesde(this, escena);
    }

    public void Salir()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void NuevaPartidaConTutorial()
    {
        int progreso = PlayerPrefs.GetInt(IntroTutorial.ClaveProgreso, 0);
        bool completo = progreso >= IntroTutorial.TutorialCompleto;

        CargarNivel(completo ? "Cocina_Prototipo" : "Tutorial");
    }
}