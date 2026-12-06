using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class PataVaca : MonoBehaviour
{
    private Rigidbody2D cuerpo;
    private Vector2 posicionAbajo;
    private float tiempo;

    private void Awake()
    {
        cuerpo = GetComponent<Rigidbody2D>();
        cuerpo.bodyType = RigidbodyType2D.Kinematic;
        posicionAbajo = cuerpo.position;
    }

    private void FixedUpdate()
    {
        tiempo = Mathf.Repeat(tiempo + Time.fixedDeltaTime, 3.2f);

        float subida = Mathf.InverseLerp(1.4f, 1.75f, tiempo);
        float bajada = Mathf.InverseLerp(2.65f, 2.85f, tiempo);
        float altura = (subida - bajada) * 2.4f;

        cuerpo.MovePosition(posicionAbajo + Vector2.up * altura);
    }
}