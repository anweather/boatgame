using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static HulkInside;

// What hangs on a hulk room's walls and from its beams, by who lives there: nets, charts, oilskins, tools and bunches, each where no hole, ladder or thing stands in its way.
public static class HulkRoomWalls
{
    const string Iron = RigShapes.Iron, Bleached = RigShapes.Bleached;

    static void OnTheWalls(HulkCraft c, HulkRoom room, IReadOnlyList<Vector2> shut, int most)
    {
        var g = c.g;
        int hung = 0;
        float round = 0f;
        for (int i = 0; i < room.edge.Count; i++) round += Vector2.Distance(room.edge[i], room.edge[(i + 1) % room.edge.Count]);
        for (int k = 0; k < 40 && hung < most; k++)
        {
            float s = round * Mathf.Repeat(0.17f + 0.382f * k + U(c.seed, 1, 9406), 1f);
            Vector2 at = room.edge[0], way = Vector2.right;
            for (int i = 0; i < room.edge.Count; i++)
            {
                Vector2 a = room.edge[i], b = room.edge[(i + 1) % room.edge.Count];
                float l = Vector2.Distance(a, b);
                if (s <= l && l > 0.05f)
                {
                    way = (b - a) / l;
                    at = a + way * s;
                    break;
                }
                s -= l;
            }
            var into = new Vector2(-way.y, way.x);
            if (shut.Any(q => Vector2.Distance(q, at) < 0.75f) || room.placed.Any(q => q.thing.high > 0.95f && Mathf.Abs(Vector2.Dot(at - q.at, q.Along)) < q.thing.wide * 0.5f + 0.42f && Mathf.Abs(Vector2.Dot(at - q.at, q.In)) < 0.9f)) continue;
            g.at = new Vector3(at.x + into.x * 0.02f, room.floor, at.y + into.y * 0.02f);
            g.turn = Quaternion.Euler(0f, Mathf.Atan2(into.x, into.y) * Mathf.Rad2Deg, 0f);
            Vector3 V(float x, float y, float z) => new(x, y, z);
            switch ((hung + Mathf.Abs(c.seed)) % 7)
            {
                case 0:
                    RigShapes.Coil(g, V(0f, 1.2f, 0.05f), 0.02f, 1, 0.01f);
                    for (int j = 0; j < 4; j++) RigShapes.Fender(g, V(0f, 1.3f - 0.012f * j, 0.06f + 0.035f * j), Vector3.forward, 0.17f + 0.008f * j, 0.022f, j);
                    c.Spar(Iron, V(0f, 1.5f, 0f), V(0f, 1.52f, 0.2f), 0.03f, 4);
                    break;
                case 1:
                    c.Box(OldPlank, V(0f, 1.36f, 0.09f), V(0.7f, 0.03f, 0.17f));
                    c.Spar(Fresh, V(-0.35f, 1.44f, 0.17f), V(0.35f, 1.44f, 0.17f), 0.018f, 4);
                    for (int j = 0; j < 4; j++) c.Pot(V(-0.25f + 0.16f * j, 1.375f, 0.09f), 0.13f + 0.04f * (j % 2), j % 2 == 0 ? CityLooks.Cob : CityLooks.Smoked);
                    break;
                case 2:
                    c.Box(OldTar, V(0f, 1.62f, 0.03f), V(0.7f, 0.08f, 0.04f));
                    c.Hung(new[] { CityLooks.TanSail, CityLooks.Madder, CityLooks.Woad }[Mathf.Abs(c.seed) % 3], V(-0.28f, 1.6f, 0.06f), V(-0.02f, 1.6f, 0.06f), 0.85f, 1);
                    c.Hung(OldTar, V(0.06f, 1.6f, 0.06f), V(0.3f, 1.6f, 0.06f), 0.7f, 2);
                    break;
                case 3:
                    RigShapes.Net(g, V(-0.5f, 1.75f, 0.05f), V(0.5f, 1.75f, 0.05f), V(0.34f, 1.05f, 0.09f), V(-0.4f, 1.15f, 0.09f), 0.1f, 0.12f, CityLooks.Net);
                    foreach (float x in new[] { -0.2f, 0.12f, 0.3f }) g.Tube(new[] { V(x - 0.05f, 1.2f + 0.3f * Mathf.Abs(x), 0.09f), V(x + 0.05f, 1.2f + 0.3f * Mathf.Abs(x), 0.09f) }, _ => 0.045f, 7, (_, _) => x > 0f ? Red : Bleached);
                    break;
                case 4:
                    foreach (float d in new[] { -1f, 1f }) c.Spar(d < 0f ? Fresh : Plank, V(-0.52f * d, 0.9f, 0.1f), V(0.52f * d, 1.72f, 0.1f), 0.045f, 5);
                    foreach (float d in new[] { -1f, 1f }) c.Box(d < 0f ? Red : Bleached, V(0.44f * d, 1.6f, 0.11f), V(0.32f, 0.13f, 0.022f), Quaternion.Euler(0f, 0f, 38f * d));
                    break;
                case 5:
                    c.Box(Bleached, V(0f, 1.42f, 0.03f), V(0.95f, 0.2f, 0.035f));
                    for (int j = 0; j < 7; j++) c.Box(OldTar, V(-0.36f + 0.12f * j, 1.42f, 0.052f), V(j % 2 == 0 ? 0.02f : 0.06f, 0.12f, 0.006f));
                    break;
                default:
                    for (int j = 0; j < 4; j++) c.Box(new[] { CityLooks.OldSail, CityLooks.TanSail, RigShapes.Sail, CityLooks.Cloth }[j], V(-0.3f + 0.2f * j, 1.4f + 0.04f * (j % 2), 0.03f), V(0.19f, 0.5f + 0.08f * (j % 2), 0.012f));
                    c.Spar(OldPlank, V(-0.44f, 1.7f, 0.04f), V(0.44f, 1.7f, 0.04f), 0.03f, 5);
                    break;
            }
            hung++;
        }
    }

