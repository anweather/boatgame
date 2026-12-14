using System.Collections.Generic;
using UnityEngine;

// The ice wall along the world's northern edge (W03, unity/docs/sky-and-light.md "The ice wall"): its face's line in bays and headlands and its height, fixed by the seed and the same each time round the world (D2); the signs as it nears, the sea's cold share from 30 km and a mist from 12 km that thickens toward its foot, to 450 m when it lies thick and 9 km when thin, coming and going over quarter hours along it; and as mesh data round a place for the drawing, the same on every machine, its face broken into seracs between crevasses with a sea-cut notch at the waterline, the brash ice at its foot and the mist's curtains standing before it. A limit to read and respect: no boat passes it.
public static class IceWall
{
    public const float Back = 900f, BayDeep = 420f, Ragged = 90f, Lowest = 110f, Highest = 210f, Jag = 16f;
    public const float ColdFrom = 30000f, ColdFull = 1500f, MistFrom = 12000f, MistSee = 450f, MistThinnest = 9000f, ClearSee = 60000f, MistTime = 900f, MistCell = 8000f;
    public const float Step = 20f, FineStep = 2.5f, FineHalf = 8000f, Span = 32000f, MoveBy = 4000f, SeenFrom = 50000f;
    public const float BlockCell = 90f, CrevasseShare = 0.55f, CrevasseDeepest = 120f, BlockJag = 22f, BlockTilt = 14f, PeakHigh = 40f, Bulk = 10f;
    public const float BrashEach = 4f, BrashShare = 0.7f, BrashOut = 300f, MistEach = 100f;
    const float BayCell = 6000f, RagCell = 750f, HighCell = 4000f, JagCell = 160f, NotchCell = 300f, BlockWobble = 0.9f, TopCell = 9f;
    public const float TowerCell = 24f, TowerStep = 7f, TowerTop = 14f, ShelterReach = 45f;
    const int TowerSalt = 7370;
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

    public const int Rows = 20, SnowRow = 14, BrashSides = 7, BrashLevels = 4, BrashVerts = BrashSides * BrashLevels + 1, SurgeEach = 4;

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

    public static int ColumnOf(float middle, float x)
    {
        int coarse = CoarseColumns, fine = FineColumns;
        float off = World.Toward(middle, x);
        if (off < -FineHalf) return Mathf.Clamp(Mathf.FloorToInt((off + Span) / Step), 0, coarse - 1);
        if (off < FineHalf) return coarse + Mathf.Clamp(Mathf.RoundToInt((off + FineHalf) / FineStep), 0, fine - 1);
        return Mathf.Min(Columns - 1, coarse + fine + Mathf.CeilToInt((off - FineHalf) / Step));
    }

    static float Unit(int seed, int i, int salt) => Seeded.Unit(seed, i, salt);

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

