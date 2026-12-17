using System;

namespace InfAuto;

internal sealed class SkyBar
{
    internal long Pins;

    internal void Pin(nint engine)
    {
        if (Memory.LooksLikeObject(engine))
        {
            Memory.WriteF64(engine + Offsets.SafeArea.SafeDuration, 300.0);
            Memory.WriteF64(engine + Offsets.SafeArea.ForcedMiss, 0.0);
            Memory.WriteU8(engine + Offsets.SafeArea.StartOk, 1);
            Pins++;
        }
    }
}
