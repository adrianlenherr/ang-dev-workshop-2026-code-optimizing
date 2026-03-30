# 02 Code-Lesbarkeit

Diese Uebungssammlung enthaelt 10 Aufgaben zum Thema Code-Lesbarkeit im Kontext von SAP Business One Integrationen.

Jede Aufgabe enthaelt:
- ein schlechtes Beispiel mit bewusst vielen Lesbarkeitsproblemen
- ein verbessertes Beispiel fuer denselben fachlichen Fall
- eine README pro Beispiel mit Begruendung und Refactoring-Hinweisen

Hinweis:
Die Beispiele sind didaktisch absichtlich ueberzeichnet. Die schlechten Beispiele kombinieren moeglichst viele typische Probleme auf einmal, damit sie in Reviews und Refactorings diskutiert werden koennen.

## Uebersicht

| Exercise | Sprache | SAP-B1-Szenario | Fokus |
| --- | --- | --- | --- |
| 01 | C# | Kundenstammdaten aus Webshop synchronisieren | Benennung, Methodenlaenge, Verantwortlichkeiten |
| 02 | C# | Verkaufsauftrag aus Marketplace anlegen | Verschachtelung, Magic Values, Fehlerbehandlung |
| 03 | C# | Lagerbestand mit SAP B1 abgleichen | Duplikation, Zustandsmischung, Struktur |
| 04 | Java | Artikelimport aus Lieferantenkatalog | Unklare Namen, Seiteneffekte, Datenmapping |
| 05 | Java | Lieferscheindaten validieren und uebertragen | Lange Methode, Flags, inkonsistente Regeln |
| 06 | TypeScript | Service-Layer Client fuer Angebotssync | Unklare API-Struktur, mutable Daten, Logging |
| 07 | TypeScript | Belegstatus in Middleware synchronisieren | Bedingungschaos, inkonsistente Modellierung |
| 08 | TypeScript | UDF-Metadaten auslesen und verteilen | Vermischte Schichten, magische Strings |
| 09 | beas Script | Produktionsrueckmeldung vorbereiten | Formellogik, verschachtelte Regeln, Dubletten |
| 10 | beas Script | Materialverbrauch und Zeiten rueckmelden | Lesbare Regeln, Statussteuerung, Konstanten |

## Struktur

Jede Aufgabe folgt demselben Aufbau:

```text
Exercise-XX/
  <integration>/
    bad-example/
      <source-file>
      README.md
    improved-example/
      <source-file>
      README.md
```

## Verwendung im Workshop

1. Zuerst das schlechte Beispiel lesen.
2. In der README die erkannten Probleme gegenpruefen.
3. Das verbesserte Beispiel vergleichen.
4. Besprechen, welche Refactorings den groessten Effekt hatten.

## Zielbild fuer Reviews

Bei allen guten Beispielen wurde auf folgende Prinzipien hingearbeitet:
- sprechende Namen
- kleinere, klar getrennte Funktionen
- Konstanten statt Magic Numbers oder Magic Strings
- fruehe Rueckgaben statt tiefer Verschachtelung
- klarere Fehlerbehandlung
- weniger Seiteneffekte
- nachvollziehbare Struktur entlang des fachlichen Ablaufs