using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Controla la derrota, el reinicio y la música de este nivel. Responsable: Briana Chang.
public class LevelGameOver : MonoBehaviour
{
    [SerializeField] private GameObject gameOverPanel;

    [SerializeField] private AudioSource backgroundMusic;

    private int initialHealth;
    private int initialScore;
    private RunStats initialStats;
    private List<InventoryItemEntry> initialInventory;
    public int InitialCoins => initialStats.Coins;

    private void Awake()
    {
        GameManager manager = GameManager.Instance;
        initialHealth = manager.Health;
        initialScore = manager.Score;
        initialStats = manager.Stats;
        initialInventory = manager.Inventory.ExportToList();
    }

    private bool gameOver;
    private float previousTimeScale;

    public void GameOver() => PauseForResult(gameOverPanel);

    public void PauseForResult(GameObject panel)
    {
        if (gameOver)
            return;

        gameOver = true;
        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;
        panel.SetActive(true);
        if (backgroundMusic)
            backgroundMusic.Stop();
    }

    private void Update()
    {
        if (!gameOver)
            GameManager.Instance.TrackPlayTime(Time.deltaTime);

        if (gameOver && Input.GetKeyDown(KeyCode.R))
            RestartGame();
    }

    public void RestartGame()
    {
        GameManager.Instance.RestoreProgress(initialHealth, initialScore, initialStats, initialInventory);
        if (gameOver)
            Time.timeScale = previousTimeScale;
        gameOver = false;
        SceneManager.LoadScene(gameObject.scene.buildIndex);
    }

    public void ReturnToMainMenu()
    {
        if (gameOver && Application.CanStreamedLevelBeLoaded("MenuPrincipal"))
            SceneManager.LoadScene("MenuPrincipal");
    }

    private void OnDestroy()
    {
        if (gameOver)
            Time.timeScale = previousTimeScale;
    }
}
