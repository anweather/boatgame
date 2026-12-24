using System;
using System.Collections.Generic;
using UnityEngine;

// The rookery landing's drawn cliff, as building kit recipes laid over its ground's height map (RookeryCliff is the one shape both are worked from): the face in stretches of its length, flat facets of bedded rock, hard beds standing out as ledges and soft ones cut back, black basalt columns at the foot, turf hung over the top, painted whole by RookeryFacePaint and, where a hand can reach it, with rock seen close to; the floors of the galleries and stair ledges, open where a house's room goes in; the white stacks off the prow; and the birds, by the rule that they stand on any ledge no one can walk to. A stretch is drawn whole near and coarser plain.
public static class RookeryFace
{
    const string White = "rookery.guano", Bare = CityLooks.CliffBare, Deep = CityLooks.CliffDeep, Turf = CityLooks.CliffTurf;
    public const float Bed = 1.42f, Stretch = 18f;

    public const float Rim = 0.33f;

    public readonly struct Room
    {
        public readonly float from, to, low, high;

        public Room(float from, float to, float low, float high)
        {
            this.from = from;
            this.to = to;
            this.low = low;
            this.high = high;
        }

        public bool Open(float s, float y) => s > from + Rim && s < to - Rim && y > low - 0.6f && y < high - 0.35f;

        public float Near(float s, float y) => Mathf.Max(Mathf.Max(from - s, s - to), Mathf.Max(low - 0.8f - y, y - high - 0.4f));
    }

    static float U(int k, int n, int salt) => 0.5f + 0.5f * KitNoise.Hash(k, n, salt);

    static float N(float x, float y, int salt) => SettlementSums.Noise(x, y, salt);

    static float Smooth(float v)
    {
        v = Mathf.Clamp01(v);
        return v * v * (3f - 2f * v);
    }

    public static float Lived(float s, float y)
    {
        float most = 0f;
        foreach (var k in new[] { CliffLedge.LowGallery, CliffLedge.HighGallery })
        {
            float wide = Mathf.Max(RookeryCliff.Wide(k, s), Mathf.Max(RookeryCliff.Wide(k, s - 3f), RookeryCliff.Wide(k, s + 3f))), up = y - RookeryCliff.Level(k, s);
            most = Mathf.Max(most, Smooth((wide - 3.6f) / 1f) * Smooth((up + 2.4f) / 1.4f) * Smooth((8.8f - up) / 2f));
        }
        for (int k = 0; k < RookeryCliff.Ledges; k++)
        {
            float up = y - RookeryCliff.Level((CliffLedge)k, s);
            most = Mathf.Max(most, Smooth((RookeryCliff.Wide((CliffLedge)k, s) - 0.5f) / 0.5f) * Smooth((up + 0.7f) / 0.5f) * Smooth((4f - up) / 1f));
        }
        float x = RookeryCliff.Foot(s).x;
        most = Mathf.Max(most, 0.92f * Smooth((s - RookeryCliff.FlightFrom + 2.5f + 3f * N(y / 4f, 4f, 8747)) / 2f) * Smooth((RookeryCliff.FlightTo + 2.5f - s + 3f * N(y / 4f, 8f, 8748)) / 2f) * Smooth((49f + 3f * N(s / 4f, 6f, 8749) - y) / 2f) * Smooth((y - 2f) / 2f));
        most = Mathf.Max(most, 0.9f * Smooth((x - 184f) / 2f) * Smooth((204f - x) / 2f) * Smooth((21f - y) / 2f) * Smooth((y - 1.5f) / 2f));
        most = Mathf.Max(most, Smooth((x - 197f) / 5f) * Smooth((294f - x) / 5f) * Smooth((8.5f - y) / 2f));
        return Mathf.Max(most, Smooth((x - 377f) / 4f) * Smooth((412f - x) / 4f) * Smooth((y - 44f) / 1.5f) * Smooth((63f - y) / 2f));
    }

    static float Lee(float s) => Smooth((-RookeryCliff.Into(s).x - 0.3f) / 0.35f);

    static float Prow(float s, float y) => RookeryCliff.Foot(s).x is var x ? Smooth((x - 336f) / 14f) * Smooth((436f - x) / 14f) * Smooth((y - 18f) / 8f) : 0f;

    public static float Birds(float s, float y)
    {
        float height = Smooth((y - 9f) / 5f), colony = Smooth((N(s / 23f, y / 15f, 8731) + 0.4f * N(s / 6f, y / 5f, 8732) + 0.3f + 0.3f * Prow(s, y)) / 0.42f), under = Smooth((RookeryCliff.Lip(s) - 3f - y) / 5f);
        return colony * height * under * (1f - 0.8f * Lee(s)) * (1f - Lived(s, y)) * (1f - Gully(s, y));
    }

