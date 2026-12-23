using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What stands between the chalk quarter's buildings: the quay's stone face, steps, crane, bollards and boats; the ship on her slip with the yard's timber, saw pit, steam box and quote board; the streets' kerbs, flint cobbles, steps and garden walls, the Bourne running in its stone channel beside the main street; lamps, benches, carts and long dyed cloths drying across the way; the market's house, stalls, well and folds; the greens' play things; the hedge on the bank, its gates and towers; the white horse on the hill and the white rocks at the cliffs' feet. Each thing a recipe of its own placed near where it stands, so what is far is drawn plain.
public static class ChalkQuarterWorks
{
    const string White = ChalkParts.White, Flint = ChalkParts.Flint, Sarsen = ChalkParts.Sarsen, Oak = ChalkParts.Oak, Dark = ChalkParts.DarkOak, Grey = ChalkParts.GreyOak, Ash = ChalkParts.Ash, Iron = ChalkParts.Iron, Wool = ChalkParts.Wool, Blue = ChalkParts.Blue, Pale = ChalkParts.PaleBlue, Gold = ChalkParts.Gold, Linen = ChalkParts.Linen, Red = ChalkParts.Red, Straw = ChalkParts.Straw, Rope = ChalkParts.Rope;

    static float U(int k, int salt) => ChalkParts.U(77, k, salt);

    sealed class Laid
    {
        public readonly List<(KitRecipe recipe, Vector3 corner, float turn)> all = new();
        public readonly ChalkQuarterPlan plan;
        public readonly Func<float, float, float> ground;
        public readonly int state;

        public Laid(ChalkQuarterPlan plan, Func<float, float, float> ground, int state)
        {
            this.plan = plan;
            this.ground = ground;
            this.state = state;
        }

        public Vector3 On(Vector2 p, float up = 0f) => new(p.x, ground(p.x, p.y) + up, p.y);

        public void Piece(string name, Vector3 corner, float turn, Action<KitRecipe> draw)
        {
            var r = new KitRecipe("chalk", name, BuildingRole.Street, true, 1f, 1f, 77);
            r.Begin(KitPart.Plank, Oak);
            draw(r);
            all.Add((r, corner, turn));
        }

        public void Stand(KitRecipe piece, Vector2 at, float turn, float? level = null)
        {
            var by = Quaternion.Euler(0f, turn, 0f);
            float y = level ?? ground(at.x, at.y);
            all.Add((piece, new Vector3(at.x, y, at.y) - by * new Vector3(piece.frontage * 0.5f, 0f, piece.depth * 0.5f), turn));
        }

        public bool Free(Vector2 p, float by, ChalkWay but = null, bool buildings = true)
        {
            foreach (var w in plan.ways) if (w != but && w.Nearest(p, out _) < w.half + by) return false;
            foreach (var s in plan.squares) if (s.Off(p) < by) return false;
            if (buildings) foreach (var b in plan.buildings) if (ChalkQuarterPlan.Outside(b.building, p) < by) return false;
            return true;
        }
    }

    public static IEnumerable<(KitRecipe, Vector3, float)> Of(ChalkQuarterPlan plan, Func<float, float, float> ground, int state)
    {
        var l = new Laid(plan, ground, state);
        Horse(l);
        Harbour(l);
        Yard(l);
        foreach (var w in plan.ways) Street(l, w);
        Bourne(l);
        Cloths(l);
        Doorsteps(l);
        MarketPlace(l);
        Greens(l);
        HallYard(l);
        Pasture(l);
        Lamps(l);
        Bank(l);
        Cliffs(l);
        return l.all;
    }

    static void Horse(Laid l)
    {
        var skin = ChalkHorse.Skin((x, z) => l.ground(x, z));
        var at = new Vector3(ChalkHorse.At.x, 0f, ChalkHorse.At.y);
        var r = new KitRecipe("chalk", "white horse", BuildingRole.Street, true, 1f, 1f, 1);
        var g = new Grown(r).Of(White);
        foreach (var s in skin.grown)
        {
            foreach (var v in s.vertices) g.vertices.Add(v - at);
            g.normals.AddRange(s.normals);
            g.triangles.AddRange(s.triangles);
        }
        l.all.Add((r, at, 0f));
    }

    static void Post(Laid l, Vector2 at, float turn, float high = 2.9f, float size = 1.25f)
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

    static void Lamps(Laid l)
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

    static void Street(Laid l, ChalkWay w)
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

    static void Flat(KitRecipe r, Laid l, Vector3 origin, Vector2 at, Vector2 along, float a, float b, string look, float up)
    {
        var n = new Vector2(-along.y, along.x);
        Vector3 P(float u, float v) { var p = at + along * u * a + n * v * b; return l.On(p, up) - origin; }
        ChalkParts.Quad(r, look, P(-1f, -0.35f), P(1f, -0.45f), P(1f, 0.4f), P(-1f, 0.45f), Vector3.up, GrownShown.Whole);
        ChalkParts.Quad(r, look, P(-1f, -0.35f), P(-0.45f, -1f), P(0.5f, -0.9f), P(1f, -0.45f), Vector3.up, GrownShown.Whole);
        ChalkParts.Quad(r, look, P(-1f, 0.45f), P(-0.5f, 0.95f), P(0.45f, 1f), P(1f, 0.4f), Vector3.up, GrownShown.Whole);
    }

    static void Steps(Laid l, ChalkWay w)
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

    static void Walls(Laid l, ChalkWay w)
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

    static void Bourne(Laid l)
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

    static void Doorsteps(Laid l)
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

    static KitRecipe Trough(float wide) => ChalkThings.Piece("spring trough", wide, 1f, 5, r =>
    {
        r.Box(Sarsen, new Vector3(0f, -0.3f, 0f), new Vector3(wide, 0.62f, 0.14f));
        r.Box(Sarsen, new Vector3(0f, -0.3f, 0.86f), new Vector3(wide, 0.62f, 1f));
        foreach (float x in new[] { 0f, wide - 0.16f }) r.Box(Sarsen, new Vector3(x, -0.3f, 0.14f), new Vector3(x + 0.16f, 0.62f, 0.86f));
        r.Box(ChalkParts.Spring, new Vector3(0.16f, 0f, 0.14f), new Vector3(wide - 0.16f, 0.5f, 0.86f));
        r.Box(White, new Vector3(wide * 0.5f - 0.4f, 0f, 1f), new Vector3(wide * 0.5f + 0.4f, 1.5f, 1.4f));
        r.Box(Flint, new Vector3(wide * 0.5f - 0.42f, 0.95f, 0.98f), new Vector3(wide * 0.5f + 0.42f, 1.15f, 1.42f));
        r.Add(SolidShape.Prism, Sarsen, new Vector3(wide * 0.5f, 1.68f, 1.2f), new Vector3(1f, 0.36f, 0.56f), Quaternion.identity);
        ChalkParts.Bar(r, Iron, new Vector3(wide * 0.5f, 1.02f, 1.02f), new Vector3(wide * 0.5f, 0.95f, 0.66f), 0.09f);
        ChalkParts.Bar(r, ChalkParts.Spring, new Vector3(wide * 0.5f, 0.92f, 0.66f), new Vector3(wide * 0.5f, 0.48f, 0.6f), 0.06f);
        r.Add(SolidShape.Round, Oak, new Vector3(0.35f, 0.2f, -0.35f), new Vector3(0.36f, 0.4f, 0.36f), Quaternion.identity);
    });

    static Vector2 OffHouses(Laid l, Vector2 p, Vector2 toward)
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

    static void Cloths(Laid l)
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

