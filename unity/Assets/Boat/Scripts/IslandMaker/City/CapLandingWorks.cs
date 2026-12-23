using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What stands between the cap landing's houses, as building kit recipes placed on the plan's ground: the giant caps themselves (stem, skirt, moss, gills, the small ones crowding at the foot), the landings and stairs round their stems and the rope bridges between, the quay and the cap boats, the market's stalls under their young caps, the moss lamps, the milky pool and its brook, and what the people make, dry, mend, sell and leave lying, each by a plain rule that keeps it off every way and doorway.
public static class CapLandingWorks
{
    const string Flesh = CapGrowth.Flesh, Shelf = CapGrowth.Shelf, Puff = CapGrowth.Puff, Moss = CapGrowth.Moss, Tuff = CapGrowth.Tuff, Lilac = CapGrowth.Lilac, Dye = CapGrowth.Dye, Lantern = CapGrowth.Lantern;
    const float Round = 2f * Mathf.PI;
    public const float LampOff = 0.45f, ThingOff = 0.35f, PoolReach = 13.5f;

    static float U(int k, int n, int salt) => CapGrowth.U(k, n, salt);

    static KitRecipe Recipe(string what, int seed, float wide = 1f, float deep = 1f) => new(CapLandingKit.Id, what, BuildingRole.Street, true, wide, deep, seed);

    public static List<(KitRecipe recipe, Vector3 corner, float turn)> Pieces(CapLandingPlan p, Func<Vector2, float> height)
    {
        var all = new List<(KitRecipe, Vector3, float)>();
        Vector3 On(Vector2 at) => new(at.x, height(at), at.y);
        void Put(KitRecipe r, Vector2 at, float turn = 0f) => all.Add((r, On(at), turn));
        bool Clear(Vector2 at, float room) => p.Off(at) > room && p.OffWalls(at) > room && p.OffPlaces(at) > 0.6f * room;
        foreach (var c in p.caps) Put(Giant(c, p, height, Clear), c.at);
        foreach (var c in p.wild) Put(WildCap(c, height), c.at);
        foreach (var s in p.spans) all.Add((Bridge(s), s.a, 0f));
        all.Add((Quay(height), new Vector3(CapLanding.QuayHead.x, 0f, CapLanding.QuayHead.y), 0f));
        int n = 0;
        foreach (var (at, turn, over, long_) in p.boats)
        {
            float floor = Mathf.Max(0.02f, height(at));
            all.Add((Boat(n++, over, long_), new Vector3(at.x, over || height(at) > 0.1f ? floor : -0.12f, at.y), turn));
        }
        foreach (var (at, turn) in p.stalls) Put(Stall(n++), at, 90f - turn);
        MarketTrees(p, Put, Clear);
        Lamps(p, Put, Clear);
        Water(p, all, height);
        Steps(p, all, height);
        Kerb(p, Put, Clear);
        Overhead(p, all, height);
        Yards(p, all, Put, Clear, height);
        CapLandingTown.Lay(p, all, height);
        Undergrowth(p, Put, Clear, height);
        return all;
    }

    static KitRecipe Giant(CapTree c, CapLandingPlan p, Func<Vector2, float> height, Func<Vector2, float, bool> clear)
    {
        var r = Recipe(c.name, c.Number);
        var g = new Grown(r);
        float foot = height(c.at);
        float Ground(float x, float z) => height(c.at + new Vector2(x, z)) - foot;
        var s = CapLanding.StemOf(c);
        var (mid, round) = CapLanding.StemAt(c, c.landing);
        var ways = p.spans.Where(b => b.from == c.name || b.to == c.name).Select(b =>
        {
            var e = b.from == c.name ? b.a : b.b;
            return Mathf.Atan2(e.z - c.at.y - mid.z, e.x - c.at.x - mid.x);
        }).ToArray();
        if (p.All(CapUse.Watch).Any(o => o.at == c.at)) ways = ways.Append(CapLandingTown.LookoutTurn * Mathf.Deg2Rad).ToArray();
        float head = CapStemStair.Head(ways);
        var treads = c.stair ? CapStemStair.Treads(c, head, Ground) : new List<Vector3>();
        bool Climbed(Vector3 q) => treads.Any(t => q.y - t.y > -0.4f && q.y - t.y < 2.1f && new Vector2(q.x - t.x, q.z - t.z).magnitude < 1.6f);
        g.shown = GrownShown.Whole;
        CapGrowth.Stem(g, s);
        CapGrowth.MossOn(g, s, 3.4f, 11, 0f, false, Climbed);
        g.shown = GrownShown.Plain;
        var thin = s;
        thin.sides = 12;
        thin.rings = 7;
        CapGrowth.Stem(g, thin);
        CapGrowth.MossOn(g, s, 4.2f, 9, 0f, true, Climbed);
        g.shown = GrownShown.Always;
        for (int k = 0; k < 5; k++)
        {
            float a = Round * (k + 0.6f * U(c.Number, k, 8301)) / 5f, up = 0.9f + 1.5f * U(c.Number, k, 8302);
            r.Glow(SolidShape.Dome, Moss, CapGrowth.OnStem(s, up / c.high, a, 0.5f), Vector3.one * 1.3f, Quaternion.identity);
        }
        float skirt = c.landing > 0f ? Mathf.Max(0.74f, (c.landing + 3.6f + c.round) / c.high) : 0.62f;
        if (skirt < 0.88f) CapGrowth.Skirt(g, s, skirt, 1.1f * c.round, 0.95f * c.round, 34);
        Dome(g, r, c, 88, 20, 150);
        g.shown = GrownShown.Whole;
        for (int k = 0; k < 7; k++)
        {
            float a = Round * U(c.Number, k, 8303), t = 0.16f + 0.62f * U(c.Number, k, 8304), up = t * c.high;
            if (c.landing > 0f && up > c.landing - 1.6f && up < c.landing + 2.6f || c.stair && up < c.landing + 1f) continue;
            for (int j = 0; j < 3; j++) CapGrowth.Bracket(g, CapGrowth.OnStem(s, t + 0.028f * j, a + 0.16f * (j % 2), -0.2f), 90f - a * Mathf.Rad2Deg, 1.5f - 0.32f * j, 0.95f - 0.2f * j, 0.3f, c.Number + k * 5 + j, 5f);
        }
        for (int k = 0; k < 7; k++)
        {
            float a = Round * (k + 0.5f * U(c.Number, k, 8305)) / 7f;
            var at = CapGrowth.OnStem(s, 0.02f, a, 0.55f);
            CapGrowth.Crowd(g, at, 1f, 1.7f * U(c.Number, k, 8306) + 0.35f, 6 + (int)(9f * U(c.Number, k, 8307)), c.Number + k, (x, z) => Ground(x, z) - 0.04f, 0.1f, q => !Climbed(q) && clear(c.at + new Vector2(q.x, q.z), 0.12f + 0.25f * (q.y > 9f ? 1f : 0f)));
        }
        g.shown = GrownShown.Always;
        if (c.landing <= 0f) return r;
        CapLandingKit.Landing(g, r, mid, round, CapLanding.LandingWide, c.Number, ways, c.stair ? CapStemStair.WellOf(head) : null);
        if (c.stair) CapStemStair.Lay(g, r, c, head, treads);
        return r;
    }

    static void Dome(Grown g, KitRecipe r, CapTree c, int sides, int rings, int gills)
    {
        var s = CapLanding.StemOf(c);
        var cap = new CapForm { at = new Vector3(c.lean.x, c.high, c.lean.y), reach = c.reach, high = c.dome, droop = 0.13f * c.reach, inner = c.round * 0.5f, tilt = c.lean * 0.028f, number = c.Number + 9, sides = sides, rings = rings, gills = gills, skin = CapLandingKit.Skins[c.Number % 3].skin, crown = CapLandingKit.Skins[c.Number % 3].crown };
        g.shown = GrownShown.Whole;
        CapGrowth.Cap(g, cap);
        CapGrowth.Flakes(g, cap, 34, CityLooks.CapRim, 0.75f);
        CapGrowth.Flakes(g, new CapForm { at = cap.at, reach = cap.reach, high = cap.high, droop = cap.droop, tilt = cap.tilt, number = cap.number, sides = 7 }, 6, Moss + KitMesh.Worn, 1.3f);
        g.shown = GrownShown.Plain;
        cap.sides = 24;
        cap.rings = 7;
        cap.gills = 0;
        CapGrowth.Cap(g, cap);
        g.shown = GrownShown.Always;
        r.canopies.Add(new KitCanopy(cap.at, c.reach));
    }

