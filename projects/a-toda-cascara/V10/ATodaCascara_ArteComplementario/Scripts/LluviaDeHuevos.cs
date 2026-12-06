using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ATodaCascara.Arte
{
    /// <summary>Visual reutilizable. Solo carga una escena si llamas a CambiarEscena.</summary>
    public sealed class LluviaDeHuevos : MonoBehaviour
    {
        [SerializeField] Sprite[] fotogramas;
        [SerializeField, Range(4f, 30f)] float cuadrosPorSegundo = 12f;

        static LluviaDeHuevos enCurso;
        public static bool EnCurso => enCurso != null;
        static readonly Vector2[] Centros =
        {
            new Vector2(.16f,.73f), new Vector2(.68f,.26f), new Vector2(.89f,.76f),
            new Vector2(.36f,.24f), new Vector2(.51f,.63f), new Vector2(.07f,.18f),
            new Vector2(.29f,.95f), new Vector2(.92f,.17f), new Vector2(.72f,.97f)
        };

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ReiniciarAlEntrar() { enCurso = null; }

        // Estos métodos también aparecen en Button > On Click.
        [ContextMenu("Probar lluvia (en Play)")]
        public void VistaPrevia() { Iniciar(null); }

        public void CambiarEscena(string destino)
        {
            if (string.IsNullOrWhiteSpace(destino) || !Application.CanStreamedLevelBeLoaded(destino))
            {
                Debug.LogWarning("Revisa el nombre de la escena y actívala en la lista de escenas: " + destino, this);
                return;
            }
            Iniciar(destino);
        }

        public static AsyncOperation CargarDesde(Component origen, string destino)
        {
            if (enCurso != null) return null;
            if (origen.TryGetComponent<LluviaDeHuevos>(out var lluvia) && lluvia.Iniciar(destino))
                return null;
            return SceneManager.LoadSceneAsync(destino, LoadSceneMode.Single);
        }

        bool Iniciar(string destino)
        {
            if (!Application.isPlaying || enCurso != null) return false;
            if (fotogramas == null || fotogramas.Length < 2 || Array.Exists(fotogramas, f => f == null))
            {
                Debug.LogWarning("Faltan sprites en el prefab de la lluvia de huevos.", this);
                return false;
            }
            // Solo persiste el telón temporal: el objeto del nivel sigue su ciclo normal.
            var portador = new GameObject("Lluvia de huevos (en curso)");
            DontDestroyOnLoad(portador);
            var efecto = portador.AddComponent<LluviaDeHuevos>();
            efecto.fotogramas = fotogramas;
            efecto.cuadrosPorSegundo = Mathf.Clamp(cuadrosPorSegundo, 4f, 30f);
            enCurso = efecto;
            efecto.StartCoroutine(efecto.Reproducir(destino));
            return true;
        }

        static Image Capa(string nombre, Transform padre)
        {
            var go = new GameObject(nombre, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(padre, false);
            return go.GetComponent<Image>();
        }

        IEnumerator Reproducir(string destino)
        {
            AudioHuevoV10.Sonar("Lluvia_Estrellados");
            var go = new GameObject("Telón", typeof(RectTransform), typeof(Canvas), typeof(CanvasGroup), typeof(GraphicRaycaster));
            go.transform.SetParent(transform, false);
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 32760;
            var grupo = go.GetComponent<CanvasGroup>();
            var cobertura = Capa("Cobertura crema", go.transform);
            var fondo = new Color(1f, .925f, .77f, 0f);
            cobertura.color = fondo;
            var pantalla = cobertura.rectTransform;
            pantalla.anchorMin = Vector2.zero;
            pantalla.anchorMax = Vector2.one;
            pantalla.offsetMin = pantalla.offsetMax = Vector2.zero;
            var huevos = new Image[Centros.Length];
            for (int i = 0; i < huevos.Length; i++)
            {
                var huevo = huevos[i] = Capa("Huevo " + (i+1), go.transform);
                huevo.preserveAspect = true;
                huevo.raycastTarget = false;
                huevo.enabled = false;
                huevo.rectTransform.anchorMin = huevo.rectTransform.anchorMax = Centros[i];
                huevo.rectTransform.localRotation = Quaternion.Euler(0, 0, i % 2 == 0 ? 14f-i : -10f-i);
            }
            Canvas.ForceUpdateCanvases();
            const float intervalo = .062f, vuelo = .30f;
            float fin = (huevos.Length-1)*intervalo + vuelo + (fotogramas.Length-1)/cuadrosPorSegundo + .07f;
            for (float t = 0f;; t += Time.unscaledDeltaTime)
            {
                var area = pantalla.rect.size;
                float lado = Mathf.Max(area.x*.60f, area.y*.93f);
                for (int i = 0; i < huevos.Length; i++)
                {
                    float local = t-i*intervalo;
                    if (local < 0) continue;
                    var huevo = huevos[i];
                    huevo.enabled = true;
                    float u = Mathf.Clamp01(local/vuelo);
                    var pos = new Vector2((i%2==0 ? -1f : 1f)*(1f-u)*area.x*.08f,
                        (1f-u*u)*area.y*1.3f);
                    var rt = huevo.rectTransform;
                    rt.anchoredPosition = pos;
                    rt.sizeDelta = Vector2.one * lado * Mathf.Lerp(.58f, 1f, u);
                    // El huevo entero viaja primero; al contacto empieza la rotura.
                    int cuadro = local < vuelo ? 0 : Mathf.Clamp(1+(int)((local-vuelo)*cuadrosPorSegundo), 1, fotogramas.Length-1);
                    if (huevo.sprite != fotogramas[cuadro]) huevo.sprite = fotogramas[cuadro];
                }
                // La capa sólida impide que queden esquinas descubiertas durante la carga.
                fondo.a = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(fin*.32f, fin*.90f, t));
                cobertura.color = fondo;
                if (t >= fin) break;
                yield return null;
            }
            yield return null;
            if (destino != null)
            {
                AsyncOperation carga = null;
                try { carga = SceneManager.LoadSceneAsync(destino, LoadSceneMode.Single); }
                catch (Exception e) { Debug.LogError("No se pudo abrir " + destino + ": " + e.Message, this); }
                if (carga != null) yield return carga;
                yield return null;
            }
            yield return new WaitForSecondsRealtime(.10f);
            AudioHuevoV10.Sonar("Revelar_Escena");
            const float salida = .33f;
            for (float t = 0f; t < salida; t += Time.unscaledDeltaTime)
            {
                grupo.alpha = 1f-Mathf.SmoothStep(0f,1f,t/salida);
                yield return null;
            }
            grupo.alpha = 0f;
            Destroy(gameObject);
        }

        void OnDestroy() { if (enCurso == this) enCurso = null; }
    }
}
