using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What makes the hulk landing work as a town (docs/design/studies/city-from-ground/quarters/hulks/town/), as building kit recipes set between its hulls: the scuttlebutts (a tun of rain under a funnel of sail, a dipper on a string and a bench: where water and talk are had), the children's three greens (the grass ship, a hulk filled with earth and grown green with one crooked tree; the captains' green with its tub of toy boats; the net green, cargo nets slung over the water), the washing raft, the breakers' float with its timber sorted, the watch of lashed spars with her bell and fire basket over the landing, the lifting plank on the way to the island, the gardens in old boats, and the inn's tables on the quay.
public static class HulkLandingTown
{
    const string Plank = RigShapes.Plank, OldPlank = RigShapes.OldPlank, Fresh = RigShapes.Fresh, Tar = RigShapes.Tar, OldTar = RigShapes.OldTar, Brown = RigShapes.Brown, Weed = RigShapes.Weed, Rope = RigShapes.Rope, Iron = RigShapes.Iron, Red = RigShapes.Red, Bleached = RigShapes.Bleached, Turf = CityLooks.Grass, Earth = CityLooks.EarthFloor;
    static readonly string[] leaves = { CityLooks.Leafage, CityLooks.Grass, CityLooks.Leafage };

    public static readonly (string name, Vector2 at, float turn, bool float_)[] Butts =
    {
        ("the Scuttlebutt", new Vector2(290.1f, 255.1f), 180f, true), ("the quay butt", new Vector2(311.6f, 215.5f), 180f, true), ("the captains' butt", new Vector2(249.3f, 319f), 90f, true),
        ("the Ring butt", new Vector2(304.9f, 357.9f), 180f, true), ("the low butt", new Vector2(330.4f, 268f), 250f, true), ("the washing butt", new Vector2(331.3f, 317.9f), 180f, true),
    };

    static float U(int k, int n, int salt) => RigShapes.U(k, n, salt);

    static KitRecipe Recipe(string what, int seed) => new(HulkLandingKit.Id, what, BuildingRole.Street, true, 1f, 1f, seed);

    static Vector3 V(float x, float y, float z) => new(x, y, z);

    public static void Pieces(HulkLandingPlan p, HulkSwell swell, Action<KitRecipe, Vector3, float> put)
    {
        void On(KitRecipe r, float x, float up, float z, float turn = 0f) => put(r, V(x, up + swell.At(z), z), turn);
        int n = 0;
        foreach (var (name, at, turn, float_) in Butts)
        {
            float up = name is "the low butt" or "the washing butt" ? HulkLanding.LowUp : HulkLanding.StreetUp;
            On(Butt(n++, float_, up), at.x, up, at.y, turn);
        }
        On(GrassShip(), 318.9f, 0f, 231.2f);
        const float street = HulkLanding.StreetUp;
        On(RegattaTub(), 262.6f, street + 0.05f, 340.6f);
        On(SeeSaw(), 270.4f, street + 0.05f, 341.6f, 25f);
        On(Wheel(), 256.8f, street + 0.05f, 342.4f, 20f);
        foreach (var (x, z, turn) in new[] { (259.6f, 336f, 0f), (266.4f, 336f, 0f), (253.6f, 339.2f, 90f) }) On(Bench(n++), x, street + 0.05f, z, turn);
        On(TurnedBoat(), 271f, street + 0.05f, 338.4f, 70f);
        foreach (var (x, z) in new[] { (263f, 335.8f), (269.8f, 335.6f), (275.4f, 338f), (254.2f, 341.6f), (258.4f, 343f), (266.6f, 343f), (272.6f, 343f) }) On(Tubs(n++), x, street + 0.05f, z);
        On(NetGreen(), 338f, HulkLanding.LowUp + 0.02f, 264.8f);
        On(Washing(), 332.4f, HulkLanding.LowUp - 0.08f, 313f);
        On(Timber(), 346.4f, HulkLanding.LowUp + 0.3f, 212f);
        On(Watch(), 251f, HulkLanding.QuayUp - 0.05f, 204.4f);
        On(LiftingPlank(), 314.4f, HulkLanding.LowUp + 0.4f, 364.4f, 25.8f);
        for (int k = 0; k < 5; k++) On(Garden(n++), 249.4f + 0.3f * (k % 2), 0f, 290.6f + 5.4f * k, 4f * (k % 2 * 2 - 1));
        foreach (var (x, z, turn) in new[] { (270.4f, 208.1f, 0f), (273.6f, 208.1f, 0f), (281.4f, 208.1f, 0f) }) On(InnTable(n++), x, HulkLanding.QuayUp, z, turn);
        On(FireBasket(n++), 283.8f, HulkLanding.QuayUp, 208f);
        foreach (var (x, z, turn) in new[] { (283.4f, 253.1f, 0f), (286.6f, 253.1f, 0f), (294.4f, 253.1f, 0f) }) On(Bench(n++), x, street + 0.02f, z, turn + 180f);
        On(CookStall(n++), 281.4f, street + 0.02f, 252.6f, 90f);
        On(InnTable(n++), 297.4f, street + 0.02f, 252.9f, 0f);
        foreach (var (x, z, turn) in new[] { (313.6f, 252.7f, 0f), (320.8f, 252.7f, 0f) }) On(Moored(n++), x, 0f, z, turn + 90f);
        foreach (var (z, sideways) in new[] { (219.4f, 0f), (229.4f, 0f), (276.4f, 0f), (290.6f, 0f), (301.4f, 0f), (324.8f, 0f), (338f, 0f) }) On(LeanTo(n++), 324.1f + sideways, HulkLanding.LowUp - 0.02f, z, 270f);
        foreach (var (z, tall) in new[] { (217.6f, 3.5f), (225.2f, 3.2f), (234.6f, 3.6f), (243f, 3.3f), (285.4f, 3.4f), (293.6f, 3.2f), (302.4f, 3.6f), (327.6f, 3.4f) }) On(OverTheLane(n++, tall), 323.6f, HulkLanding.LowUp, z);
    }

    static void Float(Grown g, float x0, float x1, float z0, float z1, float up, int seed)
    {
        var was = g.shown;
        g.shown = GrownShown.Whole;
        int n = Mathf.Max(2, Mathf.RoundToInt((x1 - x0) / 0.3f));
        for (int k = 0; k < n; k++) RigShapes.Slab(g, U(seed, k, 9901) is var u && u < 0.4f ? OldPlank : u < 0.46f ? Fresh : Plank, V(Mathf.Lerp(x0, x1, (k + 0.5f) / n), -0.035f, (z0 + z1) * 0.5f), V((x1 - x0) / n - 0.015f, 0.06f, z1 - z0 + 0.12f * U(seed, k, 9902)), Quaternion.identity);
        foreach (float z in new[] { z0 + 0.25f, z1 - 0.25f }) RigShapes.Cask(g, V((x0 + x1) * 0.5f, -up - 0.3f, z), x1 - x0 - 0.2f, 0.42f, true, 0f, OldTar);
        g.shown = GrownShown.Plain;
        RigShapes.Slab(g, Plank, V((x0 + x1) * 0.5f, -0.12f, (z0 + z1) * 0.5f), V(x1 - x0, 0.22f, z1 - z0), Quaternion.identity);
        g.shown = was;
    }

