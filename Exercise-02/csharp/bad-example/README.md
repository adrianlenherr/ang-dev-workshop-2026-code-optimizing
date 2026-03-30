# Exercise 02 Bad Example

## Szenario

Ein Marketplace liefert Auftragsdaten, die in SAP Business One als Verkaufsauftraege angelegt werden sollen.

## Probleme

- Die Methode `Run` enthaelt Mapping, Validierung, Freigabelogik, Logging und Payload-Erzeugung.
- Es gibt unklare Bezeichner wie `d`, `sl`, `ses`, `t`, `x`, `l`.
- Versand- und Zahlungslogik werden mit Importlogik vermischt.
- JSON wird per String-Verkettung gebaut.
- Magic Values wie `30`, `01`, `02`, `MAIN` oder `10000` stehen unerklaert im Code.
- Bedingte Logik fuer Freigaben ist tief verschachtelt.

## Lernziel

Auftraege sollen entlang des fachlichen Ablaufs modelliert werden: lesen, validieren, mappen, freigeben, senden.