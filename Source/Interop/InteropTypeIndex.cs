namespace InfAuto;

internal static class InteropTypeIndex
{
    internal static readonly Dictionary<string, Type> Types = new();

    static InteropTypeIndex()
    {
        Register(typeof(Il2Cpp_d._lD));
        Register(typeof(Il2Cpp_d._OD));
        Register(typeof(Il2Cpp_d._qD));
        Register(typeof(Il2Cpp_b._R));
        Register(typeof(Il2Cpp_b._Y));
        Register(typeof(Il2Cpp_b._cA));
        Register(typeof(Il2Cpp_b._eA));
        Register(typeof(Il2Cppifapp.Game.LogicalNotePlayer));
        Register(typeof(Il2Cppifapp.Game.Scenes.CoreScene));
        Register(typeof(Il2Cppifapp.Game.Scenes.Game.Track));
        Register(typeof(Il2Cppifapp.Game.UI.LayerCanvas.LayerCanvasSettingsGameplayPanel));
    }

    static void Register(Type type) => Types.Add(type.Name, type);
}
