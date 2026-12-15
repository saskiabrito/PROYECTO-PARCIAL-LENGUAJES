using System;
using UnityEngine;

// Propósito: Representa una entrada encapsulada de un objeto dentro del inventario global. | Autor: Saskia
[Serializable]
public sealed class InventoryItemEntry
{
    [SerializeField] private string itemId;
    [SerializeField] private string displayName;
    [SerializeField] private string category;
    [SerializeField] private int unitValue;
    [SerializeField] private int quantity;

    public string ItemId
    {
        get => itemId;
        set => itemId = string.IsNullOrWhiteSpace(value) ? "sin_id" : value.Trim();
    }

    public string DisplayName
    {
        get => displayName;
        set => displayName = string.IsNullOrWhiteSpace(value) ? "Objeto" : value.Trim();
    }

    public string Category
    {
        get => category;
        set => category = string.IsNullOrWhiteSpace(value) ? "General" : value.Trim();
    }

    public int UnitValue
    {
        get => unitValue;
        set => unitValue = Mathf.Max(0, value);
    }

    public int Quantity
    {
        get => quantity;
        set => quantity = Mathf.Max(0, value);
    }

    public InventoryItemEntry()
    {
    }

    public InventoryItemEntry(string itemId, string displayName, string category, int unitValue, int quantity)
    {
        ItemId = itemId;
        DisplayName = displayName;
        Category = category;
        UnitValue = unitValue;
        Quantity = quantity;
    }
}
