using System.Collections.Generic;
using UnityEngine;

// A city's streets fronted (C51, the curator from the bone city's pictures: "a camp on a lawn"): along each side of every street, wherever no building or made thing stands at its edge, the city's own front pieces (KitBuildings.Fronts: the bone city's rib fence, yard wall, drying line, midden and kelp rack) are laid end to end just off the edge, their backs to it, when the stretch lies between two buildings on that side no more than RowGap apart (a house row), along a street with HouseLaneHouses houses or more on it (both sides: the row's yards and the backs of the next row's, the plan's houses standing on one side of each rib) or along a major road (the guide: "kelp racks hang everywhere"); never on another street or within Clear of it, before a door (DoorWay out from it, DoorBeside either side), on a plot that has no building (an open plot's), in the market and MarketOff round it, on a plan's street thing, or where the ground is under the sea's line and OnLand; each piece on the ground at its middle and carried down (CityBlocks.CarryDown), drawn with the buildings from their recipes and counted in CityBlocks.made, so the fronted share counts it. Plain; the scene lays it.
public sealed class CityFronts
{
    public const float Step = 1f, Off = 0.4f, Apart = 0.25f, RowGap = 30f, Clear = 1.5f, OnLand = 0.3f, MarketOff = 4f, Taken = 0.6f, DoorWay = 4f, DoorBeside = 0.6f, Cell = 8f, Shortest = 1.2f;
    public const int SeedFrom = 141, RowLook = 3;

    public readonly SortedDictionary<string, float> metres = new();
    public int pieces;

    readonly Dictionary<long, List<(Vector2 mid, Vector2 front, float wide, float deep)>> grid = new();

    static long Key(int x, int y) => ((long)x << 32) ^ (uint)y;

    void Put((Vector2 mid, Vector2 front, float wide, float deep) k)
    {
        float r = (k.wide + k.deep) * 0.5f;
        for (int x = Mathf.FloorToInt((k.mid.x - r) / Cell); x <= Mathf.FloorToInt((k.mid.x + r) / Cell); x++)
            for (int y = Mathf.FloorToInt((k.mid.y - r) / Cell); y <= Mathf.FloorToInt((k.mid.y + r) / Cell); y++)
            {
                if (!grid.TryGetValue(Key(x, y), out var list)) grid[Key(x, y)] = list = new();
                list.Add(k);
            }
    }

    bool Near(Vector2 at, float within)
    {
        for (int x = Mathf.FloorToInt((at.x - within) / Cell); x <= Mathf.FloorToInt((at.x + within) / Cell); x++)
            for (int y = Mathf.FloorToInt((at.y - within) / Cell); y <= Mathf.FloorToInt((at.y + within) / Cell); y++)
                if (grid.TryGetValue(Key(x, y), out var list))
                    foreach (var k in list)
                        if (CityBlocks.Distance(k, at) <= within) return true;
        return false;
    }

    public void Lay(CityPlan plan, CityBlocks blocks, System.Func<Vector2, float> ground, float sea)
    {
        string city = CityThemes.KitOf(plan.theme).id;
        var kinds = KitBuildings.Fronts(city);
        if (kinds.Length == 0) return;
        var built = new List<(Vector2 mid, Vector2 front, float wide, float deep)>(blocks.made);
        foreach (var k in blocks.made) Put(k);
        foreach (var pl in plan.plots) if (!CityBlocks.Drawn(pl)) Put((pl.at, pl.front.sqrMagnitude > 1e-6f ? pl.front.normalized : Vector2.up, pl.width, pl.depth));
        foreach (var k in blocks.kits)
        {
            var fwd = k.turn * Vector3.forward;
            var front = new Vector2(-fwd.x, -fwd.z);
            foreach (var d in k.recipe.doors)
            {
                var door = CityBlocks.Placed(k.recipe, k.corner, front, k.mirrored, d.at.x, d.at.z);
                Put((door + front * (DoorWay * 0.5f), front, d.wide + DoorBeside * 2f, DoorWay));
            }
        }
        foreach (var t in plan.furniture) Put((t.at, Vector2.up, 0.1f, 0.1f));
        foreach (var s in plan.streets)
            for (int sd = -1; sd <= 1; sd += 2)
                Side(plan, blocks, ground, sea, s, sd, built, kinds, city);
    }

    bool Housed(List<(Vector2 mid, Vector2 front, float wide, float deep)> built, Vector2 edge, Vector2 m, Vector2 outward)
    {
        foreach (var k in built)
        {
            float reach = (k.wide + k.deep) * 0.5f + CityBlocks.FrontedWithin;
            if ((k.mid - edge).sqrMagnitude > reach * reach) continue;
            if (Vector2.Dot(k.mid - m, outward) <= 0f) continue;
            if (CityBlocks.Distance(k, edge) <= CityBlocks.FrontedWithin) return true;
        }
        return false;
    }

    bool Free(CityPlan plan, CityStreet own, System.Func<Vector2, float> ground, float sea, Vector2 near, Vector2 spot)
    {
        if (ground(near) < sea + OnLand || ground(spot) < sea + OnLand) return false;
        if (plan.marketRadius > 0f && (spot - plan.market).magnitude < plan.marketRadius + MarketOff) return false;
        if (Near(spot, Taken)) return false;
        foreach (var s in plan.streets)
        {
            if (s == own) continue;
            if (s.way.Nearest(spot, out _) < s.way.halfWidth + Clear || s.way.Nearest(near, out _) < s.way.halfWidth + Clear) return false;
        }
        return true;
    }

