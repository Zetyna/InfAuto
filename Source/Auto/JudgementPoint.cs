using UnityEngine;
using MelonLoader;
namespace InfAuto;

internal static class JudgementPoint
{
    static readonly HashSet<nint> hidden = new();
    static bool warned;

    internal static void SuppressAt(nint track)
    {
        if (!Hooks.Writing || !Memory.LooksLikeObject(track))
            return;
        hidden.Clear();
        Set(track, Offsets.Track.SkyCursor, false);
        Set(track, Offsets.Track.SkyCursorRenderer, false);
        Set(track, Offsets.Track.SkyGhostCursor, false);
        Set(track, Offsets.Track.CursorExtras, false);
    }

    static void Set(nint track, int offset, bool visible)
    {
        var ptr = Memory.Ptr(track + offset);
        if (!Memory.LooksLikeObject(ptr))
            return;
        var obj = new Component(ptr).gameObject;
        if (!obj || obj.activeSelf == visible)
            return;
        if (visible && !hidden.Remove(obj.Pointer))
            return;
        if (!visible)
            hidden.Add(obj.Pointer);
        obj.SetActive(visible);
    }

    internal static void KeepOff(nint track)
    {
        if (!Hooks.Writing && hidden.Count == 0)
            return;
        if (!Memory.LooksLikeObject(track))
            return;
        if (!Hooks.Writing)
        {
            Set(track, Offsets.Track.SkyCursor, true);
            Set(track, Offsets.Track.SkyCursorRenderer, true);
            Set(track, Offsets.Track.CursorExtras, true);
            hidden.Clear();
            return;
        }
        var engine = Memory.Ptr(track + Offsets.Track.Engine);
        if (!Memory.LooksLikeObject(engine))
            return;
        float x = Memory.F32(engine + Offsets.Engine.CursorRaw);
        if (x is >= 0 and <= 1)
            return;
        float edge = x < 0 ? 0 : 1;
        Memory.WriteF32(engine + Offsets.Engine.CursorRaw, edge);
        Memory.WriteF32(engine + Offsets.Engine.CursorClamped, edge);
        Set(track, Offsets.Track.SkyGhostCursor, false);
    }

    internal static void NoteFailure(Exception error)
    {
        if (!warned)
            MelonLogger.Warning(error.Message);
        warned = true;
    }

    internal static void Reset() => warned = false;
}
