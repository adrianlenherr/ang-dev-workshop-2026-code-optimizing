using System;
using System.Collections.Generic;

namespace Workshop.CodeReadability.Bad;

public class SalesOrderImportService
{
    public void Run(List<Dictionary<string, object>> d, string sl, string ses, bool t)
    {
        var cnt = 0;
        foreach (var x in d)
        {
            var c = x.ContainsKey("CardCode") ? x["CardCode"]?.ToString() : "";
            var w = x.ContainsKey("Warehouse") ? x["Warehouse"]?.ToString() : "01";
            var p = x.ContainsKey("Payment") ? x["Payment"]?.ToString() : "30";
            var s = x.ContainsKey("ShipTo") ? x["ShipTo"]?.ToString() : "MAIN";
            var total = 0m;
            var lines = (List<Dictionary<string, object>>)x["Lines"];
            var body = "{\"CardCode\":\"" + c + "\",\"DocDueDate\":\"" + DateTime.Now.ToString("yyyy-MM-dd") + "\",\"DocumentLines\":[";

            for (var i = 0; i < lines.Count; i++)
            {
                var l = lines[i];
                var item = l.ContainsKey("ItemCode") ? l["ItemCode"]?.ToString() : "";
                var qty = l.ContainsKey("Quantity") ? Convert.ToDecimal(l["Quantity"]) : 0;
                var price = l.ContainsKey("Price") ? Convert.ToDecimal(l["Price"]) : 0;
                total += qty * price;
                body += "{\"ItemCode\":\"" + item + "\",\"Quantity\":" + qty + ",\"UnitPrice\":" + price + ",\"WarehouseCode\":\"" + w + "\"}";
                if (i < lines.Count - 1)
                {
                    body += ",";
                }
            }

            body += "]}";

            if (total > 10000)
            {
                if (p == "30")
                {
                    Console.WriteLine("need approval maybe");
                    if (t)
                    {
                        Console.WriteLine("test still sending");
                    }
                    else
                    {
                        Console.WriteLine("skip");
                        continue;
                    }
                }
            }

            if (c == "")
            {
                Console.WriteLine("missing bp");
            }
            else
            {
                Console.WriteLine("POST " + sl + "/Orders");
                Console.WriteLine(body);
                Console.WriteLine("header B1S-Session=" + ses);
                Console.WriteLine("payment=" + p);
                Console.WriteLine("shipto=" + s);
                if (w == "01")
                {
                    Console.WriteLine("main warehouse");
                }
                else if (w == "02")
                {
                    Console.WriteLine("second warehouse");
                }
                else
                {
                    Console.WriteLine("other warehouse");
                }

                if (body.Contains("DISC"))
                {
                    Console.WriteLine("has discount item");
                }
                if (body.Contains("FREIGHT"))
                {
                    Console.WriteLine("has freight item");
                }
                cnt++;
            }
        }

        Console.WriteLine("imported " + cnt);
    }
}