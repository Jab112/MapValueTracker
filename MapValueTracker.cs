using System;
using ExileCore;
using ExileCore.PoEMemory.MemoryObjects;
using ExileCore.PoEMemory.Models;
using ExileCore.Shared.Enums;
using Vector2 = System.Numerics.Vector2;

namespace MapValueTracker;

// Small companion addon for Ninja Price ("Get-Chaos-Value"): it does NOT touch that
// plugin at all, it just reads item prices from it via ExileCore's PluginBridge
// (Ninja Price already exposes "NinjaPrice.GetValue" / "NinjaPrice.GetBaseItemTypeValue"
// for exactly this kind of use).
//
// It sums up the current inventory value the same way Ninja Price's own
// "Inventory Value" widget does, subtracts a user-configured Baseline (the value
// of stuff you always carry around), and shows the difference - i.e. what you
// picked up so far in the current map. Same as Ninja Price's own widgets, it also
// shows a Divine-Orb-converted line underneath.
public class MapValueTracker : BaseSettingsPlugin<Settings>
{
    private const string DivineOrbMetadataPath = "Metadata/Items/Currency/CurrencyModValues";

    private Func<Entity, double>? _ninjaGetValue;
    private Func<BaseItemType, double>? _ninjaGetBaseItemTypeValue;
    private BaseItemType? _divineOrbBaseItemType;
    private bool _warnedMissingBridge;

    public override bool Initialise()
    {
        Name = "Map Value Tracker";
        Settings.CaptureBaseline.OnPressed += CaptureBaselineNow;
        return base.Initialise();
    }

    private bool TryResolveNinjaPriceBridge()
    {
        if (_ninjaGetValue != null && _ninjaGetBaseItemTypeValue != null) return true;

        _ninjaGetValue ??= GameController.PluginBridge.GetMethod<Func<Entity, double>>("NinjaPrice.GetValue");
        _ninjaGetBaseItemTypeValue ??=
            GameController.PluginBridge.GetMethod<Func<BaseItemType, double>>("NinjaPrice.GetBaseItemTypeValue");

        if (_ninjaGetValue == null || _ninjaGetBaseItemTypeValue == null)
        {
            if (!_warnedMissingBridge)
            {
                LogError("Map Value Tracker: NinjaPrice-Bridge-Methoden wurden nicht gefunden - ist das Ninja Price Plugin aktiviert?");
                _warnedMissingBridge = true;
            }

            return false;
        }

        _warnedMissingBridge = false;
        return true;
    }

    // Returns null while the Divine Orb's price isn't available yet (e.g. Ninja Price
    // still loading its data on the first few frames after HUD start).
    private double? GetDivinePrice()
    {
        _divineOrbBaseItemType ??= GameController.Files.BaseItemTypes.Translate(DivineOrbMetadataPath);
        if (_divineOrbBaseItemType == null) return null;

        try
        {
            var value = _ninjaGetBaseItemTypeValue!(_divineOrbBaseItemType);
            return value > 0 ? value : null;
        }
        catch
        {
            return null;
        }
    }

    // Returns double.NaN when the inventory isn't open / readable right now.
    private double GetCurrentInventoryValue()
    {
        var inventoryPanel = GameController.Game.IngameState.IngameUi.InventoryPanel;
        if (inventoryPanel == null || !inventoryPanel.IsVisible) return double.NaN;

        var items = inventoryPanel[InventoryIndex.PlayerInventory]?.VisibleInventoryItems;
        if (items == null) return double.NaN;

        var total = 0d;

        foreach (var item in items)
        {
            if (item?.Item == null || !item.Item.IsValid) continue;

            try
            {
                total += _ninjaGetValue!(item.Item);
            }
            catch
            {
                // Ninja Price failed to price this particular item this frame (e.g.
                // still reloading its price data) - just skip it instead of crashing.
            }
        }

        return total;
    }

    private void CaptureBaselineNow()
    {
        if (!TryResolveNinjaPriceBridge()) return;

        var total = GetCurrentInventoryValue();
        if (double.IsNaN(total)) return; // inventory not open right now, nothing to capture

        Settings.BaselineValue.Value = (int)Math.Round(total);
    }

    public override void Render()
    {
        if (!Settings.Enable || !Settings.ShowOverlay) return;
        if (!TryResolveNinjaPriceBridge()) return;

        var total = GetCurrentInventoryValue();
        if (double.IsNaN(total)) return; // inventory closed - same limitation Ninja Price's own widget has

        var found = total - Settings.BaselineValue.Value;

        var text = $"Gefunden: {found:0.#}c";
        if (Settings.ShowTotal)
            text += $"  (Gesamt: {total:0.#}c)";

        if (Settings.ShowDivineValue)
        {
            var divinePrice = GetDivinePrice();
            if (divinePrice is > 0)
                text += $"\nGefunden: {(found / divinePrice.Value):0.##}d";
        }

        var pos = new Vector2(Settings.PositionX.Value, Settings.PositionY.Value);
        var color = found < 0 ? Settings.NegativeColor.Value : Settings.PositiveColor.Value;

        using (Graphics.SetTextScale(Settings.TextScale.Value))
        {
            Graphics.DrawText(text, pos, color);
        }
    }
}
