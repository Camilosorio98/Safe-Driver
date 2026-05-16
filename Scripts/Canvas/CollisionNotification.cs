using System.Collections;
using UnityEngine;

public class CollisionNotification : MonoBehaviour
{
    [Header("Animación")]
    [SerializeField] float slideInDuration = 0.4f;  // Tiempo de entrada
    [SerializeField] float displayDuration = 2.0f;  // Tiempo visible
    [SerializeField] float slideOutDuration = 0.3f;  // Tiempo de salida

    private RectTransform rectTransform;
    private float hiddenPosX;   // Posición oculta fuera de pantalla (izquierda)
    private float visiblePosX;  // Posición visible en pantalla
    private Coroutine activeRoutine;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();

        // Guardar la posición visible configurada en el Inspector
        visiblePosX = rectTransform.anchoredPosition.x;

        // La posición oculta es el ancho del panel hacia la izquierda
        hiddenPosX = -(rectTransform.rect.width + 20f);

        // Empezar oculto
        Vector2 pos = rectTransform.anchoredPosition;
        pos.x = hiddenPosX;
        rectTransform.anchoredPosition = pos;
    }

    // Llamar este método desde CarHandler al chocar
    public void Show()
    {
        // Si ya hay una animación corriendo, la cancelamos y reiniciamos
        if (activeRoutine != null)
            StopCoroutine(activeRoutine);

        activeRoutine = StartCoroutine(NotificationRoutine());
    }

    IEnumerator NotificationRoutine()
    {
        // --- SLIDE IN ---
        yield return StartCoroutine(AnimatePosX(hiddenPosX, visiblePosX, slideInDuration, ease: true));

        // --- ESPERAR ---
        yield return new WaitForSeconds(displayDuration);

        // --- SLIDE OUT ---
        yield return StartCoroutine(AnimatePosX(visiblePosX, hiddenPosX, slideOutDuration, ease: false));

        activeRoutine = null;
    }

    IEnumerator AnimatePosX(float from, float to, float duration, bool ease)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime; // unscaled para que funcione con Time.timeScale = 0
            float t = Mathf.Clamp01(elapsed / duration);

            // EaseOut para entrada, EaseIn para salida
            float curved = ease ? EaseOut(t) : EaseIn(t);

            Vector2 pos = rectTransform.anchoredPosition;
            pos.x = Mathf.Lerp(from, to, curved);
            rectTransform.anchoredPosition = pos;

            yield return null;
        }

        // Asegurar posición final exacta
        Vector2 finalPos = rectTransform.anchoredPosition;
        finalPos.x = to;
        rectTransform.anchoredPosition = finalPos;
    }

    float EaseOut(float t) => 1f - Mathf.Pow(1f - t, 3f);
    float EaseIn(float t) => t * t * t;
}