    public static bool Touched(float s, float y)
    {
        for (int k = 0; k < RookeryCliff.Ledges; k++)
            if (RookeryCliff.Wide((CliffLedge)k, s) > 0.8f && y - RookeryCliff.Level((CliffLedge)k, s) is > -0.6f and < 7f) return true;
        if (s > RookeryCliff.FlightFrom - 1f && s < RookeryCliff.FlightTo + 1f && y < 49f) return true;
        return y < 5f && RookeryCliff.Foot(s).x is > 182f and < 386f;
    }

    static int Id(int k, int b, int beds) => 40 * k + Mathf.RoundToInt(b * Beds(k, true) / (float)beds);

    static float Soft(int k, int b) => U(k * 40 + b, 5, 8767) < (b % 2 == 1 ? 0.62f : 0.14f) ? 0.55f + 0.45f * U(k * 40 + b, 6, 8767) : 0.15f * U(k * 40 + b, 7, 8767);

    static float Blocky(float s, float y, int bed)
    {
        float skew = 0.18f * y;
        int a = Mathf.FloorToInt((s + skew + 3f * U(bed / 2, 1, 8751)) / 3.4f), c = Mathf.FloorToInt((s - 0.1f * y) / 9.5f + 0.4f * U(bed / 6, 3, 8752));
        return 0.6f * (U(a, bed / 2, 8753) - 0.5f) + 1.9f * (U(c, bed / 6, 8754) - 0.5f);
    }

    static float Gully(float s, float y)
    {
        float off = Mathf.Abs(N(s / 12.5f + 0.35f * N(y / 17f, 3f, 8759), 5f, 8760)), stair = Mathf.Max(RookeryCliff.FlightFrom - s, s - RookeryCliff.FlightTo);
        return Smooth(1f - off / 0.13f) * Smooth((y - 6f) / 5f) * Smooth((stair - 1f) / 4f) * (1f - Lived(s, y));
    }

    static float Bluff(float s, float y) => Smooth((N(s / 15f, y / 9.5f, 8764) - 0.02f) / 0.14f);

    static float Cutting(int k, int b, int beds, float s)
    {
        if (b <= 0 || b >= beds) return Mathf.Clamp01(b / (float)Mathf.Max(1, beds));
        return (b + 0.62f * (U(k * 40 + b, 2, 8765) - 0.5f) + 0.5f * N(s / 23f, b * 0.37f + k, 8766)) / beds;
    }

    static float Columns(float s, float y, float foot)
    {
        float each = 1.15f, k = s / each + 0.25f * N(s / 3f, 1f, 8755), f = k - Mathf.Floor(k), round = Mathf.Sqrt(Mathf.Max(0f, 1f - (2f * f - 1f) * (2f * f - 1f)));
        float top = foot * (0.45f + 0.75f * U(Mathf.FloorToInt(k), 2, 8756));
        return 0.34f * round + (y < top ? 0.75f + 0.5f * U(Mathf.FloorToInt(k), 5, 8757) : 0f);
    }

    static float LedgeOut(float s, float y, int bed, float soft)
    {
        float long_ = N(s / 7.5f + 13.7f * U(bed, 3, 8761), bed * 1.31f, 8762), has = Mathf.Lerp(0.08f, 1f - 0.7f * Bluff(s, y), Smooth((long_ + 0.25f + 1.1f * Birds(s, y) - 0.6f * soft) / 0.5f));
        return has * (0.6f + 0.28f * N(s / 2.3f, bed * 0.77f, 8763)) * (1f - Lived(s, y)) * (1f - ByTheStair(s, y));
    }

    const float OverHead = 2.3f;

    static float ByTheStair(float s, float y)
    {
        float up = y - RookeryCliff.Level(CliffLedge.CountStair, s);
        return Smooth(RookeryCliff.Wide(CliffLedge.CountStair, s) / 0.6f) * Smooth(up / 0.05f) * Smooth((OverHead + 0.4f - up) / 0.4f);
    }

    static float Kept(float s, float y, List<Room> rooms)
    {
        float kept = 1f;
        foreach (var r in rooms) kept = Mathf.Min(kept, Smooth((r.Near(s, y) - 0.1f) / 1.3f));
        return kept;
    }

