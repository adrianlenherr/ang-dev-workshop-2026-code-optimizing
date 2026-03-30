type UserDefinedFieldMetadata = {
  tableName: string;
  alias: string;
  description: string;
  validValues: string[];
};

type UserInterfaceFieldRegistry = {
  customerFields: string[];
  itemFields: string[];
  orderFields: string[];
};

type MetadataCache = {
  [alias: string]: {
    tableName: string;
    description: string;
    validValues: string[];
  };
};

const CUSTOMER_TABLE = "OCRD";
const ITEM_TABLE = "OITM";
const SALES_ORDER_TABLE = "ORDR";

export function distributeUserDefinedFields(
  metadataRows: UserDefinedFieldMetadata[],
  uiRegistry: UserInterfaceFieldRegistry,
  metadataCache: MetadataCache
): void {
  metadataRows.forEach((metadata) => {
    registerFieldForUserInterface(metadata, uiRegistry);
    metadataCache[metadata.alias] = {
      tableName: metadata.tableName,
      description: metadata.description,
      validValues: metadata.validValues
    };
  });
}

function registerFieldForUserInterface(
  metadata: UserDefinedFieldMetadata,
  uiRegistry: UserInterfaceFieldRegistry
): void {
  switch (metadata.tableName) {
    case CUSTOMER_TABLE:
      uiRegistry.customerFields.push(metadata.alias);
      break;
    case ITEM_TABLE:
      uiRegistry.itemFields.push(metadata.alias);
      break;
    case SALES_ORDER_TABLE:
      uiRegistry.orderFields.push(metadata.alias);
      break;
  }
}