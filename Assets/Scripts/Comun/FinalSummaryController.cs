using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

// Propósito: Muestra el resumen final de la partida usando consultas LINQ sobre el inventario global. | Autor: Saskia
public sealed class FinalSummaryController : MonoBehaviour
{
    [SerializeField] private string mainMenuScene = "MenuPrincipal";
    [SerializeField] private string firstLevelScene = "SampleScene";
    [SerializeField] private string highlightedCategory = "Reliquia";
    [SerializeField] private TMP_Text summaryText;
    [SerializeField] private TMP_Text inventoryBreakdownText;

    public string MainMenuScene
    {
        get => mainMenuScene;
        set => mainMenuScene = string.IsNullOrWhiteSpace(value) ? "MenuPrincipal" : value.Trim();
    }

    public string FirstLevelScene
    {
        get => firstLevelScene;
        set => firstLevelScene = string.IsNullOrWhiteSpace(value) ? "SampleScene" : value.Trim();
    }

    private void Start()
    {
        Time.timeScale = 1f;
        RenderSummary();
    }

    public void RenderSummary()
    {
        GameManager manager = GameManager.Instance;
        InventoryRegistry registry = manager.Inventory;

        int totalItems = registry.GetTotalItemCount();
        int inventoryPoints = registry.GetTotalScoreFromItems();
        int categoryItems = registry.GetItemCountByCategory(highlightedCategory);
        List<InventoryItemEntry> orderedItems = registry.GetItemsOrderedByValue();

        if (summaryText)
        {
            summaryText.text =
                $"¡Misión Completada!\n" +
                $"Puntaje total: {manager.Score}\n" +
                $"Vidas restantes: {manager.Health}/{GameManager.MaxHealth}\n" +
                $"Objetos especiales ({highlightedCategory}): {categoryItems}\n" +
                $"Total en inventario: {totalItems} ({inventoryPoints} pts extra)";
        }

        if (inventoryBreakdownText)
        {
            if (orderedItems.Count == 0)
            {
                inventoryBreakdownText.text = "No se registraron objetos especiales en el inventario.";
                return;
            }

            StringBuilder builder = new StringBuilder();
            foreach (string line in orderedItems.Select(item =>
                $"- {item.DisplayName} [{item.Category}] x{item.Quantity} = {item.Quantity * item.UnitValue} pts"))
            {
                builder.AppendLine(line);
            }

            inventoryBreakdownText.text = builder.ToString().TrimEnd();
        }
    }

    public void PlayAgain()
    {
        Time.timeScale = 1f;
        SaveSystem.DeleteSaveFile();
        GameManager.Instance.StartNewGame();
        SceneManager.LoadScene(FirstLevelScene);
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(MainMenuScene);
    }
}
