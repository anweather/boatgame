using UnityEngine;

// The building kit's thatch (B223, the user: "the layered grass roof doesn't have a solid edge and is kinda frayed like real grass"), as numbers: a roof a unit wide at its foot and a unit high, round (a hut's), of a few sides (a shelter's), or long (Long: the round one drawn apart along x by Ridge either way, its straight sides laid in columns of their own so they are strawed as the ends are, a long house's and a canoe shed's, C149), laid in courses of combed straw from the eaves up, each course's lower edge a slightly darker ragged line, a few strands lying flush past it, the eave's fringe many narrow strands with ragged split ends hanging and stirring in the wind (its share in uv3 as the trees' leaves, SwayPlan). Straw colours in the vertices, each course a little lighter or darker; under the courses a dark lining laid in the same courses, each course's foot darker. Plain: the same roof as a sagging cone of a few faces (PlainRound round, or its sides) in the courses' mean colours with no strands, the village's stand-in from 600 m (F50). Plain arithmetic for the core; BuildingKit draws the roofs many at a time.
public static class ThatchShape
{
    public const int Courses = 7, StrandsARound = 420, Streaks = 90, PatchColumns = 7, RaggedKnots = 36;
    public const float Jitter = 0.2f, EaveJitter = 0.15f;
    public const int LiningRings = 3, LiningAround = 30;
    public const float Lip = 0.008f, ButtTilt = 0.7f, ButtDark = 0.14f, StrandsShare = 5f / Courses, EaveRagged = 1.2f, EaveStrands = 3.2f, EaveLonger = 1.6f;
    public const float DepthUneven = 0.55f, Wavy = 0.3f, StrandOut = 0.01f, StrandLow = 0.4f, CourseStrands = 0.12f, CombedPale = 0.25f, LongLighter = 0.12f, LiningFrom = 0.04f, LiningIn = 0.012f;
    public const float EaveNarrow = 0.22f, EaveWarm = 0.5f, EaveTipFrom = 0.15f, EaveTipTo = 0.6f, EaveSplay = 1.5f, StraightFiner = 3f;
    public const float LiningLight = 0.6f, LiningEdgeDark = 0.8f, LiningEdgeShade = 0.4f, LiningLitAt = 0.55f, LiningButt = 0.1f, EaveSmooth = 0.35f;
    public const float WeatherLow = 0.4f, WeatherHigh = 0.08f, PatchGrey = 0.3f;
    public static readonly Color Grey = new(0.34f, 0.32f, 0.27f, 0f);
    public const int PlainRound = 12;
    public const float PlainTone = 0.4f, PlainEaves = 0.35f;
    public const float Ridge = 0.5f;
    public const float Sag = 0.12f, Overlap = 0.05f, StrandFrom = 0.025f, StrandTo = 0.11f, StrandWide = 0.0055f, Ragged = 0.03f;
    public static readonly Color Straw = new(0.5f, 0.39f, 0.2f, 0f), StrawDark = new(0.3f, 0.22f, 0.1f, 0f), StrawPale = new(0.66f, 0.54f, 0.3f, 0f);

    public static ForestShapes.Shape Build(int sides, int seed) => Build(sides, seed, 0f);

    public static ForestShapes.Shape Long(int sides, int seed) => Build(sides, seed, Ridge);

    readonly struct Column
    {
        public readonly float a, dx, t;
        public Column(float a, float dx, float t) { this.a = a; this.dx = dx; this.t = t; }
        public static Column Lerp(Column p, Column q, float k) => new(Mathf.Lerp(p.a, q.a, k), Mathf.Lerp(p.dx, q.dx, k), Mathf.Lerp(p.t, q.t, k));
    }

    static Column[] Ring(int round, float ridge)
    {
        var ring = new System.Collections.Generic.List<Column>();
        if (ridge <= 0f)
        {
            for (int i = 0; i <= round; i++) ring.Add(new Column(2f * Mathf.PI * i / round, 0f, 2f * Mathf.PI * i / round));
            return ring.ToArray();
        }
        int half = round / 2, straight = Mathf.Max(1, Mathf.RoundToInt(2f * ridge * round / (2f * Mathf.PI) * StraightFiner));
        float length = 2f * Mathf.PI + 4f * ridge, walked = 0f;
        void Add(float a, float dx, float step) { walked += step; ring.Add(new Column(a, dx, 2f * Mathf.PI * walked / length)); }
        ring.Add(new Column(-0.5f * Mathf.PI, ridge, 0f));
        for (int i = 1; i <= half; i++) Add(-0.5f * Mathf.PI + Mathf.PI * i / half, ridge, Mathf.PI / half);
        for (int i = 1; i <= straight; i++) Add(0.5f * Mathf.PI, ridge - 2f * ridge * i / straight, 2f * ridge / straight);
        for (int i = 1; i <= half; i++) Add(0.5f * Mathf.PI + Mathf.PI * i / half, -ridge, Mathf.PI / half);
        for (int i = 1; i <= straight; i++) Add(1.5f * Mathf.PI, -ridge + 2f * ridge * i / straight, 2f * ridge / straight);
        return ring.ToArray();
    }