    static void Boat(Laid l, Vector2 at, float turn, float length, bool mast, int seed, string band)
    {
        l.Piece("boat", new Vector3(at.x, -0.22f, at.y), turn, r =>
        {
            float half = length * 0.17f, deep = length * 0.13f + 0.12f;
            var g = new Grown(r);
            Vector3 P(int i, int j, float shrink)
            {
                float s = j / 8f * 2f - 1f, h = half * shrink * Mathf.Sqrt(Mathf.Max(0f, 1f - Mathf.Pow(Mathf.Abs(s), 2.4f))) * (s < 0f ? 1f - 0.2f * s * s : 1f), a = (i / 4f - 1f) * Mathf.PI * 0.5f;
                float top = deep * (0.72f + 0.42f * s * s);
                return new Vector3(Mathf.Sin(a) * h, top - (top + deep * 0.3f * (1f - s * s)) * Mathf.Pow(Mathf.Max(0f, Mathf.Cos(a)), 0.7f), s * length * 0.5f);
            }
            g.Sheet(8, 8, (i, j) => P(i, j, 1f), (i, _) => i is 0 or 7 ? band : i is 1 or 6 ? Oak : Iron, false, true);
            g.Sheet(8, 8, (i, j) => P(i, j, 0.93f) + Vector3.up * 0.03f, (_, _) => Dark);
            for (int k = 0; k < 3; k++) r.Add(SolidShape.Box, Ash, new Vector3(0f, deep * 0.42f, length * (-0.22f + 0.2f * k)), new Vector3(half * 1.8f, 0.06f, 0.26f), Quaternion.identity);
            if (!mast)
            {
                foreach (int s in new[] { -1, 1 }) ChalkParts.Bar(r, Ash, new Vector3(s * half * 0.4f, deep * 0.56f, -length * 0.36f), new Vector3(s * half * 0.5f, deep * 0.6f, length * 0.3f), 0.06f, SolidShape.Box);
                ChalkThings.Pot(r, new Vector3(0f, deep * 0.1f, length * 0.3f), 0.55f);
                return;
            }
            float high = length * 0.95f;
            ChalkParts.Bar(r, Ash, new Vector3(0f, 0f, length * 0.08f), new Vector3(0f, high, length * 0.05f), 0.13f);
            ChalkParts.Bar(r, Ash, new Vector3(0f, deep + 0.75f, length * 0.05f), new Vector3(0.2f, deep + 0.9f, -length * 0.44f), 0.09f);
            for (int k = 0; k < 4; k++) r.Add(SolidShape.Round, k % 2 == 0 ? Linen : Wool, new Vector3(0.05f, deep + 0.9f, -length * (0.02f + 0.1f * k)), new Vector3(0.3f, length * 0.11f, 0.3f), Quaternion.Euler(90f, 0f, 0f));
            foreach (int s in new[] { -1, 1 }) ChalkParts.Bar(r, Rope, new Vector3(0f, high * 0.94f, length * 0.05f), new Vector3(s * half * 0.9f, deep * 0.8f, 0f), 0.03f, SolidShape.Box);
            ChalkParts.Bar(r, Rope, new Vector3(0f, high * 0.94f, length * 0.05f), new Vector3(0f, deep * 1.1f, length * 0.49f), 0.03f, SolidShape.Box);
            ChalkParts.Cloth(r, seed % 2 == 0 ? Blue : Gold, new Vector3(0f, high, length * 0.05f), new Vector3(0.5f, high - 0.1f, -length * 0.14f), 0.3f, seed, 0.2f);
            ChalkParts.Sack(r, new Vector3(0f, deep * 0.15f, -length * 0.3f), 0.8f, 0.7f, 0.7f, Wool, 10f, seed);
        });
    }

