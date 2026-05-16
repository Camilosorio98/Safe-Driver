using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [Header("Paneles UI")]
    public GameObject panelOpciones;
    public GameObject panelLogin;
    public GameObject panelIntro; // El PanelIntro siempre activo, controlado por CanvasGroup

    [Header("Configuración de Sonido")]
    public Slider sliderVolumen;

    private CanvasGroup introCanvasGroup;

    private void Start()
    {
        if (panelOpciones != null)
            panelOpciones.SetActive(false);

        if (panelLogin != null)
            panelLogin.SetActive(false);

        // Obtener el CanvasGroup del PanelIntro
        if (panelIntro != null)
        {
            introCanvasGroup = panelIntro.GetComponent<CanvasGroup>();

            // Asegurarse que el panel esté activo pero invisible al inicio
            panelIntro.SetActive(true);
            OcultarIntro();
        }

        if (sliderVolumen != null)
        {
            sliderVolumen.value = PlayerPrefs.GetFloat("VolumenGeneral", 1f);
            AudioListener.volume = sliderVolumen.value;
        }
    }

    // Oculta el panel visualmente sin desactivarlo
    void OcultarIntro()
    {
        if (introCanvasGroup == null) return;
        introCanvasGroup.alpha = 0f;
        introCanvasGroup.interactable = false;
        introCanvasGroup.blocksRaycasts = false;
    }

    // Muestra el panel visualmente
    void MostrarIntro()
    {
        if (introCanvasGroup == null) return;
        introCanvasGroup.alpha = 1f;
        introCanvasGroup.interactable = true;
        introCanvasGroup.blocksRaycasts = true;
    }

    // =====================================
    // FUNCIONES DEL MENÚ PRINCIPAL
    // =====================================

    // Se asigna al botón JUGAR
    public void EmpezarJuego()
    {
        MostrarIntro();
    }

    // Se asigna al botón ¡A JUGAR! dentro del panel intro
    public void ConfirmarJuego()
    {
        SceneManager.LoadScene("stage");
    }

    // Se asigna al botón VOLVER dentro del panel intro
    public void CerrarIntro()
    {
        OcultarIntro();
    }

    // Se asigna al botón SALIR
    public void SalirDelJuego()
    {
        Debug.Log("Saliendo del juego...");
        Application.Quit();
    }

    // =====================================
    // FUNCIONES DEL MENÚ DE OPCIONES
    // =====================================

    public void AbrirOpciones()
    {
        panelOpciones.SetActive(true);
    }

    public void CerrarOpciones()
    {
        panelOpciones.SetActive(false);
    }

    public void CambiarVolumen(float valor)
    {
        AudioListener.volume = valor;
        PlayerPrefs.SetFloat("VolumenGeneral", valor);
        PlayerPrefs.Save();
    }

    // =====================================
    // FUNCIONES DEL MENÚ DE LOGIN (SOMEE)
    // =====================================

    public void AbrirLogin()
    {
        panelLogin.SetActive(true);
    }

    public void CerrarLogin()
    {
        panelLogin.SetActive(false);
    }
}