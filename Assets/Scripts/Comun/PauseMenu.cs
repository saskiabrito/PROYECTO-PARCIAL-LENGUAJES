using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Pausa los niveles y permite volver al menú principal. Responsable: Briana Chang.
public sealed class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button menuButton;

    private const string MenuScene = "MenuPrincipal";
    private bool paused;
    private float previousTimeScale;
    private GameObject previousSelection;

    private void Update()
    {
        if (Keyboard.current?.escapeKey.wasPressedThisFrame == true)
            Toggle();
    }

    private void Toggle()
    {
        if (paused)
        {
            Resume();
            return;
        }

        if (Time.timeScale <= 0f)
            return;

        previousSelection = EventSystem.current?.currentSelectedGameObject;
        previousTimeScale = Time.timeScale;
        paused = true;
        Time.timeScale = 0f;
        panel.SetActive(true);
        menuButton.interactable = Application.CanStreamedLevelBeLoaded(MenuScene);
        EventSystem.current?.SetSelectedGameObject(resumeButton.gameObject);
    }

    public void Resume()
    {
        if (!paused)
            return;

        paused = false;
        Time.timeScale = previousTimeScale;
        panel.SetActive(false);
        EventSystem.current?.SetSelectedGameObject(previousSelection);
    }

    public void ReturnToMenu()
    {
        if (!paused || !Application.CanStreamedLevelBeLoaded(MenuScene))
            return;

        Resume();
        SceneManager.LoadScene(MenuScene);
    }

    private void OnDisable() => Resume();
}
