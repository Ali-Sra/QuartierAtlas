# Aufbau der Anwendung

```mermaid
flowchart TD
    A["Browser"] --> B["ASP.NET Core MVC"]
    B --> C["StatisticsService"]
    B --> D["ExportService"]
    B --> E["GeoService"]
    C --> F["RequestRepository"]
    D --> F
    C --> G["DistrictRepository"]
    G --> H["DataImportService"]
    F --> H
    H --> E
    F --> I["Optionaler Datenbankabgleich"]
    I --> J["EF Core und PostGIS"]
```

Die Anwendung lädt die Daten genau einmal beim Start. Controller und UI lesen dieselbe Momentaufnahme. Die Jahresreihe berücksichtigt Quartier und Angebot, die Vergleichskarte Angebot und Monat. Die vier Kennzahlen berücksichtigen alle Filter. Leaflet nutzt ein lokales Koordinatensystem und benötigt keine Kartenkacheln. Chart.js stellt die Monatswerte dar.
