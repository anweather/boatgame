using System.Collections.Generic;
using UnityEngine;

// Rivers, gorges, falls and the rope bridge over them (D35). A river runs from the island's high ground to the sea down the way water would (`Flood`: every cell drained to the sea, so it never sticks in a hollow; through a hill lake it runs in and leaves over the lake's lip, and a lake the river misses has a stream of its own, by the ground as it was where the sites have raised its way out, to the sea or into the water it meets, #1593), its bed cut a metre or so into the ground with gentle banks, never more than 4 m deep. A gorge is a river that falls: at its falls the bed drops three times as far as the ground falls between the lip and the bridge downstream, and below the falls the river runs in a gorge with walls five to one, so that from the bridge the falls' lip stands about 20 m above you and the pool twice as far below, the gorge between them laid straight (as a retreating falls cuts one) so the falls are in sight. The bridge spans the gorge rim to rim and leaves the ground under it alone.
public sealed class RiverPoint
{
    public Vector2 at;
    public float ground, bed, halfWidth, wall;
}

public sealed class GorgePlan
{
    public readonly List<RiverPoint> river = new();
    public int falls = -1, bridge = -1, walkFrom = -1;
    public Vector2 bridgeA, bridgeB, rimWalkFrom, lookout;
    public float deck, fallDrop, aboveDeck, belowDeck;

    public bool HasGorge => falls >= 0 && bridge >= 0;
}

public static class Gorge
{
    public const float StreamCut = 1.2f, StreamDeepest = 4f, StreamHalf = 2.5f, StreamBank = 0.6f, GorgeHalf = 5f, GorgeWall = 5f, BedFall = 0.03f;
    public const float BridgeFrom = 90f, BridgeTo = 170f, LeastAbove = 8f, FallTimes = 3f, LeastPool = 2f, RimOff = 4f, WalkLength = 140f, AimAbove = 20f, StraightCos = 0.9f;

    public static GorgePlan River(IslandShape shape, bool gorge) => River(shape, gorge, new Flood(shape.recipe.Reach, p => shape.Height(p)), new HashSet<HillLake>());

    public static GorgePlan River(IslandShape shape, bool gorge, Flood flood, HashSet<HillLake> emptied)
    {
        int source = -1;
        float best = float.MinValue;
        for (int c = 0; c < flood.ground.Length; c++)
            if (flood.ground[c] > best && flood.ground[c] > 0f)
            {
                best = flood.ground[c];
                source = c;
            }
        var plan = new GorgePlan();
        if (source < 0 || best < 12f) return plan;
        var course = new Course();
        Run(shape, flood, source, course, emptied);
        if (course.path.Count < 6) return plan;
        Bed(shape, plan, course);
        if (gorge) Fall(plan, shape, course.lastLip + 1);
        return plan;
    }

    public static GorgePlan Stream(IslandShape shape, HillLake lake, Flood flood, HashSet<HillLake> emptied)
    {
        var course = new Course();
        emptied.Add(lake);
        course.Over(lake, lake.lip);
        if (BackInto(shape, lake, flood, course.Last)) flood = new Flood(shape.recipe.Reach, shape.Natural);
        RiverPoint into = null;
        for (int c = flood.LowestRound(course.Last); c >= 0; c = flood.flow[c])
        {
            var p = flood.At(c);
            into = Joining(shape, p);
            if (into != null) break;
            course.Add(p);
            var next = shape.LakeOn(p);
            if (next != null && next != lake)
            {
                course.floors[course.floors.Count - 1] = next.surface;
                break;
            }
            if (flood.ground[c] <= 0f) break;
        }
        if (into != null) course.Add(into.at);
        var plan = new GorgePlan();
        Bed(shape, plan, course);
        if (into != null) plan.river[plan.river.Count - 1].bed = Mathf.Min(plan.river[plan.river.Count - 1].bed, into.bed);
        return plan;
    }

    static bool BackInto(IslandShape shape, HillLake lake, Flood flood, Vector2 from)
    {
        for (int c = flood.LowestRound(from); c >= 0; c = flood.flow[c])
            if (shape.LakeOn(flood.At(c)) == lake) return true;
        return false;
    }

