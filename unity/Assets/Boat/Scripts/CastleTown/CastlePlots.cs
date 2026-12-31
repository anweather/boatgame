using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Lays the castle town's buildings (#1824): the great ones where they have a reason to stand, then rows along the main street, the squares and the side streets, then the small houses whose doors open on the alleys. A house over an alley's mouth has a passage through it.
public sealed class CastlePlots
{
    const float FromWall = 5.6f, FromStream = 3.6f;

    readonly CastlePlan plan;
    readonly List<(Vector2 a, Vector2 b)> sides = new();
    int count;

    public CastlePlots(CastlePlan plan) => this.plan = plan;

    float Dice(int which) => Seeded.Unit(plan.recipe.seed, count, which);

    public void Lay()
    {
        Great();
        foreach (var way in plan.ways.Where(w => w.main)) Row(way);
        foreach (var square in plan.squares.Where(s => s.name != "the crossroads")) Around(square);
        foreach (var way in plan.ways.Where(w => !w.main && !w.alley && !w.track)) Row(way);
        foreach (var way in plan.ways.Where(w => w.alley)) Row(way);
        Outside();
        Shared();
    }

    void Put(CastlePlan.Use use, float x, float y, Vector2 facing, float wide, float deep, int homes = 0)
    {
        count++;
        Add(new CastlePlan.Plot { use = use, at = new Vector2(x, y), facing = facing.normalized, wide = wide, deep = deep, homes = homes });
    }

    void Add(CastlePlan.Plot p)
    {
        p.seed = plan.recipe.seed * 1000 + count;
        float front = plan.ground.High(p.Front + p.facing * 0.8f);
        p.floor = front + 0.16f;
        plan.plots.Add(p);
    }

    void Great()
    {
        Put(CastlePlan.Use.Church, 46f, -86f, Vector2.right, 15f, 38f);
        Put(CastlePlan.Use.Guildhall, 84f, -60.5f, new Vector2(0f, -1f), 19f, 11f, 1);
        Put(CastlePlan.Use.Market, 166f, 26.5f, new Vector2(0f, -1f), 17f, 9f);
        Put(CastlePlan.Use.Inn, 191f, 38f, new Vector2(-0.35f, -1f), 15f, 10f, 2);
        Put(CastlePlan.Use.Mill, 222f, 85.5f, new Vector2(-0.5f, -0.87f), 10f, 9f, 1);
        Put(CastlePlan.Use.Smithy, 124f, 78.5f, new Vector2(0.3f, -1f), 12f, 9f, 1);
        Put(CastlePlan.Use.Customs, 466f, -1f, new Vector2(0f, -1f), 13f, 10f, 1);
        Put(CastlePlan.Use.Warehouse, 474f, -45f, Vector2.right, 20f, 13f);
        Put(CastlePlan.Use.Warehouse, 473f, -70f, Vector2.right, 20f, 12f);
        Put(CastlePlan.Use.Inn, 430f, -78f, Vector2.right, 15f, 10f, 2);
    }

    void Row(CastlePlan.Way way)
    {
        for (int side = -1; side <= 1; side += 2)
        {
            foreach (float at in Mouths(way, side)) Try(way, side, at, 8.4f, true);
            for (float t = way.alley ? 1f : 2f; t < way.line.Length - 2f;)
            {
                float wide = Width(way, t);
                if (Dice(5) < Garden(way, t))
                {
                    t += wide;
                    continue;
                }
                float laid = Try(way, side, t + wide * 0.5f, wide, false);
                if (laid <= 0f && !Noble(way.line.At(t))) laid = Try(way, side, t + 3f, 6f, false);
                t += laid > 0f ? laid + (Seeded.Unit(plan.recipe.seed, count, 77) < 0.05f ? 0.9f : 0.02f) : 0.8f;
            }
        }
    }

    public static bool Core(Vector2 p) => p.x > -14f && p.x < 262f && Mathf.Abs(p.y) < 82f;

    static bool Noble(Vector2 p) => p.x < -6f;
    static bool Dock(Vector2 p) => p.x > 345f;

    float Garden(CastlePlan.Way way, float t) => way.main ? 0f : way.alley ? Core(way.line.At(t)) ? 0.5f : 0.93f : Noble(way.line.At(t)) ? 0.2f : Dock(way.line.At(t)) ? 0.15f : 0.12f;

