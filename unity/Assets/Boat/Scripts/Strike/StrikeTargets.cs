using System.Collections.Generic;

// What lies where a meteor lands, asked of the host (D41): the ground (the chemistry cells, and which cell, or the sea: the host decides, the island file's looks answering for the isle) and the boats about, each as a minimal face of her patches (where each is in the world at a tick, whether a point is on her and the height of her deck there, whether a patch lies under another, out of the burst's reach, and what it is made of, for the tearing); the height of the sea or the ground where the burst stands off any boat. The tests fake it; the game's host fills it from its boats and its land.
public enum StrikeGroundKind
{
    Sea,
    Cells,
}

public readonly struct StrikeGround
{
    public readonly StrikeGroundKind Kind;
    public readonly int CellX, CellY;

    StrikeGround(StrikeGroundKind kind, int cellX, int cellY)
    {
        Kind = kind;
        CellX = cellX;
        CellY = cellY;
    }

    public static StrikeGround Sea => new StrikeGround(StrikeGroundKind.Sea, 0, 0);

    public static StrikeGround Cells(int x, int y) => new StrikeGround(StrikeGroundKind.Cells, x, y);
}

public interface IStruckBoat
{
    int Id { get; }
    bool Holds(double x, double z, long tick);
    int PatchCount { get; }
    (double x, double y, double z) PatchAt(int patch, long tick);
    double DeckAt(double x, double z, long tick);
    bool Sheltered(int patch);
    string MaterialOf(int patch);
}

public interface IStrikeTargets
{
    StrikeGround GroundAt(double x, double z);
    double SurfaceAt(double x, double z);
    IReadOnlyList<IStruckBoat> Boats { get; }
}
