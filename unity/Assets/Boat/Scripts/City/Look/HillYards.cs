using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The yards of a cliff city's rows (707): where two houses of a gallery stand a little apart the space is built up to the back of the row, or a white wall joins their fronts, with an open way through it where there is room, and behind it a cleit, a frame of birds or feathers, sacks or a cistern; where a row ends, a low wall steps down from its last house. So a row is one built terrace and not boxes on a shelf.
public static class HillYards
{
    public const float LeastGap = 0.3f, MostGap = 7.5f, WayFrom = 2.3f, WayWide = 1.25f, Thick = 0.36f, BackBy = 0.55f, YardDeep = 1.9f, YardFrom = 2.9f, EndLong = 2.4f, LevelWithin = 1.1f, FilledBehind = 0.9f, FilledUnder = 2.2f, Laps = 0.3f;
    public const string Wall = "yard wall", WallEnd = "yard wall's end";
    const int Salt = 7300;

    public static void Lay(CityPlan plan, CityBlocks blocks, System.Func<Vector2, float> ground, HillLooks looks, HillTies ties)
    {
        foreach (var row in plan.plots.Where(p => p.street != null && CityBlocks.Drawn(p) && p.type.role is BuildingRole.House or BuildingRole.PoorHouse or BuildingRole.Shop).GroupBy(p => p.street))
        {
            var line = row.Select(p => (plot: p, along: Along(row.Key, p.Building))).OrderBy(p => p.along).Select(p => p.plot).ToList();
            for (int k = 0; k <= line.Count; k++)
            {
                CityPlot a = k > 0 ? line[k - 1] : null, b = k < line.Count ? line[k] : null;
                if (a != null && b != null && Joined(a, b, out var from, out var to)) Between(looks, ties, ground, a, b, from, to, row.Key);
                else
                {
                    if (a != null) End(looks, ties, ground, a, b != null ? b.Building - a.Building : a.Building - (k > 1 ? line[k - 2].Building : row.Key.way.points[0] is var p ? new Vector2(p.x, p.z) : default), row.Key);
                    if (b != null) End(looks, ties, ground, b, a != null ? a.Building - b.Building : b.Building - (k + 1 < line.Count ? line[k + 1].Building : row.Key.way.points[^1] is var q ? new Vector2(q.x, q.z) : default), row.Key);
                }
            }
        }
    }

    static float Along(CityStreet s, Vector2 at)
    {
        float best = float.MaxValue, gone = 0f, found = 0f;
        var pts = s.way.points;
        for (int k = 1; k < pts.Count; k++)
        {
            Vector2 a = new(pts[k - 1].x, pts[k - 1].z), ab = new Vector2(pts[k].x, pts[k].z) - a;
            float t = Mathf.Clamp01(Vector2.Dot(at - a, ab) / Mathf.Max(1e-6f, ab.sqrMagnitude)), far = (a + ab * t - at).sqrMagnitude;
            if (far < best) (best, found) = (far, gone + ab.magnitude * t);
            gone += ab.magnitude;
        }
        return found;
    }

    static Vector2 Corner(CityPlot p, Vector2 toward)
    {
        var front = p.front.normalized;
        var side = new Vector2(front.y, -front.x);
        return p.Building + front * (p.BuildingDepth * 0.5f - BackBy - Thick * 0.5f) + side * (Mathf.Sign(Vector2.Dot(side, toward)) * (p.BuildingWidth * 0.5f - 0.32f));
    }

    static bool Joined(CityPlot a, CityPlot b, out Vector2 from, out Vector2 to)
    {
        from = Corner(a, b.Building - a.Building);
        to = Corner(b, a.Building - b.Building);
        float gap = (to - from).magnitude;
        return gap > LeastGap && gap < MostGap && Vector2.Dot(a.front.normalized, b.front.normalized) > 0.55f && Mathf.Abs(a.floor - b.floor) < LevelWithin;
    }

    static void Built(KitRecipe r, List<(Vector3, Vector3, Quaternion)> solid, HillLooks looks, Vector3 at, Vector2 from, Vector2 to, float foot, float top0, float top1, int seed)
    {
        var way = to - from;
        float run = way.magnitude;
        if (run < 0.15f) return;
        way /= run;
        int bays = Mathf.Max(1, Mathf.RoundToInt(run / 1.1f));
        var turn = Quaternion.LookRotation(new Vector3(way.x, 0f, way.y));
        for (int k = 0; k < bays; k++)
        {
            float t = (k + 0.5f) / bays, top = Mathf.Lerp(top0, top1, t) + 0.1f * (Seeded.Unit(seed, k, 1) - 0.5f), high = top - foot;
            var mid = from + way * (run * t);
            var p = new Vector3(mid.x - at.x, (top + foot) * 0.5f - at.y, mid.y - at.z);
            string look = r.partLooks[0];
            HillTies.Put(r, SolidShape.Box, look, p, new Vector3(Thick, high, run / bays + 0.03f), turn);
            HillTies.Put(r, SolidShape.Box, looks.cap, p + Vector3.up * (high * 0.5f + 0.05f), new Vector3(Thick + 0.12f, 0.12f, run / bays + 0.02f), turn);
            solid.Add((p, new Vector3(Thick, high + 0.1f, run / bays + 0.03f), turn));
        }
        r.block.Add(new KitSolid(SolidShape.Box, r.partLooks[0], -1, new Vector3((from.x + to.x) * 0.5f - at.x, ((top0 + top1) * 0.5f + foot) * 0.5f - at.y, (from.y + to.y) * 0.5f - at.z), new Vector3(Thick, (top0 + top1) * 0.5f - foot, run), turn, 0, 0f, BoneForm.Plain));
    }

