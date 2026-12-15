using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Controla el inicio, la carga de una partida y los créditos de Pocket Quest.
public sealed class MainMenu : MonoBehaviour
{
    [SerializeField] private string firstLevel = "SampleScene";
    [SerializeField] private MonoBehaviour saveReader;
    [SerializeField] private GameObject menuPanel;
    [SerializeField] private GameObject creditsPanel;
    [SerializeField] private Button playButton;
    [SerializeField] private Button continueButton;
    [SerializeField] private Button creditsButton;
    [SerializeField] private Button backButton;
    [SerializeField] private Text status;

    private bool loading;

    private void Start()
    {
        continueButton.interactable = TryGetSave(out _, out _, out _);
        status.text = continueButton.interactable ? string.Empty : "Sin partida guardada.";
        EventSystem.current?.SetSelectedGameObject(playButton.gameObject);
    }

    public void Play()
    {
        if (!CanOpen(firstLevel, "El primer nivel todavía no está disponible."))
            return;

        GameManager.Instance.StartNewGame();
        OpenScene(firstLevel);
    }

    public void Continue()
    {
        if (loading)
            return;

        if (!TryGetSave(out string sceneName, out int health, out int score))
        {
            continueButton.interactable = false;
            status.text = "No hay una partida guardada.";
            return;
        }

        GameManager.Instance.SetProgress(health, score);
        OpenScene(sceneName);
    }

    public void ShowCredits()
    {
        menuPanel.SetActive(false);
        creditsPanel.SetActive(true);
        EventSystem.current?.SetSelectedGameObject(backButton.gameObject);
    }

    public void CloseCredits()
    {
        creditsPanel.SetActive(false);
        menuPanel.SetActive(true);
        EventSystem.current?.SetSelectedGameObject(creditsButton.gameObject);
    }

    public void Quit() => Application.Quit();

    private bool TryGetSave(out string sceneName, out int health, out int score)
    {
        sceneName = string.Empty;
        health = score = 0;
        return saveReader is IPartidaGuardada reader &&
            reader.TryRead(out sceneName, out health, out score) &&
            health > 0 && !string.IsNullOrWhiteSpace(sceneName) &&
            SceneManager.GetActiveScene().name != sceneName &&
            Application.CanStreamedLevelBeLoaded(sceneName);
    }

    private bool CanOpen(string sceneName, string message)
    {
        if (loading)
            return false;
        if (Application.CanStreamedLevelBeLoaded(sceneName))
            return true;

        status.text = message;
        return false;
    }

    private void OpenScene(string sceneName)
    {
        loading = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }
}
