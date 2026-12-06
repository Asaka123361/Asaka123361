using System.Collections;
using UnityEngine;

namespace ATodaCascara.Arte
{
    /// <summary>Un efecto visual se reproduce completo al activarlo y puede reutilizarse.</summary>
    [RequireComponent(typeof(Animator), typeof(SpriteRenderer))]
    public sealed class OcultarAlTerminar : MonoBehaviour
    {
        [SerializeField] string estado;
        [SerializeField] Sprite primero;
        Animator anim;
        SpriteRenderer dibujo;
        int hashEstado;

        void Awake()
        {
            anim = GetComponent<Animator>();
            dibujo = GetComponent<SpriteRenderer>();
            hashEstado = Animator.StringToHash("Base Layer." + estado);
        }

        void OnEnable()
        {
            if (primero != null) dibujo.sprite = primero;
            StartCoroutine(UnaVez());
        }

        IEnumerator UnaVez()
        {
            while (!anim.isInitialized)
            {
                if (!anim.enabled || !anim.runtimeAnimatorController) yield break;
                yield return null;
            }
            if (!anim.HasState(0, hashEstado)) yield break;
            anim.Play(hashEstado, 0, 0f);
            yield return null;
            while (anim.isActiveAndEnabled)
            {
                var actual = anim.GetCurrentAnimatorStateInfo(0);
                if (actual.fullPathHash == hashEstado && actual.normalizedTime >= 1f)
                {
                    gameObject.SetActive(false);
                    yield break;
                }
                yield return null;
            }
        }

        void OnDisable() { StopAllCoroutines(); }
    }
}
