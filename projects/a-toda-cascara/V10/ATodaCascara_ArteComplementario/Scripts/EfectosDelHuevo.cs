using System.Collections.Generic;
using UnityEngine;

namespace ATodaCascara.Arte
{
    // Presentación únicamente: el juego llama a estos métodos DESPUÉS de decidir qué ocurrió.
    [DisallowMultipleComponent]
    public sealed class EfectosDelHuevo : MonoBehaviour
    {
        [SerializeField] GameObject polvoAcelerar;
        [SerializeField] GameObject polvoAterrizar;
        [SerializeField] GameObject destelloMoneda;
        [SerializeField] GameObject reaparicion;
        readonly Dictionary<GameObject,List<GameObject>> instancias = new Dictionary<GameObject,List<GameObject>>();

        public void Acelerar(Vector3 posicion) { Acelerar(posicion, false); }
        public void Acelerar(Vector3 posicion, bool haciaLaIzquierda)
        {
            var nube = Mostrar(polvoAcelerar, posicion);
            if (nube && nube.TryGetComponent<SpriteRenderer>(out var dibujo))
                dibujo.flipX = haciaLaIzquierda;
        }
        public void Aterrizar(Vector3 posicion) { Mostrar(polvoAterrizar, posicion); }
        public void RecogerMoneda(Vector3 posicion) { Mostrar(destelloMoneda, posicion); }
        public void Reaparecer(Vector3 posicion) { Mostrar(reaparicion, posicion); }

        GameObject Mostrar(GameObject prefab, Vector3 posicion)
        {
            if (!prefab || !isActiveAndEnabled) return null;
            if (!instancias.TryGetValue(prefab,out var lista))
            {
                lista = new List<GameObject>();
                instancias.Add(prefab,lista);
            }
            for (int i = 0; i < lista.Count; i++)
            {
                var g = lista[i];
                if (g && !g.activeSelf)
                {
                    g.transform.position = posicion;
                    g.SetActive(true);
                    return g;
                }
            }
            // Queda en la escena, en el punto del evento; no sigue al huevo.
            var nueva = Instantiate(prefab,posicion,Quaternion.identity);
            lista.Add(nueva);
            return nueva;
        }

        void OnDestroy()
        {
            foreach (var lista in instancias.Values)
                foreach (var g in lista)
                    if (g) Destroy(g);
        }
    }
}