    static KitRecipe Begun(string kit, string what, string stone, int seed)
    {
        var r = new KitRecipe(kit, what, BuildingRole.Street, false, 1f, 1f, seed) { Bones = BoneForm.Plain, dressed = true };
        r.Begin(KitPart.Wall, stone);
        return r;
    }

    static void Between(HillLooks looks, HillTies ties, System.Func<Vector2, float> ground, CityPlot a, CityPlot b, Vector2 from, Vector2 to, CityStreet street)
    {
        Vector2 mid = (from + to) * 0.5f, way = (to - from).normalized, front = (a.front + b.front).normalized;
        float gap = (to - from).magnitude, y = ground(mid), foot = Mathf.Min(y, Mathf.Min(ground(from), ground(to))) - HillTies.Under, high = Mathf.Lerp(1.5f, 2.5f, HillTies.U(mid, 31));
        int seed = Mathf.FloorToInt(HillTies.U(mid, 32) * 1e5f) + Salt;
        if (!ties.OffWays(mid, street, y) || !ties.OffWays(from + way * 0.4f, street, y) || !ties.OffWays(to - way * 0.4f, street, y)) return;
        var at = new Vector3(mid.x, y, mid.y);
        var r = Begun(ties.kit, Wall, ties.WallLook(mid, y), seed);
        var solid = new List<(Vector3, Vector3, Quaternion)>();
        if (gap < WayFrom) Filled(r, solid, looks, at, a, b, way, front, gap, high);
        else
        {
            float shift = (HillTies.U(mid, 33) - 0.5f) * (gap - WayFrom) * 0.6f;
            Vector2 g0 = mid + way * (shift - WayWide * 0.5f), g1 = mid + way * (shift + WayWide * 0.5f);
            Built(r, solid, looks, at, from, g0, foot, y + high, y + high, seed);
            Built(r, solid, looks, at, g1, to, foot, y + high, y + high, seed + 5);
            if (high > 2.05f)
            {
                var turn = Quaternion.LookRotation(new Vector3(way.x, 0f, way.y));
                HillTies.Put(r, SolidShape.Box, looks.cap, new Vector3((g0.x + g1.x) * 0.5f - at.x, high + 0.14f, (g0.y + g1.y) * 0.5f - at.z), new Vector3(Thick + 0.06f, 0.26f, WayWide + 0.7f), turn);
            }
        }
        ties.Stand(r, at, solid);
        if (gap > YardFrom) Thing(looks, ties, ground, mid - front * YardDeep, front, seed);
    }

    static void Filled(KitRecipe r, List<(Vector3, Vector3, Quaternion)> solid, HillLooks looks, Vector3 at, CityPlot a, CityPlot b, Vector2 way, Vector2 front, float gap, float high)
    {
        float deep = Mathf.Max(a.BuildingDepth, b.BuildingDepth) - BackBy + FilledBehind, tall = high + FilledUnder, wide = gap + Laps * 2f;
        var turn = Quaternion.LookRotation(new Vector3(-front.x, 0f, -front.y));
        var back = new Vector3(-front.x, 0f, -front.y) * (deep * 0.5f - Thick * 0.5f);
        Vector3 mid = back + Vector3.up * (high - tall * 0.5f), size = new(wide, tall, deep);
        HillTies.Put(r, SolidShape.Box, r.partLooks[0], mid, size, turn);
        HillTies.Put(r, SolidShape.Box, looks.cap, back + Vector3.up * (high + 0.05f), new Vector3(wide, 0.12f, deep + 0.16f), turn);
        r.block.Add(new KitSolid(SolidShape.Box, r.partLooks[0], -1, mid, size, turn, 0, 0f, BoneForm.Plain));
        solid.Add((mid + Vector3.up * 0.05f, size + Vector3.up * 0.1f, turn));
    }

    static void Thing(HillLooks looks, HillTies ties, System.Func<Vector2, float> ground, Vector2 at, Vector2 front, int seed)
    {
        float y = ground(at);
        if (Mathf.Abs(ground(at - front * 0.7f) - y) > 0.5f || !ties.Free(at, y, y - 0.3f, null, 0.5f)) return;
        HillShore.Piece(ties, looks, (HillThing)(seed % 5), new Vector3(at.x, y - 0.04f, at.y), Mathf.Atan2(-front.x, -front.y) * Mathf.Rad2Deg, seed);
    }

    static void End(HillLooks looks, HillTies ties, System.Func<Vector2, float> ground, CityPlot p, Vector2 toward, CityStreet street)
    {
        if (toward.sqrMagnitude < 1e-4f) return;
        var from = Corner(p, toward);
        var front = p.front.normalized;
        var way = new Vector2(front.y, -front.x) * Mathf.Sign(Vector2.Dot(new Vector2(front.y, -front.x), toward));
        float y = ground(from + way * 0.5f), long_ = EndLong * Mathf.Lerp(0.6f, 1.2f, HillTies.U(from, 34));
        var to = from + way * (long_ + 0.32f);
        if (Mathf.Abs(ground(to) - y) > 1.6f || !ties.Free(from + way * 1.1f, y, y - 0.4f, street) || !ties.Free(to, y, y - 0.4f, street, 0.2f)) return;
        int seed = Mathf.FloorToInt(HillTies.U(from, 35) * 1e5f) + Salt;
        var at = new Vector3(from.x, y, from.y);
        var r = Begun(ties.kit, WallEnd, ties.WallLook(from, y), seed);
        var solid = new List<(Vector3, Vector3, Quaternion)>();
        Built(r, solid, looks, at, from, to, Mathf.Min(y, ground(to)) - HillTies.Under, y + 1.9f, y + 0.7f, seed);
        ties.Stand(r, at, solid);
    }
}
