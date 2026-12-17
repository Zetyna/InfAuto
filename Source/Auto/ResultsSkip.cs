using Il2CppInterop.Runtime;
namespace InfAuto;

internal static class ResultsSkip
{
    internal static bool Redirects(nint from, nint to, out nint destination)
    {
        destination = 0;
        if (!Config.Enabled || Memory.Text(from) != "GameScene" || Memory.Text(to) != "ResultsScene")
            return false;
        destination = IL2CPP.il2cpp_string_new("SongSelectScene");
        return destination != 0;
    }
}
