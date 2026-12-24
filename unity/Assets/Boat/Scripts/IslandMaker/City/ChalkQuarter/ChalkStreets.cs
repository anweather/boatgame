using System.Linq;
using UnityEngine;
using static ChalkOutdoors;

// The chalk quarter's streets: their kerbs, flint cobbles, steps and garden walls, the Bourne in its stone channel, lamps on posts, doorsteps, and long dyed cloths drying across the way.
public static class ChalkStreets
{
    static void Post(ChalkLaid l, Vector2 at, float turn, float high = 2.9f, float size = 1.25f)
    {
        l.Piece("cresset post", l.On(at), turn, r =>
        {
            r.Box(Sarsen, new Vector3(-0.2f, -0.3f, -0.2f), new Vector3(0.2f, 0.28f, 0.2f));
            r.Box(White, new Vector3(-0.11f, 0.28f, -0.11f), new Vector3(0.11f, 1.15f, 0.11f));
            ChalkParts.Bar(r, Dark, new Vector3(0f, 1.1f, 0f), new Vector3(0f, high, 0f), 0.13f, SolidShape.Box);
            ChalkParts.Bar(r, Dark, new Vector3(0f, high - 0.12f, 0f), new Vector3(0f, high - 0.12f, -0.72f), 0.09f, SolidShape.Box);
            ChalkParts.Bar(r, Dark, new Vector3(0f, high - 0.6f, 0f), new Vector3(0f, high - 0.14f, -0.45f), 0.07f, SolidShape.Box);
            r.Add(SolidShape.Pyramid, Straw, new Vector3(0f, high + 0.14f, -0.2f), new Vector3(0.62f, 0.4f, 1.3f), Quaternion.identity);
            ChalkParts.Lamp(r, new Vector3(0f, high - 0.14f, -0.6f), 0.36f, size);
        });
    }

    public static void Lamps(ChalkLaid l)
    {
        void Along(string name, float every, float from, float past)
        {
            var w = l.plan.Way(name);
            int k = 0;
            for (float s = from; s < w.Length - 2f; s += every, k++)
            {
                int side = k % 2 == 0 ? 1 : -1;
                for (int tries = 0; tries < 10; tries++)
                {
                    var (at, along, _) = w.At(s + 0.8f * (tries / 2) * (tries % 2 == 0 ? 1f : -1f));
                    var n = new Vector2(-along.y, along.x) * side;
                    var p = at + n * (w.half + past);
                    if (!l.Free(p, 0.28f, w) || l.plan.buildings.Any(b => DoorOff(b.building, p) < 1.1f)) continue;
                    Post(l, p, Mathf.Atan2(n.x, n.y) * Mathf.Rad2Deg);
                    break;
                }
            }
        }
        Along(ChalkQuarter.Fleece, 12f, 12f, -0.05f);
        Along(ChalkQuarter.Climb, 12f, 5f, -0.05f);
        Along(ChalkQuarter.Cloth, 17f, 6f, 0.1f);
        Along(ChalkQuarter.Rows, 15f, 7f, 0.1f);
        Along(ChalkQuarter.YardLane, 15f, 8f, 0.2f);
        Along(ChalkQuarter.Fishers, 18f, 9f, 0.1f);
        Along(ChalkQuarter.GreenLane, 20f, 14f, 0.15f);
        Along(ChalkQuarter.CutStair, 13f, 6f, 0.1f);
        Along(ChalkQuarter.Brow, 25f, 12f, 0.2f);
        Along(ChalkQuarter.Watch, 25f, 14f, 0.2f);
        Along(ChalkQuarter.GateLane, 15f, 8f, 0.1f);
        foreach (float x in new[] { 270.6f, 286f, 303.5f, 320f, 332.6f }) Post(l, new Vector2(x, 214.7f), 180f, 3.1f, 1.4f);
        foreach (float a in new[] { 20f, 120f, 170f, 225f, 305f }) { var s = l.plan.Square(ChalkQuarter.MarketHill); var p = s.Edge(a, -1.3f); var d = p - s.at; Post(l, p, Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg, 3.1f, 1.4f); }
        foreach (float a in new[] { 20f, 150f, 200f, 300f }) { var s = l.plan.Square(ChalkQuarter.HallYard); var p = s.Edge(a, -0.8f); var d = p - s.at; Post(l, p, Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg, 3.1f, 1.4f); }
    }

