using System.Collections.Generic;
using UnityEngine;

// The ice wall along the world's northern edge (W03, unity/docs/sky-and-light.md "The ice wall"): its face's line in bays and headlands, its height, and the seracs, crevasses and towers it is broken into, fixed by the seed and the same each time round the world (D2); and the sea's cold share as it nears, from 30 km. Its face as drawn is IceStrip, the brash and the surge at its foot IceFoot, the mist before it IceMist. A limit to read and respect: no boat passes it.
public static class IceWall
{
    public const float Back = 900f, BayDeep = 420f, Ragged = 90f, Lowest = 110f, Highest = 210f, Jag = 16f;
    public const float ColdFrom = 30000f, ColdFull = 1500f, MistFrom = 12000f;
    public const float FineHalf = 8000f, MoveBy = 4000f, SeenFrom = 50000f;
    public const float BlockCell = 90f, CrevasseShare = 0.55f, CrevasseDeepest = 120f, BlockJag = 22f, BlockTilt = 14f, PeakHigh = 40f, Bulk = 10f;
    internal const float BayCell = 6000f, RagCell = 750f, HighCell = 4000f, JagCell = 160f, NotchCell = 300f, BlockWobble = 0.9f, TopCell = 9f;
    public const float TowerCell = 24f, TowerStep = 7f, TowerTop = 14f, Tallest = 340f;
    internal const int TowerSalt = 7370;
    internal const int BaySalt = 7301, RagSalt = 7302, HighSalt = 7303, JagSalt = 7304, TopSalt = 7306, BlockSalt = 7320, CrevasseSalt = 7330, PieceSalt = 7340, NotchSalt = 7350;

    public static float Line => World.North - Back;

    internal static float Smooth(int seed, float x, float cell, int salt)
    {
        int around = Mathf.RoundToInt(World.Around / cell);
        float u = (x - World.West) / cell;
        float whole = Mathf.Floor(u);
        float f = u - whole;
        int i = (int)World.Column((long)whole, around), j = (i + 1) % around;
        float a = Seeded.Unit(seed, i, salt), b = Seeded.Unit(seed, j, salt);
        return Mathf.Lerp(a, b, f * f * (3f - 2f * f)) * 2f - 1f;
    }

    public static float FaceZ(int seed, float x) => Line + BayDeep * Smooth(seed, x, BayCell, BaySalt) + Ragged * Smooth(seed, x, RagCell, RagSalt);

    public static float Height(int seed, float x)
    {
        float big = 0.5f + 0.5f * Smooth(seed, x, HighCell, HighSalt);
        return Mathf.Lerp(Lowest, Highest, big) + Jag * Smooth(seed, x, JagCell, JagSalt);
    }

    public static float Off(int seed, Vector2 at) => FaceZ(seed, at.x) - at.y;

    public static float Cold(float z) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(Line - ColdFrom, Line - ColdFull, z));

    public static bool Near(Vector2 at) => Line - at.y < SeenFrom;

    public static bool OverHorizon(Vector2 at, float eye) => Near(at) && Rises(at, eye, 0f, Tallest);

    public static bool Mirrored(Vector2 at, float eye) => eye > MirroredFrom && OverHorizon(at, eye);

    public const float MirroredFrom = 0.01f;

    public static bool MistOverHorizon(Vector2 at, float eye) => Near(at) && Rises(at, eye, IceMist.Foremost, IceMist.Highest);

    static bool Rises(Vector2 at, float eye, float before, float top) => Line - BayDeep - Ragged - before - at.y < Reach.OverHorizon(Mathf.Max(eye, 0f), top);

    internal static float Unit(int seed, int i, int salt) => Seeded.Unit(seed, i, salt);

    static float Edge(int seed, long j, int around) => j + BlockWobble * (Unit(seed, (int)World.Column(j, around), BlockSalt) - 0.5f);

    public struct Piece
    {
        public int block;
        public float along, recess, crevasse, floor;
    }

    public static int TowerAt(int seed, float x)
    {
        int around = World.CellsAround(TowerCell);
        float u = (x - World.West) / World.Fit(TowerCell) + 0.45f * Smooth(seed, x, 70f, TowerSalt);
        return (int)World.Column((long)Mathf.Floor(u), around);
    }

    public static Piece PieceAt(int seed, float x)
    {
        int around = World.CellsAround(BlockCell);
        float cell = World.Around / around;
        float u = (x - World.West) / cell;
        long k = (long)Mathf.Floor(u);
        long j = u < Edge(seed, k, around) ? k - 1 : u >= Edge(seed, k + 1, around) ? k + 1 : k;
        float from = Edge(seed, j, around), to = Edge(seed, j + 1, around);
        bool left = u - from < to - u;
        long edge = left ? j : j + 1;
        float apart = (left ? u - from : to - u) * cell;
        int e = (int)World.Column(edge, around);
        float recess = 0f, floor = 1f;
        if (Unit(seed, e, CrevasseSalt) < CrevasseShare)
        {
            float wide = 5f + 20f * Unit(seed, e, CrevasseSalt + 1), deep = 20f + (CrevasseDeepest - 20f) * Unit(seed, e, CrevasseSalt + 2);
            recess = deep * Mathf.Clamp01(1f - apart / (0.5f * wide));
            float reach = Unit(seed, e, CrevasseSalt + 3);
            floor = reach < 0.3f ? 0f : 0.1f + 0.75f * (reach - 0.3f) / 0.7f;
        }
        return new Piece { block = (int)World.Column(j, around), along = (u - from) / (to - from), recess = recess, crevasse = recess / CrevasseDeepest, floor = floor };
    }

    public static float Open(Piece piece, float share) => piece.recess * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(piece.floor - 0.08f, piece.floor + 0.06f, share));

    public static float TopAt(int seed, float x, Piece piece)
    {
        int b = piece.block;
        float t = piece.along, baseHigh = Height(seed, x), middle = 2f * t - 1f;
        float jag = BlockJag * (2f * Unit(seed, b, PieceSalt) - 1f) + BlockTilt * (2f * Unit(seed, b, PieceSalt + 1) - 1f) * middle - 10f * middle * middle;
        if (Unit(seed, b, PieceSalt + 2) < 0.35f) jag += PeakHigh * Unit(seed, b, PieceSalt + 3) * (1f - Mathf.Abs(middle));
        jag += 6f * Smooth(seed, x, TopCell, TopSalt) + 2.5f * Smooth(seed, x, TopCell * 0.4f, TopSalt + 1);
        return baseHigh + jag - piece.crevasse * 0.45f * baseHigh;
    }

    public static float See(int seed, Vector2 at, double world) => IceMist.See(seed, at, world);

    public const int Rows = IceStrip.Rows;

    public const int SnowRow = IceStrip.SnowRow;

    public static float ColumnAt(int seed, float x, float[] outward, float[] up, float[] set) => IceStrip.ColumnAt(seed, x, outward, up, set);

    public static int FaceRowsTop => IceStrip.FaceRowsTop;
}
