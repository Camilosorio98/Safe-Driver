using UnityEngine;

public class TrafficSignalZone : MonoBehaviour
{
    [Tooltip("Maximum speed allowed to pass without penalty")]
    public float maxAllowedSpeed = 10f;

    private GameManager gameManager;

    void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>();
    }

    void OnTriggerEnter(Collider other)
    {
        // Revisamos si el objeto que entró a la zona es el Player
        if (other.CompareTag("Player"))
        {
            // Obtenemos el Rigidbody del carro para saber a qué velocidad va
            Rigidbody playerRb = other.GetComponent<Rigidbody>();

            if (playerRb != null)
            {
                // linearVelocity.z nos da la velocidad hacia adelante
                float currentSpeed = playerRb.linearVelocity.z;

                // Si va más rápido del límite, aplicamos la penalización
                if (currentSpeed > maxAllowedSpeed)
                {
                    Debug.Log("Infraction! You passed the signal too fast: " + currentSpeed);

                    if (gameManager != null)
                    {
                        gameManager.LoseLife();
                    }
                }
                else
                {
                    Debug.Log("Good job! You respected the traffic signal.");
                }
            }
        }
    }
}