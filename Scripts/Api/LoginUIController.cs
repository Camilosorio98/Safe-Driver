using UnityEngine;
using TMPro; // Necesario para TextMeshPro

public class LoginUIController : MonoBehaviour
{
    [Header("Campos de Texto (TMP)")]
    public TMP_InputField inputNombres;
    public TMP_InputField inputApellidos;
    public TMP_InputField inputCorreo;
    public TMP_InputField inputContrasena;

    public void IntentarLogin()
    {
        string correo = inputCorreo.text;
        string contrasena = inputContrasena.text;

        if (string.IsNullOrEmpty(correo) || string.IsNullOrEmpty(contrasena))
        {
            Debug.LogWarning("Por favor ingresa correo y contraseña.");
            return;
        }

        // Llamamos al ApiManager para que se conecte a Somee
        ApiManager.instance.LoginJugador(correo, contrasena);
    }

    public void IntentarRegistro()
    {
        string nombres = inputNombres.text;
        string apellidos = inputApellidos.text;
        string correo = inputCorreo.text;
        string contrasena = inputContrasena.text;

        if (string.IsNullOrEmpty(nombres) || string.IsNullOrEmpty(correo) || string.IsNullOrEmpty(contrasena))
        {
            Debug.LogWarning("Por favor llena todos los campos para registrarte.");
            return;
        }

        // Llamamos al ApiManager para registrar el usuario en Somee
        ApiManager.instance.RegistrarJugador(nombres, apellidos, correo, contrasena);
    }
}