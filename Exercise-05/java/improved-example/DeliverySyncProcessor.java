import java.util.ArrayList;
import java.util.List;
import java.util.Map;

public class DeliverySyncProcessor {

    public void synchronizeDeliveries(List<DeliveryDocument> deliveries, SyncOptions options, String initiatedBy) {
        for (DeliveryDocument delivery : deliveries) {
            if (!isEligibleForSync(delivery, options)) {
                System.out.println("skip " + delivery.documentNumber());
                continue;
            }

            System.out.println("send doc " + delivery.documentNumber() + " by " + initiatedBy);
            logLines(delivery.lines());
            System.out.println(describeDeliveryType(delivery.deliveryType()));
        }
    }

    public List<DeliveryDocument> mapRawDocuments(List<Map<String, Object>> rawDocuments) {
        List<DeliveryDocument> result = new ArrayList<>();
        for (Map<String, Object> document : rawDocuments) {
            List<Map<String, Object>> rawLines = (List<Map<String, Object>>) document.get("Lines");
            List<DeliveryLine> lines = new ArrayList<>();
            if (rawLines != null) {
                for (Map<String, Object> rawLine : rawLines) {
                    lines.add(new DeliveryLine(String.valueOf(rawLine.get("ItemCode")), String.valueOf(rawLine.get("Qty"))));
                }
            }

            result.add(new DeliveryDocument(
                readString(document, "CardCode"),
                readString(document, "DocNum"),
                readString(document, "Status"),
                readString(document, "Type"),
                lines));
        }
        return result;
    }

    private boolean isEligibleForSync(DeliveryDocument delivery, SyncOptions options) {
        if (delivery.cardCode().isBlank()) {
            return false;
        }

        if (delivery.lines().isEmpty()) {
            return false;
        }

        if (delivery.status().equals("C") && !options.includeClosedDocuments()) {
            return false;
        }

        return !delivery.deliveryType().equals("RET") || options.includeReturnDeliveries();
    }

    private void logLines(List<DeliveryLine> lines) {
        for (DeliveryLine line : lines) {
            if (line.itemCode().isBlank()) {
                System.out.println("line has missing item code");
                continue;
            }

            System.out.println(line.itemCode() + " " + line.quantity());
        }
    }

    private String describeDeliveryType(String deliveryType) {
        return switch (deliveryType) {
            case "RET" -> "return delivery";
            case "EXP" -> "express delivery";
            default -> "standard delivery";
        };
    }

    private String readString(Map<String, Object> row, String key) {
        Object value = row.get(key);
        return value == null ? "" : String.valueOf(value);
    }
}

record DeliveryDocument(String cardCode, String documentNumber, String status, String deliveryType, List<DeliveryLine> lines) {}

record DeliveryLine(String itemCode, String quantity) {}

record SyncOptions(boolean includeClosedDocuments, boolean includeReturnDeliveries) {}