    static float Proud(float s, float y, int bed, float edge, float soft, List<Room> rooms)
    {
        float x = RookeryCliff.Foot(s).x, stair = Mathf.Max(RookeryCliff.FlightFrom - 0.5f - s, s - RookeryCliff.FlightTo - 0.5f);
        float calm = Kept(s, y, rooms) * Mathf.Lerp(0.25f, 1f, Smooth(stair / 2f)) * Smooth(edge / 0.7f);
        float columns = Smooth((6f - y) / 2.5f) * Columns(s, y, 5.4f + 2f * N(s / 6f, 9f, 8758)) * (x > 197f && x < 292f ? 0.45f : 1f);
        float proud = calm * (Blocky(s, y, bed) * Mathf.Clamp01((y - 2f) / 4f) + columns - 2.6f * Gully(s, y) - 0.5f * soft * (1f - Lived(s, y)) * Mathf.Clamp01((y - 7f) / 3f));
        return proud > 0f ? proud * (1f - ByTheStair(s, y)) : proud;
    }

    readonly struct Row
    {
        public readonly Vector3 at;
        public readonly float y;
        public readonly bool top, under, floor;
        public readonly CliffLedge ledge;

        public Row(Vector3 at, float y, bool top, bool under, bool floor = false, CliffLedge ledge = default)
        {
            this.at = at;
            this.y = y;
            this.top = top;
            this.under = under;
            this.floor = floor;
            this.ledge = ledge;
        }
    }

    static List<Row> Column(float s, bool fine, List<Room> rooms)
    {
        var rows = new List<Row>();
        float from = RookeryCliff.Deepest;
        for (int k = 0; k <= RookeryCliff.Ledges; k++)
        {
            float to = k < RookeryCliff.Ledges ? RookeryCliff.Level((CliffLedge)k, s) : RookeryCliff.Lip(s);
            int beds = Beds(k, fine);
            for (int b = 0; b < beds; b++)
            {
                float y0 = Mathf.Lerp(from, to, Cutting(k, b, beds, s)), y1 = Mathf.Lerp(from, to, Cutting(k, b + 1, beds, s)), high = y1 - y0, mid = (y0 + y1) * 0.5f, soft = fine ? Soft(k, b) : 0.2f;
                int bed = Id(k, b, beds);
                float edge = k == 0 || k == RookeryCliff.Ledges ? 9f : Mathf.Min(y0 - from, to - y1), ledge = Kept(s, mid, rooms) * LedgeOut(s, mid, bed, soft) * Mathf.Clamp01((y1 - 7f) / 3f) * Mathf.Clamp01(high / 0.8f) * (b == beds - 1 && k < RookeryCliff.Ledges ? 0f : 1f);
                void Add(float t, float out_, bool top, bool under)
                {
                    float y = y0 + high * t;
                    float back = RookeryCliff.Back(s, y, k) - Proud(s, y, bed, edge + high * Mathf.Min(t, 1f - t), soft, rooms) - out_;
                    rows.Add(new Row(RookeryCliff.At(s, back, y), y, top, under));
                }
                Add(0f, 0f, false, false);
                if (fine) Add(0.42f, 0.04f, false, false);
                Add(0.7f, 0.1f * ledge, false, true);
                Add(0.8f, ledge, false, false);
                if (fine) Add(0.93f, ledge * 0.96f, true, false);
            }
            if (k == RookeryCliff.Ledges) break;
            var ledgeOf = (CliffLedge)k;
            float wide = RookeryCliff.Wide(ledgeOf, s), front = RookeryCliff.Back(s, to, k);
            for (int j = 0; j <= 4; j++) rows.Add(new Row(RookeryCliff.At(s, front + wide * j / 4f, to), to, true, false, true, ledgeOf));
            from = to;
        }
        float lip = RookeryCliff.Lip(s), end = RookeryCliff.Back(s, lip, RookeryCliff.Ledges);
        foreach (var (back, up) in new[] { (-0.7f, 0.1f), (-0.3f, 0.6f), (1.2f, 0.95f), (4f, 1.2f), (9f, 1.4f) }) rows.Add(new Row(RookeryCliff.At(s, end + back - 0.5f * Blocky(s, lip, Mathf.FloorToInt(lip / Bed)), lip + up), lip + up, true, false));
        return rows;
    }

