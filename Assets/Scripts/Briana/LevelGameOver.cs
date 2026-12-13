using UnityEngine;
using UnityEngine.SceneManagement;

// Controla la derrota, el reinicio y la música de este nivel. Responsable: Briana Chang.
public class LevelGameOver : MonoBehaviour
{
    [SerializeField] private GameObject gameOverPanel;

    [SerializeField] private AudioSource backgroundMusic;

    private int initialHealth;
    public int InitialScore { get; private set; }

    private void Awake()
    {
        initialHealth = GameManager.Instance.Health;
        InitialScore = GameManager.Instance.Score;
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
        if (gameOver && Input.GetKeyDown(KeyCode.R))
            RestartGame();
    }

    public void RestartGame()
    {
        GameManager.Instance.SetProgress(initialHealth, InitialScore);
        if (gameOver)
            Time.timeScale = previousTimeScale;
        gameOver = false;
        SceneManager.LoadScene(gameObject.scene.buildIndex);
    }

    private void OnDestroy()
    {
        if (gameOver)
            Time.timeScale = previousTimeScale;
    }
}
