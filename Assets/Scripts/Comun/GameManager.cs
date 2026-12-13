using System;
using UnityEngine;

// Mantiene las vidas y el puntaje de la partida entre escenas. Responsable: Briana Chang.
public sealed class GameManager : MonoBehaviour
{
    public const int MaxHealth = 3;
    public static GameManager Instance { get; private set; }
    public int Health { get; private set; } = MaxHealth;
    public int Score { get; private set; }

    public event Action<int> HealthChanged;
    public event Action<int> ScoreChanged;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Create()
    {
        if (Instance)
            return;

        Instance = new GameObject(nameof(GameManager)).AddComponent<GameManager>();
        DontDestroyOnLoad(Instance.gameObject);
    }

    public void AddScore(int points)
    {
        if (points > 0)
            SetProgress(Health, Score + points);
    }

    public void TakeDamage(int amount)
    {
        if (amount > 0)
            SetProgress(Health - amount, Score);
    }

    public void StartNewGame() => SetProgress(MaxHealth, 0);

    public void SetProgress(int health, int score)
    {
        int previousHealth = Health;
        int previousScore = Score;
        Health = Mathf.Clamp(health, 0, MaxHealth);
        Score = Mathf.Max(0, score);

        if (Health != previousHealth)
            HealthChanged?.Invoke(Health);
        if (Score != previousScore)
            ScoreChanged?.Invoke(Score);
    }
}
