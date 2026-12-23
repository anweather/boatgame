using System.Collections.Generic;
using UnityEngine;

// A cottage's gabled thatch as the starting village's huts have theirs (the user, 2026-12-09: "look at the thatch we already have on the starting village's huts"; ThatchShape), or its turf: each slope laid in courses from the eave up, never even bands: each course a little deeper or shallower than the next, its lower edge ragged and wandering along the ridge in long slow waves, sagging between the rafters, a thin lip of varying depth where it laps the course below, its cut ends a shade lighter than the course and lit as its face, so from below it reads as straw's edge and never as a dark crack (lips-r1); the eave's butt face ButtLighter and each bundle's cut ends a little lighter or darker than the next (ButtBundles), so the eave's thick edge reads as cut straw, not one dark band, fading to nothing in places, with strands of different lengths hanging past it where it is thick; some courses running out short of a verge, their edge lifting into the course above so no band runs whole from gable to gable; the eave a thick cut butt bulging in and out along its length (a rounded roll over a face of straw ends the thatch's depth, its underside back to the wall), short hairs under it; a ragged verge down each gable; turf laid the same way in sods, lumpy, grass blades standing out of it and a long fringe over the eave. Shades from a small palette picture (StrawColumns by StrawRows: fresh and old straw, turf, each lit and in its lips' shadow), the courses a little lighter or darker each and streaked along their length. Laid in a recipe's frame (x along the ridge, z back, y up) by CottageRoof, carried with the recipe into a KitMesh (KitMesh.thatch) and drawn by the test ground in its tufts' material; the solid body under it stays the recipe's own (the kit's look). Laid bare (not fringed), its strands, hairs and blades are left off, for the thatch seen from past about 40 m (lod-r1). A turf laid as a lawn (Lawn, the fjord town's many roofs) is the same surface on a coarser grid, its blades only along the eave, the ridge and the verges.
public sealed class GabledThatch
{
    public const int StrawColumns = 8, StrawRows = 6, OldRow = 2, TurfRow = 4, LipLighter = 1;
    public const float Body = 0.3f, Proud = 0.015f, Lip = 0.035f, Overlap = 0.12f, Ragged = 0.07f, Column = 0.06f;
    public const float CourseDeep = 0.62f, CourseJitter = 0.75f, TurfJitter = 0.4f, Wave = 0.07f, WaveFrom = 1.3f, WaveTo = 3.4f, Sag = 0.035f, SagSpanFrom = 0.95f, SagSpanTo = 1.4f, Taper = 0.03f, Tilt = 0.06f;
    public const float Butt = 0.37f, EaveRagged = 0.02f, SoffitUnder = 0.03f, RunOut = 0.16f, RunOutShare = 0.55f, RunOutFrom = 0.7f, RunOutTo = 2.4f, LipBare = 0.006f, StrandLipLeast = 0.012f, StreakShare = 0.1f, ButtBulge = 0.05f, ButtBundles = 1.6f;
    public const int ButtLighter = 2;
    public const int ToneFrom = 3, Tones = 2;
    public const float StrandEvery = 0.022f, EaveStrandEvery = 0.03f, StrandFrom = 0.04f, StrandTo = 0.15f, EaveStrandTo = 0.1f, StrandWide = 0.006f, VergeRagged = 0.05f;
    public const float SodDeep = 0.42f, SodLump = 0.035f, BladesAMetre = 80f, BladeFrom = 0.05f, BladeTo = 0.17f, BladeWide = 0.012f, FringeEvery = 0.018f, FringeTo = 0.24f, TurfLog = 0.085f, SodHang = 0.13f, SodHangLong = 0.28f, SodTuft = 0.6f;
    public const float LawnColumn = 0.2f, LawnFringe = 0.05f, LawnBlade = 0.022f, LawnBlades = 16f;

    public readonly List<Vector3> vertices = new(), normals = new();
    public readonly List<Vector2> uvs = new();
    public readonly List<int> triangles = new();

    public int Count => vertices.Count;