    static KitRecipe WildCap(CapTree c, Func<Vector2, float> height)
    {
        var r = Recipe(c.name, c.Number);
        var g = new Grown(r);
        var s = CapLanding.StemOf(c);
        s.sides = 18;
        s.rings = 9;
        CapGrowth.Stem(g, s);
        Dome(g, r, c, 44, 12, 56);
        float foot = height(c.at);
        g.shown = GrownShown.Whole;
        CapGrowth.MossOn(g, s, 2.4f, 6);
        CapGrowth.Skirt(g, s, 0.66f, 1f * c.round, 0.8f * c.round, 22);
        CapGrowth.Crowd(g, CapGrowth.OnStem(s, 0f, 1f, 0.6f), 2.6f, 2.6f, 9, c.Number, (x, z) => height(c.at + new Vector2(x, z)) - foot - 0.05f);
        g.shown = GrownShown.Always;
        r.Glow(SolidShape.Dome, Moss, CapGrowth.OnStem(s, 0.09f, 4f, 0.5f), Vector3.one * 1.3f, Quaternion.identity);
        return r;
    }

    static KitRecipe Bridge(CapSpan s)
    {
        var r = Recipe($"the bridge from {s.from} to {s.to}", (int)(s.a.x * 7f + s.b.z));
        var g = new Grown(r);
        var to = s.b - s.a;
        float length = to.magnitude, sag = 0.042f * length;
        var side = Vector3.Cross(Vector3.up, new Vector3(to.x, 0f, to.z).normalized);
        Vector3 At(float t, float out_, float up) => to * t - Vector3.up * (4f * sag * t * (1f - t) * (up > 0.5f ? 0.93f : 1f)) + side * out_ + Vector3.up * up;
        int boards = Mathf.RoundToInt(length / 0.36f);
        r.Begin(KitPart.Bridge, Shelf);
        for (int k = 0; k < boards; k++)
        {
            float t = (k + 0.5f) / boards;
            var way = At(t + 0.01f, 0f, 0f) - At(t - 0.01f, 0f, 0f);
            var turn = Quaternion.LookRotation(way.normalized, Vector3.up) * Quaternion.Euler(0f, 5f * (U(r.seed, k, 8311) - 0.5f), 4f * (U(r.seed, k, 8312) - 0.5f));
            r.Add(SolidShape.Box, U(r.seed, k, 8313) < 0.42f ? CapGrowth.WornShelf : Shelf, At(t, 0.05f * (U(r.seed, k, 8314) - 0.5f), 0f), new Vector3(1.32f + 0.14f * U(r.seed, k, 8315), 0.055f, 0.29f), turn);
        }
        int parts = Mathf.Max(8, Mathf.RoundToInt(length / 1.6f));
        foreach (float w in new[] { -0.62f, 0.62f })
        {
            foreach (float up in new[] { -0.05f, 0.55f, 1.02f })
            {
                var path = Enumerable.Range(0, parts + 1).Select(i => At(i / (float)parts, w * (up > 0.5f ? 1.18f : 1f), up)).ToArray();
                float thick = up > 0.9f ? 0.045f : up > 0f ? 0.02f : 0.05f;
                g.Tube(path, _ => thick, 6, (_, _) => CityLooks.Rope, null, false);
            }
            g.shown = GrownShown.Whole;
            int nets = Mathf.RoundToInt(length / 0.8f);
            for (int i = 0; i < nets; i++)
            {
                float t = (i + 0.5f) / nets, on = t + (i % 2 == 0 ? 0.35f : -0.35f) / nets;
                g.Tube(new[] { At(t, w, 0f), At(Mathf.Clamp01(on), w * 1.18f, 1f) }, _ => 0.013f, 4, (_, _) => CityLooks.Rope, null, false);
            }
            g.shown = GrownShown.Always;
            foreach (float t in new[] { 0.015f, 0.985f })
            {
                var post = At(t, w * 1.18f, 0f);
                g.Tube(new[] { post - Vector3.up * 0.15f, post + Vector3.up * 1.75f }, _ => 0.07f, 7, (_, _) => Shelf);
                CapLandingKit.Lamp(r, g, post + Vector3.up * 1.72f + side * (0.16f * Mathf.Sign(w)), 0.28f, 0.19f);
            }
        }
        for (int k = 0; k < 3; k++)
        {
            float t = 0.2f + 0.3f * k, w = k % 2 == 0 ? 0.73f : -0.73f;
            CapGrowth.Rope(g, At(t, w, 1.02f), At(t + 0.1f, w, 1.02f), 0.35f, 0.05f, 6, Moss);
        }
        return r;
    }

    static KitRecipe Quay(Func<Vector2, float> height)
    {
        var r = Recipe("the quay", 91);
        var g = new Grown(r);
        const float top = CapLanding.DeckHigh, half = 2.4f;
        float end = 131.5f - CapLanding.QuayHead.y;
        r.Begin(KitPart.Decking, Shelf);
        void Deck(float x0, float x1, float z0, float z1)
        {
            int k = 0;
            for (float z = z0; z < z1 - 0.05f; z += 0.42f, k++)
                r.Box(U(k, (int)(x0 * 3f), 8321) < 0.45f ? CapGrowth.WornShelf : Shelf, new Vector3(x0 - 0.12f * U(k, 1, 8322), top - 0.1f - 0.02f * U(k, 2, 8322), z + 0.012f), new Vector3(x1 + 0.12f * U(k, 3, 8322), top - 0.02f * U(k, 4, 8322), Mathf.Min(z1, z + 0.42f) - 0.012f));
        }
        Deck(-half, half, 4.4f, end);
        Deck(-7f, 7f, 0f, 4.4f);
        QuayRamp(r, g, height, end, top);
        void Pile(float x, float z, bool tall)
        {
            float bed = height(CapLanding.QuayHead + new Vector2(x, z)) - 0.6f, up = tall ? top + 0.95f : top - 0.12f;
            if (bed > top - 0.4f) return;
            var path = new[] { new Vector3(x, bed, z), new Vector3(x + 0.05f, 0f, z), new Vector3(x, up, z) };
            g.Tube(path, t => 0.36f - 0.1f * t, 10, (_, j) => j > 2 ? tall ? Tuff : CapGrowth.WornTuff : CityLooks.Damp, (a, t) => 1f + 0.06f * CapGrowth.Wave(a + 7f * t, (int)(x * 5f + z * 11f), 2, 6));
            if (tall) CapGrowth.Cap(g, new CapForm { at = new Vector3(x, up, z), reach = 0.42f, high = 0.24f, inner = 0.1f, droop = 0.06f, number = (int)(x * 9f + z), sides = 12, rings = 4 });
        }
        foreach (float x in new[] { -6.7f, -2.3f, 2.3f, 6.7f }) { Pile(x, 0.35f, true); Pile(x, 4f, Mathf.Abs(x) > 5f); }
        for (float z = 8.5f; z < end; z += 4.2f) foreach (float x in new[] { -half + 0.05f, half - 0.05f }) Pile(x, z, false);
        foreach (float x in new[] { -half - 0.05f, half + 0.05f }) r.Box(Shelf, new Vector3(x - 0.12f, top - 0.3f, 4.4f), new Vector3(x + 0.12f, top - 0.1f, end));
        foreach (var (x, z) in new[] { (-6.5f, 2.2f), (6.5f, 2.2f), (-2.2f, 13f), (2.2f, 21f), (-2.2f, 29f) }) Post(r, g, new Vector3(x, top, z), 2.35f);
        CapGrowth.Little(g, new Vector3(-6.1f, top, 3.5f), 5.6f, 1.15f, 8, Lantern);
        r.Glow(SolidShape.Dome, Lantern, new Vector3(-6.1f, top + 4.4f, 3.5f), Vector3.one * 1.8f, Quaternion.identity);
        for (int k = 0; k < 4; k++) Crate(r, g, new Vector3(-5.2f + 0.95f * (k % 3), top + (k == 3 ? 0.62f : 0f), 2.6f + 0.25f * (k % 2)), 12f * k, k);
        for (int k = 0; k < 3; k++) Sack(g, new Vector3(4.2f + 0.62f * k, top, 3f + 0.2f * (k % 2)), 0.36f, k, k == 1 ? Dye : Puff);
        Trap(g, new Vector3(5.1f, top, 1.2f), 25f, 4);
        Trap(g, new Vector3(5.9f, top, 1.7f), -40f, 5);
        Coil(g, new Vector3(-3.6f, top, 1.2f), 0.42f);
        Coil(g, new Vector3(1.7f, top, 9f), 0.36f);
        for (int s = 0; s < 6; s++) r.Box(Tuff, new Vector3(6.98f, top - 0.32f - 0.3f * s, 2.8f), new Vector3(7.3f, top - 0.2f - 0.3f * s, 3.7f));
        return r;
    }

    const float RampLong = 4.2f, RampPlank = 0.42f, RampHalf = 1.6f;

