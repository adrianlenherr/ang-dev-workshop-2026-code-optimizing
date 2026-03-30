# Exercise 06 Bad Example

## Szenario

Ein Frontend oder eine Middleware uebergibt Angebotsdaten an den SAP-B1-Service-Layer.

## Probleme

- Der Code arbeitet komplett mit `any`.
- Es fehlen klare Domaintypen.
- Die Funktion `go` macht Mapping, Summenbildung, Validierung und Versandvorbereitung.
- Magic Values wie `PORTAL`, `01` und `5000` sind unerklaert.
- `JSON.stringify(body).includes(...)` ist fachlich und technisch unklar.

## Lernziel

TypeScript soll durch Typen und klar benannte Hilfsfunktionen lesbarer werden.