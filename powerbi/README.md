# QuartierAtlas – Auswertung mit Power BI

Für die Auswertung in Power BI verwende ich dieselbe
Datengrundlage wie für das Web-Dashboard. Dadurch lassen
sich die in C# berechneten Kennzahlen unabhängig mit DAX
überprüfen und weitere Auswertungen erstellen.

## Datenquelle

Die geografische Zuordnung erfolgt bereits beim Import
in der ASP.NET-Core-Anwendung. Power BI erhält die
aufbereiteten Daten einschließlich der Quartiersnamen
über den CSV-Export.

```mermaid
flowchart TD
    A["CSV und GeoJSON"] --> B["ASP.NET Core"]
    B --> C["Räumliche Zuordnung"]
    C --> D["CSV-Export"]
    D --> E["Power Query"]
    E --> F["Datenmodell"]
    F --> G["DAX-Measures"]
    G --> H["Power BI Bericht"]
```

## Datenimport

Die Anwendung starten und die Jahresdaten über die
Schaltfläche „Jahresdaten · CSV“ herunterladen.

Alternativ steht bei lokalem Start auf Port 5180
folgender Endpunkt zur Verfügung.

```http
GET http://127.0.0.1:5180/api/requests.csv
```

In Power BI Desktop:

1. Daten abrufen → Text/CSV
2. QuartierAtlas-2026.csv auswählen
3. UTF-8 als Zeichencodierung festlegen
4. Semikolon als Trennzeichen auswählen
5. Daten transformieren
6. Tabelle in Anfragen umbenennen
7. Datentypen überprüfen
8. Schließen und übernehmen

## Datenmodell

Eine Zeile entspricht einer einzelnen Beratungsanfrage.

| Spalte | Datentyp | Beschreibung |
|---|---|---|
| Monat | Ganze Zahl | Eingangsmonat von 1 bis 12 |
| Angebot | Text | Familie, Wohnen oder Teilhabe |
| Quartier | Text | Geografisch zugeordnetes Gebiet |
| Versorgt | Ganze Zahl | 1 = vermittelt, 0 = offen |

Für den vorliegenden Datenumfang genügt eine einzelne
Tabelle. Bei einer Erweiterung um mehrere Berichtsjahre
würde ich eine separate Kalenderdimension und eigene
Dimensionstabellen für Quartiere und Beratungsangebote
vorsehen.

## DAX-Measures

Die folgenden Measures werden jeweils einzeln angelegt.

### Anzahl der Anfragen

```dax
Anzahl =
COUNTROWS(Anfragen)
```

### Vermittelte Termine

```dax
Vermittelt =
SUM(Anfragen[Versorgt])
```

### Offene Anfragen

```dax
Offen =
[Anzahl] - [Vermittelt]
```

### Versorgungsquote

```dax
Versorgungsquote =
DIVIDE(
    [Vermittelt],
    [Anzahl]
)
```

Die Versorgungsquote wird als Prozentwert mit einer
Nachkommastelle formatiert.

### Anteil offener Anfragen

```dax
Offene Quote =
DIVIDE(
    [Offen],
    [Anzahl]
)
```

### Anteil eines Quartiers an allen offenen Anfragen

```dax
Anteil offene Anfragen =
DIVIDE(
    [Offen],
    CALCULATE(
        [Offen],
        REMOVEFILTERS(Anfragen[Quartier])
    )
)
```

Hier wird ausschließlich der Quartiersfilter aufgehoben.
Die Auswahl des Monats und des Beratungsangebots bleibt
erhalten.

### Vergleich mit der Gesamtstadt

```dax
Versorgungsquote Gesamtstadt =
CALCULATE(
    [Versorgungsquote],
    REMOVEFILTERS(Anfragen[Quartier])
)
```

```dax
Abweichung Prozentpunkte =
VAR Lokal = [Versorgungsquote]
VAR Gesamt = [Versorgungsquote Gesamtstadt]
RETURN
    IF(
        NOT ISBLANK(Lokal) &&
        NOT ISBLANK(Gesamt),
        (Lokal - Gesamt) * 100
    )
```

Für die Abweichung verwende ich eine Dezimalzahl mit
einer Nachkommastelle und der Einheit Prozentpunkte.

## Aufbau des Berichts

Für die erste Berichtsseite bietet sich folgende
Aufteilung an.

| Visualisierung | Kennzahl |
|---|---|
| KPI-Karte | Anzahl der Anfragen |
| KPI-Karte | Vermittelte Termine |
| KPI-Karte | Offene Anfragen |
| KPI-Karte | Versorgungsquote |
| Balkendiagramm | Offene Anfragen je Quartier |
| Säulendiagramm | Anfragen im Monatsverlauf |
| Matrix | Quartier und Beratungsangebot |
| Datenschnitt | Monat, Quartier und Angebot |

## Plausibilitätsprüfung

Bei der Auswertung ohne aktive Filter ergeben sich
für das Modelljahr 2026 folgende Referenzwerte.

| Kennzahl | Gesamtstadt | Seegarten |
|---|---:|---:|
| Anfragen | 3.257 | 499 |
| Vermittelt | 2.547 | 259 |
| Offen | 710 | 240 |
| Versorgungsquote | 78,2 % | 51,9 % |
| Offene Quote | 21,8 % | 48,1 % |

Die Versorgungsquote in Seegarten liegt rund
26,3 Prozentpunkte unter dem städtischen Gesamtwert.

Besonders auffällig ist das Verhältnis zwischen dem
Anfragevolumen und den offenen Anfragen. Auf Seegarten
entfallen rund 15,3 % aller Anfragen, aber 33,8 % aller
offenen Anfragen.

Für eine weiterführende Untersuchung wären insbesondere
die Bearbeitungsdauer, die verfügbaren Beratungstermine
und die personellen Kapazitäten interessant.

## Berechnung der Gesamtquote

Die Gesamtquote berechne ich aus den absoluten Zahlen.

```text
2.547 / 3.257 = 78,2 %
```

Ein einfacher Mittelwert der neun Quartiersquoten würde
die unterschiedlichen Anfragevolumina nicht ausreichend
berücksichtigen.

## Stand der Umsetzung

- CSV-Export über die REST-API
- Räumliche Zuordnung im C#-Backend
- Bereitstellung der DAX-Grundkennzahlen
- Dokumentation des Datenimports
- Referenzwerte für die Validierung

Die zusätzlichen Vergleichsmeasures und der beschriebene
Berichtsaufbau dienen als Vorlage für die Umsetzung
in Power BI Desktop.

Eine fertige PBIX-Datei ist derzeit nicht Bestandteil
des Repositorys.

## Weiterführende Dokumentation

- [DAX-Grundkennzahlen](Measures.dax)
- [Datenanalyse und Methodik](../docs/Analyse.md)
- [REST-API](../docs/API.md)
- [Datenbank und PostGIS](../docs/Database.md)
- [Projektübersicht](../README.md)