    static void Harbour(Laid l)
    {
        const float top = 1.72f;
        for (int k = 0; k < 12; k++)
        {
            float x0 = 266.6f + k * 5.95f, x1 = x0 + 5.95f;
            int salt = k;
            l.Piece("quay wall", new Vector3(x0, 0f, 213.4f), 0f, r =>
            {
                r.Box(White, new Vector3(0f, -4.4f, 0f), new Vector3(5.95f, top - 0.24f, 0.9f));
                r.Box(Sarsen, new Vector3(0f, top - 0.24f, -0.12f), new Vector3(2.96f, top + 0.04f, 1.1f));
                r.Box(ChalkParts.OldLime, new Vector3(2.99f, top - 0.24f, -0.12f), new Vector3(5.95f, top + 0.04f, 1.1f));
                for (int j = 0; j < 4; j++) for (int i = 0; i < 7; i++) if ((i + j) % 2 == 0) ChalkParts.Quad(r, j == 0 ? ChalkParts.Hedge : Flint, new Vector3(i * 0.85f, -0.3f + j * 0.44f, -0.012f), new Vector3(i * 0.85f + 0.82f, -0.3f + j * 0.44f, -0.012f), new Vector3(i * 0.85f + 0.82f, 0.1f + j * 0.44f, -0.012f), new Vector3(i * 0.85f, 0.1f + j * 0.44f, -0.012f), Vector3.back);
                r.Add(SolidShape.Round, Dark, new Vector3(1.4f, top + 0.4f, 0.4f), new Vector3(0.34f, 0.8f, 0.34f), Quaternion.identity);
                r.Add(SolidShape.Round, Iron, new Vector3(1.4f, top + 0.84f, 0.4f), new Vector3(0.44f, 0.16f, 0.44f), Quaternion.identity);
                r.Add(SolidShape.Round, Rope, new Vector3(1.4f, top + 0.3f, 0.4f), new Vector3(0.46f, 0.2f, 0.46f), Quaternion.identity);
                if (salt % 3 == 1) for (int j = 0; j < 9; j++) r.Box(Iron, new Vector3(4f, -0.8f + 0.28f * j, -0.16f), new Vector3(4.5f, -0.75f + 0.28f * j, -0.08f));
            });
        }
        l.Piece("landing stair", new Vector3(297f, 0f, 211f), 0f, r =>
        {
            for (int k = 0; k < 6; k++) r.Box(k % 2 == 0 ? Sarsen : ChalkParts.OldLime, new Vector3(0f, -4.4f, 0.4f * k), new Vector3(4.6f, 0.62f + 0.185f * k, 2.42f));
        });
        l.Piece("landing stage", new Vector3(296.4f, 0f, 200f), 0f, r =>
        {
            for (int k = 0; k < 24; k++) r.Box(k % 3 == 0 ? Oak : k % 3 == 1 ? Grey : ChalkParts.Worn, new Vector3(1.4f, 0.5f, 0.46f * k), new Vector3(4.6f + 0.1f * U(k, 9051), 0.62f, 0.46f * k + 0.43f));
            foreach (float x in new[] { 1.5f, 4.5f })
            {
                r.Box(Dark, new Vector3(x - 0.12f, 0.24f, 0f), new Vector3(x + 0.12f, 0.5f, 11.04f));
                for (int k = 0; k < 5; k++)
                {
                    r.Add(SolidShape.Round, Dark, new Vector3(x + (x < 3f ? -0.2f : 0.2f), -1.4f, 0.3f + 3.2f * k), new Vector3(0.32f, 5.6f + (k == 0 ? 1.2f : 0f), 0.32f), Quaternion.identity);
                    r.Add(SolidShape.Cone, White, new Vector3(x + (x < 3f ? -0.2f : 0.2f), 1.5f + (k == 0 ? 0.6f : 0f), 0.3f + 3.2f * k), new Vector3(0.36f, 0.2f, 0.36f), Quaternion.identity);
                }
            }
            ChalkParts.Lamp(r, new Vector3(1.3f, 3.05f, 0.75f), 0.3f, 1.3f);
            ChalkParts.Bar(r, Dark, new Vector3(1.3f, 1.8f, 0.3f), new Vector3(1.3f, 3.1f, 0.3f), 0.14f, SolidShape.Box);
            ChalkParts.Bar(r, Dark, new Vector3(1.3f, 3.05f, 0.3f), new Vector3(1.3f, 3.05f, 0.8f), 0.1f, SolidShape.Box);
        });
        l.Piece("quay crane", l.On(new Vector2(312.5f, 215.6f)), 0f, r =>
        {
            r.Add(SolidShape.Round, Sarsen, new Vector3(0f, 0.15f, 0f), new Vector3(2f, 0.4f, 2f), Quaternion.identity);
            ChalkParts.Bar(r, Dark, Vector3.zero, new Vector3(0f, 5.4f, 0f), 0.42f);
            ChalkParts.Slat(r, Oak, new Vector3(0f, 1.6f, 0f), new Vector3(-0.6f, 7.2f, -4.6f), 0.34f, 0.3f, Vector3.right);
            ChalkParts.Slat(r, Oak, new Vector3(0f, 5.3f, 0.6f), new Vector3(-0.55f, 6.9f, -4.3f), 0.22f, 0.22f, Vector3.right);
            r.Add(SolidShape.Round, Oak, new Vector3(0f, 1.9f, 1.2f), new Vector3(2.6f, 0.5f, 2.6f), Quaternion.Euler(0f, 0f, 90f));
            r.Add(SolidShape.Round, Dark, new Vector3(0f, 1.9f, 1.2f), new Vector3(2.1f, 0.56f, 2.1f), Quaternion.Euler(0f, 0f, 90f));
            ChalkParts.Bar(r, Rope, new Vector3(-0.6f, 7.1f, -4.55f), new Vector3(-0.6f, 2.5f, -4.55f), 0.06f);
            ChalkParts.Sack(r, new Vector3(-0.6f, 1.3f, -4.55f), 1f, 1.2f, 0.9f, Wool, 20f, 3);
            ChalkParts.Bar(r, Rope, new Vector3(-0.6f, 7.1f, -4.55f), new Vector3(0f, 2.6f, 0.9f), 0.05f);
        });
        l.Stand(ChalkThings.Bales(3, 3, 2, 2), new Vector2(323.6f, 216.4f), 0f);
        l.Stand(ChalkThings.Bales(4, 2, 1, 2), new Vector2(327.6f, 216.2f), 12f);
        l.Stand(ChalkThings.Heap(5, "sacks"), new Vector2(317.4f, 216f), 0f);
        l.Stand(ChalkThings.Casks(6, 3), new Vector2(309.2f, 222.4f), 160f);
        l.Stand(ChalkThings.Heap(7, "crab pots"), new Vector2(273.4f, 215.4f), 0f);
        l.Stand(ChalkThings.Heap(8, "crab pots"), new Vector2(274.8f, 215.7f), 30f);
        l.Stand(ChalkThings.Heap(9, "rope"), new Vector2(289.4f, 215.5f), 0f);
        l.Stand(Bench(), new Vector2(293.2f, 222.7f), 0f);
        for (int k = 0; k < 2; k++)
        {
            float x = 279.6f + 4.6f * k;
            l.Stand(ChalkThings.Table(20 + k, 1.7f, 0.75f), new Vector2(x, 221.2f), 0f);
            foreach (int s in new[] { -1, 1 }) l.Stand(ChalkThings.Form(1, 1.5f), new Vector2(x, 221.2f + s * 0.66f), 0f);
        }
        Boat(l, new(291.2f, 211.2f), 88f, 7.5f, true, 2, Blue);
        Boat(l, new(305.6f, 203.4f), 176f, 9.5f, true, 3, Gold);
        Boat(l, new(293.6f, 202.6f), 6f, 5f, false, 4, Wool);
        Boat(l, new(276.6f, 211.4f), 94f, 5.4f, false, 5, Blue);
        Boat(l, new(330.6f, 210.6f), 91f, 8.4f, true, 6, White);
        Boat(l, new(284f, 186f), 215f, 6.6f, true, 7, Gold);
        foreach (var (x, z, turn) in new[] { (259.6f, 206.4f, 62f), (257.4f, 200.4f, 74f), (259f, 211.6f, 48f) })
        {
            var g = l.On(new Vector2(x, z));
            Boat(l, new Vector2(x, z), turn, 5.2f, false, 8, z > 205f ? Pale : Wool);
            var last = l.all[^1];
            l.all[^1] = (last.recipe, new Vector3(x, g.y + 0.22f, z), turn);
        }
        l.Piece("drying nets", l.On(new Vector2(256.6f, 217.6f)), 20f, r =>
        {
            for (int k = 0; k < 4; k++) ChalkParts.Bar(r, Ash, new Vector3(1.9f * k, -0.3f, 0f), new Vector3(1.9f * k, 2.1f, 0f), 0.1f);
            ChalkParts.Bar(r, Ash, new Vector3(-0.2f, 2.05f, 0f), new Vector3(5.9f, 2.05f, 0f), 0.08f);
            for (int k = 0; k < 3; k++) ChalkParts.Cloth(r, CityLooks.Net, new Vector3(0.1f + 1.9f * k, 2f, 0f), new Vector3(1.8f + 1.9f * k, 2f, 0f), 1.3f + 0.3f * U(k, 9052), k, 0.3f);
        });
        l.Piece("the city's sign", l.On(new Vector2(293.8f, 215.4f)), 0f, r =>
        {
            foreach (float x in new[] { -1.5f, 1.5f }) ChalkParts.Bar(r, Dark, new Vector3(x, -0.3f, 0f), new Vector3(x, 4.2f, 0f), 0.22f, SolidShape.Box);
            r.Box(Flint, new Vector3(-1.6f, 2.5f, -0.07f), new Vector3(1.6f, 4f, 0.07f));
            ChalkThings.HorseMark(r, new Vector3(0f, 3.22f, -0.09f), 0.0215f, Vector3.right, White);
            ChalkThings.HorseMark(r, new Vector3(0f, 3.22f, 0.09f), 0.0215f, Vector3.right, White);
            r.Add(SolidShape.Prism, Straw, new Vector3(0f, 4.42f, 0f), new Vector3(0.9f, 0.6f, 3.9f), Quaternion.Euler(0f, 90f, 0f));
        });
        l.Piece("harbour mark", new Vector3(282f, -0.3f, 160f), 0f, r =>
        {
            for (int k = 0; k < 4; k++) ChalkParts.Bar(r, Dark, new Vector3(Mathf.Cos(k * 1.571f) * 1.3f, -3f, Mathf.Sin(k * 1.571f) * 1.3f), new Vector3(0f, 4.6f, 0f), 0.24f);
            r.Add(SolidShape.Round, White, new Vector3(0f, 3.4f, 0f), new Vector3(1.4f, 1.1f, 1.4f), Quaternion.identity);
            ChalkParts.Lamp(r, new Vector3(0f, 5.4f, 0f), 0.3f, 2f);
        });
    }

    static KitRecipe Bench() => ChalkThings.Piece("sarsen bench", 1.7f, 0.46f, 3, r =>
    {
        foreach (float x in new[] { 0.1f, 1.2f }) r.Box(Sarsen, new Vector3(x, -0.15f, 0.04f), new Vector3(x + 0.4f, 0.38f, 0.42f));
        r.Box(Oak, new Vector3(0f, 0.38f, 0f), new Vector3(1.7f, 0.46f, 0.46f));
        r.Rest(new Vector3(0.85f, 0.46f, 0.23f), 180f, RestPose.Seat, 2);
    });

