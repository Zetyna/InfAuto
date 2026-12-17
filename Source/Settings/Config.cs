using MelonLoader.Utils;
namespace InfAuto;

internal static class Config
{
    static readonly string file = Path.Combine(MelonEnvironment.UserDataDirectory, "InfAuto.cfg");
    internal static bool Enabled
    {
        get; private set;
    }
    internal static void Load()
    {
        if (!File.Exists(file))
        {
            Save(true);
            return;
        }
        Enabled = File.ReadLines(file).Any(s => s.Trim() is "autoplay=1" or "autoplay=true");
    }

    internal static void Save(bool value)
    {
        File.WriteAllText(file, value ? "autoplay=1\n" : "autoplay=0\n");
        Enabled = value;
    }
}

