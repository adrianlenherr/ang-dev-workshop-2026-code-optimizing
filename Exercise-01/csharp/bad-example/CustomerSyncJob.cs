using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;

namespace Workshop.CodeReadability.Bad;

public class CustomerSyncJob
{
    public void DoIt(List<Dictionary<string, object>> a, string u, string c, bool x, bool y)
    {
        var http = new HttpClient();
        var ok = 0;
        var bad = 0;
        Console.WriteLine("start");
        if (a != null)
        {
            for (var i = 0; i < a.Count; i++)
            {
                var r = a[i];
                var cd = r.ContainsKey("CardCode") ? Convert.ToString(r["CardCode"]) : "";
                var nm = r.ContainsKey("Name") ? Convert.ToString(r["Name"]) : "";
                var em = r.ContainsKey("Email") ? Convert.ToString(r["Email"]) : "";
                var cc = r.ContainsKey("Country") ? Convert.ToString(r["Country"]) : "DE";
                var gp = r.ContainsKey("Group") ? Convert.ToString(r["Group"]) : "C";
                var frozen = r.ContainsKey("Frozen") ? Convert.ToString(r["Frozen"]) : "N";

                Console.WriteLine("customer " + i + " " + cd + " " + nm + " " + em);

                if (cd == null || cd == "")
                {
                    cd = "CUST-" + DateTime.Now.Ticks;
                }

                if (nm == null || nm == "")
                {
                    nm = "NA";
                }

                if (x)
                {
                    Console.WriteLine("special mode 1");
                }
                else
                {
                    Console.WriteLine("special mode 2");
                }

                if (frozen == "Y")
                {
                    Console.WriteLine("ignore maybe but not always");
                    if (y)
                    {
                        Console.WriteLine("still send because y=true");
                    }
                    else
                    {
                        bad++;
                        continue;
                    }
                }

                var body = "{" +
                           "\"CardCode\":\"" + cd + "\"," +
                           "\"CardName\":\"" + nm + "\"," +
                           "\"MailAddress\":\"" + em + "\"," +
                           "\"GroupCode\":\"" + gp + "\"," +
                           "\"Country\":\"" + cc + "\"," +
                           "\"U_Source\":\"WEB\"" +
                           "}";

                if (cc == "DE")
                {
                    body = body.Replace("}", ",\"Currency\":\"EUR\"}");
                }
                else if (cc == "US")
                {
                    body = body.Replace("}", ",\"Currency\":\"USD\"}");
                }
                else if (cc == "CH")
                {
                    body = body.Replace("}", ",\"Currency\":\"CHF\"}");
                }
                else
                {
                    body = body.Replace("}", ",\"Currency\":\"EUR\"}");
                }

                var req = new HttpRequestMessage(HttpMethod.Post, u + "/BusinessPartners");
                req.Headers.Add("B1S-Session", c);
                req.Content = new StringContent(body, Encoding.UTF8, "application/json");

                try
                {
                    var resp = http.Send(req);
                    var txt = resp.Content.ReadAsStringAsync().Result;
                    Console.WriteLine(txt);
                    if (resp.IsSuccessStatusCode)
                    {
                        ok++;
                        if (em != null && em.Contains("@"))
                        {
                            var noteReq = new HttpRequestMessage(HttpMethod.Post, u + "/Notes");
                            noteReq.Headers.Add("B1S-Session", c);
                            noteReq.Content = new StringContent("{\"CardCode\":\"" + cd + "\",\"Text\":\"Synced from webshop\"}", Encoding.UTF8, "application/json");
                            var noteResp = http.Send(noteReq);
                            Console.WriteLine(noteResp.Content.ReadAsStringAsync().Result);
                        }
                        else
                        {
                            Console.WriteLine("mail weird");
                        }
                    }
                    else
                    {
                        bad++;
                        Console.WriteLine("error status " + resp.StatusCode);
                        if (txt.Contains("already exists"))
                        {
                            var patch = new HttpRequestMessage(new HttpMethod("PATCH"), u + "/BusinessPartners('" + cd + "')");
                            patch.Headers.Add("B1S-Session", c);
                            patch.Content = new StringContent(body, Encoding.UTF8, "application/json");
                            var resp2 = http.Send(patch);
                            Console.WriteLine(resp2.Content.ReadAsStringAsync().Result);
                            if (resp2.IsSuccessStatusCode)
                            {
                                ok++;
                            }
                            else
                            {
                                bad++;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    bad++;
                    Console.WriteLine(ex.Message);
                    Console.WriteLine(ex.StackTrace);
                }

                if (gp == "A")
                {
                    Console.WriteLine("vip maybe");
                }
                else if (gp == "B")
                {
                    Console.WriteLine("normal maybe");
                }
                else if (gp == "C")
                {
                    Console.WriteLine("other maybe");
                }
                else
                {
                    Console.WriteLine("something");
                }
            }
        }

        Console.WriteLine("done " + ok + " " + bad);
    }
}