# Lokale HTTP-Schnittstellen

Alle Endpunkte sind lesend. Die Anwendung ist für den lokalen Einsatz mit synthetischen Daten vorgesehen.

| GET | Ergebnis |
| --- | --- |
| /health | Bereitschaft |
| /api/atlas | Kennzahlen, Gebiete und Jahresverlauf |
| /api/statistics | Nur die vier Kennzahlen |
| /api/locate?lon=10.02&lat=53.59 | Quartier und Luftlinie zum Mittel der Eckpunkte in Kilometern |
| /api/areas.geojson | Polygone |
| /api/requests.csv | Gesamtes Jahr mit Quartieren und ohne Punktkoordinaten |

Für atlas und statistics sind month (1 bis 12), service (Familie, Wohnen, Teilhabe) und district (Quartiername) optional. Ungültige Filter führen zu HTTP 400. Bei nicht eindeutig zuordenbaren Koordinaten antwortet locate mit HTTP 404.

```powershell
Invoke-RestMethod 'http://127.0.0.1:5180/api/atlas?month=2&district=Seegarten&service=Wohnen'
```
