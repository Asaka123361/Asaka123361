using UnityEngine;
using ATodaCascara.Arte;

public class VolverMenu : MonoBehaviour
{
    public void Regresar()
    {
        LluviaDeHuevos.CargarDesde(this, "MenuPrincipal");
    }
}