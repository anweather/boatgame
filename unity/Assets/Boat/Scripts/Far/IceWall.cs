using System.Collections.Generic;
using UnityEngine;

// The ice wall along the world's northern edge (W03, unity/docs/sky-and-light.md "The ice wall"): its face's line in bays and headlands and its height, fixed by the seed and the same each time round the world (D2); the signs as it nears, the sea's cold share from 30 km and a mist from 12 km that thickens toward its foot, to 450 m when it lies thick and 9 km when thin, coming and going over quarter hours along it; and as mesh data round a place for the drawing, the same on every machine, its face broken into seracs between crevasses with a sea-cut notch at the waterline, the brash ice at its foot and the mist's curtains standing before it. A limit to read and respect: no boat passes it.
public static class IceWall
{
    public const float Back = 900f, BayDeep = 420f, Ragged = 90f, Lowest = 110f, Highest = 210f, Jag = 16f;
    public const float ColdFrom = 30000f, ColdFull = 1500f, MistFrom = 12000f, MistSee = 450f, MistThinnest = 9000f, ClearSee = 60000f, MistTime = 900f, MistCell = 8000f;
    public const float Step = 20f, FineStep = 5f, FineHalf = 8000f, Span = 32000f, MoveBy = 4000f, SeenFrom = 50000f;
    public const float BlockCell = 90f, CrevasseShare = 0.55f, CrevasseDeepest = 120f, BlockJag = 22f, BlockTilt = 14f, PeakHigh = 40f, Bulk = 10f;
    public const float BrashEach = 4f, BrashShare = 0.7f, BrashOut = 300f, MistEach = 100f;
    const float BayCell = 6000f, RagCell = 750f, HighCell = 4000f, JagCell = 160f, NotchCell = 300f, BlockWobble = 0.9f, TopCell = 9f;
    const int BaySalt = 7301, RagSalt = 7302, HighSalt = 7303, JagSalt = 7304, MistSalt = 7305, TopSalt = 7306, BlockSalt = 7320, CrevasseSalt = 7330, PieceSalt = 7340, NotchSalt = 7350, BrashSalt = 7360;
    static readonly float[] FaceShares = { 0.12f, 0.22f, 0.32f, 0.42f, 0.52f, 0.62f, 0.72f, 0.82f, 0.92f };
    static readonly float[] MistLayers = { 40f, 320f, 1000f, 2200f, 4000f };
    static readonly float[] MistHeights = { -4f, 40f, 110f, 260f };

    public static float Line => World.North - Back;

    static float Smooth(int seed, float x, float cell, int salt)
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

    public static float Thick(int seed, float x, double world)
    {
        double t = world / MistTime;
        double whole = System.Math.Floor(t);
        float f = (float)(t - whole);
        int g = (int)(((long)whole % 100000 + 100000) % 100000);
        float a = 0.5f + 0.5f * Smooth(seed, x, MistCell, MistSalt + 2 * g), b = 0.5f + 0.5f * Smooth(seed, x, MistCell, MistSalt + 2 * g + 2);
        return Mathf.SmoothStep(0f, 1f, Mathf.Lerp(a, b, f * f * (3f - 2f * f)));
    }

    public static float See(int seed, Vector2 at, double world)
    {
        float off = Line - at.y;
        if (off >= MistFrom) return float.PositiveInfinity;
        float atLine = Mathf.Exp(Mathf.Lerp(Mathf.Log(MistThinnest), Mathf.Log(MistSee), Thick(seed, at.x, world)));
        return atLine * Mathf.Pow(ClearSee / atLine, Mathf.Max(0f, off) / MistFrom);
    }

    public static bool Near(Vector2 at) => Line - at.y < SeenFrom;

    public static float StripMiddle(float x, float held) => Mathf.Abs(World.Toward(held, x)) < MoveBy ? held : Mathf.Round(x / Step) * Step;

    public const int Rows = 19;

    static int CoarseColumns => Mathf.RoundToInt((Span - FineHalf) / Step);

    static int FineColumns => Mathf.RoundToInt(2f * FineHalf / FineStep);

    public static int Columns => 2 * CoarseColumns + FineColumns + 1;