    public static float DoorOff(SettlementBuilding b, Vector2 p)
    {
        var r = SettlementKinds.Make(b, CottageDress.Below(b, ChalkQuarter.HeightAt));
        float x = b.mirrored ? b.wide - r.doors[0].at.x : r.doors[0].at.x, half = r.doors[0].wide * 0.5f;
        var c = CottageDress.World(b, new Vector3(x, 0f, 0f));
        var q = new Vector2(c.x, c.z) + b.front * 0.8f;
        return Mathf.Max(0f, Vector2.Distance(p, q) - half);
    }

    public static void Street(ChalkLaid l, ChalkWay w)
    {
        bool main = w.rank == ChalkRank.Main, stepped = w.rank is ChalkRank.Lane or ChalkRank.Stair or ChalkRank.Path;
        if (stepped) Steps(l, w);
        if (w.rank is ChalkRank.Quay or ChalkRank.Path) return;
        if (w.rank != ChalkRank.Stair) Walls(l, w);
        if (w.rank == ChalkRank.Stair) return;
        const float part = 6f;
        for (float s0 = 1f; s0 < w.Length - 1f; s0 += part)
        {
            float from = s0, to = Mathf.Min(w.Length - 0.5f, s0 + part);
            var origin = l.On(w.At(from).at);
            int salt = Mathf.RoundToInt(from * 7f + w.half * 100f);
            l.Piece("paving", origin, 0f, r =>
            {
                int rows = Mathf.RoundToInt((to - from) / 0.42f);
                for (int j = 0; j < rows; j++)
                {
                    float s = Mathf.Lerp(from, to, (j + 0.5f) / rows);
                    var (at, along, _) = w.At(s);
                    if (l.plan.squares.Any(q => q.Off(at) < 0.3f)) continue;
                    var n = new Vector2(-along.y, along.x);
                    int across = main ? 11 : w.half > 1.5f ? 6 : 3;
                    for (int i = 0; i < across; i++)
                    {
                        int k = salt + j * 13 + i;
                        if (U(k, 9001) > (main ? 0.5f : 0.3f)) continue;
                        float o = Mathf.Lerp(-w.half + 0.35f, w.half - 0.35f, (i + U(k, 9002)) / across), size = 0.09f + 0.11f * U(k, 9003);
                        Flat(r, l, origin, at + n * o + along * (U(k, 9004) - 0.5f) * 0.4f, along, size, size * (0.7f + 0.5f * U(k, 9005)), U(k, 9006) < 0.3f ? Flint : U(k, 9006) < 0.72f ? Sarsen : ChalkParts.OldLime, 0.022f);
                    }
                    if (w.rank == ChalkRank.Main && j % 2 == 0)
                        foreach (int e in new[] { -1, 1 })
                        {
                            var p = at + n * e * (w.half + 0.02f);
                            var q = l.On(p) - origin;
                            r.Add(SolidShape.Box, U(salt + j + e, 9007) < 0.5f ? Sarsen : ChalkParts.OldLime, q + Vector3.up * 0.02f, new Vector3(0.24f, 0.2f, 0.9f), Quaternion.Euler(-Mathf.Atan2(l.ground(at.x + along.x, at.y + along.y) - l.ground(at.x, at.y), 1f) * Mathf.Rad2Deg, Mathf.Atan2(along.x, along.y) * Mathf.Rad2Deg, 0f));
                        }
                }
            });
        }
    }

    static void Flat(KitRecipe r, ChalkLaid l, Vector3 origin, Vector2 at, Vector2 along, float a, float b, string look, float up)
    {
        var n = new Vector2(-along.y, along.x);
        Vector3 P(float u, float v) { var p = at + along * u * a + n * v * b; return l.On(p, up) - origin; }
        ChalkParts.Quad(r, look, P(-1f, -0.35f), P(1f, -0.45f), P(1f, 0.4f), P(-1f, 0.45f), Vector3.up, GrownShown.Whole);
        ChalkParts.Quad(r, look, P(-1f, -0.35f), P(-0.45f, -1f), P(0.5f, -0.9f), P(1f, -0.45f), Vector3.up, GrownShown.Whole);
        ChalkParts.Quad(r, look, P(-1f, 0.45f), P(-0.5f, 0.95f), P(0.45f, 1f), P(1f, 0.4f), Vector3.up, GrownShown.Whole);
    }

