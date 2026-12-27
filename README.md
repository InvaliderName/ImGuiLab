# ImGuiLab · Mix 0.2.0.0

Eigenständige native Designprobe für Dalamud API 15. Unter /xlsettings → Experimental → Custom Plugin Repositories die bestehende Adresse aktivieren und unter /xlplugins **Project Tracker UI Lab** installieren oder aktualisieren.

    https://github.com/InvaliderName/ImGuiLab/releases/latest/download/repo.json

Öffnen mit **/ptui**. Kein Zugriff auf Projekte, Spielerdaten, Konfiguration oder Inventar. Keine Speicherung durch das Plugin. Beim Neuladen oder nach bestätigtem Zurücksetzen erscheint wieder das Beispiel. Das echte Tracker-Plugin wird nicht benötigt.

## Vergleich

Einzige Vorlage ist der Anhang **Project-Tracker-Mix(2).html**, 24 194 Bytes, SHA-256 FB064DA615CB723090EEB332242551BC840E4B08ADCB4E119CE111EC646C5EF5. HTML, CSS und JavaScript vollständig gelesen. In Edge bei 600, 1050 und 1420 × 770 sowie Editor, Gruppendialog, Einstellungen und Materialliste bei 980 × 600 betrachtet. Für den Vergleich die Breite der inneren App heranziehen. Die HTML hat Seitenränder und endet bei 1250 px. Im Spiel kann das Fenster frei weiter wachsen.

1. Hybrid, Kompakt. Warrior / Ragnarok, 2 von 8, Atma geöffnet, Lion erledigt. Projekt 28 von 80, 35 %. Die zehn Jobs, Waffen, acht Phasen, 53 Steps pro Job sowie Atma-Orte und fünf Materialzeilen stammen aus der Vorlage.
2. Links Instanz wechseln, Trenner ziehen oder doppelklicken. Bei höchstens 660 logischen Pixeln oben horizontal scrollen. Bei höchstens 850 entfallen Emblem und Step-Gesamtsumme. Sternbild erst oberhalb von 930. Im schmalen Modus bleiben an den Phasen die Zahlen ohne Balken.
3. Checkbox und Pfeil getrennt klicken, Step-Notiz durch kurzes Verweilen prüfen. Suche etwa nach Lion oder Outer La Noscea. Ansicht öffnet oder schließt Phasen. Materialien nach Fehlmenge sortieren, fehlende filtern. Das Öl hat unbekannten Bestand.
4. Bearbeiten oder Vorlagen → Vorlage bearbeiten. Beide verwenden dieselben Beispieldaten. G-Nummer öffnet die Zuordnung mit Mitgliedern, unabhängig, bestehender oder neuer Gruppe. Keine Synchronisierung. Über ••• bearbeiten, Step ergänzen oder entfernen. Abbrechen stellt die Kopie wieder her, Übernehmen behält nur den Sitzungsstand.
5. Einstellungen oder Dichte im Fußbereich öffnen. Komfortabel, Kompakt und Dicht nutzen 38, 32 und 26 logische Pixel für Steps. Diagnose zeigt nur Erläuterungen. Zurücksetzen fragt nach.

### Ergänzungen ohne gestalterische Freigabe

- Einstellungen → Weitere Optionen · Entwurf zeigt Hybrid, Hierarchy (durchgehende Liste) und Sections (ab 880 verfügbaren Einheiten zwei Spalten), Auswahl der Seitenleiste und Step-Hinweise. Bei wenig Platz füllt die Seitenleiste vorübergehend den Arbeitsbereich. Mit × zurück. Der Standard ist der zentrierte Gruppendialog der HTML.
- Im Editor unter Ansicht eine Instanz oder eine Phase für die gewählte Instanz ergänzen. In den Zusatzlayouts zuerst den Instanzkopf anklicken. Auf Phase oder Step über ••• ein Item oder Jobziel hinzufügen. Unter Warrior → Zodiac → Weapon + Materia den Step öffnen, an der Materia über ••• Menge bzw. Qualität bearbeiten. Die Zusatzanforderungen sind reine Beispiele. Es gibt keine fachlichen Berechnungen, Validierung oder echten Suchkataloge.