    public static Vector2 Straw(int column, int row) => new((Mathf.Clamp(column, 0, StrawColumns - 1) + 0.5f) / StrawColumns, (row + 0.5f) / StrawRows);

    static float U(int i, int j, int salt) => 0.5f + 0.5f * KitNoise.Hash(i, j, salt);

    public readonly struct Laid
    {
        public readonly float wide, deep, eaves, rise, eave, verge, vergeHigh;
        public readonly int seed;
        public readonly bool old, turf, stood, lawn;
        public readonly Vector3 stands;
        public readonly Quaternion turned;

        public Laid(float wide, float deep, float eaves, float rise, float eave, float verge, int seed, bool old, bool turf = false, float vergeHigh = float.NaN) : this(wide, deep, eaves, rise, eave, verge, seed, old, turf, vergeHigh, false, Vector3.zero, Quaternion.identity) { }

        Laid(float wide, float deep, float eaves, float rise, float eave, float verge, int seed, bool old, bool turf, float vergeHigh, bool stood, Vector3 stands, Quaternion turned, bool lawn = false)
        {
            this.wide = wide;
            this.deep = deep;
            this.eaves = eaves;
            this.rise = rise;
            this.eave = eave;
            this.verge = verge;
            this.vergeHigh = float.IsNaN(vergeHigh) ? verge : vergeHigh;
            this.seed = seed;
            this.old = old;
            this.turf = turf;
            this.stood = stood;
            this.stands = stands;
            this.turned = turned;
            this.lawn = lawn;
        }

        public Laid Stood(Vector3 at, Quaternion by) => new(wide, deep, eaves, rise, eave, verge, seed, old, turf, vergeHigh, true, at, by, lawn);

        public Laid Lawn() => new(wide, deep, eaves, rise, eave, verge, seed, old, turf, vergeHigh, stood, stands, turned, turf);

        public float Pitch => Mathf.Atan2(rise, deep * 0.5f);
        public float Slope => (deep * 0.5f + eave) / Mathf.Cos(Pitch);
        public int Courses => turf ? Mathf.Max(4, Mathf.RoundToInt(Slope / SodDeep)) : Mathf.Clamp(Mathf.RoundToInt(Slope / CourseDeep), 5, 8);
        public int Row => turf ? TurfRow : old ? OldRow : 0;
        public int Salt(int side) => seed * 7 + side * 131;
    }

    public static float Edge(Laid l, int side, int c)
    {
        int courses = l.Courses;
        if (c <= 0) return l.Slope;
        if (c >= courses) return 0f;
        float Weight(int k) => 1f + (l.turf ? TurfJitter : CourseJitter) * KitNoise.Hash(k, l.Salt(side), 1531);
        float done = 0f, all = 0f;
        for (int k = 0; k < courses; k++)
        {
            if (k < c) done += Weight(k);
            all += Weight(k);
        }
        return l.Slope * (1f - done / all);
    }

    public static float SagAt(Laid l, int side, float x)
    {
        if (l.turf) return 0f;
        float span = Mathf.Lerp(SagSpanFrom, SagSpanTo, U(l.seed, side, 1533));
        float t = Mathf.Repeat(x / span + U(l.seed, side, 1535), 1f);
        float s = Mathf.Sin(t * Mathf.PI);
        return Sag * s * s;
    }

    public static float Low(Laid l, int side, int c, float x)
    {
        int salt = l.Salt(side) + c * 17;
        float edge = Edge(l, side, c);
        if (c == 0) return edge + EaveRagged * KitNoise.Noise(x * 9f, 0.5f, salt + 1541) + 0.4f * SagAt(l, side, x);
        float rag = (l.turf ? 0.35f : 1f) * Ragged * (0.55f * KitNoise.Hash(Mathf.RoundToInt(x * 53f), salt, 1503) + 0.45f * KitNoise.Noise(x * 4.1f, c * 2.3f, salt + 1543));
        float length = Mathf.Lerp(WaveFrom, WaveTo, U(c, salt, 1545));
        float wave = (l.turf ? 0.4f : 1f) * Wave * (0.45f + 0.55f * U(c, salt, 1547)) * Mathf.Sin(x * 2f * Mathf.PI / length + 6.28f * U(c, salt, 1549));
        return edge + rag + wave + 0.8f * SagAt(l, side, x) - RunOut * RunsOut(l, side, c, x);
    }

