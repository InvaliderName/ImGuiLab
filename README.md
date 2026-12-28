# ImGuiLab · Materialübersicht 0.2.2.0

Die native Designprobe öffnet mit **/ptui → Materialien**. [Installationsquelle](https://github.com/InvaliderName/ImGuiLab/releases/latest/download/repo.json). Nur lokale Beispieldaten, keine Verbindung zum Tracker.

## Zwischenabnahme · offen

1. Onyx überfahren. Im Balken stehen 114 (100) / 300 · 38 %, rechts fehlen 186. Im Tooltip sind in A 100 abgeschlossen und 14 dem zweiten Step zugeteilt. In B fehlen 100 auf Phasenebene. Cobalt Ingot zeigt 70 (30) / 90 · 78 %.
2. Silver Ingot ist vollständig durch Bestand gedeckt (gelb), Darksteel Ingot abgeschlossen (grün). Bei Alumina Salts bleibt ein Drittel grün, der Rest grau. Fragezeichen kennzeichnen unbekannte Werte. Battledance Materia III demonstriert den bestätigten Nullbestand.
3. Fenster schmaler ziehen und die Beschriftung mit dem vollständigen Tooltip vergleichen. Bei Thavnairian Mist über dem Balken bleiben und mit Bild ab/auf zwischen den zehn Instanzen blättern. Bitte Lesbarkeit und diese Begrenzung des Tooltips beurteilen.

Lokal mit API 15 kompiliert. Acht Beschriftungen und bekannte Fehlmengen gegen die Herkunftszeilen geprüft. ZIP und Manifest validiert. Keine Ingame-Prüfung durch Work. Produktive Filter, Bestandsbearbeitung und Integration folgen erst nach Freigabe im Tracker.

## Veröffentlichung der Probe 0.2.2.0

[Quellstand ac79beb](https://github.com/InvaliderName/ImGuiLab/commit/ac79beb) · [Release 9d2eada](https://github.com/InvaliderName/ImGuiLab/releases/tag/v0.2.2.0) · [SDK-Build und öffentliche Downloads](https://github.com/InvaliderName/ImGuiLab/actions/runs/52355869348). Keine Fehler oder Warnungen. Manifest und ZIP per SHA-256 bestätigt. ZIP-Prüfsumme `33C6A65FD9E8A18FAD80396E900F6FB4A95FD4059693A0539AC3B8107C614EB5`. Der reguläre Workflow wurde wiederhergestellt. Die Freigabe zur Veröffentlichung der Probe gilt ausschließlich für ImGuiLab.

---

# ImGuiLab · Library 0.2.1.0

## Visuelle Zwischenabnahme

Mit /ptui im Hauptfenster auf **Projekte** klicken. Die Bibliothek ist ein eigenes verschiebbares Fenster. Vorlagen zeigt eigene Einträge und den leeren Bereich für integrierte Vorlagen. Der Arbeitsbereich bleibt beim Öffnen unverändert.

1. Ordner aufklappen, Fenster schmaler ziehen und durch die Liste scrollen. Lange Einträge überfahren. Eine Zeile auswählen und die Hervorhebung beim Wiederöffnen prüfen.
2. Unten **Bibliothek offen lassen** einschalten. Einträge auf Ordner oder „Ohne Ordner“ ziehen. Auf einer Eintragszeile ober- oder unterhalb der Mitte ablegen. Ordner lassen sich untereinander verschieben. Rechtsklick zeigt Beispielaktionen. Plus legt lokale Muster an.
3. Zwischen Projekten und Vorlagen wechseln. Breite, Lesbarkeit, Auswahl, Zielmarkierung und Anordnung der Aktionen beurteilen.

Reine Gestaltungsprobe. Die Einträge verwenden denselben Musterinhalt mit wechselndem Titel. Kontextmenüs sind exemplarisch. Während der Lab-Bearbeitung ggf. erst den Entwurf schließen und nochmals auswählen. Keine produktiven Daten, kein dauerhafter Zustand. Der produktive Projekt-Editor wird separat entwickelt. Keine Ingame-Prüfung durch Work.

Eigenständige native Designprobe für Dalamud API 15. Unter /xlsettings → Experimental → Custom Plugin Repositories die bestehende Adresse aktivieren und unter /xlplugins **Project Tracker UI Lab** installieren oder aktualisieren.

    https://github.com/InvaliderName/ImGuiLab/releases/latest/download/repo.json

Öffnen mit **/ptui**. Kein Zugriff auf Projekte, Spielerdaten, Konfiguration oder Inventar. Keine Speicherung durch das Plugin. Beim Neuladen oder nach bestätigtem Zurücksetzen erscheint wieder das Beispiel. Das echte Tracker-Plugin wird nicht benötigt.

## Feinschliff 0.2.0.1

Die Grundgestaltung aus 0.2.0.0 ist nutzerseitig freigegeben. Die folgenden Details warten auf visuelle Prüfung. Alle Ansichten verwenden dieselbe Zeile. Nach Name und rechtem Aktions- bzw. Fortschrittsbereich bleibt die Restbreite für die dezente Notiz. Kein Platzhalter, keine eigene Zeile. Unter 20 verfügbaren logischen Pixeln bleibt die Notiz ausschließlich im Hinweis. Auch bei deaktivierten Notizhinweisen bleiben gekürzte Texte beim Verweilen über dem Namen lesbar. Im Projekt- und Vorlageneditor über ••• → Bearbeiten den Namen und die Notiz ändern.

Die HTML-Funktion draw zeigte im aufgeklappten Step nur den Detailtext, materials nur die Übersicht. Die zusätzliche Zeile mit schwacher Beschriftung und isoliertem × in Board.Requirements war ein Lab-Platzhalter für die fehlende Baumansicht. Die neue Zeile folgt der Einrückung des zugehörigen Elements, mit 18-Pixel-Icon, hellem Namen, dezenter Qualität und rechts dem Bestand im Verhältnis zur jeweiligen Menge. Im Editor steht die Menge direkt vor •••. Zeilenhöhe 24 bis 34 logische Pixel je Dichte. Im Spiel werden nur die sieben festen Icon-Nummern über den Dalamud-Texturdienst geladen. Bei fehlender Textur oder freier Eingabe bleibt der Stern. Die Schreibweise Radz-at-Han Quenching Oil folgt dem englischen Item-Eintrag.

### Prüfpunkte nach /ptui oder Zurücksetzen

- Warrior → Atma mit Phasennotiz und Gebietsnotizen an den Steps. Phasen und Steps einklappen. Warrior → Novus → Infuse Sphere Scroll using Materia für langen Namen und lange Notiz. Fenster verkleinern, Namen überfahren und mit beiden Editoren vergleichen.
- Warrior → Zodiac zeigt nur 20 Silver Ingot auf Phasenebene (10 vorhanden). Weapon + Materia zeigt die zugeordneten 100 (50 vorhanden) sowie 0/2 Battledance Materia III. Materialien zeigt 60/120 Silver Ingot. Oil hat unbekannten Bestand.
- Warrior → Zenith → Combine hat keine Notizen und enthält alle drei Thavnairian Mist dieser Phase. Bei Paladin ebenfalls drei. Die Übersicht zeigt 6/6. Unter Warrior → Novus liegen 16/40 Alexandrite direkt in der Phase, unter Zodiac Braves 3/6 Alumina Salts.
- Die Zuordnungen sind statische Beispiele, keine Anleitung für das Relic. Die Übersicht bleibt auch nach temporären Änderungen fest. Neue oder mengenmäßig geänderte Testzeilen haben keinen berechneten Bestand. Lokal geprüft wurden der Startzustand, die Rückkehr aus dem Entwurf, Reset und die Summen aller sieben Materialbeispiele gegen die Übersicht. Keine Ingame-Prüfung durch Work.

## Vergleich

Einzige Vorlage ist der Anhang **Project-Tracker-Mix(2).html**, 24 194 Bytes, SHA-256 FB064DA615CB723090EEB332242551BC840E4B08ADCB4E119CE111EC646C5EF5. HTML, CSS und JavaScript vollständig gelesen. In Edge bei 600, 1050 und 1420 × 770 sowie Editor, Gruppendialog, Einstellungen und Materialliste bei 980 × 600 betrachtet. Für den Vergleich die Breite der inneren App heranziehen. Die HTML hat Seitenränder und endet bei 1250 px. Im Spiel kann das Fenster frei weiter wachsen.

1. Hybrid, Kompakt. Warrior / Ragnarok, 2 von 8, Atma geöffnet, Lion erledigt. Projekt 28 von 80, 35 %. Die zehn Jobs, Waffen, acht Phasen, 53 Steps pro Job sowie Atma-Orte und fünf Materialzeilen stammen aus der Vorlage.
2. Links Instanz wechseln, Trenner ziehen oder doppelklicken. Bei höchstens 660 logischen Pixeln oben horizontal scrollen. Bei höchstens 850 entfallen Emblem und Step-Gesamtsumme. Sternbild erst oberhalb von 930. Im schmalen Modus bleiben an den Phasen die Zahlen ohne Balken.
3. Checkbox und Pfeil getrennt klicken, Step-Notiz durch kurzes Verweilen prüfen. Suche etwa nach Lion oder Outer La Noscea. Ansicht öffnet oder schließt Phasen. Materialien nach Fehlmenge sortieren, fehlende filtern. Das Öl hat unbekannten Bestand.
4. Bearbeiten oder Vorlagen → Vorlage bearbeiten. Beide verwenden dieselben Beispieldaten. G-Nummer öffnet die Zuordnung mit Mitgliedern, unabhängig, bestehender oder neuer Gruppe. Keine Synchronisierung. Über ••• bearbeiten, Step ergänzen oder entfernen. Abbrechen stellt die Kopie wieder her, Übernehmen behält nur den Sitzungsstand.
5. Einstellungen oder Dichte im Fußbereich öffnen. Komfortabel, Kompakt und Dicht nutzen 38, 32 und 26 logische Pixel für Steps. Diagnose zeigt nur Erläuterungen. Zurücksetzen fragt nach.

### Ergänzungen zur ursprünglichen HTML-Referenz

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

## Veröffentlichung 0.2.0.1 · 27.12.2026

[Quellstand a915d02](https://github.com/InvaliderName/ImGuiLab/commit/a915d02) · [Testversion aus 7439729](https://github.com/InvaliderName/ImGuiLab/releases/tag/v0.2.0.1) · [Build und öffentliche Downloadprüfung](https://github.com/InvaliderName/ImGuiLab/actions/runs/52127327380).

0 Warnungen, 0 Fehler. Paket und API-15-Manifest gültig. Beide öffentlichen Downloads stimmen laut SHA-256 mit den geprüften Release-Artefakten überein. ZIP SHA-256 8015352123BE5253F573DFF5EF0F11023F75FA37E323CF577167D2D3C8F49B79. Der einmalige Veröffentlichungsauslöser wurde zurückgestellt. Ingame-Abnahme des Feinschliffs steht aus.

## Veröffentlichung 0.2.1.0 · 28.12.2026

[Library-Quellstand ee84ef9](https://github.com/InvaliderName/ImGuiLab/commit/ee84ef9) und [Release cdbacb9](https://github.com/InvaliderName/ImGuiLab/releases/tag/v0.2.1.0). Lokal Startdaten, Abbruch, Reset, Umfang der Listen und Paket validiert. [SDK-Build und Prüfung der öffentlichen Downloads](https://github.com/InvaliderName/ImGuiLab/actions/runs/52209894371) mit 0 Fehlern und 0 Warnungen. ZIP SHA-256 F4FC191855C72E84E136DFB2A3A924C66EE4F8FD1AB003D1248429EDDE6AF165. Regulärer Workflow wiederhergestellt. Visuelle Freigabe offen.
