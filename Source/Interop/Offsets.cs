namespace InfAuto;

internal static class Offsets
{
    internal static class Engine
    {
        internal static int CursorRaw = 16;
        internal static int CursorClamped = 152;
        internal static int ChartTime = 208;
        internal static int Input = 88;
    }

    internal static class SafeArea
    {
        internal static int SafeDuration = 24;
        internal static int ForcedMiss = 32;
        internal static int StartOk = 82;
    }

    internal static class InputLane
    {
        internal static int Stride = 24;
        internal static int PressEdge = 0;
        internal static int Held = 1;
        internal static int Consumed = 2;
        internal static int LastInput = 16;
    }

    internal static class Note
    {

        internal static int Id = 0;
        internal static int Side = 16;
        internal static int Type = 20;
        internal static int StartMs = 24;
        internal static int EndMs = 28;
        internal static int StartX = 40;
        internal static int EndX = 52;
        internal static int StartWidth = 64;
        internal static int EndWidth = 76;
        internal static int DeltaMs = 80;
        internal static int Flags = 116;
        internal static int LaneFirst = 120;
        internal static int LaneLast = 124;
    }

    internal static class Track
    {
        internal static int SkyCursor = 368;
        internal static int SkyCursorRenderer = 376;
        internal static int SkyGhostCursor = 416;
        internal static int CursorExtras = 424;
        internal static int Engine = 2096;
    }

    internal static class NotePlayer
    {
        internal static int NoteList = 48;
        internal static int ChartObject = 64;
    }

    internal static class ChartObject
    {
        internal static int PlaneArrays = 16;
    }

    internal static class PlaneHolder
    {
        internal static int NoteArray = 16;
        internal static int Count = 40;
    }

    internal static void Resolve()
    {
        Engine.CursorRaw = FieldResolver.Field("_lD", "_ReA");
        Engine.CursorClamped = FieldResolver.Field("_lD", "_WeA");
        Engine.ChartTime = FieldResolver.Field("_lD", "_AEA");
        Engine.Input = FieldResolver.Field("_lD", "_SeA");
        SafeArea.SafeDuration = FieldResolver.Embedded("_lD", "_seA", "_qD", "_SEA");
        SafeArea.ForcedMiss = FieldResolver.Embedded("_lD", "_seA", "_qD", "_tEA");

        SafeArea.StartOk = FieldResolver.Embedded("_lD", "_seA", "_qD", "_xEA");
        Note.Id = FieldResolver.Field("_cA", "_mD");

        Note.Side = FieldResolver.Field("_cA", "_nD");
        Note.Type = FieldResolver.Field("_cA", "_ND");
        Note.StartMs = FieldResolver.Field("_cA", "_oD");
        Note.EndMs = FieldResolver.Field("_cA", "_OD");
        Note.StartX = FieldResolver.Embedded("_cA", "_pD", "_Y", "_yd");
        Note.EndX = FieldResolver.Embedded("_cA", "_PD", "_Y", "_yd");
        Note.StartWidth = FieldResolver.Embedded("_cA", "_qD", "_Y", "_yd");
        Note.EndWidth = FieldResolver.Embedded("_cA", "_QD", "_Y", "_yd");
        Note.DeltaMs = FieldResolver.Field("_cA", "_rD");

        Note.Flags = FieldResolver.Field("_cA", "_TD");
        Note.LaneFirst = FieldResolver.Field("_cA", "_uD");
        Note.LaneLast = FieldResolver.Field("_cA", "_UD");

        Track.SkyCursor = FieldResolver.Field("Track", "skyCursor");
        Track.SkyCursorRenderer = FieldResolver.Field("Track", "skyCursorMeshRenderer");
        Track.SkyGhostCursor = FieldResolver.Field("Track", "skyGhostCursor");
        Track.CursorExtras = FieldResolver.Field("Track", "cursorExtrasContainer");
        Track.Engine = FieldResolver.Field("Track", "_dnA");
        NotePlayer.ChartObject = FieldResolver.Field("LogicalNotePlayer", "_He");
        ChartObject.PlaneArrays = FieldResolver.Field("_R", "_qC");

        PlaneHolder.NoteArray = FieldResolver.Field("_eA", "_Ke");
        PlaneHolder.Count = FieldResolver.Field("_eA", "_Le");
        InputLane.PressEdge = FieldResolver.Field("_OD", "_pEA");
        InputLane.Held = FieldResolver.Field("_OD", "_PEA");
        InputLane.Consumed = FieldResolver.Field("_OD", "_qEA");

        InputLane.LastInput = FieldResolver.Field("_OD", "_rEA");
        NotePlayer.NoteList = FieldResolver.TupleItem("LogicalNotePlayer", "_he", "Item2");
    }
}