    static int Beds(int k, bool fine)
    {
        float middle = (RookeryCliff.FlightFrom + RookeryCliff.FlightTo) * 0.5f;
        float from = k == 0 ? RookeryCliff.Deepest : (CliffLedge)(k - 1) switch
        {
            CliffLedge.LowGallery or CliffLedge.SecondFlight => 9f, CliffLedge.FirstFlight => 3.4f, CliffLedge.HighGallery => 19f, CliffLedge.ThirdFlight => 24f, CliffLedge.FourthFlight => 30f, CliffLedge.FifthFlight => 38f, CliffLedge.HallLedge => 46f, _ => 46f,
        };
        float to = k == RookeryCliff.Ledges ? 96f : k == 0 ? 3.6f : Mathf.Max(RookeryCliff.Level((CliffLedge)k, middle), from + 8.4f);
        return Mathf.Max(2, Mathf.RoundToInt((to - from) / (fine ? Bed : Bed * 2.4f)));
    }

    public static int Stretches => Mathf.CeilToInt((RookeryCliff.Length - 1f) / Stretch);

    public static float StretchTo(int k) => Mathf.Min(RookeryCliff.Length, (k + 1) * Stretch);

    public static IEnumerable<(KitRecipe recipe, Vector3 corner)> Pieces(List<Room> rooms, Func<Vector3, bool> peopled)
    {
        RookeryFacePaint.Hand();
        for (int k = 0; k < Stretches; k++)
        {
            float s0 = k * Stretch, s1 = StretchTo(k), x = RookeryCliff.Foot((s0 + s1) * 0.5f).x;
            var r = new KitRecipe(RookeryLandingKit.Id, "the cliff", BuildingRole.Street, true, 1f, 1f, Mathf.RoundToInt(s0));
            var foot = RookeryCliff.At((s0 + s1) * 0.5f, 0f, 0f);
            var near = rooms.FindAll(o => o.to > s0 - 3f && o.from < s1 + 3f);
            bool lived = x > 150f && x < 450f;
            foreach (bool fine in new[] { true, false }) Sheet(new Grown(r) { shown = fine ? GrownShown.Whole : GrownShown.Plain, at = -foot }, s0, s1, fine ? lived ? 0.6f : 1.2f : lived ? 1.8f : 3f, fine && lived, near);
            r.afar = new KitRecipe(RookeryLandingKit.Id, "the cliff", BuildingRole.Street, true, 1f, 1f, r.seed);
            Afar(new Grown(r.afar) { at = -foot }, s0, s1, lived ? 4 : 2);
            Perched(new Grown(r) { at = -foot }, s0, s1, near, peopled, Share((s0 + s1) * 0.5f));
            yield return (r, foot);
        }
        foreach (var stack in RookeryShelf.Stacks) yield return (Stack(stack), new Vector3(stack.at.x, 0f, stack.at.y));
    }

    static void Sheet(Grown g, float s0, float s1, float step, bool fine, List<Room> rooms)
    {
        int n = Mathf.Max(1, Mathf.RoundToInt((s1 - s0) / step));
        var cuts = new List<float>();
        foreach (var room in rooms)
            foreach (float e in new[] { room.from + Rim, room.to - Rim })
                if (e > s0 + 0.02f && e < s1 - 0.02f) cuts.Add(e);
        var at_ = new List<float>(cuts);
        for (int i = 0; i <= n; i++)
        {
            float s = Mathf.Lerp(s0, s1, i / (float)n);
            if (i == 0 || i == n || !cuts.Exists(c => Mathf.Abs(c - s) < step * 0.35f)) at_.Add(s);
        }
        at_.Sort();
        List<Row> last = null;
        var wall = RookeryFacePaint.Cliff(s0);
        for (int i = 0; i < at_.Count; i++)
        {
            float s = at_[i], before = i == 0 ? s : (s + at_[i - 1]) * 0.5f;
            var rows = Column(s, fine, rooms);
            if (last != null)
                for (int j = 1; j < rows.Count; j++)
                {
                    Row a = last[j - 1], b = rows[j - 1], c = rows[j], d = last[j];
                    float y = (a.y + b.y + c.y + d.y) * 0.25f;
                    bool floor = a.floor && c.floor && a.ledge == c.ledge, open = false;
                    if (!floor) foreach (var room in rooms) open |= room.Open(before, y);
                    if (open) continue;
                    if (floor) Plain(g, a.at, b.at, c.at, d.at, Floor(before, a.ledge, j, rows));
                    else if (a.top && c.top && y > RookeryCliff.Lip(before)) Plain(g, a.at, b.at, c.at, d.at, Turf);
                    else if (fine && Touched(before, y))
                    {
                        Vector2 Close(Row o, float along) => new(along / RockPaint.BedAcross, o.y / RockPaint.BedHigh);
                        Laid(g, a.at, b.at, c.at, d.at, CityLooks.CliffRock, Close(a, at_[i - 1]), Close(b, s), Close(c, s), Close(d, at_[i - 1]));
                    }
                    else Laid(g, a.at, b.at, c.at, d.at, CityLooks.BirdRock, wall.Uv(at_[i - 1], a.y), wall.Uv(s, b.y), wall.Uv(s, c.y), wall.Uv(at_[i - 1], d.y));
                }
            last = rows;
        }
    }

