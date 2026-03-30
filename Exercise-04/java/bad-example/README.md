# Exercise 04 Bad Example

## Szenario

Artikel aus einem Lieferantenkatalog werden in SAP Business One importiert.

## Probleme

- Die Methode `x` hat einen nichtssagenden Namen.
- Datentransformation, Preisbewertung und technische Ausgabe stehen zusammen.
- Mehrere fachliche Konstanten sind magische Zeichenketten oder Zahlen.
- Es fehlen eigenstaendige Fachobjekte fuer den Artikelimport.
- Die JSON-Erzeugung per String-Verkettung ist fehleranfaellig.

## Lernziel

Die Teilnehmer sollen technische Hilfslogik von fachlicher Bewertung trennen.