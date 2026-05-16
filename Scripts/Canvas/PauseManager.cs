using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem; // Necesario para el Input System nuevo

public class PauseManager : MonoBehaviour
{
    [Header("UI de Pausa")]
    public GameObject panelPausa;

    private bool juegoPausado = false;
    private InputSystem_Actions inputActions; // La clase que generaste

    private void Awake()
    {
        // Inicializamos los controles
        inputActions = new InputSystem_Actions();

        // Nos suscribimos al botón "Quit" (que configuraste como ESCAPE)
        inputActions.Player.Quit.performed += ctx => TogglePausa();
    }

    private void OnEnable()
    {
        inputActions.Enable();
    }

    private void OnDisable()
    {
        inputActions.Disable();
    }

    private void Start()
    {
        // Asegurarnos de que el panel empiece oculto y el tiempo corra normal
        panelPausa.SetActive(false);
        Time.timeScale = 1f;
        juegoPausado = false;
    }

    // Esta función alterna entre pausar y despausar el juego
    public void TogglePausa()
    {
        juegoPausado = !juegoPausado;

        if (juegoPausado)
        {
            PausarJuego();
        }
        else
        {
            ReanudarJuego();
        }
    }

    // Funciones específicas para los botones
    public void PausarJuego()
    {
        panelPausa.SetActive(true);
        Time.timeScale = 0f; // Esto congela el tiempo del motor de físicas y Update
        juegoPausado = true;
    }

    public void ReanudarJuego()
    {
        panelPausa.SetActive(false);
        Time.timeScale = 1f; // Esto vuelve el tiempo a la normalidad
        juegoPausado = false;
    }

    public void SalirAlMenu()
    {
        // Importante: devolver el tiempo a 1 antes de cambiar de escena
        // Si no lo haces, el menú principal quedará congelado también
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}