    static void QuayRamp(KitRecipe r, Grown g, Func<Vector2, float> height, float from, float top)
    {
        float foot = height(CapLanding.QuayHead + new Vector2(0f, from + RampLong)) + 0.05f;
        float Up(float along) => Mathf.Lerp(top, foot, along / RampLong);
        int planks = Mathf.RoundToInt(RampLong / RampPlank);
        for (int k = 0; k < planks; k++)
        {
            float up = Up((k + 0.5f) * RampPlank), wide = RampHalf + 0.1f * U(k, 3, 8324);
            r.Box(U(k, 1, 8324) < 0.45f ? CapGrowth.WornShelf : Shelf, new Vector3(-wide, up - 0.09f, from + k * RampPlank - 0.03f), new Vector3(wide, up, from + (k + 1) * RampPlank + 0.012f));
        }
        foreach (float x in new[] { 0.12f - RampHalf, RampHalf - 0.12f }) g.Tube(new[] { new Vector3(x, top - 0.2f, from - 0.3f), new Vector3(x, Up(RampLong) - 0.2f, from + RampLong) }, _ => 0.1f, 6, (_, _) => CityLooks.CapFoot);
    }

    public static void Post(KitRecipe r, Grown g, Vector3 at, float high)
    {
        g.Tube(new[] { at - Vector3.up * 0.3f, at + Vector3.up * high * 0.5f + new Vector3(0.05f, 0f, 0.02f), at + Vector3.up * high }, t => 0.1f - 0.04f * t, 8, (_, j) => j < 2 ? CityLooks.CapFoot : Flesh);
        var cage = at + Vector3.up * (high - 0.42f);
        CapGrowth.Puffball(g, cage, 0.2f, (int)(at.x * 3f), Moss);
        for (int k = 0; k < 5; k++)
        {
            float a = Round * k / 5f;
            var out_ = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            g.Tube(new[] { cage - Vector3.up * 0.26f + out_ * 0.05f, cage + out_ * 0.27f, cage + Vector3.up * 0.28f + out_ * 0.05f }, _ => 0.018f, 4, (_, _) => Shelf);
        }
        CapGrowth.Cap(g, new CapForm { at = at + Vector3.up * (high - 0.06f), reach = 0.46f, high = 0.3f, inner = 0.05f, droop = 0.08f, number = (int)(at.x * 5f + at.z * 3f), sides = 14, rings = 5, gills = 14 });
        g.Tube(new[] { at + new Vector3(0f, high * 0.42f, 0f), at + new Vector3(0.17f, high * 0.42f, 0f) }, _ => 0.02f, 4, (_, _) => Shelf);
        g.Tube(new[] { at + new Vector3(0.2f, high * 0.42f - 0.02f, 0f), at + new Vector3(0.2f, high * 0.42f + 0.1f, 0f) }, t => 0.05f + 0.03f * t, 8, (_, _) => Tuff);
        r.Glow(SolidShape.Dome, Moss, cage, Vector3.one * 0.9f, Quaternion.identity);
    }

    public static void Crate(KitRecipe r, Grown g, Vector3 at, float turn, int number)
    {
        r.Begin(KitPart.Plank, Shelf);
        var q = Quaternion.Euler(0f, turn, 0f);
        for (int k = 0; k < 4; k++)
            foreach (float s in new[] { -1f, 1f })
            {
                r.Add(SolidShape.Box, k % 2 == 0 ? Shelf : CapGrowth.WornShelf, at + q * new Vector3(0f, 0.08f + 0.15f * k, 0.3f * s), new Vector3(0.78f, 0.13f, 0.035f), q);
                r.Add(SolidShape.Box, k % 2 == 1 ? Shelf : CapGrowth.WornShelf, at + q * new Vector3(0.37f * s, 0.08f + 0.15f * k, 0f), new Vector3(0.035f, 0.13f, 0.6f), q);
            }
        r.Add(SolidShape.Box, CapGrowth.WornShelf, at + Vector3.up * 0.42f, new Vector3(0.7f, 0.02f, 0.56f), q);
        for (int k = 0; k < 5; k++) CapGrowth.Little(g, at + q * new Vector3(-0.24f + 0.12f * k, 0.4f, 0.1f * (k % 2 == 0 ? 1f : -1f)), 0.24f, 0.13f, number * 7 + k, number % 2 == 0 ? Lantern : null, false);
    }

    public static void Sack(Grown g, Vector3 at, float size, int number, string look)
    {
        g.Sheet(12, 7, (i, j) =>
        {
            float a = Round * i / 12f, v = j / 7f, out_ = v < 0.8f ? Mathf.Sin(Mathf.PI * (0.14f + 0.72f * v)) : v < 0.95f ? 0.3f : 0.4f;
            return at + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * (size * out_ * (1f + 0.06f * CapGrowth.Wave(a, number, 2, 6)) * (j == 0 ? 0.8f : 1f)) + Vector3.up * (size * 2.1f * v);
        }, (_, _) => look, true);
        g.Tube(new[] { at + Vector3.up * size * 1.76f, at + Vector3.up * size * 1.84f }, _ => size * 0.36f, 8, (_, _) => CityLooks.Rope);
    }

    public static void Trap(Grown g, Vector3 at, float turn, int number)
    {
        var q = Quaternion.Euler(0f, turn, 0f);
        for (int k = 0; k < 9; k++)
        {
            float a = Round * k / 9f;
            Vector3 P(float t) => at + q * new Vector3(Mathf.Cos(a) * (0.27f - 0.1f * t * t), 0.29f + Mathf.Sin(a) * (0.27f - 0.1f * t * t), 1f * t - 0.5f);
            g.Tube(new[] { P(0f), P(0.5f), P(1f) }, _ => 0.014f, 4, (_, _) => Shelf);
        }
        foreach (float t in new[] { 0f, 0.33f, 0.66f, 1f })
        {
            float round = 0.27f - 0.1f * t * t;
            g.Tube(Enumerable.Range(0, 11).Select(i => at + q * new Vector3(Mathf.Cos(Round * i / 10f) * round, 0.29f + Mathf.Sin(Round * i / 10f) * round, t - 0.5f)).ToArray(), _ => 0.018f, 4, (_, _) => CapGrowth.WornShelf);
        }
    }

    public static void Coil(Grown g, Vector3 at, float reach)
    {
        var path = Enumerable.Range(0, 44).Select(i => at + new Vector3(Mathf.Cos(i * 0.6f) * reach * (1f - 0.1f * (i % 7) / 7f), 0.04f + 0.0065f * i, Mathf.Sin(i * 0.6f) * reach * (1f - 0.1f * (i % 5) / 5f))).ToArray();
        g.Tube(path, _ => 0.032f, 5, (_, _) => CityLooks.Rope);
    }