    static void Yard(Laid l)
    {
        var up = ChalkQuarterGround.SlipUp;
        float turn = Mathf.Atan2(up.x, up.y) * Mathf.Rad2Deg;
        Vector2 S(float u, float v) => ChalkQuarterGround.OnSlip(u, v);
        var stern = S(ChalkShip.Foot, 0f);
        foreach (var r in ChalkShip.Of(l.state)) l.all.Add((r, new Vector3(stern.x, ChalkQuarterGround.SlipLevel(ChalkShip.Foot), stern.y), turn));
        void At(KitRecipe piece, float u, float v, float by, float raised = 0f) => l.Stand(piece, S(u, v), turn + by, ChalkQuarterGround.SlipLevel(u) + raised);
        KitRecipe Stack(int seed, float length, int across, int high, string look) => ChalkThings.Piece("timber stack", length, across * 0.44f, seed, r =>
        {
            foreach (float x in new[] { 0.6f, length * 0.5f, length - 0.6f }) r.Box(Dark, new Vector3(x - 0.12f, -0.1f, 0f), new Vector3(x + 0.12f, 0.2f, across * 0.44f));
            for (int j = 0; j < high; j++)
                for (int k = 0; k < across - (j % 2); k++) r.Box((k + j) % 3 == 0 ? Dark : look, new Vector3(0.4f * ChalkParts.U(seed, j * 9 + k, 9061), 0.2f + 0.36f * j, 0.02f + 0.44f * (k + (j % 2) * 0.5f)), new Vector3(length - 0.5f * ChalkParts.U(seed, j * 7 + k, 9062), 0.54f + 0.36f * j, 0.42f + 0.44f * (k + (j % 2) * 0.5f)));
        });
        At(Stack(3, 8.5f, 5, 4, Oak), 55f, 14.6f, 90f);
        At(Stack(4, 7f, 4, 3, CityLooks.FreshPlank), 32.5f, 13.2f, 90f);
        At(Stack(5, 6f, 4, 2, Oak), 27.4f, 30f, 10f);
        At(Stack(6, 7.5f, 5, 3, CityLooks.FreshPlank), 63.6f, 26f, 5f);
        At(ChalkThings.Piece("crooked oaks", 5f, 3f, 7, r =>
        {
            for (int k = 0; k < 7; k++)
            {
                Vector3 last = Vector3.zero;
                for (int j = 0; j <= 4; j++)
                {
                    float a = 0.3f + 0.42f * j;
                    var p = new Vector3(0.4f + 0.24f * k + 2.6f * (1f - Mathf.Cos(a)), 0.2f + 0.15f * (k % 3), 0.1f + 0.1f * k + 2.4f * Mathf.Sin(a));
                    if (j > 0) ChalkParts.Slat(r, k % 2 == 0 ? Oak : Dark, last, p, 0.26f, 0.24f, Vector3.up);
                    last = p;
                }
            }
        }), 9f, 26.5f, 60f);
        At(ChalkThings.Piece("saw pit", 6f, 2.6f, 8, r =>
        {
            foreach (float x in new[] { 0.3f, 5.5f }) foreach (float z in new[] { 0.5f, 2f }) ChalkParts.Bar(r, Dark, new Vector3(x, 0f, z + (z < 1f ? -0.35f : 0.35f)), new Vector3(x, 1.75f, z), 0.2f, SolidShape.Box);
            foreach (float x in new[] { 0.3f, 5.5f }) r.Box(Dark, new Vector3(x - 0.12f, 1.7f, 0.2f), new Vector3(x + 0.12f, 1.92f, 2.4f));
            r.Box(Oak, new Vector3(-0.4f, 1.92f, 0.9f), new Vector3(6.4f, 2.42f, 1.42f));
            r.Box(Iron, new Vector3(3.1f, 0.7f, 1.12f), new Vector3(3.36f, 3.2f, 1.15f));
            foreach (float y in new[] { 0.7f, 3.2f }) ChalkParts.Bar(r, Ash, new Vector3(3.2f, y, 0.8f), new Vector3(3.2f, y, 1.5f), 0.07f);
            r.Add(SolidShape.Dome, Gold, new Vector3(3.2f, 0.12f, 1.1f), new Vector3(1.7f, 0.34f, 1.3f), Quaternion.identity);
            r.Box(Oak, new Vector3(0.6f, 1.92f, 1.6f), new Vector3(5.3f, 2f, 2.3f));
        }), 13.2f, 31.5f, 100f);
        At(ChalkThings.Piece("steam box", 7f, 2.2f, 9, r =>
        {
            foreach (float x in new[] { 2.4f, 4.4f, 6.4f }) foreach (float z in new[] { 0.7f, 1.5f }) ChalkParts.Bar(r, Dark, new Vector3(x, 0f, z), new Vector3(x, 1.1f, z), 0.16f, SolidShape.Box);
            r.Box(Oak, new Vector3(1.6f, 1.1f, 0.65f), new Vector3(7f, 1.75f, 1.55f));
            foreach (float x in new[] { 2.2f, 3.7f, 5.2f, 6.7f }) r.Box(Iron, new Vector3(x, 1.07f, 0.61f), new Vector3(x + 0.1f, 1.79f, 1.59f));
            r.Box(Flint, new Vector3(0f, 0f, 0.3f), new Vector3(1.5f, 1f, 1.9f));
            r.Add(SolidShape.Dome, CityLooks.OchreBoard, new Vector3(0.75f, 1.35f, 1.1f), new Vector3(1.3f, 0.7f, 1.3f), Quaternion.identity);
            ChalkThings.Fire(r, new Vector3(0.75f, 0.05f, 0.05f), 9, 1.2f);
            ChalkParts.Stack(r, new Vector3(0.1f, 0f, 1.95f), 0.7f, 0.6f, 3.4f, 9);
            for (int k = 0; k < 3; k++) r.Add(SolidShape.Dome, Linen, new Vector3(7.3f + 0.3f * k, 1.8f + 0.5f * k, 1.1f), Vector3.one * (0.5f + 0.25f * k), Quaternion.identity);
        }), 29.8f, 21.4f, 90f);
        At(ChalkThings.Piece("the yard's board", 2.4f, 0.4f, 10, r =>
        {
            foreach (float x in new[] { 0.1f, 2.1f }) ChalkParts.Bar(r, Dark, new Vector3(x + 0.1f, -0.2f, 0.2f), new Vector3(x + 0.1f, 2.7f, 0.2f), 0.18f, SolidShape.Box);
            r.Box(White, new Vector3(0.1f, 1.05f, 0.12f), new Vector3(2.3f, 2.3f, 0.26f));
            for (int k = 0; k < 5; k++)
            {
                float x = 0.36f + 0.42f * k;
                r.Box(k < l.state ? Red : Flint, new Vector3(x - 0.13f, 1.9f, 0.08f), new Vector3(x + 0.13f, 2.16f, 0.13f));
                for (int j = 0; j < 3; j++) r.Box(Dark, new Vector3(x - 0.12f, 1.2f + 0.2f * j, 0.09f), new Vector3(x + (j < 2 ? 0.12f : 0.02f), 1.26f + 0.2f * j, 0.13f));
            }
            r.Add(SolidShape.Prism, Straw, new Vector3(1.2f, 2.86f, 0.2f), new Vector3(0.9f, 0.5f, 2.8f), Quaternion.Euler(0f, 90f, 0f));
            ChalkParts.Lamp(r, new Vector3(1.2f, 2.62f, -0.1f), 0.15f, 0.9f);
        }), 60.5f, 12.4f, -58f);
        for (int k = 0; k < 4; k++) At(ChalkThings.Piece("tar barrel", 0.7f, 0.7f, k, r => ChalkParts.Barrel(r, new Vector3(0.35f, 0f, 0.35f), 0.68f, 0.95f, Iron)), 14.6f + 0.8f * (k % 2), 14f + 0.8f * (k / 2), 0f);
        if (l.state == 2)
        {
            At(ChalkThings.Piece("a rib on the ground", 7f, 5.4f, 12, r =>
            {
                Vector3 last = Vector3.zero;
                for (int k = 0; k <= 12; k++)
                {
                    float t = k / 6f - 1f;
                    var p = new Vector3(3.5f + Mathf.Sign(t) * 3.3f * Mathf.Pow(1f - Mathf.Pow(1f - Mathf.Abs(t), 2.7f), 1f / 2.7f), 0.24f, 0.3f + 4.9f * Mathf.Abs(t));
                    if (k > 0) ChalkParts.Slat(r, k % 3 == 0 ? CityLooks.FreshPlank : Oak, last, p, 0.3f, 0.24f, Vector3.up);
                    last = p;
                }
                ChalkParts.Slat(r, Ash, new Vector3(0.3f, 0.4f, 4.6f), new Vector3(6.7f, 0.4f, 4.6f), 0.16f, 0.1f, Vector3.up);
            }), 47f, 13.4f, 90f);
        }
        if (l.state >= 4)
            for (int k = 0; k < 2; k++) At(ChalkThings.Piece("a spar on trestles", 11f, 1f, 13 + k, r =>
            {
                foreach (float x in new[] { 1.5f, 5.5f, 9.5f }) { ChalkParts.Bar(r, Dark, new Vector3(x, 0f, 0.1f), new Vector3(x, 0.8f, 0.5f), 0.14f, SolidShape.Box); ChalkParts.Bar(r, Dark, new Vector3(x, 0f, 0.9f), new Vector3(x, 0.8f, 0.5f), 0.14f, SolidShape.Box); }
                ChalkParts.Bar(r, CityLooks.FreshPlank, new Vector3(0f, 1f, 0.5f), new Vector3(11f, 1f, 0.5f), 0.4f);
            }), 46f, 12.6f + 1.4f * k, 90f);
    }

