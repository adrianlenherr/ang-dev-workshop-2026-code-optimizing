# Exercise 07 Bad Example

## Szenario

Belegstatus aus SAP Business One werden in einer Middleware in Zielstatus fuer andere Systeme uebersetzt.

## Probleme

- `mode`, `st`, `n`, `t`, `d`, `x` sind kryptisch.
- Die Statusabbildung ist mehrfach verschachtelt und schwer erweiterbar.
- Dokumenttypen werden mit mehreren separaten `if`-Anweisungen behandelt.
- Rueckgabedaten haben keine sprechende Struktur.

## Lernziel

Mapping-Logik soll ueber benannte Funktionen und Typen lesbar gemacht werden.