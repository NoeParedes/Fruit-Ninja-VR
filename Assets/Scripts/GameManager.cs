using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Score")]
    public int score = 0;
    public TextMeshProUGUI scoreText;

    [Header("Vidas")]
    public int lives = 3;
    public TextMeshProUGUI livesText;

    [Header("Nivel")]
    public int currentLevel = 1;
    public TextMeshProUGUI levelText;
    public int scoreToLevel2 = 100;
    public int scoreToLevel3 = 250;

    [Header("Level Up Effect")]
    public TextMeshProUGUI levelUpText;

    [Header("Game Over")]
    public GameObject gameOverPanel;

    private bool isGameOver = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        UpdateScoreUI();
        UpdateLivesUI();
        UpdateLevelUI();

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        if (levelUpText != null)
            levelUpText.gameObject.SetActive(false);
    }

    public void AddScore(int points)
    {
        if (isGameOver) return;

        score += points;

        UpdateScoreUI();
        CheckLevelUp();
    }

    void CheckLevelUp()
    {
        int newLevel = currentLevel;

        if (score >= scoreToLevel3)
            newLevel = 3;
        else if (score >= scoreToLevel2)
            newLevel = 2;
        else
            newLevel = 1;

        if (newLevel != currentLevel)
        {
            currentLevel = newLevel;

            UpdateLevelUI();

            StartCoroutine(ShowLevelUpEffect());
        }
    }

    IEnumerator ShowLevelUpEffect()
    {
        if (levelUpText == null)
            yield break;

        levelUpText.text = "¡NIVEL " + currentLevel + "!";
        levelUpText.gameObject.SetActive(true);

        yield return new WaitForSeconds(2f);

        levelUpText.gameObject.SetActive(false);
    }

    void UpdateLevelUI()
    {
        if (levelText != null)
            levelText.text = "Nivel: " + currentLevel;
    }

    public void LoseLife()
    {
        if (isGameOver) return;

        lives--;

        UpdateLivesUI();

        Debug.Log("Vida perdida. Vidas restantes: " + lives);

        if (lives <= 0)
            TriggerGameOver();
    }

    void TriggerGameOver()
    {
        isGameOver = true;

        Debug.Log("GAME OVER - Score final: " + score);

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score;
    }

    void UpdateLivesUI()
    {
        if (livesText != null)
        {
            string hearts = "";

            for (int i = 0; i < lives; i++)
                hearts += "O ";

            livesText.text = hearts;
        }
    }
}