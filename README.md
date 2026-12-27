# ImGuiLab

Eigenständiges Labor für native Dalamud-Oberflächen. Der erste Versuch ist der Project Tracker UI Lab Vorlageneditor mit synthetischen Beispielen. Das Labor lädt keine produktiven Daten. Kein Zugriff auf Projekte, Inventar, Spielzustand oder andere Plugins. Die bisherigen öffentlich eingecheckten Lab-Dateien im Tracker bleiben separat.

## Start

In Dalamud unter Settings → Experimental → Custom Plugin Repositories diesen Link hinzufügen und aktivieren:

`https://github.com/InvaliderName/ImGuiLab/releases/latest/download/repo.json`

Im Plugin-Installer **Project Tracker UI Lab** installieren. Mit `/ptui` öffnen. Das Lab ist unabhängig vom Project Tracker und kann parallel laufen. Vorher gegebenenfalls die lokale Dev-Kopie des Labs deaktivieren.

Der Index verweist für Installation und Updates auf das jeweils veröffentlichte versionsgebundene ZIP. Weitere Veröffentlichungen nur nach Freigabe über den manuellen Workflow auf main mit der exakten Versionsnummer.

## UI Refinement · 0.1.1.0

Öffnen mit /ptui. Projektseite mit zehn Beispielen. Bei etwa 1050 und 1450 logischen Pixeln feste Spalten und bisherige Zeilen vergleichen, Paladin und Monk auf-/zuklappen. Reihenfolge links 1/3/5 und rechts 2/4/6, gemeinsamer Scrollbereich. Unter 960 Inhaltspixeln eine Spalte. Bei schmalem Fenster bis Scholar scrollen.

Settings in Deutsch und Englisch prüfen. Die Optionen für Navigation, eigene Fenster und Wiederherstellung nacheinander einschalten, wieder deaktivieren und gespeicherte Haken prüfen. Ebenso Symbole und Unteroptionen prüfen. Reine Darstellungsvorschau, Auswahl nur lokal im Tab, keine echte Navigation oder persistierte Einstellung. Die ältere Preset-Demo ist kein Teil dieser Freigabe. Keine manuellen Tests durch Work. Lokale Kompilierung und Paketprüfung erfolgreich.

## Versuch 01 · Zuordnungen

Unten in Presets wechseln. Eine Instanz, Phase oder einen Step über das Gruppenfeld wählen. Die Vorschau arbeitet im Arbeitsspeicher. Beim Entladen endet die Sitzung.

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
