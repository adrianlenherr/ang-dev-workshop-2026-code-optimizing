import java.util.List;
import java.util.Map;

public class DeliverySyncProcessor {

    public void doStuff(List<Map<String, Object>> docs, boolean a, boolean b, String who) {
        for (Map<String, Object> d : docs) {
            String c = String.valueOf(d.get("CardCode"));
            String n = String.valueOf(d.get("DocNum"));
            String s = String.valueOf(d.get("Status"));
            String t = String.valueOf(d.get("Type"));
            List<Map<String, Object>> lines = (List<Map<String, Object>>) d.get("Lines");
            int valid = 1;
            if (c == null || c.equals("null") || c.equals("")) {
                valid = 0;
            }
            if (lines == null || lines.size() == 0) {
                valid = 0;
            }
            if (s.equals("C") && !a) {
                valid = 0;
            }
            if (t.equals("RET") && !b) {
                valid = 0;
            }

            if (valid == 1) {
                System.out.println("send doc " + n + " by " + who);
                for (Map<String, Object> l : lines) {
                    String item = String.valueOf(l.get("ItemCode"));
                    String qty = String.valueOf(l.get("Qty"));
                    if (item == null || item.equals("")) {
                        System.out.println("weird item");
                    } else {
                        System.out.println(item + " " + qty);
                    }
                }
                if (t.equals("STD")) {
                    System.out.println("normal delivery");
                } else if (t.equals("RET")) {
                    System.out.println("return delivery");
                } else if (t.equals("EXP")) {
                    System.out.println("express delivery");
                }
            } else {
                System.out.println("skip " + n);
            }
        }
    }
}