    static Vector3 Place(int sides, Column col, float f, float ragged) => At(sides, col.a, f, ragged) + new Vector3(col.dx, 0f, 0f);

    static ForestShapes.Shape Build(int sides, int seed, float ridge)
    {
        var s = new ForestShapes.Shape();
        int round = sides < 8 ? sides * 20 : Streaks;
        var ring = Ring(round, ridge);
        int n = ring.Length - 1;
        float longer = (2f * Mathf.PI + 4f * ridge) / (2f * Mathf.PI);
        for (int c = 0; c < Courses; c++)
        {
            float raggedHere = c == 0 ? Ragged * EaveRagged : Ragged, jitter = c == 0 ? EaveJitter : Jitter;
            var tone = Weathered(Color.Lerp(StrawDark, StrawPale, 0.35f + 0.3f * Seeded.Short(seed + 3, c)), Mathf.Lerp(WeatherLow, WeatherHigh, c / (Courses - 1f)));
            int first = s.verts.Count;
            for (int i = 0; i <= n; i++)
            {
                var col = ring[i];
                float f0 = Low(c, col.t, seed), f1 = High(c, col.t, seed);
                float ragged = raggedHere * (Uneven(seed, c, col.t) * (1f - jitter) * (c == 0 ? EaveSmooth : 1f) + jitter * (Seeded.Short(seed * 83 + c, i % n) - 0.5f) * 2f);
                var nrm = Normal(sides, col.a);
                var butt = new Vector3(nrm.x, nrm.y * ButtTilt, nrm.z).normalized;
                float lip = Lip * (0.7f + 0.6f * Seeded.Short(seed * 47 + c, i % n));
                var low = Place(sides, col, f0, ragged) + nrm * lip;
                var high = Place(sides, col, f1, 0f);
                var patch = Weathered(tone, PatchGrey * Seeded.Short(seed * 43 + c, (i % n) / PatchColumns));
                var streak = Color.Lerp(patch, Seeded.Short(seed * 29 + c, i % n) > 0.5f ? StrawPale : StrawDark, 0.45f * Seeded.Short(seed * 31 + c, i % n));
                s.verts.Add(low); s.normals.Add(butt); s.colors.Add(Color.Lerp(streak, StrawDark, ButtDark)); s.sway.Add(Vector4.zero);
                s.verts.Add(high); s.normals.Add(nrm); s.colors.Add(streak); s.sway.Add(Vector4.zero);
            }
            for (int i = 0; i < n; i++)
            {
                int a = first + i * 2, b = a + 2;
                s.tris.Add(a); s.tris.Add(a + 1); s.tris.Add(b);
                s.tris.Add(b); s.tris.Add(a + 1); s.tris.Add(b + 1);
            }
            float mid = Low(c, 0f, seed);
            int strands = Mathf.RoundToInt(StrandsARound * longer * (1f - mid * 0.75f) * (sides < 8 ? 0.8f : 1f) * StrandsShare * (c == 0 ? EaveStrands : CourseStrands));
            for (int k = 0; k < strands; k++)
            {
                float u = (k + 0.5f * Seeded.Short(seed * 11 + c, k)) / strands * n;
                int j = Mathf.Min(n - 1, Mathf.FloorToInt(u));
                var col = Column.Lerp(ring[j], ring[j + 1], u - j);
                float f0 = Low(c, col.t, seed);
                float length = Mathf.Lerp(StrandFrom, StrandTo, Seeded.Short(seed * 13 + c, k)) * (1f - f0 * 0.5f) * (c == 0 ? EaveLonger : 1f);
                float ragged = raggedHere * Uneven(seed, c, col.t) * (1f - jitter) * (c == 0 ? EaveSmooth : 1f);
                var nrm = Normal(sides, col.a);
                var root = Place(sides, col, f0 + 0.015f, ragged) + nrm * Lip;
                var down = (new Vector3(nrm.x, 0f, nrm.z) * Mathf.Lerp(0.3f, 0.9f, Seeded.Short(seed * 37 + c, k)) + Vector3.down).normalized;
                var side = Vector3.Cross(Vector3.up, nrm).normalized * StrandWide * Mathf.Lerp(0.7f, 1.3f, Seeded.Short(seed * 17 + c, k)) * (c == 0 ? EaveNarrow : 1f);
                var tip = c == 0 ? root + down * length + side * (EaveSplay * (Seeded.Short(seed * 53 + c, k) - 0.5f) * 2f) : Place(sides, col, f0 + 0.015f - length * 0.7f, ragged) + nrm * (Lip * StrandLow + length * StrandOut);
                float tipWide = c == 0 ? Mathf.Lerp(EaveTipFrom, EaveTipTo, Seeded.Short(seed * 79 + c, k)) : 0.7f;
                var colour = c == 0
                    ? Color.Lerp(Color.Lerp(tone, Straw, EaveWarm), Seeded.Short(seed * 19 + c, k) > 0.5f ? StrawPale : StrawDark, 0.4f * Seeded.Short(seed * 23 + c, k))
                    : Color.Lerp(tone, StrawPale, CombedPale * Seeded.Short(seed * 23 + c, k));
                var facing = c == 0 ? new Vector3(nrm.x, 0f, nrm.z).normalized : nrm;
                int at = s.verts.Count;
                s.verts.Add(root - side); s.verts.Add(root + side); s.verts.Add(tip + side * tipWide); s.verts.Add(tip - side * tipWide);
                for (int q = 0; q < 4; q++) { s.normals.Add(facing); s.colors.Add(q < 2 && c == 0 ? Color.Lerp(colour, StrawDark, 0.3f) : colour); }
                s.sway.Add(Vector4.zero); s.sway.Add(Vector4.zero);
                s.sway.Add(SwayPlan.Leaves(1f, 1f, tip)); s.sway.Add(SwayPlan.Leaves(1f, 1f, tip));
                s.tris.Add(at); s.tris.Add(at + 1); s.tris.Add(at + 2);
                s.tris.Add(at); s.tris.Add(at + 2); s.tris.Add(at + 3);
            }
        }
        Lining(s, sides, ring, seed);
        if (ridge > 0f)
            for (int i = 0; i < s.colors.Count; i++) s.colors[i] = Color.Lerp(s.colors[i], StrawPale, LongLighter);
        return s;
    }

