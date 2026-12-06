using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Estadisticas de Jugador")]
    [SerializeField] private int startingLives = 3;
    [SerializeField] private int startingBombs = 2;

    public int Score 
    { 
        get; 
        private set; 
    }
    public int HighScore 
    { 
        get; 
        private set; 
    }
    public int Lives 
    { 
        get; 
        private set; 
    }
    public int Bombs 
    { 
        get; 
        private set; 
    }
    public bool IsGameOver 
    { 
        get; 
        private set; 
    }

    public event Action<int> OnScoreChanged;
    public event Action<int> OnLivesChanged;
    public event Action<int> OnBombsChanged;
    public event Action OnGameOver;

    private const string HighScoreKey = "SpaceShooter_HighScore";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        HighScore = PlayerPrefs.GetInt(HighScoreKey, 0);
    }

    private void Start()
    {
        Lives = startingLives;
        Bombs = startingBombs;
        Score = 0;
        IsGameOver = false;

        OnScoreChanged?.Invoke(Score);
        OnLivesChanged?.Invoke(Lives);
        OnBombsChanged?.Invoke(Bombs);
    }

    public void AddScore(int amount)
    {
        if (IsGameOver) return;

        Score += amount;
        if (Score > HighScore)
        {
            HighScore = Score;
            PlayerPrefs.SetInt(HighScoreKey, HighScore);
            PlayerPrefs.Save();
        }
        OnScoreChanged?.Invoke(Score);
    }

    public bool TrySpendScore(int cost)
    {
        if (IsGameOver || Score < cost) return false;

        Score -= cost;
        OnScoreChanged?.Invoke(Score);
        return true;
    }

    public void LoseLife()
    {
        if (IsGameOver) return;

        Lives--;
        OnLivesChanged?.Invoke(Lives);

        if (Lives <= 0)
        {
            TriggerGameOver();
        }
    }

    public void AddLife()
    {
        if (IsGameOver) return;
        Lives++;
        OnLivesChanged?.Invoke(Lives);
    }

    public bool TryUseBomb()
    {
        if (IsGameOver || Bombs <= 0) return false;

        Bombs--;
        OnBombsChanged?.Invoke(Bombs);
        return true;
    }

    public void AddBomb()
    {
        if (IsGameOver) return;
        Bombs++;
        OnBombsChanged?.Invoke(Bombs);
    }

    private void TriggerGameOver()
    {
        IsGameOver = true;
        OnGameOver?.Invoke();
        Debug.Log($"GAME OVER | Puntuación: {Score} | Récord: {HighScore}");
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}