    static KitRecipe Butt(int n, bool afloat, float up)
    {
        var r = Recipe("a scuttlebutt", 100 + n);
        var g = new Grown(r) { shown = GrownShown.Whole };
        if (afloat) Float(g, -1.7f, 1.7f, -1.5f, 1.5f, up, n);
        foreach (float x in new[] { -0.55f, 0.55f }) RigShapes.Beam(g, OldTar, V(x, 0.18f, 0.0f), V(x, 0.18f, 1.2f), 0.2f, 0.36f);
        RigShapes.Cask(g, V(0f, 0.36f, 0.6f), 1.45f, 0.72f, false, 0f, n % 2 == 0 ? Brown : Plank, Weed);
        RigShapes.Spar(g, V(0f, 0.72f, -0.1f), V(0f, 0.68f, -0.34f), 0.09f, 0.07f, Iron, 6);
        RigShapes.Cask(g, V(0f, 0f, -0.34f), 0.34f, 0.24f, false, 0f, OldPlank, Weed);
        RigShapes.Line(g, V(0.5f, 1.7f, 0.12f), V(0.62f, 1.05f, -0.06f), 0f, 0.02f, 1);
        g.Tube(new[] { V(0.62f, 0.92f, -0.06f), V(0.62f, 1.05f, -0.06f) }, _ => 0.07f, 7, (_, _) => Iron);
        var posts = new[] { V(-1.45f, 0f, -0.7f), V(1.45f, 0f, -0.7f), V(1.45f, 0f, 1.35f), V(-1.45f, 0f, 1.35f) };
        for (int k = 0; k < 4; k++) RigShapes.Spar(g, posts[k] - Vector3.up * 0.3f, posts[k] + Vector3.up * (3.3f + 0.12f * (k % 2)), 0.13f, 0.1f, n == 0 ? Red : OldPlank, 6);
        const int across = 10, along = 10;
        Vector3 Sail(int i, int j)
        {
            float a = i / (float)across, b = j / (float)along, d = Mathf.Min(1f, new Vector2(a - 0.5f, b - 0.62f).magnitude * 1.7f);
            return V(Mathf.Lerp(-1.6f, 1.6f, a), 1.95f + 1.4f * Mathf.Pow(d, 0.75f), Mathf.Lerp(-0.85f, 1.5f, b));
        }
        RigShapes.Spread(g, across, along, Sail, (i, j) => (i * 3 + j * 5 + n) % 17 < 3 ? RigShapes.TanSail : (i + j * 2 + n) % 13 < 2 ? RigShapes.OldSail : RigShapes.Sail, Vector3.up);
        RigShapes.Spread(g, across, along, (i, j) => Sail(i, j) - Vector3.up * 0.015f, (_, _) => RigShapes.OldSail, -Vector3.up);
        RigShapes.Beam(g, Plank, V(-1.35f, 0.42f, -1.05f), V(-0.5f, 0.42f, -1.05f), 0.32f, 0.06f);
        foreach (float x in new[] { -1.2f, -0.65f }) RigShapes.Cask(g, V(x, 0f, -1.05f), 0.39f, 0.16f, false, 0f, Brown);
        for (int k = 0; k < 2; k++) HulkLandingKit.Crock(g, V(0.75f + 0.36f * k, 0f, -0.9f - 0.12f * k), 0.38f + 0.06f * k, k == 0 ? CityLooks.Cob : CityLooks.Smoked);
        g.shown = GrownShown.Plain;
        RigShapes.Slab(g, Brown, V(0f, 1.1f, 0.6f), V(1.3f, 1.4f, 1.3f), Quaternion.identity);
        RigShapes.Spread(g, 2, 2, (i, j) => Sail(i * 5, j * 5), RigShapes.Sail, Vector3.up);
        g.shown = GrownShown.Always;
        RigShapes.Lantern(r, g, V(1.3f, 2.7f, -0.8f), 0.16f, 0.17f);
        return r;
    }

    static void Tuft(Grown g, Vector3 at, float size, int seed, string look)
    {
        for (int k = 0; k < 7; k++)
        {
            float a = RigShapes.Round * (k + U(seed, k, 9911)) / 7f, reach = size * (0.5f + 0.5f * U(seed, k, 9912));
            var out_ = V(Mathf.Cos(a), 0f, Mathf.Sin(a));
            g.Leaf(1, 2, (i, j) => at + out_ * (reach * 0.55f * j * j / 4f) + Vector3.Cross(out_, Vector3.up) * ((i - 0.5f) * size * (j == 0 ? 0.13f : j == 1 ? 0.17f : 0.03f)) + Vector3.up * (size * (j == 0 ? 0f : j == 1 ? 0.8f : 1.3f)), look);
        }
    }

    static void Clump(Grown g, Vector3 at, Vector3 size, int seed, string look, int around = 9) => g.Tube(new[] { at - Vector3.up * size.y, at - Vector3.up * size.y * 0.55f, at, at + Vector3.up * size.y * 0.6f, at + Vector3.up * size.y }, t => size.x * (0.12f + 0.88f * Mathf.Sin(Mathf.PI * Mathf.Clamp(t, 0.03f, 0.97f))), around, (_, _) => look, (a, t) => 1f + 0.22f * Mathf.Sin(3f * a + seed) + 0.12f * Mathf.Sin(7f * a + 9f * t + seed));

    static void Tree(Grown g, Vector3 foot, float high, int seed)
    {
        Vector3 crook = foot + V(0.5f, high * 0.4f, -0.25f), head = foot + V(-0.15f, high * 0.72f, 0.2f);
        g.Tube(new[] { foot - Vector3.up * 0.2f, foot + V(0.18f, high * 0.16f, -0.05f), crook, foot + V(0.35f, high * 0.55f, 0f), head }, t => 0.17f - 0.1f * t, 8, (_, _) => OldPlank);
        g.shown = GrownShown.Whole;
        for (int k = 0; k < 5; k++)
        {
            float a = 1.26f * k + seed;
            var tip = head + V(Mathf.Cos(a) * high * 0.24f, high * (0.02f + 0.05f * (k % 3)), Mathf.Sin(a) * high * 0.24f);
            g.Tube(new[] { Vector3.Lerp(crook, head, 0.3f + 0.12f * k), tip }, t => 0.06f - 0.03f * t, 5, (_, _) => OldPlank, null, false);
            for (int j = 0; j < 3; j++) Clump(g, tip + V(0.4f * Mathf.Sin(j * 2f + k), 0.22f * j, 0.4f * Mathf.Cos(j * 2.4f + k)), V(high * 0.13f, high * 0.07f, 0f), seed + 7 * k + j, leaves[(k + j) % 3]);
        }
        g.shown = GrownShown.Plain;
        Clump(g, head + Vector3.up * high * 0.08f, V(high * 0.33f, high * 0.17f, 0f), seed, Turf, 6);
        g.shown = GrownShown.Always;
    }

