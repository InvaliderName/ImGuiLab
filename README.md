# ImGuiLab

Privates Labor für native Dalamud-Oberflächen. Der erste Versuch ist der Project Tracker UI Lab Vorlageneditor mit synthetischen Beispielen. Das Labor lädt keine produktiven Daten. Kein Zugriff auf Projekte, Inventar, Spielzustand oder andere Plugins. Die bisherigen öffentlich eingecheckten Lab-Dateien im Tracker bleiben separat.

## Start

Das Artefakt ProjectTrackerUiLab aus dem erfolgreichen Build entpacken, auch das darin liegende ProjectTrackerUiLab.zip. DLL und JSON zusammen in einem eigenen Ordner belassen. Über den lokalen Dalamud-Dev-Plugin-Pfad laden. Mit /ptui öffnen. Nur eine Lab-Kopie zugleich laden. Der reguläre Tracker kann parallel laufen. Es gibt keinen öffentlichen Release-Workflow.

## Versuch 01 · Zuordnungen

Unter Settings → Appearance → Gruppenverwaltung oder unten in Presets wechseln. Eine Instanz, Phase oder einen Step über das Gruppenfeld wählen. Die Vorschau arbeitet im Arbeitsspeicher. Beim Entladen endet die Sitzung.

- A · Popover öffnet die Gruppenliste am Mauszeiger. Außerhalb klicken schließt sie.
- B · Seitenleiste bleibt rechts geöffnet. Gruppen suchen, Mitglieder anzeigen oder Zuordnung ändern.
- C · Direktwahl merkt sich die Quelle über Instanzwechsel hinweg. Ziel derselben Ebene wählen und bestätigen. Die Quelle übernimmt die Zielgruppe. Bei freiem Ziel und gruppierter Quelle tritt das Ziel der Quellgruppe bei. Zwei freie Elemente bilden eine neue Gruppe. Phasen über das Gruppenfeld wählen, der Name klappt sie auf.

Gruppenwechsel in A und B wirken sofort in der Vorschau. Rückgängig nimmt die letzte Änderung zurück. Reset setzt die Zuordnungen zurück. Mitgliederzahlen sind simuliert, Gruppenbezeichnungen bleiben exemplarisch. Keine echte Synchronisierung oder Fortschrittsberechnung.

## Build und Test

.NET 10 und Dalamud API 15. Unter Windows im Repository:

```powershell
dotnet build src/ProjectTrackerUiLab -c Release -o artifacts/UiLab
./build/UiLab.ps1
```

Der Paketcheck prüft Assembly, Versionsnummer, Dateiliste und Manifest. Der lokale native ImGui-Test renderte vier Tabs in drei Modi bei 700, 1050, 1170 und 1450 Pixeln mit einer Testschrift. Geprüft wurden auch die Richtung des Gruppenwechsels, ungleiche Ebenen, zwei freie Steps und Rückgängig. Ingame offen sind Schrift und Skalierung, Popover-Position, Umschalten zwischen Instanzen sowie paralleles Laden mit dem Tracker.
