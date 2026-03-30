import java.math.BigDecimal;
import java.util.ArrayList;
import java.util.List;
import java.util.Map;

public class SupplierItemImportJob {

    private static final BigDecimal PREMIUM_PRICE_THRESHOLD = new BigDecimal("1000");
    private static final BigDecimal STANDARD_PRICE_THRESHOLD = new BigDecimal("100");
    private static final String DEFAULT_ITEM_GROUP = "100";
    private static final String DEFAULT_WAREHOUSE = "01";

    public void importItems(List<SupplierItemRow> supplierRows, String serviceLayerBaseUrl, String sessionId) {
        for (SupplierItemRow row : supplierRows) {
            SupplierItem item = mapRow(row);
            System.out.println("POST " + serviceLayerBaseUrl + "/Items");
            System.out.println("session=" + sessionId);
            System.out.println(buildPayload(item));
            System.out.println("price-band=" + classifyPriceBand(item.price()));
            System.out.println("vat-type=" + describeVat(item.vatCode()));
        }
    }

    public List<SupplierItemRow> mapRawRows(List<Map<String, Object>> rows) {
        List<SupplierItemRow> result = new ArrayList<>();
        for (Map<String, Object> row : rows) {
            result.add(new SupplierItemRow(
                readString(row, "ItemCode"),
                readString(row, "Name"),
                readString(row, "ItmsGrpCod", DEFAULT_ITEM_GROUP),
                new BigDecimal(readString(row, "Price", "0")),
                readString(row, "Vat", "19"),
                readString(row, "Whs", DEFAULT_WAREHOUSE)));
        }
        return result;
    }

    private SupplierItem mapRow(SupplierItemRow row) {
        String itemCode = row.itemCode().isBlank() ? "TMP-IMPORT-ITEM" : row.itemCode();
        String itemName = row.itemName().isBlank() ? "Unnamed Supplier Item" : row.itemName();
        return new SupplierItem(itemCode, itemName, row.itemGroupCode(), row.price(), row.vatCode(), row.defaultWarehouse());
    }

    private String buildPayload(SupplierItem item) {
        return "{" 
            + "\"ItemCode\":\"" + item.itemCode() + "\"," 
            + "\"ItemName\":\"" + item.itemName() + "\"," 
            + "\"ItemsGroupCode\":\"" + item.itemGroupCode() + "\"," 
            + "\"U_DefaultWhs\":\"" + item.defaultWarehouse() + "\"," 
            + "\"Price\":" + item.price() + "," 
            + "\"Vat\":\"" + item.vatCode() + "\"" 
            + "}";
    }

    private String classifyPriceBand(SupplierItem item) {
        if (item.price().compareTo(PREMIUM_PRICE_THRESHOLD) > 0) {
            return "premium";
        }

        if (item.price().compareTo(STANDARD_PRICE_THRESHOLD) > 0) {
            return "standard";
        }

        return "entry";
    }

    private String describeVat(String vatCode) {
        return switch (vatCode) {
            case "7" -> "reduced";
            case "0" -> "export";
            default -> "domestic";
        };
    }

    private String readString(Map<String, Object> row, String key) {
        return readString(row, key, "");
    }

    private String readString(Map<String, Object> row, String key, String fallback) {
        return row.containsKey(key) ? String.valueOf(row.get(key)) : fallback;
    }
}

record SupplierItemRow(String itemCode, String itemName, String itemGroupCode, BigDecimal price, String vatCode, String defaultWarehouse) {}

record SupplierItem(String itemCode, String itemName, String itemGroupCode, BigDecimal price, String vatCode, String defaultWarehouse) {}