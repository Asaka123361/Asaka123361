using System.Collections;
using TMPro;
using UnityEngine;

public class IntroTutorial : MonoBehaviour
{
    public const string ClaveProgreso = "ATodaCascara.ProgresoTutorial";
    public const int TutorialCompleto = 2;

    [SerializeField] private GameObject huevoJugador;
    [SerializeField] private SpriteRenderer dibujoJugador;
    [SerializeField] private Camera camara;

    [SerializeField] private GameObject escenarioIntro;
    [SerializeField] private SpriteRenderer huevoIntro;
    [SerializeField] private Transform canasta;
    [SerializeField] private Transform pataGato;

    [SerializeField] private Animator animacionPata;
    [SerializeField] private Animator animacionBandera;
    [SerializeField] private RuntimeAnimatorController banderaAlViento;
    [SerializeField] private GameObject logoIntro;

    [SerializeField] private TMP_Text textoIntro;
    [SerializeField] private TMP_Text textoTutorial;
    [SerializeField] private GameObject fondoIndicacion;

    [SerializeField, TextArea]
    private string credito = "";

    [SerializeField] private bool repetirIntroParaPruebas;

    private readonly Vector3 desfaseCamara = new Vector3(3f, 2f, -10f);

    private MovimientoHuevo movimiento;
    private bool jugando;

    private IEnumerator Start()
    {
        Time.timeScale = 1f;

        movimiento = huevoJugador.GetComponent<MovimientoHuevo>();

        Vector3 llegadaHuevo = dibujoJugador.transform.position;
        Quaternion giroFinal = dibujoJugador.transform.rotation;
        Vector3 camaraFinal = huevoJugador.transform.position + desfaseCamara;
        Vector3 camaraInicial = new Vector3(-5f, 18f, -10f);

        huevoIntro.sprite = dibujoJugador.sprite;
        huevoIntro.color = dibujoJugador.color;
        huevoIntro.transform.localScale = dibujoJugador.transform.lossyScale;

        huevoJugador.SetActive(false);
        MostrarIndicacion(false);
        textoIntro.enabled = false;
        camara.transform.position = camaraInicial;

        int progreso = PlayerPrefs.GetInt(ClaveProgreso, 0);

        if (progreso >= 1 && !repetirIntroParaPruebas)
        {
            EntregarControl();
            yield break;
        }

        float tiempo = 0f;

        while (tiempo < 8f)
        {
            tiempo += Time.deltaTime;

            float entradaPata = Mathf.SmoothStep(
                0f, 1f, Mathf.InverseLerp(0.8f, 1.4f, tiempo));

            float empuje = Mathf.SmoothStep(
                0f, 1f, Mathf.InverseLerp(1.4f, 2.2f, tiempo));

            float caida = Mathf.InverseLerp(2.2f, 6.2f, tiempo);

            float bajadaRampa = Mathf.SmoothStep(
                0f, 1f, Mathf.InverseLerp(6.2f, 7.2f, tiempo));

            float llegada = Mathf.SmoothStep(
                0f, 1f, Mathf.InverseLerp(7.2f, 7.6f, tiempo));

            // La extensión alcanza el borde justo al comenzar el empuje.
            if (tiempo >= 1.22f && animacionPata && !animacionPata.enabled)
            {
                animacionPata.speed = 0.65f;
                animacionPata.enabled = true;
            }

            pataGato.position = new Vector3(
                -9.5f + 2.1f * entradaPata + 2.7f * empuje,
                19.25f,
                0f
            );

            canasta.position = new Vector3(
                -5.2f + 2.7f * empuje + 3f * caida,
                18.7f - 24f * caida * caida,
                0f
            );

            canasta.rotation = Quaternion.Euler(
                0f, 0f, -25f * empuje - 180f * caida);

            Vector3 salidaCanasta = new Vector3(
                -5.2f + 2.7f * empuje, 19.35f, 0f);

            Vector3 posicionHuevo = Vector3.Lerp(
                salidaCanasta,
                new Vector3(-2.3f, 4.05f, 0f),
                caida * caida
            );

            posicionHuevo = Vector3.Lerp(
                posicionHuevo,
                new Vector3(2.7f, llegadaHuevo.y, 0f),
                bajadaRampa
            );

            huevoIntro.transform.position = Vector3.Lerp(
                posicionHuevo, llegadaHuevo, llegada);

            huevoIntro.transform.rotation = giroFinal * Quaternion.Euler(
                0f,
                0f,
                -1080f * caida - 360f * bajadaRampa - 360f * llegada
            );

            float seguir = Mathf.SmoothStep(
                0f, 1f, Mathf.InverseLerp(2.2f, 3f, tiempo));

            Vector3 seguimiento = Vector3.Lerp(
                huevoIntro.transform.position + desfaseCamara,
                camaraFinal,
                llegada
            );

            camara.transform.position = Vector3.Lerp(
                camaraInicial, seguimiento, seguir);

            bool mostrarTarjeta = tiempo >= 2.5f && tiempo < 6.6f;
            bool mostrarTitulo = mostrarTarjeta &&
                (tiempo >= 4.8f || string.IsNullOrWhiteSpace(credito));
            textoIntro.enabled = mostrarTarjeta && (!mostrarTitulo || !logoIntro);
            textoIntro.text = mostrarTitulo ? "A TODA\nCÁSCARA" : credito;
            if (logoIntro && logoIntro.activeSelf != mostrarTitulo)
            {
                logoIntro.SetActive(mostrarTitulo);
            }

            yield return null;
        }

        EntregarControl();
    }

    public void EntregarControl()
    {
        huevoIntro.gameObject.SetActive(false);
        escenarioIntro.SetActive(false);

        huevoJugador.SetActive(true);
        jugando = true;
        if (animacionBandera && !animacionBandera.enabled)
        {
            StartCoroutine(LevantarBandera());
        }

        textoIntro.gameObject.SetActive(false);
        MostrarIndicacion(true);

        camara.transform.position =
            huevoJugador.transform.position + desfaseCamara;

        if (PlayerPrefs.GetInt(ClaveProgreso, 0) < 1)
        {
            PlayerPrefs.SetInt(ClaveProgreso, 1);
            PlayerPrefs.Save();
        }
    }

    private IEnumerator LevantarBandera()
    {
        animacionBandera.enabled = true;
        if (!banderaAlViento || !animacionBandera.runtimeAnimatorController)
        {
            yield break;
        }

        // El destello de activación da paso al bucle de la bandera.
        yield return null;
        yield return new WaitUntil(() =>
            animacionBandera.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f);
        animacionBandera.runtimeAnimatorController = banderaAlViento;
    }

    private void MostrarIndicacion(bool visible)
    {
        if (fondoIndicacion != null)
            fondoIndicacion.SetActive(visible);
        textoTutorial.gameObject.SetActive(visible);
    }

    private void LateUpdate()
    {
        if (!jugando)
        {
            return;
        }

        if (huevoJugador.transform.position.y < -4f)
        {
            movimiento.Reaparecer();
        }

        Vector3 posicion = huevoJugador.transform.position;
        camara.transform.position = posicion + desfaseCamara;

        if (posicion.x < 8f)
        {
            textoTutorial.text = "A / D o flechas para moverte";
        }
        else if (posicion.x < 21f)
        {
            textoTutorial.text = "Mantén Shift para acelerar";
        }
        else
        {
            textoTutorial.text = "Espacio para saltar";
        }
    }
}