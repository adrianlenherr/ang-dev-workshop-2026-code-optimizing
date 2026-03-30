using System;
using System.Collections.Generic;
using System.Text.Json;

namespace Workshop.CodeReadability.Improved;

public class SalesOrderImportService
{
    private const decimal ApprovalThreshold = 10000m;
    private const string MainWarehouse = "01";
    private const string DefaultPaymentTerms = "30";

    public void ImportOrders(IEnumerable<MarketplaceOrder> marketplaceOrders, string serviceLayerBaseUrl, string sessionId, bool allowApprovalBypass)
    {
        foreach (var order in marketplaceOrders)
        {
            if (string.IsNullOrWhiteSpace(order.CardCode))
            {
                Console.WriteLine("Order skipped because CardCode is missing.");
                continue;
            }

            if (RequiresApproval(order) && !allowApprovalBypass)
            {
                Console.WriteLine($"Order for {order.CardCode} skipped because approval is required.");
                continue;
            }

            var payload = BuildOrderPayload(order);
            Console.WriteLine($"POST {serviceLayerBaseUrl}/Orders");
            Console.WriteLine($"Header B1S-Session={sessionId}");
            Console.WriteLine(payload);
        }
    }

    private static bool RequiresApproval(MarketplaceOrder order)
    {
        return CalculateTotal(order) > ApprovalThreshold && order.PaymentTermsCode == DefaultPaymentTerms;
    }

    private static decimal CalculateTotal(MarketplaceOrder order)
    {
        decimal total = 0;
        foreach (var line in order.Lines)
        {
            total += line.Quantity * line.UnitPrice;
        }

        return total;
    }

    private static string BuildOrderPayload(MarketplaceOrder order)
    {
        var payload = new
        {
            CardCode = order.CardCode,
            DocDueDate = DateTime.UtcNow.ToString("yyyy-MM-dd"),
            ShipToCode = order.ShipToCode,
            PaymentGroupCode = order.PaymentTermsCode,
            DocumentLines = order.Lines
        };

        return JsonSerializer.Serialize(payload);
    }

    public static MarketplaceOrder CreateFromRow(Dictionary<string, object> row)
    {
        var lines = (List<Dictionary<string, object>>)row["Lines"];
        var mappedLines = new List<OrderLine>();
        foreach (var line in lines)
        {
            mappedLines.Add(new OrderLine(
                Convert.ToString(line["ItemCode"]) ?? string.Empty,
                Convert.ToDecimal(line["Quantity"]),
                Convert.ToDecimal(line["Price"]),
                ReadString(row, "Warehouse", MainWarehouse)));
        }

        return new MarketplaceOrder(
            ReadString(row, "CardCode"),
            ReadString(row, "Payment", DefaultPaymentTerms),
            ReadString(row, "ShipTo", "MAIN"),
            mappedLines);
    }

    private static string ReadString(Dictionary<string, object> row, string key, string fallback = "")
    {
        return row.ContainsKey(key) ? Convert.ToString(row[key]) ?? fallback : fallback;
    }
}

public record MarketplaceOrder(string CardCode, string PaymentTermsCode, string ShipToCode, List<OrderLine> Lines);

public record OrderLine(string ItemCode, decimal Quantity, decimal UnitPrice, string WarehouseCode);