    static KitRecipe GrassShip()
    {
        var r = Recipe("the grass ship", 201);
        var g = new Grown(r);
        const float length = 23f, up = HulkLanding.StreetUp + 0.22f;
        var h = new HullForm { length = length, beam = 7.4f, side = 2.1f, draw = 0.6f, bowRise = 1.3f, sternRise = 0.15f, stem = V(0f, 0f, -length * 0.5f), fore = Vector3.back, abeam = Vector3.right, number = 201, rake = 1.2f, tuck = 0.3f, sternWide = 0.86f };
        var holes = new[] { new HullHole(1f, 9.3f, 1.1f, up - 0.05f, 9f) };
        g.shown = GrownShown.Whole;
        HulkShapes.Strakes(g, h, 0f, length, _ => -0.6f, h.Rail, 7, (j, k) => j < 2 ? Weed : U(j, k, 9921) < 0.2f ? OldPlank : U(j, k, 9922) < 0.12f ? Fresh : Brown, holes);
        HulkShapes.Strakes(g, h, 0f, length, _ => up - 0.3f, h.Rail, 2, (_, _) => OldPlank, holes, 1.6f, false, 0.1f);
        HulkShapes.Transom(g, h, -0.4f, up, 5, j => j < 2 ? Weed : j % 2 == 0 ? OldPlank : Brown);
        g.shown = GrownShown.Plain;
        HulkShapes.Strakes(g, h, 0f, length, _ => -0.5f, h.Rail, 1, (_, _) => Brown, null, 5f, false);
        g.shown = GrownShown.Always;
        HulkShapes.Ribbon(g, h, 0f, length, h.Rail, 0.09f, 0.07f, Plank, holes, 1.8f, 0.16f);
        HulkShapes.Stem(g, h, OldTar, 0.5f);
        float Ground(float s, float x) => up + 0.24f * Mathf.Sin(s * 0.42f + 0.6f) * Mathf.Exp(-x * x * 0.12f) * Mathf.Clamp01((length - s) * 0.5f) + 0.05f * Mathf.Sin(3f * x + 2f * s);
        Vector3 On(float s, float t)
        {
            float w = h.Wide(s, up) - 0.12f, x = Mathf.Lerp(-w, w, t);
            return h.On(s, Ground(s, x), x);
        }
        g.shown = GrownShown.Whole;
        g.Sheet(10, 30, (i, j) => On(Mathf.Lerp(0.5f, length - 0.05f, j / 30f), i / 10f), (i, j) => i is 4 or 5 && j > 4 && U(i, j, 9923) < 0.72f ? Earth : U(i, j, 9924) < 0.25f ? CityLooks.Turf : Turf);
        for (int k = 0; k < 190; k++)
        {
            float s = Mathf.Lerp(1.2f, length - 0.4f, U(k, 1, 9925)), t = U(k, 2, 9925);
            if (Mathf.Abs(t - 0.5f) < 0.13f && s > 4f) t = t < 0.5f ? t * 0.7f : 1f - (1f - t) * 0.7f;
            Tuft(g, On(s, 0.04f + 0.92f * t), 0.14f + 0.2f * U(k, 3, 9925), k, U(k, 4, 9925) < 0.12f ? CityLooks.Stockfish : leaves[k % 3]);
        }
        g.shown = GrownShown.Plain;
        g.Sheet(2, 4, (i, j) => On(Mathf.Lerp(0.5f, length, j / 4f), i / 2f), (_, _) => Turf);
        g.shown = GrownShown.Always;
        Tree(g, On(6.4f, 0.24f), 5.4f, 5);
        g.shown = GrownShown.Whole;
        Vector3 a = On(14.4f, 0.16f), b = On(18.2f, 0.16f);
        foreach (var e in new[] { a, b })
            foreach (float d in new[] { -0.75f, 0.75f }) RigShapes.Spar(g, e + V(d, -0.2f, 0f), e + V(-d * 0.12f, 3.1f, 0f), 0.14f, 0.1f, OldPlank, 6);
        RigShapes.Spar(g, a + V(0f, 2.95f, -0.4f), b + V(0f, 2.95f, 0.4f), 0.15f, 0.13f, OldTar, 7);
        foreach (var (t, sway) in new[] { (0.28f, 0.35f), (0.72f, -0.15f) })
        {
            Vector3 seat = Vector3.Lerp(a, b, t) + V(sway, 0.52f, 0f), hook = Vector3.Lerp(a, b, t) + Vector3.up * 2.9f;
            foreach (float z in new[] { -0.25f, 0.25f }) RigShapes.Line(g, hook + V(0f, 0f, z), seat + V(0f, 0f, z), 0f, 0.035f, 1);
            RigShapes.Slab(g, Fresh, seat, V(0.24f, 0.05f, 0.62f), Quaternion.Euler(0f, 0f, -14f * sway));
        }
        var boat = new HullForm { length = 3.6f, beam = 1.3f, side = 0.55f, draw = 0.2f, bowRise = 0.4f, sternRise = 0.2f, flare = 0.3f, tumble = 0f, tuck = 0.45f, sternWide = 0.7f, rake = 0.4f, bluff = 0.45f, stem = On(9.2f, 0.22f) + V(0f, 0.86f, 0f), fore = V(0.3f, 0f, -0.95f).normalized, up = Vector3.down, abeam = V(0.95f, 0f, 0.3f).normalized, number = 4 };
        HulkShapes.Strakes(g, boat, 0f, 3.6f, _ => -0.2f, boat.Rail, 5, (j, k) => j % 2 == 0 ? Red : Bleached, null, 0.5f);
        HulkShapes.Transom(g, boat, -0.15f, boat.Rail(3.6f), 2, _ => Red);
        var mast = On(3.6f, 0.5f);
        RigShapes.Spar(g, mast - Vector3.up * 0.2f, mast + Vector3.up * 3.6f, 0.3f, 0.22f, OldTar, 8);
        RigShapes.Net(g, mast + V(-0.2f, 3.3f, 0.1f), mast + V(0.2f, 3.3f, 0.1f), mast + V(1.25f, 0.05f, 1.7f), mast + V(-1.25f, 0.05f, 1.7f), 0f, 0.3f, Rope);
        RigShapes.Top(g, mast + Vector3.up * 3.35f, 0.62f, 0.3f);
        for (int k = 0; k < 6; k++) RigShapes.Cask(g, On(11.6f + 0.62f * k, 0.8f + 0.07f * Mathf.Sin(2f * k)) - Vector3.up * 0.1f, 0.28f + 0.13f * (k % 3), 0.2f, false, 0f, k % 2 == 0 ? Plank : Brown);
        foreach (float s in new[] { 19.8f, 21.4f })
        {
            var at = On(s, 0.8f);
            RigShapes.Beam(g, Plank, at + V(0f, 0.45f, -0.6f), at + V(0f, 0.45f, 0.6f), 0.36f, 0.07f);
            foreach (float z in new[] { -0.42f, 0.42f }) RigShapes.Cask(g, at + V(0f, -0.02f, z), 0.44f, 0.18f, false, 0f, OldPlank);
        }
        g.shown = GrownShown.Always;
        foreach (float s in new[] { 5.2f, 12.6f, 22f })
        {
            var at = On(s, s < 10f ? 0.9f : 0.93f);
            RigShapes.Spar(g, at - Vector3.up * 0.2f, at + Vector3.up * 2.7f, 0.13f, 0.1f, OldPlank, 6);
            RigShapes.Lantern(r, g, at + V(-0.2f, 2.75f, 0f), 0.1f, 0.18f);
        }
        return r;
    }

    static KitRecipe RegattaTub()
    {
        var r = Recipe("the regatta tub", 202);
        var g = new Grown(r) { shown = GrownShown.Whole };
        var h = new HullForm { length = 7f, beam = 2.3f, side = 0.62f, draw = 0.12f, bowRise = 0.35f, sternRise = 0.15f, flare = 0.2f, tumble = 0f, tuck = 0.4f, sternWide = 0.75f, rake = 0.4f, bluff = 0.42f, stem = V(3.5f, 0.1f, 0f), fore = Vector3.right, abeam = Vector3.forward, number = 9 };
        HulkShapes.Strakes(g, h, 0f, 7f, _ => -0.12f, h.Rail, 5, (j, k) => j == 4 ? Red : U(j, k, 9931) < 0.3f ? OldPlank : Bleached, null, 0.6f);
        HulkShapes.Strakes(g, h, 0f, 7f, _ => 0.2f, h.Rail, 1, (_, _) => OldPlank, null, 0.8f, false, 0.06f);
        HulkShapes.Transom(g, h, -0.12f, h.Rail(7f), 3, _ => Bleached);
        HulkShapes.Ribbon(g, h, 0f, 7f, s => h.Rail(s) - 0.03f, 0.06f, 0.05f, Plank, null, 0.7f, 0.07f);
        HulkShapes.Deck(g, h, 0.15f, 7f, _ => 0.52f, 0.4f, (_, _) => CityLooks.Slate, 0.05f, 0.6f);
        for (int k = 0; k < 5; k++)
        {
            float a = 0.4f + 1.1f * k;
            var q = Quaternion.Euler(0f, 70f * k + 20f, 0f);
            var toy = new HullForm { length = 0.62f, beam = 0.2f, side = 0.11f, draw = 0.03f, bowRise = 0.06f, sternRise = 0.04f, rake = 0.07f, bluff = 0.4f, stem = V(-2.6f + a, 0.63f, 0.35f * Mathf.Sin(2.2f * k)), fore = q * Vector3.right, abeam = q * Vector3.back, number = k };
            HulkShapes.Strakes(g, toy, 0f, 0.62f, _ => -0.02f, toy.Rail, 1, (_, _) => k % 2 == 0 ? Red : Fresh, null, 0.1f, false);
            RigShapes.Spar(g, toy.On(0.27f, 0.05f, 0f), toy.On(0.27f, 0.62f, 0f), 0.02f, 0.012f, OldPlank, 4);
            RigShapes.Spread(g, 2, 3, (i, j) => toy.On(0.24f + 0.05f * j, 0.58f - 0.15f * j, 0.16f * (i - 1f)), k % 3 == 0 ? CityLooks.Woad : CityLooks.Linen, Vector3.up);
        }
        foreach (float x in new[] { -1.9f, 0.6f }) RigShapes.Slab(g, Fresh, V(x, 0.12f, -1.55f), V(1f, 0.2f, 0.4f), Quaternion.identity);
        g.shown = GrownShown.Plain;
        RigShapes.Slab(g, Bleached, V(0f, 0.35f, 0f), V(6f, 0.6f, 2f), Quaternion.identity);
        return r;
    }

