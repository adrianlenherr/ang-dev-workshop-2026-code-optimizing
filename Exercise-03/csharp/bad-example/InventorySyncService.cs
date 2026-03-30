using System;
using System.Collections.Generic;

namespace Workshop.CodeReadability.Bad;

public class InventorySyncService
{
    private Dictionary<string, decimal> m = new Dictionary<string, decimal>();

    public void Go(List<Dictionary<string, object>> data)
    {
        foreach (var x in data)
        {
            var i = x["ItemCode"].ToString();
            var w = x["WhsCode"].ToString();
            var q = Convert.ToDecimal(x["Qty"]);
            var key = i + "-" + w;
            if (!m.ContainsKey(key))
            {
                m.Add(key, 0);
            }

            m[key] = q;
            Console.WriteLine("item " + i + " warehouse " + w + " qty " + q);

            if (w == "01")
            {
                if (q < 0)
                {
                    Console.WriteLine("negative in main");
                    q = 0;
                    m[key] = q;
                }
                else
                {
                    if (q == 0)
                    {
                        Console.WriteLine("out");
                    }
                    else
                    {
                        if (q < 5)
                        {
                            Console.WriteLine("low");
                        }
                        else
                        {
                            Console.WriteLine("ok");
                        }
                    }
                }
            }

            if (w == "02")
            {
                if (q < 0)
                {
                    Console.WriteLine("negative in second");
                    q = 0;
                    m[key] = q;
                }
                else
                {
                    if (q == 0)
                    {
                        Console.WriteLine("out");
                    }
                    else
                    {
                        if (q < 5)
                        {
                            Console.WriteLine("low");
                        }
                        else
                        {
                            Console.WriteLine("ok");
                        }
                    }
                }
            }

            if (i.StartsWith("RM"))
            {
                Console.WriteLine("raw mat");
            }
            if (i.StartsWith("FG"))
            {
                Console.WriteLine("finished");
            }
            if (i.Contains("TEST"))
            {
                Console.WriteLine("ignore maybe later");
            }
        }
    }
}