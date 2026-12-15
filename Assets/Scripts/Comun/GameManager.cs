using System;
using System.Collections.Generic;
using UnityEngine;

// Mantiene las vidas, el puntaje, el inventario y la persistencia entre escenas. Responsable: Briana Chang | Extensión: Saskia.
public sealed class GameManager : MonoBehaviour, IPartidaGuardada
{
    public const int MaxHealth = 3;
    public const int CoinPoints = 1;
    public const int EnemyPoints = 5;
    public const int LostLifePenalty = 3;
    private static GameManager instance;
    private readonly InventoryRegistry inventory = new InventoryRegistry();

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
    public RunStats Stats => new RunStats(coins, enemiesDefeated, livesLost, playSeconds);

    private int coins;
    private int enemiesDefeated;
    private int livesLost;
    private float playSeconds;
    public string CurrentSceneName { get; private set; } = string.Empty;
    public InventoryRegistry Inventory => inventory;

    public event Action<int> HealthChanged;
    public event Action<int> ScoreChanged;
    public event Action<int> CoinsChanged;
    public event Action InventoryChanged;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetInstance() => instance = null;

    private void Awake()
    {
        if (instance && !ReferenceEquals(instance, this))
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void AddScore(int points)
    {
        if (points > 0)
            SetProgress(Health, Score + points);
    }

    public void CollectCoin()
    {
        coins++;
        AddScore(CoinPoints);
        CoinsChanged?.Invoke(coins);
    }

    public void DefeatEnemy(int points = EnemyPoints)
    {
        enemiesDefeated++;
        AddScore(Mathf.Max(EnemyPoints, points));
    }

    public void TrackPlayTime(float seconds) => playSeconds += seconds;

    public void TakeDamage(int amount)
    {
        int lost = Mathf.Clamp(amount, 0, Health);
        if (lost == 0)
            return;

        livesLost += lost;
        SetProgress(Health - lost, Score - lost * LostLifePenalty);
    }

    public void RestoreProgress(int health, int score, RunStats stats, List<InventoryItemEntry> items)
    {
        coins = Mathf.Max(0, stats.Coins);
        enemiesDefeated = Mathf.Max(0, stats.EnemiesDefeated);
        livesLost = Mathf.Max(0, stats.LivesLost);
        playSeconds = Mathf.Max(0f, stats.PlaySeconds);
        inventory.LoadFromList(items);
        SetProgress(health, score);
        CoinsChanged?.Invoke(coins);
        InventoryChanged?.Invoke();
    }

    public void SetCurrentScene(string sceneName)
    {
        if (!string.IsNullOrWhiteSpace(sceneName))
            CurrentSceneName = sceneName.Trim();
    }

    public void RegisterInventoryItem(string itemId, string displayName, string category, int unitValue, int quantity = 1)
    {
        if (quantity <= 0)
            return;

        inventory.AddItem(itemId, displayName, category, unitValue, quantity);
        InventoryChanged?.Invoke();

        if (unitValue > 0)
            AddScore(unitValue * quantity);
    }

    private void OnDestroy()
    {
        if (ReferenceEquals(instance, this))
            instance = null;
    }

    public void StartNewGame()
    {
        CurrentSceneName = string.Empty;
        RestoreProgress(MaxHealth, 0, default, null);
    }

    public bool SaveProgress(string sceneName = null)
    {
        if (!string.IsNullOrWhiteSpace(sceneName))
            CurrentSceneName = sceneName.Trim();

        return SaveSystem.SaveGame(this, CurrentSceneName);
    }

    public bool LoadProgress(out string loadedSceneName)
    {
        loadedSceneName = string.Empty;
        if (!SaveSystem.TryLoadGame(out SaveGameData data))
            return false;

        CurrentSceneName = data.CurrentScene;
        RestoreProgress(data.Health, data.Score, data.Stats, data.InventoryItems);
        loadedSceneName = data.CurrentScene;
        return true;
    }

    public bool HasSavedProgress() => SaveSystem.HasSaveFile();

    bool IPartidaGuardada.TryGetScene(out string sceneName)
    {
        bool found = SaveSystem.TryLoadGame(out SaveGameData data);
        sceneName = found ? data.CurrentScene : string.Empty;
        return found;
    }

    bool IPartidaGuardada.TryRestore(out string sceneName) => LoadProgress(out sceneName);

    void IPartidaGuardada.PrepareNewGame(string firstLevel)
    {
        SaveSystem.DeleteSaveFile();
        SetCurrentScene(firstLevel);
    }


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
