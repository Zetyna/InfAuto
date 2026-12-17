using System;
using System.Collections.Generic;

namespace InfAuto;

internal sealed class Sky
{
    private float _x;
    private bool _held;

    private ChartNote[] _bars = Array.Empty<ChartNote>();
    private int _revision = -1;
    private int next;
    private double previous;

    internal void AimAtBar(Chart chart, double now)
    {
        if (chart.Revision != _revision)
        {
            _revision = chart.Revision;
            _bars = Array.FindAll(chart.Notes, static note => note.IsSky && note.Type == 5);
            next = 0;
        }
        if (now < previous)
            next = 0;
        previous = now;
        while (next < _bars.Length && _bars[next].EndMs < now)
            next++;
        if (next >= _bars.Length || _bars[next].StartMs > now)
            return;
        float center = BarGeometry.CurrentCentreX(_bars[next], now);
        if (!float.IsFinite(center))
            return;
        _x = Math.Clamp(center, 0f, 1f);
        _held = true;
    }

    internal void Hold(nint engine)
    {
        if (Memory.LooksLikeObject(engine))
        {
            if (!_held)
            {
                _x = Math.Clamp(Memory.F32(engine + Offsets.Engine.CursorRaw), 0f, 1f);
                _held = true;
            }
            Write(engine);
        }
    }

    internal void AimAt(nint engine, nint note)
    {
        if (Memory.LooksLikeObject(engine) && Memory.LooksLikeNote(note) && !(Memory.F64(note + Offsets.Note.DeltaMs) > 0.0))
        {
            float num = BarGeometry.CurrentCentreX(note);
            if (!float.IsNaN(num))
            {
                _x = Math.Clamp(num, 0f, 1f);
                _held = true;
                Write(engine);
            }
        }
    }

    private void Write(nint engine)
    {
        Memory.WriteF32(engine + Offsets.Engine.CursorRaw, _x);
        Memory.WriteF32(engine + Offsets.Engine.CursorClamped, _x);
    }
}
