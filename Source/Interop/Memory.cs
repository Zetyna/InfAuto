using System;
using Il2CppInterop.Runtime;

namespace InfAuto;

internal static class Memory
{
    internal unsafe static float F32(nint p)
    {
        return *(float*)(void*)p;
    }

    internal unsafe static double F64(nint p)
    {
        return *(double*)(void*)p;
    }

    internal unsafe static int I32(nint p)
    {
        return *(int*)(void*)p;
    }

    internal unsafe static long I64(nint p)
    {
        return *(long*)(void*)p;
    }

    internal unsafe static byte U8(nint p)
    {
        return *(byte*)(void*)p;
    }

    internal unsafe static nint Ptr(nint p)
    {
        return *(nint*)(void*)p;
    }

    internal unsafe static void WriteF32(nint p, float v)
    {
        *(float*)(void*)p = v;
    }

    internal unsafe static void WriteF64(nint p, double v)
    {
        *(double*)(void*)p = v;
    }

    internal unsafe static void WriteU8(nint p, byte v)
    {
        *(byte*)(void*)p = v;
    }

    internal unsafe static bool LooksLikeObject(nint p)
    {
        if (p == 0)
        {
            return false;
        }
        long num = p;
        if (num < 65536 || num > 140737488355327L || (num & 7) != 0L)
        {
            return false;
        }
        long num2 = *(long*)(void*)p;
        if (num2 > 65536)
        {
            return num2 < 140737488355327L;
        }
        return false;
    }

    internal static bool LooksLikeNote(nint p)
    {
        long num = p;
        if (num < 65536 || num > 140737488355327L || (num & 7) != 0L)
        {
            return false;
        }
        int num2 = I32(p + Offsets.Note.Side);
        if (num2 < 0 || num2 > 4)
        {
            return false;
        }
        int num3 = I32(p + Offsets.Note.Type);
        if (num3 >= 0)
        {
            return num3 <= 8;
        }
        return false;
    }

    internal static string Text(nint s, int limit = 64)
    {
        if (!LooksLikeObject(s))
        {
            return null;
        }
        int num = IL2CPP.il2cpp_string_length(s);
        if (num <= 0 || num > limit)
        {
            return null;
        }
        return IL2CPP.Il2CppStringToManaged(s);
    }

    private static bool strideKnown;
    internal static nint InputLanes(nint engine)
    {
        if (!LooksLikeObject(engine))
        {
            return 0;
        }
        nint intPtr = Ptr(engine + Offsets.Engine.Input);
        if (!LooksLikeObject(intPtr))
        {
            return 0;
        }
        int num = I32(intPtr + 24);
        if (num < 6 || num > 64)
        {
            return 0;
        }
        if (!strideKnown)
        {
            Offsets.InputLane.Stride = FieldResolver.ElementSize(intPtr);
            if (Offsets.InputLane.Stride < Offsets.InputLane.LastInput + 8)
                throw new InvalidDataException("Lane layout changed");
            strideKnown = true;
        }
        return intPtr + 32;
    }

    internal static nint Lane(nint lanes, int lane)
    {
        return lanes + lane * Offsets.InputLane.Stride;
    }
}
