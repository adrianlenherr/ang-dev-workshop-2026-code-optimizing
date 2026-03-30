# Exercise 03 Bad Example

## Szenario

Lagerbestaende aus einem Drittsystem werden fuer mehrere Lager nach SAP Business One gespiegelt.

## Probleme

- Zustand wird in `m` global gehalten, ohne fachliche Abstraktion.
- Die Logik fuer Lager `01` und `02` ist dupliziert.
- Namen wie `Go`, `x`, `i`, `w`, `q` sind unklar.
- Schwellwerte wie `0` und `5` sind nicht erklaert.
- Artikelklassifikation und Bestandsbehandlung sind in derselben Methode vermischt.

## Lernziel

Duplikation erkennen und gleiche Regeln in eine gemeinsame Hilfsmethode extrahieren.