    static void Lining(ForestShapes.Shape s, int sides, Column[] ring, int seed)
    {
        int first = s.verts.Count, n = ring.Length - 1, step = Mathf.Max(1, Mathf.CeilToInt(n / (LiningAround * n / (float)Streaks)));
        while (n % step != 0) step++;
        int columns = n / step;
        var tone = Color.Lerp(StrawDark, Grey, 0.3f);
        int rows = LiningRings * Courses;
        for (int r = 0; r <= rows; r++)
        {
            int c = r / LiningRings, part = r % LiningRings;
            for (int i = 0; i <= columns; i++)
            {
                var col = ring[i * step];
                float e0 = Edge(c, col.t, seed), e1 = Edge(c + 1, col.t, seed);
                float f = Mathf.Max(LiningFrom, part == 0 ? e0 : Mathf.Lerp(e0, e1, part == 1 ? LiningButt : LiningLitAt));
                var nrm = Normal(sides, col.a);
                var laid = part == 0 ? Color.Lerp(tone, StrawDark * LiningEdgeShade, LiningEdgeDark) : part == 1 ? Color.Lerp(tone, Straw, LiningLight) : Color.Lerp(tone, Straw, LiningLight * 0.5f);
                var streak = Color.Lerp(laid, Seeded.Short(seed * 71 + r, i % columns) > 0.5f ? StrawPale : StrawDark, 0.5f * Seeded.Short(seed * 73 + r, i % columns));
                s.verts.Add(Place(sides, col, f, 0f) - nrm * LiningIn); s.normals.Add(-nrm); s.colors.Add(streak); s.sway.Add(Vector4.zero);
            }
        }
        for (int r = 0; r < rows; r++)
            for (int i = 0; i < columns; i++)
            {
                int a = first + r * (columns + 1) + i, b = a + columns + 1;
                s.tris.Add(a); s.tris.Add(a + 1); s.tris.Add(b);
                s.tris.Add(a + 1); s.tris.Add(b + 1); s.tris.Add(b);
            }
    }

    static float Edge(int c, float a, int seed)
    {
        if (c <= 0) return 0f;
        if (c >= Courses) return 1f;
        float depth = (c + DepthUneven * (Seeded.Short(seed * 59, c) - 0.5f)) / Courses;
        float wave = Mathf.Sin(a * (2 + c % 3) + 6.283f * Seeded.Short(seed * 61, c)) * 0.6f + Mathf.Sin(a * (5 + c % 4) + 6.283f * Seeded.Short(seed * 67, c)) * 0.4f;
        return depth + Wavy / Courses * wave * 0.5f;
    }

