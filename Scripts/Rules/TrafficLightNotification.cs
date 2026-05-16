using System.Collections;
using UnityEngine;

public class TrafficLightNotification : MonoBehaviour
{
    [Header("Animación")]
    [SerializeField] float slideInDuration = 0.4f;
    [SerializeField] float displayDuration = 2.0f;
    [SerializeField] float slideOutDuration = 0.3f;

    private RectTransform rectTransform;
    private float hiddenPosX;
    private float visiblePosX;
    private Coroutine activeRoutine;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        visiblePosX = rectTransform.anchoredPosition.x;
        hiddenPosX = -(rectTransform.rect.width + 20f);

        // Empezar oculto
        Vector2 pos = rectTransform.anchoredPosition;
        pos.x = hiddenPosX;
        rectTransform.anchoredPosition = pos;
    }

    public void Show()
    {
        if (activeRoutine != null)
            StopCoroutine(activeRoutine);

        activeRoutine = StartCoroutine(NotificationRoutine());
    }

    IEnumerator NotificationRoutine()
    {
        yield return StartCoroutine(AnimatePosX(hiddenPosX, visiblePosX, slideInDuration, easeOut: true));
        yield return new WaitForSecondsRealtime(displayDuration);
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