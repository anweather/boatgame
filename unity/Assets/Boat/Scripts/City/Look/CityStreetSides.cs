using System.Collections.Generic;
using UnityEngine;

// The sides of a great city's streets fronted (C51): along each, wherever no building or made thing stands at its edge, the city's own front pieces laid end to end just off it, their backs to it, when the stretch lies between two buildings no more than RowGap apart, along a street of houses or along a major road; the quay's kerb inside a major road's edge that falls to the water; never on another street or within Clear of it, in the market, on taken ground or under the sea's line; a lane through empty ground, with no plot within PlotWithin, left bare (C54). Which street and which plot is near is asked by cells (C68).
public sealed class CityStreetSides
{
    const float Step = 1f, Off = 0.4f, Apart = 0.25f, RowGap = 30f, Clear = 1.5f, MarketOff = 4f;
    const int RowLook = 3;

    public const float PlotWithin = 15f, PlotCell = 16f;
    public int unplotted;
    readonly Dictionary<long, List<(Vector2 mid, Vector2 front, float wide, float deep)>> plots = new();

    readonly CityPieces on;
    readonly CityPlan plan;
    readonly CityBlocks blocks;
    readonly System.Func<Vector2, float> ground;
    readonly float sea;
    readonly KitType[] kinds;
    readonly List<(Vector2 mid, Vector2 front, float wide, float deep)> built;

    public CityStreetSides(CityPieces on)
    {
        this.on = on;
        (plan, blocks, ground, sea, kinds) = (on.plan, on.blocks, on.ground, on.sea, on.kinds);
        built = new List<(Vector2 mid, Vector2 front, float wide, float deep)>(blocks.made);
    }

    public void Plots()
    {
        void Add(Vector2 at, Vector2 front, float w, float d)
        {
            var k = (at, front.sqrMagnitude > 1e-6f ? front.normalized : Vector2.up, w, d);
            float r = (w + d) * 0.5f + PlotWithin;
            for (int x = Mathf.FloorToInt((at.x - r) / PlotCell); x <= Mathf.FloorToInt((at.x + r) / PlotCell); x++)
                for (int y = Mathf.FloorToInt((at.y - r) / PlotCell); y <= Mathf.FloorToInt((at.y + r) / PlotCell); y++)
                {
                    if (!plots.TryGetValue(CityTaken.Key(x, y), out var list)) plots[CityTaken.Key(x, y)] = list = new();
                    list.Add(k);
                }
        }
        foreach (var pl in plan.plots) Add(pl.at, pl.front, pl.width, pl.depth);
        foreach (var o in plan.open) Add(o.at, o.front, o.width, o.depth);
        foreach (var a in plan.areas) if (a.kind == CityOpen.Green) Add(a.at, a.front, a.width, a.depth);
    }

    public void Lay()
    {
        StreetCells();
        foreach (var s in plan.streets)
            for (int sd = -1; sd <= 1; sd += 2) Side(s, sd);
    }

    bool Plotted(Vector2 at)
    {
        if (plots.TryGetValue(CityTaken.Key(Mathf.FloorToInt(at.x / PlotCell), Mathf.FloorToInt(at.y / PlotCell)), out var list))
            foreach (var k in list)
                if (CityBlocks.Distance(k, at) <= PlotWithin) return true;
        unplotted++;
        return false;
    }

    bool Housed(Vector2 edge, Vector2 m, Vector2 outward)
    {
        foreach (var k in built)
        {
            float reach = (k.wide + k.deep) * 0.5f + CityFronted.FrontedWithin;
            if ((k.mid - edge).sqrMagnitude > reach * reach) continue;
            if (Vector2.Dot(k.mid - m, outward) <= 0f) continue;
            if (CityBlocks.Distance(k, edge) <= CityFronted.FrontedWithin) return true;
        }
        return false;
    }

    bool Free(CityStreet own, Vector2 near, Vector2 spot)
    {
        if (ground(near) < sea + CityFronts.OnLand || ground(spot) < sea + CityFronts.OnLand) return false;
        if (plan.marketRadius > 0f && (spot - plan.market).magnitude < plan.marketRadius + MarketOff) return false;
        if (on.taken.Near(spot, CityFronts.Taken)) return false;
        if (Crosses(own, spot) || Crosses(own, near)) return false;
        return true;
    }