    static KitRecipe TurnedBoat()
    {
        var r = Recipe("a play thing", 210);
        var g = new Grown(r) { shown = GrownShown.Whole };
        var h = new HullForm { length = 4f, beam = 1.5f, side = 0.6f, draw = 0.2f, bowRise = 0.35f, sternRise = 0.15f, flare = 0.3f, tumble = 0f, tuck = 0.45f, sternWide = 0.7f, rake = 0.4f, bluff = 0.45f, stem = V(2f, 0.92f, 0f), fore = Vector3.right, up = Vector3.down, abeam = Vector3.forward, number = 12 };
        HulkShapes.Strakes(g, h, 0f, 4f, _ => -0.2f, h.Rail, 5, (j, _) => j % 2 == 0 ? CityLooks.Woad : Bleached, null, 0.5f);
        HulkShapes.Transom(g, h, -0.15f, h.Rail(4f), 3, _ => CityLooks.Woad);
        RigShapes.Spar(g, V(-1.9f, 1.14f, 0f), V(1.7f, 1.14f, 0f), 0.12f, 0.1f, OldTar, 6);
        return r;
    }

    static KitRecipe SeeSaw()
    {
        var r = Recipe("a play thing", 203);
        var g = new Grown(r) { shown = GrownShown.Whole };
        RigShapes.Cask(g, V(0f, 0f, 0f), 0.9f, 0.32f, true, 90f, Brown);
        RigShapes.Beam(g, Fresh, V(-1.8f, 0.42f, 0f), V(1.8f, 1.02f, 0f), 0.3f, 0.07f);
        foreach (float x in new[] { -1.45f, 1.45f }) RigShapes.Spar(g, V(x, 0.72f + x * 0.167f, -0.24f), V(x, 0.98f + x * 0.167f, 0.24f), 0.05f, 0.05f, OldPlank, 5);
        return r;
    }

    static KitRecipe Wheel()
    {
        var r = Recipe("a play thing", 204);
        var g = new Grown(r) { shown = GrownShown.Whole };
        HelmWheel(g, V(0f, 0.95f, 0f), Vector3.forward, 0.55f);
        foreach (float z in new[] { 0.16f, 0.5f }) RigShapes.Spar(g, V(0f, 0f, z), V(0f, 1.02f, z), 0.16f, 0.13f, OldPlank, 7);
        RigShapes.Slab(g, OldPlank, V(0f, 0.03f, 0f), V(1.4f, 0.07f, 1.3f), Quaternion.identity);
        return r;
    }

    public static void HelmWheel(Grown g, Vector3 at, Vector3 axis, float round)
    {
        var u = Vector3.Cross(axis, Vector3.up).normalized;
        var v = Vector3.Cross(axis, u).normalized;
        g.Tube(Enumerable.Range(0, 21).Select(i => at + (u * Mathf.Cos(RigShapes.Round * i / 20f) + v * Mathf.Sin(RigShapes.Round * i / 20f)) * round).ToArray(), _ => 0.045f, 6, (i, j) => j % 5 == 0 ? CityLooks.Gilding : Brown, null, false);
        for (int k = 0; k < 8; k++)
        {
            var out_ = u * Mathf.Cos(RigShapes.Round * k / 8f) + v * Mathf.Sin(RigShapes.Round * k / 8f);
            RigShapes.Spar(g, at, at + out_ * round * 1.32f, 0.045f, 0.04f, Fresh, 5);
        }
        RigShapes.Spar(g, at - axis * 0.1f, at + axis * 0.55f, 0.16f, 0.12f, Iron, 8);
    }

    static KitRecipe Bench(int n)
    {
        var r = Recipe("a bench", n);
        var g = new Grown(r) { shown = GrownShown.Whole };
        r.Rest(V(0f, 0.49f, -0.02f), 180f, RestPose.Seat, 2);
        RigShapes.Beam(g, Plank, V(-0.95f, 0.45f, 0f), V(0.95f, 0.45f, 0f), 0.4f, 0.07f);
        RigShapes.Beam(g, OldPlank, V(-0.95f, 0.8f, 0.24f), V(0.95f, 0.8f, 0.24f), 0.05f, 0.2f);
        foreach (float x in new[] { -0.72f, 0.72f })
        {
            RigShapes.Slab(g, OldTar, V(x, 0.21f, 0f), V(0.1f, 0.42f, 0.36f), Quaternion.identity);
            RigShapes.Beam(g, OldTar, V(x, 0.3f, 0.18f), V(x, 0.92f, 0.28f), 0.08f, 0.06f);
        }
        return r;
    }

    static void Planted(Grown g, Vector3 at, float round, int seed, int kind)
    {
        if (kind == 0) for (int k = 0; k < 6; k++) Tuft(g, at + V(0.4f * round * Mathf.Cos(k * 1.05f), 0f, 0.4f * round * Mathf.Sin(k * 1.05f)), round * 1.1f, seed + k, leaves[k % 3]);
        else if (kind == 1)
        {
            Clump(g, at + Vector3.up * round * 0.6f, V(round * 0.75f, round * 0.55f, 0f), seed, CityLooks.Mossed);
            for (int k = 0; k < 6; k++) Clump(g, at + V(0.55f * round * Mathf.Cos(k * 1.05f), round * (0.7f + 0.15f * (k % 3)), 0.55f * round * Mathf.Sin(k * 1.05f)), Vector3.one * round * 0.14f, k, k % 2 == 0 ? Red : CityLooks.Gilding, 5);
        }
        else
            for (int k = 0; k < 4; k++)
            {
                var foot = at + V(0.35f * round * Mathf.Cos(k * 1.6f), 0f, 0.35f * round * Mathf.Sin(k * 1.6f));
                RigShapes.Spar(g, foot, foot + Vector3.up * round * 3.4f, 0.03f, 0.025f, OldPlank, 4);
                for (int j = 0; j < 4; j++) Tuft(g, foot + Vector3.up * round * (0.5f + 0.7f * j), round * 0.4f, seed + 5 * k + j, leaves[(k + j) % 3]);
            }
    }

    static KitRecipe Tubs(int n)
    {
        var r = Recipe("tubs of green", n);
        var g = new Grown(r) { shown = GrownShown.Whole };
        for (int k = 0; k < 3; k++)
        {
            float x = 0.68f * (k - 1), z = 0.1f * (k % 2);
            RigShapes.Cask(g, V(x, 0f, z), 0.42f + 0.1f * (k % 2), 0.29f, false, 0f, k == 1 ? Brown : Plank, Earth);
            Planted(g, V(x, 0.44f + 0.1f * (k % 2), z), 0.28f, 11 * n + k, (n + k) % 3);
        }
        return r;
    }

