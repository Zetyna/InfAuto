using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common;
using MelonLoader;
using MelonLoader.NativeUtils;
namespace InfAuto;

internal static unsafe class Hooks
{
    static readonly Stack<Action> detach = new();
    static bool faulted;
    internal static bool Writing => Config.Enabled && !faulted;

    static T Bind<T>(string type, string name, nint callback) where T : Delegate
    {
        var method = InteropTypeIndex.Types[type].GetMethod(name)
            ?? throw new MissingMethodException(type, name);
        var field = Il2CppInteropUtils.GetIl2CppMethodInfoPointerFieldForGeneratedMethod(method);
        var info = (nint)field.GetValue(null);
        if (info == 0 || *(nint*)info == 0)
            throw new MissingMethodException(type, name);
        var hook = new NativeHook<T> { Target = *(nint*)info, Detour = callback };
        hook.Attach();
        detach.Push(() => hook.Detach());
        return hook.Trampoline;
    }

    internal static void Uninstall()
    {
        while (detach.TryPop(out var undo))
            undo();
    }

    static void Fault(string where, Exception error)
    {
        if (!faulted)
            MelonLogger.Error($"{where}: {error}");
        faulted = true;
    }
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate void FrameFn(nint self, double time, nint queue, nint methodInfo);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate void ChartFn(nint lnp, double chartTime, double trackTime, double unitsPerSecond, nint laneLists, double window);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate void SafeAreaFn(nint self, double delta, byte inWindow, nint methodInfo);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate nint TransitionFn(nint self, int flags, nint unloadName, nint loadName, nint onUnload, nint onLoaded, nint onLoadedSecond, nint onReady);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate void ShowFn(nint self, nint flags);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate byte FlickFn(nint self, nint noteDict, nint note, byte cursorOnNote, nint outGrade, nint methodInfo);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate void TrackFn(nint self);
    static FrameFn _frameTramp;
    static ChartFn _chartTramp;
    static SafeAreaFn _safeareaTramp;
    static TransitionFn _transitionTramp;
    static ShowFn _settingsShowTramp;
    static FlickFn _flickTramp;
    static TrackFn _trackOnEnableTramp;
    static TrackFn _trackUpdateTramp;
    internal static void Install()
    {
        _frameTramp = Bind<FrameFn>("_lD", "_BY", (nint)(delegate* unmanaged[Cdecl]<nint, double, nint, nint, void>)&FrameDetour);
        _chartTramp = Bind<ChartFn>("LogicalNotePlayer", "_qb", (nint)(delegate* unmanaged[Cdecl]<nint, double, double, double, nint, double, void>)&ChartDetour);
        _safeareaTramp = Bind<SafeAreaFn>("_lD", "_bY", (nint)(delegate* unmanaged[Cdecl]<nint, double, byte, nint, void>)&SafeAreaDetour);
        _transitionTramp = Bind<TransitionFn>("CoreScene", "_lF", (nint)(delegate* unmanaged[Cdecl]<nint, int, nint, nint, nint, nint, nint, nint, nint>)&SceneTransitionDetour);
        _settingsShowTramp = Bind<ShowFn>("LayerCanvasSettingsGameplayPanel", "_dlA", (nint)(delegate* unmanaged[Cdecl]<nint, nint, void>)&SettingsShowDetour);
        _flickTramp = Bind<FlickFn>("_lD", "_aY", (nint)(delegate* unmanaged[Cdecl]<nint, nint, nint, byte, nint, nint, byte>)&FlickDetour);
        _trackOnEnableTramp = Bind<TrackFn>("Track", "OnEnable", (nint)(delegate* unmanaged[Cdecl]<nint, void>)&TrackOnEnableDetour);
        _trackUpdateTramp = Bind<TrackFn>("Track", "Update", (nint)(delegate* unmanaged[Cdecl]<nint, void>)&TrackUpdateDetour);
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void FrameDetour(nint self, double time, nint queue, nint methodInfo)
    {
        try
        {
            if (Writing)
            {
                Song.Frame(self, time);
            }
            else
            {
                Song.LetGo(self, time);
            }
        }
        catch (Exception e)
        {
            Fault("_BY", e);
        }
        _frameTramp(self, time, queue, methodInfo);
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void ChartDetour(nint lnp, double chartTime, double trackTime, double unitsPerSecond, nint laneLists, double window)
    {
        if (Writing)
        {
            try
            {
                Song.Observe(lnp, chartTime);
            }
            catch (Exception e)
            {
                Fault("_qb", e);
            }
        }
        _chartTramp(lnp, chartTime, trackTime, unitsPerSecond, laneLists, window);
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void SafeAreaDetour(nint self, double delta, byte inWindow, nint methodInfo)
    {
        _safeareaTramp(self, delta, inWindow, methodInfo);
        if (!Writing)
        {
            return;
        }
        try
        {
            Song.Current.Bar.Pin(self);
        }
        catch (Exception e)
        {
            Fault("_bY", e);
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static nint SceneTransitionDetour(nint self, int flags, nint unloadName, nint loadName, nint onUnload, nint onLoaded, nint onLoadedSecond, nint onReady)
    {
        try
        {
            if (ResultsSkip.Redirects(unloadName, loadName, out var destination))
            {
                return _transitionTramp(self, flags, unloadName, destination, 0, 0, 0, 0);
            }
        }
        catch (Exception e)
        {
            Fault("Transition", e);
        }
        return _transitionTramp(self, flags, unloadName, loadName, onUnload, onLoaded, onLoadedSecond, onReady);
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void SettingsShowDetour(nint self, nint flags)
    {
        _settingsShowTramp(self, flags);
        try
        {
            SettingsRow.Append(self);
        }
        catch (Exception)
        {
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static byte FlickDetour(nint self, nint noteDict, nint note, byte cursorOnNote, nint outGrade, nint methodInfo)
    {
        if (Writing)
        {
            cursorOnNote = 1;
            try
            {
                Song.Current.Sky.AimAt(self, note);
            }
            catch (Exception e)
            {
                Fault("_aY", e);
            }
        }
        return _flickTramp(self, noteDict, note, cursorOnNote, outGrade, methodInfo);
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void TrackOnEnableDetour(nint self)
    {
        _trackOnEnableTramp(self);

        try
        {
            JudgementPoint.SuppressAt(self);
        }
        catch (Exception e)
        {
            JudgementPoint.NoteFailure(e);
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void TrackUpdateDetour(nint self)
    {
        _trackUpdateTramp(self);
        try
        {
            JudgementPoint.KeepOff(self);
        }
        catch (Exception e)
        {
            JudgementPoint.NoteFailure(e);
        }
    }
}
