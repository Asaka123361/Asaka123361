using UnityEngine;

[DefaultExecutionOrder(-1000)]
[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class DañoPataVaca : MonoBehaviour
{
    private Rigidbody2D cuerpo;
    private BoxCollider2D colliderPata;
    private float alturaAntesDelPaso;

    private void Awake()
    {
        cuerpo = GetComponent<Rigidbody2D>();
        colliderPata = GetComponent<BoxCollider2D>();
        alturaAntesDelPaso = cuerpo.position.y;
    }

    private void FixedUpdate()
    {
        alturaAntesDelPaso = cuerpo.position.y;
    }

    private void OnCollisionEnter2D(Collision2D choque)
    {
        RevisarGolpe(choque);
    }

    private void OnCollisionStay2D(Collision2D choque)
    {
        RevisarGolpe(choque);
    }

    private void RevisarGolpe(Collision2D choque)
    {
        if (!isActiveAndEnabled)
            return;

        bool estaBajando =
            cuerpo.position.y < alturaAntesDelPaso - 0.0001f;

        if (!estaBajando)
            return;

        MovimientoHuevo huevo =
            choque.collider.GetComponentInParent<MovimientoHuevo>();

        if (huevo == null || !huevo.isActiveAndEnabled)
            return;

        bool estaDebajo =
            choque.collider.bounds.center.y <=
            colliderPata.bounds.min.y + 0.2f;

        if (estaDebajo)
        {
            AudioHuevoV10.Sonar("Aplastado");
            huevo.Reaparecer();
        }
    }
}