    static KitRecipe Garden(int n)
    {
        var r = Recipe("a garden afloat", n);
        var g = new Grown(r);
        float length = 5f;
        var h = new HullForm { length = length, beam = 2.4f, side = 1.15f, draw = 0.35f, bowRise = 0.5f, sternRise = 0.25f, flare = 0.25f, tumble = 0f, tuck = 0.4f, sternWide = 0.75f, rake = 0.5f, bluff = 0.45f, stem = V(0f, 0f, -length * 0.5f), fore = Vector3.back, abeam = Vector3.right, number = n };
        g.shown = GrownShown.Plain;
        HulkShapes.Strakes(g, h, 0f, length, _ => -0.3f, h.Rail, 1, (_, _) => Brown, null, 1.7f, false);
        HulkShapes.Deck(g, h, 0.3f, length, _ => 1.05f, 1.2f, (_, _) => Turf, 0.05f, 2.4f);
        g.shown = GrownShown.Whole;
        HulkShapes.Strakes(g, h, 0f, length, _ => -0.3f, h.Rail, 5, (j, k) => j == 0 ? Weed : U(n + j, k, 9941) < 0.3f ? OldPlank : n % 2 == 0 ? Brown : OldTar, null, 0.6f);
        HulkShapes.Transom(g, h, -0.3f, h.Rail(length), 4, j => j == 0 ? Weed : OldPlank);
        HulkShapes.Ribbon(g, h, 0f, length, s => h.Rail(s) - 0.03f, 0.06f, 0.05f, Plank, null, 0.8f, 0.07f);
        HulkShapes.Deck(g, h, 0.2f, length, _ => 1f, 0.45f, (k, _) => k % 2 == 0 ? Earth : CityLooks.Smoked, 0.05f, 0.6f);
        for (int row = 0; row < 2; row++)
            for (int k = 0; k < 6; k++)
            {
                float s = 0.95f + 0.68f * k, x = (row - 0.5f) * 0.95f * Mathf.Min(1f, h.Wide(s, 1f));
                Planted(g, h.On(s, 1.02f, x), 0.2f + 0.05f * U(n, k + 9 * row, 9942), 13 * n + k + 7 * row, (n + row) % 3);
            }
        RigShapes.Line(g, h.On(0.4f, 1.3f, 0.3f), V(2.6f, 1.2f, -1.6f), 0.15f, 0.04f);
        return r;
    }

    static KitRecipe NetGreen()
    {
        var r = Recipe("the net green", 205);
        var g = new Grown(r) { shown = GrownShown.Whole };
        void Slung(float x0, float x1, float z0, float z1, int seed)
        {
            foreach (var (x, z) in new[] { (x0, z0), (x1, z0), (x0, z1), (x1, z1) })
            {
                RigShapes.Spar(g, V(x, -2.2f, z), V(x, 1.05f, z), 0.24f, 0.2f, OldTar, 7);
                RigShapes.Fender(g, V(x, 0.42f, z), Vector3.up, 0.12f, 0.04f, seed);
            }
            Vector3 At(float u, float v) => V(Mathf.Lerp(x0, x1, u), 0.42f - 0.34f * 16f * u * (1f - u) * v * (1f - v), Mathf.Lerp(z0, z1, v));
            for (int k = 0; k <= 12; k++)
            {
                float t = k / 12f;
                g.Tube(Enumerable.Range(0, 9).Select(i => At(t, i / 8f)).ToArray(), _ => k is 0 or 12 ? 0.035f : 0.016f, 4, (_, _) => k is 0 or 12 ? Rope : CityLooks.OldRope, null, false);
                g.Tube(Enumerable.Range(0, 9).Select(i => At(i / 8f, t)).ToArray(), _ => k is 0 or 12 ? 0.035f : 0.016f, 4, (_, _) => k is 0 or 12 ? Rope : CityLooks.OldRope, null, false);
            }
        }
        Slung(-1.6f, 2.6f, 1.25f, 4.2f, 1);
        Slung(1.4f, 5.2f, -4.2f, -1.25f, 2);
        for (int k = 0; k < 6; k++)
        {
            float z = -1.75f - 0.6f * (k % 2), x = -4.6f + 0.95f * k, top = 0.05f + 0.16f * (k % 3);
            RigShapes.Spar(g, V(x, -2f, z), V(x, top, z), 0.44f, 0.42f, k % 2 == 0 ? OldTar : Brown, 9);
            RigShapes.Slab(g, Fresh, V(x, top + 0.02f, z), V(0.36f, 0.05f, 0.36f), Quaternion.Euler(0f, 20f * k, 0f));
        }
        var boat = new HullForm { length = 3.4f, beam = 1.3f, side = 0.6f, draw = 0.2f, bowRise = 0.6f, sternRise = 0.1f, flare = 0.3f, tumble = 0f, tuck = 0.4f, sternWide = 0.7f, rake = 0.4f, bluff = 0.45f, stem = V(5.6f, 1.85f, 1.7f), fore = Quaternion.Euler(0f, 20f, 52f) * Vector3.right, up = Quaternion.Euler(0f, 20f, 52f) * Vector3.up, abeam = Quaternion.Euler(0f, 20f, 52f) * Vector3.back, number = 6 };
        HulkShapes.Strakes(g, boat, 0f, 2.6f, _ => -0.15f, boat.Rail, 4, (j, _) => j == 3 ? Red : OldPlank, null, 0.5f);
        HulkShapes.Strakes(g, boat, 0f, 2.6f, _ => -0.1f, boat.Rail, 2, (_, _) => Plank, null, 0.6f, false, 0.05f);
        g.shown = GrownShown.Plain;
        foreach (var (x, z) in new[] { (0.5f, 2.7f), (3.3f, -2.7f) }) RigShapes.Slab(g, CityLooks.OldRope, V(x, 0.2f, z), V(3.6f, 0.04f, 2.6f), Quaternion.identity);
        g.shown = GrownShown.Always;
        return r;
    }

    static KitRecipe Washing()
    {
        var r = Recipe("the washing raft", 206);
        var g = new Grown(r) { shown = GrownShown.Whole };
        for (int k = 0; k < 3; k++)
        {
            var at = V(-2.6f + 1.15f * k, 0f, -0.35f);
            RigShapes.Cask(g, at, 0.5f, 0.42f, false, 0f, k == 1 ? Brown : Plank, CityLooks.Slate);
            RigShapes.Slab(g, Fresh, at + V(0.12f, 0.6f, -0.2f), V(0.34f, 0.62f, 0.05f), Quaternion.Euler(-28f, 0f, 0f));
            for (int j = 0; j < 4; j++) RigShapes.Beam(g, OldPlank, at + V(-0.02f, 0.42f + 0.11f * j, -0.16f - 0.055f * j), at + V(0.26f, 0.42f + 0.11f * j, -0.16f - 0.055f * j), 0.03f, 0.03f);
        }
        RigShapes.Cloth(g, V(-1.9f, 0.55f, -0.55f), V(-1.3f, 0.5f, -0.5f), 0.42f, 4, CityLooks.Linen);
        string[] looks = { CityLooks.Linen, CityLooks.Woad, RigShapes.TanSail, CityLooks.Linen, CityLooks.Cloth, CityLooks.Madder, RigShapes.OldSail };
        foreach (float z in new[] { 3.4f, 2.4f })
        {
            Vector3 a = V(-3.4f, 2.3f, z), b = V(1.6f, 2.4f, z + 0.2f);
            foreach (var e in new[] { a, b }) RigShapes.Spar(g, e - Vector3.up * 2.6f, e + Vector3.up * 0.15f, 0.11f, 0.08f, OldPlank, 6);
            RigShapes.Line(g, a, b, 0.14f, 0.03f, 8);
            for (int k = 0; k < 5; k++)
            {
                float t = 0.05f + 0.19f * k;
                RigShapes.Cloth(g, Vector3.Lerp(a, b, t) - Vector3.up * (0.56f * t * (1f - t)), Vector3.Lerp(a, b, t + 0.15f) - Vector3.up * (0.56f * (t + 0.15f) * (0.85f - t)), 0.8f + 0.5f * U(k, (int)z, 9951), k, looks[(k + (int)z) % 7]);
            }
        }
        RigShapes.Beam(g, Plank, V(0.7f, 0.42f, 0.4f), V(0.7f, 0.42f, 1.8f), 0.36f, 0.07f);
        foreach (float z in new[] { 0.6f, 1.6f }) RigShapes.Cask(g, V(0.7f, 0f, z), 0.4f, 0.16f, false, 0f, OldPlank);
        return r;
    }