    public static float RunsOut(Laid l, int side, int c, float x)
    {
        if (l.turf || c <= 0 || c >= l.Courses - 1) return 0f;
        int salt = l.Salt(side) + c * 17;
        if (U(c, salt, 1611) > RunOutShare) return 0f;
        float length = Mathf.Lerp(RunOutFrom, RunOutTo, U(c, salt, 1615));
        float from = U(c, salt, 1613) < 0.5f ? l.wide + l.vergeHigh - x : x + l.verge;
        float t = Mathf.Clamp01(1f - from / length);
        return t * t * (3f - 2f * t);
    }

    public static float LipAt(Laid l, int side, int c, float x)
    {
        int cs = l.Salt(side) + c * 17;
        float shown = Mathf.Clamp01(0.2f + 1.1f * KitNoise.Noise(x * 2.1f, c * 1.9f, cs + 1555));
        return Lip * shown * (1f - RunsOut(l, side, c, x));
    }

    public static float Top(Laid l, int side, int c) => Mathf.Max(0f, Edge(l, side, c + 1) - Overlap - Wave - Ragged - RunOut);

    public static float ProudAt(Laid l, int c) => Body + 0.01f + Sag + Taper + (l.turf ? SodLump : 0f) + Proud * c;

    bool bare;

    public static GabledThatch Of(Laid l, bool fringed = true)
    {
        var g = new GabledThatch { bare = !fringed };
        float half = l.deep * 0.5f, a = l.Pitch;
        float slope = l.Slope;
        int row = l.Row, courses = l.Courses;
        for (int side = 0; side < 2; side++)
        {
            float sign = side == 0 ? -1f : 1f;
            var down = new Vector3(0f, -Mathf.Sin(a), sign * Mathf.Cos(a));
            var outward = new Vector3(0f, Mathf.Cos(a), sign * Mathf.Sin(a));
            var ridge = new Vector3(0f, l.eaves + l.rise, half);
            int salt = l.Salt(side);
            Vector3 At(float x, float d, float proud) => ridge + Vector3.right * x + down * d + outward * proud;
            float x0 = -l.verge, x1 = l.wide + l.vergeHigh;
            int columns = Mathf.Max(2, Mathf.CeilToInt((x1 - x0) / (l.lawn ? LawnColumn : Column)));
            float Xi(int i) => Mathf.Lerp(x0, x1, (float)i / columns);
            for (int c = 0; c < courses; c++)
            {
                int cs = salt + c * 17;
                float proud = ProudAt(l, c);
                int tone = ToneFrom + Mathf.FloorToInt(U(c, cs, 1501) * (Tones - 0.01f));
                int Shade(float x, int i, int k) => Mathf.Clamp(tone + Mathf.RoundToInt(1.4f * KitNoise.Noise(x * 0.45f, (c + 0.3f * k) * 0.45f, salt + 1551)) + (U(i, cs + k, 1505) < StreakShare ? -1 : U(i, cs + k, 1505) > 1f - StreakShare ? 1 : 0), 0, StrawColumns - 1);
                float top = Top(l, side, c);
                int rows = l.turf && !l.lawn ? 3 : 2;
                var lows = new Vector3[columns + 1];
                var lipped = new Vector3[columns + 1];
                var lips = new float[columns + 1];
                var grid = new Vector3[rows + 1, columns + 1];
                for (int i = 0; i <= columns; i++)
                {
                    float x = Xi(i);
                    float low = Low(l, side, c, x), sag = SagAt(l, side, x);
                    for (int k = 0; k <= rows; k++)
                    {
                        float t = (float)k / rows;
                        float d = Mathf.Lerp(low, top, t);
                        float lump = l.turf ? SodLump * KitNoise.Noise(x * 2.3f, d * 2.6f, cs + 1553) : 0f;
                        grid[k, i] = At(x, d, proud - sag - Taper * t + lump * (k == 0 ? 0.5f : 1f));
                    }
                    lows[i] = grid[0, i];
                    lips[i] = LipAt(l, side, c, x);
                    lipped[i] = lows[i] - outward * lips[i] + down * 0.008f * (lips[i] / Lip);
                }
                for (int i = 0; i < columns; i++)
                {
                    float xa = Xi(i);
                    var n = (outward + Vector3.right * (Tilt * KitNoise.Hash(i, cs, 1557)) + down * (0.6f * Tilt * KitNoise.Hash(i, cs, 1559))).normalized;
                    for (int k = 0; k < rows; k++)
                        g.Quad(grid[k, i], grid[k, i + 1], grid[k + 1, i + 1], grid[k + 1, i], n, Straw(Shade(xa, i, k), row), Straw(Shade(xa, i, k + 1), row));
                    if (c > 0 && !l.turf && lips[i] + lips[i + 1] > 2f * LipBare) g.Quad(lipped[i], lipped[i + 1], lows[i + 1], lows[i], outward, Straw(Mathf.Min(Shade(xa, i, 0) + LipLighter, StrawColumns - 1), row), Straw(Mathf.Min(Shade(xa, i, 0) + LipLighter, StrawColumns - 1), row));
                }
                if (c == 0) g.Eave(l, side, columns, Xi, lows, down, outward, row, cs, tone);
                else if (!l.turf)
                {
                    float every = StrandEvery * (1f + 0.2f * c);
                    int strands = Mathf.FloorToInt((x1 - x0) / every);
                    for (int k = 0; k < strands; k++)
                    {
                        float x = x0 + (k + U(k, cs, 1507)) * every;
                        int i = Mathf.Clamp(Mathf.FloorToInt((x - x0) / (x1 - x0) * columns), 0, columns - 1);
                        float t = (x - Xi(i)) / ((x1 - x0) / columns);
                        float lipHere = Mathf.Lerp(lips[i], lips[i + 1], t);
                        if (lipHere < StrandLipLeast * (0.6f + 0.8f * U(k, cs, 1617))) continue;
                        var root = Vector3.Lerp(lipped[i], lipped[i + 1], t) + outward * (lipHere * 0.4f * U(k, cs, 1509));
                        float length = Mathf.Lerp(StrandFrom, StrandTo, U(k, cs, 1511) * U(k, cs, 1513) * 1.3f);
                        var hang = (down * Mathf.Lerp(0.2f, 0.9f, U(k, cs, 1515)) + Vector3.down * 0.5f).normalized;
                        float wide = StrandWide * Mathf.Lerp(0.6f, 1.4f, U(k, cs, 1517));
                        int shade = Mathf.Clamp(tone + (U(k, cs, 1519) > 0.5f ? 1 : -1), 0, StrawColumns - 1);
                        g.Strand(root, hang * length, Vector3.right * wide, outward, Straw(shade, row), Straw(shade, row));
                    }
                }
                if (l.turf && !(l.lawn && c > 0 && c < courses - 1)) g.Blades(l, side, c, x0, x1, top, At, down, outward, row, cs);
            }
            g.Verges(l, side, x0, x1, slope, At, down, outward, row, salt);
        }
        return g;
    }

