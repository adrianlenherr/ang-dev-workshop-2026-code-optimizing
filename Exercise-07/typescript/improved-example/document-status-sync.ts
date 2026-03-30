type SourceDocumentStatus = "O" | "C" | "X";
type MappingMode = "approval" | "fulfillment";
type DocumentType = "ORD" | "DLN" | "INV";

type SourceDocument = {
  documentNumber: number;
  status: SourceDocumentStatus;
  documentType: DocumentType;
  externalReference: string;
};

type SyncedStatus = {
  documentNumber: number;
  sourceStatus: SourceDocumentStatus;
  targetStatus: string;
  documentType: DocumentType;
  externalReference: string;
};

export function synchronizeDocumentStatuses(rows: SourceDocument[], mode: MappingMode): SyncedStatus[] {
  return rows.map((row) => {
    const targetStatus = mapTargetStatus(row.status, mode);
    console.log(describeDocumentType(row.documentType), row.documentNumber, targetStatus);

    return {
      documentNumber: row.documentNumber,
      sourceStatus: row.status,
      targetStatus,
      documentType: row.documentType,
      externalReference: row.externalReference
    };
  });
}

function mapTargetStatus(status: SourceDocumentStatus, mode: MappingMode): string {
  if (mode === "approval") {
    return mapApprovalStatus(status);
  }

  return mapFulfillmentStatus(status);
}

function mapApprovalStatus(status: SourceDocumentStatus): string {
  switch (status) {
    case "O":
      return "RELEASED";
    case "C":
      return "DONE";
    case "X":
      return "ERROR";
  }
}

function mapFulfillmentStatus(status: SourceDocumentStatus): string {
  switch (status) {
    case "O":
      return "PENDING";
    case "C":
      return "FINISHED";
    case "X":
      return "FAILED";
  }
}

function describeDocumentType(documentType: DocumentType): string {
  switch (documentType) {
    case "ORD":
      return "order";
    case "DLN":
      return "delivery";
    case "INV":
      return "invoice";
  }
}