    static KitRecipe Boat(int number, bool over, bool long_)
    {
        var r = Recipe(long_ ? "a long cap boat" : "a cap boat", 300 + number);
        var g = new Grown(r);
        float across = long_ ? 1.05f : 0.95f + 0.2f * U(number, 1, 8331), along = long_ ? 3.1f : across * 1.12f, deep = long_ ? 0.95f : 0.8f;
        if (over)
        {
            g.at = Vector3.up * deep * 0.98f;
            g.turn = Quaternion.Euler(4f, 0f, 176f);
        }
        Vector3 Hull(int i, float v, float inset)
        {
            float a = Round * i / 32f, phi = v * Mathf.PI * 0.5f, w = 1f + 0.03f * CapGrowth.Wave(a, number, 3, 7);
            return new Vector3(Mathf.Cos(a) * (across - inset) * Mathf.Sin(phi) * w, deep * (1f - Mathf.Pow(Mathf.Max(0f, Mathf.Cos(phi)), 0.8f)) + inset * (1f - v) + 0.05f * v * CapGrowth.Wave(a, number + 1, 2, 4), Mathf.Sin(a) * (along - inset) * Mathf.Sin(phi) * w);
        }
        g.Sheet(32, 9, (i, j) => Hull(i, j / 9f, 0f), (_, j) => j < 3 ? CityLooks.CapCrown : j == 8 ? CityLooks.CapRim : CityLooks.CapSkin, true);
        g.Sheet(32, 9, (i, j) => Hull(i, 1f - j / 9f, 0.08f), (_, _) => CityLooks.CapGill, true);
        g.Sheet(32, 1, (i, j) => Hull(i, 1f, j == 0 ? 0f : 0.08f) + Vector3.up * 0.01f, (_, _) => Puff, true);
        for (int k = 0; k < 36; k++)
        {
            float a = 32f * k / 36f;
            Vector3 P(float v, float up)
            {
                int i = Mathf.FloorToInt(a);
                return Vector3.Lerp(Hull(i, v, 0.085f + up), Hull((i + 1) % 32, v, 0.085f + up), a - i);
            }
            g.Leaf(5, 1, (i, j) => P(0.3f + 0.66f * i / 5f, j == 0 ? 0f : 0.07f), CityLooks.CapFoot);
        }
        var was = (g.at, g.turn);
        if (!over)
        {
            g.at = Vector3.zero;
            foreach (float z in long_ ? new[] { -1.4f, 0.2f, 1.6f } : new[] { 0.05f })
                g.Sheet(6, 2, (i, j) => new Vector3((i / 3f - 1f) * across * 0.93f, deep * 0.66f, z + 0.16f * (1f - j)), (_, _) => Shelf);
            g.Tube(new[] { new Vector3(-0.2f, deep * 0.72f, -along * 0.7f), new Vector3(0.25f, deep * 0.8f, along * 0.55f) }, _ => 0.028f, 5, (_, _) => Shelf);
            CapGrowth.Bracket(g, new Vector3(0.25f, deep * 0.82f, along * 0.5f), 8f, 0.26f, 0.42f, 0.04f, 3);
            Coil(g, new Vector3(-0.3f, 0.3f, 0.45f), 0.2f);
            if (long_)
            {
                for (int k = 0; k < 4; k++) Sack(g, new Vector3(0.3f * (k % 2 == 0 ? 1f : -1f), 0.25f, -0.8f + 0.5f * k), 0.32f, k, k == 2 ? Dye : Puff);
                g.Tube(new[] { new Vector3(0f, 0.2f, 1f), new Vector3(0.03f, 2f, 1.02f), new Vector3(0f, 3.7f, 0.95f) }, t => 0.075f - 0.03f * t, 8, (_, _) => Shelf);
                CapGrowth.Cap(g, new CapForm { at = new Vector3(0f, 3.62f, 0.95f), reach = 0.34f, high = 0.3f, inner = 0.05f, droop = 0.05f, number = 8, sides = 14, rings = 5, skin = Lantern, crown = Lantern, rim = Puff });
                r.Glow(SolidShape.Dome, Lantern, new Vector3(0f, 3.5f, 0.95f), Vector3.one * 0.7f, Quaternion.identity);
                var roll = Enumerable.Range(0, 7).Select(i => new Vector3(-0.1f + 0.05f * Mathf.Sin(i * 2f), 0.9f + 0.4f * i, 1.02f)).ToArray();
                g.Tube(roll, t => 0.13f * Mathf.Sin(Mathf.PI * (0.15f + 0.7f * t)), 8, (_, _) => Dye);
            }
        }
        (g.at, g.turn) = was;
        return r;
    }

    static KitRecipe Stall(int number)
    {
        var r = Recipe("spore stall", 500 + number, 0f, 0f);
        var g = new Grown(r);
        foreach (float x in new[] { -0.75f, 0.75f })
            for (int k = 0; k < 3; k++) CapGrowth.Boulder(g, new Vector3(x + 0.05f * (k % 2), 0.12f + 0.26f * k, 0.1f), new Vector3(0.3f - 0.02f * k, 0.2f, 0.27f), 40f * k + 20f * x, number * 5 + k, (k + number) % 2 == 0 ? Tuff : CapGrowth.WornTuff);
        g.Sheet(16, 4, (i, j) =>
        {
            float a = Round * i / 16f, v = 1f - j / 4f;
            return new Vector3(Mathf.Cos(a) * 1.2f * v * (1f + 0.03f * CapGrowth.Wave(a, number, 3, 7)), 0.86f - 0.02f * v, 0.1f + Mathf.Sin(a) * 0.48f * v);
        }, (_, j) => j == 0 ? Puff : j % 2 == 0 ? CapGrowth.WornShelf : Shelf, true);
        g.Sheet(16, 1, (i, j) =>
        {
            float a = Round * i / 16f, v = j;
            return new Vector3(Mathf.Cos(a) * 1.2f * v, 0.72f + 0.1f * v, 0.1f + Mathf.Sin(a) * 0.48f * v);
        }, (_, _) => CityLooks.CapGill, true);
        float lean = 0.3f * (U(number, 1, 8341) - 0.5f), high = 2.35f + 0.5f * U(number, 2, 8341), reach = 1.45f + 0.35f * U(number, 3, 8341);
        g.Tube(new[] { new Vector3(0.1f, -0.2f, -0.62f), new Vector3(0.1f + lean * 0.3f, 1.2f, -0.6f), new Vector3(lean, high + 0.2f, -0.3f) }, t => 0.17f - 0.05f * t, 10, (_, j) => j < 2 ? CityLooks.CapFoot : Flesh, (a, t) => 1f + 0.05f * CapGrowth.Wave(a, number, 4, 8));
        CapGrowth.Cap(g, new CapForm { at = new Vector3(lean, high, -0.25f), reach = reach, high = 0.7f + 0.3f * U(number, 4, 8341), inner = 0.14f, droop = 0.2f, tilt = new Vector2(0.4f * lean, 0.1f), number = number + 60, sides = 26, rings = 9, gills = 34 });
        CapLandingKit.Lamp(r, g, new Vector3(lean + 0.75f, high + 0.02f, 0.3f), 0.35f, 0.15f);
        CapLandingKit.Lamp(r, g, new Vector3(lean - 0.7f, high, 0.35f), 0.42f, 0.13f);
        switch (number % 4)
        {
            case 0:
                for (int k = 0; k < 6; k++) CapGrowth.Little(g, new Vector3(-0.8f + 0.32f * k, 0.85f, 0.1f + 0.14f * (k % 2 == 0 ? 1f : -1f)), 0.26f + 0.08f * (k % 3), 0.15f, number * 9 + k, Lantern);
                break;
            case 1:
                for (int k = 0; k < 4; k++) g.Tube(new[] { new Vector3(-0.75f + 0.42f * k, 0.93f, -0.2f), new Vector3(-0.72f + 0.42f * k, 0.93f, 0.4f) }, _ => 0.085f, 9, (_, _) => k == 1 ? Dye : k == 3 ? CityLooks.CapRim : Puff);
                CapLandingKit.Cloth(g, new Vector3(-0.7f, high - 0.1f, -0.2f), new Vector3(0.1f, high - 0.1f, -0.2f), 0.8f, Dye, number);
                break;
            case 2:
                for (int k = 0; k < 3; k++) Sack(g, new Vector3(-0.7f + 0.55f * k, 0.85f, 0.05f), 0.19f, k, Puff);
                for (int k = 0; k < 5; k++) CapGrowth.Puffball(g, new Vector3(0.45f + 0.13f * (k % 3), 0.9f + 0.09f * (k / 3), 0.15f + 0.1f * (k % 2)), 0.08f, k, CityLooks.CapFoot);
                break;
            default:
                for (int k = 0; k < 7; k++) CapGrowth.Little(g, new Vector3(-0.85f + 0.28f * k, 0.84f, 0.12f * (k % 2 == 0 ? 1f : -1f)), 0.2f, 0.16f, number * 9 + k, k % 3 == 0 ? Puff : null);
                break;
        }
        Sack(g, new Vector3(1.05f, -0.03f, -0.75f), 0.34f, number, Puff);
        Sack(g, new Vector3(-0.95f, -0.03f, -0.7f), 0.28f, number + 1, number % 4 == 1 ? Dye : Puff);
        return r;
    }