    static void Steps(ChalkLaid l, ChalkWay w)
    {
        float s = 0f, before = float.NaN, ended = 0f;
        const float rise = 0.17f, most = 0.24f, apart = 1.2f;
        while (s < w.Length - 0.5f)
        {
            var (at, along, level) = w.At(s);
            var ahead = w.At(s + 0.8f);
            float grade = (ahead.level - level) / 0.8f;
            if (Mathf.Abs(grade) < 0.15f || l.plan.squares.Any(q => q.Off(at) < 0.4f) || l.plan.ways.Any(o => o != w && o.rank < w.rank && o.Nearest(at, out _) < o.half + 0.3f))
            {
                s += 0.4f;
                if (s - ended > apart) before = float.NaN;
                continue;
            }
            float run = Mathf.Clamp(rise / Mathf.Abs(grade), 0.34f, 1.3f), from = s;
            int k = Mathf.RoundToInt(s * 3f);
            var edge0 = new Vector2(-along.y, along.x) * w.half;
            float stood = float.IsNaN(before) ? Mathf.Min(l.ground(at.x + edge0.x, at.y + edge0.y), Mathf.Min(l.ground(at.x, at.y), l.ground(at.x - edge0.x, at.y - edge0.y))) : before, treads = Mathf.Clamp(Mathf.Max(level, w.At(from + run).level) + 0.02f, stood - most, stood + most);
            before = treads;
            ended = from + run;
            l.Piece("step", l.On(at), 0f, r =>
            {
                var b = w.At(from + run);
                var mid = (at + b.at) * 0.5f;
                float top = treads, y0 = l.On(at).y;
                float half = w.half - (w.rank == ChalkRank.Path ? 0.1f : -0.08f);
                if (w.rank == ChalkRank.Path)
                {
                    var edge = grade > 0f ? at : b.at;
                    r.Add(SolidShape.Box, U(k, 9011) < 0.5f ? Oak : Dark, new Vector3(edge.x - at.x, top - 0.1f - y0, edge.y - at.y), new Vector3(half * 2f, 0.22f, 0.2f), Quaternion.Euler(0f, Mathf.Atan2(along.x, along.y) * Mathf.Rad2Deg, 0f));
                    r.Add(SolidShape.Box, White, new Vector3(mid.x - at.x, top - 0.12f - y0, mid.y - at.y), new Vector3(half * 1.9f, 0.2f, run * 1.02f), Quaternion.Euler(0f, Mathf.Atan2(along.x, along.y) * Mathf.Rad2Deg, 0f));
                }
                else r.Add(SolidShape.Box, U(k, 9012) < 0.3f ? ChalkParts.OldLime : w.rank == ChalkRank.Stair ? White : Sarsen, new Vector3(mid.x - at.x, top - 0.24f - y0, mid.y - at.y), new Vector3(half * 2f, 0.48f, run * 1.04f), Quaternion.Euler(0f, Mathf.Atan2(along.x, along.y) * Mathf.Rad2Deg, 0f));
            });
            s += run;
        }
    }