    static void Plain(Grown g, Vector3 a, Vector3 b, Vector3 c, Vector3 d, string look)
    {
        g.Facet(a, c, b, look);
        g.Facet(a, d, c, look);
    }

    static void Laid(Grown g, Vector3 a, Vector3 b, Vector3 c, Vector3 d, string look, Vector2 ua, Vector2 ub, Vector2 uc, Vector2 ud)
    {
        var skin = g.Of(look);
        foreach (var (p, q, o, up, uq, uo) in new[] { (a, c, b, ua, uc, ub), (a, d, c, ua, ud, uc) })
        {
            var n = g.turn * Vector3.Cross(q - p, o - p);
            if (n.sqrMagnitude < 1e-10f) continue;
            foreach (var (at, uv) in new[] { (p, up), (q, uq), (o, uo) })
            {
                skin.triangles.Add(skin.vertices.Count);
                GrownSkin.Lay(skin.uvs, skin.vertices.Count, uv);
                skin.vertices.Add(g.at + g.turn * at);
                skin.normals.Add(n.normalized);
            }
        }
    }

    static Vector3 Broad(float s, float y)
    {
        float back = 3f * Gully(s, y) + 1.6f * (0.5f - U(Mathf.FloorToInt((s - 0.1f * y) / 9.5f), Mathf.FloorToInt(y / 17f), 8754)) * (1f - Lived(s, y)) * Mathf.Clamp01((y - 4f) / 6f);
        for (int i = 0; i < 3; i++)
        {
            int past = 0;
            while (past < RookeryCliff.Ledges && RookeryCliff.Level((CliffLedge)past, s) < y - 2f * i - 1.5f) past++;
            back += RookeryCliff.Back(s, y, past) / 3f;
        }
        back -= 0.8f * Smooth((y - 7f) / 4f) + 0.55f * RookeryCliff.Wide(CliffLedge.HallLedge, s) * Smooth((24f - Mathf.Abs(y - 46f)) / 20f);
        return RookeryCliff.At(s, back, y);
    }

    static Vector3 Facing(float s, float y) => Vector3.Cross(Broad(s, y + 3f) - Broad(s, y - 3f), Broad(s + 2.5f, y) - Broad(s - 2.5f, y)).normalized;

    static void Afar(Grown g, float s0, float s1, int parts)
    {
        var wall = RookeryFacePaint.Cliff(s0);
        var skin = g.Of(CityLooks.BirdRock);
        float[] ups = parts > 2 ? new[] { 0f, 0.1f, 0.24f, 0.38f, 0.55f, 0.72f, 0.88f, 1f } : new[] { 0f, 0.12f, 0.4f, 0.7f, 1f };
        int rows = ups.Length + 1, first = skin.vertices.Count;
        for (int i = 0; i <= parts; i++)
        {
            float s = Mathf.Lerp(s0, s1, i / (float)parts), lip = RookeryCliff.Lip(s);
            foreach (float up in ups)
            {
                float y = Mathf.Lerp(-4f, lip, up);
                Point(Broad(s, y), Facing(s, Mathf.Min(y, lip - 4f)), wall.Uv(s, y));
            }
            Point(Broad(s, lip) + new Vector3(RookeryCliff.Into(s).x * 9f, 1.4f, RookeryCliff.Into(s).y * 9f), Vector3.up, wall.Uv(s, lip + 1.4f));
        }
        for (int i = 0; i < parts; i++)
            for (int j = 0; j + 1 < rows; j++) Quad(skin, first + i * rows + j, first + (i + 1) * rows + j);

        void Point(Vector3 at, Vector3 n, Vector2 uv)
        {
            GrownSkin.Lay(skin.uvs, skin.vertices.Count, uv);
            skin.vertices.Add(g.at + at);
            skin.normals.Add(n);
        }
    }

    static void Quad(GrownSkin skin, int a, int b)
    {
        foreach (int v in new[] { a, b + 1, b, a, a + 1, b + 1 }) skin.triangles.Add(v);
    }

