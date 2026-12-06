using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Coloca este script en el mismo objeto que tiene el componente Button.
// Conserva en On Click() la funcion que suma puntos.
// Quita de On Click() las llamadas anteriores a Inflar() o Mover().
[RequireComponent(typeof(Button))]
[DisallowMultipleComponent]
public class InflarTeto : MonoBehaviour, IPointerClickHandler
{
    private Button boton;

    private void Awake()
    {
        boton = GetComponent<Button>();
    }

    public void OnPointerClick(PointerEventData evento)
    {
        // El Button de Unity ya procesa el clic izquierdo.
        // Aqui agregamos el derecho para ejecutar las mismas acciones una vez.
        if (evento.button != PointerEventData.InputButton.Right ||
            !isActiveAndEnabled || boton == null ||
            !boton.IsActive() || !boton.IsInteractable())
        {
            return;
        }

        boton.onClick.Invoke();
    }

    // Si la partida termina sin cambiar de escena, llama a este metodo.
    public void Finalizar()
    {
        if (boton == null)
        {
            boton = GetComponent<Button>();
        }

        if (boton != null)
        {
            boton.interactable = false;
        }
    }
}
