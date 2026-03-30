# Exercise 09 Bad Example

## Szenario

Eine Produktionsrueckmeldung in beas aktualisiert Auftragsdaten und schreibt Meldungen fuer SAP-Business-One-nahe Auswertungen.

## Probleme

- Variablen wie `setvar`, `setvar1`, `setvar2` sind nicht lesbar.
- SQL-Statements werden mehrfach dupliziert aufgebaut.
- Maschinen-, Artikel- und Mengenlogik liegen in einem Block.
- Magic Strings wie `FG`, `RM`, `CUT01`, `LOWQTY` oder `WARN` sind verstreut.
- Tiefe Verschachtelung erschwert das Verstaendnis.
- Es gibt keine fachlich benannten Teilschritte.

## Lernziel

Auch Skriptlogik kann durch sprechende Namen, Konstanten und wiederverwendbare Muster deutlich lesbarer werden.