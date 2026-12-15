using System;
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

        RunStats stats = manager.Stats;
        TimeSpan elapsed = TimeSpan.FromSeconds(stats.PlaySeconds);
        int relics = registry.GetItemCountByCategory(highlightedCategory);
        List<InventoryItemEntry> orderedItems = registry.GetItemsOrderedByValue();

        if (summaryText)
        {
            summaryText.text =
                $"<size=34>Puntaje: <color=#FFE89D>{manager.Score}</color></size>\n" +
                $"Monedas: {stats.Coins}     Enemigos eliminados: {stats.EnemiesDefeated}\n" +
                $"Vidas restantes: {manager.Health}/{GameManager.MaxHealth}     Vidas perdidas: {stats.LivesLost}\n" +
                $"Tiempo: {(int)elapsed.TotalMinutes}:{elapsed.Seconds:00}     Reliquias: {relics}";
        }

        if (inventoryBreakdownText)
        {
            if (orderedItems.Count == 0)
            {
                inventoryBreakdownText.text = string.Empty;
                return;
            }

            StringBuilder builder = new StringBuilder("Inventario\n");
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
        SaveSystem.DeleteSaveFile();
        SceneManager.LoadScene(MainMenuScene);
    }
}
