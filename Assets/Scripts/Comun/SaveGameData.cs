using System;
using System.Collections.Generic;
using UnityEngine;

// Propósito: Almacena el estado serializable de la partida para guardarlo y cargarlo en JSON. | Autor: Saskia
[Serializable]
public sealed class SaveGameData
{
    [SerializeField] private int health = GameManager.MaxHealth;
    [SerializeField] private int score;
    [SerializeField] private int coins;
    [SerializeField] private int enemiesDefeated;
    [SerializeField] private int livesLost;
    [SerializeField] private float playSeconds;

    public RunStats Stats
    {
        get => new RunStats(coins, enemiesDefeated, livesLost, playSeconds);
        set
        {
            coins = value.Coins;
            enemiesDefeated = value.EnemiesDefeated;
            livesLost = value.LivesLost;
            playSeconds = value.PlaySeconds;
        }
    }
    [SerializeField] private string currentScene = string.Empty;
    [SerializeField] private string savedAtUtc = string.Empty;
    [SerializeField] private List<InventoryItemEntry> inventoryItems = new List<InventoryItemEntry>();

    public int Health
    {
        get => health;
        set => health = Mathf.Clamp(value, 0, GameManager.MaxHealth);
    }

    public int Score
    {
        get => score;
        set => score = Mathf.Max(0, value);
    }

    public string CurrentScene
    {
        get => currentScene;
        set => currentScene = value ?? string.Empty;
    }

    public string SavedAtUtc
    {
        get => savedAtUtc;
        set => savedAtUtc = value ?? string.Empty;
    }

    public List<InventoryItemEntry> InventoryItems
    {
        get => inventoryItems ??= new List<InventoryItemEntry>();
        set => inventoryItems = value ?? new List<InventoryItemEntry>();
    }
}
