# Installation und Start

Im Downloadpaket lässt sich die Datei QuartierAtlas.html direkt im Browser öffnen. Die eingebetteten Daten sind eine Momentaufnahme. Die HTML-Datei berechnet die Kennzahlen lokal in JavaScript. Zum Testen des C#-Backends das gesamte Archiv entpacken und Start-Windows.cmd ausführen. Die Windows-Version bringt die .NET-Laufzeit für x64 mit und öffnet einen freien lokalen Port. Zum Beenden im Konsolenfenster Strg + C drücken.

## Quellcode mit VS Code

Den Ordner mit QuartierAtlas.slnx öffnen. Für die Entwicklung wird das .NET 10 SDK benötigt. Beim ersten Wiederherstellen der NuGet-Pakete ist eine Internetverbindung erforderlich.

```powershell
dotnet restore
dotnet test tests
dotnet run --project src --urls http://127.0.0.1:5180
```

Danach [die lokale Anwendung öffnen](http://127.0.0.1:5180). Strg + Umschalt + B startet ebenfalls die Webanwendung. Zum Debuggen mit F5 die C#-Erweiterung installieren. Für Integrationstests in einem zweiten Terminal mit Python 3 den Befehl `py -3 tests/api.py` ausführen.

## Eigener Windows-Build

```powershell
dotnet publish src -c Release -r win-x64 --self-contained true -o ../Windows
```

Im Downloadpaket bleibt das Startskript außerhalb des Build-Ordners. Änderungen an der Webanwendung aktualisieren die separate HTML-Momentaufnahme nicht automatisch.
