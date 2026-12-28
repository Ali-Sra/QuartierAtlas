# PostgreSQL und PostGIS

Standardmäßig liest das Programm die mitgelieferten Daten direkt in den Arbeitsspeicher. Optional aktiviert die Umgebungsvariable ConnectionStrings__Atlas den Datenbankmodus.

Für die isolierte Demo mit Docker Compose im Quellcodeverzeichnis ausführen.

```powershell
$env:ATLAS_PASSWORD = [guid]::NewGuid().ToString("N")
docker compose up --build
```

Die Anwendung ist unter http://127.0.0.1:5180 erreichbar. Für weitere Starts mit demselben Datenvolume das gleiche Passwort verwenden. Deshalb die PowerShell-Sitzung offen lassen oder den Wert sicher aufbewahren. Mit Strg + C und anschließend `docker compose down` beenden. Das Volume bleibt erhalten.

Nur eine eigene leere Demodatenbank verwenden. Beim ersten Start legt das Backend das Schema quartieratlas, PostGIS, zwei Tabellen, räumliche Indizes und die Sicht monthly an. Der Datenbankbenutzer benötigt entsprechende Rechte. Eine Transaktionssperre verhindert gleichzeitige Importe. Der Import lädt den Datensatz bei leerer Anfragetabelle und vergleicht danach die gespeicherten Zeilen mit der Quelldatei. Bei Abweichungen bricht der Start ab. Bestehende Anfragen werden nicht gelöscht.

Die Abfrage ST_Contains prüft jede Zuordnung. EF Core lädt anschließend eine Momentaufnahme für die Auswertung im Arbeitsspeicher. Änderungen während des Betriebs werden erst beim Neustart berücksichtigt. Die SQL-Datei seed.sql erhält ihren JSON-Parameter von DatabaseSeeder. Die Datei queries.sql enthält zwei unabhängige Kontrollabfragen.