    static void MarketPlace(Laid l)
    {
        var s = l.plan.Square(ChalkQuarter.MarketHill);
        Vector2 P(float x, float z) => s.at + new Vector2(x, z);
        l.Piece("market house", new Vector3(s.at.x + 3.4f, s.Level(P(8f, 2f)), s.at.y - 1.6f), 0f, r =>
        {
            const float w = 9.4f, d = 6.6f, up = 3.1f;
            foreach (float x in new[] { 0.3f, w / 3f, w * 2f / 3f, w - 0.3f })
                foreach (float z in new[] { 0.3f, d - 0.3f })
                {
                    r.Box(Sarsen, new Vector3(x - 0.36f, -0.7f, z - 0.36f), new Vector3(x + 0.36f, 0.36f, z + 0.36f));
                    r.Box(Oak, new Vector3(x - 0.16f, 0.36f, z - 0.16f), new Vector3(x + 0.16f, up, z + 0.16f));
                    foreach (int e in new[] { -1, 1 }) if (x + e * 0.8f > 0f && x + e * 0.8f < w) ChalkParts.Slat(r, Dark, new Vector3(x, up - 0.95f, z), new Vector3(x + e * 0.8f, up - 0.12f, z), 0.12f, 0.18f, Vector3.forward);
                }
            foreach (float z in new[] { 0.3f, d - 0.3f }) r.Box(Dark, new Vector3(0f, up - 0.12f, z - 0.17f), new Vector3(w, up + 0.16f, z + 0.17f));
            foreach (float x in new[] { 0.3f, w * 0.5f, w - 0.3f }) r.Box(Dark, new Vector3(x - 0.15f, up - 0.1f, 0f), new Vector3(x + 0.15f, up + 0.16f, d));
            var t = new ChalkParts.Thatch { alongZ = false, a0 = 0f, a1 = d, l0 = 0f, l1 = w, y = up + 0.1f, rise = 4.6f, over = 0.9f, before = 0.8f, after = 0.8f, hipBefore = 0.8f, hipAfter = 0.8f, hipRun = 2.6f, thick = 0.42f, age = 0.25f };
            t.Lay(r, 41, false);
            ChalkParts.Lamp(r, new Vector3(w * 0.5f, up, d * 0.5f), 0.4f, 1.5f);
        });
        l.Stand(ChalkThings.Bales(31, 3, 2, 2), P(10.2f, 2.9f), 0f);
        l.Stand(ChalkThings.Bench(32, "wool grader", 2.4f), P(6f, 0.4f), 0f);
        l.Stand(ChalkThings.Heap(33, "scales"), P(7.8f, 1.8f), 0f);
        l.Stand(ChalkThings.Heap(34, "fleeces"), P(5f, 3f), 0f);
        l.Piece("well-head", l.On(P(-5.4f, 1.6f)), 0f, r =>
        {
            r.Add(SolidShape.Round, Sarsen, new Vector3(0f, 0.08f, 0f), new Vector3(3.8f, 0.34f, 3.8f), Quaternion.identity);
            for (int k = 0; k < 10; k++)
            {
                float a = k * 0.628f;
                r.Add(SolidShape.Box, k % 2 == 0 ? Sarsen : White, new Vector3(Mathf.Cos(a) * 1f, 0.6f, Mathf.Sin(a) * 1f), new Vector3(0.32f, 0.9f, 0.68f), Quaternion.Euler(0f, -a * Mathf.Rad2Deg, 0f));
            }
            r.Add(SolidShape.Round, ChalkParts.Spring, new Vector3(0f, 0.5f, 0f), new Vector3(1.75f, 0.2f, 1.75f), Quaternion.identity);
            foreach (float x in new[] { -1.15f, 1.15f }) ChalkParts.Bar(r, Dark, new Vector3(x, 0.1f, 0f), new Vector3(x, 2.7f, 0f), 0.2f, SolidShape.Box);
            ChalkParts.Bar(r, Oak, new Vector3(-1.2f, 1.9f, 0f), new Vector3(1.5f, 1.9f, 0f), 0.28f);
            r.Add(SolidShape.Round, Rope, new Vector3(0f, 1.9f, 0f), new Vector3(0.42f, 0.7f, 0.42f), Quaternion.Euler(0f, 0f, 90f));
            ChalkParts.Bar(r, Rope, new Vector3(0f, 1.8f, 0.14f), new Vector3(0f, 1.1f, 0.14f), 0.04f);
            r.Add(SolidShape.Round, Oak, new Vector3(0f, 0.95f, 0.14f), new Vector3(0.36f, 0.34f, 0.36f), Quaternion.identity);
            r.Add(SolidShape.Pyramid, Straw, new Vector3(0f, 3.2f, 0f), new Vector3(3.4f, 1.3f, 2.4f), Quaternion.identity);
        });
        l.Piece("standing sarsen", l.On(P(-1.4f, -4.8f)), 20f, r =>
        {
            var g = new Grown(r);
            float[] wide = { 1.02f, 0.94f, 1f, 1.08f, 0.96f, 0.6f, 0.04f };
            g.Sheet(8, 6, (i, j) =>
            {
                float a = 6.2832f * (i + 0.5f) / 8f, t = Mathf.Min(1f, j / 5f), square = 1f / Mathf.Max(Mathf.Abs(Mathf.Cos(a)), Mathf.Abs(Mathf.Sin(a))) * 0.86f, lump = 1f + 0.13f * (U(i * 7 + j * 3, 9072) - 0.5f);
                return new Vector3(Mathf.Cos(a) * 0.86f * wide[j] * square * lump + 0.24f * t, -0.3f + 3.5f * t + (j >= 5 ? 0.42f * Mathf.Cos(a) * wide[j] : 0f), Mathf.Sin(a) * 0.36f * wide[j] * square * lump);
            }, (i, j) => U(i * 5 + j, 9073) < 0.8f ? Sarsen : ChalkParts.OldLime, true);
        });
        (float x, float z, float turn, string trade, string awning)[] stalls = { (-10.4f, -5f, 235f, "cheesemonger", Blue), (-12f, 5.6f, 300f, "tailor", Pale), (-3f, 10f, 0f, "glover", Gold), (2.6f, 9.6f, 10f, "herb woman", Blue), (5.4f, -9.6f, 170f, "baker", Pale), (-5.6f, -10.2f, 195f, "tailor", Wool) };
        int n = 0;
        foreach (var (x, z, turn, trade, awning) in stalls)
        {
            int k = n++;
            l.Stand(ChalkThings.Piece("wool stall", 2.8f, 1.7f, 50 + k, r =>
            {
                r.Box(Oak, new Vector3(0.1f, 0.78f, 0.1f), new Vector3(2.7f, 0.86f, 0.95f));
                r.Box(k % 2 == 0 ? Pale : Wool, new Vector3(0.14f, 0.3f, 0.07f), new Vector3(2.66f, 0.8f, 0.1f));
                foreach (float a in new[] { 0.06f, 2.74f })
                {
                    ChalkParts.Bar(r, Ash, new Vector3(a, -0.2f, 0.08f), new Vector3(a, 2.25f, 0.02f), 0.08f);
                    ChalkParts.Bar(r, Ash, new Vector3(a, -0.2f, 1.6f), new Vector3(a, 2.75f, 1.62f), 0.08f);
                }
                var g = new Grown(r);
                ChalkParts.TwoSided(g, 6, 3, (i, j) => { float t = Mathf.Min(1f, j / 2f), a = -0.15f + 3.1f * i / 6f; return j == 3 ? new Vector3(a, 1.98f + (i % 2 == 0 ? 0f : 0.1f), -0.3f) : new Vector3(a, Mathf.Lerp(2.8f, 2.24f, t) - 0.12f * Mathf.Sin(Mathf.PI * i / 6f) - 0.06f * Mathf.Sin(Mathf.PI * t), Mathf.Lerp(1.8f, -0.28f, t)); }, awning);
                ChalkThings.Wares(r, trade, 0.2f, 2.6f, 0.86f, 0.5f, 50 + k);
                ChalkParts.Basket(r, new Vector3(0.4f, 0f, 1.3f), 0.5f, 0.4f, Wool);
                ChalkParts.Lamp(r, new Vector3(1.4f, 2.3f, 0.3f), 0.25f, 0.8f);
            }), P(x, z), turn);
        }
        l.Piece("hurdle fold", l.On(P(-9.6f, -0.6f)), 12f, r =>
        {
            ChalkThings.Hurdles(r, 3.4f, 2.6f, 1.05f);
            r.Box(Straw, new Vector3(0.1f, 0f, 0.1f), new Vector3(3.3f, 0.05f, 2.5f));
            for (int k = 0; k < 5; k++) Sheep(r, new Vector3(0.6f + 0.62f * k - (k > 2 ? 1.5f : 0f), 0f, k > 2 ? 1.9f : 0.75f), 40f + 63f * k, k);
        });
        l.Piece("cart", l.On(P(-13.4f, -1.4f)), 105f, Cart);
        l.Stand(Bench(), P(-2.8f, 1.2f), 90f);
        l.Stand(Bench(), P(1.4f, -6.6f), 200f);
    }

