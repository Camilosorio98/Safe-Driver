using UnityEngine;

public class Coin : MonoBehaviour
{
    public int coinValue = 10;
    public float rotationSpeed = 100f;

    void Update()
    {
        transform.Rotate(0, rotationSpeed * Time.deltaTime, 0);
    }

    // Ya no buscamos al GameManager aquí
    void OnTriggerEnter(Collider other)
    {
        // Si nos toca el jugador
        if (other.CompareTag("Player"))
        {
            // Buscamos el script CarHandler en el objeto que nos tocó
            CarHandler car = other.GetComponent<CarHandler>();

            // Si lo encontramos, le pedimos al carro que recoja la moneda
            if (car != null)
            {
                car.CollectCoin(coinValue);
            }

            Destroy(gameObject);
        }
    }
}