    static RiverPoint Joining(IslandShape shape, Vector2 p)
    {
        RiverPoint near = null;
        foreach (var r in shape.rivers)
            foreach (var q in r.plan.river)
                if ((q.at - p).sqrMagnitude < Flood.Cell * Flood.Cell && (near == null || (q.at - p).sqrMagnitude < (near.at - p).sqrMagnitude)) near = q;
        return near;
    }

    sealed class Course
    {
        public List<Vector2> path = new();
        public readonly List<float> floors = new();
        public readonly HashSet<int> kept = new();
        public int lastLip = -1;

        public Vector2 Last => path[path.Count - 1];

        public void Add(Vector2 p)
        {
            path.Add(p);
            floors.Add(0f);
        }

        public void Over(HillLake lake, Vector2 from)
        {
            var way = lake.Course(from, out int over);
            for (int k = 0; k < way.Count; k++)
            {
                if (k <= over) kept.Add(path.Count);
                if (k == over) lastLip = path.Count;
                path.Add(way[k]);
                floors.Add(k <= over ? lake.surface : 0f);
            }
        }
    }

    static void Run(IslandShape shape, Flood flood, int from, Course course, HashSet<HillLake> emptied)
    {
        for (int c = from; c >= 0; c = flood.flow[c])
        {
            var p = flood.At(c);
            var lake = shape.LakeOn(p);
            if (lake != null && emptied.Add(lake))
            {
                course.Over(lake, p);
                c = flood.LowestRound(course.Last);
                p = flood.At(c);
            }
            course.Add(p);
            if (flood.ground[c] <= 0f) break;
        }
    }

    static void Bed(IslandShape shape, GorgePlan plan, Course course)
    {
        Smooth(course);
        foreach (var p in course.path) plan.river.Add(new RiverPoint { at = p, ground = Mathf.Max(shape.Height(p), 0f), halfWidth = StreamHalf, wall = StreamBank });
        for (int k = course.floors.Count - 2; k >= 0; k--) course.floors[k] = Mathf.Max(course.floors[k], course.floors[k + 1]);
        float lowest = float.MaxValue;
        for (int k = 0; k < plan.river.Count; k++)
        {
            lowest = Mathf.Max(Mathf.Min(lowest, plan.river[k].ground - StreamCut), course.floors[k]);
            plan.river[k].bed = Mathf.Max(lowest, 0f);
        }
    }

    static void Smooth(Course course)
    {
        var s = course.path;
        for (int pass = 0; pass < 3; pass++)
            for (int k = 1; k < s.Count - 1; k++)
                if (!course.kept.Contains(k)) s[k] = (s[k - 1] + s[k] * 2f + s[k + 1]) * 0.25f;
    }

    static bool Straight(GorgePlan plan, int f, int b)
    {
        var way = (plan.river[f].at - plan.river[b].at).normalized;
        for (int k = f + 1; k <= b; k++)
            if (Vector2.Dot((plan.river[k - 1].at - plan.river[k].at).normalized, way) < StraightCos) return false;
        return true;
    }

    static bool OverALake(IslandShape shape, Vector2 from, Vector2 to)
    {
        if (shape.Water == null || shape.Water.lakes.Count == 0) return false;
        for (float t = 0f; t <= 1f; t += 0.05f)
            if (shape.Water.Within(Vector2.Lerp(from, to, t), GorgeHalf + HillLake.Bank)) return true;
        return false;
    }

    static float Along(GorgePlan plan, int a, int b)
    {
        float d = 0f;
        for (int k = a + 1; k <= b; k++) d += (plan.river[k].at - plan.river[k - 1].at).magnitude;
        return d;
    }