    public const float StreetCell = 32f;

    readonly Dictionary<long, List<(CityStreet street, Vector2 a, Vector2 ab, float within)>> streetCells = new();

    void StreetCells()
    {
        streetCells.Clear();
        foreach (var s in plan.streets)
        {
            var pts = s.way.points;
            float r = s.way.halfWidth + Clear;
            for (int k = 1; k < pts.Count; k++)
            {
                var a = new Vector2(pts[k - 1].x, pts[k - 1].z);
                var b = new Vector2(pts[k].x, pts[k].z);
                for (int x = Mathf.FloorToInt((Mathf.Min(a.x, b.x) - r) / StreetCell); x <= Mathf.FloorToInt((Mathf.Max(a.x, b.x) + r) / StreetCell); x++)
                    for (int y = Mathf.FloorToInt((Mathf.Min(a.y, b.y) - r) / StreetCell); y <= Mathf.FloorToInt((Mathf.Max(a.y, b.y) + r) / StreetCell); y++)
                    {
                        if (!streetCells.TryGetValue(CityTaken.Key(x, y), out var list)) streetCells[CityTaken.Key(x, y)] = list = new();
                        list.Add((s, a, b - a, r));
                    }
            }
        }
    }

    bool Crosses(CityStreet own, Vector2 p)
    {
        if (!streetCells.TryGetValue(CityTaken.Key(Mathf.FloorToInt(p.x / StreetCell), Mathf.FloorToInt(p.y / StreetCell)), out var list)) return false;
        foreach (var (street, a, ab, within) in list)
        {
            if (street == own) continue;
            float t = ab.sqrMagnitude > 1e-6f ? Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude) : 0f;
            if (Mathf.Sqrt((a + ab * t - p).sqrMagnitude) < within) return true;
        }
        return false;
    }

    void Side(CityStreet s, int sd)
    {
        var line = new List<Vector2>();
        foreach (var q in s.way.points) line.Add(new Vector2(q.x, q.z));
        var along = new List<float> { 0f };
        for (int i = 1; i < line.Count; i++) along.Add(along[i - 1] + (line[i] - line[i - 1]).magnitude);
        float length = along[along.Count - 1];
        int n = Mathf.FloorToInt(length / Step);
        if (n < 2) return;
        bool houses = CityFronted.HousesOn(plan, s) >= CityFronted.HouseLaneHouses;
        var free = new bool[n];
        var housed = new bool[n];
        var water = new bool[n];
        for (int i = 0; i < n; i++)
        {
            CityFronts.At(line, along, (i + 0.5f) * Step, out var m, out var dir);
            var outward = new Vector2(-dir.y, dir.x) * sd;
            var edge = m + outward * s.way.halfWidth;
            housed[i] = Housed(edge, m, outward);
            free[i] = Free(s, edge + outward * Off, edge + outward * (Off + 0.8f)) && (s.rank == RoadRank.Major || Plotted(edge + outward * Off));
            var inside = edge - outward * CityFronts.KerbIn;
            water[i] = s.rank == RoadRank.Major && !housed[i] && ground(edge + outward * (Off + 0.8f)) < sea + CityFronts.OnLand && ground(inside) >= sea + CityFronts.OnLand && !on.taken.Near(inside, CityFronts.Taken) && (plan.marketRadius <= 0f || (inside - plan.market).magnitude > plan.marketRadius + MarketOff);
        }
        Kerbs(s, sd, line, along, water);
        Rows(s, sd, line, along, free, housed, houses);
    }

    void Kerbs(CityStreet s, int sd, List<Vector2> line, List<float> along, bool[] water)
    {
        int n = water.Length;
        for (int a = 0; a < n;)
        {
            if (!water[a]) { a++; continue; }
            int b = a;
            while (b < n && water[b]) b++;
            for (float t = a * Step + Apart; t + CityFronts.Shortest < b * Step; t += CityFronts.KerbLong + CityFronts.KerbGap)
            {
                float len = Mathf.Min(CityFronts.KerbLong, b * Step - t);
                CityFronts.At(line, along, t, out var ka, out var da);
                CityFronts.At(line, along, t + len, out var kb, out var db);
                var pa = ka + new Vector2(-da.y, da.x) * (sd * (s.way.halfWidth - CityFronts.KerbIn));
                var pb = kb + new Vector2(-db.y, db.x) * (sd * (s.way.halfWidth - CityFronts.KerbIn));
                var kerb = on.Kind("quay kerb");
                if (kerb != null) on.Place(kerb, pa, pb, (new Vector2(da.y, -da.x) + new Vector2(db.y, -db.x)) * sd, float.NaN, CityPieces.SeedAt(CityFronts.SeedFrom, pa));
            }
            a = b;
        }
    }

    void Rows(CityStreet s, int sd, List<Vector2> line, List<float> along, bool[] free, bool[] housed, bool houses)
    {
        int n = free.Length;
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
            if (row || s.rank == RoadRank.Major) Fill(s, sd, line, along, a * Step, b * Step, row);
            a = b;
        }
    }

    KitType Pick(bool row, float u)
    {
        string want = row ? (u < 0.55f ? "rib fence" : u < 0.75f ? "yard wall" : u < 0.9f ? "drying line" : "midden") : (u < 0.5f ? "kelp rack" : u < 0.8f ? "rib fence" : "yard wall");
        foreach (var k in kinds) if (k.name == want) return k;
        return kinds[0];
    }

    void Fill(CityStreet s, int sd, List<Vector2> line, List<float> along, float t0, float t1, bool row)
    {
        float t = t0 + Apart;
        int k = 0;
        while (t1 - t >= CityFronts.Shortest)
        {
            CityFronts.At(line, along, t, out var p0, out _);
            int seed = Mathf.FloorToInt(Seeded.Unit(CityFronts.SeedFrom, Mathf.RoundToInt(p0.x * 4f), Mathf.RoundToInt(p0.y * 4f) + sd) * 1e6f);
            var kind = Pick(row, Seeded.Unit(seed, CityFronts.SeedFrom + k++));
            bool stretches = kind.name == "rib fence" || kind.name == "yard wall";
            float want = stretches ? Mathf.Lerp(3f, 6f, Seeded.Unit(seed, CityFronts.SeedFrom + 50)) : kind.frontage;
            float len = Mathf.Min(want, t1 - Apart - t);
            if (len < kind.frontage * 0.8f && !stretches)
            {
                kind = Pick(true, 0f);
                len = Mathf.Min(t1 - Apart - t, 6f);
            }
            if (len < CityFronts.Shortest) break;
            CityFronts.At(line, along, t, out var a, out var da);
            CityFronts.At(line, along, t + len, out var b, out var db);
            var outA = new Vector2(-da.y, da.x) * sd;
            var outB = new Vector2(-db.y, db.x) * sd;
            var pa = a + outA * (s.way.halfWidth + Off);
            var pb = b + outB * (s.way.halfWidth + Off);
            var chord = pb - pa;
            float run = chord.magnitude;
            if (run < CityFronts.Shortest) { t += len + Apart; continue; }
            var dir = chord / run;
            var front = new Vector2(dir.y, -dir.x);
            if (Vector2.Dot(front, (outA + outB) * 0.5f) > 0f) front = -front;
            var side = new Vector2(front.y, -front.x);
            var corner = Vector2.Dot(-side, dir) > 0f ? pa : pb;
            var recipe = KitBuildings.Front(on.city, kind, run, seed);
            if (recipe == null) break;
            var mid = corner - side * (run * 0.5f) - front * (kind.depth * 0.5f);
            var at = new Vector3(corner.x, ground(mid), corner.y);
            blocks.kits.Add(new CityBlocks.Laid(recipe, at, CityBlocks.Facing(front), false));
            blocks.Made(recipe, at, front, false);
            on.taken.Put(blocks.made[blocks.made.Count - 1]);
            blocks.carried += KitOnGround.CarryDown(recipe, at, front, false, ground);
            on.Counted(kind, run);
            t += len + Apart;
        }
    }
}
