using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

// The home village's flat stones to sit on (#638): three outside the trodden ring round the fire, facing it, and three on the beach by the dock, facing the sea, laid last, by the village's seed, on whichever village is laid: clear of every way, house, doorway, game piece, boat, thing and, in the village as made, everything standing on the ground; on dry, nearly level ground over the highest water, the top as high as a seat over the ground all round it. Fewer lie where there is no room. Make draws one: a stone worn flat on top, its foot in the ground.
public static class HomeVillageStones
{
    public const int ByTheFire = 3, OnTheBeach = 3;
    public const float SeatHigh = 0.4f, LowestSeat = 0.32f, HighestSeat = 0.52f, FootIn = 0.14f, Dry = 1.2f, BeachTop = 2.4f;
    public const float FromTheFire = 4.75f, FireWithin = 7.5f, BeachWithin = 16f, BeachFrom = 4f, Apart = 1.5f, WayRoom = 0.35f, Room = 0.3f, LegRoom = 0.75f, WashUpRoom = 1.2f;
    const float Step = 0.5f, Turn = 137.508f;

    static readonly ConditionalWeakTable<HomeVillagePlan, List<SeatStone>> laid = new();

    public static IReadOnlyList<SeatStone> Of(HomeVillagePlan plan)
    {
        lock (laid)
        {
            if (!laid.TryGetValue(plan, out var stones)) laid.Add(plan, stones = Lay(plan));
            return stones;
        }
    }

    static float Hash(HomeVillagePlan plan, int k, int salt) => 0.5f + 0.5f * KitNoise.Hash(plan.site.seed, k, salt);

    static List<SeatStone> Lay(HomeVillagePlan plan)
    {
        var stones = new List<SeatStone>();
        var stands = Stands(plan);
        var site = plan.site;
        float first = 360f * Hash(plan, 0, 6381);
        for (int k = 0; k < 400 && stones.Count < ByTheFire; k++)
        {
            float far = Mathf.Lerp(FromTheFire + 0.5f, FireWithin, k / 399f);
            var at = site.middle + HomeVillageSite.Compass(first + Turn * k) * far;
            Try(plan, stands, stones, at, site.middle - at, true);
        }
        int fire = stones.Count;
        var beach = new List<(float far, Vector2 at)>();
        for (float u = -BeachWithin; u <= BeachWithin; u += Step)
            for (float v = -BeachWithin; v <= BeachWithin; v += Step)
            {
                int cell = Mathf.RoundToInt(u / Step) * 101 + Mathf.RoundToInt(v / Step);
                var at = site.dockFrom + site.Side * (u + 0.3f * (Hash(plan, cell, 6383) - 0.5f)) + site.toSea * (v + 0.3f * (Hash(plan, cell, 6385) - 0.5f));
                float far = (at - site.dockFrom).magnitude;
                if (far >= BeachFrom && far <= BeachWithin) beach.Add((far + 3f * Hash(plan, cell, 6387), at));
            }
        beach.Sort((a, b) => a.far.CompareTo(b.far));
        foreach (var (_, at) in beach)
        {
            if (stones.Count >= fire + OnTheBeach) break;
            if (site.Ground(at) <= BeachTop) Try(plan, stands, stones, at, site.toSea, false);
        }
        return stones;
    }

    static void Try(HomeVillagePlan plan, List<Vector3> stands, List<SeatStone> stones, Vector2 at, Vector2 faces, bool byTheFire)
    {
        int number = stones.Count;
        float across = Mathf.Lerp(0.42f, 0.54f, Hash(plan, number, 6389)), along = Mathf.Lerp(0.33f, 0.4f, Hash(plan, number, 6391));
        faces.Normalize();
        var side = new Vector2(faces.y, -faces.x);
        float low = float.MaxValue, high = float.MinValue;
        for (int i = 0; i < 12; i++)
        {
            float a = i * Mathf.PI / 6f;
            float y = plan.Ground(at + side * (Mathf.Cos(a) * across * 1.1f) + faces * (Mathf.Sin(a) * along * 1.1f));
            low = Mathf.Min(low, y);
            high = Mathf.Max(high, y);
        }
        float top = (low + high) * 0.5f + SeatHigh, legs = plan.Ground(at + faces * (along + 0.3f));
        if (low < Dry || top - high < LowestSeat || top - low > HighestSeat || Mathf.Abs(top - SeatHigh - legs) > 0.12f) return;
        if (!Clear(plan, stands, at, Mathf.Max(across, along)) || !Clear(plan, stands, at + faces * LegRoom, 0.2f)) return;
        foreach (var s in stones)
            if ((new Vector2(s.top.x, s.top.z) - at).magnitude < Apart) return;
        stones.Add(new SeatStone(new Vector3(at.x, top, at.y), across, along, Mathf.Atan2(faces.x, faces.y) * Mathf.Rad2Deg, top - low + FootIn, byTheFire, number));
    }

