using System.Collections;
using UnityEngine;

namespace ATodaCascara.AudioJuego
{
    [DisallowMultipleComponent]
    public sealed class FondoSonoroV8 : MonoBehaviour
    {
        [SerializeField] private AudioClip musica;
        [SerializeField] private AudioClip ambiente;
        [SerializeField] private AudioClip mezclaIntro;
        [Tooltip("En la V8 se detecta EscenarioIntro de la misma escena. También puedes asignarlo aquí.")]
        [SerializeField] private GameObject escenarioIntro;
        [SerializeField, Range(0f, 1f)] private float volumenMusica = 0.56f;
        [SerializeField, Range(0f, 1f)] private float volumenAmbiente = 0.50f;
        [SerializeField, Range(0f, 1f)] private float volumenIntro = 0.82f;

        private AudioSource canalMusica;
        private AudioSource canalAmbiente;

        private void Awake()
        {
            canalMusica = CrearCanal(24);
            canalAmbiente = CrearCanal(100);
        }

        private AudioSource CrearCanal(int prioridad)
        {
            AudioSource canal = gameObject.AddComponent<AudioSource>();
            canal.playOnAwake = false;
            canal.spatialBlend = 0f;
            canal.priority = prioridad;
            return canal;
        }

        private void OnEnable()
        {
            StartCoroutine(Iniciar());
        }

        private IEnumerator Iniciar()
        {
            Reproducir(canalAmbiente, ambiente, volumenAmbiente, true);
            if (mezclaIntro != null)
            {
                // IntroTutorial decide en Start si muestra u omite la cinemática.
                yield return null;
                GameObject decorado = escenarioIntro != null ? escenarioIntro : BuscarDecorado();
                if (decorado != null && decorado.activeInHierarchy)
                {
                    Reproducir(canalMusica, mezclaIntro, volumenIntro, false);
                    while (decorado != null && decorado.activeInHierarchy)
                    {
                        yield return null;
                    }
                }
            }
            Reproducir(canalMusica, musica, volumenMusica, true);
        }

        private GameObject BuscarDecorado()
        {
            foreach (GameObject raiz in gameObject.scene.GetRootGameObjects())
            {
                foreach (Transform hijo in raiz.GetComponentsInChildren<Transform>(true))
                {
                    if (hijo.name == "EscenarioIntro")
                    {
                        return hijo.gameObject;
                    }
                }
            }
            return null;
        }

        private static void Reproducir(AudioSource canal, AudioClip clip, float volumen, bool bucle)
        {
            canal.Stop();
            canal.clip = clip;
            if (clip == null)
            {
                return;
            }
            canal.volume = volumen;
            canal.loop = bucle;
            canal.Play();
        }

        public void CambiarFondo(AudioClip clip)
        {
            if (isActiveAndEnabled && clip != null)
                Reproducir(canalMusica, clip, volumenMusica, true);
        }

        public void VolverAlFondo()
        {
            CambiarFondo(musica);
        }

        public void TocarFinal(AudioClip clip)
        {
            if (isActiveAndEnabled && clip != null)
                Reproducir(canalMusica, clip, volumenIntro, false);
        }

        private void OnDisable()
        {
            StopAllCoroutines();
            if (canalMusica != null) canalMusica.Stop();
            if (canalAmbiente != null) canalAmbiente.Stop();
        }
    }
}
