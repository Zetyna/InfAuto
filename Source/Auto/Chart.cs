using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace InfAuto;

internal sealed class Chart
{
    internal ChartNote[] Notes = Array.Empty<ChartNote>();
    private int attempts, reads;
    private double lastRead = double.NegativeInfinity;
    private bool hasSky;
    internal int Revision
    {
        get; private set;
    }
    internal bool Loaded => Notes.Length != 0;

    internal void TryLoad(nint player, double nowMs)
    {
        if (!Memory.LooksLikeObject(player))
            return;
        if (Loaded && (hasSky || reads >= 6 || nowMs - lastRead < 3000))
            return;
        if (++attempts > 600)
            return;
        if (!TryReadViaPlanes(player, out var notes) && !TryReadViaList(player, out notes))
            return;
        Notes = notes;
        hasSky = Array.Exists(notes, note => note.IsSky);
        lastRead = nowMs;
        reads++;
        Revision++;
    }

    private static bool TryReadViaPlanes(nint player, out ChartNote[] notes)
    {
        notes = null;
        var chart = Memory.Ptr(player + Offsets.NotePlayer.ChartObject);
        if (!Memory.LooksLikeObject(chart))
            return false;
        var planes = Memory.Ptr(chart + Offsets.ChartObject.PlaneArrays);
        if (!Memory.LooksLikeObject(planes))
            return false;
        var entries = Memory.Ptr(planes + 24);
        if (!Memory.LooksLikeObject(entries))
            return false;
        int count = Memory.I32(entries + 24);
        if (count is <= 0 or > 256)
            return false;
        var result = new List<ChartNote>();
        for (int i = 0; i < count; i++)
        {
            var entry = entries + 32 + i * 24;
            if (Memory.I32(entry) < 0)
                continue;
            var holder = Memory.Ptr(entry + 16);
            if (!Memory.LooksLikeObject(holder))
                continue;
            Collect(result, Memory.Ptr(holder + Offsets.PlaneHolder.NoteArray), Memory.I32(holder + Offsets.PlaneHolder.Count));
        }
        notes = result.ToArray();
        SortByTime(notes);
        return notes.Length > 0;
    }
    private static bool TryReadViaList(nint player, out ChartNote[] notes)
    {
        notes = null;
        var list = Memory.Ptr(player + Offsets.NotePlayer.NoteList);
        if (!Memory.LooksLikeObject(list))
            return false;
        var result = new List<ChartNote>();
        Collect(result, Memory.Ptr(list + 16), Memory.I32(list + 24));
        notes = result.ToArray();
        SortByTime(notes);
        return notes.Length > 0;
    }
    private static void Collect(List<ChartNote> result, nint array, int count)
    {
        if (!Memory.LooksLikeObject(array) || count is <= 0 or > 200000 || count > Memory.I32(array + 24))
            return;
        int stride = FieldResolver.ElementSize(array);
        if (stride < Offsets.Note.LaneLast + 4)
            throw new InvalidDataException("Note layout changed");
        for (int i = 0; i < count; i++)
        {
            var note = array + 32 + i * stride;
            int side = Memory.I32(note + Offsets.Note.Side);
            int start = Memory.I32(note + Offsets.Note.StartMs);
            int end = Memory.I32(note + Offsets.Note.EndMs);
            if (side is < 0 or > 4 || start is < 0 or > 21600000 || end < start)
                continue;
            result.Add(new ChartNote(start, end,
                Memory.I32(note + Offsets.Note.LaneFirst), Memory.I32(note + Offsets.Note.LaneLast),
                Memory.I32(note + Offsets.Note.Type), side,
                Memory.F32(note + Offsets.Note.StartX), Memory.F32(note + Offsets.Note.EndX),
                Memory.F32(note + Offsets.Note.StartWidth), Memory.F32(note + Offsets.Note.EndWidth),
                Memory.I32(note + Offsets.Note.Flags), Memory.I64(note + Offsets.Note.Id)));
        }
    }
    private static void SortByTime(ChartNote[] notes)
    {
        Array.Sort(notes, delegate (ChartNote a, ChartNote b)
        {
            int num = a.StartMs.CompareTo(b.StartMs);
            return (num == 0) ? a.NoteId.CompareTo(b.NoteId) : num;
        });
    }
}
