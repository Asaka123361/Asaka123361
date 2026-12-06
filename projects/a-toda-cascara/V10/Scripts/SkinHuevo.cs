using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(SpriteRenderer))]
public class SkinHuevo : MonoBehaviour
{
    private const string ClaveSkin = "ATodaCascara.SkinHuevo";
    private const int Dorado = 1;
    private static readonly Color TinteDorado = new Color(1f, 0.80f, 0.42f, 1f);

    [SerializeField] private Image marcoOriginal;
    [SerializeField] private Image marcoDorado;
    [SerializeField] private Sprite casillaNormal;
    [SerializeField] private Sprite casillaSeleccionada;

    private SpriteRenderer dibujo;
    private Color colorOriginal;

    private void Awake()
    {
        dibujo = GetComponent<SpriteRenderer>();
        colorOriginal = dibujo.color;
        AplicarSkin(PlayerPrefs.GetInt(ClaveSkin, 0));
    }

    public void ElegirSkin(int indice)
    {
        AplicarSkin(indice);
        PlayerPrefs.SetInt(ClaveSkin, indice);
        PlayerPrefs.Save();
    }

    private void AplicarSkin(int indice)
    {
        if (marcoOriginal != null && marcoDorado != null && casillaNormal != null && casillaSeleccionada != null)
        {
            marcoOriginal.sprite = indice == Dorado ? casillaNormal : casillaSeleccionada;
            marcoDorado.sprite = indice == Dorado ? casillaSeleccionada : casillaNormal;
        }

        dibujo.color = indice == Dorado ? colorOriginal * TinteDorado : colorOriginal;
    }
}