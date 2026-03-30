# Exercise 10 Bad Example

## Szenario

Materialverbrauch und Rueckmeldezeiten werden in beas an einen Produktionsvorgang geschrieben.

## Probleme

- Kurznamen wie `setv1` bis `setv8` verhindern Verstaendnis.
- Statusabbildung ist tief verschachtelt.
- SQL-Inserts fuer verschiedene Lager sind fast identisch dupliziert.
- Fachliche Grenzwerte wie `120` stehen unkommentiert im Code.
- Fehlertexte wie `x` sagen nichts aus.

## Lernziel

Die Aufgabe trainiert das Entzerren verschachtelter Skriptlogik und den Umgang mit wiederholten SQL-Mustern.