    static KitRecipe Timber()
    {
        var r = Recipe("the breakers' timber", 207);
        var g = new Grown(r) { shown = GrownShown.Whole };
        for (int pile = 0; pile < 3; pile++)
            for (int k = 0; k < 9; k++) RigShapes.Slab(g, pile == 0 ? (k % 3 == 0 ? OldTar : Tar) : pile == 1 ? (k % 2 == 0 ? OldPlank : Brown) : k % 4 == 1 ? Fresh : Plank, V(-1.75f + 0.28f * (k % 3), 0.07f + 0.13f * (k / 3), -8f + 5f * pile), V(0.26f, 0.11f, 3.4f + 0.5f * U(pile, k, 9961)), Quaternion.Euler(0f, 4f * (U(pile, k, 9962) - 0.5f), 0f));
        for (int k = 0; k < 6; k++) g.Tube(Enumerable.Range(0, 6).Select(i => V(-1.75f + 0.18f * k, 0.12f + 1.5f * Mathf.Pow(i / 5f, 2f), 6.2f + 1.7f * i / 5f)).ToArray(), _ => 0.09f, 5, (_, _) => k % 2 == 0 ? OldTar : Brown);
        foreach (float z in new[] { -2.2f, -0.6f })
            foreach (float s in new[] { -1f, 1f }) RigShapes.Beam(g, OldPlank, V(1.55f + 0.32f * s, 0f, z), V(1.55f - 0.12f * s, 0.85f, z), 0.09f, 0.09f);
        RigShapes.Beam(g, Fresh, V(1.55f, 0.88f, -3.1f), V(1.55f, 0.88f, 0.5f), 0.24f, 0.2f);
        RigShapes.Slab(g, Iron, V(1.55f, 1.12f, -1.5f), V(0.02f, 0.2f, 1.3f), Quaternion.Euler(24f, 0f, 0f));
        g.Tube(new[] { V(1.5f, 0f, 4f), V(1.5f, 0.35f, 4f), V(1.5f, 0.75f, 4f), V(1.5f, 0.95f, 4f) }, t => 0.42f - 0.14f * Mathf.Sin(Mathf.PI * t), 10, (_, _) => OldTar);
        for (int k = 0; k < 3; k++) RigShapes.Spar(g, V(1.5f, 0.82f, 4f) + Quaternion.Euler(0f, 60f * k, 0f) * V(-1.1f, 0f, 0f), V(1.5f, 0.82f, 4f) + Quaternion.Euler(0f, 60f * k, 0f) * V(1.1f, 0f, 0f), 0.07f, 0.06f, Fresh, 5);
        HulkLandingKit.Anchor(g, V(1.4f, 0f, 7.6f), Quaternion.Euler(0f, 70f, 0f), 1.8f);
        RigShapes.Coil(g, V(1.6f, 0f, -5.4f), 0.45f, 5);
        for (int k = 0; k < 3; k++) RigShapes.Cask(g, V(1.55f, 0f, -8.4f + 0.7f * k), 0.5f, 0.27f, false, 0f, OldPlank, Iron);
        return r;
    }

    static KitRecipe Watch()
    {
        var r = Recipe("the watch", 208);
        var g = new Grown(r);
        const float high = 8.2f, half = 1.35f;
        foreach (float x in new[] { -1f, 1f })
            foreach (float z in new[] { -1f, 1f }) RigShapes.Spar(g, V(x * 1.75f, -2f, z * 1.75f), V(x * half * 0.86f, high + 1.05f, z * half * 0.86f), 0.3f, 0.18f, OldTar, 7);
        g.shown = GrownShown.Whole;
        for (int side = 0; side < 4; side++)
        {
            if (side == 0) continue;
            var q = Quaternion.Euler(0f, 90f * side, 0f);
            foreach (var (a, b) in new[] { (0.9f, 3.6f), (3.6f, 6.2f) }) RigShapes.Beam(g, OldPlank, q * V(-1.62f + 0.05f * a, a, -1.62f + 0.05f * a), q * V(1.62f - 0.05f * b, b, -1.62f + 0.05f * b), 0.12f, 0.1f);
        }
        for (int k = 0; k < 9; k++) RigShapes.Slab(g, k % 3 == 0 ? OldPlank : Plank, V(-half + 0.3f * (k + 0.5f), high - 0.04f, 0.42f), V(0.285f, 0.07f, 2f * half - 0.84f), Quaternion.identity);
        for (int k = 0; k < 9; k++) if (k is < 3 or > 5) RigShapes.Slab(g, k % 3 == 0 ? OldPlank : Plank, V(-half + 0.3f * (k + 0.5f), high - 0.04f, -half + 0.4f), V(0.285f, 0.07f, 0.8f), Quaternion.identity);
        for (int k = 0; k < 28; k++) RigShapes.Slab(g, k % 4 == 1 ? OldPlank : Fresh, V(0f, 0.29f * (k + 1), Mathf.Lerp(-2.5f, -half + 0.3f, k / 27f)), V(0.62f, 0.05f, 0.2f), Quaternion.identity);
        g.shown = GrownShown.Always;
        g.Ladder(V(0f, 0f, -2.5f), V(0f, 0.29f * 28f, -half + 0.3f), 0.62f);
        foreach (float x in new[] { -0.33f, 0.33f }) RigShapes.Beam(g, OldTar, V(x, 0f, -2.55f), V(x, high + 0.9f, -half + 0.28f), 0.08f, 0.14f);
        foreach (float y in new[] { 0.55f, 1.02f })
        {
            foreach (float x in new[] { -half, half }) RigShapes.Beam(g, OldPlank, V(x, high + y, -half), V(x, high + y, half), 0.06f, 0.08f);
            RigShapes.Beam(g, OldPlank, V(-half, high + y, half), V(half, high + y, half), 0.06f, 0.08f);
        }
        RigShapes.Slab(g, Plank, V(0f, high - 0.12f, 0f), V(2f * half, 0.08f, 0.3f), Quaternion.identity);
        g.shown = GrownShown.Whole;
        RigShapes.Beam(g, OldTar, V(-1.1f, high + 2.3f, 1.1f), V(1.1f, high + 2.3f, 1.1f), 0.14f, 0.16f);
        foreach (float x in new[] { -1.05f, 1.05f }) RigShapes.Spar(g, V(x, high, 1.1f), V(x, high + 2.3f, 1.1f), 0.14f, 0.12f, OldTar, 6);
        g.Handled(HandWords.Bell, () =>
        {
            g.Tube(new[] { V(-0.35f, high + 1.5f, 1.1f), V(-0.35f, high + 1.62f, 1.1f), V(-0.35f, high + 1.95f, 1.1f), V(-0.35f, high + 2.12f, 1.1f) }, t => t < 0.2f ? 0.3f : 0.24f - 0.12f * t, 12, (_, _) => CityLooks.Gilding);
        });
        RigShapes.Line(g, V(-0.35f, high + 1.5f, 1.1f), V(-0.35f, high + 0.95f, 1.1f), 0f, 0.03f, 1);
        g.shown = GrownShown.Always;
        var pole = V(-1.5f, high + 0.2f, -1.5f);
        RigShapes.Spar(g, V(-1.2f, high - 0.6f, -1.2f), pole + V(-0.5f, 1.1f, -0.5f), 0.12f, 0.1f, Iron, 6);
        Basket(r, g, pole + V(-0.55f, 1.15f, -0.55f), 0.34f);
        RigShapes.Lantern(r, g, V(1.3f, high + 2.2f, 1.1f), 0.1f, 0.2f);
        RigShapes.Lantern(r, g, V(1.6f, 2.6f, -1.8f), 0.1f, 0.18f);
        return r;
    }

