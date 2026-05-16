using UnityEngine;

// Tipos de reglas que el profesor puede evaluar
public enum RuleType
{
    SpeedLimit,
    StopSign,
    RedLight
}

public class TrafficRuleZone : MonoBehaviour
{
    [Header("Traffic Rule Settings")]
    public RuleType ruleType;
    public float maxAllowedSpeed = 15f; // Solo se usa si es SpeedLimit

    [Tooltip("Escribe aquí el mensaje en español que verá el jugador")]
    public string warningMessage = "¡INFRACCIÓN: Te pasaste el semáforo!";

    private bool playerPassed = false;

    private void OnTriggerEnter(Collider other)
    {
        // Revisamos si el que entró fue el carro del jugador
        if (other.CompareTag("Player") && !playerPassed)
        {
            playerPassed = true;

            // Obtenemos el Rigidbody del padre (como hicimos con las monedas)
            Rigidbody carRb = other.GetComponentInParent<Rigidbody>();

            if (carRb != null)
            {
                // carRb.linearVelocity.magnitude nos da la velocidad real del carro
                CheckRuleViolation(carRb.linearVelocity.magnitude);
            }
        }
    }

    private void CheckRuleViolation(float currentSpeed)
    {
        bool isViolating = false;

        switch (ruleType)
        {
            case RuleType.SpeedLimit:
                if (currentSpeed > maxAllowedSpeed) isViolating = true;
                break;

            case RuleType.StopSign:
            case RuleType.RedLight:
                // Si el carro va muy rápido al pasar por el Pare o Semáforo rojo
                if (currentSpeed > 2f) isViolating = true;
                break;
        }

        if (isViolating)
        {
            // 1. Mostrar el letrero en pantalla
            InfractionManager.instance.ShowInfraction(warningMessage);

            // 2. Aquí debes restar la vida. Descomenta la línea de abajo y ajustala 
            // a como se llame tu función de perder vidas en el GameManager:
            // GameManager.instance.LoseLife();
        }
    }
}