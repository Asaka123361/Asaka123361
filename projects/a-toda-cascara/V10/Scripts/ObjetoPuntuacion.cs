using UnityEngine;

[DisallowMultipleComponent]
public class ObjetoPuntuacion : MonoBehaviour
{
    [SerializeField] private int valor = 10;

    public int Valor => valor;
}
