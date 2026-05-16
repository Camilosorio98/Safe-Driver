using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class InputHandler : MonoBehaviour
{
    [SerializeField]
    CarHandler carHandler;

    void Update()
    {
        Vector2 input = Vector2.zero;

        input.x = Input.GetAxis("Horizontal");
        input.y = Input.GetAxis("Vertical");

        carHandler.SetInput(input);

        // Reinicia la escena al presionar 'R'
        if (Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        // Cierra el juego al presionar 'ESC'
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Debug.Log("Cerrando el juego con ESC..."); // Mensaje útil para probar en el editor
            Application.Quit();
        }
    }
}