    static void Fall(GorgePlan plan, IslandShape shape, int first)
    {
        var r = plan.river;
        int bestF = -1, bestB = -1;
        float bestA = 0f, bestMiss = float.MaxValue;
        for (int f = Mathf.Max(1, first); f < r.Count - 2; f++)
            for (int b = f + 1; b < r.Count - 1; b++)
            {
                float d = Along(plan, f, b);
                if (d < BridgeFrom) continue;
                if (d > BridgeTo) break;
                float above = r[f].bed - r[b].ground;
                float pool = r[f].bed - FallTimes * above - BedFall * d;
                if (above < LeastAbove || pool < LeastPool || !Straight(plan, f, b)) continue;
                float miss = Mathf.Abs(above - AimAbove);
                if ((bestF < 0 || miss < bestMiss) && !OverALake(shape, r[f].at, r[b].at))
                {
                    bestMiss = miss;
                    bestA = above;
                    bestF = f;
                    bestB = b;
                }
            }
        if (bestF < 0) return;
        float whole = Along(plan, bestF, bestB), sofar = 0f;
        var head = r[bestF].at;
        var tail = r[bestB].at;
        var places = new List<Vector2>();
        for (int k = bestF + 1; k < bestB; k++)
        {
            sofar += (r[k].at - r[k - 1].at).magnitude;
            places.Add(Vector2.Lerp(head, tail, sofar / whole));
        }
        for (int k = bestF + 1; k < bestB; k++)
        {
            r[k].at = places[k - bestF - 1];
            r[k].ground = Mathf.Max(shape.Height(r[k].at), 0f);
        }
        plan.falls = bestF;
        plan.bridge = bestB;
        float lip = r[bestF].bed;
        plan.fallDrop = FallTimes * bestA;
        float dist = 0f;
        for (int k = bestF + 1; k < r.Count; k++)
        {
            dist += (r[k].at - r[k - 1].at).magnitude;
            float cut = lip - plan.fallDrop - BedFall * dist;
            float bed = Mathf.Max(Mathf.Min(Mathf.Min(cut, r[k].ground - StreamCut), r[k - 1].bed), 0f);
            r[k].bed = bed;
            bool inGorge = r[k].ground - bed > StreamCut * 2f;
            r[k].halfWidth = inGorge ? GorgeHalf : StreamHalf;
            r[k].wall = inGorge ? GorgeWall : StreamBank;
        }
        var at = r[bestB];
        var along = (r[bestB].at - r[bestF].at).normalized;
        var across = new Vector2(-along.y, along.x);
        float span = at.halfWidth + (at.ground - at.bed) / at.wall + 2f;
        plan.bridgeA = at.at + across * span;
        plan.bridgeB = at.at - across * span;
        plan.deck = at.ground;
        plan.aboveDeck = lip - at.ground;
        plan.belowDeck = at.ground - at.bed;
        float walked = 0f;
        int from = bestB;
        while (from < r.Count - 2 && walked < WalkLength && r[from + 1].ground - r[from + 1].bed > StreamCut * 2f)
        {
            walked += (r[from + 1].at - r[from].at).magnitude;
            from++;
        }
        plan.walkFrom = from;
        plan.rimWalkFrom = RimStart(plan, 1f);
        plan.lookout = Lookout(plan, 1f);
    }

    public static bool Sees(IslandShape shape, Vector3 eye, Vector3 at)
    {
        var flat = new Vector2(at.x - eye.x, at.z - eye.z);
        float run = flat.magnitude;
        for (float t = 2f; t < run - 4f; t += 2f)
        {
            float u = t / run;
            var p = new Vector2(eye.x, eye.z) + flat * u;
            if (shape.Height(p) > Mathf.Lerp(eye.y, at.y, u) - 0.5f) return false;
        }
        return true;
    }

    public static Vector3 Eye(GorgePlan plan) => new Vector3((plan.bridgeA.x + plan.bridgeB.x) * 0.5f, plan.deck + 1.6f, (plan.bridgeA.y + plan.bridgeB.y) * 0.5f);

    public static Vector3 Lip(GorgePlan plan)
    {
        var edge = Vector2.Lerp(plan.river[plan.falls].at, plan.river[plan.falls + 1].at, 0.5f);
        return new Vector3(edge.x, plan.river[plan.falls].bed + 0.3f, edge.y);
    }

    public static Vector3 Pool(GorgePlan plan) => new Vector3(plan.river[plan.falls + 1].at.x, plan.river[plan.falls + 1].bed + 0.3f, plan.river[plan.falls + 1].at.y);

    static Vector2 Across(GorgePlan plan, int k)
    {
        var r = plan.river;
        var along = (r[Mathf.Min(k + 1, r.Count - 1)].at - r[Mathf.Max(k - 1, 0)].at).normalized;
        return new Vector2(-along.y, along.x);
    }

    static float Rim(RiverPoint p) => p.halfWidth + (p.ground - p.bed) / p.wall;

    public static Vector2 RimStart(GorgePlan plan, float side) => plan.river[plan.walkFrom].at + Across(plan, plan.walkFrom) * side * (Rim(plan.river[plan.walkFrom]) + RimOff);

