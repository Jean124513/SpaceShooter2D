using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    [Header("Texto del HUD")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text highScoreText;
    [SerializeField] private TMP_Text livesText;
    [SerializeField] private TMP_Text bombsText;

    [Header("Paneles")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject shopPanel;

    [Header("Texto Game Over")]
    [SerializeField] private TMP_Text finalScoreText;
    [SerializeField] private TMP_Text finalHighScoreText;

    [Header("Mavegación en Menu")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    [Header("Gamepad First Selected")]
    [SerializeField] private GameObject pauseFirstButton;
    [SerializeField] private GameObject gameOverFirstButton;

    private bool isPaused;

    bool escPressed = Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
    bool startPressed = Gamepad.current != null && Gamepad.current.startButton.wasPressedThisFrame;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        if (pausePanel != null) pausePanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnScoreChanged += UpdateScore;
            GameManager.Instance.OnLivesChanged += UpdateLives;
            GameManager.Instance.OnBombsChanged += UpdateBombs;
            GameManager.Instance.OnGameOver += ShowGameOver;

            UpdateScore(GameManager.Instance.Score);
            UpdateLives(GameManager.Instance.Lives);
            UpdateBombs(GameManager.Instance.Bombs);
        }
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnScoreChanged -= UpdateScore;
            GameManager.Instance.OnLivesChanged -= UpdateLives;
            GameManager.Instance.OnBombsChanged -= UpdateBombs;
            GameManager.Instance.OnGameOver -= ShowGameOver;
        }
    }

    // Update is called once per frame
    private void Update()
    {
        bool pausePressed = Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;

        if (!pausePressed)
        {
            foreach (var gamepad in Gamepad.all)
            {
                if (gamepad.startButton.wasPressedThisFrame)
                {
                    pausePressed = true;
                    break;
                }
            }
        }

        if (pausePressed)
        {
            if (GameManager.Instance != null && GameManager.Instance.IsGameOver) return;
            if (shopPanel != null && shopPanel.activeSelf) return;

            TogglePause();
        }
    }

    private void UpdateScore(int score)
    {
        if (scoreText != null) scoreText.text = $"Puntos: {score}";
        if (highScoreText != null && GameManager.Instance != null)
            highScoreText.text = $"Récord: {GameManager.Instance.HighScore}";
    }

    private void UpdateLives(int lives)
    {
        if (livesText != null) livesText.text = $"Vidas: {lives}";
    }

    private void UpdateBombs(int bombs)
    {
        if (bombsText != null) bombsText.text = $"Bombas: {bombs}";
    }

    public void TogglePause()
    {
        isPaused = !isPaused;
        if (pausePanel != null) pausePanel.SetActive(isPaused);
        Time.timeScale = isPaused ? 0f : 1f;

        if (isPaused && pauseFirstButton != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(pauseFirstButton);
        }
    }

    private void ShowGameOver()
    {
        if (gameOverPanel != null) gameOverPanel.SetActive(true);

        if (GameManager.Instance != null)
        {
            if (finalScoreText != null) finalScoreText.text = $"Puntuación final: {GameManager.Instance.Score}";
            if (finalHighScoreText != null) finalHighScoreText.text = $"Récord: {GameManager.Instance.HighScore}";
        }

        if (gameOverFirstButton != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(gameOverFirstButton);
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        if (GameManager.Instance != null) GameManager.Instance.RestartGame();
        else SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }
}
