using System;
using MelonLoader;

using Il2Cppifapp.Game.UI.LayerCanvas;
using Il2Cppifapp.Game.UI.LayerCanvas.Settings;
using Il2CppLowiro.LayerCanvas;
using Row = Il2CppSystem.ValueTuple<Il2CppLowiro.LayerCanvas.LayerGroup, float, Il2CppSystem.Action>;
namespace InfAuto;

internal static class SettingsRow
{
    static LayerCanvasSettingsGameplayPanel owner;
    static LayerCanvasSettingsSegmentedSelector selector;
    static Row row;
    static void Refresh()
    {
        if (!selector)
            return;
        foreach (var t in selector.titleText)
            t.SetTextSourceExplicit(TextSource.Direct("Autoplay"));
        foreach (var t in selector.leftButtonText)
            t.SetTextSourceExplicit(TextSource.Direct("OFF"));
        foreach (var t in selector.rightButtonText)
            t.SetTextSourceExplicit(TextSource.Direct("ON"));
        selector._rPA(true, (LayerCanvasSettingsSegmentedSelector._Cg)(Config.Enabled ? 1 : 0));
    }
    static void Choose(bool value)
    {
        try
        {
            Config.Save(value);
            Refresh();
        }
        catch (Exception e) { MelonLogger.Error(e.ToString()); }
    }

    public static void Append(IntPtr ptr)
    {
        try
        {
            var p = new LayerCanvasSettingsGameplayPanel(ptr);
            var list = p._XwA;
            if (list == null || list.Count == 0)
                return;
            if (!owner || owner.Pointer != ptr || !selector || row == null)
            {
                var candidate = p._wKA();
                var closure = candidate.Item3.Target.TryCast<LayerCanvasSettingsGameplayPanel._JF>();
                var control = closure != null ? closure._KWA : candidate.Item1.GetComponentInChildren(Il2CppInterop.Runtime.Il2CppType.Of<LayerCanvasSettingsSegmentedSelector>(), true)?.TryCast<LayerCanvasSettingsSegmentedSelector>();

                if (!control)
                {
                    return;
                }
                control.OnLeftPressed = (Action)(() => { Choose(false); });
                control.OnRightPressed = (Action)(() => { Choose(true); });
                control.OnHovered = (Action<bool>)(_ => { });
                candidate.Item3 = (Action)Refresh;
                owner = p;
                selector = control;
                row = candidate;
            }
            Refresh();
            list.Insert(Math.Min(7, list.Count), row);
        }
        catch (Exception e) { MelonLogger.Error("Native row: " + e); }
    }
}
