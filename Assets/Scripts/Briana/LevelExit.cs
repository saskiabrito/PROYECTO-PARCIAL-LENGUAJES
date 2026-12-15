using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

// Abre la salida con las monedas del nivel y carga la siguiente escena. Responsable: Briana Chang.
public sealed class LevelExit : MonoBehaviour
{
    [SerializeField] private int requiredCoins = 20;
    [SerializeField] private bool enterWithDown;
    [SerializeField] private LevelGameOver level;
    [SerializeField] private TMP_Text objective;
    [SerializeField] private string nextScene;
    [SerializeField] private GameObject victoryPanel;

    [SerializeField] private Collider2D tubePlatform;

    private bool completed;
    private GameManager manager;
    private PlayerVitals nearbyPlayer;
    private int Coins => GameManager.Instance.Stats.Coins - level.InitialCoins;

    public int RequiredCoins
    {
        get => requiredCoins;
        set => requiredCoins = Mathf.Max(0, value);
    }

    private void Start()
    {
        RequiredCoins = requiredCoins;
        manager = GameManager.Instance;
        manager.CoinsChanged += Refresh;
        Refresh(manager.Stats.Coins);
    }

    private void OnDestroy()
    {
        if (manager)
            manager.CoinsChanged -= Refresh;
    }

    private void Refresh(int totalCoins)
    {
        int coins = totalCoins - level.InitialCoins;
        if (!enterWithDown)
        {
            objective.text = "Entra por la puerta del castillo.";
            return;
        }

        objective.text = coins >= RequiredCoins ? "Tubo abierto. Baja por el tubo al final."
            : $"Recoge monedas para abrir el tubo ({coins}/{RequiredCoins})";
    }

    private void Update()
    {
        if (enterWithDown && Input.GetKeyDown(KeyCode.DownArrow))
            TryEnter(nearbyPlayer);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.TryGetComponent(out PlayerVitals player))
            return;
        nearbyPlayer = player;
        if (!enterWithDown)
            TryEnter(player);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (nearbyPlayer && other.gameObject == nearbyPlayer.gameObject)
            nearbyPlayer = null;
    }

    private void TryEnter(PlayerVitals player)
    {
        if (completed || Time.timeScale <= 0f || Coins < RequiredCoins || !player || player.Health <= 0)
            return;

        if (tubePlatform && !player.IsStandingOn(tubePlatform))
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
