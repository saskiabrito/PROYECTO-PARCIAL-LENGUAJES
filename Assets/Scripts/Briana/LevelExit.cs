using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

// Abre la salida con las monedas del nivel y carga la siguiente escena. Responsable: Briana Chang.
public sealed class LevelExit : MonoBehaviour
{
    [SerializeField] private int requiredCoins = 12;
    [SerializeField] private LevelGameOver level;
    [SerializeField] private SpriteRenderer door;
    [SerializeField] private TMP_Text objective;
    [SerializeField] private string nextScene;
    [SerializeField] private GameObject victoryPanel;

    private bool completed;
    private int Coins => GameManager.Instance.Score - level.InitialScore;

    public int RequiredCoins
    {
        get => requiredCoins;
        set => requiredCoins = Mathf.Max(1, value);
    }

    private void Start()
    {
        RequiredCoins = requiredCoins;
        GameManager.Instance.ScoreChanged += Refresh;
        Refresh(GameManager.Instance.Score);
    }

    private void OnDestroy()
    {
        if (GameManager.Instance)
            GameManager.Instance.ScoreChanged -= Refresh;
    }

    private void Refresh(int score)
    {
        bool open = Coins >= RequiredCoins;
        door.color = open ? new Color(0.4f, 1f, 0.5f) : new Color(1f, 0.55f, 0.35f);
        objective.text = open ? "Salida abierta. Sigue a la derecha."
            : $"Recoge monedas para abrir la salida ({Coins}/{RequiredCoins})";
    }

    private void OnTriggerStay2D(Collider2D other)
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
