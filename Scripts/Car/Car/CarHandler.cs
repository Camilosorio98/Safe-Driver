using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class CarHandler : MonoBehaviour
{
    [SerializeField] Rigidbody rb;
    [SerializeField] Transform gameModel;

    private GameManager gameManager;
    private Renderer[] carRenderers; // Todos los renderers del modelo

    [Header("UI & Speedometer")]
    [SerializeField] TextMeshProUGUI speedText;

    [Header("Infractions System")]
    [SerializeField] float speedLimitKmH = 60f;
    [SerializeField] int penaltyScore = 5;
    [SerializeField] float penaltyInterval = 1.5f;
    [SerializeField] SpeedNotification speedNotification;
    private float penaltyTimer = 0f;
    private bool isOverSpeedLimit = false;

    [Header("Max Limits")]
    [SerializeField] float maxSteerVelocity = 2;
    [SerializeField] float maxForwardVelocity = 30;

    [Header("Multipliers")]
    [SerializeField] float accelerationMultiplier = 3;
    [SerializeField] float breaksMultiplier = 15;
    [SerializeField] float steeringMultiplier = 5;
    [SerializeField] float reverseMultiplier = 4;

    [Header("Collision Settings")]
    [SerializeField] float bounceForce = 0.5f;
    [SerializeField] float invulnerabilityTime = 3f;
    [SerializeField] int collisionPenaltyScore = 5;
    [SerializeField] CollisionNotification collisionNotification;

    // Input
    Vector2 input = Vector2.zero;
    private bool isInvulnerable = false;

    void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>();

        // Obtener todos los Renderers del modelo para el efecto blink
        carRenderers = gameModel.GetComponentsInChildren<Renderer>();
    }

    void Update()
    {
        gameModel.transform.rotation = Quaternion.Euler(0, rb.linearVelocity.x * 5, 0);

        float currentSpeedKmH = rb.linearVelocity.magnitude * 3.6f;

        if (speedText != null)
            speedText.text = Mathf.RoundToInt(currentSpeedKmH).ToString() + " KM/H";

        CheckInfractions(currentSpeedKmH);
    }

    private void FixedUpdate()
    {
        if (input.y > 0)
            Accelerate();
        else
            rb.linearDamping = 0.2f;

        if (input.y < 0)
            Brake();

        Steer();

        if (rb.linearVelocity.z < -5f)
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, rb.linearVelocity.y, -5f);
    }

    private void CheckInfractions(float currentSpeed)
    {
        if (currentSpeed > speedLimitKmH)
        {
            if (!isOverSpeedLimit)
            {
                isOverSpeedLimit = true;
                if (speedNotification != null)
                    speedNotification.Show();
            }

            penaltyTimer += Time.deltaTime;

            if (penaltyTimer >= penaltyInterval)
            {
                if (gameManager != null)
                {
                    gameManager.AddScore(-penaltyScore);
                    Debug.Log("¡Multa por exceso de velocidad!");
                }
                penaltyTimer = 0f;
            }
        }
        else
        {
            if (isOverSpeedLimit)
            {
                isOverSpeedLimit = false;
                if (speedNotification != null)
                    speedNotification.Hide();
            }

            penaltyTimer = 0f;
        }
    }

    void Accelerate()
    {
        rb.linearDamping = 0;

        if (rb.linearVelocity.z >= maxForwardVelocity)
            return;

        rb.AddForce(rb.transform.forward * accelerationMultiplier * input.y);
    }

    void Brake()
    {
        if (rb.linearVelocity.z > 0.5f)
            rb.AddForce(rb.transform.forward * breaksMultiplier * input.y);
        else
            rb.AddForce(rb.transform.forward * reverseMultiplier * input.y);
    }

    void Steer()
    {
        if (Mathf.Abs(input.x) > 0)
        {
            float speedBaseSteerLimit = rb.linearVelocity.z / 5.0f;
            speedBaseSteerLimit = Mathf.Clamp01(speedBaseSteerLimit);

            rb.AddForce(rb.transform.right * steeringMultiplier * input.x * speedBaseSteerLimit);

            float normalizedX = rb.linearVelocity.x / maxSteerVelocity;
            normalizedX = Mathf.Clamp(normalizedX, -1.0f, 1.0f);

            rb.linearVelocity = new Vector3(normalizedX * maxSteerVelocity, 0, rb.linearVelocity.z);
        }
        else
        {
            rb.linearVelocity = Vector3.Lerp(rb.linearVelocity,
                new Vector3(0, 0, rb.linearVelocity.z), Time.fixedDeltaTime * 3);
        }
    }

    public void SetInput(Vector2 inputVector)
    {
        inputVector.Normalize();
        input = inputVector;
    }

    // Activar o desactivar todos los Renderers del modelo
    void SetRenderersVisible(bool visible)
    {
        foreach (Renderer r in carRenderers)
            r.enabled = visible;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Obstacle") && !isInvulnerable)
        {
            if (gameManager != null)
                gameManager.LoseLife();

            if (gameManager != null)
                gameManager.AddScore(-collisionPenaltyScore);

            if (collisionNotification != null)
                collisionNotification.Show();

            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

            Vector3 bounceDir = (transform.position - collision.contacts[0].point).normalized;
            bounceDir.y = 0f;
            rb.AddForce(bounceDir * bounceForce, ForceMode.Impulse);

            StartCoroutine(BlinkAndInvulnerabilityRoutine(collision.collider));
        }
    }

    IEnumerator BlinkAndInvulnerabilityRoutine(Collider obstacleCollider = null)
    {
        isInvulnerable = true;

        Collider myCollider = GetComponent<Collider>();
        if (obstacleCollider != null && myCollider != null)
            Physics.IgnoreCollision(myCollider, obstacleCollider, true);

        // Blink usando Renderer en vez de SetActive — el GameObject nunca se desactiva
        for (int i = 0; i < 4; i++)
        {
            SetRenderersVisible(false);
            yield return new WaitForSeconds(0.15f);
            SetRenderersVisible(true);
            yield return new WaitForSeconds(0.15f);
        }

        // Esperar el resto del tiempo de invulnerabilidad
        float blinkDuration = 4 * 0.15f * 2;
        float remaining = invulnerabilityTime - blinkDuration;
        if (remaining > 0)
            yield return new WaitForSeconds(remaining);

        if (obstacleCollider != null && myCollider != null)
            Physics.IgnoreCollision(myCollider, obstacleCollider, false);

        isInvulnerable = false;
    }

    public void CollectCoin(int value)
    {
        if (gameManager != null)
            gameManager.AddScore(value);
    }
}