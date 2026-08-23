using ExileCore.Shared.Attributes;
using ExileCore.Shared.Interfaces;
using ExileCore.Shared.Nodes;
using SharpDX;

namespace MapValueTracker;

public class Settings : ISettings
{
    public ToggleNode Enable { get; set; } = new ToggleNode(true);

    [Menu("Anzeige aktivieren")]
    public ToggleNode ShowOverlay { get; set; } = new ToggleNode(true);

    [Menu("Baseline (dauerhafter Inventarwert)",
        "Chaos Value, das immer von der Anzeige abgezogen wird - z.B. Sachen, die du generell im Inventar mit dir trägst. " +
        "Alles darüber gilt als 'in der Map gefunden'.")]
    public RangeNode<int> BaselineValue { get; set; } = new RangeNode<int>(0, 0, 200000);

    [Menu("Baseline auf aktuellen Inventarwert setzen",
        "Übernimmt den gerade angezeigten Gesamtwert deines Inventars als neue Baseline. Inventar muss dafür offen sein.")]
    public ButtonNode CaptureBaseline { get; set; } = new ButtonNode();

    [Menu("Gesamtwert zusätzlich anzeigen", "Zeigt neben dem gefundenen Wert auch den kompletten Inventarwert (inkl. Baseline) an.")]
    public ToggleNode ShowTotal { get; set; } = new ToggleNode(false);

    [Menu("Divine-Wert zusätzlich anzeigen", "Zeigt den gefundenen Wert zusätzlich in Divine Orbs an, wie bei Ninja Price.")]
    public ToggleNode ShowDivineValue { get; set; } = new ToggleNode(true);

    [Menu("Textgröße")]
    public RangeNode<int> TextScale { get; set; } = new RangeNode<int>(2, 0, 10);

    [Menu("Position X")]
    public RangeNode<int> PositionX { get; set; } = new RangeNode<int>(100, 0, 4000);

    [Menu("Position Y")]
    public RangeNode<int> PositionY { get; set; } = new RangeNode<int>(100, 0, 4000);

    [Menu("Textfarbe (positiv gefunden)")]
    public ColorNode PositiveColor { get; set; } = new(new Color(120, 230, 120, 255));

    [Menu("Textfarbe (negativ / unter Baseline)")]
    public ColorNode NegativeColor { get; set; } = new(new Color(230, 120, 120, 255));
}
