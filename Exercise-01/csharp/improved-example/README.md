# Exercise 01 Improved Example

## Was verbessert wurde

- Die Hauptmethode `SynchronizeCustomers` beschreibt den fachlichen Ablauf klar und linear.
- Einfache Datentransformation wurde in `MapCustomer` ausgelagert.
- Fachliche Regeln wie die Waehrungsermittlung sind an einer Stelle gekapselt.
- Konstanten ersetzen wiederholte Magic Strings.
- Hilfsmethoden trennen Request-Erzeugung, Folgeaktionen und Standardwerte.
- Das Ergebnis der Synchronisation wird ueber `SyncResult` explizit beschrieben.

## Lernziel

Das Beispiel zeigt, wie man denselben Prozess lesbarer macht, ohne den fachlichen Ablauf zu aendern.