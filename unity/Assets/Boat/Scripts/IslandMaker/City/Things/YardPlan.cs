using System.Collections.Generic;
using UnityEngine;

// The yard plan (C148, furniture-brief.md part 3): for each home of a site, the things outside it by its household and trade, used and not arranged. A table and a bench by the door on the sunny side (one stool for one alone), a bench against the sunniest wall; the woodpile against the lee wall with the chopping block before it and the axe in it; the trade's work things by the door where they were last used (a fisher's net heap, floats and pots, a farmer's spade leant by the door and barrow tipped, a smith's anvil block and quench bucket); a bucket, a broom, a water butt under a back corner; the wash tub under a line between two posts where a household is two or more; and toys strayed before the door, toward the lane and to the corners where children live (seen from the gate), none where none do. Every place comes from the plan and Seeded, slid a ring at a time until it keeps off every way, door, building, bound and thing; on a slope it is chocked, and too steep it is not laid.
public enum YardUse { Set, PushedBack, Tipped, Leant, Dropped, Strayed, Stuck }

public readonly struct YardThing
{
    public readonly ThingKind kind;
    public readonly Vector2 at, to;
    public readonly float turn, lean, sink, trodden, grade;
    public readonly YardUse use;
    public readonly bool chocked, onWall;
    public readonly int home;

    public YardThing(ThingKind kind, Vector2 at, float turn, YardUse use, int home, float grade, bool onWall, Vector2 to = default, float lean = 0f)
    {
        this.kind = kind;
        this.at = at;
        this.turn = turn;
        this.use = use;
        this.home = home;
        this.grade = grade;
        this.onWall = onWall;
        this.to = to;
        this.lean = lean;
        chocked = grade > YardPlan.Chock && !YardSizes.Small(kind) && use != YardUse.Stuck;
        sink = YardSizes.Sink(kind);
        trodden = YardSizes.Trodden(kind);
    }

    public Vector2 Along => new(Mathf.Cos(turn * Mathf.Deg2Rad), -Mathf.Sin(turn * Mathf.Deg2Rad));

    public (Vector2 a, Vector2 b, float r) Body
    {
        get
        {
            if (kind == ThingKind.Washline) return (at, to, YardSizes.Half(kind).y);
            var h = YardSizes.Half(kind);
            float r = Mathf.Min(h.x, h.y);
            var reach = Along * Mathf.Max(0f, h.x - r);
            if (h.y > h.x) reach = new Vector2(-Along.y, Along.x) * (h.y - r);
            return (at - reach, at + reach, r);
        }
    }
}

public static class YardPlan
{
    public const float Chock = 0.12f, Steepest = 0.35f, WayRoom = 0.3f, BoundRoom = 0.12f, WallRoom = 0.2f, Apart = 0.12f, DoorOut = 1.6f, DoorHalf = 0.6f, HomeReach = 9f, Ring = 0.35f;
    public const int Rings = 9, Salt = 14900, WashFrom = 2;

    public static List<YardThing> Lay(YardSite site)
    {
        var laying = new YardLaying(site);
        for (int i = 0; i < site.homes.Count; i++) laying.Home(i);
        return laying.things;
    }

    public static List<(int home, ThingKind kind)> Missed(YardSite site)
    {
        var laying = new YardLaying(site);
        for (int i = 0; i < site.homes.Count; i++) laying.Home(i);
        return laying.missed;
    }

    public static Dictionary<ThingKind, int> Count(IEnumerable<YardThing> things)
    {
        var count = new Dictionary<ThingKind, int>();
        foreach (var t in things) count[t.kind] = count.TryGetValue(t.kind, out int n) ? n + 1 : 1;
        return count;
    }

    public static float Grade(YardSite site, Vector2 a, Vector2 b, float r)
    {
        var along = (b - a).sqrMagnitude > 1e-6f ? (b - a).normalized : Vector2.right;
        var across = new Vector2(-along.y, along.x);
        float lo = float.MaxValue, hi = float.MinValue;
        foreach (var p in new[] { a - along * r + across * r, a - along * r - across * r, b + along * r + across * r, b + along * r - across * r })
        {
            float h = site.height(p.x, p.y);
            lo = Mathf.Min(lo, h);
            hi = Mathf.Max(hi, h);
        }
        return (hi - lo) / Mathf.Max(0.3f, Vector2.Distance(a, b) + 2f * r);
    }

    public static float Into(YardBuilding b, Vector2 a, Vector2 c, float r)
    {
        float least = float.MaxValue;
        for (int k = 0; k <= 4; k++) least = Mathf.Min(least, b.Outside(Vector2.Lerp(a, c, k / 4f)) - r);
        return least;
    }

    public static float ToWay(Vector2[] line, Vector2 a, Vector2 b)
    {
        if (line.Length == 1) return YardSite.ToSegment(line[0], a, b);
        float best = float.MaxValue;
        for (int i = 1; i < line.Length; i++) best = Mathf.Min(best, YardSite.SegmentToSegment(a, b, line[i - 1], line[i]));
        return best;
    }

    public static (Vector2 from, Vector2 to) DoorWay(YardHome h) => (h.door, h.door + h.front * DoorOut);

    public static int Nearest(YardSite site, Vector2 p)
    {
        int best = -1;
        float d = float.MaxValue;
        for (int i = 0; i < site.homes.Count; i++)
        {
            float e = Building(site.homes[i]).Outside(p);
            if (e < d) { d = e; best = i; }
        }
        return best;
    }

    public static YardBuilding Building(YardHome h) => new(h.at, h.front, h.wide, h.deep);

}