    float Width(CastlePlan.Way way, float t)
    {
        count++;
        Vector2 at = way.line.At(t);
        if (Dock(at)) return 13f + 6f * Dice(1);
        if (Noble(at)) return way.alley ? 6.5f + 1.5f * Dice(1) : 14f + 4f * Dice(1);
        return way.main ? 8.2f + 2.4f * Dice(1) : way.alley ? 6.4f + 2f * Dice(1) : 8.4f + 3f * Dice(1);
    }

    IEnumerable<float> Mouths(CastlePlan.Way way, int side)
    {
        foreach (var alley in plan.ways.Where(w => w.alley && w != way))
            foreach (float metres in new[] { 0f, alley.line.Length })
            {
                Vector2 end = alley.line.At(metres), back = alley.line.At(metres > 0f ? metres - 12f : 12f);
                if (way.line.Off(end, out float t, out _) > way.half + 1.5f) continue;
                Vector2 left = CastleLine.Left(way.line.WayAbout(t, 3f));
                float across = Vector2.Dot(back - end, left) * side;
                if (across > 8f) yield return t + Vector2.Dot(back - end, way.line.WayAbout(t, 3f)) * ((way.half + 5f) / across);
            }
    }

    float Try(CastlePlan.Way way, int side, float t, float wide, bool mouth)
    {
        if (t < 1f || t > way.line.Length - 1f) return 0f;
        Vector2 run = way.line.WayAbout(t, wide * 0.5f), outward = CastleLine.Left(run) * side, on = way.line.At(t);
        float deep = Noble(on) && !way.alley ? 15f + 4f * Dice(2) : Dock(on) ? 10f + 2f * Dice(2) : way.alley ? 6.4f + 1.6f * Dice(2) : 9.6f + 2.4f * Dice(2);
        for (int shrink = 0; shrink < (mouth ? 1 : 3); shrink++, deep *= 0.82f)
        {
            float back = Mathf.Max(way.line.Off(on + run * (wide * 0.5f)), way.line.Off(on - run * (wide * 0.5f)));
            var p = new CastlePlan.Plot { at = on + outward * (way.half + 0.35f + back * 0.6f + deep * 0.5f), facing = -outward, wide = wide, deep = deep, on = way };
            p.use = UseOf(p, way);
            if (!Fits(p, mouth)) continue;
            p.homes = p.use switch { CastlePlan.Use.Warehouse or CastlePlan.Use.NetLoft => 0, _ => 1 };
            count++;
            Add(p);
            return wide;
        }
        return 0f;
    }

    CastlePlan.Use UseOf(CastlePlan.Plot p, CastlePlan.Way way)
    {
        if (Dock(p.at)) return way.main || p.at.y > 0f ? Dice(3) < 0.55f ? CastlePlan.Use.NetLoft : CastlePlan.Use.Warehouse : CastlePlan.Use.Cottage;
        if (way.alley) return CastlePlan.Use.Cottage;
        if (Noble(p.at)) return CastlePlan.Use.Noble;
        return way.main || Dice(3) < 0.3f ? CastlePlan.Use.Shop : CastlePlan.Use.House;
    }

    void Around(CastlePlan.Square square)
    {
        for (int k = 0; k < square.ring.Length; k++)
        {
            Vector2 a = square.ring[k], b = square.ring[(k + 1) % square.ring.Length], run = (b - a).normalized, outward = CastleLine.Left(run);
            if (CastleLine.Holds(square.ring, (a + b) * 0.5f + outward)) outward = -outward;
            float length = (b - a).magnitude;
            for (float t = 0.3f; t < length - 5f;)
            {
                count++;
                float wide = 7.4f + 2.2f * Dice(1), deep = 9.6f + 2f * Dice(2);
                var p = new CastlePlan.Plot { use = CastlePlan.Use.Shop, at = a + run * (t + wide * 0.5f) + outward * (deep * 0.5f + 0.3f), facing = -outward, wide = wide, deep = deep, homes = 1 };
                bool laid = Fits(p, false);
                if (laid) Add(p);
                t += laid ? wide + 0.02f : 0.8f;
            }
        }
    }