    public static float ColumnX(float middle, int c)
    {
        int coarse = CoarseColumns, fine = FineColumns;
        if (c < coarse) return middle - Span + c * Step;
        if (c < coarse + fine) return middle - FineHalf + (c - coarse) * FineStep;
        return middle + FineHalf + (c - coarse - fine) * Step;
    }

    static float Unit(int seed, int i, int salt) => Seeded.Unit(seed, i, salt);

    static float Edge(int seed, long j, int around) => j + BlockWobble * (Unit(seed, (int)World.Column(j, around), BlockSalt) - 0.5f);

    public struct Piece
    {
        public int block;
        public float along, recess, crevasse, floor;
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

    public static void Strip(int seed, float middle, List<Vector3> points, List<Vector2> uv, List<Vector2> look, List<int> triangles)
    {
        points.Clear();
        uv.Clear();
        look.Clear();
        triangles.Clear();
        int columns = Columns, faceRows = FaceShares.Length;
        var outward = new float[Rows];
        var up = new float[Rows];
        var set = new float[Rows];
        for (int c = 0; c < columns; c++)
        {
            float x = ColumnX(middle, c);
            float face = FaceZ(seed, x), baseHigh = Height(seed, x);
            var piece = PieceAt(seed, x);
            int b = piece.block;
            float high = TopAt(seed, x, piece);
            float bulk = Bulk * (0.75f * Smooth(seed, x, 320f, PieceSalt + 8) + 0.3f * (2f * Unit(seed, b, PieceSalt + 4) - 1f)), lean = -5f + 17f * Unit(seed, b, PieceSalt + 5), cornice = 1f + 2.5f * Unit(seed, b, PieceSalt + 6);
            float notch = 6f + 8f * (0.5f + 0.5f * Smooth(seed, x, NotchCell, NotchSalt));
            float rough = 1.5f * Smooth(seed, x, 7f, NotchSalt + 1);
            float low = Open(piece, 0f);
            outward[0] = 14f; up[0] = -14f; set[0] = 0f;
            outward[1] = -low; up[1] = -0.5f; set[1] = low;
            outward[2] = -notch - low; up[2] = 0.6f; set[2] = low + notch;
            outward[3] = -0.8f * notch - low; up[3] = 7f; set[3] = low + notch;
            outward[4] = 0.3f * bulk - 0.5f - low + rough; up[4] = 11f; set[4] = low;
            for (int f = 0; f < faceRows; f++)
            {
                float share = FaceShares[f], open = Open(piece, share);
                outward[5 + f] = bulk + 4.5f * (2f * Unit(seed, b, PieceSalt + 10 + f) - 1f) + lean * share * share - open + rough;
                up[5 + f] = 11f + (high - 11f) * share;
                set[5 + f] = open;
            }
            int top = 5 + faceRows;
            float r = piece.recess;
            outward[top] = bulk + lean + cornice - r; up[top] = high; set[top] = r;
            outward[top + 1] = bulk - 7f - r; up[top + 1] = high + 1.2f; set[top + 1] = r;
            outward[top + 2] = -45f - r; up[top + 2] = Mathf.Lerp(high, baseHigh * 1.02f, 0.5f); set[top + 2] = 0f;
            outward[top + 3] = -140f; up[top + 3] = baseHigh * 1.06f; set[top + 3] = 0f;
            outward[top + 4] = -900f; up[top + 4] = baseHigh * 1.18f; set[top + 4] = 0f;
            float shade = Unit(seed, b, PieceSalt + 7);
            for (int row = 0; row < Rows; row++)
            {
                points.Add(new Vector3(x, up[row], face - outward[row]));
                uv.Add(new Vector2(x, row));
                look.Add(new Vector2(set[row], shade));
            }
            if (c == 0) continue;
            int a0 = (c - 1) * Rows, b0 = c * Rows;
            for (int row = 0; row + 1 < Rows; row++)
            {
                triangles.Add(a0 + row); triangles.Add(a0 + row + 1); triangles.Add(b0 + row);
                triangles.Add(b0 + row); triangles.Add(a0 + row + 1); triangles.Add(b0 + row + 1);
            }
        }
    }

