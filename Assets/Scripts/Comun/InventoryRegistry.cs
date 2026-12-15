using System;
using System.Collections.Generic;
using System.Linq;

// Propósito: Gestiona el inventario de objetos recolectados mediante colecciones genéricas y consultas LINQ. | Autor: Saskia
public sealed class InventoryRegistry
{
    private readonly Dictionary<string, InventoryItemEntry> entriesById = new Dictionary<string, InventoryItemEntry>(StringComparer.OrdinalIgnoreCase);

    public int DistinctItemCount => entriesById.Count;

    public void Clear() => entriesById.Clear();

    public void AddItem(string itemId, string displayName, string category, int unitValue, int quantity = 1)
    {
        if (string.IsNullOrWhiteSpace(itemId) || quantity <= 0)
            return;

        string normalizedId = itemId.Trim();
        if (entriesById.TryGetValue(normalizedId, out InventoryItemEntry existing))
        {
            existing.Quantity += quantity;
            if (unitValue > existing.UnitValue)
                existing.UnitValue = unitValue;
            return;
        }

        entriesById[normalizedId] = new InventoryItemEntry(normalizedId, displayName, category, unitValue, quantity);
    }

    public int GetItemQuantity(string itemId)
    {
        if (string.IsNullOrWhiteSpace(itemId))
            return 0;

        return entriesById.TryGetValue(itemId.Trim(), out InventoryItemEntry entry) ? entry.Quantity : 0;
    }

    public int GetTotalItemCount()
    {
        return entriesById.Values.Sum(entry => entry.Quantity);
    }

    public int GetTotalScoreFromItems()
    {
        return entriesById.Values.Sum(entry => entry.Quantity * entry.UnitValue);
    }

    public int GetItemCountByCategory(string category)
    {
        if (string.IsNullOrWhiteSpace(category))
            return 0;

        return entriesById.Values
            .Where(entry => string.Equals(entry.Category, category.Trim(), StringComparison.OrdinalIgnoreCase))
            .Sum(entry => entry.Quantity);
    }

    public List<InventoryItemEntry> GetItemsByCategory(string category)
    {
        if (string.IsNullOrWhiteSpace(category))
            return new List<InventoryItemEntry>();

        return entriesById.Values
            .Where(entry => string.Equals(entry.Category, category.Trim(), StringComparison.OrdinalIgnoreCase))
            .OrderBy(entry => entry.DisplayName)
            .ToList();
    }

    public List<InventoryItemEntry> GetItemsOrderedByValue()
    {
        return entriesById.Values
            .Where(entry => entry.Quantity > 0)
            .OrderByDescending(entry => entry.Quantity * entry.UnitValue)
            .ThenBy(entry => entry.DisplayName)
            .ToList();
    }

    public List<InventoryItemEntry> ExportToList()
    {
        return entriesById.Values
            .Select(entry => new InventoryItemEntry(entry.ItemId, entry.DisplayName, entry.Category, entry.UnitValue, entry.Quantity))
            .ToList();
    }

    public void LoadFromList(IEnumerable<InventoryItemEntry> items)
    {
        entriesById.Clear();
        if (items == null)
            return;

        foreach (InventoryItemEntry item in items)
        {
            if (item == null || item.Quantity <= 0)
                continue;

            AddItem(item.ItemId, item.DisplayName, item.Category, item.UnitValue, item.Quantity);
        }
    }
}