    static void Basket(KitRecipe r, Grown g, Vector3 at, float round)
    {
        var was = g.shown;
        g.shown = GrownShown.Whole;
        for (int k = 0; k < 8; k++)
        {
            float a = RigShapes.Round * k / 8f;
            g.Tube(new[] { at, at + V(Mathf.Cos(a) * round * 0.75f, round * 0.35f, Mathf.Sin(a) * round * 0.75f), at + V(Mathf.Cos(a) * round, round * 1.15f, Mathf.Sin(a) * round) }, _ => 0.018f, 4, (_, _) => Iron, null, false);
        }
        foreach (float y in new[] { 0.45f, 1.1f }) g.Tube(Enumerable.Range(0, 13).Select(i => at + V(Mathf.Cos(RigShapes.Round * i / 12f) * round * (y < 1f ? 0.82f : 1f), round * y, Mathf.Sin(RigShapes.Round * i / 12f) * round * (y < 1f ? 0.82f : 1f))).ToArray(), _ => 0.018f, 4, (_, _) => Iron, null, false);
        for (int k = 0; k < 6; k++) RigShapes.Spar(g, at + V(0.5f * round * Mathf.Cos(k), round * 0.3f, 0.5f * round * Mathf.Sin(k)), at + V(-0.5f * round * Mathf.Cos(k * 1.7f), round * 1.1f, -0.5f * round * Mathf.Sin(k * 1.7f)), 0.1f, 0.08f, k % 2 == 0 ? CityLooks.Ember : CityLooks.Soot, 5);
        g.shown = was;
        r.Glow(SolidShape.Dome, RigShapes.Lamp, at + Vector3.up * round * 1.1f, Vector3.one * round * 2.4f, Quaternion.identity);
        r.Glow(SolidShape.Cone, CityLooks.SmokeHole, at + Vector3.up * round * 1.6f, Vector3.one * 0.3f, Quaternion.identity);
    }

    static KitRecipe FireBasket(int n)
    {
        var r = Recipe("a fire basket", n);
        var g = new Grown(r) { shown = GrownShown.Whole };
        RigShapes.Slab(g, CityLooks.Smoked, V(0f, 0.06f, 0f), V(1f, 0.12f, 1f), Quaternion.identity);
        for (int k = 0; k < 3; k++) RigShapes.Spar(g, V(0.34f * Mathf.Cos(2.1f * k), 0.1f, 0.34f * Mathf.Sin(2.1f * k)), V(0.05f * Mathf.Cos(2.1f * k), 0.62f, 0.05f * Mathf.Sin(2.1f * k)), 0.05f, 0.05f, Iron, 5);
        Basket(r, g, V(0f, 0.55f, 0f), 0.3f);
        return r;
    }

    static KitRecipe LiftingPlank()
    {
        var r = Recipe("the lifting plank", 209);
        var g = new Grown(r);
        foreach (float x in new[] { -1.35f, 1.35f })
        {
            RigShapes.Spar(g, V(x, -3f, 0f), V(x, 3.7f, 0f), 0.34f, 0.26f, Red, 8);
            RigShapes.Beam(g, OldTar, V(x, 3.55f, -2.2f), V(x, 3.95f, 2.7f), 0.16f, 0.2f);
            RigShapes.Line(g, V(x, 3.92f, 2.6f), V(x * 0.62f, 0.1f, 3.1f), 0f, 0.05f, 1);
        }
        RigShapes.Beam(g, OldTar, V(-1.6f, 3.72f, 0f), V(1.6f, 3.72f, 0f), 0.24f, 0.26f);
        RigShapes.Beam(g, OldPlank, V(-1.4f, 3.5f, -2.1f), V(1.4f, 3.5f, -2.1f), 0.2f, 0.2f);
        RigShapes.Cask(g, V(0f, 3f, -2.1f), 1.5f, 0.34f, true, 0f, OldTar);
        g.shown = GrownShown.Whole;
        RigShapes.Line(g, V(1.4f, 3.4f, -2.1f), V(1.5f, 1f, -0.3f), 0f, 0.035f, 1);
        RigShapes.Spar(g, V(-1.55f, 1.1f, -0.1f), V(-1.55f, 2f, -0.1f), 0.05f, 0.05f, Fresh, 5);
        RigShapes.Slab(g, Iron, V(-1.55f, 1.95f, -0.24f), V(0.05f, 0.18f, 0.26f), Quaternion.identity);
        for (int k = 0; k < 4; k++) RigShapes.Fender(g, V(1.35f, 1.1f + 0.08f * k, 0f), Vector3.up, 0.18f, 0.04f, k);
        g.shown = GrownShown.Always;
        foreach (float x in new[] { -1.05f, 1.05f }) RigShapes.Lantern(r, g, V(x, 3.55f, -0.1f), 0.2f, 0.22f);
        return r;
    }

    static KitRecipe InnTable(int n)
    {
        var r = Recipe("an inn table", n);
        var g = new Grown(r) { shown = GrownShown.Whole };
        for (int k = 0; k < 2; k++) RigShapes.Slab(g, k == 0 ? Plank : OldPlank, V(0f, 0.76f, -0.15f + 0.3f * k), V(1.9f, 0.06f, 0.28f), Quaternion.identity);
        foreach (float x in new[] { -0.6f, 0.6f }) RigShapes.Cask(g, V(x, 0f, 0f), 0.73f, 0.24f, false, 0f, x < 0f ? Brown : OldPlank);
        r.Rest(V(0f, 0.46f, -0.62f), 0f, RestPose.Seat, 2);
        foreach (float x in new[] { -0.65f, 0.1f, 0.7f }) r.Rest(V(x, 0.42f, 0.55f), 180f, RestPose.Seat);
        RigShapes.Beam(g, Plank, V(-0.95f, 0.43f, -0.62f), V(0.95f, 0.43f, -0.62f), 0.28f, 0.06f);
        foreach (float x in new[] { -0.7f, 0.7f }) RigShapes.Slab(g, OldTar, V(x, 0.2f, -0.62f), V(0.08f, 0.4f, 0.24f), Quaternion.identity);
        foreach (float x in new[] { -0.65f, 0.1f, 0.7f }) RigShapes.Cask(g, V(x, 0f, 0.55f), 0.42f, 0.18f, false, 0f, Brown);
        HulkLandingKit.Crock(g, V(0.1f, 0.79f, 0f), 0.26f, CityLooks.Smoked);
        for (int k = 0; k < 4; k++) g.Handled(HandWords.Cup, () => g.Tube(new[] { V(-0.75f + 0.45f * k, 0.79f, 0.16f * (k % 2 * 2 - 1)), V(-0.75f + 0.45f * k, 0.91f, 0.16f * (k % 2 * 2 - 1)) }, _ => 0.045f, 7, (_, _) => k % 2 == 0 ? OldPlank : CityLooks.Cob));
        g.Tube(new[] { V(-0.35f, 0.79f, 0.02f), V(-0.35f, 0.82f, 0.02f) }, t => 0.11f + 0.05f * t, 10, (_, j) => j > 0 ? CityLooks.Stockfish : CityLooks.Cob);
        return r;
    }

    static KitRecipe CookStall(int n)
    {
        var r = Recipe("a cook stall", n);
        var g = new Grown(r);
        HulkLandingKit.Stall(r, g, Vector3.zero, 180f, 3, 41);
        g.shown = GrownShown.Whole;
        RigShapes.Slab(g, CityLooks.Smoked, V(1.7f, 0.25f, 0f), V(0.8f, 0.5f, 0.7f), Quaternion.identity);
        RigShapes.Slab(g, CityLooks.Ember, V(1.7f, 0.52f, 0f), V(0.6f, 0.04f, 0.5f), Quaternion.identity);
        g.Tube(new[] { V(1.7f, 0.56f, 0f), V(1.7f, 0.64f, 0f), V(1.7f, 0.9f, 0f), V(1.7f, 0.94f, 0f) }, t => 0.16f + 0.17f * Mathf.Sin(Mathf.PI * 0.6f * t), 12, (_, j) => j > 2 ? CityLooks.Stockfish : Iron);
        r.Glow(SolidShape.Cone, CityLooks.SmokeHole, V(1.7f, 1.1f, 0f), Vector3.one * 0.35f, Quaternion.identity);
        r.Glow(SolidShape.Dome, RigShapes.Lamp, V(1.7f, 0.7f, -0.4f), Vector3.one * 0.3f, Quaternion.identity);
        return r;
    }