    public static void Sheep(KitRecipe r, Vector3 at, float turn, int k)
    {
        var by = Quaternion.Euler(0f, turn, 0f);
        void Add(SolidShape s, string look, Vector3 p, Vector3 size, float tip = 0f) => r.Add(s, look, at + by * p, size, by * Quaternion.Euler(tip, 0f, 0f));
        Add(SolidShape.Box, Wool, new Vector3(0f, 0.5f, 0f), new Vector3(0.38f, 0.34f, 0.72f));
        Add(SolidShape.Dome, Wool, new Vector3(0f, 0.66f, 0f), new Vector3(0.54f, 0.34f, 0.92f));
        Add(SolidShape.Box, k % 3 == 0 ? Flint : Linen, new Vector3(0f, k % 2 == 0 ? 0.8f : 0.5f, 0.52f), new Vector3(0.17f, 0.2f, 0.28f), k % 2 == 0 ? 10f : 50f);
        foreach (int s in new[] { -1, 1 }) foreach (float z in new[] { -0.24f, 0.24f }) Add(SolidShape.Box, Flint, new Vector3(0.13f * s, 0.17f, z), new Vector3(0.07f, 0.36f, 0.07f));
    }

    static void Cart(KitRecipe r)
    {
        r.Box(Oak, new Vector3(-0.75f, 0.72f, -1.3f), new Vector3(0.75f, 0.82f, 1.3f));
        foreach (float x in new[] { -0.75f, 0.69f }) r.Box(Grey, new Vector3(x, 0.82f, -1.3f), new Vector3(x + 0.06f, 1.25f, 1.3f));
        foreach (int s in new[] { -1, 1 })
        {
            r.Add(SolidShape.Round, Oak, new Vector3(s * 0.9f, 0.6f, 0f), new Vector3(1.2f, 0.1f, 1.2f), Quaternion.Euler(0f, 0f, 90f));
            r.Add(SolidShape.Round, Dark, new Vector3(s * 0.94f, 0.6f, 0f), new Vector3(0.95f, 0.08f, 0.95f), Quaternion.Euler(0f, 0f, 90f));
            ChalkParts.Bar(r, Ash, new Vector3(s * 0.5f, 0.76f, 1.2f), new Vector3(s * 0.45f, 0.2f, 3.1f), 0.09f, SolidShape.Box);
        }
        foreach (var (x, y, z) in new[] { (-0.3f, 0.82f, -0.7f), (0.32f, 0.82f, -0.2f), (-0.25f, 0.82f, 0.5f), (0.1f, 1.35f, -0.4f) }) ChalkParts.Sack(r, new Vector3(x, y, z), 0.75f, 0.7f, 0.7f, Wool, 30f * x, 4);
    }

    static void Greens(Laid l)
    {
        var g = l.plan.Square(ChalkQuarter.ClothGreen);
        Vector2 P(float x, float z) => g.at + new Vector2(x, z);
        KitRecipe See() => ChalkThings.Piece("oak seesaw", 3.6f, 0.6f, 1, r =>
        {
            r.Box(Sarsen, new Vector3(1.5f, -0.1f, 0.05f), new Vector3(2.1f, 0.42f, 0.55f));
            ChalkParts.Slat(r, Oak, new Vector3(0f, 0.72f, 0.3f), new Vector3(3.6f, 0.2f, 0.3f), 0.34f, 0.08f, Vector3.up);
            foreach (float t in new[] { 0.14f, 0.86f }) ChalkParts.Bar(r, Ash, new Vector3(3.6f * t, Mathf.Lerp(0.72f, 0.2f, t), 0.3f), new Vector3(3.6f * t, Mathf.Lerp(0.72f, 0.2f, t) + 0.4f, 0.3f), 0.06f, SolidShape.Box);
        });
        l.Stand(See(), P(-3f, -5f), 25f);
        l.Piece("tree swing", l.On(P(3.4f, 5f)), 70f, r =>
        {
            foreach (int s in new[] { -1, 1 }) foreach (int e in new[] { -1, 1 }) ChalkParts.Bar(r, Ash, new Vector3(s * 1.7f, -0.2f, e * 1.1f), new Vector3(s * 1.5f, 3.1f, 0f), 0.13f);
            ChalkParts.Bar(r, Ash, new Vector3(-1.8f, 3.1f, 0f), new Vector3(1.8f, 3.1f, 0f), 0.14f);
            foreach (float x in new[] { -0.75f, 0.75f })
            {
                foreach (float q in new[] { -0.24f, 0.24f }) ChalkParts.Bar(r, Rope, new Vector3(x + q, 3.05f, 0f), new Vector3(x + q, 0.62f, x * 0.5f), 0.035f, SolidShape.Box);
                r.Box(Oak, new Vector3(x - 0.3f, 0.56f, x * 0.5f - 0.13f), new Vector3(x + 0.3f, 0.62f, x * 0.5f + 0.13f));
            }
        });
        l.Piece("hurdle maze", l.On(P(-4.6f, 6f)), 10f, r =>
        {
            foreach (var (x, z, w, d) in new[] { (0f, 0f, 4.6f, 0f), (0f, 4.4f, 3.4f, 0f), (0f, 0f, 0f, 4.4f), (4.6f, 0f, 0f, 4.4f), (1.2f, 1.2f, 2.3f, 0f), (1.2f, 1.2f, 0f, 2.1f), (2.4f, 3.2f, 1.1f, 0f) })
            {
                Vector3 a = new(x - 2.3f, 0f, z - 2.2f), b = a + new Vector3(w, 0f, d);
                for (int j = 0; j < 3; j++) ChalkParts.Slat(r, j % 2 == 0 ? Ash : Grey, a + Vector3.up * (0.14f + 0.24f * j), b + Vector3.up * (0.14f + 0.24f * j), 0.12f, 0.05f, Vector3.Cross(b - a, Vector3.up));
                int n = Mathf.Max(1, Mathf.RoundToInt((b - a).magnitude / 0.8f));
                for (int k = 0; k <= n; k++) { var p = Vector3.Lerp(a, b, (float)k / n); ChalkParts.Bar(r, Ash, p, p + Vector3.up * 0.82f, 0.06f, SolidShape.Box); }
            }
        });
        l.Stand(Bench(), P(4.6f, -3f), 100f);
        l.Stand(Bench(), P(-7.6f, 0f), 280f);
        for (int k = 0; k < 6; k++) { var p = P(5f - 1.1f * k, -9f + 0.5f * (k % 2)); l.Piece("stepping sarsen", l.On(p), 40f * k, r => r.Add(SolidShape.Dome, Sarsen, new Vector3(0f, 0.1f, 0f), new Vector3(0.7f, 0.5f, 0.6f), Quaternion.identity)); }
        l.Piece("grazing ewes", l.On(P(7f, 9f)), 0f, r => { for (int k = 0; k < 3; k++) Sheep(r, new Vector3(1.4f * k - 1.4f, 0.02f, 0.8f * (k % 2)), 70f + 80f * k, k * 2 + 1); });
        var c = l.plan.Square(ChalkQuarter.RowsGreen);
        l.Stand(See(), c.at + new Vector2(-3f, 0f), 340f);
        l.Piece("a toy ship", l.On(c.at + new Vector2(3.4f, 0.6f)), 60f, r =>
        {
            ChalkThings.Ship(r, new Vector3(0f, 0.15f, 0f), 5.6f);
            foreach (int e in new[] { -1, 1 }) for (int k = 0; k < 4; k++) ChalkParts.Slat(r, k % 2 == 0 ? Oak : CityLooks.FreshPlank, new Vector3(-1.9f, 0.5f + 0.24f * k, e * 0.62f), new Vector3(1.9f, 0.5f + 0.24f * k, e * 0.62f), 0.2f, 0.05f, new Vector3(0f, 0f, e));
        });
        l.Stand(Bench(), c.at + new Vector2(0f, 4.6f), 0f);
        l.Stand(Bench(), c.at + new Vector2(-6.6f, -3f), 230f);
        foreach (var (at, turn, n) in new[] { (new Vector2(232f, 353f), 80f, 3), (new Vector2(273f, 352f), 100f, 2), (new Vector2(352f, 288f), 20f, 2) })
            l.Piece("washing", l.On(at), turn, r =>
            {
                for (int k = 0; k <= n; k++) ChalkParts.Bar(r, Ash, new Vector3(2.4f * k, -0.3f, 0f), new Vector3(2.4f * k, 2.1f, 0f), 0.09f);
                for (int k = 0; k < n; k++)
                {
                    ChalkParts.Bar(r, Rope, new Vector3(2.4f * k, 2.05f, 0f), new Vector3(2.4f * k + 2.4f, 2.05f, 0f), 0.03f, SolidShape.Box);
                    ChalkParts.Cloth(r, new[] { Linen, Pale, Wool, Blue }[k % 4], new Vector3(2.4f * k + 0.2f, 2.03f, 0f), new Vector3(2.4f * k + 1.3f, 2.03f, 0f), 1.2f, k, 0.2f, 3);
                    ChalkParts.Cloth(r, new[] { Gold, Linen, Blue, Wool }[k % 4], new Vector3(2.4f * k + 1.45f, 2.03f, 0f), new Vector3(2.4f * k + 2.1f, 2.03f, 0f), 0.8f, k + 7, 0.2f, 2);
                }
            });
    }

