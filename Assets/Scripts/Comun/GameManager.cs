using System;
using UnityEngine;

// Mantiene las vidas, el puntaje, el inventario y la persistencia entre escenas. Responsable: Briana Chang | Extensión: Saskia.
public sealed class GameManager : MonoBehaviour, IPartidaGuardada
{
    public const int MaxHealth = 3;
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
    public string CurrentSceneName { get; private set; } = string.Empty;
    public InventoryRegistry Inventory => inventory;

    public event Action<int> HealthChanged;
    public event Action<int> ScoreChanged;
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

    public void TakeDamage(int amount)
    {
        if (amount > 0)
            SetProgress(Health - amount, Score);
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
        inventory.Clear();
        CurrentSceneName = string.Empty;
        SetProgress(MaxHealth, 0);
        InventoryChanged?.Invoke();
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
        inventory.LoadFromList(data.InventoryItems);
        SetProgress(data.Health, data.Score);
        InventoryChanged?.Invoke();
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
