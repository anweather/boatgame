using UnityEngine;

// The building kit's thatch (B223, the user: "the layered grass roof doesn't have a solid edge and is kinda frayed like real grass"), as numbers: a roof a unit wide at its foot and a unit high, round (a hut's), of a few sides (a shelter's), or long (Long: the round one drawn apart along x by Ridge either way, its sides straight and strawed, a long house's and a canoe shed's, C149), laid in courses of grass from the eaves up, each course's lower edge uneven and frayed, strands of different lengths hanging past it with gaps the light comes through, the fringe stirring in the wind (its share in uv3 as the trees' leaves, SwayPlan). Straw colours in the vertices, each course a little lighter or darker, the undersides darker. Plain: the same roof as a sagging cone of a few faces (PlainRound round, or its sides) in the courses' mean colours with no strands, the village's stand-in from 600 m (F50). Plain arithmetic for the core; BuildingKit draws the roofs many at a time.
public static class ThatchShape
{
    public const int Courses = 7, StrandsARound = 420, Streaks = 90, PatchColumns = 7;
    public const float Lip = 0.014f, ButtTilt = 0.7f, ButtDark = 0.28f, StrandsShare = 5f / Courses, EaveRagged = 2.5f, EaveStrands = 1.4f, EaveLonger = 1.6f;
    public const float DepthUneven = 0.55f, Wavy = 0.3f, StrandOut = 0.12f, LaidDark = 0.1f, LongLighter = 0.12f, LiningFrom = 0.04f, LiningIn = 0.012f;
    public const int LiningRows = 3;
    public const float EaveNarrow = 0.6f, EaveWarm = 0.5f;
    public const float WeatherLow = 0.4f, WeatherHigh = 0.08f, PatchGrey = 0.3f;
    public static readonly Color Grey = new(0.34f, 0.32f, 0.27f, 0f);
    public const int PlainRound = 12;
    public const float PlainTone = 0.4f, PlainEaves = 0.35f;
    public const float Ridge = 0.5f;
    public const int SideStrands = 3;
    public const float Sag = 0.12f, Overlap = 0.05f, StrandFrom = 0.025f, StrandTo = 0.11f, StrandWide = 0.0055f, Ragged = 0.03f;
    public static readonly Color Straw = new(0.5f, 0.39f, 0.2f, 0f), StrawDark = new(0.3f, 0.22f, 0.1f, 0f), StrawPale = new(0.66f, 0.54f, 0.3f, 0f);

    public static ForestShapes.Shape Build(int sides, int seed)
    {
        var s = new ForestShapes.Shape();
        int round = sides < 8 ? sides * 20 : Streaks;
        for (int c = 0; c < Courses; c++)
        {
            float raggedHere = c == 0 ? Ragged * EaveRagged : Ragged;
            var tone = Weathered(Color.Lerp(StrawDark, StrawPale, 0.35f + 0.3f * Seeded.Short(seed + 3, c)), Mathf.Lerp(WeatherLow, WeatherHigh, c / (Courses - 1f)));
            int first = s.verts.Count;
            for (int i = 0; i <= round; i++)
            {
                float a = 2f * Mathf.PI * i / round;
                float f0 = Low(c, a, seed), f1 = High(c, a, seed);
                float ragged = raggedHere * (Seeded.Short(seed * 7 + c, i % round) - 0.5f) * 2f;
                var n = Normal(sides, a);
                var butt = new Vector3(n.x, n.y * ButtTilt, n.z).normalized;
                float lip = Lip * (0.7f + 0.6f * Seeded.Short(seed * 47 + c, i % round));
                var low = At(sides, a, f0, ragged) + n * lip;
                var high = At(sides, a, f1, 0f);
                var patch = Weathered(tone, PatchGrey * Seeded.Short(seed * 43 + c, (i % round) / PatchColumns));
                var streak = Color.Lerp(patch, Seeded.Short(seed * 29 + c, i % round) > 0.5f ? StrawPale : StrawDark, 0.45f * Seeded.Short(seed * 31 + c, i % round));
                s.verts.Add(low); s.normals.Add(butt); s.colors.Add(Color.Lerp(streak, StrawDark, ButtDark)); s.sway.Add(Vector4.zero);
                s.verts.Add(high); s.normals.Add(n); s.colors.Add(streak); s.sway.Add(Vector4.zero);
            }
            for (int i = 0; i < round; i++)
            {
                int a = first + i * 2, b = a + 2;
                s.tris.Add(a); s.tris.Add(a + 1); s.tris.Add(b);
                s.tris.Add(b); s.tris.Add(a + 1); s.tris.Add(b + 1);
            }
            float mid = Low(c, 0f, seed);
            int strands = Mathf.RoundToInt(StrandsARound * (1f - mid * 0.75f) * (sides < 8 ? 0.8f : 1f) * StrandsShare * (c == 0 ? EaveStrands : 1f));
            for (int k = 0; k < strands; k++)
            {
                float a = 2f * Mathf.PI * (k + 0.5f * Seeded.Short(seed * 11 + c, k)) / strands;
                float f0 = Low(c, a, seed);
                float length = Mathf.Lerp(StrandFrom, StrandTo, Seeded.Short(seed * 13 + c, k)) * (1f - f0 * 0.5f) * (c == 0 ? EaveLonger : 1f);
                float ragged = raggedHere * (Seeded.Short(seed * 7 + c, Mathf.RoundToInt(a / (2f * Mathf.PI) * round) % round) - 0.5f) * 2f;
                var n = Normal(sides, a);
                var root = At(sides, a, f0 + 0.015f, ragged) + n * Lip;
                var down = (new Vector3(n.x, 0f, n.z) * Mathf.Lerp(0.3f, 0.9f, Seeded.Short(seed * 37 + c, k)) + Vector3.down).normalized;
                var tip = c == 0 ? root + down * length : At(sides, a, f0 + 0.015f - length * 0.7f, ragged) + n * (Lip + length * StrandOut);
                var side = Vector3.Cross(Vector3.up, n).normalized * StrandWide * Mathf.Lerp(0.7f, 1.3f, Seeded.Short(seed * 17 + c, k)) * (c == 0 ? EaveNarrow : 1f);
                var col = Color.Lerp(c == 0 ? Color.Lerp(tone, Straw, EaveWarm) : tone, Seeded.Short(seed * 19 + c, k) > 0.5f ? StrawPale : StrawDark, 0.4f * Seeded.Short(seed * 23 + c, k));
                var facing = c == 0 ? new Vector3(n.x, 0f, n.z).normalized : n;
                int at = s.verts.Count;
                s.verts.Add(root - side); s.verts.Add(root + side); s.verts.Add(tip + side * 0.7f); s.verts.Add(tip - side * 0.7f);
                for (int q = 0; q < 4; q++) { s.normals.Add(facing); s.colors.Add(q < 2 ? Color.Lerp(col, StrawDark, c == 0 ? 0.3f : LaidDark) : col); }
                s.sway.Add(Vector4.zero); s.sway.Add(Vector4.zero);
                s.sway.Add(SwayPlan.Leaves(1f, 1f, tip)); s.sway.Add(SwayPlan.Leaves(1f, 1f, tip));
                s.tris.Add(at); s.tris.Add(at + 1); s.tris.Add(at + 2);
                s.tris.Add(at); s.tris.Add(at + 2); s.tris.Add(at + 3);
            }
        }
        Lining(s, sides, round, seed);
        return s;
    }

