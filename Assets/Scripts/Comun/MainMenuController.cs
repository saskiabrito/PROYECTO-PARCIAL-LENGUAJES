using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Propósito: Controla los botones de nueva partida, continuar desde JSON y salir en el menú principal. | Autor: Saskia
public sealed class MainMenuController : MonoBehaviour
{
    [SerializeField] private string firstLevelScene = "SampleScene";
    [SerializeField] private Button continueButton;
    [SerializeField] private TMP_Text saveStatusText;

    public string FirstLevelScene
    {
        get => firstLevelScene;
        set => firstLevelScene = string.IsNullOrWhiteSpace(value) ? "SampleScene" : value.Trim();
    }

    private void Start()
    {
        Time.timeScale = 1f;
        RefreshContinueState();
    }

    public void RefreshContinueState()
    {
        bool hasSave = SaveSystem.TryLoadGame(out SaveGameData data);
        if (continueButton)
            continueButton.interactable = hasSave;

        if (saveStatusText)
        {
            saveStatusText.text = hasSave
                ? $"Partida guardada: {data.CurrentScene} | Puntos: {data.Score}"
                : "Sin partida guardada";
        }
    }

    public void StartNewGame()
    {
        Time.timeScale = 1f;
        SaveSystem.DeleteSaveFile();
        GameManager.Instance.StartNewGame();
        GameManager.Instance.SetCurrentScene(FirstLevelScene);
        SceneManager.LoadScene(FirstLevelScene);
    }

    public void ContinueGame()
    {
        Time.timeScale = 1f;
        if (!GameManager.Instance.LoadProgress(out string targetScene))
        {
            RefreshContinueState();
            return;
        }

        if (Application.CanStreamedLevelBeLoaded(targetScene))
            SceneManager.LoadScene(targetScene);
        else
            SceneManager.LoadScene(FirstLevelScene);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
