using UnityEngine;
using UnityEngine.SceneManagement;

// Propósito: Sincroniza el estado de la Escena 2 con el GameManager y guarda punto de control en JSON. | Autor: Saskia
public sealed class SceneTwoBootstrap : MonoBehaviour
{
    [SerializeField] private string mainMenuSceneName = "MenuPrincipal";
    [SerializeField] private bool saveOnSceneStart = true;

    public string MainMenuSceneName
    {
        get => mainMenuSceneName;
        set => mainMenuSceneName = string.IsNullOrWhiteSpace(value) ? "MenuPrincipal" : value.Trim();
    }

    private void Start()
    {
        MainMenuSceneName = mainMenuSceneName;
        string sceneName = gameObject.scene.name;
        GameManager.Instance.SetCurrentScene(sceneName);

        if (saveOnSceneStart)
            GameManager.Instance.SaveProgress(sceneName);
    }

    public void SaveCheckpoint()
    {
        GameManager.Instance.SaveProgress(gameObject.scene.name);
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        if (Application.CanStreamedLevelBeLoaded(MainMenuSceneName))
            SceneManager.LoadScene(MainMenuSceneName);
    }
}