    static readonly (float x, float z, int count)[] Flocks = { (372f, 330f, 9), (398f, 312f, 6), (330f, 372f, 5), (288f, 414f, 8), (442f, 296f, 7), (232f, 288f, 6), (402f, 400f, 6), (300f, 474f, 7) };

    static void Pasture(Laid l)
    {
        int n = 0;
        foreach (var (x, z, count) in Flocks)
            for (int k = 0; k < count; k++, n++)
            {
                float a = 6.283f * U(n, 9101), r = 7f * Mathf.Sqrt(U(n, 9102));
                var p = new Vector2(x + Mathf.Cos(a) * r, z + Mathf.Sin(a) * r);
                if (!l.plan.Free(p, 1f)) continue;
                int salt = n;
                l.Piece("a grazing ewe", l.On(p, 0.02f), 360f * U(n, 9103), q => Sheep(q, Vector3.zero, 0f, salt * 2 + (salt % 4 == 0 ? 0 : 1)));
            }
        foreach (var (x, z) in new[] { (384f, 296f), (300f, 426f), (218f, 276f), (424f, 420f) })
            l.Piece("hay rick", l.On(new Vector2(x, z), -0.1f), 20f * x, r =>
            {
                var g = new Grown(r);
                g.Sheet(10, 5, (i, j) => { float a = 0.6283f * i, t = j / 5f, wide = new[] { 1.7f, 1.95f, 2.05f, 1.7f, 0.9f, 0.05f }[j]; return new Vector3(Mathf.Cos(a) * wide, 4.4f * t, Mathf.Sin(a) * wide); }, (i, j) => (i * 3 + j) % 4 == 0 ? ChalkParts.OldStraw : CityLooks.HomeStraw, true);
                ChalkParts.Bar(r, Ash, new Vector3(1.4f, 0f, 1.4f), new Vector3(0.7f, 3.6f, 0.7f), 0.09f);
            });
    }

    static void HallYard(Laid l)
    {
        var s = l.plan.Square(ChalkQuarter.HallYard);
        Vector2 P(float x, float z) => s.at + new Vector2(x, z);
        l.Piece("cart", l.On(P(4f, -6.4f)), 60f, Cart);
        l.Piece("hurdle fold", l.On(P(-8.8f, -1.6f)), 0f, r =>
        {
            ChalkThings.Hurdles(r, 3f, 3f, 1.05f);
            r.Box(Straw, new Vector3(0.1f, 0f, 0.1f), new Vector3(2.9f, 0.05f, 2.9f));
            for (int k = 0; k < 4; k++) Sheep(r, new Vector3(0.8f + 1.3f * (k % 2), 0f, 0.8f + 1.3f * (k / 2)), 80f * k, k);
        });
        l.Stand(ChalkThings.Bales(61, 3, 2, 2), P(9.4f, -7.4f), 300f);
        l.Stand(Bench(), P(-6.4f, 6.6f), 320f);
        l.Stand(Trough(2.2f), P(-3f, 9.4f), 0f);
        for (int k = 0; k < 2; k++)
        {
            int e = k == 0 ? -1 : 1;
            var at = l.plan.Named(ChalkQuarter.TheHall);
            var p = at.at + at.front * (at.deep * 0.5f + 2.6f) + at.Across * e * 5.4f;
            l.Piece("a banner of the hall", l.On(p), 0f, r =>
            {
                r.Box(Sarsen, new Vector3(-0.4f, -0.4f, -0.4f), new Vector3(0.4f, 0.4f, 0.4f));
                ChalkParts.Bar(r, Ash, Vector3.zero, new Vector3(0f, 9.4f, 0f), 0.2f);
                var g = new Grown(r);
                ChalkParts.TwoSided(g, 3, 6, (i, j) => new Vector3(0.16f + 1.1f * i / 3f + 0.1f * Mathf.Sin(j * 0.9f), 9.2f - 0.9f * j, 0.16f * Mathf.Sin(i * 1.3f + j)), k == 0 ? Red : Blue);
                ChalkParts.Bar(r, Ash, new Vector3(0f, 9.25f, 0f), new Vector3(1.4f, 9.25f, 0f), 0.08f);
            });
        }
    }