    static void MarketTrees(CapLandingPlan p, Action<KitRecipe, Vector2, float> put, Func<Vector2, float, bool> clear)
    {
        int n = 0;
        foreach (var (x, z, high, reach) in new[] { (5.2f, 4.6f, 4.9f, 3.6f), (6.4f, 1.6f, 5.2f, 3.1f), (-5f, -5.2f, 6.6f, 4.2f), (-5.6f, 4.8f, 4.6f, 2.9f), (4.9f, -5.8f, 7.4f, 4.8f) })
        {
            var at = CapLanding.MarketAt + new Vector2(x, z);
            if (!clear(at, 0.5f) || p.stalls.Any(s => Vector2.Distance(s.at, at) < 1.5f)) continue;
            var c = new CapTree("a market cap", at.x, at.y, 0.42f, high, reach, reach * 0.5f, 0f, 0.7f * (U(n, 1, 8351) - 0.5f), 0.7f * (U(n, 2, 8351) - 0.5f), false, false);
            var r = Recipe(c.name, c.Number);
            var g = new Grown(r);
            var s = CapLanding.StemOf(c);
            s.sides = 18;
            s.rings = 10;
            CapGrowth.Stem(g, s);
            CapGrowth.Skirt(g, s, 0.7f, 0.6f, 0.45f, 22);
            CapGrowth.MossOn(g, s, 1.1f, 5);
            Dome(g, r, c, 46, 13, 84);
            for (int k = 0; k < 3; k++) CapLandingKit.Lamp(r, g, new Vector3(Mathf.Cos(2.1f * k + n), 0f, Mathf.Sin(2.1f * k + n)) * (reach * 0.62f) + Vector3.up * (high + 0.1f), 1.1f + 0.4f * k, 0.24f);
            put(r, at, 0f);
            n++;
        }
        var basin = Recipe("the drip basin", 77);
        var b = new Grown(basin);
        b.Tube(new[] { new Vector3(0f, -0.2f, 0f), new Vector3(0f, 0.35f, 0f), new Vector3(0f, 0.62f, 0f) }, t => 0.42f - 0.1f * t, 12, (_, _) => CapGrowth.WornTuff, (a, _) => 1f + 0.05f * CapGrowth.Wave(a, 4, 2, 5));
        b.Sheet(24, 4, (i, j) => new Vector3(Mathf.Cos(Round * i / 24f), 0f, Mathf.Sin(Round * i / 24f)) * (0.3f + 0.72f * Mathf.Sin(j / 4f * 1.5f)) + Vector3.up * (0.5f + 0.5f * Mathf.Pow(j / 4f, 1.7f)), (_, _) => Tuff, true, true);
        b.Sheet(24, 2, (i, j) => new Vector3(Mathf.Cos(Round * i / 24f), 0f, Mathf.Sin(Round * i / 24f)) * (1.02f - 0.08f * j) + Vector3.up * (1f - 0.08f * (j == 2 ? 1f : 0f)), (_, _) => CapGrowth.WornTuff, true);
        b.Sheet(24, 1, (i, j) => new Vector3(Mathf.Cos(Round * i / 24f), 0f, Mathf.Sin(Round * i / 24f)) * (0.95f * (1f - j)) + Vector3.up * 0.93f, (_, _) => CityLooks.MilkPool, true);
        foreach (var off in new[] { new Vector2(-3.6f, 0.4f), new Vector2(3.9f, -1.2f), new Vector2(-3.4f, -3.4f), new Vector2(3.6f, 3.4f) })
            if (clear(CapLanding.MarketAt + off, 0.75f))
            {
                put(basin, CapLanding.MarketAt + off, 0f);
                break;
            }
    }

    static void Lamps(CapLandingPlan p, Action<KitRecipe, Vector2, float> put, Func<Vector2, float, bool> clear)
    {
        int n = 0;
        var set = new List<Vector2>();
        foreach (var w in p.ways)
        {
            float every = w.kind switch { CapWay.Street => 11.5f, CapWay.Ring => 17f, CapWay.Lane => 17f, _ => 0f };
            if (every <= 0f) continue;
            float length = CapLanding.LengthOf(w.line);
            for (float s = every * 0.4f; s < length; s += every, n++)
                foreach (float side in new[] { n % 2 == 0 ? 1f : -1f, n % 2 == 0 ? -1f : 1f })
                {
                    var on = CapLanding.At(w.line, s, out var way);
                    var at = on + new Vector2(way.y, -way.x) * (side * (w.half + LampOff));
                    if (p.Off(at) < LampOff * 0.8f || p.OffWalls(at) < 0.4f || p.OffPlaces(at) < 0.3f || set.Any(o => Vector2.Distance(o, at) < 6f) || p.stalls.Any(o => Vector2.Distance(o.at, at) < 2f)) continue;
                    Stand(at, on, w.kind == CapWay.Street);
                    break;
                }
        }
        void Stand(Vector2 at, Vector2 on, bool main)
        {
            set.Add(at);
            if (main)
            {
                put(CapLandingTown.StreetLantern(set.Count, (on - at).normalized), at, 0f);
                return;
            }
            var r = Recipe("a moss lamp", 700 + set.Count);
            Post(r, new Grown(r), Vector3.zero, 2.3f + 0.3f * U(set.Count, 1, 8361));
            put(r, at, 360f * U(set.Count, 2, 8361));
        }
        foreach (var at in CapLanding.Crossings(p))
        {
            if (set.Any(o => Vector2.Distance(o, at) < 5.5f)) continue;
            foreach (int k in Enumerable.Range(0, 60))
            {
                var q = at + new Vector2(Mathf.Cos(2.39996f * k), Mathf.Sin(2.39996f * k)) * (1.4f + 0.055f * k);
                if (p.Off(q) < LampOff * 0.8f || p.OffWalls(q) < 0.4f || p.OffPlaces(q) < 0.3f || p.stalls.Any(o => Vector2.Distance(o.at, q) < 2f)) continue;
                Stand(q, at, false);
                break;
            }
        }
    }

    static void Water(CapLandingPlan p, List<(KitRecipe, Vector3, float)> all, Func<Vector2, float> height)
    {
        var pool = Recipe("the milky pool", 5);
        new Grown(pool).Sheet(48, 4, (i, j) => new Vector3(Mathf.Cos(Round * i / 48f), 0f, Mathf.Sin(Round * i / 48f)) * (PoolReach * 1.7f * (1f - j / 4f)), (_, _) => CityLooks.MilkPool, true);
        all.Add((pool, new Vector3(CapLandingGround.Pool.x, CapLandingGround.PoolLevel, CapLandingGround.Pool.y), 0f));
        var line = CapLandingGround.Brook;
        var brook = Recipe("the brook", 6);
        var from = line[0];
        float low = CapLandingGround.PoolLevel;
        var up = new List<float>();
        foreach (var q in line)
        {
            low = Mathf.Min(low, height(q) + 0.24f);
            up.Add(Mathf.Max(0.03f, low));
        }
        new Grown(brook).Sheet(line.Length - 1, 2, (i, j) =>
        {
            var way = (line[Mathf.Min(line.Length - 1, i + 1)] - line[Mathf.Max(0, i - 1)]).normalized;
            var q = line[i] + new Vector2(way.y, -way.x) * (1.9f * (j - 1f)) - from;
            return new Vector3(q.x, up[i] - up[0], q.y);
        }, (_, _) => CityLooks.MilkPool, false, true);
        all.Add((brook, new Vector3(from.x, up[0], from.y), 0f));
        int stained = Array.FindIndex(line, q => q.y < CapLanding.DyeYard.y);
        var stain = Recipe("the dye in the brook", 7);
        new Grown(stain).Sheet(line.Length - 1 - stained, 2, (i, j) =>
        {
            int k = i + stained;
            var way = (line[Mathf.Min(line.Length - 1, k + 1)] - line[Mathf.Max(0, k - 1)]).normalized;
            var q = line[k] + new Vector2(way.y, -way.x) * ((0.25f + 0.08f * Mathf.Min(i, 12) + 0.18f * U(k, j, 8376)) * (j - 1f) + 0.25f * Mathf.Sin(0.9f * i)) - from;
            return new Vector3(q.x, up[k] - up[0] + 0.02f, q.y);
        }, (_, _) => Dye, false, true);
        all.Add((stain, new Vector3(from.x, up[0], from.y), 0f));
        foreach (var w in p.ways.Where(w => w.kind is CapWay.Lane or CapWay.Crawl))
            for (int i = 1; i < w.line.Length; i++)
                for (int k = 1; k < line.Length; k++)
                {
                    if (!WaysThroughWalls.Crosses(w.line[i - 1], w.line[i], line[k - 1], line[k], out var on)) continue;
                    var way = (w.line[i] - w.line[i - 1]).normalized;
                    var r = Recipe(Crossing, k);
                    r.Begin(KitPart.Bridge, Tuff);
                    float half = w.half + 0.15f, a = height(on - way * 3.1f) + 0.06f, b = height(on + way * 3.1f) + 0.06f, base_ = height(on);
                    for (int s = 0; s < 7; s++)
                    {
                        float t = (s + 0.5f) / 7f, arch = 0.22f * Mathf.Sin(Mathf.PI * t);
                        r.Add(SolidShape.Box, s % 2 == 0 ? Tuff : CapGrowth.WornTuff, new Vector3(0f, Mathf.Lerp(a, b, t) + arch - 0.14f - base_, (t - 0.5f) * CrossingLong), new Vector3(half * 2f + 0.15f * U(s, k, 8371), 0.28f, 0.92f), Quaternion.identity);
                    }
                    all.Add((r, new Vector3(on.x, base_, on.y), FishingQuarter.Bearing(way)));
                }
    }

    const string Crossing = "a brook crossing";
    const float CrossingLong = 6.2f;

    public const float StepsFrom = 0.19f, StepHigh = 0.17f;