    static string Floor(float s, CliffLedge ledge, int j, List<Row> rows)
    {
        int k = 0;
        for (int i = j; i > 0 && rows[i - 1].floor && rows[i - 1].ledge == ledge; i--) k++;
        float worn = N(s / 2.4f, k * 0.7f, 8771);
        if (RookeryCliff.Wide(ledge, s) < 0.3f) return Bare;
        return worn < -0.4f ? Deep : Bare;
    }

    const float Apart = 0.62f, SeatHigh = 0.94f;

    static float Between(int k, int b, int beds, float s)
    {
        float from = k == 0 ? RookeryCliff.Deepest : RookeryCliff.Level((CliffLedge)(k - 1), s), to = k < RookeryCliff.Ledges ? RookeryCliff.Level((CliffLedge)k, s) : RookeryCliff.Lip(s);
        return Mathf.Lerp(from, to, Cutting(k, b, beds, s));
    }

    static float Crowd(int k, int b, int beds, float s, float ledge)
    {
        float y0 = Between(k, b, beds, s), high = Between(k, b + 1, beds, s) - y0, y = y0 + high * SeatHigh, to = Between(k, beds, beds, s);
        if (high < 0.75f || y < 8.5f || k < RookeryCliff.Ledges && y > to - 0.7f || y > to - 2.2f || ledge < 0.3f) return 0f;
        return Mathf.Clamp01(Birds(s, y) * (0.45f + 0.9f * U(Mathf.RoundToInt(s / Apart) / 7, Id(k, b, beds), 8781)));
    }

    static float LedgeOf(int k, int b, int beds, float s)
    {
        float mid = (Between(k, b, beds, s) + Between(k, b + 1, beds, s)) * 0.5f;
        return LedgeOut(s, mid, Id(k, b, beds), Soft(k, b));
    }

    static IEnumerable<(float s, float y, float ledge, int k, int b, int bed, int n)> Seats(float s0, float s1, Func<float, float, float> kept, float share)
    {
        for (int k = 0; k <= RookeryCliff.Ledges; k++)
        {
            int beds = Beds(k, true);
            for (int b = 0; b < beds; b++)
                for (float s = s0 + 0.2f; s < s1; s += Apart)
                {
                    float y0 = Between(k, b, beds, s), high = Between(k, b + 1, beds, s) - y0, mid = y0 + high * 0.5f;
                    int bed = Id(k, b, beds), n = Mathf.RoundToInt(s / Apart);
                    float ledge = kept(s, mid) * LedgeOf(k, b, beds, s), crowd = Crowd(k, b, beds, s, ledge);
                    if (crowd <= 0f || U(n, bed, 8782) > crowd * share * 0.95f) continue;
                    yield return (s, y0 + high * SeatHigh, ledge, k, b, bed, n);
                }
        }
    }

    static float Share(float s) => RookeryCliff.Foot(s).x is > 150f and < 450f ? 1f : 0.45f;

    static void Perched(Grown g, float s0, float s1, List<Room> rooms, Func<Vector3, bool> peopled, float share)
    {
        foreach (var (s, y, ledge, k, b, bed, n) in Seats(s0, s1, (along, up) => Kept(along, up, rooms), share))
        {
            float from = Between(k, 0, 1, s), to = Between(k, 1, 1, s), y0 = Between(k, b, Beds(k, true), s), high = (y - y0) / SeatHigh;
            float edge = Mathf.Min(y0 - from, to - y0 - high), back = RookeryCliff.Back(s, y, k) - Proud(s, y, bed, edge + 0.07f * high, Soft(k, b), rooms) - ledge * (0.45f + 0.35f * U(n, bed, 8783));
            var at = RookeryCliff.At(s, back, y - 0.03f);
            if (peopled(at)) continue;
            var out_ = -RookeryCliff.Into(s);
            RookeryBirds.Standing(g, at, Mathf.Atan2(out_.x, out_.y) * Mathf.Rad2Deg + 150f * (U(n, bed, 8784) - 0.5f), 0.78f + 0.22f * U(n, bed, 8785), n * 31 + bed, U(n, bed, 8786) < 0.3f);
        }
    }

    static readonly CliffLedge[] stairs = { CliffLedge.FirstFlight, CliffLedge.SecondFlight, CliffLedge.ThirdFlight, CliffLedge.FourthFlight, CliffLedge.FifthFlight, CliffLedge.CountStair };

