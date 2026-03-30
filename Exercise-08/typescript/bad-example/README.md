# Exercise 08 Bad Example

## Szenario

UDF-Metadaten aus SAP Business One werden in UI- und API-Strukturen verteilt.

## Probleme

- UI- und API-Schicht werden direkt gemeinsam manipuliert.
- Namen wie `t`, `a`, `d`, `v` sind schwer lesbar.
- Tabellen wie `OCRD`, `OITM`, `ORDR` sind als Magic Strings eingebaut.
- Es gibt keine zentrale Modellierung fuer UDF-Metadaten.

## Lernziel

Schichten und Verantwortlichkeiten sollen sauber getrennt werden.