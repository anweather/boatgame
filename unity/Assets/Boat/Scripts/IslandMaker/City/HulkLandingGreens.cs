using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What the hulk landing's people share (docs/design/studies/city-from-ground/quarters/hulks/town.md): the rain sail, a funnel of old sail over a great butt with its dipper and washing tub, their only fresh water; the inn's tables out on the quay under a string of lanterns; benches; the watch bell; and on the three rafts kept for children, one a quarter, the swing from a yard, the boat with a mast and net to climb, the see-saw, the row of casks to step along, the ring of casks where toy boats sail, all inside a net fence. Each stands where the plan says.
public static class HulkLandingGreens
{
    public const string Standing = "a shared thing";
    const string Plank = HulkShapes.Plank, OldPlank = HulkShapes.OldPlank, Fresh = HulkShapes.Fresh, OldTar = HulkShapes.OldTar, Brown = HulkShapes.Brown, Weed = HulkShapes.Weed;

    static Vector3 V(float x, float y, float z) => new(x, y, z);

    public static void Lay(HulkLandingPlan p, HulkSwell swell, Action<KitRecipe, Vector3, float> put)
    {
        int n = 0;
        foreach (var o in p.places)
        {
            var r = new KitRecipe(HulkLandingKit.Id, Standing, BuildingRole.Street, true, 1f, 1f, 300 + n);
            var g = new Grown(r) { shown = GrownShown.Whole };
            Make(r, g, o.kind, n++);
            put(r, V(o.at.x, HulkLandingWorks.Level(p.Way(o.way), 0f) + swell.At(o.at.y), o.at.y), o.turn);
        }
        foreach (var w in p.ways.Where(w => w.kind == HulkWayKind.Green)) Fence(p, w, swell, put, n++);
    }

    static void Bench(Grown g, float x, float z, float wide)
    {
        HulkShapes.Slab(g, Plank, V(x, 0.45f, z), V(wide, 0.06f, 0.36f), Quaternion.identity);
        foreach (float s in new[] { -0.4f, 0.4f }) HulkShapes.Slab(g, OldTar, V(x + s * wide, 0.21f, z), V(0.09f, 0.42f, 0.3f), Quaternion.identity);
    }