## Neubau und Grenzen

Der alte Zustand ist unter 5df27b5 erreichbar. Preview.cs und Refinement.cs einschließlich aller bisherigen Renderer und Varianten wurden entfernt. Geblieben sind Plugin-Lebenszyklus, /ptui, Projektdatei und Paketweg. Sample.cs enthält nur die temporäre Beispielstruktur. Mix, Canvas, Board und Dialogs sind neu. ImDrawList zeichnet die Flächen und Texte, 17 × 17 große Häkchen, Pfeile, Stern und Balken. Eigene Trefferflächen trennen Aufklappen und Abhaken. Native Child-Fenster, Eingabefelder, Combos und Popups übernehmen Scrollen, Texteingabe und Fokus. Kein WebView und keine Bildkopie.

| Element und Ziel | Umsetzung laut Code und Grund | Alternative und Aufwand |
|---|---|---|
| Integrierte Checkboxen und Pfeile | Eigene Linien und Rechtecke statt vom Widget-Rahmen abhängiger Maße. Keine rechte Ersatzposition. | Kein bekannter technischer Hinderungsgrund. Ingame Ausrichtung prüfen. |
| Segoe UI und CSS-Gewichte | Aktiver Dalamud-Font, Größen pro Element, zweiter leicht versetzter Textzug für Betonung. Andere Laufweiten möglich. | Eigener Fontatlas mit mehreren Schnitten, mittlerer Aufwand. |
| Kopf und Sterne | Vektorzeichnung, ruhige einfarbige Grundfläche. Maskierung, Schatten, exakte Verläufe und Drehanimation bewusst ausgelassen. | Weitere DrawList-Geometrie und zeitabhängige Interpolation, mittlerer Aufwand. |
| Suchfeld, Auswahl und Dialoge | Native Felder, Komboboxpfeile und modale Fenster. Tastaturfokus, Scrollbalken, Dialoghöhe und Umbruch können vom Browser abweichen. Gruppen-Popover wie das HTML-dialog zentriert. | Eigene Auswahlfelder und exaktes Textmaß pro Dialog, mittlerer Aufwand. |
| Mediengrenzen und Größen | Fensterinhalt relativ zur nativen Zeilenhöhe statt Browser-Viewport. Kopf und Fuß bleiben sichtbar. Bei sehr schmaler Breite umbrechende Werkzeuge. | Exakte Anpassung nach Vergleich bei konkreter Skalierung, geringer bis mittlerer Aufwand. |

Keine nachgewiesene allgemeine ImGui-Grenze für die Zeilenintegration. Unterschiede in der tatsächlichen Darstellung bleiben bis zur Nutzerprüfung offen. Lokaler Roslyn-Check gegen API 15.0.5.0 einschließlich Prüfung des Anfangszustands, Abbruchkopie und Reset. Keine Ingame-Prüfung durch Work. Der maßgebliche Release-Build läuft in GitHub Actions mit .NET 10 und prüft Assembly, Archiv und Repo-Manifest.

## Veröffentlichung · 27.12.2026

[Quellstand 51e596c](https://github.com/InvaliderName/ImGuiLab/commit/51e596c) · [Release 0.2.0.0 aus 14da89a](https://github.com/InvaliderName/ImGuiLab/releases/tag/v0.2.0.0) · [Prüflauf 52049045827](https://github.com/InvaliderName/ImGuiLab/actions/runs/52049045827).

Build ohne Fehler oder Warnungen. Paket und API-15-Manifest gültig. Beide öffentlichen Downloads stimmen bytegenau mit den geprüften CI-Dateien überein (SHA-256 des ZIP 090ED4920379A7EF5D7C7C830DEA4DEE6E387379265727B53E25D687746A0355). Der einmalig an den geprüften Vorgänger gebundene Release-Auslöser wurde zurückgestellt. Stand für die visuelle Nutzerabnahme bereit. Kein Tracker-Release.