    static float Uneven(int seed, int c, float t)
    {
        float k = t / (2f * Mathf.PI) * RaggedKnots;
        int k0 = Mathf.FloorToInt(k);
        float w = k - k0;
        w = w * w * (3f - 2f * w);
        float a = Seeded.Short(seed * 7 + c, ((k0 % RaggedKnots) + RaggedKnots) % RaggedKnots), b = Seeded.Short(seed * 7 + c, ((k0 + 1) % RaggedKnots + RaggedKnots) % RaggedKnots);
        return (Mathf.Lerp(a, b, w) - 0.5f) * 2f;
    }

    static float Low(int c, float a, int seed) => c == 0 ? 0f : Edge(c, a, seed) - Overlap;

    static float High(int c, float a, int seed) => Mathf.Min(1f, Edge(c + 1, a, seed) + Overlap * 0.5f);

    static Color Weathered(Color straw, float share) => Color.Lerp(straw, Grey, share);

    public static ForestShapes.Shape Long(ForestShapes.Shape round)
    {
        var s = new ForestShapes.Shape();
        for (int i = 0; i < round.verts.Count; i++)
        {
            var v = round.verts[i];
            var n = round.normals[i];
            float dx = Mathf.Abs(n.x) < 1e-4f ? 0f : Mathf.Sign(n.x) * (n.y < 0f ? -Ridge : Ridge);
            s.verts.Add(new Vector3(v.x + dx, v.y, v.z));
            s.normals.Add(n);
            s.colors.Add(Color.Lerp(round.colors[i], StrawPale, LongLighter));
            s.sway.Add(round.sway[i]);
        }
        s.tris.AddRange(round.tris);
        return s;
    }

    public static ForestShapes.Shape Plain(int sides)
    {
        var s = new ForestShapes.Shape();
        var high = Color.Lerp(StrawDark, StrawPale, PlainTone);
        var low = Color.Lerp(high, StrawDark, PlainEaves);
        int n = sides < 8 ? sides : PlainRound;
        for (int k = 0; k < n; k++)
        {
            float a0 = 2f * Mathf.PI * k / n, a1 = 2f * Mathf.PI * (k + 1) / n, mid = (a0 + a1) * 0.5f;
            int at = s.verts.Count;
            s.verts.Add(At(sides, a0, 0f, 0f)); s.verts.Add(At(sides, a1, 0f, 0f));
            s.verts.Add(At(sides, a0, 0.5f, 0f)); s.verts.Add(At(sides, a1, 0.5f, 0f));
            s.verts.Add(new Vector3(0f, 1f, 0f));
            s.normals.Add(Normal(sides, sides < 8 ? mid : a0)); s.normals.Add(Normal(sides, sides < 8 ? mid : a1));
            s.normals.Add(Normal(sides, sides < 8 ? mid : a0)); s.normals.Add(Normal(sides, sides < 8 ? mid : a1));
            s.normals.Add(Normal(sides, mid));
            s.colors.Add(low); s.colors.Add(low); s.colors.Add(high); s.colors.Add(high); s.colors.Add(high);
            for (int q = 0; q < 5; q++) s.sway.Add(Vector4.zero);
            s.tris.Add(at); s.tris.Add(at + 2); s.tris.Add(at + 1);
            s.tris.Add(at + 1); s.tris.Add(at + 2); s.tris.Add(at + 3);
            s.tris.Add(at + 2); s.tris.Add(at + 4); s.tris.Add(at + 3);
        }
        return s;
    }

    static Vector3 At(int sides, float a, float f, float ragged)
    {
        float r = (1f - f) * Reach(sides, a) * (1f + ragged);
        float y = f - Sag * Mathf.Sin(f * Mathf.PI) - ragged * 0.6f;
        return new Vector3(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r);
    }

    static float Reach(int sides, float a)
    {
        if (sides >= 8) return 1f;
        float wedge = 2f * Mathf.PI / sides;
        float off = Mathf.Repeat(a, wedge) - wedge * 0.5f;
        return Mathf.Cos(wedge * 0.5f) / Mathf.Cos(off);
    }

    static Vector3 Normal(int sides, float a)
    {
        if (sides < 8)
        {
            float wedge = 2f * Mathf.PI / sides;
            a = (Mathf.Floor(a / wedge) + 0.5f) * wedge;
        }
        return new Vector3(Mathf.Cos(a), 0.8f, Mathf.Sin(a)).normalized;
    }
}