    static void Make(KitRecipe r, Grown g, HulkStandKind kind, int n)
    {
        switch (kind)
        {
            case HulkStandKind.Rain:
                HulkShapes.Cask(g, V(0f, 0f, 0f), 1.15f, 0.5f, false, 0f, Brown, Weed);
                foreach (float x in new[] { -0.75f, 0.75f }) foreach (float z in new[] { -0.55f, 0.35f }) HulkShapes.Spar(g, V(x, -0.1f, z), V(x * 1.25f, 3.1f + (z > 0f ? 0f : 0.35f), z * 1.25f), 0.11f, 0.08f, OldPlank, 6);
                HulkShapes.Spread(g, 8, 8, (i, j) =>
                {
                    float u = i / 4f - 1f, v = j / 4f - 1f, reach = Mathf.Max(Mathf.Abs(u), Mathf.Abs(v));
                    return V(u * 0.95f, 1.55f + 1.5f * Mathf.Pow(reach, 0.75f) - 0.18f * v, -0.1f + v * 0.62f);
                }, (i, j) => (i / 3 + j / 3) % 3 == 1 ? HulkShapes.OldSail : HulkShapes.Sail, Vector3.up);
                g.Tube(new[] { V(0f, 1.6f, -0.05f), V(0f, 1.17f, 0f) }, t => 0.12f - 0.06f * t, 7, (_, _) => HulkShapes.OldSail);
                HulkShapes.Spar(g, V(0.36f, 0.95f, 0.3f), V(0.46f, 1.45f, 0.42f), 0.03f, 0.03f, Fresh, 5);
                HulkShapes.Cask(g, V(0.36f, 0.86f, 0.3f), 0.13f, 0.08f, false, 0f, Fresh);
                HulkShapes.Cask(g, V(-0.68f, 0f, 0.02f), 0.36f, 0.27f, false, 0f, OldPlank, CityLooks.Linen);
                HulkLandingKit.Crock(g, V(0.7f, 0f, -0.05f), 0.42f, CityLooks.Cob);
                break;
            case HulkStandKind.Bench:
                Bench(g, 0f, 0f, 1.5f);
                break;
            case HulkStandKind.Table:
                HulkShapes.Slab(g, OldPlank, V(0f, 0.74f, 0f), V(1.7f, 0.07f, 0.72f), Quaternion.identity);
                foreach (float x in new[] { -0.55f, 0.55f }) HulkShapes.Cask(g, V(x, 0f, 0f), 0.7f, 0.25f, false, 0f, Brown);
                Bench(g, 0f, -0.66f, 1.6f);
                Bench(g, 0f, 0.66f, 1.6f);
                for (int k = 0; k < 5; k++) HulkShapes.Cask(g, V(-0.6f + 0.29f * k, 0.78f, 0.18f * (k % 2 == 0 ? 1f : -1f)), 0.15f, 0.055f, false, 0f, k % 2 == 0 ? Fresh : Brown);
                HulkLandingKit.Crock(g, V(0.05f, 0.78f, 0f), 0.28f, CityLooks.Smoked);
                foreach (float x in new[] { -1.15f, 1.15f }) HulkShapes.Spar(g, V(x, -0.2f, -0.95f), V(x, 2.7f, -0.95f), 0.09f, 0.07f, OldPlank, 6);
                HulkShapes.Line(g, V(-1.15f, 2.65f, -0.95f), V(1.15f, 2.65f, -0.95f), 0.2f, 0.03f, 6);
                foreach (float x in new[] { -0.6f, 0f, 0.6f }) HulkShapes.Lantern(r, g, V(x, 2.5f, -0.95f), 0.06f, 0.14f);
                g.shown = GrownShown.Whole;
                break;
            case HulkStandKind.Bell:
                foreach (float x in new[] { -0.45f, 0.45f }) HulkShapes.Spar(g, V(x, -0.3f, 0f), V(x, 2.7f, 0f), 0.2f, 0.17f, OldTar, 7);
                HulkShapes.Slab(g, OldTar, V(0f, 2.62f, 0f), V(1.35f, 0.18f, 0.2f), Quaternion.identity);
                new HulkFurniture(r, g).Bell(0f, 2.5f, 0f, 0.62f);
                HulkShapes.Line(g, V(0f, 1.95f, 0f), V(0.1f, 1.1f, 0.05f), 0f, 0.04f, 1);
                HulkShapes.Fender(g, V(0.1f, 1.02f, 0.05f), Vector3.forward, 0.05f, 0.03f, 1);
                break;
            case HulkStandKind.Swing:
                foreach (float x in new[] { -1.5f, 1.5f })
                {
                    HulkShapes.Spar(g, V(x, -0.3f, 0f), V(x, 3.9f, 0f), 0.24f, 0.18f, OldTar, 8);
                    foreach (float z in new[] { -1f, 1f }) HulkShapes.Spar(g, V(x, 0f, z), V(x, 1.9f, 0f), 0.1f, 0.09f, OldPlank, 6);
                }
                HulkShapes.Spar(g, V(-2.1f, 3.75f, 0f), V(2.1f, 3.85f, 0f), 0.17f, 0.13f, Plank, 8);
                foreach (float s in new[] { -0.24f, 0.24f }) HulkShapes.Line(g, V(-0.65f + s, 3.75f, 0f), V(-0.65f + s, 0.62f, -0.55f), 0f, 0.035f, 1);
                HulkShapes.Slab(g, HulkShapes.Red, V(-0.65f, 0.6f, -0.55f), V(0.62f, 0.05f, 0.26f), Quaternion.Euler(-10f, 0f, 0f));
                HulkShapes.Line(g, V(0.7f, 3.8f, 0f), V(0.7f, 1.05f, 0.1f), 0f, 0.045f, 1);
                HulkShapes.Fender(g, V(0.7f, 0.72f, 0.12f), Vector3.right, 0.3f, 0.095f, 4);
                break;
            case HulkStandKind.Climb:
                var h = new HullForm { length = 4.4f, beam = 1.7f, side = 0.72f, draw = 0.02f, bowRise = 0.45f, sternRise = 0.2f, flare = 0.3f, tumble = 0f, tuck = 0.4f, sternWide = 0.7f, rake = 0.4f, bluff = 0.45f, stem = V(0f, 0.02f, 2.2f), fore = Vector3.forward, abeam = Vector3.right, number = 21 };
                HulkShapes.Strakes(g, h, 0f, 4.4f, _ => 0f, h.Rail, 4, (j, _) => j == 3 ? HulkShapes.Red : j % 2 == 0 ? CityLooks.OchreBoard : HulkShapes.Bleached, null, 0.6f);
                HulkShapes.Strakes(g, h, 0f, 4.4f, _ => 0f, h.Rail, 1, (_, _) => OldPlank, null, 0.6f, false, 0.05f);
                HulkShapes.Transom(g, h, 0f, h.Rail(4.4f), 3, _ => HulkShapes.Bleached);
                HulkShapes.Deck(g, h, 0.3f, 4.35f, _ => 0.3f, 0.2f, (k, _) => k % 3 == 0 ? OldPlank : Plank);
                HulkShapes.Spar(g, V(0f, 0f, 0.3f), V(0.05f, 3.6f, 0.2f), 0.17f, 0.11f, OldTar, 7);
                HulkShapes.Net(g, V(-0.18f, 3f, 0.2f), V(0.22f, 3f, 0.2f), V(0.82f, 0.7f, -0.9f), V(-0.82f, 0.7f, -0.9f), 0f, 0.27f, HulkShapes.Rope);
                HulkShapes.Spread(g, 4, 4, (i, j) => V(0.05f + 0.1f * Mathf.Sin(0.8f * j), 3.4f - 0.55f * j, 0.3f + (0.18f + 0.17f * j) * i / 4f), (i, j) => (i + j) % 2 == 0 ? HulkShapes.Sail : HulkShapes.TanSail, Vector3.right);
                g.Tube(Enumerable.Range(0, 13).Select(i => V(0.28f * Mathf.Cos(0.5236f * i), 0.95f + 0.28f * Mathf.Sin(0.5236f * i), -1.5f)).ToArray(), _ => 0.03f, 5, (_, _) => Fresh, null, false);
                for (int k = 0; k < 6; k++) HulkShapes.Spar(g, V(0f, 0.95f, -1.5f), V(0.4f * Mathf.Cos(1.047f * k), 0.95f + 0.4f * Mathf.Sin(1.047f * k), -1.5f), 0.035f, 0.03f, Fresh, 5);
                HulkShapes.Spar(g, V(0f, 0.3f, -1.55f), V(0f, 0.95f, -1.52f), 0.09f, 0.07f, OldPlank, 6);
                break;
            case HulkStandKind.SeeSaw:
                HulkShapes.Cask(g, V(0f, 0f, 0f), 0.6f, 0.24f, true, 90f, Brown);
                HulkShapes.Slab(g, Plank, V(0f, 0.53f, 0f), V(2.7f, 0.06f, 0.3f), Quaternion.Euler(0f, 0f, 14f));
                foreach (float s in new[] { -1f, 1f }) HulkShapes.Spar(g, V(s, 0.53f + 0.25f * s, -0.18f), V(s, 0.8f + 0.25f * s, 0f), 0.04f, 0.04f, HulkShapes.Rope, 5);
                break;
            case HulkStandKind.Steps:
                for (int k = 0; k < 7; k++) HulkShapes.Cask(g, V(0.95f * Mathf.Cos(0.75f * k), 0f, 0.95f * Mathf.Sin(0.75f * k)), 0.26f + 0.13f * k, 0.22f, false, 0f, k % 3 == 0 ? HulkShapes.Red : k % 3 == 1 ? CityLooks.OchreBoard : Brown);
                break;
            case HulkStandKind.Pool:
                for (int k = 0; k < 11; k++) HulkShapes.Slab(g, k % 3 == 0 ? OldTar : OldPlank, V(0.95f * Mathf.Cos(0.571f * k), 0.2f, 0.95f * Mathf.Sin(0.571f * k)), V(0.56f, 0.44f, 0.07f), Quaternion.Euler(0f, 90f - 32.7f * k, 0f));
                g.Tube(new[] { V(0f, 0.29f, 0f), V(0f, 0.3f, 0f) }, _ => 0.93f, 16, (_, _) => CityLooks.Slate);
                foreach (var (x, z, turn) in new[] { (0.3f, 0.2f, 40f), (-0.35f, -0.1f, 130f), (0f, -0.5f, 250f) })
                {
                    var q = Quaternion.Euler(0f, turn, 0f);
                    HulkShapes.Slab(g, Fresh, V(x, 0.33f, z), V(0.12f, 0.06f, 0.32f), q);
                    HulkShapes.Slab(g, turn > 200f ? HulkShapes.Red : CityLooks.Linen, V(x, 0.5f, z), V(0.012f, 0.24f, 0.18f), q);
                }
                break;
        }
    }