    public static readonly Vector2[] StrawButt = { new(0f, 0f), new(0.03f, -0.035f), new(0.045f, -0.1f), new(0.035f, -Butt), new(-0.03f, -Butt - 0.035f) };
    public static readonly Vector2[] TurfButt = { new(0f, 0f), new(0.04f, -0.06f), new(0.05f, -0.14f), new(0.02f, -0.2f), new(-0.1f, -Butt - SoffitUnder) };

    public static float SodHangAt(float x, int cs) => SodHang * Mathf.Clamp01(0.5f + 0.5f * KitNoise.Noise(x / SodHangLong, 4.1f, cs + 1585) + 0.25f * KitNoise.Hash(Mathf.FloorToInt(x / SodHangLong), cs, 1587));

    static int SodShade(float x, int k, int cs, int tone) => Mathf.Clamp(tone + Mathf.RoundToInt(0.7f * KitNoise.Noise(x / SodTuft, 3.7f + k, cs + 1589)), 0, StrawColumns - 1);

    void Eave(Laid l, int side, int columns, System.Func<int, float> xi, Vector3[] lows, Vector3 down, Vector3 outward, int row, int cs, int tone)
    {
        var profile = l.turf ? TurfButt : StrawButt;
        float soffit = l.eave / Mathf.Cos(l.Pitch) - 0.03f;
        int points = profile.Length + 1;
        var ring = new Vector3[columns + 1, points];
        for (int i = 0; i <= columns; i++)
        {
            float x = xi(i);
            float jag = 0.015f * KitNoise.Hash(i, cs, 1561) + ButtBulge * KitNoise.Noise(x * 0.8f, 0.7f, cs + 1583);
            float hang = l.turf ? SodHangAt(x, cs) : 0f;
            for (int k = 0; k < profile.Length; k++)
            {
                var p = profile[k];
                float dd = p.x + (k == 2 || k == 3 ? jag : k == 1 ? 0.5f * jag : 0f) + (k >= 1 ? hang * (k == 1 ? 0.6f : 1f) : 0f);
                float drop = k == 2 ? 0.5f * hang : k == 3 ? 1.4f * hang : 0f;
                ring[i, k] = lows[i] + down * dd + outward * (p.y - drop);
            }
            ring[i, points - 1] = lows[i] + down * (-soffit) + outward * (-ProudAt(l, 0) - SoffitUnder);
        }
        for (int i = 0; i < columns; i++)
            for (int k = 0; k < points - 1; k++)
            {
                var span = (ring[i, k + 1] - ring[i, k] + ring[i + 1, k + 1] - ring[i + 1, k]) * 0.5f;
                float td = Vector3.Dot(span, down), tp = Vector3.Dot(span, outward);
                var n = (down * -tp + outward * td).normalized;
                if (n.sqrMagnitude < 0.5f) n = down;
                int shade, r;
                if (k < 2 && l.turf) { shade = SodShade(xi(i), k, cs, tone); r = row; }
                else if (k < 2) { shade = Mathf.Clamp(tone + Mathf.RoundToInt(0.9f * KitNoise.Noise(xi(i) * 0.9f, 1.1f, cs + 1563)), 0, StrawColumns - 1); r = row; }
                else if (k == 2)
                {
                    shade = l.turf ? SodShade(xi(i), 2, cs, tone) : Mathf.Clamp(tone + ButtLighter + Mathf.RoundToInt(1.2f * KitNoise.Noise(xi(i) * 0.7f, 2.3f, cs + 1567) + ButtBundles * KitNoise.Hash(i, cs, 1569)), 1, StrawColumns - 1);
                    r = l.turf ? row + 1 : row;
                }
                else { shade = l.turf ? SodShade(xi(i), 3, cs, tone) : 1; r = row + 1; }
                Quad(ring[i, k], ring[i + 1, k], ring[i + 1, k + 1], ring[i, k + 1], n, Straw(shade, r), Straw(shade, r));
            }
        foreach (int i in new[] { 0, columns })
        {
            float facing = i == 0 ? -1f : 1f;
            var mid = (ring[i, 0] + ring[i, points - 1]) * 0.5f;
            for (int k = 0; k < points - 1; k++) Quad(mid, ring[i, k], ring[i, k + 1], ring[i, k + 1], Vector3.right * facing, Straw(1, row + 1), Straw(1, row + 1));
        }
        float x0 = xi(0), x1 = xi(columns);
        float every = l.lawn ? LawnFringe : l.turf ? FringeEvery : EaveStrandEvery;
        int strands = Mathf.FloorToInt((x1 - x0) / every);
        int hairAt = l.turf ? 2 : 3;
        for (int s = 0; s < strands; s++)
        {
            float x = x0 + (s + U(s, cs, 1567)) * every;
            int i = Mathf.Clamp(Mathf.FloorToInt((x - x0) / (x1 - x0) * columns), 0, columns - 1);
            float t = (x - xi(i)) / ((x1 - x0) / columns);
            var root = Vector3.Lerp(ring[i, hairAt], ring[i + 1, hairAt], t) + Vector3.Lerp(ring[i, hairAt + 1] - ring[i, hairAt], ring[i + 1, hairAt + 1] - ring[i + 1, hairAt], t) * U(s, cs, 1569) * 0.6f;
            float length = Mathf.Lerp(StrandFrom, l.turf ? FringeTo : EaveStrandTo, U(s, cs, 1571) * U(s, cs, 1573) * 1.3f);
            var hang = (Vector3.down * 1.4f + down * Mathf.Lerp(0f, 0.5f, U(s, cs, 1575)) + Vector3.right * (0.25f * KitNoise.Hash(s, cs, 1577))).normalized;
            float wide = (l.lawn ? LawnBlade : l.turf ? BladeWide : StrandWide) * Mathf.Lerp(0.6f, 1.3f, U(s, cs, 1579));
            int shade = l.turf ? 2 + Mathf.FloorToInt(U(s, cs, 1581) * (StrawColumns - 2.01f)) : Mathf.Clamp(tone + (U(s, cs, 1581) > 0.5f ? 1 : -1), 0, StrawColumns - 1);
            Strand(root, hang * length, Vector3.right * wide, down, Straw(shade, row + 1), Straw(shade, row));
        }
    }

