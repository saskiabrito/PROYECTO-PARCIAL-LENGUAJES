using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

// Abre la salida con las monedas del nivel y carga la siguiente escena. Responsable: Briana Chang.
public sealed class LevelExit : MonoBehaviour
{
    [SerializeField] private int requiredCoins = 20;
    [SerializeField] private LevelGameOver level;
    [SerializeField] private TMP_Text objective;
    [SerializeField] private string nextScene;
    [SerializeField] private GameObject victoryPanel;

    private bool completed;
    private GameManager manager;
    private int Coins => GameManager.Instance.Score - level.InitialScore;

    public int RequiredCoins
    {
        get => requiredCoins;
        set => requiredCoins = Mathf.Max(1, value);
    }

    private void Start()
    {
        RequiredCoins = requiredCoins;
        manager = GameManager.Instance;
        manager.ScoreChanged += Refresh;
        Refresh(manager.Score);
    }

    private void OnDestroy()
    {
        if (manager)
            manager.ScoreChanged -= Refresh;
    }

    private void Refresh(int score)
    {
        int coins = score - level.InitialScore;
        bool open = coins >= RequiredCoins;
        objective.text = open ? "Salida abierta. Entra por la puerta del castillo."
            : $"Recoge monedas para abrir la salida ({coins}/{RequiredCoins})";
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (completed || Coins < RequiredCoins ||
            !other.TryGetComponent(out PlayerVitals player) || player.Health == 0)
            return;

        completed = true;
        if (!string.IsNullOrWhiteSpace(nextScene) && Application.CanStreamedLevelBeLoaded(nextScene))
            SceneManager.LoadScene(nextScene);
        else
        {
            level.PauseForResult(victoryPanel);
        }
    }
}