    static void Steps(CapLandingPlan p, List<(KitRecipe, Vector3, float)> all, Func<Vector2, float> height)
    {
        foreach (var w in p.ways.Where(w => w.kind is not CapWay.Quay and not CapWay.Door))
        {
            float length = CapLanding.LengthOf(w.line), s = 0.8f;
            for (int k = 0; s < length - 0.8f; k++)
            {
                var on = CapLanding.At(w.line, s, out var way);
                float grade = (height(on + way * 0.9f) - height(on - way * 0.9f)) / 1.8f, steep = Mathf.Abs(grade);
                if (steep < StepsFrom)
                {
                    s += 0.3f;
                    continue;
                }
                if (all.Any(o => o.Item1.type == Crossing && new Vector2(o.Item2.x - on.x, o.Item2.z - on.y).magnitude < CrossingLong * 0.5f + 0.5f))
                {
                    s += 0.3f;
                    continue;
                }
                float tread = Mathf.Clamp(StepHigh / steep, 0.28f, 0.95f), foot = height(on);
                var up = grade > 0f ? way : -way;
                var r = Recipe("a tuff step", k);
                r.Begin(KitPart.Stair, Tuff);
                int slabs = Mathf.Max(1, Mathf.RoundToInt(w.half * 1.8f / 1.5f));
                for (int i = 0; i < slabs; i++)
                {
                    float wide = w.half * 1.84f / slabs, x = (i + 0.5f - slabs * 0.5f) * wide;
                    var at = on + new Vector2(up.y, -up.x) * x;
                    r.Add(SolidShape.Box, U(k * 5 + i, 1, 8375) < 0.45f ? CapGrowth.WornTuff : Tuff, new Vector3(x, height(at) - foot + 0.02f - 0.14f + 0.03f * U(k * 5 + i, 2, 8375), 0f), new Vector3(wide - 0.03f, 0.28f, tread + 0.1f + 0.08f * U(k * 5 + i, 3, 8375)), Quaternion.Euler(0f, 5f * (U(k * 5 + i, 4, 8375) - 0.5f), 0f));
                }
                all.Add((r, new Vector3(on.x, foot, on.y), FishingQuarter.Bearing(up)));
                s += tread;
            }
        }
    }

    static void Kerb(CapLandingPlan p, Action<KitRecipe, Vector2, float> put, Func<Vector2, float, bool> clear)
    {
        var ring = p.QueenAt;
        foreach (var w in p.ways.Where(w => w.kind == CapWay.Street))
            for (float s = 4f; s < CapLanding.LengthOf(w.line) - 1f; s += 2.1f)
                foreach (float side in new[] { -1f, 1f })
                {
                    int n = Mathf.RoundToInt(s * 10f) * 2 + (side > 0f ? 1 : 0);
                    var on = CapLanding.At(w.line, s, out var way);
                    var at = on + new Vector2(way.y, -way.x) * (side * (w.half + 0.34f + 0.15f * U(n, 1, 8385)));
                    if (U(n, 2, 8385) < 0.16f || p.Off(at) < 0.1f || p.OffWalls(at) < 0.35f || p.stalls.Any(o => Vector2.Distance(o.at, at) < 1.6f)) continue;
                    var r = Recipe("a street stone", 1400 + n);
                    float size = 0.17f + 0.2f * U(n, 3, 8385);
                    CapGrowth.Boulder(new Grown(r), Vector3.zero, new Vector3(size, size * 0.85f, size * (1f + 0.9f * U(n, 4, 8385))), FishingQuarter.Bearing(way) + 14f * (U(n, 5, 8385) - 0.5f), n, U(n, 6, 8385) < 0.4f ? CapGrowth.WornTuff : Tuff);
                    put(r, at, 0f);
                }
        for (int k = 0; k < 88; k++)
        {
            float a = Round * k / 88f;
            var out_ = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            var at = ring + out_ * (CapLanding.RingReach + 3.15f + 0.3f * U(k, 1, 8381));
            if (clear(at, 0.3f) && k % 11 != 5)
            {
                var r = Recipe("a ring stone", 900 + k);
                float high = 0.4f + 0.5f * U(k, 2, 8381);
                CapGrowth.Boulder(new Grown(r), Vector3.zero, new Vector3(0.42f, high, 0.75f + 0.45f * U(k, 4, 8381)), -a * Mathf.Rad2Deg, k, U(k, 3, 8381) < 0.5f ? Tuff : CapGrowth.WornTuff);
                if (k % 4 == 0) CapGrowth.Puffball(new Grown(r), new Vector3(0.05f, high - 0.14f, 0.1f), 0.24f, k, Moss + KitMesh.Worn);
                put(r, at, 0f);
            }
            var inner = ring + out_ * (16.5f + 1.1f * U(k, 7, 8381));
            if (k % 2 == 0 && clear(inner, 0.45f))
            {
                var r = Recipe("a cap of the queen's ring", 1000 + k);
                CapGrowth.Little(new Grown(r), new Vector3(0f, -0.05f, 0f), 0.6f + 1.1f * U(k, 8, 8381), 0.35f + 0.4f * U(k, 9, 8381), 1000 + k, k % 14 == 0 ? Lantern : null);
                if (k % 14 == 0) r.Glow(SolidShape.Dome, Lantern, Vector3.up, Vector3.one * 0.8f, Quaternion.identity);
                put(r, inner, 0f);
            }
        }
    }

    public const float RootReach = 6.6f;

    static IEnumerable<float> Rooted(CapLandingPlan p)
    {
        float Clear(float s)
        {
            var on = CapLanding.At(CapLanding.CrawlLine, s, out var way);
            var side = new Vector2(way.y, -way.x);
            float least = float.MaxValue;
            for (int k = 0; k <= 32; k++)
            {
                float t = k / 32f, x = -Mathf.Cos(Mathf.PI * t) * RootReach;
                if (Mathf.Abs(x) > 2.6f) least = Mathf.Min(least, p.OffWalls(on + side * x + way * (1.6f * (t - 0.5f))));
            }
            return least;
        }
        var taken = new List<float>();
        foreach (float s in Enumerable.Range(4, 74).Select(k => k * 0.5f).OrderByDescending(Clear))
            if (taken.Count < 3 && Clear(s) > 0.45f && taken.All(o => Mathf.Abs(o - s) > 6f)) taken.Add(s);
        return taken.OrderBy(s => s);
    }

    static void Overhead(CapLandingPlan p, List<(KitRecipe, Vector3, float)> all, Func<Vector2, float> height)
    {
        var huts = p.buildings.Where(b => b.kit == CapLandingKit.RootHut).ToList();
        int n = 0;
        foreach (float s in Rooted(p))
        {
            var on = CapLanding.At(CapLanding.CrawlLine, s, out var way);
            var side = new Vector2(way.y, -way.x);
            float up = height(on), reach = RootReach;
            var r = Recipe("a root over the Crawl", 1300 + (int)s);
            var path = new List<Vector3>();
            for (int k = 0; k <= 16; k++)
            {
                float t = k / 16f, x = -Mathf.Cos(Mathf.PI * t) * reach;
                var q = side * x + way * (1.6f * (t - 0.5f));
                float y = k is 0 or 16 ? height(on + q) - up - 0.5f : 3.9f * Mathf.Pow(Mathf.Sin(Mathf.PI * t), 0.5f) + 0.15f * Mathf.Sin(7f * t + s);
                path.Add(new Vector3(q.x, y, q.y));
            }
            var g = new Grown(r);
            g.Tube(path, t => 0.55f - 0.2f * t + 0.1f * Mathf.Pow(Mathf.Abs(2f * t - 1f), 5f), 12, (i, j) => j < 4 || j > 14 || i % 6 == 0 ? CityLooks.CapFoot : Flesh, (a, t) => 1f + 0.07f * CapGrowth.Wave(a + 6f * t, (int)s, 3, 6));
            for (int k = 4; k < 13; k += 2) CapGrowth.Puffball(g, path[k] + Vector3.up * 0.36f, 0.2f + 0.14f * U((int)s, k, 8395), k, Moss);
            r.Glow(SolidShape.Dome, Moss, path[8] - Vector3.up * 0.7f, Vector3.one * 0.7f, Quaternion.identity);
            all.Add((r, new Vector3(on.x, up, on.y), 0f));
        }
        for (float s = 5.5f; s < 42f; s += 3.6f, n++)
        {
            var on = CapLanding.At(CapLanding.CrawlLine, s, out var way);
            var side = new Vector2(way.y, -way.x);
            float up = height(on), high = 3.05f + 0.35f * U(n, 1, 8391);
            var a = on + side * 2.05f + way * (0.6f * (U(n, 2, 8391) - 0.5f));
            var b = on - side * 2.05f + way * (0.6f * (U(n, 3, 8391) - 0.5f));
            var r = Recipe("a line over the Crawl", 1200 + n);
            var g = new Grown(r);
            Vector3 L(Vector2 q, float y) => new(q.x - on.x, y, q.y - on.y);
            CapGrowth.Rope(g, L(a, high), L(b, high), 0.12f, 0.03f, 6);
            foreach (var q in new[] { a, b })
                if (p.OffWalls(q) > 0.1f && p.Off(q) > 0.1f) g.Tube(new[] { L(q, height(q) - up - 0.3f), L(q, high + 0.12f) }, _ => 0.05f, 6, (_, _) => Shelf);
            if (n % 3 == 2) CapLandingKit.Lamp(r, g, Vector3.Lerp(L(a, high), L(b, high), 0.5f) - Vector3.up * 0.12f, 0.32f, 0.2f);
            else
                for (int k = 0; k < 2; k++)
                {
                    float t = 0.16f + 0.36f * k;
                    CapLandingKit.Cloth(g, Vector3.Lerp(L(a, high), L(b, high), t) - Vector3.up * 0.08f, Vector3.Lerp(L(a, high), L(b, high), t + 0.27f) - Vector3.up * 0.1f, 0.55f + 0.3f * U(n, 4 + k, 8391), (n + k) % 3 == 0 ? Dye : k == 0 ? Puff : CityLooks.Linen, n * 3 + k);
                }
            all.Add((r, new Vector3(on.x, up, on.y), 0f));
        }
    }