    public static void Brash(int seed, float middle, List<Vector3> points, List<Vector2> uv, List<Vector2> look, List<int> triangles)
    {
        points.Clear();
        uv.Clear();
        look.Clear();
        triangles.Clear();
        int around = World.CellsAround(BrashEach);
        float each = World.Around / around;
        long first = (long)Mathf.Floor((middle - FineHalf - World.West) / each), last = (long)Mathf.Floor((middle + FineHalf - World.West) / each);
        for (long slot = first; slot <= last; slot++)
        {
            int s = (int)World.Column(slot, around);
            if (Unit(seed, s, BrashSalt) > BrashShare) continue;
            float along = World.West + (slot + Unit(seed, s, BrashSalt + 1)) * each;
            float off = 12f + BrashOut * Mathf.Pow(Unit(seed, s, BrashSalt + 2), 2.4f);
            bool bergy = Unit(seed, s, BrashSalt + 3) < 0.015f;
            float size = bergy ? 5f + 8f * Unit(seed, s, BrashSalt + 4) : 0.5f + 3f * Mathf.Pow(Unit(seed, s, BrashSalt + 4), 3f);
            float top = size * (bergy ? 0.45f : 0.18f + 0.2f * Unit(seed, s, BrashSalt + 5));
            var middleOf = new Vector3(along, 0f, FaceZ(seed, along) - off);
            float turn = Unit(seed, s, BrashSalt + 6) * Mathf.PI * 2f;
            int start = points.Count;
            for (int k = 0; k < 5; k++)
            {
                float a = turn + k * Mathf.PI * 0.4f + 0.5f * Unit(seed, s, BrashSalt + 10 + k);
                float reach = size * (0.6f + 0.5f * Unit(seed, s, BrashSalt + 20 + k));
                var way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                points.Add(middleOf + way * reach + Vector3.down * 0.6f);
                points.Add(middleOf + way * reach * 0.7f + Vector3.up * top);
            }
            for (int k = 0; k < 10; k++)
            {
                uv.Add(new Vector2(along, -1f));
                look.Add(new Vector2(0f, Unit(seed, s, BrashSalt + 7)));
            }
            for (int k = 0; k < 5; k++)
            {
                int lo = start + 2 * k, hi = lo + 1, lo2 = start + 2 * ((k + 1) % 5), hi2 = lo2 + 1;
                triangles.Add(lo); triangles.Add(hi); triangles.Add(lo2);
                triangles.Add(lo2); triangles.Add(hi); triangles.Add(hi2);
            }
            for (int k = 1; k < 4; k++)
            {
                triangles.Add(start + 1); triangles.Add(start + 2 * (k + 1) + 1); triangles.Add(start + 2 * k + 1);
            }
        }
    }

    public static int MistColumns => Mathf.RoundToInt(2f * Span / MistEach) + 1;

    public static int MistLayerCount => MistLayers.Length;

    public static int MistRows => MistHeights.Length;

    public static void Mist(int seed, float middle, List<Vector3> points, List<Vector2> uv, List<int> triangles)
    {
        points.Clear();
        uv.Clear();
        triangles.Clear();
        int columns = MistColumns, rows = MistHeights.Length;
        for (int layer = 0; layer < MistLayers.Length; layer++)
            for (int c = 0; c < columns; c++)
            {
                float x = middle - Span + c * MistEach, face = FaceZ(seed, x);
                for (int row = 0; row < rows; row++)
                {
                    points.Add(new Vector3(x, MistHeights[row], face - MistLayers[layer]));
                    uv.Add(new Vector2(x, MistLayers[layer]));
                }
                if (c == 0) continue;
                int a0 = (layer * columns + c - 1) * rows, b0 = a0 + rows;
                for (int row = 0; row + 1 < rows; row++)
                {
                    triangles.Add(a0 + row); triangles.Add(a0 + row + 1); triangles.Add(b0 + row);
                    triangles.Add(b0 + row); triangles.Add(a0 + row + 1); triangles.Add(b0 + row + 1);
                }
            }
    }

    public static void MistThick(int seed, float middle, double world, List<Color> colors)
    {
        colors.Clear();
        int columns = MistColumns, rows = MistHeights.Length;
        for (int layer = 0; layer < MistLayers.Length; layer++)
            for (int c = 0; c < columns; c++)
            {
                float thick = Thick(seed, middle - Span + c * MistEach, world);
                for (int row = 0; row < rows; row++) colors.Add(new Color(thick, (float)layer / (MistLayers.Length - 1), 0f, 1f));
            }
    }
}