    bool Fits(CastlePlan.Plot p, bool mustPass)
    {
        bool dock = Dock(p.at);
        if (!dock && !plan.InTown(p.at)) return false;
        foreach (var other in plan.plots)
            if (p.Meets(other, -0.02f)) return false;
        foreach (Vector2 e in p.Edge())
        {
            if (dock ? !Docked(e) : !plan.InTown(e) || plan.townWall.Off(e) < FromWall || plan.holdWall.Off(e) < plan.recipe.castle.ditch + 8f) return false;
            if (plan.land.stream.Off(e) < FromStream) return false;
            foreach (var s in plan.squares)
                if (CastleLine.Holds(s.ring, e)) return false;
        }
        if (Buried(p, true) > (p.on != null && p.on.alley ? 0.75f : 1.5f) || Buried(p, false) > (p.on != null && p.on.alley ? 1.6f : 3.1f)) return false;
        p.passage = null;
        foreach (var way in plan.ways)
        {
            float least = p.Edge().Min(e => way.line.Off(e));
            bool through = least >= way.half + 0.1f && !way.line.points.Any(q => p.Holds(q));
            if (through) continue;
            if (!way.alley || p.on != null && p.on.alley || p.use == CastlePlan.Use.Noble || p.deep > 13f) return false;
            if (p.passage != null || Through(p, way) is not { } at) return false;
            p.passage = at;
        }
        return !mustPass || p.passage != null;
    }

    float Buried(CastlePlan.Plot p, bool front)
    {
        float floor = plan.ground.High(p.Front + p.facing * 0.8f) + 0.16f, most = 0f;
        foreach (Vector2 e in p.Edge(0.4f))
            if (Vector2.Dot(e - p.at, p.facing) > 0f == front) most = Mathf.Max(most, plan.ground.High(e) - floor);
        return most;
    }

    static float? Through(CastlePlan.Plot p, CastlePlan.Way way)
    {
        float? front = null, back = null;
        for (int k = 0; k + 1 < way.line.points.Length; k++)
        {
            Vector2 a = way.line.points[k] - p.at, b = way.line.points[k + 1] - p.at;
            float ua = Vector2.Dot(a, p.Side), va = Vector2.Dot(a, p.facing), ub = Vector2.Dot(b, p.Side), vb = Vector2.Dot(b, p.facing);
            foreach (float line in new[] { p.deep * 0.5f, -p.deep * 0.5f })
            {
                if (va > line == vb > line) continue;
                float u = Mathf.Lerp(ua, ub, (line - va) / (vb - va));
                if (Mathf.Abs(u) > p.wide * 0.5f + 1.3f) continue;
                if (line > 0f) front = u;
                else back = u;
            }
        }
        if (front is not { } f || back is not { } r || Mathf.Abs(f - r) > 2.2f) return null;
        float at = (f + r) * 0.5f;
        return Mathf.Abs(at) < p.wide * 0.5f - 1.75f ? at : null;
    }

    bool Docked(Vector2 p)
    {
        var b = plan.recipe.docks.basin;
        bool basin = p.x > b[0] - 5f && p.y > b[1] - 5f && p.y < b[3] + 3.5f;
        return p.x < 484f && !basin && plan.townWall.Off(p) > 26f && plan.land.Inland(p) > 5f && new CastleLine(CastleLine.Pairs(plan.recipe.docks.wall)).Off(p) > 3.5f && new CastleLine(CastleLine.Pairs(plan.recipe.docks.south)).Off(p) > 3.5f && Mathf.Abs(p.y) < 106f;
    }

    void Outside()
    {
        foreach (var (x, y, turn) in new[] { (408f, -136f, 0.2f), (428f, -164f, 3.4f), (396f, -160f, 1.1f), (376f, -138f, 5.2f), (112f, -222f, 1.7f), (76f, -238f, 4.4f), (132f, -262f, 2.6f), (108f, 222f, 0.6f) })
            Put(CastlePlan.Use.Poor, x, y, new Vector2(Mathf.Sin(turn), Mathf.Cos(turn)), 6f, 5f, 1);
    }

    void Shared()
    {
        void Trade(CastlePlan.Use use, Vector2 by)
        {
            var one = plan.plots.Where(p => p.use is CastlePlan.Use.Shop or CastlePlan.Use.House && p.passage == null).OrderBy(p => (p.at - by).sqrMagnitude).First();
            one.use = use;
            one.homes = 1;
        }
        Trade(CastlePlan.Use.Bakery, new Vector2(146f, -74f));
        Trade(CastlePlan.Use.Cooper, new Vector2(150f, 90f));
        Trade(CastlePlan.Use.Tannery, new Vector2(262f, 72f));
    }
}