    static void Walls(ChalkLaid l, ChalkWay w)
    {
        for (int side = -1; side <= 1; side += 2)
        {
            const float each = 1.9f;
            for (float s = 0.6f; s < w.Length - 0.6f; s += each)
            {
                var a = w.At(s);
                var b = w.At(Mathf.Min(w.Length, s + each));
                Vector2 na = new Vector2(-a.along.y, a.along.x) * side, nb = new Vector2(-b.along.y, b.along.x) * side, p = a.at + na * (w.half + 0.35f), q = b.at + nb * (w.half + 0.35f), m = (p + q) * 0.5f, n = (na + nb).normalized;
                if (!l.Free(p, 0.32f, w, false) || !l.Free(q, 0.32f, w, false) || !l.Free(m, 0.32f, w, false)) continue;
                if (new[] { p, q, m }.Any(o => l.plan.buildings.Any(h => ChalkQuarterPlan.Outside(h.building, o) < 0.16f))) continue;
                if (l.plan.greens.Any(g => g.Off(m) < 2.6f)) continue;
                if (l.plan.buildings.Any(h => h.building.kit is ChalkQuarterKit.Shed or ChalkQuarterKit.Loft && ChalkQuarterPlan.Outside(h.building, m) < 9f) || w.name == ChalkQuarter.YardLane && side < 0 && s > 8f) continue;
                int k = Mathf.RoundToInt(s * 10f) + side * 7 + Mathf.RoundToInt(w.half * 1000f);
                float high = w.rank == ChalkRank.Main ? 1.55f : 1.15f, bank = l.ground(m.x + n.x * 1.6f, m.y + n.y * 1.6f) - l.ground(m.x, m.y);
                high = Mathf.Max(high, Mathf.Min(2.6f, bank + 0.35f));
                bool hedge = w.name == ChalkQuarter.Cloth && U(Mathf.RoundToInt(s / 11f) + side * 3, 9021) < 0.55f;
                var foot = l.On(m);
                float turn = Mathf.Atan2((q - p).x, (q - p).y) * Mathf.Rad2Deg, length = Vector2.Distance(p, q) + 0.04f, low = Mathf.Min(l.ground(p.x, p.y), l.ground(q.x, q.y)) - foot.y - 0.3f;
                l.Piece(hedge ? "quickset hedge" : "garden wall", foot, turn, r =>
                {
                    if (hedge)
                    {
                        r.Add(SolidShape.Box, CityLooks.LeafDeep, new Vector3(0f, 0.5f, 0f), new Vector3(0.6f, 1.2f, length + 0.1f), Quaternion.Euler(0f, 0f, 3f * (U(k, 9022) - 0.5f)));
                        ChalkParts.Bush(r, new Vector3(0f, 0.3f, 0f), new Vector3(1.1f, 1.35f, length * 1.35f), k, true);
                        return;
                    }
                    bool chalk = U(Mathf.RoundToInt(s / 9f) + side, 9025) < 0.45f;
                    r.Box(chalk ? White : Flint, new Vector3(-0.16f, low, -length * 0.5f), new Vector3(0.16f, high, length * 0.5f));
                    if (chalk) ChalkParts.Patch(r, new ChalkFace(false, -side * 0.16f, -side), Flint, -length * 0.5f, length * 0.5f, high * 0.45f, high * 0.45f + 0.24f, 0.012f);
                    else ChalkParts.Patch(r, new ChalkFace(false, -side * 0.16f, -side), White, -0.2f, 0.2f, 0f, high, 0.012f);
                    r.Add(SolidShape.Prism, U(k, 9026) < 0.4f ? Straw : ChalkParts.OldLime, new Vector3(0f, high + 0.12f, 0f), new Vector3(0.62f, 0.28f, length), Quaternion.identity);
                    if (U(k, 9027) < 0.17f) ChalkParts.Bush(r, new Vector3(side * 0.42f, high - 0.35f, 0f), new Vector3(1.1f, 1.1f, 1.7f), k, U(k, 9028) < 0.5f);
                });
            }
        }
    }

    const float ChannelIn = 0.62f;

