using UnityEngine;

namespace ATodaCascara.AudioJuego
{
    [DisallowMultipleComponent]
    public sealed class EmisorDeEfectos : MonoBehaviour
    {
        [SerializeField, Range(0f, 1f)] private float volumen = 0.8f;
        [Tooltip("0 = sonido 2D. Sube este valor para un enemigo situado en el mundo.")]
        [SerializeField, Range(0f, 1f)] private float mezclaEspacial = 0f;
        private AudioSource golpes;
        private AudioSource bucle;

        private void Awake()
        {
            golpes = NuevoCanal(false);
            bucle = NuevoCanal(true);
        }

        private AudioSource NuevoCanal(bool repetir)
        {
            AudioSource canal = gameObject.AddComponent<AudioSource>();
            canal.playOnAwake = false;
            canal.loop = repetir;
            canal.spatialBlend = mezclaEspacial;
            canal.dopplerLevel = 0f;
            return canal;
        }

        // Compatible con Button.onClick y con un Animation Event con un parámetro AudioClip.
        public void Sonar(AudioClip clip)
        {
            if (isActiveAndEnabled && clip != null)
                golpes.PlayOneShot(clip, volumen);
        }

        public void IniciarBucle(AudioClip clip)
        {
            if (!isActiveAndEnabled || clip == null) return;
            if (bucle.clip == clip && bucle.isPlaying) return;
            bucle.clip = clip;
            bucle.volume = volumen;
            bucle.Play();
        }

        public void DetenerBucle()
        {
            if (bucle != null)
                bucle.Stop();
        }

        private void OnDisable()
        {
            if (golpes != null) golpes.Stop();
            DetenerBucle();
        }
    }
}
