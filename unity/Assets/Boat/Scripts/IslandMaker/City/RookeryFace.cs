using System;
using System.Collections.Generic;
using UnityEngine;

// The rookery landing's drawn cliff, as building kit recipes laid over its ground's height map (RookeryCliff is the one shape both are worked from): the face in stretches of its length, flat facets of bedded rock with black basalt columns at the foot, white where the birds have it, scraped bare and buff where people live and dig the guano, turf hung over the top; the floors of the galleries and stair ledges, open where a house's room goes in; the white stacks off the prow; and the birds, by the rule that they stand on any ledge of the white rock no one can walk to. A stretch is drawn whole near and coarser plain.
public static class RookeryFace
{
    const string White = "rookery.guano", Streak = CityLooks.CliffStreak, Bare = CityLooks.CliffBare, Deep = CityLooks.CliffDeep, Black = "rookery.basalt", Turf = CityLooks.CliffTurf, Straw = "rookery.tussock";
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
        float x = RookeryCliff.Foot(s).x;
        most = Mathf.Max(most, 0.92f * Smooth((s - RookeryCliff.FlightFrom + 2.5f + 3f * N(y / 4f, 4f, 8747)) / 2f) * Smooth((RookeryCliff.FlightTo + 2.5f - s + 3f * N(y / 4f, 8f, 8748)) / 2f) * Smooth((49f + 3f * N(s / 4f, 6f, 8749) - y) / 2f) * Smooth((y - 2f) / 2f));
        most = Mathf.Max(most, 0.9f * Smooth((x - 184f) / 2f) * Smooth((204f - x) / 2f) * Smooth((21f - y) / 2f) * Smooth((y - 1.5f) / 2f));
        most = Mathf.Max(most, Smooth((x - 197f) / 5f) * Smooth((294f - x) / 5f) * Smooth((8.5f - y) / 2f));
        return Mathf.Max(most, Smooth((x - 377f) / 4f) * Smooth((412f - x) / 4f) * Smooth((y - 44f) / 1.5f) * Smooth((63f - y) / 2f));
    }

    static float Birds(float s, float y)
    {
        float height = Smooth((y - 9f) / 5f), broad = 0.5f + 0.9f * N(s / 17f, y / 11f, 8731);
        return Mathf.Clamp01(broad * height * 1.35f) * (1f - Lived(s, y));
    }

    static string LookAt(float s, float y, bool top, bool under, int i, int j)
    {
        float ragged = N(s / 2.6f, y / 1.7f, 8741), run = N(s / 1.5f, y / 16f, 8742), broad = N(s / 8f, y / 6f, 8746), lip = RookeryCliff.Lip(s), foot = 5f + 2.4f * N(s / 5.5f, 0.3f, 8743) + 0.8f * ragged;
        if (y > lip - 1.1f + 0.9f * run) return U(i, j, 8744) < 0.35f ? Straw : Turf;
        if (y > lip - 4f + 4f * N(s / 4f, 2f, 8745)) return top ? Straw : run > 0f ? Turf : Bare;
        if (y < foot) return y < 2f ? Black : ragged + 0.6f * run > 0.62f && y > 3.4f ? Streak : Black;
        float lived = Lived(s, y), birds = Birds(s, y), gully = Gully(s, y);
        if (gully > 0.55f) return top ? Turf : Deep;
        if (under) return lived > 0.4f ? Deep : birds > 0.35f ? Bare : Deep;
        if (lived > 0.4f + 0.2f * ragged) return run > 0.7f && ragged > 0f ? Streak : broad < -0.05f ? Deep : Bare;
        float white = birds + 0.35f * run + 0.5f * broad;
        if (top) return white > 0f ? White : Streak;
        return white > 0.4f ? White : white > 0.08f ? Streak : broad < -0.45f ? Deep : Bare;
    }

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

    public static float LedgeOut(float s, float y, int bed)
    {
        int cell = Mathf.FloorToInt(s / 4.6f + 2f * U(bed, 3, 8761));
        float has = U(cell, bed, 8762) < 0.2f + 0.72f * Birds(s, y) ? 1f - 0.85f * Bluff(s, y) : 0.08f;
        return has * (0.35f + 0.5f * U(cell, bed, 8763)) * (1f - Lived(s, y)) * (1f - ByTheStair(s, y));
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

    static float Proud(float s, float y, int bed, float edge, List<Room> rooms)
    {
        float x = RookeryCliff.Foot(s).x, stair = Mathf.Max(RookeryCliff.FlightFrom - 0.5f - s, s - RookeryCliff.FlightTo - 0.5f);
        float calm = Kept(s, y, rooms) * Mathf.Lerp(0.25f, 1f, Smooth(stair / 2f)) * Smooth(edge / 0.7f);
        float columns = Smooth((6f - y) / 2.5f) * Columns(s, y, 5.4f + 2f * N(s / 6f, 9f, 8758)) * (x > 197f && x < 292f ? 0.45f : 1f);
        float proud = calm * (Blocky(s, y, bed) * Mathf.Clamp01((y - 2f) / 4f) + columns - 2.6f * Gully(s, y));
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
                float y0 = Mathf.Lerp(from, to, Cutting(k, b, beds, s)), y1 = Mathf.Lerp(from, to, Cutting(k, b + 1, beds, s)), high = y1 - y0, mid = (y0 + y1) * 0.5f;
                int bed = Mathf.FloorToInt(mid / Bed);
                float edge = k == 0 || k == RookeryCliff.Ledges ? 9f : Mathf.Min(y0 - from, to - y1), ledge = Kept(s, mid, rooms) * LedgeOut(s, mid, bed) * Mathf.Clamp01((y1 - 7f) / 3f) * Mathf.Clamp01(high / 0.8f) * (b == beds - 1 && k < RookeryCliff.Ledges ? 0f : 1f);
                void Add(float t, float out_, bool top, bool under)
                {
                    float y = y0 + high * t;
                    float back = RookeryCliff.Back(s, y, k) - Proud(s, y, bed, edge + high * Mathf.Min(t, 1f - t), rooms) - out_;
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

    public static IEnumerable<(KitRecipe recipe, Vector3 corner)> Pieces(List<Room> rooms, Func<Vector3, bool> peopled)
    {
        for (float s0 = 0f; s0 < RookeryCliff.Length - 1f; s0 += Stretch)
        {
            float s1 = Mathf.Min(RookeryCliff.Length, s0 + Stretch), x = RookeryCliff.Foot((s0 + s1) * 0.5f).x;
            var r = new KitRecipe(RookeryLandingKit.Id, "the cliff", BuildingRole.Street, true, 1f, 1f, Mathf.RoundToInt(s0));
            var foot = RookeryCliff.At((s0 + s1) * 0.5f, 0f, 0f);
            var near = rooms.FindAll(o => o.to > s0 - 3f && o.from < s1 + 3f);
            bool lived = x > 150f && x < 450f;
            foreach (bool fine in new[] { true, false }) Sheet(new Grown(r) { shown = fine ? GrownShown.Whole : GrownShown.Plain, at = -foot }, s0, s1, fine ? lived ? 0.6f : 1.2f : lived ? 1.8f : 3f, fine && lived, near);
            Perched(new Grown(r) { at = -foot }, s0, s1, near, peopled, lived ? 1f : 0.45f);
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
                    int at = Mathf.RoundToInt(before / step);
                    string look = floor ? Floor(before, a.ledge, j, rows, at) : LookAt(before, y, a.top && d.top, a.y < d.y && !a.top && d.top == false && c.under == false && a.under, at, j);
                    float before_ = at_[i - 1], u0 = before_ / RockPaint.BedAcross, u1 = s / RockPaint.BedAcross;
                    Vector2 Place(Row o, float u) => new(u, (o.y + (o.at.z - a.at.z) * (floor ? 1f : 0f)) / RockPaint.BedHigh);
                    Bedded(g, a.at, b.at, c.at, d.at, look, Place(a, u0), Place(b, u1), Place(c, u1), Place(d, u0));
                }
            last = rows;
        }
    }

    static string Rock(string look) => look switch { White => CityLooks.BedsWhite, Streak => CityLooks.BedsStreak, Bare => CityLooks.BedsBare, Deep => CityLooks.BedsDeep, _ => null };

    static void Bedded(Grown g, Vector3 a, Vector3 b, Vector3 c, Vector3 d, string look, Vector2 ua, Vector2 ub, Vector2 uc, Vector2 ud)
    {
        if (Rock(look) is not { } rock)
        {
            g.Facet(a, c, b, look);
            g.Facet(a, d, c, look);
            return;
        }
        var skin = g.Of(rock);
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

    static string Floor(float s, CliffLedge ledge, int j, List<Row> rows, int at)
    {
        int k = 0;
        for (int i = j; i > 0 && rows[i - 1].floor && rows[i - 1].ledge == ledge; i--) k++;
        float worn = N(s / 2.4f, k * 0.7f, 8771);
        if (RookeryCliff.Wide(ledge, s) < 0.3f) return Bare;
        return k == 1 && worn > 0.45f ? Streak : worn < -0.4f ? Deep : Bare;
    }

    static void Perched(Grown g, float s0, float s1, List<Room> rooms, Func<Vector3, bool> peopled, float share)
    {
        for (int k = 0; k <= RookeryCliff.Ledges; k++)
        {
            int beds = Beds(k, true);
            for (int b = 0; b < beds; b++)
                for (float s = s0 + 0.2f; s < s1; s += 0.62f)
                {
                    float from = k == 0 ? RookeryCliff.Deepest : RookeryCliff.Level((CliffLedge)(k - 1), s), to = k < RookeryCliff.Ledges ? RookeryCliff.Level((CliffLedge)k, s) : RookeryCliff.Lip(s), y0 = Mathf.Lerp(from, to, Cutting(k, b, beds, s)), high = Mathf.Lerp(from, to, Cutting(k, b + 1, beds, s)) - y0, y = y0 + high * 0.94f, mid = y0 + high * 0.5f;
                    if (high < 0.75f || y < 8.5f || y > to - 0.7f && k < RookeryCliff.Ledges || y > to - 2.2f) continue;
                    int bed = Mathf.FloorToInt(mid / Bed), n = Mathf.RoundToInt(s / 0.62f);
                    float ledge = Kept(s, mid, rooms) * LedgeOut(s, mid, bed), crowd = Birds(s, y) * (0.35f + 0.9f * U(n / 7, bed, 8781));
                    if (ledge < 0.3f || U(n, bed, 8782) > crowd * share * 0.95f) continue;
                    float edge = Mathf.Min(y0 - from, to - y0 - high), back = RookeryCliff.Back(s, y, k) - Proud(s, y, bed, edge + 0.07f * high, rooms) - ledge * (0.45f + 0.35f * U(n, bed, 8783));
                    var at = RookeryCliff.At(s, back, y - 0.03f);
                    if (peopled(at)) continue;
                    var out_ = -RookeryCliff.Into(s);
                    RookeryBirds.Standing(g, at, Mathf.Atan2(out_.x, out_.y) * Mathf.Rad2Deg + 150f * (U(n, bed, 8784) - 0.5f), 0.78f + 0.22f * U(n, bed, 8785), n * 31 + bed, U(n, bed, 8786) < 0.3f);
                }
        }
    }

    static KitRecipe Stack(RookeryShelf.Stack t)
    {
        var r = new KitRecipe(RookeryLandingKit.Id, "a stack", BuildingRole.Street, true, 1f, 1f, t.number) { soft = true };
        var g = new Grown(r) { at = new Vector3(-t.at.x, 0f, -t.at.y) };
        float round = 2f * Mathf.PI;
        foreach (bool fine in new[] { true, false })
        {
            g.shown = fine ? GrownShown.Whole : GrownShown.Plain;
            int sides = Mathf.Clamp(Mathf.RoundToInt(t.round * (fine ? 6f : 2f)), 12, 110), beds = Mathf.Max(3, Mathf.RoundToInt((t.high + 5f) / (fine ? Bed : 3f)));
            Vector3[] before = null;
            for (int b = 0; b < beds; b++)
                foreach (var (v, out_) in new[] { (0f, 0f), (0.7f, 0.08f), (0.8f, 1f), (0.95f, 0.95f) })
                {
                    float y = Mathf.Lerp(-5f, t.high, (b + v) / beds);
                    var ring = new Vector3[sides];
                    for (int i = 0; i < sides; i++) ring[i] = OnStack(t, y, round * i / sides, b, out_);
                    if (before != null)
                        for (int i = 0; i < sides; i++)
                        {
                            int e = (i + 1) % sides;
                            float s = t.round * round * i / sides, run = N(s / 0.9f + 50f * t.number, y / 14f, 8791), rag = N(s / 2.2f, y / 1.5f + 9f * t.number, 8792);
                            string look = y < 3.4f + 2.2f * rag ? Black : v == 0.8f ? Bare : t.high < 20f && run + rag < 0.1f ? Bare : run + 0.3f * rag > -0.42f ? White : Streak;
                            float u0 = s / RockPaint.BedAcross, u1 = u0 + t.round * round / sides / RockPaint.BedAcross;
                            Bedded(g, before[i], ring[e], ring[i], ring[i], look, new Vector2(u0, before[i].y / RockPaint.BedHigh), new Vector2(u1, y / RockPaint.BedHigh), new Vector2(u0, y / RockPaint.BedHigh), new Vector2(u0, y / RockPaint.BedHigh));
                            Bedded(g, before[i], before[e], ring[e], ring[e], look, new Vector2(u0, before[i].y / RockPaint.BedHigh), new Vector2(u1, before[i].y / RockPaint.BedHigh), new Vector2(u1, y / RockPaint.BedHigh), new Vector2(u1, y / RockPaint.BedHigh));
                        }
                    before = ring;
                }
            for (int i = 0; i < sides; i++) g.Facet(before[i], t.On(t.high + 0.5f, 0f, -t.RoundAt(t.high, 0f)), before[(i + 1) % sides], White);
        }
        g.shown = GrownShown.Always;
        int courses = Mathf.Max(3, Mathf.RoundToInt((t.high + 5f) / Bed));
        for (int b = 0; b < courses; b++)
        {
            float y = Mathf.Lerp(-5f, t.high, (b + 0.95f) / courses);
            if (y < 5f) continue;
            int seats = Mathf.RoundToInt(round * t.RoundAt(y, 0.5f) / 0.7f);
            for (int i = 0; i < seats; i++)
            {
                float a = round * (i + 0.6f * U(i, b, 8795)) / seats;
                if (Mathf.Sin(a) > 0.45f || U(i, b + 40 * t.number, 8796) > 0.62f * (0.5f + 0.8f * U(i / 6, b, 8797)) || StackLedge(t, a, b) < 0.45f) continue;
                RookeryBirds.Standing(g, OnStack(t, y, a, b, 0.5f) - Vector3.up * 0.04f, 90f - a * Mathf.Rad2Deg + 120f * (U(i, b, 8798) - 0.5f), 0.8f + 0.25f * U(i, b, 8799), i * 7 + b);
            }
        }
        return r;
    }

    static float StackLedge(RookeryShelf.Stack t, float a, int bed) => U(Mathf.FloorToInt(a * t.round / 4.4f + 2f * U(bed, 2, 8801)), bed + 60 * t.number, 8802) < 0.7f ? 0.75f : 0.15f;

    static Vector3 OnStack(RookeryShelf.Stack t, float y, float a, int bed, float out_)
    {
        float s = a * t.round, less = Mathf.Clamp01(t.round / 9f);
        return t.On(y, a, less * (1.5f * (U(Mathf.FloorToInt(s / 3.2f + 0.1f * y), bed / 2, 8803) - 0.5f) + 1.6f * (U(Mathf.FloorToInt(s / 9f), bed / 7, 8804) - 0.5f)) + out_ * less * StackLedge(t, a, bed));
    }
}