    static void Lining(ForestShapes.Shape s, int sides, int round, int seed)
    {
        int first = s.verts.Count;
        var tone = Color.Lerp(StrawDark, Grey, 0.3f);
        for (int r = 0; r <= LiningRows; r++)
        {
            float f = Mathf.Lerp(LiningFrom, 1f, (float)r / LiningRows);
            for (int i = 0; i <= round; i++)
            {
                float a = 2f * Mathf.PI * i / round;
                var n = Normal(sides, a);
                var streak = Color.Lerp(tone, Seeded.Short(seed * 71 + r, i % round) > 0.5f ? StrawPale : StrawDark, 0.5f * Seeded.Short(seed * 73 + r, i % round));
                s.verts.Add(At(sides, a, f, 0f) - n * LiningIn); s.normals.Add(-n); s.colors.Add(streak); s.sway.Add(Vector4.zero);
            }
        }
        for (int r = 0; r < LiningRows; r++)
            for (int i = 0; i < round; i++)
            {
                int a = first + r * (round + 1) + i, b = a + round + 1;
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

    static float Low(int c, float a, int seed) => c == 0 ? 0f : Edge(c, a, seed) - Overlap;

    static float High(int c, float a, int seed) => Mathf.Min(1f, Edge(c + 1, a, seed) + Overlap * 0.5f);

    static Color Weathered(Color straw, float share) => Color.Lerp(straw, Grey, share);

    public static ForestShapes.Shape Long(ForestShapes.Shape round, int seed)
    {
        var s = new ForestShapes.Shape();
        void Copy(int i, float dx)
        {
            var v = round.verts[i];
            s.verts.Add(new Vector3(v.x + dx, v.y, v.z));
            s.normals.Add(round.normals[i]);
            s.colors.Add(Color.Lerp(round.colors[i], StrawPale, LongLighter));
            s.sway.Add(round.sway[i]);
        }
        float Side(int i) => Mathf.Abs(round.normals[i].x) < 1e-4f ? 0f : Mathf.Sign(round.normals[i].x) * (round.normals[i].y < 0f ? -Ridge : Ridge);
        for (int i = 0; i < round.verts.Count; i++) Copy(i, Side(i));
        s.tris.AddRange(round.tris);
        for (int t = 0; t + 5 < round.tris.Count; t += 6)
        {
            int a = round.tris[t], b = round.tris[t + 1], c = round.tris[t + 2], d = round.tris[t + 5];
            bool strand = b == a + 1 && round.tris[t + 3] == a && d == a + 3;
            if (!strand || Mathf.Abs(round.normals[a].x) > SideNear) continue;
            for (int k = 0; k < SideStrands; k++)
            {
                float dx = Ridge * (-1f + (2f * k + 1f + 0.8f * (Seeded.Short(seed * 41 + k, t) - 0.5f)) / SideStrands);
                int at = s.verts.Count;
                for (int q = 0; q < 4; q++) Copy(a + q, dx);
                s.tris.Add(at); s.tris.Add(at + 1); s.tris.Add(at + 2);
                s.tris.Add(at); s.tris.Add(at + 2); s.tris.Add(at + 3);
            }
        }
        return s;
    }

    public const float SideNear = 0.25f;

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
