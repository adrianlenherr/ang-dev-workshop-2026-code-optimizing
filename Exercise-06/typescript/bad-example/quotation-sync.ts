export function go(a: any[], u: string, s: string, f: boolean) {
  let ok = 0;
  let er = 0;

  for (const x of a) {
    const c = x.CardCode || "";
    const n = x.DocNum || 0;
    const lines = x.DocumentLines || [];
    let total = 0;
    let body = {
      CardCode: c,
      NumAtCard: x.ExtNo || "",
      DocDate: new Date().toISOString().slice(0, 10),
      U_Source: "PORTAL",
      DocumentLines: [] as any[]
    };

    for (const l of lines) {
      total += (l.Quantity || 0) * (l.UnitPrice || 0);
      body.DocumentLines.push({
        ItemCode: l.ItemCode,
        Quantity: l.Quantity,
        UnitPrice: l.UnitPrice,
        WarehouseCode: l.Whs || "01",
        DiscountPercent: l.Disc || 0
      });
    }

    if (total > 5000) {
      if (!f) {
        console.log("skip big one", n);
        er++;
        continue;
      } else {
        console.log("force mode for", n);
      }
    }

    if (!c) {
      console.log("missing bp");
    }

    console.log("POST", u + "/Quotations");
    console.log("session", s);
    console.log(JSON.stringify(body));

    if (JSON.stringify(body).includes("SRV")) {
      console.log("service item found");
    }

    ok++;
  }

  return { ok, er };
}