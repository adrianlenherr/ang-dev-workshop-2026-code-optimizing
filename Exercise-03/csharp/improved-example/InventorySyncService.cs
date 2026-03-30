using System;
using System.Collections.Generic;

namespace Workshop.CodeReadability.Improved;

public class InventorySyncService
{
    private const decimal LowStockThreshold = 5m;

    private readonly Dictionary<string, decimal> inventoryByItemAndWarehouse = new();

    public void SynchronizeStock(IEnumerable<InventorySnapshot> snapshots)
    {
        foreach (var snapshot in snapshots)
        {
            var normalizedQuantity = NormalizeQuantity(snapshot.Quantity);
            inventoryByItemAndWarehouse[BuildStorageKey(snapshot.ItemCode, snapshot.WarehouseCode)] = normalizedQuantity;

            Console.WriteLine($"Item {snapshot.ItemCode} in warehouse {snapshot.WarehouseCode}: {DescribeStockLevel(normalizedQuantity)}");
            Console.WriteLine($"Category: {ClassifyItem(snapshot.ItemCode)}");
        }
    }

    private static decimal NormalizeQuantity(decimal quantity)
    {
        return quantity < 0 ? 0 : quantity;
    }

    private static string DescribeStockLevel(decimal quantity)
    {
        if (quantity == 0)
        {
            return "Out of stock";
        }

        if (quantity < LowStockThreshold)
        {
            return "Low stock";
        }

        return "Available";
    }

    private static string ClassifyItem(string itemCode)
    {
        if (itemCode.StartsWith("RM", StringComparison.OrdinalIgnoreCase))
        {
            return "Raw material";
        }

        if (itemCode.StartsWith("FG", StringComparison.OrdinalIgnoreCase))
        {
            return "Finished good";
        }

        if (itemCode.Contains("TEST", StringComparison.OrdinalIgnoreCase))
        {
            return "Test item";
        }

        return "Unclassified";
    }

    private static string BuildStorageKey(string itemCode, string warehouseCode)
    {
        return $"{itemCode}-{warehouseCode}";
    }
}

public record InventorySnapshot(string ItemCode, string WarehouseCode, decimal Quantity);