    static void Yards(CapLandingPlan p, List<(KitRecipe, Vector3, float)> all, Action<KitRecipe, Vector2, float> put, Func<Vector2, float, bool> clear, Func<Vector2, float> height)
    {
        int n = 0;
        var taken = new List<Vector2>();
        bool Free(Vector2 at, float room) => p.Off(at) > room && p.OffWalls(at) > Mathf.Max(room * 1.3f, room + 0.1f) && p.OffPlaces(at) > room * 0.6f && taken.All(o => Vector2.Distance(o, at) > room + 0.75f) && p.stalls.All(s => Vector2.Distance(s.at, at) > room + 1.3f);
        foreach (var b in p.buildings)
        {
            if (b.kit == CapLandingKit.QueenHall) continue;
            float half = b.wide * 0.5f, face = b.deep * 0.5f;
            var spots = new[] { (1.25f, 0.35f), (-1.35f, 0.35f), (half + 0.5f, -0.6f), (-half - 0.5f, -0.4f), (half + 0.6f, -2.2f), (-half - 0.6f, -2.3f), (2.1f, 0.55f), (-2.2f, 0.6f), (0.8f, -b.deep - 0.5f), (-1.4f, -b.deep - 0.6f) };
            foreach (var (x, z) in spots)
            {
                n++;
                if (U(b.seed, n, 8401) > 0.78f) continue;
                var at = b.at + b.Across * x + b.front * (face + z);
                int what = (int)(U(b.seed, n, 8402) * 8f);
                float room = what switch { 0 or 5 => 0.75f, 1 => 0.6f, _ => 0.52f };
                if (!Free(at, room)) continue;
                taken.Add(at);
                put(Thing(what, b.seed + n, b.household.standing), at, b.Turn + 24f * (U(b.seed, n, 8403) - 0.5f));
            }
        }
        foreach (var (at, turn) in p.stalls)
            foreach (var (x, z, what) in new[] { (2.1f, -0.9f, 5), (-1.9f, -1.3f, 7), (0.6f, -2.3f, 2), (-0.5f, -2.5f, 7), (2.2f, 0.7f, 4) })
            {
                n++;
                var back = new Vector2(Mathf.Cos(turn * Mathf.Deg2Rad), Mathf.Sin(turn * Mathf.Deg2Rad));
                var q = at + back * z + new Vector2(-back.y, back.x) * x;
                if (U(n, 1, 8404) > 0.75f || p.Off(q) < 0.4f || p.OffWalls(q) < 0.45f || p.OffPlaces(q) < 0.3f || taken.Any(o => Vector2.Distance(o, q) < 1.1f)) continue;
                taken.Add(q);
                put(Thing(what, n, Standing.High), q, 60f * U(n, 2, 8404));
            }
        var c = p.Cap("the family cap");
        foreach (var (angle, what) in new[] { (222f, 8), (240f, 3), (205f, 4), (188f, 1), (170f, 2), (152f, 9), (258f, 7), (132f, 8), (84f, 3), (62f, 2) })
        {
            float a = angle * Mathf.Deg2Rad;
            var at = c.at + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * (c.round + 2.75f);
            if (p.Off(at) < 0.05f || p.OffWalls(at) < 0.5f || p.OffPlaces(at) < 0.4f) continue;
            put(Thing(what, (int)angle, Standing.Middle), at, 90f - angle);
        }
        Garland(all, height, new Vector2(253.9f, 272.6f), 5.4f, new Vector2(247.2f, 272f), 3.6f, 4);
        Garland(all, height, new Vector2(255.8f, 271.6f), 5.6f, new Vector2(255.6f, 264.9f), 4.6f, 4);
        Garland(all, height, new Vector2(289.6f, 140.4f), 6.4f, new Vector2(308.6f, 140f), 4.6f, 7);
        Garland(all, height, new Vector2(292.3f, 158.2f), 5.6f, new Vector2(310f, 155f), 4.6f, 7);
        Garland(all, height, new Vector2(286.8f, 176f), 6f, new Vector2(299.4f, 197f), 5.6f, 8);
        Line(p, all, height, new Vector2(261f, 283.6f), new Vector2(267.4f, 278.4f), 2.6f, 41);
        Line(p, all, height, new Vector2(247.6f, 279.4f), new Vector2(249.4f, 268.6f), 2.7f, 42);
        Line(p, all, height, new Vector2(337.2f, 199f), new Vector2(334f, 188.6f), 3f, 43);
        Line(p, all, height, new Vector2(334.2f, 204.4f), new Vector2(339.6f, 201.6f), 3f, 44);
        foreach (var (x, z, what) in new[] { (308f, 130f, 5), (309.4f, 132.5f, 6), (311.5f, 129f, 0), (292.4f, 129.6f, 6), (291f, 131f, 7), (314f, 133f, 5), (322f, 131.5f, 0) })
            if (Free(new Vector2(x, z), 0.3f)) put(Thing(what, (int)(x * 3f), Standing.Middle), new Vector2(x, z), 40f * x);
    }

    static void Garland(List<(KitRecipe, Vector3, float)> all, Func<Vector2, float> height, Vector2 a, float up, Vector2 b, float down, int lamps)
    {
        var r = Recipe("a garland of lanterns", (int)(a.x * 3f + b.y));
        var g = new Grown(r);
        float foot = height(a), sag = 0.05f * (b - a).magnitude;
        Vector3 from = Vector3.up * up, to = new(b.x - a.x, height(b) - foot + down, b.y - a.y);
        CapGrowth.Rope(g, from, to, sag, 0.035f, 14);
        CapGrowth.Rope(g, from - Vector3.up * 0.03f, to - Vector3.up * 0.03f, sag * 1.25f, 0.07f, 14, Moss + KitMesh.Worn);
        for (int k = 0; k < lamps; k++)
        {
            float t = (k + 0.7f) / (lamps + 0.4f);
            CapLandingKit.Lamp(r, g, Vector3.Lerp(from, to, t) - Vector3.up * (4f * sag * t * (1f - t)), 0.24f + 0.16f * (k % 2), 0.15f + 0.05f * (k % 3));
        }
        all.Add((r, new Vector3(a.x, foot, a.y), 0f));
    }

    static void Line(CapLandingPlan p, List<(KitRecipe, Vector3, float)> all, Func<Vector2, float> height, Vector2 a, Vector2 b, float high, int number)
    {
        var r = Recipe("a drying line", number);
        var g = new Grown(r);
        float foot = height(a), far = height(b) - foot;
        var to = new Vector3(b.x - a.x, far, b.y - a.y);
        foreach (var q in new[] { Vector3.zero, to }) g.Tube(new[] { q - Vector3.up * 0.4f, q + Vector3.up * (high + 0.1f) }, _ => 0.06f, 7, (_, _) => Shelf);
        CapGrowth.Rope(g, Vector3.up * high, to + Vector3.up * high, 0.15f, 0.03f, 8);
        int count = Mathf.FloorToInt((b - a).magnitude / 1.35f);
        for (int k = 0; k < count; k++)
        {
            float t0 = (k + 0.12f) / count, t1 = (k + 0.86f) / count;
            Vector3 On(float t) => Vector3.up * high + to * t - Vector3.up * (0.6f * t * (1f - t) + 0.02f);
            CapLandingKit.Cloth(g, On(t0), On(t1), 0.75f + 0.5f * U(number, k, 8411), number >= 43 ? k % 3 == 1 ? CityLooks.Linen : Dye : k % 4 == 2 ? Dye : k % 2 == 0 ? CityLooks.Linen : Puff, number * 5 + k);
        }
        all.Add((r, new Vector3(a.x, foot, a.y), 0f));
    }

