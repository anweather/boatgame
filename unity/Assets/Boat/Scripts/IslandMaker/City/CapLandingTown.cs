using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What makes the cap landing work as a town, out of doors (docs/design/studies/city-from-ground/quarters/cap/town/), each its own recipe of the mushroom wood's own stuff: the spring in the hill, the split-stem pipe that carries it down to the wells and the drip cords that feed the others, the washing stones at the brook, the children's greens with their play things (a root swing, a stump to slide from, caps to step on, a hollow stem, puffballs to bounce on, a plank to rock on, an old snail's shell to hide in) and their seats, the spawn beds, the boat slip where a great cap is carved into a hull, the dye yard, the eel landing, the row of standing stones and its hill gate, the lookout on the east gate cap, and the main street's lanterns.
public static class CapLandingTown
{
    const string Flesh = CapGrowth.Flesh, Shelf = CapGrowth.Shelf, Puff = CapGrowth.Puff, Moss = CapGrowth.Moss, Tuff = CapGrowth.Tuff, Dye = CapGrowth.Dye, Lantern = CapGrowth.Lantern;
    const float Round = 2f * Mathf.PI;
    public const float PipeHigh = 2.75f, PipeRound = 0.2f, LookoutTurn = -62f, StoneEvery = 6.4f, GateHalf = 2.1f;

    static readonly Vector2[] Edge = SettlementSums.Curve(new[] { new Vector2(170f, 108f), new(161f, 138f), new(158f, 180f), new(158f, 220f), new(161f, 262f), new(176f, 300f), new(208f, 330f), new(238f, 352f), new(266f, 361f), new(292f, 358f), new(326f, 364f), new(362f, 352f), new(392f, 322f), new(404f, 280f), new(402f, 226f), new(398f, 170f), new(405f, 104f) }, 6);

    static readonly Vector2[] Pipe = SettlementSums.Curve(new[] { new Vector2(280.4f, 342.2f), new(277.4f, 332f), new(276.4f, 318f), new(276f, 304f), new(276.4f, 292f), new(272f, 280f), new(268.4f, 268f), new(266.8f, 259f) }, 4)
        .Concat(SettlementSums.Curve(new[] { new Vector2(266.6f, 256.2f), new(269.6f, 246f), new(271f, 234f), new(274.6f, 222f), new(280.6f, 211f), new(284.4f, 200.2f) }, 4)).ToArray();

    static float U(int k, int n, int salt) => CapGrowth.U(k, n, salt);

    static KitRecipe Recipe(string what, int seed) => new(CapLandingKit.Id, what, BuildingRole.Street, true, 1f, 1f, seed);

    static Vector3 Way(float a, float y = 0f) => new(Mathf.Cos(a), y, Mathf.Sin(a));

    public static float OffEdge(Vector2 p) => SettlementSums.Nearest(Edge, p, out _);

    public static List<Vector2> PipeLine() => Pipe.ToList();

    public static List<Vector2> EdgeStones(CapLandingPlan p)
    {
        var gate = p.All(CapUse.Gate).First().at;
        var line = new List<Vector2>();
        float length = CapLanding.LengthOf(Edge);
        for (float s = 1f; s < length; s += StoneEvery)
        {
            var at = CapLanding.At(Edge, s + 1.2f * (U((int)s, 1, 8501) - 0.5f), out var way) ;
            at += new Vector2(way.y, -way.x) * (1.1f * (U((int)s, 2, 8501) - 0.5f));
            if (p.Height(at) > 0.25f && Vector2.Distance(at, gate) > 4.2f && p.Off(at) > 1.3f) line.Add(at);
        }
        return line;
    }

    public static void Lay(CapLandingPlan p, List<(KitRecipe, Vector3, float)> all, Func<Vector2, float> height)
    {
        Vector3 On(Vector2 at) => new(at.x, height(at), at.y);
        void Put(KitRecipe r, Vector2 at, float turn = 0f) => all.Add((r, On(at), turn));
        int n = 0;
        foreach (var at in EdgeStones(p)) Put(Stone(n, 2.2f + 1.7f * U(n, 3, 8501)), at, StoneTurn(at) + 26f * (U(n++, 4, 8501) - 0.5f));
        foreach (var g in p.All(CapUse.Gate)) Put(HillGate(), g.at, 90f - g.turn);
        PipeLaid(p, all, height);
        foreach (var w in p.All(CapUse.Water))
        {
            var to = p.ways.Where(o => o.kind != CapWay.Door).SelectMany(o => o.line).OrderBy(q => Vector2.Distance(q, w.at)).First();
            Put(w.figure == 2 ? Spring() : Well(p, w, height), w.at, FishingQuarter.Bearing((to - w.at).normalized));
        }
        foreach (var w in p.All(CapUse.Washing)) Put(WashingStones(), w.at, -90f);
        foreach (var g in p.All(CapUse.Green)) Green(p, g, Put, height);
        foreach (var g in p.All(CapUse.Garden)) Beds(g, Put, height);
        Put(BoatSlip(height), CapLanding.SlipHead);
        Put(DyeWorks(height), CapLanding.DyeYard);
        Put(Jetty(height), new Vector2(252f, 94f));
        LookoutPost(p, all, height);
        SeatsLaid(p, Put);
        Barrows(p, Put);
    }

    static void Barrows(CapLandingPlan p, Action<KitRecipe, Vector2, float> put)
    {
        int n = 0;
        var by = p.buildings.Where(b => !b.household.lived && b.kit != CapLandingKit.QueenHall).Select(b => (CapLanding.DoorOf(b), b.front)).ToList();
        by.Add((CapLanding.QuayHead + new Vector2(6f, 32f), Vector2.up));
        by.Add((CapLanding.SlipHead + new Vector2(2f, 4f), Vector2.up));
        by.Add((CapLanding.MarketAt + new Vector2(4f, -9f), Vector2.up));
        foreach (var (at, front) in by)
            for (int k = 0; k < 60; k++)
            {
                var q = at + front * (1f + 0.02f * k) + new Vector2(Mathf.Cos(2.39996f * k), Mathf.Sin(2.39996f * k)) * (1.2f + 0.05f * k);
                if (p.Off(q) < 0.75f || p.OffWalls(q) < 0.9f || p.OffPlaces(q) < 0.8f || p.stalls.Any(s => Vector2.Distance(s.at, q) < 2.4f)) continue;
                put(Barrow(n), q, 90f - Mathf.Atan2(front.y, front.x) * Mathf.Rad2Deg + 50f * (U(n++, 1, 8611) - 0.3f));
                break;
            }
    }

    public static KitRecipe Barrow(int number)
    {
        var r = Recipe("a barrow", 6200 + number);
        var g = new Grown(r);
        const float axle = 0.46f;
        foreach (float s in new[] { -1f, 1f })
        {
            g.Tube(new[] { new Vector3(s * 0.52f, axle, 0f), new Vector3(s * 0.64f, axle, 0f) }, _ => axle, 18, (_, j) => j % 2 == 0 ? CapGrowth.WornShelf : Shelf, (a, _) => 1f + 0.02f * CapGrowth.Wave(a, number, 3, 7));
            CapGrowth.Puffball(g, new Vector3(s * 0.68f, axle, 0f), 0.1f, number, CityLooks.CapFoot);
            g.Tube(new[] { new Vector3(s * 0.42f, 0.62f, -0.95f), new Vector3(s * 0.42f, 0.6f, 0.6f), new Vector3(s * 0.34f, 0.72f, 1.55f) }, _ => 0.035f, 6, (_, _) => Shelf);
            g.Tube(new[] { new Vector3(s * 0.36f, 0.6f, 0.75f), new Vector3(s * 0.38f, -0.02f, 0.8f) }, _ => 0.032f, 6, (_, _) => Shelf);
        }
        r.Begin(KitPart.Plank, Shelf);
        for (int k = 0; k < 5; k++) r.Add(SolidShape.Box, k % 2 == 0 ? Shelf : CapGrowth.WornShelf, new Vector3(-0.36f + 0.18f * k, 0.66f, -0.18f), new Vector3(0.17f, 0.04f, 1.6f), Quaternion.identity);
        if (number % 3 == 0) for (int k = 0; k < 4; k++) CapLandingWorks.Sack(g, new Vector3(k % 2 == 0 ? -0.2f : 0.22f, 0.68f, -0.6f + 0.5f * (k / 2)), 0.25f, number + k, k == 2 ? Dye : Puff);
        else if (number % 3 == 1) CapLandingWorks.Crate(r, g, new Vector3(0f, 0.68f, -0.25f), 90f, number);
        else for (int k = 0; k < 6; k++) CapGrowth.Little(g, new Vector3(-0.22f + 0.22f * (k % 3), 0.68f, -0.55f + 0.5f * (k / 3)), 0.5f, 0.2f, number * 7 + k, Lantern);
        return r;
    }

    static float StoneTurn(Vector2 at)
    {
        int k = Enumerable.Range(1, Edge.Length - 1).OrderBy(i => Vector2.Distance((Edge[i] + Edge[i - 1]) * 0.5f, at)).First();
        return FishingQuarter.Bearing((Edge[k] - Edge[k - 1]).normalized) - 90f;
    }

    static KitRecipe Stone(int number, float high)
    {
        var r = Recipe("a standing stone", 5000 + number);
        var g = new Grown(r);
        float wide = 0.4f + 0.16f * U(number, 5, 8501), lean = 0.9f * (U(number, 6, 8501) - 0.5f), skew = 0.5f * (U(number, 7, 8501) - 0.5f);
        g.Sheet(11, 9, (i, j) =>
        {
            float a = Round * i / 11f, t = Mathf.Min(1f, j / 7f), y = -0.5f + (high + 0.5f) * Mathf.Pow(t, 0.9f) + (j - 7f) * (j > 7 ? 0.035f : 0f), slim = (1.08f - 0.4f * Mathf.Pow(t, 1.6f)) * (j < 8 ? 1f : j == 8 ? 0.72f : 0.02f);
            float cut = 1f + 0.13f * CapGrowth.Wave(a, number, 2, 4) + 0.06f * CapGrowth.Wave(a + 5f * t, number + 1, 3, 6);
            return new Vector3(lean * t * t + Mathf.Cos(a) * wide * 1.45f * slim * cut, y + skew * Mathf.Cos(a) * slim * t * (t > 0.85f ? 1f : 0.3f), Mathf.Sin(a) * wide * 0.72f * slim * cut);
        }, (i, j) => (i + number) % 11 < 4 && j > 2 || j > 6 ? CapGrowth.WornTuff : Tuff, true);
        for (int k = 0; k < 3; k++) CapGrowth.Puffball(g, new Vector3(wide * (0.5f - 0.5f * k), 0.12f, wide * 0.9f), 0.12f + 0.06f * k, number + k, Moss);
        if (number % 4 != 0) return r;
        foreach (float s in new[] { -1f, 1f })
            for (int k = 0; k < 4; k++) CapGrowth.Puffball(g, new Vector3(lean * 0.6f + 0.09f * (k % 2), high * (0.5f + 0.1f * k), s * wide * 0.96f), 0.11f - 0.015f * k, k, Moss);
        r.Glow(SolidShape.Dome, Moss, new Vector3(0f, high * 0.66f, wide * 1.5f), Vector3.one * 0.7f, Quaternion.identity);
        return r;
    }

    static KitRecipe HillGate()
    {
        var r = Recipe("the hill gate", 5200);
        var g = new Grown(r);
        foreach (float s in new[] { -1f, 1f })
        {
            float x = s * GateHalf;
            g.Tube(new[] { new Vector3(x * 1.06f, -0.6f, 0f), new Vector3(x * 1.05f, 1.4f, 0f), new Vector3(x, 3.3f, 0f), new Vector3(x * 0.97f, 4.35f, 0f), new Vector3(x * 0.97f, 4.45f, 0f) }, t => t > 0.96f ? 0.4f : 0.72f - 0.16f * t, 10, (_, j) => s > 0f ? Tuff : CapGrowth.WornTuff, (a, t) => 1f + 0.12f * CapGrowth.Wave(a + 2f * t, 40 + (int)s, 2, 5));
            for (int k = 0; k < 7; k++) CapGrowth.Puffball(g, new Vector3(x + 0.1f * (k % 2) - s * 0.05f, 0.5f + 0.42f * k, -0.62f + 0.02f * k), 0.17f - 0.012f * k, k, Moss);
            r.Glow(SolidShape.Box, Moss, new Vector3(x, 1.7f, -1f), new Vector3(0.3f, 2f, 0.2f), Quaternion.identity);
            for (int k = 0; k < 3; k++) CapGrowth.Boulder(g, new Vector3(s * (GateHalf + 1.35f + 1.05f * k), 0.12f, 0.1f * k), new Vector3(0.62f, 0.75f - 0.17f * k, 0.5f), 30f * k, 70 + k, k % 2 == 0 ? Tuff : CapGrowth.WornTuff);
        }
        CapGrowth.Plate(g, new Vector3(0f, 4.55f, 0f), 3.5f, 1.15f, 0.42f, 2.6f, Quaternion.Euler(0f, 0f, 2f), 5201);
        foreach (float x in new[] { -1.9f, 0.4f, 2.1f }) CapGrowth.Little(g, new Vector3(x, 4.5f, 0.1f), 0.8f + 0.2f * x, 0.46f, 80 + (int)(x * 3f));
        CapLandingKit.Lamp(r, g, new Vector3(0f, 4.3f, 0f), 0.75f, 0.36f);
        foreach (float x in new[] { -1.1f, 1.1f }) CapLandingKit.Lamp(r, g, new Vector3(x, 4.3f, 0f), 0.4f, 0.17f);
        return r;
    }

    static float Fall(Vector2[] line, int k, Func<Vector2, float> height)
    {
        float low = float.MaxValue;
        for (int i = 0; i <= k; i++) low = Mathf.Min(low, Mathf.Max(height(line[i]) + PipeHigh, height(line[^1]) + 1.7f + 0.012f * (line.Length - 1 - i)));
        return low;
    }

    static void PipeLaid(CapLandingPlan p, List<(KitRecipe, Vector3, float)> all, Func<Vector2, float> height)
    {
        int half = Array.FindIndex(Pipe, q => Vector2.Distance(q, new Vector2(266.6f, 256.2f)) < 0.01f);
        foreach (var line in new[] { Pipe.Take(half).ToArray(), Pipe.Skip(half).ToArray() })
        {
            float length = CapLanding.LengthOf(line);
            int parts = Mathf.RoundToInt(length / 4.2f);
            var even = Enumerable.Range(0, parts + 1).Select(k => CapLanding.At(line, length * k / parts, out _)).ToArray();
            for (int k = 0; k < parts; k++)
            {
                float a = Fall(even, k, height), b = Fall(even, k + 1, height) + 0.05f;
                if (k == 0 && line[0] == Pipe[0]) a = Mathf.Min(a, height(even[0]) + 1.75f);
                if (k == parts - 1) b = height(even[^1]) + 1.62f;
                var foot = new Vector3(even[k].x, height(even[k]), even[k].y);
                all.Add((PipePart(k + (line[0] == Pipe[0] ? 0 : 100), new Vector3(0f, a - foot.y, 0f), new Vector3(even[k + 1].x - foot.x, b - foot.y, even[k + 1].y - foot.z), k > 0 && p.Off(even[k]) > 0.25f && p.OffWalls(even[k]) > 0.3f, k == parts - 1), foot, 0f));
            }
        }
    }

    static KitRecipe PipePart(int number, Vector3 a, Vector3 b, bool held, bool last)
    {
        var r = Recipe("the water pipe", 5300 + number);
        var g = new Grown(r);
        var way = (b - a).normalized;
        var side = Vector3.Cross(Vector3.up, way).normalized;
        var up = Vector3.Cross(way, side);
        b += way * 0.35f;
        Vector3 On(int i, int j, float round)
        {
            float t = j / 6f, turn = Mathf.PI * (1f + i / 8f), swell = 1f + 0.05f * CapGrowth.Wave(6f * t, number, 1, 4) - 0.1f * t;
            return Vector3.Lerp(a, b, t) - Vector3.up * (0.1f * Mathf.Sin(Mathf.PI * t)) + (side * Mathf.Cos(turn) + up * Mathf.Sin(turn)) * (round * swell);
        }
        g.Sheet(8, 6, (i, j) => On(i, j, PipeRound * 1.25f), (_, j) => j % 3 == 1 ? CityLooks.CapFoot : Flesh);
        g.Sheet(8, 6, (i, j) => On(i, j, PipeRound), (_, _) => CityLooks.CapGill, false, true);
        foreach (int i in new[] { 0, 8 }) g.Leaf(6, 1, (k, j) => On(i, k, PipeRound * (j == 0 ? 1f : 1.25f)), Puff);
        g.Leaf(1, 6, (i, j) => Vector3.Lerp(a, b, j / 6f) - Vector3.up * (0.1f * Mathf.Sin(Mathf.PI * j / 6f)) + side * (PipeRound * 0.9f * (i * 2f - 1f)) - up * 0.07f, CityLooks.FreshWater);
        if (last)
        {
            var from = b - up * 0.1f;
            g.Tube(new[] { from, from + way * 0.22f - Vector3.up * 0.25f, from + way * 0.3f - Vector3.up * 0.95f }, t => 0.085f - 0.03f * t, 7, (_, _) => CityLooks.FreshWater);
        }
        if (!held) return r;
        float lean = 0.12f * (U(number, 1, 8511) - 0.5f);
        g.Tube(new[] { new Vector3(lean, -0.4f, 0f), new Vector3(lean * 0.4f, a.y * 0.5f, 0f), a - Vector3.up * 0.3f }, t => 0.17f - 0.07f * t, 8, (_, j) => j < 2 ? CityLooks.CapFoot : Flesh, (q, t) => 1f + 0.05f * CapGrowth.Wave(q + t, number, 3, 6));
        g.Tube(new[] { a + side * 0.3f + up * 0.12f, a + side * 0.24f - up * 0.2f, a - up * 0.33f, a - side * 0.24f - up * 0.2f, a - side * 0.3f + up * 0.12f }, _ => 0.05f, 6, (_, _) => Shelf);
        if (number % 2 == 0) CapGrowth.Bracket(g, new Vector3(0f, a.y * 0.42f, 0.05f), 40f * number, 0.6f, 0.36f, 0.1f, number, 4f);
        for (int k = 0; k < 3; k++) CapGrowth.Puffball(g, new Vector3(0.14f, 0.15f + 0.24f * k, 0.05f * k), 0.1f - 0.02f * k, number + k, Moss);
        if (number % 3 == 1) CapGrowth.Rope(g, a - up * 0.24f + way * 0.8f, a - up * 0.24f + way * 1.9f, 0.3f, 0.045f, 7, Moss);
        return r;
    }

    public static void Basin(KitRecipe r, Grown g, float round, float high, int number)
    {
        var w = new WallForm { at = Vector3.zero, across = round, deep = round, square = 2f, low = 0f, high = high, thick = 0.26f, number = number, flare = 0.06f };
        CapGrowth.Stones(r, w, -0.35f, high, 0.12f, number);
        g.Sheet(28, 1, (i, j) => Way(Round * i / 28f) * (round - (j == 0 ? -0.2f : 0.24f)) + Vector3.up * (high + 0.02f + 0.02f * CapGrowth.Wave(Round * i / 28f, number, 3, 7)), (i, _) => i % 7 == 3 ? CapGrowth.WornTuff : Tuff, true);
        g.Sheet(28, 1, (i, j) => Way(Round * i / 28f) * (round - 0.24f) + Vector3.up * (j == 0 ? high + 0.02f : high - 0.5f), (_, _) => CityLooks.Damp, true, false);
        g.Leaf(28, 1, (i, j) => Way(Round * i / 28f) * ((round - 0.22f) * (1f - j)) + Vector3.up * (high - 0.2f), CityLooks.FreshWater);
    }

    public static void Crook(KitRecipe r, Grown g, Vector3 foot, float high, Vector3 way, float reach, float size)
    {
        var top = foot + Vector3.up * high;
        g.Tube(new[] { foot - Vector3.up * 0.3f, foot + Vector3.up * high * 0.5f - way * 0.06f, top - Vector3.up * 0.25f, top + way * reach * 0.35f + Vector3.up * 0.06f, top + way * reach * 0.8f, top + way * reach - Vector3.up * 0.18f }, t => 0.105f - 0.065f * t, 9, (_, j) => j < 2 ? CityLooks.CapFoot : Flesh);
        CapLandingKit.Lamp(r, g, top + way * reach - Vector3.up * 0.12f, size * 1.1f, size);
        CapGrowth.Bracket(g, foot + Vector3.up * high * 0.55f, 20f, 0.42f, 0.24f, 0.07f, (int)(high * 40f));
    }

    static KitRecipe Well(CapLandingPlan p, CapSpot o, Func<Vector2, float> height)
    {
        int number = 5500 + (int)(o.at.x + o.at.y);
        var r = Recipe("a well", number);
        var g = new Grown(r);
        Basin(r, g, 1.3f, 0.82f, number);
        r.Begin(KitPart.Stair, Tuff);
        for (int k = 0; k < 7; k++)
        {
            float a = Mathf.PI * 0.5f + 0.34f * (k - 3);
            r.Add(SolidShape.Box, k % 2 == 0 ? CapGrowth.WornTuff : Tuff, Way(a) * 1.78f + Vector3.up * 0.02f, new Vector3(0.62f, 0.34f, 0.62f), Quaternion.Euler(0f, 90f - a * Mathf.Rad2Deg, 0f));
        }
        foreach (var (a, size, full) in new[] { (0.5f, 0.24f, false), (0.72f, 0.19f, false), (2.7f, 0.22f, false) }) CapLandingWorks.Jar(r, g, Way(a) * 1.95f + Vector3.up * (a < 2f ? 0.16f : 0f), size, full);
        CapLandingWorks.Jar(r, g, Way(2.35f) * 1.28f + Vector3.up * 0.84f, 0.15f, false);
        g.Tube(new[] { Way(1.2f) * 0.7f + Vector3.up * 0.7f, Way(1.2f) * 1.55f + Vector3.up * 1.15f }, _ => 0.024f, 5, (_, _) => Shelf);
        CapGrowth.Puffball(g, Way(1.2f) * 0.66f + Vector3.up * 0.7f, 0.11f, 4, CityLooks.CapFoot);
        Crook(r, g, Way(-2.5f) * 1.62f, 2.5f, -Way(-2.5f), 0.95f, 0.24f);
        for (int k = 0; k < 5; k++) CapGrowth.Puffball(g, Way(-0.5f - 0.35f * k) * 1.52f + Vector3.up * 0.1f, 0.13f + 0.08f * U(k, 1, 8521), k, Moss);
        if (o.figure != 0) return r;
        float foot = height(o.at);
        var c = p.caps.OrderBy(c => Vector2.Distance(c.at + c.lean, o.at) / c.reach).First();
        float share = Vector2.Distance(c.at + c.lean, o.at) / c.reach, top = height(c.at) + c.high + 0.3f * c.dome * (1f - share * share) - 0.1f * c.reach - foot;
        var path = Enumerable.Range(0, 41).Select(k => new Vector3(0.13f * Mathf.Sin(0.5f * k) * (1f - k / 60f), Mathf.Lerp(1.35f, top + 0.9f, k / 40f), 0.13f * Mathf.Cos(0.43f * k) * (1f - k / 60f))).ToArray();
        g.Tube(path, t => 0.06f + 0.12f * t * t, 7, (_, _) => Moss + KitMesh.Worn, (a, t) => 1f + 0.3f * CapGrowth.Wave(a + 40f * t, number, 1, 4));
        g.Tube(path.Skip(24).Select(q => q + new Vector3(0.3f * (q.y - path[24].y) / top, 0f, 0.1f)).ToArray(), t => 0.03f + 0.06f * t, 6, (_, _) => Moss);
        for (int k = 1; k < 40; k++)
            if (U(number, k, 8522) < 0.62f) CapGrowth.Puffball(g, path[k] + new Vector3(0.09f * Mathf.Sin(2.4f * k), 0f, 0.09f * Mathf.Cos(2.4f * k)), 0.07f + 0.1f * U(number, k, 8523) * (0.6f + k / 40f), k, U(number, k, 8524) < 0.3f ? Moss + KitMesh.Worn : Moss);
        g.Tube(new[] { path[0] + Vector3.up * 0.1f, path[0] - Vector3.up * 0.75f }, t => 0.045f - 0.015f * t, 6, (_, _) => CityLooks.FreshWater);
        for (int k = 0; k < 3; k++) r.Glow(SolidShape.Dome, Moss, path[3 + 9 * k] + Vector3.forward * 0.3f, Vector3.one * 0.7f, Quaternion.identity);
        return r;
    }

    static KitRecipe Spring()
    {
        var r = Recipe("the spring", 5400);
        var g = new Grown(r);
        foreach (var (x, z, w, h) in new[] { (-1.9f, -1.5f, 1.3f, 1.7f), (0f, -2.3f, 1.7f, 2.7f), (1.9f, -1.6f, 1.25f, 1.9f), (-0.9f, -2.7f, 1.4f, 3.1f), (1f, -2.9f, 1.5f, 2.6f), (2.7f, -0.4f, 0.8f, 0.9f), (-2.7f, -0.3f, 0.85f, 0.8f) })
            CapGrowth.Boulder(g, new Vector3(x, h * 0.24f, z), new Vector3(w, h, w * 0.85f), 50f * x, (int)(x * 9f + z * 5f) + 60, x > 0f ? Tuff : CapGrowth.WornTuff);
        Basin(r, g, 1.25f, 0.62f, 5401);
        g.Tube(new[] { new Vector3(0f, 1.75f, -1.5f), new Vector3(0f, 1.62f, -0.8f), new Vector3(0f, 1.52f, -0.35f) }, _ => 0.17f, 9, (_, _) => Flesh, null, false);
        g.Tube(new[] { new Vector3(0f, 1.56f, -0.5f), new Vector3(0f, 1.4f, -0.12f), new Vector3(0f, 0.4f, 0.02f) }, t => 0.12f - 0.03f * t, 8, (_, _) => CityLooks.FreshWater);
        for (int k = 0; k < 14; k++) CapGrowth.Puffball(g, new Vector3(-1.8f + 0.28f * k, 0.5f + 1.7f * U(k, 1, 8531), -0.95f - 0.35f * U(k, 2, 8531)), 0.12f + 0.12f * U(k, 3, 8531), k, Moss);
        r.Glow(SolidShape.Dome, Moss, new Vector3(-0.9f, 1.4f, -0.4f), Vector3.one * 1.1f, Quaternion.identity);
        r.Glow(SolidShape.Dome, Moss, new Vector3(1f, 1.2f, -0.4f), Vector3.one * 1.1f, Quaternion.identity);
        CapGrowth.Little(g, new Vector3(-2.3f, 0f, 0.4f), 2.6f, 1.2f, 41);
        CapGrowth.Little(g, new Vector3(1.4f, 2.2f, -2.2f), 2.2f, 1.1f, 42);
        CapGrowth.Little(g, new Vector3(-0.4f, 3f, -2.6f), 1.6f, 0.8f, 43);
        foreach (float a in new[] { 0.9f, 1.3f, 2.4f }) CapLandingWorks.Jar(r, g, Way(a) * 1.75f, 0.2f + 0.03f * a, false);
        return r;
    }

    static KitRecipe WashingStones()
    {
        var r = Recipe("the washing stones", 5450);
        var g = new Grown(r);
        r.Begin(KitPart.Footing, Tuff);
        for (int k = 0; k < 4; k++)
        {
            float x = -2.1f + 1.4f * k;
            r.Add(SolidShape.Box, k % 2 == 0 ? CapGrowth.WornTuff : Tuff, new Vector3(x, 0.12f, 0.5f), new Vector3(1.2f, 0.2f, 1.25f), Quaternion.Euler(17f, 4f * (k % 2), 0f));
            CapGrowth.Puffball(g, new Vector3(x + 0.1f, 0.28f, -0.55f), 0.26f, k, k % 2 == 0 ? Puff : CityLooks.CapFoot);
            if (k % 2 == 0) CapLandingWorks.Sack(g, new Vector3(x + 0.65f, 0f, -0.6f), 0.22f, k, k == 0 ? Dye : Puff);
            CapLandingKit.Cloth(g, new Vector3(x - 0.3f, 0.36f, 0.3f), new Vector3(x + 0.35f, 0.36f, 0.35f), 0.3f, k == 1 ? Dye : k == 2 ? CityLooks.Linen : Puff, k);
        }
        return r;
    }

    static void Green(CapLandingPlan p, CapSpot green, Action<KitRecipe, Vector2, float> put, Func<Vector2, float> height)
    {
        int number = (int)(green.at.x * 3f);
        var things = green.figure switch
        {
            0 => new (string what, float room)[] { ("slide", 2.7f), ("swing", 2.5f), ("steps", 1.9f), ("bounce", 1.6f), ("rock", 1.5f) },
            1 => new (string, float)[] { ("swing", 2.5f), ("steps", 1.9f), ("bounce", 1.6f), ("rock", 1.5f) },
            2 => new (string, float)[] { ("shell", 1.9f), ("bounce", 1.6f), ("steps", 1.9f) },
            3 => new (string, float)[] { ("hollow", 2f), ("swing", 2.5f), ("rock", 1.5f), ("bounce", 1.6f) },
            _ => new (string, float)[] { ("shell", 1.9f), ("steps", 1.9f), ("rock", 1.5f) },
        };
        var stood = new List<(Vector2 at, float room)>();
        bool Holds(Vector2 at, float room) => p.Off(at) > room * 0.8f && p.OffWalls(at) > room && Vector2.Distance(at, green.at) + room * 0.7f < green.reach + 0.4f && stood.All(s => Vector2.Distance(s.at, at) > s.room + room);
        foreach (var (what, room) in things)
            for (int k = 0; k < 160; k++)
            {
                float a = number + 2.39996f * k, off = green.reach * Mathf.Sqrt((k + 0.5f) / 160f);
                var at = green.at + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * (green.reach * 0.9f - off * 0.85f);
                if (!Holds(at, room)) continue;
                stood.Add((at, room));
                put(PlayThing(what, number, q => height(at + q) - height(at)), at, 0f);
                break;
            }
        int seats = 0;
        for (int k = 0; k < 36 && seats < 4; k++)
        {
            float a = number * 0.7f + 2.39996f * k;
            var out_ = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            var at = green.at + out_ * (green.reach - 0.2f);
            if (p.Off(at) < 0.9f || p.OffWalls(at) < 1.1f || stood.Any(s => Vector2.Distance(s.at, at) < s.room + 0.9f)) continue;
            stood.Add((at, 3.2f));
            put(CapLandingWorks.Thing(8, number + k, Standing.Middle), at, FishingQuarter.Bearing(-out_));
            seats++;
        }
        for (int k = 0; k < 44; k++)
        {
            float a = Round * k / 44f;
            var at = green.at + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * (green.reach + 0.35f + 0.4f * U(number, k, 8541));
            if (U(number, k, 8542) < 0.3f || p.Off(at) < 0.35f || p.OffWalls(at) < 0.4f || stood.Any(s => Vector2.Distance(s.at, at) < 1f)) continue;
            var r = Recipe("the hem of a green", number * 50 + k);
            var g = new Grown(r);
            if (k % 4 == 1) CapGrowth.Puffball(g, new Vector3(0f, 0.1f, 0f), 0.24f + 0.12f * U(number, k, 8543), k, k % 8 == 1 ? Moss : Puff);
            else if (k % 4 == 3) CapGrowth.Boulder(g, new Vector3(0f, 0.05f, 0f), new Vector3(0.28f, 0.24f, 0.36f), 40f * k, k, CapGrowth.WornTuff);
            else CapGrowth.Little(g, Vector3.zero, 0.34f + 0.4f * U(number, k, 8544), 0.24f + 0.12f * U(number, k, 8545), k, k % 11 == 0 ? Lantern : null);
            put(r, at, 0f);
        }
        foreach (float turn in new[] { 0.6f, 3.6f, 2.1f, 5.1f, 1.4f, 4.4f })
        {
            var out_ = new Vector2(Mathf.Cos(number + turn), Mathf.Sin(number + turn));
            var at = green.at + out_ * (green.reach + 0.2f);
            if (p.Off(at) < 0.3f || p.OffWalls(at) < 0.5f || stood.Any(s => Vector2.Distance(s.at, at) < 1.1f)) continue;
            var r = Recipe("a green's lamp", number);
            Crook(r, new Grown(r), Vector3.zero, 2.6f, new Vector3(-out_.x, 0f, -out_.y), 0.9f, 0.27f);
            put(r, at, 0f);
            break;
        }
    }

    public static KitRecipe PlayThing(string what, int number, Func<Vector2, float> ground)
    {
        var r = Recipe("a play thing: " + what, number);
        var g = new Grown(r);
        float G(float x, float z) => ground(new Vector2(x, z));
        switch (what)
        {
            case "swing":
                var arch = Enumerable.Range(0, 17).Select(k =>
                {
                    float t = k / 16f, x = -2.7f * Mathf.Cos(Mathf.PI * t);
                    return new Vector3(x, k is 0 or 16 ? G(x, 0f) - 0.4f : 3.5f * Mathf.Pow(Mathf.Max(0f, Mathf.Sin(Mathf.PI * t)), 0.42f) + 0.12f * Mathf.Sin(8f * t), 0.35f * Mathf.Sin(5f * t));
                }).ToArray();
                g.Tube(arch, t => 0.17f + 0.15f * Mathf.Pow(Mathf.Abs(2f * t - 1f), 3f), 11, (i, j) => j < 4 || j > 14 || i % 5 == 0 ? CityLooks.CapFoot : Flesh, (a, t) => 1f + 0.07f * CapGrowth.Wave(a + 6f * t, number, 3, 6));
                foreach (var (x, back) in new[] { (-0.95f, 0.5f), (0.95f, -0.15f) })
                {
                    float up = 3.32f, seat = 0.55f + 0.18f * Mathf.Abs(back);
                    foreach (float s in new[] { -0.3f, 0.3f }) CapGrowth.Rope(g, new Vector3(x + s * 0.7f, up, 0.2f), new Vector3(x + s, seat, 0.2f + back), 0f, 0.045f, 4);
                    CapGrowth.Cap(g, new CapForm { at = new Vector3(x, seat - 0.02f, 0.2f + back), reach = 0.4f, high = 0.14f, inner = 0.05f, droop = 0.04f, number = number + (int)x, sides = 14, rings = 4, skin = x > 0f ? CityLooks.CapSkin : CityLooks.CapRim });
                }
                for (int k = 0; k < 5; k++) CapGrowth.Puffball(g, arch[3 + 2 * k] + Vector3.up * 0.2f, 0.14f + 0.06f * U(number, k, 8551), k, Moss);
                CapLandingKit.Lamp(r, g, arch[8], 0.5f, 0.2f);
                break;
            case "slide":
                const float high = 2f;
                float low = G(0f, 0f);
                g.Tube(new[] { new Vector3(0f, low - 0.5f, 0f), new Vector3(0f, 0.7f, 0f), new Vector3(0f, high - 0.12f, 0f), new Vector3(0f, high, 0f) }, t => t < 0.2f ? 1.5f : t > 0.97f ? 0.98f : 1.12f, 18, (_, j) => j < 2 ? CityLooks.CapFoot : j > 3 ? Puff : Flesh, (a, t) => 1f + 0.06f * CapGrowth.Wave(a, number, 3, 7));
                for (int k = 0; k < 8; k++)
                {
                    float a = 0.9f + 0.42f * k, y = 0.24f * (k + 1);
                    CapGrowth.Bracket(g, Way(a, 0f) * 0.95f + Vector3.up * y, 90f - a * Mathf.Rad2Deg, 0.74f, 0.78f, 0.2f, number + k, 0f, true, k % 2 == 0 ? Shelf : CapGrowth.WornShelf, 6, 1);
                }
                Vector3 Slid(float t, int i, float round)
                {
                    float x = -0.7f - 3.5f * t, y = Mathf.Lerp(high - 0.02f, G(-4.2f, 0f) + 0.24f, Mathf.Pow(t, 0.85f) * (1f - 0.12f * Mathf.Sin(Mathf.PI * t))), a = Mathf.PI * (1f + i / 8f);
                    return new Vector3(x, y + 0.42f * round * Mathf.Sin(a) + 0.12f, Mathf.Cos(a) * round * 0.5f);
                }
                g.Sheet(8, 10, (i, j) => Slid(j / 10f, i, 1.16f), (_, _) => CityLooks.CapSkin);
                g.Sheet(8, 10, (i, j) => Slid(j / 10f, i, 1f), (_, _) => Puff, false, true);
                foreach (int i in new[] { 0, 8 }) g.Leaf(10, 1, (k, j) => Slid(k / 10f, i, j == 0 ? 1f : 1.16f), CityLooks.CapRim);
                foreach (float a in new[] { 0.35f, -0.35f, -1.05f, 1.05f, -1.75f })
                {
                    if (a > 0.6f) continue;
                    var at = Way(a) * 0.9f + Vector3.up * high;
                    g.Tube(new[] { at - Vector3.up * 0.1f, at + Vector3.up * 0.75f }, _ => 0.04f, 6, (_, _) => Shelf);
                }
                foreach (var (a, b) in new[] { (0.35f, -0.35f), (-0.35f, -1.05f), (-1.05f, -1.75f) }) CapGrowth.Rope(g, Way(a) * 0.9f + Vector3.up * (high + 0.7f), Way(b) * 0.9f + Vector3.up * (high + 0.7f), 0.05f, 0.04f, 3);
                CapGrowth.Little(g, new Vector3(0.1f, high - 0.05f, -0.55f), 2.3f, 1.5f, number);
                break;
            case "steps":
                for (int k = 0; k < 7; k++)
                {
                    float a = 0.75f * k, y = 0.26f + 0.11f * k, out_ = 1.35f;
                    var at = new Vector3(Mathf.Cos(a) * out_, 0f, Mathf.Sin(a) * out_);
                    at.y = G(at.x, at.z);
                    g.Tube(new[] { at - Vector3.up * 0.2f, at + Vector3.up * (y - 0.06f) }, t => 0.17f - 0.04f * t, 8, (_, _) => Flesh);
                    CapGrowth.Plate(g, at + Vector3.up * y, 0.42f, 0.4f, 0.12f, 2f, Quaternion.identity, number + k);
                }
                break;
            case "bounce":
                foreach (var (x, z, size) in new[] { (0f, 0f, 0.82f), (1.05f, 0.5f, 0.58f), (-0.4f, 1.1f, 0.48f), (-0.95f, -0.55f, 0.4f), (0.55f, -0.95f, 0.34f) })
                    CapGrowth.Puffball(g, new Vector3(x, G(x, z) + size * 0.32f, z), size, number + (int)(x * 9f), size > 0.45f ? Puff : CityLooks.CapRim);
                break;
            case "rock":
                CapGrowth.Puffball(g, new Vector3(0f, 0.18f, 0f), 0.46f, number, CityLooks.CapFoot);
                r.Begin(KitPart.Plank, Shelf);
                r.Add(SolidShape.Box, CapGrowth.WornShelf, new Vector3(0f, 0.62f, 0f), new Vector3(3f, 0.07f, 0.34f), Quaternion.Euler(0f, 0f, 9f));
                foreach (float s in new[] { -1f, 1f }) g.Tube(new[] { new Vector3(s * 1.12f, 0.62f + s * 0.18f, -0.14f), new Vector3(s * 1.12f, 0.96f + s * 0.18f, 0f), new Vector3(s * 1.12f, 0.62f + s * 0.18f, 0.14f) }, _ => 0.022f, 5, (_, _) => Shelf);
                break;
            case "hollow":
                Vector3 Log(int i, int j, float round)
                {
                    float a = Round * i / 18f, t = j / 8f, x = -1.8f + 3.6f * t;
                    return new Vector3(x, G(x, 0f) + 0.62f + Mathf.Sin(a) * round * (1f + 0.05f * CapGrowth.Wave(a, number, 3, 6)), Mathf.Cos(a) * round * (1f + 0.05f * CapGrowth.Wave(a, number, 3, 6)) + 0.2f * Mathf.Sin(2f * t));
                }
                g.Sheet(18, 8, (i, j) => Log(i, j, 0.78f), (_, j) => j is 0 or 7 ? CityLooks.CapFoot : Flesh, true, true);
                g.Sheet(18, 8, (i, j) => Log(i, j, 0.62f), (_, _) => CityLooks.CapGill, true);
                foreach (int j in new[] { 0, 8 }) g.Leaf(18, 1, (i, k) => Log(i, j, k == 0 ? 0.62f : 0.78f), Puff);
                for (int k = 0; k < 6; k++) CapGrowth.Puffball(g, Log(4 + k % 3, 1 + k, 0.76f), 0.13f + 0.08f * U(number, k, 8561), k, Moss);
                CapGrowth.Little(g, Log(5, 6, 0.74f), 0.8f, 0.4f, number);
                CapGrowth.Little(g, Log(4, 3, 0.74f), 0.55f, 0.3f, number + 1);
                r.Glow(SolidShape.Dome, Moss, new Vector3(0f, 1.6f, 0f), Vector3.one * 0.5f, Quaternion.identity);
                break;
            default:
                Shell(g, new Vector3(0f, 0f, 0f), 1f, number);
                r.Glow(SolidShape.Dome, Lantern, new Vector3(0.9f, 1f, 0.9f), Vector3.one * 0.4f, Quaternion.identity);
                break;
        }
        return r;
    }

    public static void Shell(Grown g, Vector3 at, float size, int number)
    {
        const int along = 44, sides = 16;
        float Tone(float t) => Mathf.Pow(t, 1.7f);
        Vector3 Middle(float t)
        {
            float a = -0.55f - 5.2f * Mathf.PI * (1f - t), out_ = 1.02f * Tone(t);
            return new Vector3(Mathf.Cos(a) * out_, Mathf.Sin(a) * out_, 0.85f * (1f - Tone(t)) - 0.35f);
        }
        float Wide(float t) => 0.05f + 0.78f * Tone(t);
        Vector3 On(int i, int j, float share)
        {
            float t = 0.12f + 0.88f * j / along, a = Round * i / sides;
            var m = Middle(t);
            var out_ = new Vector3(m.x, m.y, 0f).normalized;
            var p = m + (out_ * Mathf.Cos(a) + Vector3.forward * Mathf.Sin(a)) * (Wide(t) * share * (1f + 0.03f * Mathf.Sin(40f * t)));
            p.y = Mathf.Max(p.y + 1.18f, 0.02f);
            return at + p * size;
        }
        g.Leaf(1, 1, (i, j) => at, Puff);
        g.Sheet(along, sides, (j, i) => On(i, j, 1f), (j, i) => j % 11 == 5 || j % 11 == 6 ? CityLooks.CapRim : i % 8 == 3 ? CityLooks.CapFoot : Puff, false, true);
        g.Sheet(8, sides, (j, i) => On(i, along - 8 + j, 0.9f), (_, _) => CityLooks.CapGill);
        g.Leaf(sides, 1, (i, j) => On(i, along, j == 0 ? 0.9f : 1f), CityLooks.CapRim);
        g.Leaf(sides, 1, (i, j) => On(i, along - 8, j == 0 ? 0.9f : 0f), CityLooks.Soot);
    }

    static void Beds(CapSpot garden, Action<KitRecipe, Vector2, float> put, Func<Vector2, float> height)
    {
        int number = (int)(garden.at.x * 5f);
        var q = Quaternion.Euler(0f, garden.turn, 0f);
        for (int bed = 0; bed < 4; bed++)
        {
            float z = (bed - 1.5f) * 2.15f, half = Mathf.Sqrt(garden.reach * garden.reach - z * z) - 1f;
            var middle = garden.at + new Vector2((q * new Vector3(0f, 0f, z)).x, (q * new Vector3(0f, 0f, z)).z);
            var r = Recipe("a spawn bed", number + bed);
            var g = new Grown(r);
            float foot = height(middle);
            float G(float x, float y)
            {
                var w = q * new Vector3(x, 0f, y);
                return height(middle + new Vector2(w.x, w.z)) - foot;
            }
            g.Sheet(16, 6, (i, j) =>
            {
                float x = half * (i / 8f - 1f), v = j / 3f - 1f, w = 0.62f * v * (1f - 0.2f * Mathf.Pow(Mathf.Abs(i / 8f - 1f), 6f));
                return new Vector3(x, G(x, w) + 0.2f * (1f - v * v) * (1f - Mathf.Pow(Mathf.Abs(i / 8f - 1f), 8f)) - 0.02f, w);
            }, (_, _) => CityLooks.EarthFloor);
            int along = Mathf.FloorToInt(half * 2f / 0.42f), kind = (bed + number) % 4;
            for (int k = 0; k < along; k++)
            {
                float x = -half + 0.3f + 0.42f * k, grown = 0.35f + 0.65f * Mathf.Clamp01(k / (float)along + 0.3f * (U(number, bed * 40 + k, 8571) - 0.5f));
                foreach (float w in new[] { -0.24f, 0.22f })
                {
                    if (U(number, bed * 90 + k * 2 + (w > 0f ? 1 : 0), 8572) < 0.12f) continue;
                    var at = new Vector3(x + 0.12f * (w > 0f ? 1f : 0f), G(x, w) + 0.14f, w);
                    if (kind == 2) CapGrowth.Puffball(g, at + Vector3.up * 0.04f, 0.19f * grown, k, Puff);
                    else CapGrowth.Little(g, at, 0.52f * grown, 0.2f * grown + 0.03f, number + bed * 50 + k, kind == 0 ? Lantern : kind == 3 ? CityLooks.CapRim : null, false);
                }
            }
            if (kind == 0) r.Glow(SolidShape.Dome, Lantern, new Vector3(0f, 0.6f, 0f), Vector3.one * 0.6f, Quaternion.identity);
            put(r, middle, garden.turn);
        }
        var fence = Recipe("a bed's fence", number);
        var f = new Grown(fence);
        float mid = height(garden.at);
        const int stakes = 18;
        Vector3 Stake(int k) => Way(Round * k / stakes + 0.2f) * (garden.reach - 0.12f);
        for (int k = 0; k < stakes; k++)
        {
            var s = Stake(k);
            float up = height(garden.at + new Vector2(s.x, s.z)) - mid;
            f.Tube(new[] { s + Vector3.up * (up - 0.25f), s + Vector3.up * (up + 0.72f) }, _ => 0.035f, 5, (_, _) => k % 3 == 0 ? CapGrowth.WornShelf : Shelf);
            if (k == 0 || k == stakes - 1) continue;
            var e = Stake(k + 1);
            float to = height(garden.at + new Vector2(e.x, e.z)) - mid;
            foreach (float y in new[] { 0.32f, 0.62f }) CapGrowth.Rope(f, s + Vector3.up * (up + y), e + Vector3.up * (to + y), 0.05f, 0.03f, 3);
        }
        put(fence, garden.at, 0f);
    }

    static KitRecipe BoatSlip(Func<Vector2, float> height)
    {
        var r = Recipe("the boat slip", 5600);
        var g = new Grown(r);
        float foot = height(CapLanding.SlipHead);
        float G(float x, float z) => height(CapLanding.SlipHead + new Vector2(x, z)) - foot;
        const float head = 1f, sea = -29f;
        float Bed(float z) => Mathf.Lerp(0.18f, G(0f, sea) + 0.25f, Mathf.InverseLerp(head, sea, z));
        r.Begin(KitPart.Footing, Tuff);
        int row = 0;
        for (float z = head; z > sea; z -= 1.15f, row++)
            foreach (float x in new[] { -2.2f, -0.75f, 0.75f, 2.2f })
            {
                float under = G(x, z) - 0.4f, top = Bed(z) - 0.02f * U(row, (int)(x * 4f), 8581);
                r.Box(U(row, (int)(x * 9f), 8582) < 0.45f ? CapGrowth.WornTuff : Tuff, new Vector3(x - 0.72f, Mathf.Min(under, top - 0.3f), z - 1.13f), new Vector3(x + 0.72f, top, z));
            }
        foreach (float x in new[] { -1.15f, 1.15f }) g.Tube(Enumerable.Range(0, 16).Select(k => new Vector3(x, Bed(head - 30f * k / 15f) + 0.13f, head - 30f * k / 15f)).ToArray(), _ => 0.17f, 7, (_, j) => j % 3 == 0 ? CapGrowth.WornShelf : Shelf);
        const float across = 2.5f, along = 5.2f, deep = 2.15f;
        var keel = new Vector3(0f, Bed(-8f) + 0.75f, -8f);
        float tip = Mathf.Atan2(Bed(-3f) - Bed(-13f), 10f) * Mathf.Rad2Deg;
        g.at = keel;
        g.turn = Quaternion.Euler(-tip, 0f, 0f);
        Vector3 Hull(int i, float v, float inset)
        {
            float a = Round * i / 44f, phi = v * Mathf.PI * 0.5f, w = 1f + 0.02f * CapGrowth.Wave(a, 71, 3, 7), sharp = 1f - 0.2f * Mathf.Pow(Mathf.Abs(Mathf.Sin(a)), 6f);
            return new Vector3(Mathf.Cos(a) * (across - inset) * Mathf.Sin(phi) * w * sharp, deep * (1f - Mathf.Pow(Mathf.Max(0f, Mathf.Cos(phi)), 0.8f)) + inset * (1f - v) + 0.32f * v * v * v * Mathf.Pow(Mathf.Abs(Mathf.Sin(a)), 3f), Mathf.Sin(a) * (along - inset) * Mathf.Sin(phi) * w);
        }
        bool Carved(int i, int j) => i % 44 < 26;
        g.Sheet(44, 12, (i, j) => Hull(i, j / 12f, 0f), (i, j) => j == 11 ? CityLooks.CapRim : Carved(i, j) ? j % 3 == 1 ? CityLooks.CapFoot : Flesh : j < 5 ? CityLooks.CapCrown : CityLooks.CapSkin, true);
        g.Sheet(44, 12, (i, j) => Hull(i, 1f - j / 12f, 0.17f), (i, j) => (i / 3 + j) % 5 == 0 ? CityLooks.CapFoot : Flesh, true);
        g.Sheet(44, 1, (i, j) => Hull(i, 1f, j == 0 ? 0f : 0.17f) + Vector3.up * 0.01f, (_, _) => Puff, true);
        for (int k = 0; k < 9; k++)
        {
            float z = -3.8f + 0.95f * k, wide = (across - 0.2f) * Mathf.Sqrt(Mathf.Max(0.05f, 1f - z * z / (along * along)));
            var rib = Enumerable.Range(0, 11).Select(i => new Vector3(-Mathf.Cos(Mathf.PI * i / 10f) * wide * 0.96f, 0.2f + (deep + 0.3f) * (1f - Mathf.Pow(Mathf.Max(0f, Mathf.Sin(Mathf.PI * i / 10f)), 0.75f)) * (k is 2 or 6 ? 1.25f : 0.95f), z)).ToArray();
            if (k != 4) g.Tube(rib, _ => 0.06f, 6, (_, _) => Shelf);
        }
        g.at = Vector3.zero;
        g.turn = Quaternion.identity;
        for (int k = 0; k < 4; k++)
        {
            float z = -11.8f + 2.5f * k;
            CapGrowth.Boulder(g, new Vector3(0f, Bed(z) + 0.2f, z), new Vector3(0.85f, 0.52f + 0.02f * k, 0.42f), 4f * k, 90 + k, k % 2 == 0 ? Tuff : CapGrowth.WornTuff);
            foreach (float s in new[] { -1f, 1f }) g.Tube(new[] { new Vector3(s * 3.5f, G(s * 3.5f, z) - 0.2f, z), new Vector3(s * 2f, Bed(z) + 2.05f, z) }, _ => 0.085f, 6, (_, _) => k % 2 == 0 ? Shelf : CapGrowth.WornShelf);
        }
        foreach (float s in new[] { -1f, 1f })
        {
            var legs = new[] { new Vector3(s * 4.9f, G(s * 4.9f, -6f) - 0.5f, -6f), new Vector3(s * 3.4f, 4.6f, -6.4f), new Vector3(s * 0.35f, 9.8f, -7f), new Vector3(-s * 0.35f, 10.6f, -7.1f) };
            g.Tube(legs, t => 0.42f - 0.2f * t, 12, (_, j) => j < 2 ? CityLooks.CapFoot : Flesh, (a, t) => 1f + 0.05f * CapGrowth.Wave(a + 3f * t, 95 + (int)s, 3, 6));
            CapGrowth.Rope(g, new Vector3(s * 0.3f, 9.9f, -7f), new Vector3(s * 2.6f, G(s * 2.6f, 5f), 5f), 0.35f, 0.07f, 12);
            for (int k = 0; k < 7; k++) CapGrowth.Bracket(g, Vector3.Lerp(legs[0], legs[1], 0.18f + 0.12f * k) + new Vector3(0f, 0f, 0.28f), 0f, 0.5f, 0.3f, 0.1f, k);
        }
        CapGrowth.Rope(g, new Vector3(0f, 9.8f, -7f), new Vector3(0f, 9.9f, -7f), 0f, 0.3f, 1);
        g.Tube(new[] { new Vector3(0f, 9.4f, -7f), new Vector3(0f, 8.9f, -7f) }, _ => 0.24f, 9, (_, _) => Shelf);
        foreach (float x in new[] { -0.12f, 0.12f }) CapGrowth.Rope(g, new Vector3(x, 9f, -7f), new Vector3(x * 3f, 4.9f, -7.4f), 0f, 0.05f, 3);
        g.Tube(new[] { new Vector3(-0.9f, 4.75f, -7.4f), new Vector3(0.9f, 4.95f, -7.4f) }, _ => 0.13f, 8, (_, _) => Flesh);
        CapLandingKit.Lamp(r, g, new Vector3(0f, 9.4f, -6.6f), 0.7f, 0.5f);
        r.Begin(KitPart.Plank, Shelf);
        foreach (float z in new[] { -10.4f, -7.8f, -5.2f })
            foreach (float x in new[] { 3f, 4.1f }) g.Tube(new[] { new Vector3(x, G(x, z) - 0.3f, z), new Vector3(x, Bed(-8f) + 3f, z) }, _ => 0.055f, 6, (_, _) => Shelf);
        foreach (float y in new[] { 0.9f, 1.95f })
            for (int k = 0; k < 3; k++) r.Add(SolidShape.Box, k == 1 ? CapGrowth.WornShelf : Shelf, new Vector3(3.2f + 0.34f * k, Bed(-8f) + y, -7.8f), new Vector3(0.3f, 0.06f, 6f + 0.3f * k), Quaternion.identity);
        for (int k = 0; k < 9; k++) r.Add(SolidShape.Box, Shelf, new Vector3(4.35f, G(4.35f, -4.6f) + 0.28f + 0.3f * k, -4.7f + 0.09f * k), new Vector3(0.05f, 0.05f, 0.5f), Quaternion.Euler(0f, 90f, 0f));
        var raw = new Vector3(-9.5f, G(-9.5f, -4f), -4f);
        foreach (float a in new[] { 0.4f, 2.4f, 4.4f }) CapGrowth.Boulder(g, raw + Way(a) * 1.7f + Vector3.up * 0.2f, new Vector3(0.6f, 0.5f, 0.6f), 40f * a, (int)(a * 9f), CapGrowth.WornTuff);
        g.at = raw + Vector3.up * 2.3f;
        g.turn = Quaternion.Euler(5f, 20f, 177f);
        CapGrowth.Cap(g, new CapForm { reach = 3.7f, high = 1.9f, droop = 0.4f, inner = 0.6f, number = 5605, sides = 44, rings = 12, gills = 74 });
        g.Tube(new[] { new Vector3(0f, 0.4f, 0f), new Vector3(0.05f, -0.45f, 0f), new Vector3(0.05f, -0.55f, 0f) }, t => 0.68f - 0.06f * t, 14, (_, j) => j > 1 ? Puff : Flesh);
        g.at = Vector3.zero;
        g.turn = Quaternion.identity;
        void Boards(float x, float z, int high)
        {
            for (int k = 0; k < high; k++)
                for (int i = 0; i < 4; i++) r.Add(SolidShape.Box, U(k, i, 8584) < 0.4f ? CapGrowth.WornShelf : Shelf, new Vector3(x + 0.36f * (i - 1.5f), G(x, z) + 0.2f + 0.13f * k, z + 0.1f * U(k, i, 8585)), new Vector3(0.33f, 0.07f, 3.1f), Quaternion.Euler(0f, 2f * (U(k, i, 8586) - 0.5f), 0f));
            foreach (float s in new[] { -1f, 1f }) r.Add(SolidShape.Box, Tuff, new Vector3(x, G(x, z + s) + 0.04f, z + s), new Vector3(1.7f, 0.24f, 0.2f), Quaternion.identity);
        }
        Boards(6.6f, -3.4f, 8);
        Boards(6.7f, -7.2f, 5);
        for (int k = 0; k < 7; k++) r.Add(SolidShape.Box, k % 3 == 0 ? CapGrowth.WornFlesh : Flesh, new Vector3(-6.4f + 0.75f * (k % 3), G(-6f, 2f) + 0.24f + 0.46f * (k / 3), 2.4f + 0.12f * (k % 2)), new Vector3(0.7f, 0.44f, 0.62f), Quaternion.Euler(0f, 12f * (k % 4), 0f));
        for (int k = 0; k < 34; k++)
        {
            float a = Round * U(k, 1, 8587), d = 2.4f + 2.6f * U(k, 2, 8587), x = Mathf.Cos(a) * d * 0.9f, z = -8f + Mathf.Sin(a) * d * 1.6f;
            r.Add(SolidShape.Box, k % 3 == 0 ? Puff : Flesh, new Vector3(x, Mathf.Max(G(x, z), Mathf.Abs(x) < 2.9f ? Bed(z) : -9f) + 0.05f, z), new Vector3(0.3f + 0.2f * U(k, 3, 8587), 0.05f, 0.14f), Quaternion.Euler(0f, 360f * U(k, 4, 8587), 8f));
        }
        CapLandingWorks.Coil(g, new Vector3(3.9f, G(3.9f, 1f), 1f), 0.5f);
        CapLandingWorks.Coil(g, new Vector3(-3.9f, G(-3.9f, 0.6f), 0.6f), 0.42f);
        CapLandingWorks.Crate(r, g, new Vector3(5.3f, G(5.3f, 1.4f), 1.4f), 20f, 3);
        var stove = new Vector3(-6.6f, G(-6.6f, -11f), -11f);
        g.Tube(new[] { stove - Vector3.up * 0.3f, stove + Vector3.up * 0.7f, stove + Vector3.up * 0.95f }, t => 0.75f - 0.1f * t, 14, (_, _) => CapGrowth.WornTuff);
        g.Leaf(14, 1, (i, j) => stove + Way(Round * i / 14f) * (0.6f * (1f - j)) + Vector3.up * 0.97f, CityLooks.Ember);
        g.Tube(new[] { stove + new Vector3(-0.6f, 0.4f, 0f), stove + new Vector3(-0.72f, 2.6f, 0f) }, _ => 0.2f, 8, (_, _) => Tuff);
        g.Tube(new[] { stove + new Vector3(0.3f, 1.35f, -1.6f), stove + new Vector3(0.3f, 1.35f, 1.8f) }, _ => 0.27f, 10, (_, j) => j % 3 == 0 ? CapGrowth.WornShelf : Shelf);
        foreach (float z in new[] { -1.3f, 1.5f }) g.Tube(new[] { stove + new Vector3(0.3f, -0.4f, z), stove + new Vector3(0.3f, 1.2f, z) }, _ => 0.07f, 6, (_, _) => Shelf);
        r.Glow(SolidShape.Dome, Lantern, stove + Vector3.up * 1.5f, Vector3.one, Quaternion.identity);
        foreach (var (x, z) in new[] { (-4.6f, 3f), (5f, -11.5f) }) CapLandingWorks.Post(r, g, new Vector3(x, G(x, z), z), 2.6f);
        return r;
    }

    static KitRecipe DyeWorks(Func<Vector2, float> height)
    {
        var r = Recipe("the dye yard", 5700);
        var g = new Grown(r);
        float foot = height(CapLanding.DyeYard);
        float G(float x, float z) => height(CapLanding.DyeYard + new Vector2(x, z)) - foot;
        int n = 0;
        foreach (var (x, z, round, look) in new[] { (-3.6f, -3.4f, 1f, Dye), (-1.1f, -3.9f, 0.9f, CityLooks.Madder), (1.5f, -3.6f, 1.05f, CityLooks.Woad), (-4.1f, -0.8f, 0.92f, Dye), (3.4f, -1.6f, 0.85f, CityLooks.CapRim), (-0.3f, -1.2f, 1.15f, Dye) })
        {
            var at = new Vector3(x, G(x, z), z);
            g.Tube(new[] { at - Vector3.up * 0.3f, at + Vector3.up * 0.45f, at + Vector3.up * 0.95f }, t => round * (0.86f + 0.16f * t), 18, (_, j) => (j + n) % 2 == 0 ? Tuff : CapGrowth.WornTuff, (a, _) => 1f + 0.03f * CapGrowth.Wave(a, n, 3, 7), false);
            g.Sheet(18, 1, (i, j) => at + Way(Round * i / 18f) * (round * (j == 0 ? 1.02f : 0.84f)) + Vector3.up * 0.95f, (_, _) => Puff, true);
            g.Sheet(18, 1, (i, j) => at + Way(Round * i / 18f) * (round * 0.84f) + Vector3.up * (j == 0 ? 0.95f : 0.6f), (_, _) => look, true);
            g.Leaf(18, 1, (i, j) => at + Way(Round * i / 18f) * (round * 0.85f * (1f - j)) + Vector3.up * 0.8f, look);
            g.Tube(new[] { at + new Vector3(-0.2f * round, 0.7f, 0f), at + new Vector3(0.75f * round, 1.95f, 0.2f) }, _ => 0.035f, 6, (_, _) => Shelf);
            CapGrowth.Boulder(g, at + new Vector3(0.2f, 0.05f, round + 0.35f), new Vector3(0.36f, 0.2f, 0.3f), 30f * n, n, CapGrowth.WornTuff);
            n++;
        }
        foreach (var (a, b, high) in new[] { (new Vector2(-5.4f, 1.8f), new Vector2(4.2f, 2.2f), 6.4f), (new Vector2(-5f, 4.6f), new Vector2(3.8f, 5f), 5.4f) })
        {
            foreach (var q in new[] { a, b })
            {
                g.Tube(new[] { new Vector3(q.x, G(q.x, q.y) - 0.5f, q.y), new Vector3(q.x + 0.12f, high * 0.5f, q.y), new Vector3(q.x, high + 0.3f, q.y) }, t => 0.23f - 0.1f * t, 10, (_, j) => j < 2 ? CityLooks.CapFoot : Flesh);
                CapGrowth.Cap(g, new CapForm { at = new Vector3(q.x, high + 0.2f, q.y), reach = 0.85f, high = 0.5f, inner = 0.12f, droop = 0.12f, number = (int)(q.x * 9f), sides = 18, rings = 6, gills = 20 });
            }
            Vector3 from = new(a.x, high, a.y), to = new(b.x, high, b.y);
            CapGrowth.Rope(g, from, to, 0.35f, 0.06f, 12);
            string[] looks = { Dye, CityLooks.Madder, Dye, CityLooks.Linen, CityLooks.Woad, Dye };
            for (int k = 0; k < 6; k++)
            {
                float t0 = (k + 0.24f) / 6.4f, t1 = (k + 0.94f) / 6.4f, off = high > 6f ? 0f : 2f;
                Vector3 On(float t) => Vector3.Lerp(from, to, t) - Vector3.up * (1.4f * t * (1f - t) + 0.02f);
                CapLandingKit.Cloth(g, On(t0), On(t1), (high > 6f ? 3.6f : 2.7f) + 0.8f * U(k, (int)high, 8591), looks[(k + (int)off) % 6], k + (int)high * 7);
            }
        }
        var hearth = new Vector3(3.9f, G(3.9f, -4.3f), -4.3f);
        g.Tube(new[] { hearth - Vector3.up * 0.3f, hearth + Vector3.up * 0.5f }, _ => 0.8f, 14, (_, _) => CapGrowth.WornTuff, (a, _) => 1f + 0.05f * CapGrowth.Wave(a, 9, 3, 7));
        g.Leaf(14, 1, (i, j) => hearth + Way(Round * i / 14f) * (0.66f * (1f - j)) + Vector3.up * 0.52f, CityLooks.Ember);
        foreach (float a in new[] { 0.5f, 2.6f, 4.7f }) g.Tube(new[] { hearth + Way(a) * 0.66f + Vector3.up * 0.45f, hearth + Way(a) * 0.6f + Vector3.up * 0.95f }, _ => 0.1f, 6, (_, _) => Tuff);
        g.Tube(new[] { hearth + Vector3.up * 0.9f, hearth + Vector3.up * 1.1f, hearth + Vector3.up * 1.6f }, t => 0.5f + 0.26f * t, 14, (_, _) => Tuff);
        g.Leaf(14, 1, (i, j) => hearth + Way(Round * i / 14f) * (0.7f * (1f - j)) + Vector3.up * 1.56f, Dye);
        r.Glow(SolidShape.Dome, Lantern, hearth + new Vector3(0f, 0.8f, 0.9f), Vector3.one * 0.8f, Quaternion.identity);
        for (int k = 0; k < 4; k++) CapLandingWorks.Sack(g, new Vector3(-5.6f, G(-5.6f, -2.4f + 0.7f * k), -2.4f + 0.7f * k), 0.34f, k, k % 2 == 0 ? Dye : Puff);
        CapLandingWorks.Crate(r, g, new Vector3(4.9f, G(4.9f, 0.5f), 0.5f), 12f, 2);
        CapLandingWorks.Crate(r, g, new Vector3(5f, G(5f, 0.5f) + 0.62f, 0.55f), -9f, 4);
        CapLandingWorks.Post(r, g, new Vector3(-5.7f, G(-5.7f, -5f), -5f), 2.6f);
        return r;
    }

    static KitRecipe Jetty(Func<Vector2, float> height)
    {
        var r = Recipe("the eel jetty", 5800);
        var g = new Grown(r);
        var origin = new Vector2(252f, 94f);
        float foot = height(origin);
        const float top = 1.15f, end = 27.6f;
        float Bed(float x, float z) => height(origin + new Vector2(x, z)) - foot;
        float Deck(float z) => Mathf.Lerp(top - foot, Bed(0f, end) + 0.1f, Mathf.Clamp01((z - 21f) / (end - 21f)));
        r.Begin(KitPart.Decking, Shelf);
        foreach (var (z0, z1) in new[] { (0f, 21f), (21f, end) })
        {
            Vector3 p = new(0f, Deck(z0), z0), q = new(0f, Deck(z1), z1), up = Vector3.Cross(q - p, Vector3.right).normalized;
            r.Add(SolidShape.Box, CityLooks.ShelfBoards, (p + q) * 0.5f - up * 0.05f, new Vector3(2.52f, 0.1f, (q - p).magnitude), Quaternion.LookRotation(q - p, up));
        }
        for (float z = 0.4f; z < 23f; z += 3.7f)
            foreach (float x in new[] { -1.15f, 1.15f })
            {
                bool tall = z < 1f || (int)(z * 3f) % 4 == 1 && x > 0f;
                g.Tube(new[] { new Vector3(x, Bed(x, z) - 0.6f, z), new Vector3(x, Deck(z) + (tall ? 0.8f : -0.12f), z) }, t => 0.27f - 0.08f * t, 9, (_, j) => j > 1 ? CapGrowth.WornTuff : CityLooks.Damp);
            }
        for (int i = 0; i < 6; i++) CapLandingWorks.Trap(g, new Vector3(-0.85f, Deck(4f) + (i % 3 == 2 ? 0.5f : 0f), 3.2f + 0.62f * (i / 3) + 0.62f * (i % 3 == 1 ? 1f : 0f)), 90f, i);
        CapLandingWorks.Coil(g, new Vector3(0.7f, Deck(8f), 8f), 0.34f);
        foreach (float z in new[] { 11f, 16f }) CapLandingWorks.Post(r, g, new Vector3(1.05f, Deck(z), z), 2.3f);
        foreach (float z in new[] { 12.4f, 15.4f }) g.Tube(new[] { new Vector3(-1.05f, Deck(z), z), new Vector3(-1.05f, Deck(z) + 2.1f, z) }, _ => 0.045f, 6, (_, _) => Shelf);
        CapGrowth.Rope(g, new Vector3(-1.05f, Deck(12f) + 2.05f, 12.4f), new Vector3(-1.05f, Deck(12f) + 2.05f, 15.4f), 0.05f, 0.035f, 5);
        for (int i = 0; i < 11; i++) g.Tube(new[] { new Vector3(-1.05f, Deck(12f) + 2.02f, 12.7f + 0.25f * i), new Vector3(-1f, Deck(12f) + 1.5f, 12.72f + 0.25f * i), new Vector3(-1.06f, Deck(12f) + 1.05f - 0.1f * (i % 3), 12.7f + 0.25f * i) }, t => 0.035f - 0.02f * t, 5, (_, _) => i % 3 == 0 ? CityLooks.Smoked : CityLooks.Damp);
        r.Add(SolidShape.Box, CapGrowth.WornShelf, new Vector3(-0.8f, Deck(9.6f) + 0.78f, 9.6f), new Vector3(0.6f, 0.07f, 1.7f), Quaternion.identity);
        foreach (float z in new[] { 9f, 10.2f }) CapGrowth.Boulder(g, new Vector3(-0.8f, Deck(z) + 0.3f, z), new Vector3(0.22f, 0.5f, 0.2f), 0f, 7, Tuff);
        return r;
    }

    static void LookoutPost(CapLandingPlan p, List<(KitRecipe, Vector3, float)> all, Func<Vector2, float> height)
    {
        var o = p.All(CapUse.Watch).First();
        var c = p.caps.Find(q => q.at == o.at);
        var (mid, round) = CapLanding.StemAt(c, c.landing);
        float a = LookoutTurn * Mathf.Deg2Rad, off = round + CapLanding.LandingWide - 0.5f;
        var r = Recipe("the lookout", 5900);
        var g = new Grown(r);
        CapGrowth.Bracket(g, new Vector3(0f, 0.05f, 0f), 0f, 4.6f, 3.9f, 0.75f, 5901, 0f, true, null, 18, 5);
        var posts = Enumerable.Range(0, 8).Select(k => Mathf.PI * (0.06f + 0.88f * k / 7f)).Select(b => new Vector3(2.12f * Mathf.Cos(b), 0f, 3.62f * Mathf.Sin(b))).ToList();
        foreach (var q in posts) g.Tube(new[] { q - Vector3.up * 0.1f, q + Vector3.up * 1.05f }, _ => 0.05f, 6, (_, _) => Shelf);
        for (int k = 1; k < posts.Count; k++) foreach (float y in new[] { 0.5f, 0.98f }) CapGrowth.Rope(g, posts[k - 1] + Vector3.up * y, posts[k] + Vector3.up * y, 0.04f, 0.045f, 4);
        g.Tube(new[] { new Vector3(-2f, -0.1f, 0.5f), new Vector3(-2.05f, 1.7f, 0.5f), new Vector3(-1.2f, 3f, 0.92f), new Vector3(-0.95f, 3.7f, 1.05f) }, t => 0.19f - 0.05f * t, 11, (_, _) => Flesh);
        CapGrowth.Cap(g, new CapForm { at = new Vector3(-0.95f, 3.25f, 1.05f), reach = 1.75f, high = 0.9f, inner = 0.15f, droop = 0.25f, tilt = new Vector2(0.06f, 0.1f), number = 5902, sides = 30, rings = 9, gills = 40 });
        CapGrowth.Puffball(g, new Vector3(-0.95f, 3.38f, 1.05f), 0.44f, 5904, Flesh);
        g.Tube(new[] { new Vector3(1.3f, -0.05f, 3.05f), new Vector3(1.35f, 2.2f, 3.15f), new Vector3(1.4f, 3.1f, 3.9f), new Vector3(1.4f, 3.05f, 4.9f) }, t => 0.11f - 0.05f * t, 9, (_, _) => Flesh);
        CapLandingKit.Lamp(r, g, new Vector3(1.4f, 3.05f, 4.85f), 1f, 0.75f);
        r.Glow(SolidShape.Dome, Lantern, new Vector3(1.4f, 1.9f, 4.85f), Vector3.one * 2f, Quaternion.identity);
        foreach (float x in new[] { 0.05f, 0.55f }) g.Tube(new[] { new Vector3(x, 0f, 2.85f), new Vector3(x, 0.95f, 2.85f) }, _ => 0.04f, 6, (_, _) => Shelf);
        g.turn = Quaternion.Euler(0f, 155f, 0f);
        g.Handled(HandWords.Horn, () => Shell(g, new Vector3(-0.25f, 0.9f, -2.8f), 0.36f, 5903));
        g.turn = Quaternion.identity;
        g.at = new Vector3(-0.9f, 0f, 1.9f);
        CapGrowth.Puffball(g, new Vector3(0f, 0.18f, 0f), 0.32f, 6);
        g.at = Vector3.zero;
        CapLandingWorks.Jar(r, g, new Vector3(-1.6f, 0.05f, 2f), 0.18f, true);
        all.Add((r, new Vector3(c.at.x + mid.x + Mathf.Cos(a) * off, height(c.at) + mid.y, c.at.y + mid.z + Mathf.Sin(a) * off), 90f - LookoutTurn));
    }

    public static KitRecipe StreetLantern(int number, Vector2 over)
    {
        var r = Recipe("a street lantern", 6000 + number);
        var g = new Grown(r);
        var way = new Vector3(over.x, 0f, over.y);
        Crook(r, g, Vector3.zero, 3.35f + 0.25f * U(number, 1, 8601), way, 1.35f, 0.42f);
        r.Glow(SolidShape.Dome, Lantern, way * 1.35f + Vector3.up * 2.5f, Vector3.one * 2.1f, Quaternion.identity);
        foreach (float a in new[] { 0.3f, 2.4f, 4.5f }) CapGrowth.Boulder(g, Way(a) * 0.2f + Vector3.up * 0.05f, new Vector3(0.24f, 0.24f, 0.2f), 60f * a, number + (int)a, a > 2f ? Tuff : CapGrowth.WornTuff);
        CapGrowth.Little(g, new Vector3(-0.2f, 0f, 0.2f), 0.4f, 0.2f, number);
        return r;
    }

    public static KitRecipe InnTable(int number)
    {
        var r = Recipe("an inn table", 6100 + number);
        var g = new Grown(r);
        g.Tube(new[] { new Vector3(0f, -0.1f, 0f), new Vector3(0f, 0.7f, 0f) }, t => 0.24f - 0.1f * t, 10, (_, _) => Flesh);
        CapGrowth.Plate(g, new Vector3(0f, 0.76f, 0f), 0.74f, 0.7f, 0.14f, 2f, Quaternion.identity, number);
        for (int k = 0; k < 4; k++)
        {
            var seat = Way(1.57f * k + 0.5f);
            CapGrowth.Puffball(g, seat * 1.12f + Vector3.up * 0.16f, 0.29f, number + k, k == 1 ? CityLooks.CapRim : Puff);
            r.Rest(seat * 1.12f + Vector3.up * 0.42f, Mathf.Atan2(-seat.x, -seat.z) * Mathf.Rad2Deg, RestPose.Seat);
        }
        CapGrowth.Little(g, new Vector3(0.05f, 0.76f, 0.1f), 0.38f, 0.17f, number, Lantern);
        foreach (float a in new[] { 0.6f, 2.2f, 3.9f }) g.Handled(HandWords.Cup, () => g.Tube(new[] { Way(a) * 0.45f + Vector3.up * 0.78f, Way(a) * 0.45f + Vector3.up * 0.93f }, t => 0.05f + 0.025f * t, 8, (_, _) => Tuff));
        r.Glow(SolidShape.Dome, Lantern, new Vector3(0.05f, 1.35f, 0.1f), Vector3.one * 0.6f, Quaternion.identity);
        return r;
    }

    static void SeatsLaid(CapLandingPlan p, Action<KitRecipe, Vector2, float> put)
    {
        var set = new List<Vector2>();
        bool Free(Vector2 at, float room, float places = 0.2f) => p.Off(at) > room && p.OffWalls(at) > room + 0.5f && p.OffPlaces(at) > places && p.stalls.All(s => Vector2.Distance(s.at, at) > 1.6f + room) && set.All(s => Vector2.Distance(s, at) > 2.4f) && p.caps.All(c => Vector2.Distance(c.at, at) > c.round * 1.5f + 0.5f);
        int n = 0;
        void Round_(Vector2 middle, float near, float far, int most, bool inward)
        {
            int stood = 0;
            for (float off = near; off <= far && stood < most; off += 0.8f)
                for (int k = 0; k < 24 && stood < most; k++)
                {
                    var out_ = new Vector2(Mathf.Cos(2.39996f * k + near), Mathf.Sin(2.39996f * k + near));
                    if (!Free(middle + out_ * off, 0.55f)) continue;
                    set.Add(middle + out_ * off);
                    put(CapLandingWorks.Thing(8, 7000 + n++, Standing.High), middle + out_ * off, FishingQuarter.Bearing(inward ? -out_ : out_));
                    stood++;
                }
        }
        var inn = p.buildings.Find(b => b.kit == CapLandingKit.Inn);
        var door = CapLanding.DoorOf(inn);
        int tables = 0;
        for (int k = 0; k < 60 && tables < 4; k++)
        {
            var at = door + inn.front * (1.6f + 0.13f * k) + inn.Across * ((k % 2 == 0 ? 1f : -1f) * (1.9f + 0.08f * k));
            if (!Free(at, 1.05f) || Vector2.Distance(at, CapLanding.Square) > 14f) continue;
            set.Add(at);
            put(InnTable(tables++), at, 40f * k);
        }
        Round_(CapLanding.MarketAt, 6f, 11.5f, 6, true);
        Round_(CapLanding.Square, 5f, 10f, 4, true);
        foreach (var w in p.All(CapUse.Water)) Round_(w.at, w.reach + 1.1f, w.reach + 2.8f, 2, true);
        foreach (var g in p.All(CapUse.Gate)) Round_(g.at, 4.6f, 7f, 3, true);
        Round_(p.QueenAt, 38.6f, 38.6f, 6, true);
    }
}
