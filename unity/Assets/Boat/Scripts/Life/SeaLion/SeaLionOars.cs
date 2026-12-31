using UnityEngine;

// The raft's two oars while they lie ashore under a sea lion or after it (#1782): loose things with numbers of their own, below nought where no other thing is ever numbered, and as long as one is about it is not on its pins. It is back on them once it is let go of on her deck or beside her, or carried to her; and one that is left behind, afloat or far from her with nobody near, is found at her side again, so the raft can never lose an oar by this.
public static class SeaLionOars
{
    public const int PortId = -20, StarboardId = -21;
    public const float Beside = 2.4f, Carried = 1.5f, LostFrom = 45f, NobodyIn = 25f;

    public static int Id(int side) => side < 0 ? PortId : StarboardId;

    public static bool Is(int id) => id is PortId or StarboardId;

    public static bool Home(bool held, bool aboardHer, float fromHer, float fromTheLionsBed, float nearestCrew)
    {
        if (aboardHer) return true;
        if (held) return fromHer < Carried;
        if (fromHer < Beside) return fromTheLionsBed > 1.5f;
        return fromHer > LostFrom && nearestCrew > NobodyIn;
    }
}