    public static KitRecipe Thing(int what, int seed, Standing standing)
    {
        var r = Recipe("a yard thing", seed);
        var g = new Grown(r) { shown = GrownShown.Whole };
        switch (what)
        {
            case 0:
                foreach (float x in new[] { -0.7f, 0.7f }) g.Tube(new[] { new Vector3(x, -0.25f, 0f), new Vector3(x * 0.96f, 1.55f, 0f) }, _ => 0.04f, 6, (_, _) => Shelf);
                foreach (float y in new[] { 0.75f, 1.45f })
                {
                    CapGrowth.Rope(g, new Vector3(-0.72f, y, 0f), new Vector3(0.72f, y, 0f), 0.04f, 0.025f, 5);
                    for (int k = 0; k < 9; k++)
                    {
                        float x = -0.6f + 0.15f * k, long_ = 0.3f + 0.22f * U(seed, k, 8421);
                        g.Leaf(2, 3, (i, j) => new Vector3(x + 0.055f * (i - 1f), y - 0.05f - long_ * j / 3f, 0.05f * Mathf.Sin(2f * j + k)), k % 3 == 0 ? CityLooks.CapFoot : CityLooks.CapRim);
                    }
                }
                break;
            case 1:
                g.Tube(new[] { new Vector3(0f, -0.2f, 0f), new Vector3(0f, 0.5f, 0f) }, t => 0.3f - 0.07f * t, 10, (_, _) => CapGrowth.WornTuff);
                g.Tube(new[] { new Vector3(0f, 0.48f, 0f), new Vector3(0f, 0.62f, 0f) }, _ => 0.42f, 16, (_, _) => Tuff);
                g.Tube(new[] { new Vector3(0.02f, 0.63f, 0f), new Vector3(0.02f, 0.76f, 0f) }, _ => 0.38f, 16, (_, _) => CapGrowth.WornTuff);
                g.Tube(new[] { new Vector3(0.3f, 0.74f, 0f), new Vector3(0.31f, 0.98f, 0f) }, _ => 0.028f, 6, (_, _) => Shelf);
                Sack(g, new Vector3(-0.62f, -0.02f, 0.2f), 0.26f, seed, Puff);
                break;
            case 2:
                CapGrowth.Puffball(g, new Vector3(0f, 0.2f, 0f), 0.32f, seed);
                CapGrowth.Puffball(g, new Vector3(0.62f, 0.16f, 0.15f), 0.27f, seed + 1, CityLooks.CapRim);
                break;
            case 3:
                CapGrowth.Little(g, Vector3.zero, 0.75f, 0.5f, seed);
                g.Tube(new[] { new Vector3(0.1f, 0.78f, 0.05f), new Vector3(0.1f, 0.92f, 0.05f) }, t => 0.05f + 0.03f * t, 8, (_, _) => Tuff);
                CapGrowth.Puffball(g, new Vector3(0.65f, 0.15f, 0f), 0.26f, seed);
                break;
            case 4:
                for (int k = 0; k < 3; k++) Jar(r, g, new Vector3(0.33f * k - 0.3f, 0f, 0.12f * (k % 2)), 0.2f + 0.05f * k, k == 1);
                break;
            case 5:
                Crate(r, g, Vector3.zero, 10f, seed % 7);
                Crate(r, g, new Vector3(0.12f, 0.62f, 0.05f), -14f, seed % 5);
                break;
            case 6:
                Trap(g, new Vector3(0f, 0f, 0f), 20f, seed);
                Trap(g, new Vector3(0.45f, 0.02f, 0.1f), -8f, seed + 1);
                Coil(g, new Vector3(-0.55f, 0f, 0.1f), 0.24f);
                break;
            case 7:
                Sack(g, Vector3.zero, 0.36f, seed, Puff);
                Sack(g, new Vector3(0.58f, 0f, 0.12f), 0.31f, seed + 1, standing == Standing.High ? Dye : Puff);
                break;
            case 8:
                foreach (float x in new[] { -0.58f, 0.58f })
                    for (int k = 0; k < 2; k++) CapGrowth.Boulder(g, new Vector3(x, 0.06f + 0.24f * k, 0.02f), new Vector3(0.27f - 0.03f * k, 0.2f, 0.25f), 40f * k + 30f * x, seed + k, k == 0 ? CapGrowth.WornTuff : Tuff);
                CapGrowth.Plate(g, new Vector3(0f, 0.5f, 0.02f), 0.98f, 0.31f, 0.13f, 2.4f, Quaternion.identity, seed);
                break;
            default:
                g.Tube(new[] { new Vector3(0f, -0.1f, 0f), new Vector3(0f, 0.42f, 0f) }, t => 0.42f + 0.06f * t, 14, (_, _) => Tuff);
                g.Sheet(14, 1, (i, j) => new Vector3(Mathf.Cos(Round * i / 14f), 0f, Mathf.Sin(Round * i / 14f)) * (0.42f * (1f - j)) + Vector3.up * 0.435f, (_, _) => Dye, true);
                g.Tube(new[] { new Vector3(-0.3f, 0.4f, 0f), new Vector3(0.5f, 1.05f, 0.1f) }, _ => 0.025f, 5, (_, _) => Shelf);
                break;
        }
        return r;
    }

    public static void Jar(KitRecipe r, Grown g, Vector3 at, float size, bool full)
    {
        g.Tube(new[] { at - Vector3.up * 0.03f, at + Vector3.up * size * 0.9f, at + Vector3.up * size * 1.7f, at + Vector3.up * size * 2f }, t => size * (0.62f + 0.38f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(t * 0.95f))), 10, (_, _) => full ? CapGrowth.WornTuff : Tuff);
        if (!full) return;
        CapGrowth.Puffball(g, at + Vector3.up * size * 2f, size * 0.62f, (int)(at.x * 9f), Moss);
        r.Glow(SolidShape.Dome, Moss, at + Vector3.up * size * 2.4f, Vector3.one * 0.5f, Quaternion.identity);
    }

    static void Undergrowth(CapLandingPlan p, Action<KitRecipe, Vector2, float> put, Func<Vector2, float, bool> clear, Func<Vector2, float> height)
    {
        for (int i = 0; i < 62; i++)
            for (int j = 0; j < 66; j++)
            {
                int n = i * 71 + j;
                var at = new Vector2(150f + 4.6f * (i + 0.9f * U(n, 1, 8431)), 120f + 4.6f * (j + 0.9f * U(n, 2, 8431)));
                float wood = 0.5f + 0.9f * KitNoise.Noise(at.x / 19f, at.y / 19f, 8432), town = Mathf.Clamp01(p.Off(at) / 14f), h = height(at);
                if (h < 1.7f || U(n, 3, 8431) > 0.1f + 0.62f * wood * (0.72f + 0.28f * town) || !clear(at, 0.55f) || p.OffWalls(at) < 2.4f || Vector2.Distance(at, CapLandingGround.Pool) < 16f || p.caps.Any(c => Vector2.Distance(c.at, at) < c.round * 1.9f + 0.6f) || p.stalls.Any(s => Vector2.Distance(s.at, at) < 2f)) continue;
                float roll = U(n, 4, 8431), off = Mathf.Min(p.Off(at), p.OffWalls(at));
                var r = Recipe("undergrowth", n);
                var g = new Grown(r);
                float Ground(float x, float z) => height(at + new Vector2(x, z)) - h;
                bool Fits(Vector3 q) => clear(at + new Vector2(q.x, q.z), 0.2f) && p.OffWalls(at + new Vector2(q.x, q.z)) > 0.75f;
                if (roll < 0.13f && off > 1.6f)
                {
                    float big = Mathf.Lerp(0.5f, Mathf.Min(1.9f, off * 0.5f), U(n, 5, 8431));
                    CapGrowth.Puffball(g, Vector3.up * big * 0.3f, big, n);
                    CapGrowth.Crowd(g, new Vector3(big, 0f, 0.3f), 0.8f, 0.5f, 5, n, Ground, 0f, Fits);
                }
                else if (roll < 0.36f && off > 1.5f)
                {
                    float tall = Mathf.Lerp(1.6f, Mathf.Min(7.5f, 1.4f + off * 0.8f), Mathf.Pow(U(n, 6, 8431), 1.4f));
                    CapGrowth.Little(g, new Vector3(0f, -0.06f, 0f), tall, Mathf.Min(off + 0.6f, tall * (0.34f + 0.2f * U(n, 7, 8431))), n);
                    CapGrowth.Crowd(g, new Vector3(0.3f, 0f, 0.2f), 1.1f, tall * 0.45f, 7, n + 5, Ground, 0.05f, Fits);
                    if (roll < 0.2f) r.Glow(SolidShape.Dome, Moss, new Vector3(0.4f, 0.4f, 0.4f), Vector3.one * 0.8f, Quaternion.identity);
                }
                else CapGrowth.Crowd(g, Vector3.zero, 1.2f, 0.25f + 0.65f * U(n, 8, 8431), 6 + (int)(9f * U(n, 9, 8431)), n, Ground, 0.06f, Fits);
                put(r, at, 0f);
            }
    }
}
