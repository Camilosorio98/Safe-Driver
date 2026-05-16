using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Health Settings")]
    public int lives = 3;
    public Image[] heartImages;

    [Header("Score Settings")]
    public int score = 0;
    public TextMeshProUGUI scoreText;
    public int winScore = 100;

    [Header("UI Panels")]
    public GameObject gameOverPanel;
    public GameObject levelCompletePanel;

    private bool gameIsOver = false;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        Time.timeScale = 1f;
    }

    void Start()
    {
        UpdateScoreText();

        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (levelCompletePanel != null) levelCompletePanel.SetActive(false);
    }

    // --- SCORE Y VICTORIA ---
    public void AddScore(int amount)
    {
        if (gameIsOver) return;

        score += amount;

        // Evitar que el score baje de 0
        if (score < 0) score = 0;

        UpdateScoreText();

        if (score >= winScore)
        {
            LevelComplete();
        }
    }

    void UpdateScoreText()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score.ToString();
        }
    }

    // --- VIDAS Y DERROTA ---
    public void LoseLife()
    {
        if (gameIsOver) return;

        lives--;
        UpdateHeartsUI();

        if (lives <= 0)
        {
            GameOver();
        }
    }

    void UpdateHeartsUI()
    {
        for (int i = 0; i < heartImages.Length; i++)
        {
            if (i < lives)
                heartImages[i].enabled = true;
            else
                heartImages[i].enabled = false;
        }
    }

    // --- MANEJO DE PANELES FINALES ---
    void GameOver()
    {
        gameIsOver = true;
        Debug.Log("Out of lives! Game Over.");

        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    void LevelComplete()
    {
        gameIsOver = true;
        Debug.Log("100 Coins collected! Level Complete.");

        if (levelCompletePanel != null) levelCompletePanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}