    public static void Strip(int seed, float middle, List<Vector3> points, List<Vector2> uv, List<Vector2> look, List<int> triangles, System.Func<float, float> dent = null)
    {
        points.Clear();
        uv.Clear();
        look.Clear();
        triangles.Clear();
        int columns = Columns;
        var outward = new float[Rows];
        var up = new float[Rows];
        var set = new float[Rows];
        for (int c = 0; c < columns; c++)
        {
            float x = ColumnX(middle, c);
            float face = FaceZ(seed, x);
            float shade = ColumnAt(seed, x, outward, up, set);
            float d = dent != null ? dent(x) : 0f;
            for (int row = 0; row < Rows; row++)
            {
                points.Add(new Vector3(x, up[row], Dented(face, outward[row], d, row)));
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

    public static float ColumnAt(int seed, float x, float[] outward, float[] up, float[] set)
    {
        int faceRows = FaceShares.Length;
        float baseHigh = Height(seed, x);
        var piece = PieceAt(seed, x);
        int b = piece.block;
        int tower = TowerAt(seed, x);
        float stand = TowerStep * (2f * Unit(seed, tower, TowerSalt + 1) - 1f) * (1f - piece.crevasse);
        bool tiered = Unit(seed, tower, TowerSalt + 2) < 0.4f;
        float tierAt = 0.35f + 0.35f * Unit(seed, tower, TowerSalt + 3), tierBack = 5f + 5f * Unit(seed, tower, TowerSalt + 4);
        float high = TopAt(seed, x, piece) + TowerTop * (2f * Unit(seed, tower, TowerSalt + 5) - 1f) * (1f - piece.crevasse);
        float bulk = Bulk * (0.75f * Smooth(seed, x, 320f, PieceSalt + 8) + 0.3f * (2f * Unit(seed, b, PieceSalt + 4) - 1f)), lean = -5f + 17f * Unit(seed, b, PieceSalt + 5), cornice = 1f + 2.5f * Unit(seed, b, PieceSalt + 6);
        float notch = 6f + 8f * (0.5f + 0.5f * Smooth(seed, x, NotchCell, NotchSalt));
        float rough = 1.5f * Smooth(seed, x, 7f, NotchSalt + 1);
        float low = Open(piece, 0f);
        outward[0] = 14f; up[0] = -14f; set[0] = 0f;
        outward[1] = -low; up[1] = -0.5f; set[1] = low;
        outward[2] = -notch - low; up[2] = 0.6f; set[2] = low + notch;
        outward[3] = -0.8f * notch - low; up[3] = 7f; set[3] = low + notch;
        outward[4] = 0.3f * bulk - 0.5f - low + rough + 0.5f * stand; up[4] = 11f; set[4] = low;
        for (int f = 0; f < faceRows; f++)
        {
            float share = FaceShares[f], open = Open(piece, share);
            outward[5 + f] = bulk + 4.5f * (2f * Unit(seed, b, PieceSalt + 10 + f) - 1f) + lean * share * share - open + rough + stand - (tiered && share > tierAt ? tierBack : 0f);
            up[5 + f] = 11f + (high - 11f) * share;
            set[5 + f] = open;
        }
        int top = 5 + faceRows;
        float r = piece.recess, shift = stand - (tiered ? tierBack : 0f), overhang = cornice * 1.8f;
        outward[top] = bulk + lean * 0.85f - 1.5f - r + shift; up[top] = high - 3f - 2f * Unit(seed, b, PieceSalt + 9); set[top] = r;
        outward[top + 1] = bulk + lean + overhang - r + shift; up[top + 1] = high - 0.6f; set[top + 1] = r;
        outward[top + 2] = bulk + lean + overhang * 0.4f - r + shift; up[top + 2] = high + 1.6f; set[top + 2] = r;
        outward[top + 3] = -45f - r; up[top + 3] = Mathf.Lerp(high, baseHigh * 1.02f, 0.5f); set[top + 3] = 0f;
        outward[top + 4] = -140f; up[top + 4] = baseHigh * 1.06f; set[top + 4] = 0f;
        outward[top + 5] = -900f; up[top + 5] = baseHigh * 1.18f; set[top + 5] = 0f;
        return Unit(seed, b, PieceSalt + 7);
    }

    public static int FaceRowsTop => 5 + FaceShares.Length + 2;

    static readonly float[] BackGaps = { 12f, 50f, 200f };

    public static float Dented(float face, float outward, float dent, int row)
    {
        float z = face - outward;
        if (dent <= 0f) return z;
        int back = row - FaceRowsTop - 1;
        if (back < 0) return z + dent;
        return Mathf.Max(z, face + dent + BackGaps[Mathf.Min(back, BackGaps.Length - 1)]);
    }

    public static void Placed(int seed, float x, float dent, float[] outward, float[] up, float[] set, Vector3[] into, int at)
    {
        float face = FaceZ(seed, x);
        ColumnAt(seed, x, outward, up, set);
        for (int row = 0; row < Rows; row++) into[at + row] = new Vector3(x, up[row], Dented(face, outward[row], dent, row));
    }

    public static void Normals(Vector3[] points, int columns, int from, int to, Vector3[] normals)
    {
        from = Mathf.Max(0, from);
        to = Mathf.Min(columns - 1, to);
        for (int c = from; c <= to; c++)
            for (int row = 0; row < Rows; row++) normals[c * Rows + row] = Vector3.zero;
        for (int c = Mathf.Max(1, from); c <= Mathf.Min(columns - 1, to + 1); c++)
        {
            int a0 = (c - 1) * Rows, b0 = c * Rows;
            for (int row = 0; row + 1 < Rows; row++)
            {
                Face(points, normals, a0 + row, a0 + row + 1, b0 + row, from * Rows, (to + 1) * Rows);
                Face(points, normals, b0 + row, a0 + row + 1, b0 + row + 1, from * Rows, (to + 1) * Rows);
            }
        }
        for (int c = from; c <= to; c++)
            for (int row = 0; row < Rows; row++) normals[c * Rows + row] = normals[c * Rows + row].normalized;
    }

    static void Face(Vector3[] points, Vector3[] normals, int i, int j, int k, int lo, int hi)
    {
        var n = Vector3.Cross(points[j] - points[i], points[k] - points[i]).normalized;
        if (i >= lo && i < hi) normals[i] += n;
        if (j >= lo && j < hi) normals[j] += n;
        if (k >= lo && k < hi) normals[k] += n;
    }

    public static void Shelter(List<Vector3> points, List<Vector3> shelter)
    {
        shelter.Clear();
        int columns = points.Count / Rows;
        for (int c = 0; c < columns; c++)
            for (int row = 0; row < Rows; row++) shelter.Add(ShelterAt(points, columns, c, row));
    }

    public static Vector3 ShelterAt(IReadOnlyList<Vector3> points, int columns, int c, int row)
    {
        int top = FaceRowsTop;
        if (row < 1 || row > top) return Vector3.zero;
        var p = points[c * Rows + row];
        float left = 0f, right = 0f, above = 0f;
        for (int k = c - 1; k >= 0; k--)
        {
            var q = points[k * Rows + row];
            float apart = p.x - q.x;
            if (apart > ShelterReach) break;
            left = Mathf.Max(left, (p.z - q.z) / Mathf.Max(apart, 0.5f));
        }
        for (int k = c + 1; k < columns; k++)
        {
            var q = points[k * Rows + row];
            float apart = q.x - p.x;
            if (apart > ShelterReach) break;
            right = Mathf.Max(right, (p.z - q.z) / Mathf.Max(apart, 0.5f));
        }
        for (int r = row + 1; r <= top; r++)
        {
            var q = points[c * Rows + r];
            float rise = q.y - p.y;
            if (rise > 0.5f) above = Mathf.Max(above, (p.z - q.z) / rise);
        }
        return new Vector3(Mathf.Min(left, 4f), Mathf.Min(right, 4f), Mathf.Min(above, 4f));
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
        var levelUp = new float[BrashLevels];
        var levelOut = new float[BrashLevels];
        for (long slot = first; slot <= last; slot++)
        {
            int s = (int)World.Column(slot, around);
            if (Unit(seed, s, BrashSalt) > BrashShare) continue;
            float along = World.West + (slot + Unit(seed, s, BrashSalt + 1)) * each;
            float off = 12f + BrashOut * Mathf.Pow(Unit(seed, s, BrashSalt + 2), 2.4f);
            bool bergy = Unit(seed, s, BrashSalt + 3) < 0.035f;
            float size = bergy ? 6f + 12f * Unit(seed, s, BrashSalt + 4) : 0.5f + 3f * Mathf.Pow(Unit(seed, s, BrashSalt + 4), 3f);
            float top = size * (bergy ? 0.35f + 0.35f * Unit(seed, s, BrashSalt + 5) : 0.12f + 0.25f * Unit(seed, s, BrashSalt + 5));
            float sunk = size * (0.25f + 0.3f * Unit(seed, s, BrashSalt + 8));
            float face = FaceZ(seed, along);
            var middleOf = new Vector3(along, 0f, face - off);
            float turn = Unit(seed, s, BrashSalt + 6) * Mathf.PI * 2f, tipX = (Unit(seed, s, BrashSalt + 9) - 0.5f) * 0.5f, tipZ = (Unit(seed, s, BrashSalt + 11) - 0.5f) * 0.5f;
            levelUp[0] = -sunk; levelOut[0] = 0.55f;
            levelUp[1] = -0.1f * top; levelOut[1] = 1f;
            levelUp[2] = 0.55f * top; levelOut[2] = 0.85f;
            levelUp[3] = 0.9f * top; levelOut[3] = 0.5f;
            int start = points.Count;
            float shade = Unit(seed, s, BrashSalt + 7);
            for (int lv = 0; lv < BrashLevels; lv++)
                for (int k = 0; k < BrashSides; k++)
                {
                    float a = turn + k * Mathf.PI * 2f / BrashSides + 0.45f * Unit(seed, s, BrashSalt + 10 + k);
                    float reach = size * levelOut[lv] * (0.55f + 0.55f * Unit(seed, s, BrashSalt + 20 + k + 7 * lv));
                    var way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                    var at = middleOf + way * reach + Vector3.up * (levelUp[lv] + (lv > 1 ? 0.25f * top * (Unit(seed, s, BrashSalt + 50 + k + 7 * lv) - 0.5f) : 0f));
                    at.y += (at.x - middleOf.x) * tipX + (at.z - middleOf.z) * tipZ;
                    at.z = Mathf.Min(at.z, face - 2f);
                    points.Add(at);
                }
            points.Add(middleOf + Vector3.up * top);
            for (int k = 0; k < BrashVerts; k++)
            {
                uv.Add(new Vector2(along, -1f - shade));
                look.Add(new Vector2(middleOf.z, size));
            }
            for (int lv = 0; lv + 1 < BrashLevels; lv++)
                for (int k = 0; k < BrashSides; k++)
                {
                    int a0 = start + lv * BrashSides + k, a1 = start + lv * BrashSides + (k + 1) % BrashSides, b0 = a0 + BrashSides, b1 = a1 + BrashSides;
                    triangles.Add(a0); triangles.Add(b0); triangles.Add(a1);
                    triangles.Add(a1); triangles.Add(b0); triangles.Add(b1);
                }
            int cap = start + BrashVerts - 1, ring = start + (BrashLevels - 1) * BrashSides;
            for (int k = 0; k < BrashSides; k++)
            {
                triangles.Add(ring + k); triangles.Add(cap); triangles.Add(ring + (k + 1) % BrashSides);
            }
        }
    }

    public static void Surge(int seed, float middle, List<Vector3> points, List<Vector2> uv, List<int> triangles)
    {
        points.Clear();
        uv.Clear();
        triangles.Clear();
        int columns = Mathf.RoundToInt(2f * FineHalf / SurgeEach) + 1;
        float from = Mathf.Round((middle - FineHalf) / SurgeEach) * SurgeEach;
        for (int c = 0; c < columns; c++)
        {
            float x = from + c * SurgeEach;
            float low = Open(PieceAt(seed, x), 0f);
            float foot = FaceZ(seed, x) + low;
            points.Add(new Vector3(x, 0.15f, foot - 22f)); uv.Add(new Vector2(x, 0f));
            points.Add(new Vector3(x, 0.15f, foot - 0.3f)); uv.Add(new Vector2(x, 1f));
            points.Add(new Vector3(x, -0.5f, foot - 1.2f)); uv.Add(new Vector2(x, 2f));
            points.Add(new Vector3(x, 11f, foot - 4f)); uv.Add(new Vector2(x, 3f));
            if (c == 0) continue;
            int a = (c - 1) * 4, b = c * 4;
            triangles.Add(a); triangles.Add(a + 1); triangles.Add(b);
            triangles.Add(b); triangles.Add(a + 1); triangles.Add(b + 1);
            triangles.Add(a + 2); triangles.Add(a + 3); triangles.Add(b + 2);
            triangles.Add(b + 2); triangles.Add(a + 3); triangles.Add(b + 3);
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
