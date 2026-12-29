using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The ship a main street runs through (#1794): a great dead hull lying bows to the swell as her neighbours do, her stem and her stern sawn out and framed as two gates, so that one walks in at her stern, between her bare ribs with stalls against her sides, under her deck with its open hatches and lanterns, and out at her bow. The street's own rafts float between her sides; she is a shell round them and rides by herself.
public static class HulkThrough
{
    public const float Mostly = 0.22f, Breadth = 9.2f, Cut = 3.4f, Over = 1.4f, Ceiling = 4.05f, Side = 5f;
    const string Tar = RigShapes.Tar, OldTar = RigShapes.OldTar, Plank = RigShapes.Plank, OldPlank = RigShapes.OldPlank, Fresh = RigShapes.Fresh, Red = RigShapes.Red;

    static Vector3 V(float x, float y, float z) => new(x, y, z);

    public static (Vector3 at, Quaternion turn) Stand((Vector2 at, float angle, float length) ship, HulkSwell swell)
    {
        var aft = new Vector3(Mathf.Sin(ship.angle), 0f, Mathf.Cos(ship.angle));
        float half = ship.length * 0.5f, rise = 0f;
        for (int k = -2; k <= 2; k++) rise += swell.At(ship.at.y + 0.45f * k * half * aft.z) * 0.2f;
        float slope = (swell.At(ship.at.y + 0.6f * half * aft.z) - swell.At(ship.at.y - 0.6f * half * aft.z)) / (1.2f * half);
        return (new Vector3(ship.at.x, rise, ship.at.y), Quaternion.LookRotation((aft + Vector3.up * slope).normalized, Vector3.up));
    }

    public static float Apart((Vector2 at, float angle, float length) ship, HulkSwell swell, float from = -0.5f)
    {
        var (at, turn) = Stand(ship, swell);
        float most = 0f;
        for (float z = from; z <= 0.51f; z += 0.1f)
        {
            var on = at + turn * new Vector3(0f, 0f, z * ship.length);
            most = Mathf.Max(most, Mathf.Abs(on.y - swell.At(on.z)));
        }
        return most;
    }

    public static KitRecipe Make(float length, float street, int seed)
    {
        var r = HulkLandingWorks.Recipe("the ship the street runs through", seed);
        var g = new Grown(r);
        float whole = length + Cut;
        var h = new HullForm
        {
            length = whole, beam = Breadth, side = Side, draw = 0.8f, bowRise = 1.6f, sternRise = 1.3f, bluff = 0.24f, tuck = 0.16f, sternWide = 0.94f, tumble = 0.03f, number = seed,
            stem = V(0f, 0f, -length * 0.5f - Cut), fore = Vector3.back, up = Vector3.up, abeam = Vector3.right,
        };
        Shell(g, h, whole);
        Ribs(g, h, whole);
        Overhead(r, g, h, whole);
        foreach (float z in new[] { -length * 0.5f, length * 0.5f }) Gate(r, g, h, z + length * 0.5f + Cut, z, street);
        Trades(r, g, h, whole, street, seed);
        return r;
    }

    static void Shell(Grown g, HullForm h, float whole)
    {
        var ports = new List<HullHole>();
        for (float s = Cut + 2.6f; s < whole - 2f; s += 3.1f)
            foreach (float hand in new[] { -1f, 1f }) ports.Add(new HullHole(hand, s, 0.42f, 2.35f, 3.05f));
        string skin = HulkSkin.Of(Tar);
        g.shown = GrownShown.Whole;
        HulkSkin.Sides(g, h, Cut, whole, _ => -h.draw, h.Rail, skin, 0f, 14f, 0f, ports);
        HulkSkin.Sides(g, h, Cut, whole, _ => -h.draw, h.Rail, HulkSkin.Of(RigShapes.Brown), 0f, 14f, 0f, ports, inward: 0.12f);
        HulkSkin.Lip(g, h, ports, 0.13f, OldPlank);
        HulkShapes.Ribbon(g, h, Cut, whole, s => h.Rail(s) - 1.1f, 0.24f, 0.1f, OldTar);
        HulkShapes.Ribbon(g, h, Cut, whole, s => 1.05f, 0.2f, 0.1f, OldTar);
        g.shown = GrownShown.Plain;
        HulkSkin.Sides(g, h, Cut, whole, _ => -0.5f, h.Rail, skin, 0f, 14f, 0f, null, 2.4f, 2.4f);
        g.shown = GrownShown.Always;
        HulkShapes.Ribbon(g, h, Cut, whole, h.Rail, 0.12f, 0.1f, Plank, null, 1.6f, 0.17f);
    }

    static void Ribs(Grown g, HullForm h, float whole)
    {
        g.shown = GrownShown.Whole;
        for (float s = Cut + 1f; s < whole - 0.6f; s += 1.55f)
            foreach (float hand in new[] { -1f, 1f })
                g.Tube(Enumerable.Range(0, 6).Select(i => h.Skin(s, Mathf.Lerp(-0.2f, Ceiling, i / 5f), hand, -0.24f)).ToArray(), _ => 0.13f, 5, (_, _) => OldPlank);
        g.shown = GrownShown.Always;
    }

    static void Overhead(KitRecipe r, Grown g, HullForm h, float whole)
    {
        int n = 0;
        for (float s = Cut + 0.4f; s < whole - 0.2f; s += 0.34f, n++)
        {
            bool hatch = n % 21 is >= 9 and < 15;
            float w = h.Wide(s, Ceiling) - 0.1f, open = 1.35f;
            string look = RigShapes.U(n, 1, 651) is var u && u < 0.25f ? OldPlank : u < 0.3f ? Fresh : Plank;
            float z = h.On(s, 0f, 0f).z;
            g.shown = GrownShown.Whole;
            if (!hatch) RigShapes.Slab(g, look, V(0f, Ceiling, z), V(2f * w, 0.07f, 0.325f), Quaternion.identity);
            else
                foreach (float hand in new[] { -1f, 1f }) RigShapes.Slab(g, look, V(hand * (w + open) * 0.5f, Ceiling, z), V(w - open, 0.07f, 0.325f), Quaternion.identity);
            if (n % 5 == 0) RigShapes.Beam(g, OldTar, V(-w, Ceiling - 0.17f, z), V(w, Ceiling - 0.17f, z), 0.22f, 0.26f);
            if (n % 21 == 4) RigShapes.Lantern(r, g, V(0f, Ceiling - 0.75f, z), 0.3f, 0.19f);
        }
        g.shown = GrownShown.Plain;
        RigShapes.Slab(g, Plank, V(0f, Ceiling, h.On((Cut + whole) * 0.5f, 0f, 0f).z), V(h.beam * 0.86f, 0.1f, whole - Cut), Quaternion.identity);
        g.shown = GrownShown.Always;
        float mast = h.On(Cut + (whole - Cut) * 0.42f, 0f, 0f).z;
        RigShapes.Spar(g, V(-2.9f, 0.6f, mast), V(-2.7f, 19.5f, mast + 0.5f), 0.46f, 0.2f, OldTar, 9);
        RigShapes.Spar(g, V(-6.4f, 14.6f, mast + 0.35f), V(1.2f, 15.2f, mast + 0.4f), 0.2f, 0.12f, OldPlank, 6);
        HulkLandingKit.Pennant(g, V(-2.7f, 19.5f, mast + 0.5f), 3, 2.6f, RigShapes.TanSail);
        foreach (float hand in new[] { -1f, 1f })
            foreach (float along in new[] { -3.4f, -1.6f, 0.9f }) RigShapes.Line(g, V(-2.72f, 17.6f, mast + 0.45f), h.Skin(Cut + (whole - Cut) * 0.42f - along, h.Rail(12f), hand), 0f, 0.05f, 1);
    }

    static void Gate(KitRecipe r, Grown g, HullForm h, float s, float z, float street)
    {
        float w = h.Wide(Mathf.Clamp(s, Cut + 0.05f, h.length - 0.05f), Ceiling), rail = h.Rail(s), out_ = z < 0f ? -1f : 1f, door = Mathf.Min(w - 0.3f, street + 0.75f);
        foreach (float hand in new[] { -1f, 1f })
        {
            RigShapes.Beam(g, Red, V(hand * door, -0.5f, z), V(hand * door, Ceiling + 0.1f, z), 0.3f, 0.34f);
            for (float x = door + 0.35f; x < w; x += 0.36f) RigShapes.Beam(g, (int)(x * 7f) % 3 == 0 ? OldPlank : Tar, V(hand * x, 0.2f, z), V(hand * x, Ceiling + 0.4f, z), 0.33f, 0.1f);
            RigShapes.Lantern(r, g, V(hand * (door - 0.05f), Ceiling - 0.5f, z + out_ * 0.6f), 0.1f, 0.24f);
            RigShapes.Beam(g, RigShapes.Iron, V(hand * door, Ceiling - 0.32f, z), V(hand * (door - 0.05f), Ceiling - 0.32f, z + out_ * 0.62f), 0.05f, 0.05f);
        }
        RigShapes.Beam(g, OldTar, V(-w, Ceiling + 0.05f, z), V(w, Ceiling + 0.05f, z), 0.36f, 0.4f);
        for (float y = Ceiling + 0.42f; y < rail; y += 0.34f) RigShapes.Beam(g, (int)(y * 5f) % 3 == 0 ? OldPlank : Tar, V(-h.Wide(s, y), y, z), V(h.Wide(s, y), y, z), 0.12f, 0.33f);
        RigShapes.Slab(g, RigShapes.Bleached, V(0f, Ceiling + 0.62f, z + out_ * 0.12f), V(3.6f, 0.62f, 0.07f), Quaternion.identity);
        for (int k = 0; k < 9; k++) RigShapes.Slab(g, Tar, V(-1.45f + 0.36f * k, Ceiling + 0.62f, z + out_ * 0.165f), V(0.05f + 0.13f * RigShapes.U(k, 2, 652), 0.3f, 0.02f), Quaternion.identity);
    }

    static void Trades(KitRecipe r, Grown g, HullForm h, float whole, float street, int seed)
    {
        g.shown = GrownShown.Whole;
        int n = seed;
        for (float s = Cut + 2.9f; s < whole - 2.4f; s += 4.1f)
            foreach (float hand in new[] { -1f, 1f })
            {
                n++;
                float z = h.On(s, 0f, 0f).z, w = h.Wide(s, 1.6f) - 0.35f, floor = HulkLanding.StreetUp, from = street + 0.06f, mid = (w + from) * 0.5f;
                RigShapes.Slab(g, OldPlank, V(hand * mid, floor - 0.06f, z), V(w - from, 0.1f, 3.9f), Quaternion.identity);
                RigShapes.Slab(g, Plank, V(hand * (from + 0.3f), floor + 0.82f, z), V(0.62f, 0.07f, 2.5f), Quaternion.identity);
                foreach (float e in new[] { -1.05f, 1.05f }) RigShapes.Cask(g, V(hand * (from + 0.3f), floor, z + e), 0.78f, 0.24f, false, 0f, RigShapes.Brown);
                for (int k = 0; k < 5; k++)
                {
                    var on = V(hand * (from + 0.3f), floor + 0.86f, z - 0.95f + 0.47f * k);
                    if ((n + k) % 3 == 0) HulkLandingKit.Crock(g, on, 0.24f + 0.14f * RigShapes.U(n, k, 653), k % 2 == 0 ? CityLooks.Cob : RigShapes.Brown);
                    else if ((n + k) % 3 == 1) RigShapes.Coil(g, on, 0.17f, 3, 0.045f);
                    else HulkLandingWorks.Pot(g, on, 0.55f, 40f * k);
                }
                for (int k = 0; k < 3; k++) RigShapes.Cloth(g, V(hand * (w - 0.1f), Ceiling - 0.5f, z - 1.5f + k), V(hand * (w - 0.1f), Ceiling - 0.5f, z - 0.75f + k), 0.7f + 0.5f * RigShapes.U(n, k, 654), n + k, new[] { CityLooks.Linen, CityLooks.Woad, CityLooks.Madder, RigShapes.TanSail }[(n + k) % 4]);
                if (n % 2 == 0) RigShapes.Lantern(r, g, V(hand * (from + 0.5f), Ceiling - 0.95f, z + 1.6f), 0.4f, 0.14f);
            }
        g.shown = GrownShown.Always;
    }
}
