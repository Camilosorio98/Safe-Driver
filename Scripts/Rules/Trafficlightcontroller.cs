using System.Collections;
using UnityEngine;

public class TrafficLightController : MonoBehaviour
{
    [Header("Materiales del Semáforo")]
    [SerializeField] Material materialGreenOn;
    [SerializeField] Material materialGreenOff;
    [SerializeField] Material materialYellowOn;
    [SerializeField] Material materialYellowOff;
    [SerializeField] Material materialRedOn;
    [SerializeField] Material materialRedOff;

    [Header("Luces Dinámicas")]
    [SerializeField] Light luzVerde;
    [SerializeField] Light luzAmarilla;
    [SerializeField] Light luzRoja;
    [SerializeField] float intensidadLuz = 2f;

    [Header("Tiempos")]
    [SerializeField] float tiempoVerde = 4f;
    [SerializeField] float tiempoAmarillo = 2f;
    [SerializeField] float tiempoRojo = 4f;

    [Header("Puntuación")]
    [SerializeField] int penalidadPuntos = 5;
    [SerializeField] int recompensaPuntos = 5;

    public enum EstadoSemaforo { Verde, Amarillo, Rojo }
    public EstadoSemaforo estadoActual = EstadoSemaforo.Verde;

    private MeshRenderer meshRenderer;
    private Material[] materiales;
    private bool penalizacionAplicada = false;
    private bool recompensaAplicada = false;

    // Referencias buscadas automáticamente en la escena
    private TrafficLightNotification notificacionRojo;
    private TrafficLightNotification notificacionVerde;

    void Start()
    {
        meshRenderer = GetComponentInChildren<MeshRenderer>();

        if (meshRenderer == null)
        {
            Debug.LogError("No se encontró MeshRenderer en " + gameObject.name);
            return;
        }

        materiales = meshRenderer.materials;

        // Buscar notificaciones por nombre en la escena
        GameObject objRojo = GameObject.Find("TrafficLightRed");
        GameObject objVerde = GameObject.Find("TrafficLightGreen");

        if (objRojo != null) notificacionRojo = objRojo.GetComponent<TrafficLightNotification>();
        if (objVerde != null) notificacionVerde = objVerde.GetComponent<TrafficLightNotification>();

        if (notificacionRojo == null) Debug.LogWarning("No se encontró TrafficLightRed en la escena.");
        if (notificacionVerde == null) Debug.LogWarning("No se encontró TrafficLightGreen en la escena.");

        ApagarTodasLuces();
        AplicarEstado(EstadoSemaforo.Verde);
        StartCoroutine(CicloSemaforo());
    }

    IEnumerator CicloSemaforo()
    {
        while (true)
        {
            // VERDE
            AplicarEstado(EstadoSemaforo.Verde);
            recompensaAplicada = false;
            yield return new WaitForSeconds(tiempoVerde);

            // AMARILLO (antes del rojo)
            AplicarEstado(EstadoSemaforo.Amarillo);
            yield return new WaitForSeconds(tiempoAmarillo);

            // ROJO
            AplicarEstado(EstadoSemaforo.Rojo);
            penalizacionAplicada = false;
            yield return new WaitForSeconds(tiempoRojo);

            // AMARILLO (antes del verde)
            AplicarEstado(EstadoSemaforo.Amarillo);
            yield return new WaitForSeconds(tiempoAmarillo);
        }
    }

    void AplicarEstado(EstadoSemaforo estado)
    {
        estadoActual = estado;

        if (materiales == null) return;

        ApagarTodasLuces();

        switch (estado)
        {
            case EstadoSemaforo.Verde:
                materiales[3] = materialGreenOn;
                materiales[4] = materialYellowOff;
                materiales[6] = materialRedOff;
                EncenderLuz(luzVerde);
                break;

            case EstadoSemaforo.Amarillo:
                materiales[3] = materialGreenOff;
                materiales[4] = materialYellowOn;
                materiales[6] = materialRedOff;
                EncenderLuz(luzAmarilla);
                break;

            case EstadoSemaforo.Rojo:
                materiales[3] = materialGreenOff;
                materiales[4] = materialYellowOff;
                materiales[6] = materialRedOn;
                EncenderLuz(luzRoja);
                break;
        }

        meshRenderer.materials = materiales;
    }

    void EncenderLuz(Light luz)
    {
        if (luz != null)
        {
            luz.enabled = true;
            luz.intensity = intensidadLuz;
        }
    }

    void ApagarTodasLuces()
    {
        if (luzVerde != null) luzVerde.enabled = false;
        if (luzAmarilla != null) luzAmarilla.enabled = false;
        if (luzRoja != null) luzRoja.enabled = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            switch (estadoActual)
            {
                case EstadoSemaforo.Verde:
                    if (!recompensaAplicada)
                    {
                        recompensaAplicada = true;
                        AplicarRecompensa();
                    }
                    break;

                case EstadoSemaforo.Rojo:
                    if (!penalizacionAplicada)
                    {
                        penalizacionAplicada = true;
                        AplicarPenalizacion();
                    }
                    break;

                case EstadoSemaforo.Amarillo:
                    break;
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            penalizacionAplicada = false;
            recompensaAplicada = false;
        }
    }

    void AplicarRecompensa()
    {
        GameManager gm = FindFirstObjectByType<GameManager>();
        if (gm != null)
        {
            gm.AddScore(recompensaPuntos);
            Debug.Log("¡Semáforo en verde! +" + recompensaPuntos + " puntos.");
        }

        if (notificacionVerde != null)
            notificacionVerde.Show();
    }

    void AplicarPenalizacion()
    {
        GameManager gm = FindFirstObjectByType<GameManager>();
        if (gm != null)
        {
            gm.LoseLife();
            gm.AddScore(-penalidadPuntos);
            Debug.Log("¡Semáforo en rojo! -" + penalidadPuntos + " puntos.");
        }

        if (notificacionRojo != null)
            notificacionRojo.Show();
    }

    public bool EstaEnRojo() => estadoActual == EstadoSemaforo.Rojo;
    public bool EstaEnAmarillo() => estadoActual == EstadoSemaforo.Amarillo;
    public bool EstaEnVerde() => estadoActual == EstadoSemaforo.Verde;
}