    public static void Bourne(ChalkLaid l)
    {
        void Along(string name, float from, float to)
        {
            var w = l.plan.Way(name);
            const float each = 2f;
            for (float s = from; s < to; s += each)
            {
                float a = s, b = Mathf.Min(to, s + each);
                Vector2 At(float t, float in_) { var (at, along, _) = w.At(t); return at + new Vector2(-along.y, along.x) * (w.half - in_); }
                var origin = l.On(At((a + b) * 0.5f, ChannelIn));
                l.Piece("the Bourne", origin, 0f, r =>
                {
                    foreach (float off in new[] { ChannelIn - 0.3f, ChannelIn + 0.3f })
                    {
                        Vector2 p = At(a, off), q = At(b, off);
                        ChalkParts.Slat(r, U(Mathf.RoundToInt(a * 5f + off * 10f), 9031) < 0.4f ? White : Sarsen, l.On(p, 0.05f) - origin, l.On(q, 0.05f) - origin, 0.17f, 0.24f, new Vector3((q - p).y, 0f, -(q - p).x));
                    }
                    Vector3 W(float t, float in_) => l.On(At(t, in_), 0.09f) - origin;
                    ChalkParts.Quad(r, ChalkParts.Spring, W(a, ChannelIn - 0.24f), W(a, ChannelIn + 0.24f), W(b, ChannelIn + 0.24f), W(b, ChannelIn - 0.24f), Vector3.up);
                    for (int k = 0; k < 3; k++)
                    {
                        float t = Mathf.Lerp(a, b, (k + 0.5f) / 3f), o = ChannelIn + 0.14f * (U(Mathf.RoundToInt(t * 9f), 9032) - 0.5f);
                        ChalkParts.Quad(r, Linen, W(t, o - 0.05f) + Vector3.up * 0.01f, W(t, o + 0.05f) + Vector3.up * 0.01f, W(t + 0.35f, o + 0.03f) + Vector3.up * 0.01f, W(t + 0.35f, o - 0.03f) + Vector3.up * 0.01f, Vector3.up, GrownShown.Whole);
                    }
                });
            }
            foreach (var h in l.plan.buildings.Where(h => h.way == name))
            {
                var c = h.building.at + h.building.front * h.building.deep * 0.5f;
                w.Nearest(c, out float s);
                var (at, along, _) = w.At(s);
                if (Vector2.Dot(c - at, new Vector2(-along.y, along.x)) < 0f || s < from || s > to) continue;
                var r0 = SettlementKinds.Make(h.building, CottageDress.Below(h.building, l.ground));
                var door = CottageDress.World(h.building, new Vector3(h.building.mirrored ? h.building.wide - r0.doors[0].at.x : r0.doors[0].at.x, 0f, 0f));
                var d2 = new Vector2(door.x, door.z);
                w.Nearest(d2, out float ds);
                var (da, dl, _) = w.At(ds);
                var m = da + new Vector2(-dl.y, dl.x) * (w.half - ChannelIn + 0.24f);
                float long_ = Mathf.Min(1.5f, 2f * (Vector2.Distance(m, d2) - 0.02f));
                l.Piece("a slab over the Bourne", l.On(m), Mathf.Atan2(dl.x, dl.y) * Mathf.Rad2Deg, r => r.Add(SolidShape.Box, Sarsen, new Vector3(0f, 0.13f, 0f), new Vector3(long_, 0.12f, 1.7f), Quaternion.Euler(-Mathf.Atan2(w.At(ds + 0.5f).level - w.At(ds - 0.5f).level, 1f) * Mathf.Rad2Deg, 0f, 0f)));
            }
        }
        var climb = l.plan.Way(ChalkQuarter.Climb);
        var fleece = l.plan.Way(ChalkQuarter.Fleece);
        Along(ChalkQuarter.Climb, 7f, climb.Length - 9f);
        Along(ChalkQuarter.Fleece, 6.5f, fleece.Length - 3f);
        l.Stand(Trough(3.2f), new Vector2(273f, 316.7f), 70f);
        l.Stand(Trough(2.6f), new Vector2(307.2f, 231.6f), 90f);
        l.Stand(Trough(2.2f), new Vector2(325.6f, 288.6f), 40f);
        l.Stand(Trough(2f), new Vector2(249.8f, 268f), 80f);
        l.Stand(Trough(2f), new Vector2(238.6f, 362.6f), 200f);
    }

    static readonly (string who, float up, float from, float to)[] AtDoors =
    {
        ("the wool merchant's", -0.17f, -0.45f, -0.08f), ("the cloth merchant's", -0.2f, -0.45f, -0.08f), ("the bell keeper's", 0.17f, -0.06f, 0.32f), ("the cider house", 0.15f, -0.06f, 0.32f), ("the old captain's", 0.17f, -0.06f, 0.32f),
    };