    static float Cheek(float s, float y)
    {
        foreach (var k in stairs)
            if (y - RookeryCliff.Level(k, s) is > -0.1f and < 1f && RookeryCliff.Wide(k, s) > 1.6f) return 1f;
        return 0f;
    }

    public static RookeryWall Wall(int stretch, int band, float left, float across)
    {
        float s0 = stretch * Stretch, s1 = StretchTo(stretch);
        var of = new List<(int k, int b, int beds)>();
        for (int k = 0; k <= RookeryCliff.Ledges; k++)
            for (int b = 0; b < Beds(k, true); b++) of.Add((k, b, Beds(k, true)));
        (float, float, float, float) Of(float s, int i)
        {
            if (i == of.Count) return (RookeryCliff.Lip(s), 0f, 0f, 0f);
            var (k, b, beds) = of[i];
            float crowd = 0f;
            for (int a = -1; a <= 1; a++) crowd += Crowd(k, b, beds, s + 1.1f * a, LedgeOf(k, b, beds, s + 1.1f * a)) / 3f;
            return (Between(k, b, beds, s), crowd, Soft(k, b), LedgeOf(k, b, beds, s));
        }
        var seats = new List<Vector2>();
        foreach (var seat in Seats(s0, s1, (_, _) => 1f, Share((s0 + s1) * 0.5f))) seats.Add(new Vector2(seat.s, seat.y));
        return new RookeryWall(band, left, across, s0, s1, of.Count, Of, Gully, Lived, Birds, s => 5f + 2.4f * N(s / 5.5f, 0.3f, 8743), RookeryCliff.Lip, seats, RookeryLanding.Plan.rooms.FindAll(o => o.to > s0 && o.from < s1), s1 > RookeryCliff.FlightFrom - 3f && s0 < RookeryCliff.AlongAt(380f) || s1 > RookeryCliff.AlongAt(183f) && s0 < RookeryCliff.AlongAt(207f) ? Cheek : null);
    }

    public static RookeryWall StackWall(int stack, int band, float left, float across)
    {
        var t = RookeryShelf.Stacks[stack];
        float round = 2f * Mathf.PI * t.round;
        int beds = Courses(t);
        (float, float, float, float) Of(float s, int b)
        {
            float y = Mathf.Lerp(-5f, t.high, b / (float)beds), a = Mathf.Repeat(s / t.round, 2f * Mathf.PI);
            if (b == beds) return (y, 1f, 0f, 0f);
            return (y, StackLedge(t, a, b) < 0.45f ? 0f : Smooth((y - 5f) / 6f) * Mathf.Clamp01(0.35f + 0.7f * U(Mathf.FloorToInt(a * 3f), b, 8797) + 0.5f * y / t.high), U(b, stack, 8768) < 0.35f ? 0.35f : 0f, 0.45f * StackLedge(t, a, b));
        }
        var seats = new List<Vector2>();
        foreach (var (a, y, _) in StackSeats(t)) seats.Add(new Vector2((a < North ? a + 2f * Mathf.PI : a) * t.round, y));
        return new RookeryWall(band, left, across, North * t.round, North * t.round + round, beds, Of, (_, _) => 0f, (_, _) => 0f, (_, y) => Smooth((y - 6f) / 10f), s => 3.4f + 2f * N(s / 3f, 0.7f, 8769), _ => 999f, seats);
    }

    const float North = 0.5f * Mathf.PI;

    static int Courses(RookeryShelf.Stack t) => Mathf.Max(3, Mathf.RoundToInt((t.high + 5f) / Bed));

    static IEnumerable<(float a, float y, (int i, int b) of)> StackSeats(RookeryShelf.Stack t)
    {
        int courses = Courses(t);
        for (int b = 0; b < courses; b++)
        {
            float y = Mathf.Lerp(-5f, t.high, (b + 0.95f) / courses);
            if (y < 5f) continue;
            int seats = Mathf.RoundToInt(2f * Mathf.PI * t.RoundAt(y, 0.5f) / 0.7f);
            for (int i = 0; i < seats; i++)
            {
                float a = 2f * Mathf.PI * (i + 0.6f * U(i, b, 8795)) / seats;
                if (Mathf.Sin(a) > 0.45f || U(i, b + 40 * t.number, 8796) > 0.62f * (0.5f + 0.8f * U(i / 6, b, 8797)) || StackLedge(t, a, b) < 0.45f) continue;
                yield return (a, y, (i, b));
            }
        }
    }

