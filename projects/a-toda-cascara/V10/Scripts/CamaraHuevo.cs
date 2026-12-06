using UnityEngine;

public class CamaraHuevo : MonoBehaviour
{
    [SerializeField] private Transform huevo;
    [SerializeField] private float adelanto = 3f;
    [SerializeField] private float tiempoSuavizado = 0.12f;
    [SerializeField] private float limiteIzquierdo = -1f;
    [SerializeField] private float limiteDerecho = 12.5f;

    private Vector3 posicionAnteriorHuevo;
    private float velocidadCamara;
    private bool primerEncuadre = true;

    private void LateUpdate()
    {
        if (huevo == null || !huevo.gameObject.activeInHierarchy)
        {
            return;
        }

        Vector3 posicionHuevo = huevo.position;
        Vector3 posicionCamara = transform.position;
        float destinoX = Mathf.Clamp(
            posicionHuevo.x + adelanto,
            limiteIzquierdo,
            limiteDerecho
        );

        bool reaparecio = Vector3.Distance(posicionHuevo, posicionAnteriorHuevo) > 4f;
        if (primerEncuadre || reaparecio)
        {
            posicionCamara.x = destinoX;
            velocidadCamara = 0f;
            primerEncuadre = false;
        }
        else if (Time.deltaTime > 0f)
        {
            posicionCamara.x = Mathf.SmoothDamp(
                posicionCamara.x,
                destinoX,
                ref velocidadCamara,
                tiempoSuavizado
            );
        }

        transform.position = posicionCamara;
        posicionAnteriorHuevo = posicionHuevo;
    }
}