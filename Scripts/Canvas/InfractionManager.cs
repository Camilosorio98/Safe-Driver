using UnityEngine;
using TMPro;
using System.Collections;

public class InfractionManager : MonoBehaviour
{
    public static InfractionManager instance; // Singleton para llamarlo desde cualquier lado

    [Header("UI References")]
    public TextMeshProUGUI warningText;
    public float displayTime = 2.5f; // Tiempo que el letrero se queda en pantalla

    private void Awake()
    {
        if (instance == null) instance = this;
    }

    private void Start()
    {
        if (warningText != null)
            warningText.gameObject.SetActive(false);
    }

    public void ShowInfraction(string message)
    {
        StartCoroutine(DisplayWarningCoroutine(message));
    }

    private IEnumerator DisplayWarningCoroutine(string message)
    {
        warningText.text = message;
        warningText.gameObject.SetActive(true);

        yield return new WaitForSeconds(displayTime);

        warningText.gameObject.SetActive(false);
    }
}