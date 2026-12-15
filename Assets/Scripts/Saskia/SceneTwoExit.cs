using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

// Propósito: Valida el objetivo de la Escena 2 con LINQ, guarda el progreso en JSON y carga el tramo final. | Autor: Saskia
[RequireComponent(typeof(Collider2D))]
public sealed class SceneTwoExit : MonoBehaviour
{
    [SerializeField] private string requiredCategory = "Reliquia";
    [SerializeField] private int requiredRelics = 3;
    [SerializeField] private List<InteractableBase> requiredMechanisms = new List<InteractableBase>();
    [SerializeField] private SpriteRenderer doorRenderer;
    [SerializeField] private TMP_Text objectiveText;
    [SerializeField] private string nextSceneName = "EscenaFinal";
    [SerializeField] private LevelGameOver levelManager;
    [SerializeField] private GameObject fallbackVictoryPanel;

    [SerializeField] private Collider2D tubePlatform;

    private bool completed;
    private PlayerVitals nearbyPlayer;

    public string RequiredCategory
    {
        get => requiredCategory;
        set => requiredCategory = string.IsNullOrWhiteSpace(value) ? "Reliquia" : value.Trim();
    }

    public int RequiredRelics
    {
        get => requiredRelics;
        set => requiredRelics = Mathf.Max(0, value);
    }

    public string NextSceneName
    {
        get => nextSceneName;
        set => nextSceneName = string.IsNullOrWhiteSpace(value) ? "EscenaFinal" : value.Trim();
    }

    private void Awake()
    {
        RequiredCategory = requiredCategory;
        RequiredRelics = requiredRelics;
        NextSceneName = nextSceneName;
    }

    private void OnEnable()
    {
        GameManager manager = GameManager.Instance;
        if (manager)
            manager.InventoryChanged += RefreshObjective;

        foreach (InteractableBase mechanism in requiredMechanisms)
        {
            if (mechanism)
                mechanism.StateChanged += HandleMechanismChanged;
        }

        RefreshObjective();
    }

    private void OnDisable()
    {
        if (GameManager.Instance)
            GameManager.Instance.InventoryChanged -= RefreshObjective;

        foreach (InteractableBase mechanism in requiredMechanisms)
        {
            if (mechanism)
                mechanism.StateChanged -= HandleMechanismChanged;
        }
    }

    private void HandleMechanismChanged(InteractableBase _) => RefreshObjective();

    private void RefreshObjective()
    {
        int collectedRelics = GameManager.Instance.Inventory.GetItemCountByCategory(RequiredCategory);
        int activeMechanisms = requiredMechanisms.Count(mechanism => mechanism != null && mechanism.IsActive);
        int totalMechanisms = requiredMechanisms.Count(mechanism => mechanism != null);

        bool unlocked = collectedRelics >= RequiredRelics && activeMechanisms >= totalMechanisms;

        if (doorRenderer)
            doorRenderer.color = unlocked ? new Color(0.4f, 1f, 0.5f, 1f) : new Color(1f, 0.55f, 0.35f, 1f);

        if (objectiveText)
        {
            objectiveText.text = unlocked
                ? "Tubo abierto. Baja para volver al castillo."
                : $"Reliquias: {collectedRelics}/{RequiredRelics} | Palancas: {activeMechanisms}/{totalMechanisms}";
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.DownArrow))
            TryEnter(nearbyPlayer);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out PlayerVitals player))
            nearbyPlayer = player;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (nearbyPlayer && other.gameObject == nearbyPlayer.gameObject)
            nearbyPlayer = null;
    }

    private void TryEnter(PlayerVitals player)
    {
        if (completed || Time.timeScale <= 0f || !player || player.Health <= 0)
            return;

        if (tubePlatform && !player.IsStandingOn(tubePlatform))
            return;

        int collectedRelics = GameManager.Instance.Inventory.GetItemCountByCategory(RequiredCategory);
        int activeMechanisms = requiredMechanisms.Count(mechanism => mechanism != null && mechanism.IsActive);
        int totalMechanisms = requiredMechanisms.Count(mechanism => mechanism != null);

        if (collectedRelics < RequiredRelics || activeMechanisms < totalMechanisms)
            return;

        completed = true;
        GameManager.Instance.SaveProgress(NextSceneName);

        if (Application.CanStreamedLevelBeLoaded(NextSceneName))
            SceneManager.LoadScene(NextSceneName);
        else if (levelManager && fallbackVictoryPanel)
            levelManager.PauseForResult(fallbackVictoryPanel);
    }
}