    public static void Doorsteps(ChalkLaid l)
    {
        foreach (var (who, up, from, to) in AtDoors)
        {
            var b = l.plan.Named(who);
            var r0 = SettlementKinds.Make(b, CottageDress.Below(b, l.ground));
            var door = r0.doors[0];
            float x = b.mirrored ? b.wide - door.at.x : door.at.x;
            var at = CottageDress.World(b, new Vector3(x, 0f, (from + to) * 0.5f));
            l.Piece("doorstep", new Vector3(at.x, b.floor, at.z), b.Turn, r => r.Add(SolidShape.Box, Sarsen, new Vector3(0f, up * 0.5f - (up < 0f ? 0.2f : 0f) + (up < 0f ? up * 0.5f : 0f), 0f), new Vector3(door.wide + (up < 0f ? 0.5f : -0.06f), up < 0f ? 0.4f : up, to - from), Quaternion.identity));
        }
    }

    static Vector2 OffHouses(ChalkLaid l, Vector2 p, Vector2 toward)
    {
        const float jetty = 0.45f, step = 0.15f;
        bool In(SettlementBuilding b)
        {
            var d = p - b.at;
            var across = new Vector2(-b.front.y, b.front.x);
            return Mathf.Abs(Vector2.Dot(d, across)) < b.wide * 0.5f + 0.1f && Mathf.Abs(Vector2.Dot(d, b.front)) < b.deep * 0.5f + jetty;
        }
        while ((toward - p).magnitude > 1f && l.plan.buildings.Any(h => In(h.building))) p += (toward - p).normalized * step;
        return p;
    }

    public static void Cloths(ChalkLaid l)
    {
        string[] dye = { Blue, Pale, Wool, Blue, Gold, Pale, Linen, Blue };
        void Across(string name, float every, float from, float to, float up, float low, float high)
        {
            var w = l.plan.Way(name);
            int k = 0;
            for (float s = from; s < to; s += every, k++)
            {
                var (at, along, level) = w.At(s);
                var n = new Vector2(-along.y, along.x);
                float reach = w.half + 0.7f, skew = 1.4f * (U(k, 9041) - 0.5f);
                Vector2 a = at - n * reach + along * skew, b = at + n * reach - along * skew;
                a = OffHouses(l, a, at);
                b = OffHouses(l, b, at);
                var origin = new Vector3(at.x, level, at.y);
                int salt = k;
                l.Piece("cloths over the street", origin, 0f, r =>
                {
                    float rope = up + 0.7f * U(salt, 9042);
                    Vector3 p = new Vector3(a.x, level + rope, a.y) - origin, q = new Vector3(b.x, level + rope + 0.3f, b.y) - origin;
                    var last = p;
                    for (int j = 1; j <= 4; j++)
                    {
                        float t = j / 4f;
                        var m = Vector3.Lerp(p, q, t) + Vector3.down * 0.35f * Mathf.Sin(Mathf.PI * t);
                        ChalkParts.Bar(r, Rope, last, m, 0.035f, SolidShape.Box);
                        last = m;
                    }
                    int n = w.half > 2f ? 3 : 2;
                    for (int j = 0; j < n; j++)
                    {
                        if (U(salt * 3 + j, 9043) < 0.16f) continue;
                        float t0 = (j + 0.12f) / n, t1 = (j + 0.9f) / n;
                        Vector3 A(float t) => Vector3.Lerp(p, q, t) + Vector3.down * 0.35f * Mathf.Sin(Mathf.PI * t);
                        ChalkParts.Cloth(r, dye[(salt * 3 + j * 2) % dye.Length], A(t0), A(t1), Mathf.Min(rope - low, Mathf.Lerp(high * 0.6f, high, U(salt + j * 5, 9044))), salt * 7 + j, 0.32f, 4, 0.08f);
                    }
                });
            }
        }
        Across(ChalkQuarter.Fleece, 5.4f, 19f, 58f, 6f, 3.5f, 2.6f);
        Across(ChalkQuarter.Climb, 9.5f, 15f, 70f, 7f, 4.1f, 2.6f);
        Across(ChalkQuarter.Thread, 4.4f, 9f, 50f, 3.6f, 2.35f, 1.3f);
        Across(ChalkQuarter.Rows, 9f, 20f, 42f, 4.4f, 2.7f, 1.6f);
    }
}
