// What a save keeps of the village's own works: the new mast (used, moved, where it lies), the sail on the loom and the canoe in its yard. Whoever writes or loads the save hands it here whole; a world without the village keeps what the save had.
public static class VillageSaved
{
    public static void Into(SaveGame save)
    {
        if (VillageMast.Instance is { } mast) (save.newMastUsed, save.newMastMoved, save.newMastAt, save.newMastTurn) = (mast.Used, mast.Moved, mast.transform.position, mast.Turn);
        if (Loom.Instance is { } loom) (save.loomSince, save.loomWoven) = (loom.Since, loom.Woven);
        if (CanoeYard.Instance is { } yard) (save.canoeLogs, save.canoeLumps, save.canoeLogsAt, save.canoeLumpsAt) = (yard.LogsIn, yard.LumpsIn, Told(yard.LogsAt), Told(yard.LumpsAt));
    }

    public static void From(SaveGame save)
    {
        if (VillageMast.Instance is { } mast) mast.Load(save.newMastUsed, save.newMastMoved, save.newMastAt, save.newMastTurn);
        if (Sandcastles.Instance is { } castles) castles.Clear();
        if (Loom.Instance is { } loom) loom.Load(save.loomSince, save.loomWoven);
        if (CanoeYard.Instance is { } yard) yard.Load(save.canoeLogs, save.canoeLumps, Read(save.canoeLogsAt), Read(save.canoeLumpsAt));
    }

    static double Told(double when) => double.IsNaN(when) ? SaveGame.NoTime : when;

    static double Read(double when) => when == SaveGame.NoTime ? double.NaN : when;
}