    public static Vector2 Lookout(GorgePlan plan, float side)
    {
        int k = Mathf.Max(plan.falls + 1, plan.bridge - 2);
        return plan.river[k].at - Across(plan, k) * side * (Rim(plan.river[k]) + RimOff);
    }

    public static Vector2 BridgeEnd(GorgePlan plan, float side) => side > 0f ? plan.bridgeA : plan.bridgeB;

    public static List<Vector2> RimWalk(GorgePlan plan, float side)
    {
        var walk = new List<Vector2>();
        var r = plan.river;
        int start = plan.bridge;
        float walked = 0f;
        int k = start;
        while (k < r.Count - 2 && walked < WalkLength && r[k + 1].ground - r[k + 1].bed > StreamCut * 2f)
        {
            walked += (r[k + 1].at - r[k].at).magnitude;
            k++;
        }
        for (int i = k; i >= start; i--)
        {
            var along = (r[Mathf.Min(i + 1, r.Count - 1)].at - r[Mathf.Max(i - 1, 0)].at).normalized;
            var across = new Vector2(-along.y, along.x) * side;
            walk.Add(r[i].at + across * (r[i].halfWidth + (r[i].ground - r[i].bed) / r[i].wall + RimOff));
        }
        return walk;
    }
}

public sealed class RiverWork
{
    public readonly GorgePlan plan;
    readonly float within = float.PositiveInfinity;
    readonly WaySegments segments;
    Vector2 min, max;

    public RiverWork(GorgePlan plan)
    {
        this.plan = plan;
        min = new Vector2(float.MaxValue, float.MaxValue);
        max = new Vector2(float.MinValue, float.MinValue);
        foreach (var r in plan.river)
        {
            min = Vector2.Min(min, r.at);
            max = Vector2.Max(max, r.at);
        }
        min -= new Vector2(120f, 120f);
        max += new Vector2(120f, 120f);
    }

    public RiverWork(GorgePlan plan, float within) : this(plan)
    {
        this.within = within;
        var points = new List<Vector3>();
        foreach (var r in plan.river) points.Add(new Vector3(r.at.x, r.bed, r.at.y));
        segments = new WaySegments(points, within);
    }

    public float Nearest(Vector2 p, out float bed, out float halfWidth, out float wall)
    {
        bed = 0f;
        halfWidth = 0f;
        wall = 1f;
        float best = float.MaxValue;
        var r = plan.river;
        int from = 1, to = r.Count;
        if (segments != null) segments.Cell(p, out from, out to);
        for (int c = from; c < to; c++)
        {
            int k = segments != null ? segments.segment[c] : c;
            var a = r[k - 1].at;
            var ab = r[k].at - a;
            float t = ab.sqrMagnitude > 1e-6f ? Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude) : 0f;
            float d = (a + ab * t - p).sqrMagnitude;
            if (d >= best) continue;
            best = d;
            if (k - 1 == plan.falls)
            {
                var side = t < 0.5f ? r[k - 1] : r[k];
                bed = side.bed;
                halfWidth = side.halfWidth;
                wall = side.wall;
                continue;
            }
            bed = Mathf.Lerp(r[k - 1].bed, r[k].bed, t);
            halfWidth = Mathf.Lerp(r[k - 1].halfWidth, r[k].halfWidth, t);
            wall = Mathf.Lerp(r[k - 1].wall, r[k].wall, t);
        }
        return Mathf.Sqrt(best);
    }

    public float Apply(Vector2 p, float h)
    {
        if (h <= 0f || p.x < min.x || p.y < min.y || p.x > max.x || p.y > max.y) return h;
        float d = Nearest(p, out float bed, out float half, out float wall);
        if (d >= within) return h;
        float cut = Mathf.Min(h, bed + Mathf.Max(0f, d - half) * wall);
        if (segments != null) return Mathf.Lerp(Mathf.Max(cut, h - Gorge.StreamDeepest), h, IslandShape.Edge(within * 0.5f, within, d));
        return wall >= Gorge.GorgeWall - 0.01f ? cut : Mathf.Max(cut, h - Gorge.StreamDeepest);
    }

    public bool InWater(Vector2 p, float h)
    {
        if (p.x < min.x || p.y < min.y || p.x > max.x || p.y > max.y) return false;
        float d = Nearest(p, out float bed, out float half, out _);
        return d <= half && h <= bed + 0.3f;
    }
}
