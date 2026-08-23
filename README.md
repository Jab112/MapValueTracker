# Map Value Tracker

Kleines ExileCore-Addon, das dir live anzeigt, wie viel Chaos-/Divine-Value du
in der aktuellen Map bisher gefunden hast.

Es rührt **Ninja Price ("Get-Chaos-Value")** nicht an - es liest dessen
Preisdaten nur über die offiziell exportierte ExileCore-`PluginBridge`
(`NinjaPrice.GetValue` / `NinjaPrice.GetBaseItemTypeValue`), die Ninja Price
selbst für genau solche Zwecke bereitstellt.

## Voraussetzung

Das Plugin **[Ninja Price / Get-Chaos-Value](https://github.com/instantsc/Get-Chaos-Value)**
muss installiert und aktiviert sein - Map Value Tracker holt sich darüber alle
Preise.

## Was es macht

1. Summiert den aktuellen Gesamtwert deines Inventars (gleiche Item-Liste wie
   Ninja Price's eigene "Inventory Value"-Anzeige).
2. Zieht davon eine einstellbare **Baseline** ab (der Wert, den du dauerhaft im
   Inventar mit dir rumträgst).
3. Zeigt die Differenz an - also das, was du seit dem Setzen der Baseline
   (z.B. beim Map-Start) eingesammelt hast, wahlweise in Chaos und/oder Divine.

## Einstellungen

- **Baseline (dauerhafter Inventarwert)** - Slider zum manuellen Eintragen.
- **Baseline auf aktuellen Inventarwert setzen** - Button: übernimmt den
  gerade angezeigten Gesamtwert deines Inventars als neue Baseline (Inventar
  muss offen sein).
- **Gesamtwert zusätzlich anzeigen** - zeigt zusätzlich den kompletten
  Inventarwert (inkl. Baseline) an.
- **Divine-Wert zusätzlich anzeigen** - zeigt den gefundenen Wert zusätzlich
  in Divine Orbs an, wie bei Ninja Price.
- Position X/Y, Textgröße, Farben (positiv/negativ gefunden).

## Wichtige Einschränkung

Wie Ninja Price's eigene Inventarwert-Anzeige funktioniert das nur, **während
das Inventar-Fenster offen ist** - das Spiel liefert Item-Daten dem HUD nicht,
solange das Panel zu ist. Das ist eine generelle ExileCore-Einschränkung,
keine Design-Entscheidung dieses Addons.

## Installation

1. Diesen Ordner nach `Plugins/Source/MapValueTracker` kopieren.
2. HUD (neu) starten - wird wie jedes andere Source-Plugin automatisch erkannt
   und dynamisch kompiliert, keine manuelle Registrierung nötig.
3. In den Plugin-Einstellungen "Map Value Tracker" aktivieren.
4. Einmal Baseline setzen (Inventar auf, Button drücken, oder Wert manuell
   eintragen).
