# Exercise 05 Bad Example

## Szenario

Lieferscheindaten sollen aus einer Middleware geprueft und an SAP Business One uebergeben werden.

## Probleme

- `doStuff` und Variablennamen wie `a`, `b`, `c`, `n`, `s`, `t` sind nicht erklaerend.
- Validierung wird ueber ein Integer-Flag gesteuert.
- Dokument- und Zeilenlogik sind stark gekoppelt.
- Status- und Typcodes sind als magische Strings verteilt.
- Die Bedingungslogik ist schwer zu testen und zu erweitern.

## Lernziel

Boolesche Fachregeln sollen sauber benannt und einzeln pruefbar gemacht werden.