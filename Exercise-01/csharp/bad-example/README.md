# Exercise 01 Bad Example

## Szenario

Kunden aus einem Webshop werden nach SAP Business One synchronisiert.

## Warum dieses Beispiel schlecht ist

- Die Methode `DoIt` hat mehrere Verantwortlichkeiten zugleich: Validierung, Mapping, Logging, HTTP-Aufrufe, Fehlerbehandlung und Nachbearbeitung.
- Parameter wie `a`, `u`, `c`, `x` und `y` sind nicht selbsterklaerend.
- Es gibt viele Magic Strings wie `DE`, `WEB`, `already exists` oder `B1S-Session`.
- Die JSON-Nutzlast wird per String-Verkettung gebaut.
- Tiefe Verschachtelung macht den Ablauf schwer nachvollziehbar.
- Fehler werden nur auf die Konsole geschrieben und nicht fachlich eingeordnet.
- `HttpClient` wird innerhalb der Methode erzeugt.
- Sync- und Async-Zugriffe werden vermischt.
- Fachliche Regeln fuer Waehrung und Folgeaktionen sind verstreut.

## Lernziel

Die Teilnehmer sollen das Beispiel in kleinere, klar benannte Schritte zerlegen und technische von fachlicher Logik trennen.