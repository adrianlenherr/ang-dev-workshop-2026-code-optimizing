export function run(rows: any[], ui: any, api: any) {
  rows.forEach((r) => {
    const t = r.Table || "OCRD";
    const a = r.Alias || "";
    const d = r.Description || "";
    const v = r.ValidValues || [];

    console.log("load metadata", t, a);

    if (t === "OCRD") {
      ui.customerFields.push(a);
    } else if (t === "OITM") {
      ui.itemFields.push(a);
    } else if (t === "ORDR") {
      ui.orderFields.push(a);
    }

    api.cache[a] = {
      t,
      d,
      values: v
    };

    if (a.indexOf("U_") !== 0) {
      console.log("not sap udf maybe");
    }

    if (d === "") {
      console.log("no description");
    }
  });
}