    static void Fence(HulkLandingPlan p, HulkWay w, HulkSwell swell, Action<KitRecipe, Vector3, float> put, int n)
    {
        Vector2 a = w.line[0], b = w.line[^1], way = (b - a).normalized, side = new(way.y, -way.x);
        float inset = w.half - 0.1f;
        var corners = new[] { a - side * inset + way * 0.1f, b - side * inset - way * 0.1f, b + side * inset - way * 0.1f, a + side * inset + way * 0.1f };
        var r = new KitRecipe(HulkLandingKit.Id, "a net fence", BuildingRole.Street, true, 1f, 1f, 300 + n);
        var g = new Grown(r) { shown = GrownShown.Whole };
        var from = V(a.x, HulkLandingWorks.Level(w, 0f) + swell.At((a.y + b.y) * 0.5f), a.y);
        for (int i = 0; i < 4; i++)
        {
            Vector2 c = corners[i], d = corners[(i + 1) % 4];
            int parts = Mathf.Max(1, Mathf.RoundToInt(Vector2.Distance(c, d) / 1.9f));
            for (int k = 0; k < parts; k++)
            {
                Vector2 s = Vector2.Lerp(c, d, k / (float)parts), t = Vector2.Lerp(c, d, (k + 1f) / parts), mid = (s + t) * 0.5f, out_ = mid + (mid - (a + b) * 0.5f).normalized * 0.9f;
                Vector3 S = V(s.x - from.x, 0f, s.y - from.z), T = V(t.x - from.x, 0f, t.y - from.z);
                if (p.ways.Any(o => o != w && o.Afloat && SettlementSums.Nearest(o.line, out_, out _) < o.half + 0.3f)) continue;
                foreach (var post in new[] { S, T }) HulkShapes.Spar(g, post - Vector3.up * 0.3f, post + Vector3.up * 1.05f, 0.09f, 0.07f, OldPlank, 6);
                HulkShapes.Net(g, S + Vector3.up, T + Vector3.up, T + Vector3.up * 0.08f, S + Vector3.up * 0.08f, 0.05f, 0.24f);
            }
        }
        put(r, from, 0f);
    }
}
