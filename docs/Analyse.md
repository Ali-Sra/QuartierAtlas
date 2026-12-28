# Wie wird Versorgung gemessen?

Eine Zeile entspricht einer Anfrage im Modelljahr 2026. Eine Person könnte mehrere Anfragen stellen. Der Datensatz enthält keine Personenkennungen. Als versorgt gilt eine Anfrage mit vermitteltem Termin. Ob der Termin wahrgenommen wurde, ist unbekannt.

| CSV-Feld | Bedeutung |
| --- | --- |
| Id | Eindeutige Nummer der Anfrage |
| Month | Monat des Eingangs von 1 bis 12 |
| Service | Familie, Wohnen oder Teilhabe |
| Lon, Lat | Synthetischer Punkt in der Reihenfolge Länge, Breite |
| Served | 1 für vermittelt, 0 für offen |

## Räumliche Zuordnung

Beim Start schneidet ein gedachter horizontaler Strahl vom Punkt aus die Kanten jedes Gebiets. Eine ungerade Anzahl von Schnittpunkten kennzeichnet einen innen liegenden Punkt. Der Import erwartet genau ein passendes Gebiet pro Anfrage. Bei neun überschaubaren Gebieten genügt ein linearer Durchlauf.

Das Beispiel unterstützt einfache geschlossene Polygone ohne Löcher. Grenzpunkte werden abgewiesen. Für den produktiven Einsatz wären eine eindeutige Grenzregel, eine Geometrieprüfung und bei größeren Datenmengen ein räumlicher Index sinnvoll. Die Anzeige skaliert die Koordinaten des Modellgebiets auf eine feste SVG-Fläche.

## Auswertung in Power BI

Die Jahresdaten über den CSV-Link herunterladen. In Power BI Desktop über **Daten abrufen → Text/CSV** importieren, UTF-8 und Semikolon wählen und die Tabelle in **Anfragen** umbenennen. Monat und Versorgt als ganze Zahlen festlegen. Jede Formel als eigenes Measure anlegen.

```dax
Anzahl = COUNTROWS(Anfragen)

Vermittelt = SUM(Anfragen[Versorgt])

Offen = [Anzahl] - [Vermittelt]

Versorgungsquote = DIVIDE([Vermittelt], [Anzahl])
```

Die Quote als Prozentzahl mit einer Nachkommastelle formatieren. Bei regionalen DAX-Trennzeichen das Komma in DIVIDE durch ein Semikolon ersetzen. Eine Matrix mit Quartier in den Zeilen und Angebot in den Spalten zeigt die Unterschiede nach Beratungsart.

**Kontrollrechnung** für die Gesamtstadt ergibt 2.547 / 3.257 = 78,2 %. Durch das Verhältnis der Summen erhält jede Anfrage dasselbe Gewicht. Ein Mittelwert der neun Quoten würde kleine Quartiere zu stark gewichten.

## Interpretation

Seegarten verzeichnet 240 offene Anfragen. Vor einer Entscheidung über zusätzliche Sprechstunden wäre zu klären, wie viele davon erst kürzlich eingegangen sind. Ohne Wartezeiten, Personalkapazitäten und Einwohnerzahlen lässt sich aus dieser Rangfolge weder die Ursache noch der Bedarf pro Einwohner ableiten.