    static KitRecipe Moored(int n)
    {
        var r = Recipe("a boat lived in", n);
        var g = new Grown(r);
        float length = 5.6f;
        var h = new HullForm { length = length, beam = 1.9f, side = 0.75f, draw = 0.25f, bowRise = 0.5f, sternRise = 0.25f, flare = 0.3f, tumble = 0f, tuck = 0.45f, sternWide = 0.7f, rake = 0.45f, bluff = 0.45f, stem = V(0f, 0f, length * 0.5f), fore = Vector3.forward, abeam = Vector3.right, number = n };
        g.shown = GrownShown.Plain;
        HulkShapes.Strakes(g, h, 0f, length, _ => -0.25f, h.Rail, 1, (_, _) => OldTar, null, 1.9f, false);
        g.shown = GrownShown.Whole;
        HulkShapes.Strakes(g, h, 0f, length, _ => -0.25f, h.Rail, 5, (j, k) => U(n + j, k, 9971) < 0.2f ? OldPlank : OldTar, null, 0.6f);
        HulkShapes.Transom(g, h, -0.2f, h.Rail(length), 3, _ => OldTar);
        HulkShapes.Deck(g, h, 0.25f, length, _ => 0.2f, 0.25f, (k, _) => k % 2 == 0 ? OldPlank : Plank, 0.05f, 0.7f);
        g.Leaf(8, 6, (i, j) => V(Mathf.Lerp(-0.95f, 0.95f, i / 8f), 0.72f + 1.05f * Mathf.Sin(Mathf.PI * i / 8f) - 0.05f * Mathf.Sin(Mathf.PI * j), Mathf.Lerp(-2f, 1f, j / 6f)), n % 2 == 0 ? RigShapes.TanSail : RigShapes.OldSail, RigShapes.OldSail);
        g.shown = GrownShown.Always;
        RigShapes.Lantern(r, g, V(0f, 1.6f, -2.1f), 0.08f, 0.13f);
        return r;
    }

    static KitRecipe OverTheLane(int n, float tall)
    {
        var r = Recipe("washing", 300 + n);
        var g = new Grown(r) { shown = GrownShown.Whole };
        Vector3 a = V(0f, tall, 0f), b = V(8.2f, tall - 0.3f, 1.4f);
        foreach (var e in new[] { a, b }) RigShapes.Spar(g, V(e.x, -1.6f, e.z), e + Vector3.up * 0.2f, 0.13f, 0.09f, OldPlank, 6);
        if (n % 3 == 1)
        {
            RigShapes.Net(g, a, b, b + V(-0.3f, -0.2f, 2.6f), a + V(0.2f, -0.1f, 2.7f), 0.35f, 0.34f);
            return r;
        }
        RigShapes.Line(g, a, b, 0.3f, 0.03f, 8);
        string[] looks = { CityLooks.Linen, RigShapes.TanSail, CityLooks.Cloth, CityLooks.Woad, RigShapes.OldSail, CityLooks.Madder, CityLooks.Linen };
        for (int k = 0; k < 7; k++)
        {
            if (U(n, k, 9991) < 0.2f) continue;
            float t0 = 0.05f + 0.13f * k, t1 = t0 + 0.07f + 0.04f * U(n, k, 9992);
            Vector3 On(float t) => Vector3.Lerp(a, b, t) - Vector3.up * (1.2f * t * (1f - t) + 0.02f);
            RigShapes.Cloth(g, On(t0), On(t1), 0.55f + 0.5f * U(n, k, 9993), k + n, looks[(k + n) % 7]);
        }
        return r;
    }

    static KitRecipe LeanTo(int n)
    {
        var r = Recipe("a lean-to", n);
        var g = new Grown(r) { shown = GrownShown.Whole };
        Float(g, -1.7f, 1.7f, -0.85f, 0.95f, HulkLanding.LowUp, n);
        foreach (float x in new[] { -1.6f, 1.6f })
        {
            RigShapes.Spar(g, V(x, -0.2f, 0.85f), V(x, 2.7f, 0.85f), 0.11f, 0.09f, OldPlank, 6);
            RigShapes.Spar(g, V(x, -0.2f, -0.8f), V(x, 2.05f, -0.8f), 0.1f, 0.08f, OldPlank, 6);
        }
        for (int k = 0; k < 11; k++) if (U(n, k, 9981) > 0.16f) RigShapes.Slab(g, U(n, k, 9982) is var u && u < 0.2f ? Fresh : u < 0.55f ? OldPlank : u < 0.7f ? OldTar : Plank, V(-1.55f + 0.31f * k, 1f + 0.15f * U(n, k, 9983), 0.86f), V(0.29f, 2.1f + 0.4f * U(n, k, 9984), 0.05f), Quaternion.Euler(0f, 0f, 3f * (U(n, k, 9985) - 0.5f)));
        RigShapes.Awning(g, V(-1.8f, 2.75f, 0.95f), V(1.8f, 2.7f, 0.95f), V(1.8f, 2f, -1.05f), V(-1.8f, 2.05f, -1.05f), 0.16f, n, n % 2 == 0 ? RigShapes.TanSail : RigShapes.OldSail, 6);
        switch (n % 4)
        {
            case 0:
                for (int k = 0; k < 3; k++) HulkLandingWorks.Pot(g, V(-1f + 0.7f * k, 0f, 0.35f), 0.9f, 20f * k);
                for (int k = 0; k < 2; k++) HulkLandingWorks.Pot(g, V(-0.7f + 0.75f * k, 0.38f, 0.4f), 0.9f, 40f * k);
                RigShapes.Net(g, V(-1.5f, 1.95f, -0.8f), V(1.5f, 1.95f, -0.8f), V(1.4f, 1.1f, -0.75f), V(-1.4f, 1.2f, -0.75f), 0.2f, 0.18f);
                break;
            case 1:
                RigShapes.NetHeap(g, V(-0.7f, 0f, 0.2f), 0.8f, 0.6f, 0.55f, n, CityLooks.Net);
                RigShapes.Cask(g, V(0.7f, 0f, 0.35f), 0.85f, 0.32f, false, 0f, Brown, Weed);
                RigShapes.Cask(g, V(1.3f, 0f, 0.1f), 0.5f, 0.22f, false, 0f, OldPlank);
                break;
            case 2:
                HulkLandingKit.Pump(g, V(-1f, 0f, 0.1f), 90f);
                for (int k = 0; k < 7; k++) RigShapes.Spar(g, V(-0.1f, 0.1f + 0.16f * (k / 3), -0.1f + 0.18f * (k % 3)), V(1.4f, 0.1f + 0.16f * (k / 3), -0.1f + 0.18f * (k % 3)), 0.15f, 0.13f, k % 3 == 0 ? Bleached : OldPlank, 6);
                break;
            default:
                HulkLandingKit.FishRack(g, V(-1.3f, 0f, 0.1f), V(0.6f, 0f, 0.1f), 1.7f, n);
                RigShapes.Cask(g, V(1.2f, 0f, 0.3f), 0.6f, 0.26f, false, 0f, Plank, CityLooks.Stockfish);
                break;
        }
        g.shown = GrownShown.Plain;
        RigShapes.Slab(g, OldPlank, V(0f, 1.2f, 0.86f), V(3.4f, 2.4f, 0.08f), Quaternion.identity);
        RigShapes.Slab(g, RigShapes.OldSail, V(0f, 2.35f, -0.05f), V(3.6f, 0.06f, 2.1f), Quaternion.Euler(-19f, 0f, 0f));
        g.shown = GrownShown.Always;
        return r;
    }
}
