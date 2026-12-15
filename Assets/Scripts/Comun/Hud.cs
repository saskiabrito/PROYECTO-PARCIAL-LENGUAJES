using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Actualiza los corazones y las monedas al recibir eventos de la partida. Responsable: Briana Chang.
public sealed class Hud : MonoBehaviour
{
    [SerializeField] private Sprite fullHeart;
    [SerializeField] private Sprite emptyHeart;
    [SerializeField] private Image[] hearts;
    [SerializeField] private TMP_Text scoreText;

    [SerializeField] private PauseMenu pauseMenuPrefab;

    private GameManager manager;
    private PauseMenu pauseMenu;

    private void Start()
    {
        var canvas = GetComponentInParent<Canvas>();
        if (pauseMenuPrefab && canvas)
            pauseMenu = Instantiate(pauseMenuPrefab, canvas.rootCanvas.transform);
    }

    private void OnDestroy()
    {
        if (pauseMenu)
            Destroy(pauseMenu.gameObject);
    }

    private void OnEnable()
    {
        manager = GameManager.Instance;
        if (!manager)
            return;

        manager.HealthChanged += RefreshHearts;
        manager.ScoreChanged += RefreshScore;
        RefreshHearts(manager.Health);
        RefreshScore(manager.Score);
    }

    private void OnDisable()
    {
        if (!manager)
            return;

        manager.HealthChanged -= RefreshHearts;
        manager.ScoreChanged -= RefreshScore;
    }

    private void RefreshHearts(int health)
    {
        for (int index = 0; index < hearts.Length; index++)
            hearts[index].sprite = index < health ? fullHeart : emptyHeart;
    }

    private void RefreshScore(int score) => scoreText.text = $"×{score}";
}
