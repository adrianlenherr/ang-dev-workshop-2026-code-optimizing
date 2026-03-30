export function syncIt(rows: any[], mode: string) {
  const out: any[] = [];

  rows.forEach((r) => {
    let st = r.Status || "O";
    let target = "";

    if (mode === "a") {
      if (st === "O") {
        target = "RELEASED";
      } else if (st === "C") {
        target = "DONE";
      } else if (st === "X") {
        target = "ERROR";
      } else {
        target = "UNKNOWN";
      }
    } else if (mode === "b") {
      if (st === "O") {
        target = "PENDING";
      } else if (st === "C") {
        target = "FINISHED";
      } else if (st === "X") {
        target = "FAILED";
      } else {
        target = "OTHER";
      }
    } else {
      target = st;
    }

    if (r.DocType === "ORD") {
      console.log("order", r.DocNum, target);
    }
    if (r.DocType === "DLN") {
      console.log("delivery", r.DocNum, target);
    }
    if (r.DocType === "INV") {
      console.log("invoice", r.DocNum, target);
    }

    out.push({
      n: r.DocNum,
      s: st,
      t: target,
      d: r.DocType,
      x: r.U_Ext || ""
    });
  });

  return out;
}