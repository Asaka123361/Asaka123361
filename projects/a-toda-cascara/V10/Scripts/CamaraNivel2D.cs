using UnityEngine;

[DisallowMultipleComponent]
public class CamaraNivel2D : MonoBehaviour
{
    [SerializeField] private Transform huevo;

    [SerializeField, Min(0.01f)]
    private float suavizado = 0.12f;

    [SerializeField] private float adelanto = 3f;
    [SerializeField] private float alturaExtra = 1.2f;

    [SerializeField]
    private Vector2 limiteMinimo = new Vector2(-6f, -2f);

    [SerializeField]
    private Vector2 limiteMaximo = new Vector2(110f, 20f);

    private Rigidbody2D cuerpoHuevo;
    private Vector3 velocidad;
    private Vector3 ultimaPosicionHuevo;
    private float direccion = 1f;

    private void Start()
    {
        if (huevo != null)
            cuerpoHuevo = huevo.GetComponentInParent<Rigidbody2D>();

        Centrar();
    }

    private void LateUpdate()
    {
        if (huevo == null ||
            !huevo.gameObject.activeInHierarchy ||
            Time.deltaTime <= 0f)
        {
            return;
        }

        if (cuerpoHuevo != null &&
            Mathf.Abs(cuerpoHuevo.linearVelocity.x) > 0.2f)
        {
            direccion = Mathf.Sign(cuerpoHuevo.linearVelocity.x);
        }

        Vector3 destino = CalcularDestino();

        bool cambioBrusco =
            Vector3.Distance(
                huevo.position,
                ultimaPosicionHuevo
            ) > 6f;

        bool camaraLejos =
            Vector3.Distance(transform.position, destino) > 12f;

        if (cambioBrusco || camaraLejos)
        {
            transform.position = destino;
            velocidad = Vector3.zero;
        }
        else
        {
            transform.position = Vector3.SmoothDamp(
                transform.position,
                destino,
                ref velocidad,
                suavizado,
                Mathf.Infinity,
                Time.deltaTime
            );
        }

        ultimaPosicionHuevo = huevo.position;
    }

    public void Centrar()
    {
        if (huevo == null)
            return;

        direccion = 1f;
        velocidad = Vector3.zero;
        transform.position = CalcularDestino();
        ultimaPosicionHuevo = huevo.position;
    }

    private Vector3 CalcularDestino()
    {
        float x = Mathf.Clamp(
            huevo.position.x + adelanto * direccion,
            limiteMinimo.x,
            limiteMaximo.x
        );

        float y = Mathf.Clamp(
            huevo.position.y + alturaExtra,
            limiteMinimo.y,
            limiteMaximo.y
        );

        return new Vector3(x, y, transform.position.z);
    }
}