    void Blades(Laid l, int side, int c, float x0, float x1, float top, System.Func<float, float, float, Vector3> at, Vector3 down, Vector3 outward, int row, int cs)
    {
        float low = Edge(l, side, c);
        int blades = Mathf.FloorToInt((x1 - x0) * Mathf.Max(0f, low - top) * (l.lawn ? LawnBlades : BladesAMetre));
        float proud = ProudAt(l, c);
        for (int k = 0; k < blades; k++)
        {
            float x = Mathf.Lerp(x0, x1, U(k, cs, 1583));
            float d = Mathf.Lerp(top, Low(l, side, c, x), U(k, cs, 1585));
            float lump = SodLump * KitNoise.Noise(x * 2.3f, d * 2.6f, cs + 1553);
            var root = at(x, d, proud + lump - 0.01f);
            var lean = (outward + down * Mathf.Lerp(0f, 0.7f, U(k, cs, 1587)) + Vector3.right * (0.35f * KitNoise.Hash(k, cs, 1589))).normalized;
            float length = Mathf.Lerp(BladeFrom, BladeTo, U(k, cs, 1591) * U(k, cs, 1593) * 1.3f);
            int shade = 2 + Mathf.FloorToInt(U(k, cs, 1595) * (StrawColumns - 2.01f));
            if (U(k, cs, 1597) < 0.12f) shade = 1;
            Strand(root, lean * length, Vector3.Cross(lean, outward).normalized * (l.lawn ? LawnBlade : BladeWide) * Mathf.Lerp(0.6f, 1.3f, U(k, cs, 1599)), outward, Straw(shade, row), Straw(shade, row));
        }
    }