    public static bool Clear(HomeVillagePlan plan, List<Vector3> stands, Vector2 at, float reach)
    {
        var site = plan.site;
        if ((at - site.middle).magnitude < FromTheFire - 0.8f + reach) return false;
        foreach (var w in plan.ways)
            if (w.Distance(at) < w.wide * 0.5f + WayRoom + reach) return false;
        foreach (var path in site.keptWays)
            for (int i = 1; i < path.Length; i++)
                if (HomeWay.Segment(at, path[i - 1], path[i]) < 1.2f + reach) return false;
        foreach (var h in plan.huts)
        {
            if (h.Outside(at) < HutRoom + reach) return false;
            if (h.form != HomeForm.Shed && HomeHouseholds.Keep(h, at) < reach) return false;
            if (h.raise == HomeRaise.Stilts && HomeWay.Segment(at, h.Door, h.stepFoot) < 0.7f + reach) return false;
        }
        foreach (var p in plan.pieces)
            if (p.Outside(at) < Mathf.Max(p.keep, Room) + reach) return false;
        foreach (var s in plan.shore)
            if (s.Outside(at) < Room + reach) return false;
        foreach (var t in plan.things)
            if (!t.inside && t.Past(at) < Room + reach) return false;
        foreach (var p in plan.pads)
            if (p.pad.Outside(at) < 1f + reach) return false;
        foreach (var p in site.washUp)
            if ((p - at).magnitude < WashUpRoom + reach) return false;
        foreach (var p in stands)
            if ((new Vector2(p.x, p.z) - at).sqrMagnitude < (Room + reach) * (Room + reach)) return false;
        return true;
    }

    const float HutRoom = 0.8f;

    public static List<Vector3> Stands(HomeVillagePlan plan)
    {
        var stands = new List<Vector3>();
        if (!plan.layout.made) return stands;
        void Point(Vector3 p)
        {
            var flat = new Vector2(p.x, p.z);
            bool near = (flat - plan.site.middle).magnitude < FireWithin + 1.5f || (flat - plan.site.dockFrom).magnitude < BeachWithin + 1.5f;
            if (!near) return;
            float up = p.y - plan.Ground(flat);
            if (up > 0.1f && up < 1.9f) stands.Add(p);
        }
        foreach (var (recipe, corner, turn) in HomeVillageWorks.Of(plan))
        {
            var by = Quaternion.Euler(0f, turn, 0f);
            foreach (var s in recipe.near)
            {
                int nx = Fine(s.size.x), ny = Fine(s.size.y), nz = Fine(s.size.z);
                for (int i = 0; i <= nx; i++)
                    for (int j = 0; j <= ny; j++)
                        for (int k = 0; k <= nz; k++)
                            Point(corner + by * (s.at + s.turn * new Vector3((i / (float)nx - 0.5f) * s.size.x, (j / (float)ny - 0.5f) * s.size.y, (k / (float)nz - 0.5f) * s.size.z)));
            }
            foreach (var g in recipe.grown)
                if (g.shown != GrownShown.Plain)
                    foreach (var v in g.vertices) Point(corner + by * v);
        }
        return stands;
    }

    static int Fine(float size) => Mathf.Clamp(Mathf.CeilToInt(size / 0.3f), 1, 40);

    static readonly (float out_, float up)[] Rings = { (0.94f, 0f), (1f, 0.5f), (0.98f, 0.78f), (0.9f, 0.96f), (0.72f, 1f), (0f, 1f) };

    public static void Make(KitRecipe r, SeatStone s)
    {
        const int sides = 12;
        var turn = Quaternion.Euler(0f, s.facing, 0f);
        r.Begin(KitPart.Footing, CityLooks.Stone);
        new Grown(r).Sheet(sides, Rings.Length - 1, (i, j) =>
        {
            float a = i * 2f * Mathf.PI / sides, ragged = 1f - 0.12f * (0.5f + 0.5f * KitNoise.Hash(s.number, i, 6393));
            var (reach, up) = Rings[j];
            return s.top + turn * new Vector3(Mathf.Cos(a) * s.across * reach * ragged, -s.foot * (1f - up), Mathf.Sin(a) * s.along * reach * ragged);
        }, (_, _) => CityLooks.Stone, true);
    }
}
