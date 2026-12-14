using System;
using UnityEngine;

// Mantiene las vidas y el puntaje de la partida entre escenas. Responsable: Briana Chang.
public sealed class GameManager : MonoBehaviour
{
    public const int MaxHealth = 3;
    private static GameManager instance;

    public static GameManager Instance
    {
        get
        {
            if (!instance && Application.isPlaying)
            {
                instance = new GameObject(nameof(GameManager)).AddComponent<GameManager>();
                DontDestroyOnLoad(instance.gameObject);
            }
            return instance;
        }
    }
    public int Health { get; private set; } = MaxHealth;
    public int Score { get; private set; }

    public event Action<int> HealthChanged;
    public event Action<int> ScoreChanged;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetInstance() => instance = null;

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

    private void OnDestroy()
    {
        if (ReferenceEquals(instance, this))
            instance = null;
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
