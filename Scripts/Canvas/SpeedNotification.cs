using System.Collections;
using UnityEngine;

public class SpeedNotification : MonoBehaviour
{
    [Header("Animación")]
    [SerializeField] float slideInDuration = 0.4f;
    [SerializeField] float slideOutDuration = 0.3f;

    private RectTransform rectTransform;
    private float hiddenPosX;
    private float visiblePosX;
    private Coroutine activeRoutine;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();

        // Guardar posición visible configurada en el Inspector
        visiblePosX = rectTransform.anchoredPosition.x;

        // Posición oculta fuera de pantalla a la izquierda
        hiddenPosX = -(rectTransform.rect.width + 20f);

        // Empezar oculto
        Vector2 pos = rectTransform.anchoredPosition;
        pos.x = hiddenPosX;
        rectTransform.anchoredPosition = pos;
    }

    // Llamar cuando supera el límite de velocidad
    public void Show()
    {
        if (activeRoutine != null) return; // Si ya está visible no volver a lanzar
        activeRoutine = StartCoroutine(SlideIn());
    }

    // Llamar cuando vuelve a velocidad normal
    public void Hide()
    {
        if (activeRoutine != null)
            StopCoroutine(activeRoutine);

        activeRoutine = StartCoroutine(SlideOut());
    }

    IEnumerator SlideIn()
    {
        yield return StartCoroutine(AnimatePosX(hiddenPosX, visiblePosX, slideInDuration, easeOut: true));
        activeRoutine = null;
    }

    IEnumerator SlideOut()
    {
        yield return StartCoroutine(AnimatePosX(visiblePosX, hiddenPosX, slideOutDuration, easeOut: false));
        activeRoutine = null;
    }

    IEnumerator AnimatePosX(float from, float to, float duration, bool easeOut)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float curved = easeOut ? EaseOut(t) : EaseIn(t);

            Vector2 pos = rectTransform.anchoredPosition;
            pos.x = Mathf.Lerp(from, to, curved);
            rectTransform.anchoredPosition = pos;

            yield return null;
        }

        Vector2 finalPos = rectTransform.anchoredPosition;
        finalPos.x = to;
        rectTransform.anchoredPosition = finalPos;
    }

    float EaseOut(float t) => 1f - Mathf.Pow(1f - t, 3f);
    float EaseIn(float t) => t * t * t;
}