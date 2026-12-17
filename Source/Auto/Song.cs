using System;

namespace InfAuto;

internal sealed class Song
{
    private readonly nint _owner;
    private double _lastMs = -1.0;

    internal static Song Current { get; private set; } = new Song(0);

    internal Chart Chart { get; } = new Chart();

    internal Floor Floor
    {
        get;
    }

    internal Sky Sky { get; } = new Sky();

    internal SkyBar Bar { get; } = new SkyBar();

    internal Song(nint owner, Floor previous = null)
    {
        _owner = owner;
        JudgementPoint.Reset();
        Floor = new Floor(Chart, previous);
    }

    internal static void Observe(nint lnp, double chartSeconds)
    {
        if (lnp != Current._owner)
        {
            Current = new Song(lnp, Current.Floor);
        }
        Current.Chart.TryLoad(lnp, chartSeconds * 1000.0);
    }

    internal static void Frame(nint engine, double seconds)
    {
        if (!Memory.LooksLikeObject(engine))
        {
            return;
        }
        double nowMs = Memory.F64(engine + Offsets.Engine.ChartTime) * 1000.0;
        if (double.IsFinite(nowMs) && nowMs > 0)
        {
            double drop = Current._lastMs - nowMs;
            if (Current._lastMs >= 0.0 && drop > 500.0 && IsRestart(Current.Chart, drop, nowMs))
            {
                Current = new Song(Current._owner, Current.Floor);
            }
            Song current = Current;
            current._lastMs = nowMs;

            if (Hooks.Writing)
            {
                current.Play(engine, seconds, nowMs);
            }
            else
            {
                current.LetGoLanes(engine, seconds);
            }
        }
    }

    private static bool IsRestart(Chart chart, double dropMs, double nowMs)
    {
        if (dropMs > 1500.0)
        {
            return true;
        }
        if (!chart.Loaded)
        {
            return true;
        }
        double threshold = Math.Max(chart.Notes[0].StartMs, 500.0);
        return nowMs <= threshold;
    }

    internal static void LetGo(nint engine, double seconds)
    {
        Current.LetGoLanes(engine, seconds);
    }

    private void LetGoLanes(nint engine, double seconds)
    {
        if (Floor.HoldsAny)
        {
            nint intPtr = Memory.InputLanes(engine);
            if (intPtr != 0)
            {
                Floor.LetGo(intPtr, seconds);
            }
        }
    }

    private void Play(nint engine, double seconds, double nowMs)
    {
        Sky.AimAtBar(Chart, nowMs);
        Sky.Hold(engine);
        nint intPtr = Memory.InputLanes(engine);
        if (intPtr != 0)
        {
            Floor.Tick(intPtr, seconds, nowMs);
        }
    }
}