    void Verges(Laid l, int side, float x0, float x1, float slope, System.Func<float, float, float, Vector3> at, Vector3 down, Vector3 outward, int row, int salt)
    {
        int courses = l.Courses;
        foreach (float end in new[] { x0, x1 })
        {
            float facing = end < l.wide * 0.5f ? -1f : 1f;
            int pieces = Mathf.CeilToInt(slope / (l.lawn ? LawnColumn : Column));
            for (int j = 0; j < pieces; j++)
            {
                float da = slope * j / pieces, db = slope * (j + 1f) / pieces;
                float ra = VergeRagged * KitNoise.Hash(j, salt, 1521) * facing, rb = VergeRagged * KitNoise.Hash(j + 1, salt, 1521) * facing;
                float top = ProudAt(l, courses - 1) * (1f - da / slope) + ProudAt(l, 0) * (da / slope);
                var na = at(end + ra, da, top);
                var nb = at(end + rb, db, top);
                var ua = at(end + ra * 0.5f, da, 0.02f);
                var ub = at(end + rb * 0.5f, db, 0.02f);
                Quad(ua, ub, nb, na, Vector3.right * facing, Straw(l.turf ? 0 : 2, row + 1), Straw(3, row));
                if (U(j, salt, 1523) < 0.6f)
                {
                    var root = Vector3.Lerp(ua, ub, 0.5f);
                    float length = Mathf.Lerp(StrandFrom, l.turf ? FringeTo * 0.6f : StrandTo, U(j, salt, 1525));
                    Strand(root, (Vector3.down + Vector3.right * facing * 0.3f).normalized * length, down * (l.turf ? BladeWide : StrandWide), Vector3.right * facing, Straw(l.turf ? 3 : 2, row + 1), Straw(l.turf ? 5 : 3, row));
                }
            }
        }
    }

