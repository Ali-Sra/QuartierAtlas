# QuartierAtlas

**Wo sind die meisten Beratungsanfragen offen? Und wo gelingt die Vermittlung am seltensten?**

Für die erste Frage brauche ich eine Zahl, für die zweite eine Quote. In QuartierAtlas stehen deshalb die offenen Anfragen als Rangliste direkt neben der Karte. So lässt sich auf einen Blick erkennen, ob beide Kennzahlen auf dasselbe Quartier hinweisen.

![QuartierAtlas im Vergleich der neun Quartiere mit Karte, Rangliste und Monatswerten](docs/Screenshots/Dashboard.png)

[Mobile Ansicht](docs/Screenshots/Mobil.png) · [Lokal starten](#lokal-starten) · [Architektur](docs/Architecture.md) · [REST-API](docs/API.md) · [Power BI](powerbi/README.md)

## Ein Blick auf Seegarten

Im Modelljahr 2026 gingen in Seegarten **499 von 3.257 Anfragen** ein. Das sind rund 15 % aller Anfragen der Stadt. Bei den offenen Anfragen ist der Anteil mehr als doppelt so hoch. **240 von 710** entfallen auf Seegarten, also knapp 34 %.

Liegt das an einem einzelnen Beratungsangebot? Ein Klick auf **Seegarten** und der Wechsel zwischen den drei Angeboten zeigen, wie sich die offenen Anfragen verteilen.

| Angebot in Seegarten | Anfragen | Termin vermittelt | Offen | Versorgungsquote |
| :--- | ---: | ---: | ---: | ---: |
| Familie | 172 | 90 | 82 | 52,3 % |
| Wohnen | 157 | 79 | 78 | 50,3 % |
| Teilhabe | 170 | 90 | 80 | 52,9 % |
| **Gesamt** | **499** | **259** | **240** | **51,9 %** |

Bei der Familienberatung sind die meisten Anfragen offen. Die niedrigste Vermittlungsquote hat dagegen die Wohnberatung. Zwischen den drei Quoten liegen nur 2,6 Prozentpunkte. Für die Planung zusätzlicher Sprechstunden würde ich als Nächstes prüfen, wie lange die Anfragen schon offen sind. Diese Information fehlt im Datensatz.

> Die Stadt Lichtenau am Fluss, ihre neun Quartiere und sämtliche Anfragen sind frei erfunden. Gezählt werden Anfragen. Als versorgt gilt eine Anfrage, sobald ein Termin vermittelt wurde. Ob der Termin stattfand, wird nicht erfasst.

## Lokal starten

Für die Standardversion genügt das **.NET 10 SDK**. Beim ersten Start lädt NuGet die benötigten Pakete. Leaflet und Chart.js liegen im Repository. Die Karte benötigt weder einen API-Schlüssel noch einen externen Kartendienst.

```powershell
git clone https://github.com/Ali-Sra/QuartierAtlas.git
cd QuartierAtlas
dotnet run --project src --urls http://127.0.0.1:5180
```

[Dashboard im Browser öffnen](http://127.0.0.1:5180). Das Terminal während der Nutzung geöffnet lassen und den Server mit **Strg + C** beenden.

Wer die räumliche Zuordnung zusätzlich mit PostGIS prüfen möchte, findet die [Anleitung für Docker Compose](docs/Database.md) in der Dokumentation.

## Warum die Karte beim Filtern alle Quartiere zeigt

Wenn ich ein Quartier auswähle, möchte ich seine Monatswerte sehen und es zugleich mit den Nachbarquartieren vergleichen können. Deshalb wirkt sich die Auswahl je nach Ansicht unterschiedlich aus.

| Ansicht | Quartier | Angebot | Monat |
| :--- | :---: | :---: | :---: |
| Kennzahlen oben | Auswahl | Auswahl | Auswahl |
| Karte und Rangliste | Alle | Auswahl | Auswahl |
| Jahresverlauf | Auswahl | Auswahl | Alle |
| CSV-Export | Alle | Alle | Alle |

Über **Zurücksetzen** gelangt man wieder zur Gesamtstadt. Der CSV-Export enthält das vollständige Modelljahr mit den zugeordneten Quartieren. Die einzelnen Koordinaten bleiben in der Quelldatei.

## Von der Koordinate zum Quartier

Die [CSV-Datei](src/Data/CSV/requests.csv) enthält für jede Anfrage einen Längen- und Breitengrad. Der Quartiersname steht erst nach dem Abgleich mit den [Gebietsgrenzen](src/Data/GeoJSON/districts.geojson) fest.

```mermaid
flowchart TD
    A["CSV · Anfragen"] --> B["Felder und IDs prüfen"]
    C["GeoJSON · Quartiere"] --> D["Polygone einlesen"]
    B --> E["Punkt im Polygon prüfen"]
    D --> E
    E --> F{"Genau ein Quartier?"}
    F -->|Nein| G["Import abbrechen"]
    F -->|Ja| H["Anfrage zuordnen"]
    H --> I["Kennzahlen mit LINQ berechnen"]
    H --> J["Jahresdaten als CSV exportieren"]
    I --> K["ASP.NET Core Web API"]
    K --> L["Leaflet und Chart.js"]
```

Drei Stellen im Code sind für die Auswertung besonders wichtig.

- **Gebietsgrenzen.** Der [Point-in-Polygon-Test](src/Algorithms/PointInPolygon.cs) behandelt Punkte auf einer Kante als außerhalb. Findet der [GeoService](src/Services/GeoService.cs) kein eindeutiges Quartier, bricht der Import ab. Das Verfahren ist auf einfache Polygone ohne Löcher ausgelegt.
- **Berechnung der Quote.** Die [Statistikfunktion](src/Algorithms/StatisticalAnalysis.cs) teilt die Zahl der vermittelten Termine durch die Zahl aller ausgewählten Anfragen. So hat jede Anfrage das gleiche Gewicht. Bei einer leeren Auswahl liefert die API für die Quote `null`.
- **Abgleich mit PostGIS.** Im optionalen [Datenbankmodus](src/Data/DatabaseSeeder.cs) prüft `ST_Contains` die Zuordnungen aus C#. Entity Framework Core lädt die Daten beim Start. Der [StatisticsService](src/Services/StatisticsService.cs) wertet diese Momentaufnahme im Arbeitsspeicher aus.

<details>
<summary><strong>Projektstruktur anzeigen</strong></summary>

```mermaid
flowchart TD
    A["QuartierAtlas"] --> B["src"]
    A --> C["tests"]
    A --> D["database"]
    A --> E["powerbi"]
    A --> F["docs"]
    B --> G["Controllers und DTOs"]
    B --> H["Services und Repositories"]
    B --> I["Algorithms und Models"]
    B --> J["Data · CSV, GeoJSON und JSON"]
    B --> K["wwwroot · Karte und Diagramme"]
    C --> L["xUnit und API-Tests"]
    D --> M["SQL und PostGIS"]
    E --> N["DAX und Importanleitung"]
    F --> O["Architektur und Screenshots"]
```

</details>

## Eine Zahl über die API prüfen

Bei laufendem Server lässt sich die Zeile **Wohnen** aus der Tabelle in einem zweiten PowerShell-Terminal abrufen.

```powershell
Invoke-RestMethod 'http://127.0.0.1:5180/api/statistics?district=Seegarten&service=Wohnen'
```

```json
{
  "total": 157,
  "served": 79,
  "open": 78,
  "rate": 50.3
}
```

[Alle Endpunkte und Parameter](docs/API.md) · [Datenmodell und Interpretation](docs/Analyse.md) · [DAX-Measures](powerbi/Measures.dax)

## Tests

```powershell
dotnet test tests
py -3 tests/api.py
```

Die acht xUnit-Tests prüfen unter anderem Grenzpunkte, mehrdeutige Zuordnungen und die Kennzahlen des Beispieldatensatzes. Für den zweiten Befehl müssen der lokale Server auf Port 5180 und Python 3 verfügbar sein. Unter Linux und macOS lautet der Aufruf `python3 tests/api.py`.

Der Integrationstest vergleicht die Monatswerte der Wohnberatung in Seegarten mit dem CSV-Export und prüft die Reaktion auf ungültige Filter. Der [GitHub-Actions-Workflow](.github/workflows/dotnet.yml) enthält beide Testläufe.

---

[Entwicklung mit VS Code](docs/Installation.md) · [Räumliche Verfahren](docs/Algorithms.md) · [Lizenztexte der eingebundenen Bibliotheken](src/wwwroot/vendor)
