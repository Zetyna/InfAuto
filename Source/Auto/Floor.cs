namespace InfAuto;

internal sealed class Floor
{
    const int Lanes = 6, LeadMs = 8, CatchUpMs = 120;
    readonly Chart chart;
    readonly double[] releaseAt = new double[Lanes];
    readonly HashSet<long> pressed = new();
    int revision = -1, next;
    bool inherited;
    internal bool HoldsAny => inherited || Array.Exists(releaseAt, static time => time > 0);

    internal Floor(Chart chart, Floor previous)
    {
        this.chart = chart;
        inherited = previous?.HoldsAny ?? false;
    }

    internal void LetGo(nint lanes, double seconds)
    {
        Array.Clear(releaseAt);
        Release(lanes, seconds, double.PositiveInfinity);
    }

    internal void Tick(nint lanes, double seconds, double now)
    {
        Release(lanes, seconds, now);
        var notes = chart.Notes;
        if (revision != chart.Revision)
        {
            revision = chart.Revision;
            next = 0;
            while (next < notes.Length && notes[next].StartMs + CatchUpMs <= now)
                next++;
        }
        int used = 0;
        while (next < notes.Length && notes[next].StartMs <= now + LeadMs)
        {
            ref readonly var note = ref notes[next];
            int lane = Math.Max(0, note.LaneFirst);
            if (note.Side is < 1 or > 3 || lane >= Lanes || lane > note.LaneLast ||
                now - note.StartMs > CatchUpMs || pressed.Contains(note.NoteId))
            {
                next++;
                continue;
            }
            int bit = 1 << lane;
            if ((used & bit) != 0)
                break;
            used |= bit;
            next++;
            pressed.Add(note.NoteId);
            var input = Memory.Lane(lanes, lane);
            Memory.WriteU8(input + Offsets.InputLane.PressEdge, 1);
            Memory.WriteU8(input + Offsets.InputLane.Held, 1);
            Memory.WriteF64(input + Offsets.InputLane.LastInput, seconds);
            releaseAt[lane] = Math.Max(releaseAt[lane], note.IsHold ? note.EndMs + 40 : note.StartMs + 50);
        }
    }

    void Release(nint lanes, double seconds, double now)
    {
        inherited = false;
        for (int i = 0; i < Lanes; i++)
        {
            var input = Memory.Lane(lanes, i);
            bool held = releaseAt[i] > now;
            if (!held)
                releaseAt[i] = 0;
            Memory.WriteU8(input + Offsets.InputLane.PressEdge, 0);
            Memory.WriteU8(input + Offsets.InputLane.Consumed, 0);
            Memory.WriteU8(input + Offsets.InputLane.Held, held ? (byte)1 : (byte)0);
            Memory.WriteF64(input + Offsets.InputLane.LastInput, held ? seconds : 0);
        }
    }
}