    void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 n, Vector2 lowUv, Vector2 highUv)
    {
        int first = vertices.Count;
        vertices.Add(a); vertices.Add(b); vertices.Add(c); vertices.Add(d);
        for (int q = 0; q < 4; q++) normals.Add(n);
        uvs.Add(lowUv); uvs.Add(lowUv); uvs.Add(highUv); uvs.Add(highUv);
        var face = Vector3.Cross(b - a, d - a);
        if (face.sqrMagnitude < 1e-12f) face = Vector3.Cross(c - b, a - b);
        bool keep = Vector3.Dot(face, n) >= 0f;
        if (keep)
        {
            triangles.Add(first); triangles.Add(first + 1); triangles.Add(first + 3);
            triangles.Add(first + 1); triangles.Add(first + 2); triangles.Add(first + 3);
        }
        else
        {
            triangles.Add(first); triangles.Add(first + 3); triangles.Add(first + 1);
            triangles.Add(first + 1); triangles.Add(first + 3); triangles.Add(first + 2);
        }
    }

    void Strand(Vector3 root, Vector3 hang, Vector3 across, Vector3 n, Vector2 rootUv, Vector2 tipUv)
    {
        if (bare) return;
        var tip = root + hang;
        Quad(root - across * 0.5f, root + across * 0.5f, tip + across * 0.3f, tip - across * 0.3f, n, rootUv, tipUv);
        Quad(root + across * 0.5f, root - across * 0.5f, tip - across * 0.3f, tip + across * 0.3f, -n, rootUv, tipUv);
    }

    public static GabledThatch Standing(Laid l, bool fringed = true)
    {
        var laid = Of(l, fringed);
        if (!l.stood) return laid;
        var moved = new GabledThatch();
        moved.Add(laid, l.stands, l.turned, float.NaN);
        return moved;
    }

    public void Add(GabledThatch g, Vector3 corner, Quaternion turn, float mirrorFrontage)
    {
        bool mirrored = !float.IsNaN(mirrorFrontage);
        int first = vertices.Count;
        for (int i = 0; i < g.vertices.Count; i++)
        {
            var p = g.vertices[i];
            var n = g.normals[i];
            if (mirrored)
            {
                p.x = mirrorFrontage - p.x;
                n.x = -n.x;
            }
            vertices.Add(corner + turn * p);
            normals.Add(turn * n);
            uvs.Add(g.uvs[i]);
        }
        for (int i = 0; i < g.triangles.Count; i += 3)
        {
            triangles.Add(first + g.triangles[i]);
            triangles.Add(first + (mirrored ? g.triangles[i + 2] : g.triangles[i + 1]));
            triangles.Add(first + (mirrored ? g.triangles[i + 1] : g.triangles[i + 2]));
        }
    }
}