    static KitRecipe Stack(RookeryShelf.Stack t)
    {
        var r = new KitRecipe(RookeryLandingKit.Id, "a stack", BuildingRole.Street, true, 1f, 1f, t.number) { soft = true };
        var g = new Grown(r) { at = new Vector3(-t.at.x, 0f, -t.at.y) };
        float round = 2f * Mathf.PI;
        var wall = RookeryFacePaint.Stack(Array.FindIndex(RookeryShelf.Stacks, o => o.number == t.number));
        foreach (bool fine in new[] { true, false })
        {
            g.shown = fine ? GrownShown.Whole : GrownShown.Plain;
            int sides = Mathf.Clamp(Mathf.RoundToInt(t.round * (fine ? 6f : 2f)), 12, 110), beds = fine ? Courses(t) : Mathf.Max(3, Mathf.RoundToInt((t.high + 5f) / 3f));
            Vector3[] before = null;
            float under = 0f;
            for (int b = 0; b < beds; b++)
                foreach (var (v, out_) in new[] { (0f, 0f), (0.7f, 0.08f), (0.8f, 1f), (0.95f, 0.95f) })
                {
                    float y = Mathf.Lerp(-5f, t.high, (b + v) / beds);
                    var ring = new Vector3[sides];
                    for (int i = 0; i < sides; i++) ring[i] = OnStack(t, y, Mathf.Repeat(North + round * i / sides, round), b, out_);
                    if (before != null)
                        for (int i = 0; i < sides; i++)
                        {
                            int e = (i + 1) % sides;
                            float s0 = t.round * (North + round * i / sides), s1 = s0 + t.round * round / sides;
                            Laid(g, before[i], before[e], ring[e], ring[i], CityLooks.BirdRock, wall.Uv(s0, under), wall.Uv(s1, under), wall.Uv(s1, y), wall.Uv(s0, y));
                        }
                    (before, under) = (ring, y);
                }
            for (int i = 0; i < sides; i++) g.Facet(before[i], t.On(t.high + 0.5f, 0f, -t.RoundAt(t.high, 0f)), before[(i + 1) % sides], White);
        }
        r.afar = new KitRecipe(RookeryLandingKit.Id, "a stack", BuildingRole.Street, true, 1f, 1f, t.number);
        var far = new Grown(r.afar) { at = g.at };
        var skin = far.Of(CityLooks.BirdRock);
        int round_ = t.high > 40f ? 18 : 8, rows = t.high > 40f ? 9 : 3;
        for (int i = 0; i <= round_; i++)
            for (int j = 0; j <= rows; j++)
            {
                float a = North + round * i / round_, y = Mathf.Lerp(-4f, t.high, j / (float)rows);
                GrownSkin.Lay(skin.uvs, skin.vertices.Count, wall.Uv(a * t.round, y));
                skin.vertices.Add(far.at + OnStack(t, y, Mathf.Repeat(a, round), j * 3, 0f));
                skin.normals.Add(Vector3.Cross(t.On(y + 3f, a) - t.On(y - 3f, a), t.On(y, a + 0.2f) - t.On(y, a - 0.2f)).normalized);
            }
        for (int i = 0; i < round_; i++)
        {
            for (int j = 0; j < rows; j++) Quad(skin, i * (rows + 1) + j, (i + 1) * (rows + 1) + j);
            skin.triangles.AddRange(new[] { i * (rows + 1) + rows, rows, (i + 1) * (rows + 1) + rows });
        }
        g.shown = GrownShown.Always;
        foreach (var (a, y, (i, b)) in StackSeats(t))
            RookeryBirds.Standing(g, OnStack(t, y, a, b, 0.5f) - Vector3.up * 0.04f, 90f - a * Mathf.Rad2Deg + 120f * (U(i, b, 8798) - 0.5f), 0.8f + 0.25f * U(i, b, 8799), i * 7 + b);
        return r;
    }

    static float StackLedge(RookeryShelf.Stack t, float a, int bed) => U(Mathf.FloorToInt(a * t.round / 4.4f + 2f * U(bed, 2, 8801)), bed + 60 * t.number, 8802) < 0.7f ? 0.75f : 0.15f;

    static Vector3 OnStack(RookeryShelf.Stack t, float y, float a, int bed, float out_)
    {
        float s = a * t.round, less = Mathf.Clamp01(t.round / 9f);
        return t.On(y, a, less * (1.5f * (U(Mathf.FloorToInt(s / 3.2f + 0.1f * y), bed / 2, 8803) - 0.5f) + 1.6f * (U(Mathf.FloorToInt(s / 9f), bed / 7, 8804) - 0.5f)) + out_ * less * StackLedge(t, a, bed));
    }
}
