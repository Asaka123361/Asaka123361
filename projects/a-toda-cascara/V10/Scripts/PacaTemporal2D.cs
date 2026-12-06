using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer), typeof(BoxCollider2D))]
public class PacaTemporal2D : MonoBehaviour
{
    [SerializeField] private SpriteRenderer[] tramosDeHeno;
    [SerializeField] private Sprite[] ruptura;

    private SpriteRenderer dibujo;
    private BoxCollider2D caja;
    private bool enCurso;

    private void Awake()
    {
        dibujo = GetComponent<SpriteRenderer>();
        caja = GetComponent<BoxCollider2D>();
    }

    private void OnCollisionEnter2D(Collision2D choque)
    {
        if (!isActiveAndEnabled || enCurso)
        {
            return;
        }

        Collider2D otro = choque.collider;
        MovimientoHuevo huevo = otro.GetComponentInParent<MovimientoHuevo>();

        if (huevo == null)
        {
            return;
        }

        // Activa la paca cuando los pies del huevo llegan a la cara superior.
        if (otro.bounds.min.y < caja.bounds.max.y - 0.12f)
        {
            return;
        }

        enCurso = true;
        AudioHuevoV10.Cerca("Paca_Aviso",transform.position);
        StartCoroutine(Desaparecer());
    }

    private IEnumerator Desaparecer()
    {
        // La caja aguanta 0.9 s mientras el heno empieza a deshacerse.
        for (int i = 0; i < 6; i++)
        {
            if (TieneArte)
            {
                foreach (SpriteRenderer tramo in tramosDeHeno)
                    if (tramo != null) tramo.sprite = ruptura[i];
            }
            else
            {
                dibujo.enabled = (i % 2) != 0;
            }
            yield return new WaitForSeconds(0.15f);
        }

        AudioHuevoV10.Cerca("Paca_Romper",transform.position);
        caja.enabled = false;
        MostrarHeno(false);
        yield return new WaitForSeconds(2f);
        AudioHuevoV10.Cerca("Paca_Volver",transform.position);
        MostrarHeno(true);
        caja.enabled = true;
        enCurso = false;
    }

    private bool TieneArte => tramosDeHeno != null && tramosDeHeno.Length > 0 &&
                              ruptura != null && ruptura.Length == 6;

    private void MostrarHeno(bool visible)
    {
        if (!TieneArte)
        {
            if (dibujo != null) dibujo.enabled = visible;
            return;
        }
        foreach (SpriteRenderer tramo in tramosDeHeno)
        {
            if (tramo == null) continue;
            tramo.enabled = visible;
            if (visible) tramo.sprite = ruptura[0];
        }
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        enCurso = false;

        MostrarHeno(true);

        if (caja != null)
            caja.enabled = true;
    }
}