    static void Bank(Laid l)
    {
        var b = l.plan.bank;
        float gone = 0f;
        for (int i = 1; i < b.Length; i++)
        {
            Vector2 p = b[i - 1], q = b[i], m = (p + q) * 0.5f;
            float length = Vector2.Distance(p, q);
            gone += length;
            if (l.plan.ways.Any(w => w.Nearest(m, out _) < w.half + length * 0.5f + 1.2f) || l.plan.towers.Any(t => Vector2.Distance(t, m) < 4f)) continue;
            int k = i;
            l.Piece("the bank's hedge", l.On(m), Mathf.Atan2((q - p).x, (q - p).y) * Mathf.Rad2Deg, r =>
            {
                float tip = -Mathf.Atan2(l.ground(q.x, q.y) - l.ground(p.x, p.y), length) * Mathf.Rad2Deg;
                r.Add(SolidShape.Box, CityLooks.LeafDeep, new Vector3(0f, 0.45f, 0f), new Vector3(0.9f, 1.1f, length + 0.3f), Quaternion.Euler(tip, 0f, 0f));
                for (int j = 0; j < 2; j++) ChalkParts.Bush(r, new Vector3(0.15f * (j * 2 - 1), 0.2f - Mathf.Tan(tip * Mathf.Deg2Rad) * length * (j - 0.5f) * 0.5f, length * (j - 0.5f) * 0.5f), new Vector3(1.5f, 1.5f + 0.6f * U(k * 3 + j, 9081), length * 0.72f), k * 2 + j);
            });
        }
        int n = 0;
        foreach (var t in l.plan.towers)
        {
            int k = n++;
            bool coast = k < 2;
            float high = coast ? 7.4f : 6.2f, wide = coast ? 5f : 4.4f, foot = Enumerable.Range(0, 8).Min(a => l.ground(t.x + Mathf.Cos(a * 0.785f) * wide * 0.5f, t.y + Mathf.Sin(a * 0.785f) * wide * 0.5f)) - 0.5f;
            l.Piece("bank tower", new Vector3(t.x, foot, t.y), 0f, r =>
            {
                r.Add(SolidShape.Smooth, Sarsen, new Vector3(0f, 0.7f, 0f), new Vector3(wide + 0.3f, 1.4f, wide + 0.3f), Quaternion.identity);
                int bands = 5;
                for (int j = 0; j < bands; j++) r.Add(SolidShape.Smooth, j % 2 == 0 ? White : Flint, new Vector3(0f, 1.4f + (high - 1.4f) * (j + 0.5f) / bands, 0f), new Vector3(wide * (1f - 0.02f * j), (high - 1.4f) / bands, wide * (1f - 0.02f * j)), Quaternion.identity);
                r.Add(SolidShape.Smooth, Sarsen, new Vector3(0f, high + 0.1f, 0f), new Vector3(wide + 0.5f, 0.24f, wide + 0.5f), Quaternion.identity);
                for (int j = 0; j < 6; j++) ChalkParts.Bar(r, Dark, new Vector3(Mathf.Cos(j * 1.047f), 0f, Mathf.Sin(j * 1.047f)) * wide * 0.44f + Vector3.up * high, new Vector3(Mathf.Cos(j * 1.047f), 0f, Mathf.Sin(j * 1.047f)) * wide * 0.44f + Vector3.up * (high + 2.1f), 0.2f, SolidShape.Box);
                r.Add(SolidShape.Cone, ChalkParts.OldStraw, new Vector3(0f, high + 3.6f, 0f), new Vector3(wide + 1.7f, 3.2f, wide + 1.7f), Quaternion.identity);
                r.Glow(SolidShape.Round, CityLooks.Glow, new Vector3(0f, high + 1.1f, 0f), new Vector3(0.6f, 0.7f, 0.6f), Quaternion.identity);
                r.Add(SolidShape.Round, White, new Vector3(0f, high + 0.5f, 0f), new Vector3(0.6f, 0.8f, 0.6f), Quaternion.identity);
            });
        }
        foreach (var name in new[] { ChalkQuarter.GateLane, ChalkQuarter.MillPath })
        {
            var w = l.plan.Way(name);
            float best = float.MaxValue, at = 0f;
            for (float s = 0f; s <= w.Length; s += 0.5f)
                for (int i = 1; i < b.Length; i++)
                {
                    float d = Vector2.Distance(w.At(s).at, (b[i] + b[i - 1]) * 0.5f);
                    if (d < best) (best, at) = (d, s);
                }
            var (p, along, _) = w.At(at);
            float half = w.half + 0.75f;
            bool great = name == ChalkQuarter.GateLane;
            l.Piece(great ? "Down Gate" : "Mill Gate", l.On(p), Mathf.Atan2(along.x, along.y) * Mathf.Rad2Deg, r =>
            {
                float high = great ? 4.4f : 3f;
                foreach (int e in new[] { -1, 1 })
                {
                    r.Box(Sarsen, new Vector3(e * half - 0.75f, -0.8f, -0.8f), new Vector3(e * half + 0.75f, 0.5f, 0.8f));
                    r.Box(Flint, new Vector3(e * half - 0.62f, 0.5f, -0.66f), new Vector3(e * half + 0.62f, high, 0.66f));
                    for (int j = 0; j < 6; j++) foreach (int q in new[] { -1, 1 }) ChalkParts.Patch(r, new ChalkFace(true, q * 0.66f, q), White, e * half - 0.62f, e * half - (j % 2 == 0 ? 0.1f : 0.32f), 0.55f + j * high * 0.14f, 0.5f + (j + 0.9f) * high * 0.14f, 0.012f);
                    r.Add(SolidShape.Pyramid, White, new Vector3(e * half, high + 0.4f, 0f), new Vector3(1.6f, 0.9f, 1.6f), Quaternion.identity);
                    for (int j = 0; j < 5; j++) ChalkParts.Slat(r, j % 2 == 0 ? Oak : Grey, new Vector3(e * (half - 0.66f), 0.3f + 0.4f * j, 0.7f), new Vector3(e * (half - 0.78f), 0.3f + 0.4f * j, 0.7f + w.half * 0.95f), 0.22f, 0.07f, new Vector3(e, 0f, 0f));
                    ChalkParts.Lamp(r, new Vector3(e * (half - 0.62f), high - 0.8f, -0.9f), 0.2f, 1.1f);
                    ChalkParts.Bar(r, Iron, new Vector3(e * (half - 0.62f), high - 0.8f, -0.6f), new Vector3(e * (half - 0.62f), high - 0.8f, -0.9f), 0.05f);
                }
                if (!great) return;
                r.Box(Dark, new Vector3(-half - 0.4f, high - 0.25f, -0.16f), new Vector3(half + 0.4f, high + 0.1f, 0.16f));
                r.Box(Flint, new Vector3(-1.2f, high + 0.12f, -0.08f), new Vector3(1.2f, high + 1.3f, 0.08f));
                foreach (int q in new[] { -1, 1 }) ChalkThings.HorseMark(r, new Vector3(0f, high + 0.7f, q * 0.1f), 0.0165f, Vector3.right, White);
            });
        }
    }

    static void Cliffs(Laid l)
    {
        for (int i = 0; i < 190; i++)
        {
            float a = 6.2832f * i / 190f;
            Vector2 way = new(Mathf.Sin(a), -Mathf.Cos(a)), p = new(320f, 380f);
            float lo = 100f, hi = 330f;
            for (int k = 0; k < 16; k++)
            {
                float mid = (lo + hi) * 0.5f;
                if (ChalkQuarterGround.Inland(p.x + way.x * mid, p.y + way.y * mid) > 0f) lo = mid;
                else hi = mid;
            }
            var at = p + way * (lo + 0.6f + 2.6f * U(i, 9091));
            if (at.y > 180f && at.x is > 236f and < 398f || at.y > 420f) continue;
            float size = 0.9f + 2.6f * U(i, 9092) * U(i, 9093);
            int salt = i;
            l.Piece("fallen chalk", new Vector3(at.x, -0.5f, at.y), 360f * U(i, 9094), r =>
            {
                for (int k = 0; k < 3; k++) r.Add(SolidShape.Box, k == 1 ? ChalkParts.OldLime : White, new Vector3(1.1f * size * (k - 1), 0.25f * size, 0.7f * size * (U(salt * 3 + k, 9095) - 0.5f)), new Vector3(1.1f, 0.8f + 0.5f * U(salt + k, 9096), 0.9f) * size * (1f - 0.2f * k), Quaternion.Euler(20f * U(salt + k, 9097), 90f * U(salt + k, 9098), 14f));
            });
        }
    }
}
