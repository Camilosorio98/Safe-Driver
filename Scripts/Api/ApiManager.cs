using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

public class ApiManager : MonoBehaviour
{
    // Esto crea un Singleton para que puedas acceder al ApiManager desde cualquier otro script
    public static ApiManager instance;

    [Header("Configuración de API")]
    [Tooltip("Usa http://camilosorio.somee.com/api/ para producción o https://localhost:7129/api/ para local")]
    public string baseUrl = "http://camilosorio.somee.com/api/";

    private void Awake()
    {
        // Configuramos el Singleton y evitamos que se destruya al cambiar de escena
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // ==========================================
    // MODELOS DE DATOS (Deben coincidir con tu API)
    // ==========================================
    [System.Serializable]
    public class JugadorData
    {
        public int idJugador; // El ID lo ignora la BD al crear uno nuevo, pero lo devuelve en la respuesta
        public string nombres;
        public string apellidos;
        public string correo;
        public string contrasena;
    }

    // ==========================================
    // MÉTODOS PARA LLAMAR DESDE OTROS SCRIPTS
    // ==========================================

    // 1. REGISTRAR UN NUEVO JUGADOR
    public void RegistrarJugador(string nombres, string apellidos, string correo, string contrasena)
    {
        JugadorData nuevoJugador = new JugadorData
        {
            nombres = nombres,
            apellidos = apellidos,
            correo = correo,
            contrasena = contrasena
        };

        string json = JsonUtility.ToJson(nuevoJugador);
        StartCoroutine(PostRequest("Jugadores", json));
    }

    // 2. HACER LOGIN
    public void LoginJugador(string correo, string contrasena)
    {
        JugadorData loginData = new JugadorData
        {
            correo = correo,
            contrasena = contrasena
        };

        string json = JsonUtility.ToJson(loginData);
        StartCoroutine(PostRequest("Jugadores/Login", json));
    }

    // ==========================================
    // CORRUTINAS DE CONEXIÓN WEB
    // ==========================================
    private IEnumerator PostRequest(string endpoint, string jsonBody)
    {
        string url = baseUrl + endpoint;
        Debug.Log("Enviando petición a: " + url);

        using (UnityWebRequest request = new UnityWebRequest(url, "POST"))
        {
            byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonBody);
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");

            // Esperar la respuesta del servidor
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.ConnectionError || request.result == UnityWebRequest.Result.ProtocolError)
            {
                Debug.LogError("Error en la API: " + request.error);
                Debug.LogError("Mensaje del servidor: " + request.downloadHandler.text);
            }
            else
            {
                Debug.Log("¡Éxito! Respuesta del servidor: " + request.downloadHandler.text);

                // Aquí más adelante añadiremos la lógica para guardar el ID del jugador y cambiar a la escena del juego
            }
        }
    }
}