    public static void Walls(KitRecipe r, Grown g, HulkRoom room, KitStorey lit, Vector3 plumb, IReadOnlyList<Vector2> shut, int seed, int most)
    {
        bool was = g.within;
        var (at, turn, shown) = (g.at, g.turn, g.shown);
        g.within = true;
        g.shown = GrownShown.Whole;
        OnTheWalls(new HulkCraft(g, r, lit, room, plumb, Mathf.Abs(seed) % 9973), room, shut, most);
        (g.at, g.turn, g.shown) = (at, turn, shown);
        g.within = was;
    }

    public static void Overhead(KitRecipe r, Grown g, HulkRoom room, KitStorey lit, Vector3 plumb, int seed, int most, HulkLadder climb)
    {
        bool was = g.within;
        var shown = g.shown;
        g.within = true;
        g.shown = GrownShown.Whole;
        var c = new HulkCraft(g, r, lit, room, plumb, Mathf.Abs(seed) % 9973);
        float up = room.floor + room.high - 0.12f;
        int hung = 0;
        for (int k = 0; k < 30 && hung < most; k++)
        {
            float x0 = room.edge.Min(p => p.x), x1 = room.edge.Max(p => p.x), z0 = room.edge.Min(p => p.y), z1 = room.edge.Max(p => p.y);
            var at = new Vector2(Mathf.Lerp(x0, x1, U(seed, k, 9481)), Mathf.Lerp(z0, z1, U(seed, k, 9482)));
            if (room.Inside(at) < 0.7f || SettlementSums.Nearest(new[] { climb.On(0f), climb.On(climb.Long) }, at, out _) < 1.6f || room.placed.Any(q => q.thing.name.Contains("table") && Vector2.Distance(q.On(0f, q.thing.deep * 0.5f), at) < 1f)) continue;
            var hook = new Vector3(at.x, up, at.y);
            switch (room.high < 2.6f ? 1 : (hung + Mathf.Abs(seed)) % 6)
            {
                case 0:
                    for (int j = 0; j < 4; j++) RigShapes.Fender(g, hook + plumb * (0.26f + 0.02f * j), Vector3.forward, 0.17f, 0.024f, j);
                    break;
                case 1:
                    foreach (float d in new[] { -0.07f, 0.07f }) RigShapes.Spar(g, hook + new Vector3(-1.3f, -0.05f, d), hook + new Vector3(1.3f, -0.05f, d * 2f), 0.05f, 0.045f, d < 0f ? Fresh : Plank, 5);
                    RigShapes.Slab(g, Red, hook + new Vector3(1.05f, -0.05f, 0.14f), new Vector3(0.5f, 0.02f, 0.15f), Quaternion.identity);
                    break;
                case 2:
                    RigShapes.Line(g, hook, hook + plumb * 0.2f, 0f, 0.02f, 1);
                    g.Tube(new[] { hook + plumb * 0.52f, hook + plumb * 0.46f, hook + plumb * 0.3f, hook + plumb * 0.27f }, t => 0.08f + 0.13f * Mathf.Sin(Mathf.PI * 0.5f * Mathf.Min(1f, t * 1.4f)), 10, (_, j) => j % 2 == 0 ? CityLooks.OldRope : CityLooks.Stockfish);
                    break;
                case 3:
                    for (int j = 0; j < 7; j++)
                    {
                        var p = hook + new Vector3(0.12f * (j - 3), 0f, 0f);
                        g.Tube(new[] { p, p + plumb * 0.1f, p + plumb * 0.24f, p + plumb * 0.36f }, t => 0.01f + 0.04f * Mathf.Sin(Mathf.PI * t), 5, (_, _) => CityLooks.Stockfish);
                    }
                    RigShapes.Spar(g, hook - Vector3.right * 0.5f, hook + Vector3.right * 0.5f, 0.03f, 0.03f, OldPlank, 5);
                    break;
                case 4:
                    RigShapes.Net(g, hook + new Vector3(-0.7f, 0f, -0.4f), hook + new Vector3(0.7f, 0f, -0.4f), hook + new Vector3(0.7f, 0f, 0.4f), hook + new Vector3(-0.7f, 0f, 0.4f), 0.16f, 0.15f, CityLooks.Net);
                    g.Tube(new[] { hook + new Vector3(-0.2f, -0.12f, 0f), hook + new Vector3(0.25f, -0.12f, 0.06f) }, _ => 0.09f, 8, (_, _) => CityLooks.Cloth);
                    break;
                default:
                    RigShapes.Line(g, hook, hook + plumb * 0.14f, 0f, 0.02f, 1);
                    for (int j = 0; j < 5; j++) RigShapes.Cask(g, hook + plumb * (0.3f + 0.05f * (j % 2)) + new Vector3(0.11f * (j - 2), 0f, 0.05f * (j % 2)), 0.12f, 0.05f, false, 0f, j % 2 == 0 ? Brown : OldPlank);
                    break;
            }
            hung++;
        }
        g.within = was;
        g.shown = shown;
    }
}
