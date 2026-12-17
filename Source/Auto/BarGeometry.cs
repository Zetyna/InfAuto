namespace InfAuto;

internal static class BarGeometry
{
    internal static float CurrentCentreX(nint note)
    {
        double duration = Memory.I32(note + Offsets.Note.EndMs) - Memory.I32(note + Offsets.Note.StartMs);
        float x = Memory.F32(note + Offsets.Note.StartX);
        if (duration <= 0)
            return x;
        return Centre(x, Memory.F32(note + Offsets.Note.EndX),
            Memory.F32(note + Offsets.Note.StartWidth), Memory.F32(note + Offsets.Note.EndWidth),
            Memory.I32(note + Offsets.Note.Flags), -Memory.F64(note + Offsets.Note.DeltaMs) / duration);
    }

    internal static float CurrentCentreX(ChartNote note, double now)
    {
        double duration = note.EndMs - note.StartMs;
        return duration <= 0 ? note.StartX : Centre(note.StartX, note.EndX, note.StartWidth, note.EndWidth, note.Flags, (now - note.StartMs) / duration);
    }

    static float Centre(float x, float end, float width, float endWidth, int flags, double progress)
    {
        double t = Math.Clamp(progress, 0, 1);
        float dx = end - x, halfChange = (endWidth - width) * 0.5f;
        double left = (dx - halfChange) * Ease(flags >> 3, t);
        double right = (dx + halfChange) * Ease(flags >> 6, t);
        return x + (float)((left + right) * 0.5);
    }

    static double Ease(int flags, double t) =>
        (flags & 1) != 0 ? Math.Sin(t * Math.PI / 2) :
        (flags & 2) != 0 ? 1 - Math.Cos(t * Math.PI / 2) : t;
}
