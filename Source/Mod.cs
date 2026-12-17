using MelonLoader;
using InfAuto;
[assembly: MelonInfo(typeof(Mod), "InfAuto", "1.0.0", "Zetyna")]
[assembly: MelonGame("lowiro", "infalsus")]
namespace InfAuto;

public sealed class Mod : MelonMod
{
    public override void OnLateInitializeMelon()
    {
        try
        {
            Config.Load();
            Offsets.Resolve();

            Hooks.Install();
            LoggerInstance.Msg("InfAuto 1.0.0 ready");
        }
        catch (Exception e) { Hooks.Uninstall(); LoggerInstance.Error(e.ToString()); }
    }
    public override void OnDeinitializeMelon() => Hooks.Uninstall();
}
