using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Controla el inicio, la carga de una partida y los créditos de Pocket Quest.
public sealed class MainMenu : MonoBehaviour
{
    [SerializeField] private string firstLevel = "SampleScene";
    [SerializeField] private GameObject menuPanel;
    [SerializeField] private GameObject creditsPanel;
    [SerializeField] private Button playButton;
    [SerializeField] private Button continueButton;
    [SerializeField] private Button creditsButton;
    [SerializeField] private Button backButton;
    [SerializeField] private Text status;

    private bool loading;

    private IPartidaGuardada SaveReader => GameManager.Instance.GetComponent<IPartidaGuardada>();

    private void Start()
    {
        continueButton.interactable = HasLoadableSave();
        status.text = continueButton.interactable ? string.Empty : "Sin partida guardada.";
        EventSystem.current?.SetSelectedGameObject(playButton.gameObject);
    }

    public void Play()
    {
        if (!CanOpen(firstLevel, "El primer nivel todavía no está disponible."))
            return;

        GameManager.Instance.StartNewGame();
        SaveReader?.PrepareNewGame(firstLevel);
        OpenScene(firstLevel);
    }

    public void Continue()
    {
        if (loading)
            return;

        var reader = SaveReader;
        if (reader == null || !HasLoadableSave() ||
            !reader.TryRestore(out string sceneName) || !IsPlayableScene(sceneName))
        {
            continueButton.interactable = false;
            status.text = "No hay una partida guardada.";
            return;
        }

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

    private bool HasLoadableSave()
    {
        var reader = SaveReader;
        return reader != null && reader.TryGetScene(out string sceneName) && IsPlayableScene(sceneName);
    }

    private static bool IsPlayableScene(string sceneName)
    {
        return !string.IsNullOrWhiteSpace(sceneName) &&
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
