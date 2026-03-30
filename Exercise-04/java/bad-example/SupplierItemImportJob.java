import java.math.BigDecimal;
import java.util.List;
import java.util.Map;

public class SupplierItemImportJob {

    public void x(List<Map<String, Object>> d, String sl, String ses, boolean m) {
        int n = 0;
        for (Map<String, Object> r : d) {
            String i = r.containsKey("ItemCode") ? String.valueOf(r.get("ItemCode")) : "";
            String nm = r.containsKey("Name") ? String.valueOf(r.get("Name")) : "?";
            String itg = r.containsKey("ItmsGrpCod") ? String.valueOf(r.get("ItmsGrpCod")) : "100";
            BigDecimal p = r.containsKey("Price") ? new BigDecimal(String.valueOf(r.get("Price"))) : BigDecimal.ZERO;
            String vat = r.containsKey("Vat") ? String.valueOf(r.get("Vat")) : "19";
            String whs = r.containsKey("Whs") ? String.valueOf(r.get("Whs")) : "01";

            if (i.equals("")) {
                i = "TMP-" + System.currentTimeMillis();
            }

            if (m) {
                System.out.println("manual mode");
            }

            String body = "{"
                + "\"ItemCode\":\"" + i + "\"," 
                + "\"ItemName\":\"" + nm + "\"," 
                + "\"ItemsGroupCode\":\"" + itg + "\"," 
                + "\"U_DefaultWhs\":\"" + whs + "\"," 
                + "\"Price\":" + p + ","
                + "\"Vat\":\"" + vat + "\""
                + "}";

            if (p.compareTo(new BigDecimal("1000")) > 0) {
                System.out.println("expensive");
            } else if (p.compareTo(new BigDecimal("100")) > 0) {
                System.out.println("medium");
            } else {
                System.out.println("cheap");
            }

            if (vat.equals("19")) {
                System.out.println("domestic");
            } else if (vat.equals("7")) {
                System.out.println("reduced");
            } else if (vat.equals("0")) {
                System.out.println("export maybe");
            }

            System.out.println("POST " + sl + "/Items");
            System.out.println("session=" + ses);
            System.out.println(body);
            n++;
        }
        System.out.println("done " + n);
    }
}