    void Side(CityPlan plan, CityBlocks blocks, System.Func<Vector2, float> ground, float sea, CityStreet s, int sd, List<(Vector2 mid, Vector2 front, float wide, float deep)> built, KitType[] kinds, string city)
    {
        var line = new List<Vector2>();
        foreach (var q in s.way.points) line.Add(new Vector2(q.x, q.z));
        var along = new List<float> { 0f };
        for (int i = 1; i < line.Count; i++) along.Add(along[i - 1] + (line[i] - line[i - 1]).magnitude);
        float length = along[along.Count - 1];
        int n = Mathf.FloorToInt(length / Step);
        if (n < 2) return;
        bool houses = CityBlocks.HousesOn(plan, s) >= CityBlocks.HouseLaneHouses;
        var free = new bool[n];
        var housed = new bool[n];
        for (int i = 0; i < n; i++)
        {
            At(line, along, (i + 0.5f) * Step, out var m, out var dir);
            var outward = new Vector2(-dir.y, dir.x) * sd;
            var edge = m + outward * s.way.halfWidth;
            housed[i] = Housed(built, edge, m, outward);
            free[i] = Free(plan, s, ground, sea, edge + outward * Off, edge + outward * (Off + 0.8f));
        }
        int a = 0;
        while (a < n)
        {
            if (!free[a]) { a++; continue; }
            int b = a;
            while (b < n && free[b]) b++;
            bool before = false, after = false;
            for (int k = 1; k <= RowLook; k++)
            {
                before |= a - k >= 0 && housed[a - k];
                after |= b + k - 1 < n && housed[b + k - 1];
            }
            bool row = before && after && (b - a) * Step <= RowGap || houses;
            if (row || s.rank == RoadRank.Major) Fill(blocks, ground, s, sd, line, along, a * Step, b * Step, row, kinds, city);
            a = b;
        }
    }

    static void At(List<Vector2> line, List<float> along, float t, out Vector2 at, out Vector2 dir)
    {
        int i = 0;
        while (i + 2 < line.Count && along[i + 1] < t) i++;
        float seg = Mathf.Max(1e-4f, along[i + 1] - along[i]);
        dir = (line[i + 1] - line[i]) / seg;
        at = line[i] + dir * (t - along[i]);
    }

    KitType Pick(KitType[] kinds, bool row, float u)
    {
        string want = row ? (u < 0.55f ? "rib fence" : u < 0.75f ? "yard wall" : u < 0.9f ? "drying line" : "midden") : (u < 0.5f ? "kelp rack" : u < 0.8f ? "rib fence" : "yard wall");
        foreach (var k in kinds) if (k.name == want) return k;
        return kinds[0];
    }

    void Fill(CityBlocks blocks, System.Func<Vector2, float> ground, CityStreet s, int sd, List<Vector2> line, List<float> along, float t0, float t1, bool row, KitType[] kinds, string city)
    {
        float t = t0 + Apart;
        int k = 0;
        while (t1 - t >= Shortest)
        {
            At(line, along, t, out var p0, out _);
            int seed = Mathf.FloorToInt(Seeded.Unit(SeedFrom, Mathf.RoundToInt(p0.x * 4f), Mathf.RoundToInt(p0.y * 4f) + sd) * 1e6f);
            var kind = Pick(kinds, row, Seeded.Unit(seed, SeedFrom + k++));
            bool stretches = kind.name == "rib fence" || kind.name == "yard wall";
            float want = stretches ? Mathf.Lerp(3f, 6f, Seeded.Unit(seed, SeedFrom + 50)) : kind.frontage;
            float len = Mathf.Min(want, t1 - Apart - t);
            if (len < kind.frontage * 0.8f && !stretches)
            {
                kind = Pick(kinds, true, 0f);
                len = Mathf.Min(t1 - Apart - t, 6f);
            }
            if (len < Shortest) break;
            At(line, along, t, out var a, out var da);
            At(line, along, t + len, out var b, out var db);
            var outA = new Vector2(-da.y, da.x) * sd;
            var outB = new Vector2(-db.y, db.x) * sd;
            var pa = a + outA * (s.way.halfWidth + Off);
            var pb = b + outB * (s.way.halfWidth + Off);
            var chord = pb - pa;
            float run = chord.magnitude;
            if (run < Shortest) { t += len + Apart; continue; }
            var dir = chord / run;
            var front = new Vector2(dir.y, -dir.x);
            if (Vector2.Dot(front, (outA + outB) * 0.5f) > 0f) front = -front;
            var side = new Vector2(front.y, -front.x);
            var corner = Vector2.Dot(-side, dir) > 0f ? pa : pb;
            var recipe = KitBuildings.Front(city, kind, run, seed);
            if (recipe == null) break;
            var mid = corner - side * (run * 0.5f) - front * (kind.depth * 0.5f);
            var at = new Vector3(corner.x, ground(mid), corner.y);
            blocks.kits.Add(new CityBlocks.Laid(recipe, at, Quaternion.LookRotation(new Vector3(-front.x, 0f, -front.y)), false));
            blocks.Made(recipe, at, front, false);
            Put(blocks.made[blocks.made.Count - 1]);
            blocks.carried += CityBlocks.CarryDown(recipe, at, front, false, ground);
            metres.TryGetValue(kind.name, out float m);
            metres[kind.name] = m + run;
            pieces++;
            t += len + Apart;
        }
    }

    public string Said()
    {
        var sb = new System.Text.StringBuilder();
        foreach (var kv in metres) sb.Append(string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0} {1:0} m, ", kv.Key, kv.Value));
        return sb.Append(pieces).Append(" pieces").ToString();
    }
}
