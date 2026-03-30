type QuotationLine = {
  itemCode: string;
  quantity: number;
  unitPrice: number;
  warehouseCode: string;
  discountPercent: number;
};

type PortalQuotation = {
  cardCode: string;
  externalNumber: string;
  documentNumber: number;
  lines: QuotationLine[];
};

type SyncResult = {
  synchronized: number;
  skipped: number;
};

const DEFAULT_WAREHOUSE = "01";
const PORTAL_SOURCE = "PORTAL";
const APPROVAL_THRESHOLD = 5000;

export function synchronizeQuotations(
  quotations: PortalQuotation[],
  serviceLayerBaseUrl: string,
  sessionId: string,
  allowApprovalBypass: boolean
): SyncResult {
  let synchronized = 0;
  let skipped = 0;

  for (const quotation of quotations) {
    if (!quotation.cardCode) {
      console.log("Quotation skipped because CardCode is missing.");
      skipped++;
      continue;
    }

    if (requiresApproval(quotation) && !allowApprovalBypass) {
      console.log("Quotation skipped because approval is required.", quotation.documentNumber);
      skipped++;
      continue;
    }

    const payload = buildQuotationPayload(quotation);
    console.log("POST", `${serviceLayerBaseUrl}/Quotations`);
    console.log("session", sessionId);
    console.log(JSON.stringify(payload));
    synchronized++;
  }

  return { synchronized, skipped };
}

function requiresApproval(quotation: PortalQuotation): boolean {
  return calculateTotal(quotation) > APPROVAL_THRESHOLD;
}

function calculateTotal(quotation: PortalQuotation): number {
  return quotation.lines.reduce((total, line) => total + line.quantity * line.unitPrice, 0);
}

function buildQuotationPayload(quotation: PortalQuotation) {
  return {
    CardCode: quotation.cardCode,
    NumAtCard: quotation.externalNumber,
    DocDate: new Date().toISOString().slice(0, 10),
    U_Source: PORTAL_SOURCE,
    DocumentLines: quotation.lines.map((line) => ({
      ItemCode: line.itemCode,
      Quantity: line.quantity,
      UnitPrice: line.unitPrice,
      WarehouseCode: line.warehouseCode || DEFAULT_WAREHOUSE,
      DiscountPercent: line.discountPercent
    }))
  };
}