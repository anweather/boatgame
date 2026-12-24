using System.Collections.Generic;
using UnityEngine;

// Where a great city's street furniture may stand (C45, C47): clear of every street's way by StreetClear, of every doorway (the plan's plots' and those laid) and of its coastal towers; a thing in the way slides along its own front to the nearest free spot, else is pushed off what blocks it, MovesMost times at most.
public sealed class CityWaysClear
{
    const float DoorClear = 1.6f, DoorHalf = 0.8f, StreetClear = 0.15f, TowerClear = 1.5f;
    const int MovesMost = 8;

    readonly CityPlan plan;
    readonly List<(Vector2 at, Vector2 front)> laid = new();

    public CityWaysClear(CityPlan plan, IEnumerable<(Vector2 door, Vector2 front)> laidDoors)
    {
        this.plan = plan;
        if (laidDoors != null) laid.AddRange(laidDoors);
    }

    public bool ByATower(Vector2 at)
    {
        if (plan.wall == null) return false;
        foreach (var t in plan.wall.towers)
            if ((at - t.at).magnitude < t.wide * 0.5f + TowerClear) return true;
        return false;
    }

    static readonly float[] Slides = { 0f, 2f, -2f, 4f, -4f, 6f, -6f, 8f, -8f };

    public Vector2 Slid(Vector2 at, Vector2 facing, out bool clear)
    {
        var f = facing.sqrMagnitude > 1e-6f ? facing.normalized : Vector2.up;
        var along = new Vector2(f.y, -f.x);
        foreach (float by in Slides)
        {
            var tried = at + along * by;
            if (!Free(tried)) continue;
            clear = true;
            return tried;
        }
        return Cleared(at, facing, out clear);
    }

    bool Free(Vector2 at)
    {
        if (OnAStreetCleared(at)) return false;
        foreach (var (door, front) in Doors())
            if (InADoorway(at, door, front)) return false;
        return true;
    }

    public string BlockedBy(Vector2 at)
    {
        foreach (var s in plan.streets)
            if ((at - NearestOn(s.way.points, at)).magnitude < s.way.halfWidth + StreetClear) return s.rank + " " + s.kind;
        return "a doorway";
    }

    bool OnAStreetCleared(Vector2 at)
    {
        if ((at - plan.market).magnitude < plan.marketRadius) return false;
        foreach (var s in plan.streets)
            if ((at - NearestOn(s.way.points, at)).magnitude < s.way.halfWidth + StreetClear) return true;
        return false;
    }

    Vector2 Cleared(Vector2 at, Vector2 facing, out bool clear)
    {
        for (int k = 0; k < MovesMost; k++)
        {
            bool blocked = false;
            bool inSquare = (at - plan.market).magnitude < plan.marketRadius;
            foreach (var s in plan.streets)
            {
                if (inSquare) break;
                var q = NearestOn(s.way.points, at);
                float d = (at - q).magnitude, want = s.way.halfWidth + StreetClear;
                if (d >= want) continue;
                var away = d > 1e-3f ? (at - q) / d : (facing.sqrMagnitude > 1e-6f ? -facing.normalized : Vector2.up);
                at = q + away * want;
                blocked = true;
                break;
            }
            if (!blocked)
                foreach (var (door, front) in Doors())
                {
                    if (!InADoorway(at, door, front)) continue;
                    var side = new Vector2(front.y, -front.x);
                    at += side * (Vector2.Dot(at - door, side) >= 0f ? 1f : -1f) * (DoorHalf + 0.2f);
                    blocked = true;
                    break;
                }
            if (!blocked)
            {
                clear = true;
                return at;
            }
        }
        clear = false;
        return at;
    }

    static Vector2 NearestOn(List<Vector3> pts, Vector2 p)
    {
        var best = new Vector2(pts[0].x, pts[0].z);
        float most = (p - best).sqrMagnitude;
        for (int k = 1; k < pts.Count; k++)
        {
            var a = new Vector2(pts[k - 1].x, pts[k - 1].z);
            var ab = new Vector2(pts[k].x, pts[k].z) - a;
            float t = ab.sqrMagnitude > 1e-6f ? Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude) : 0f;
            var q = a + ab * t;
            float d = (p - q).sqrMagnitude;
            if (d < most)
            {
                most = d;
                best = q;
            }
        }
        return best;
    }

    IEnumerable<(Vector2 at, Vector2 front)> Doors()
    {
        foreach (var q in plan.plots)
        {
            if (!CityBlocks.Drawn(q)) continue;
            var front = q.front.sqrMagnitude > 1e-6f ? q.front.normalized : Vector2.up;
            yield return (q.Building + front * (q.BuildingDepth * 0.5f), front);
        }
        foreach (var d in laid) yield return d;
    }

    static bool InADoorway(Vector2 at, Vector2 door, Vector2 front)
    {
        var d = at - door;
        float out_ = Vector2.Dot(d, front), side = Mathf.Abs(Vector2.Dot(d, new Vector2(front.y, -front.x)));
        return out_ > -0.3f && out_ < DoorClear && side < DoorHalf;
    }

    public bool OnAStreet(Vector2 at)
    {
        if ((at - plan.market).magnitude < plan.marketRadius) return false;
        foreach (var s in plan.streets)
            if (s.way.Nearest(at, out _) < s.way.halfWidth) return true;
        return false;
    }

    public bool NearADoor(Vector2 at)
    {
        foreach (var (door, front) in Doors())
            if (InADoorway(at, door, front)) return true;
        return false;
    }

    public static bool OnAny(List<Way> ways, Vector2 p, float reach)
    {
        foreach (var w in ways)
        {
            var pts = w.points;
            for (int i = 1; i < pts.Count; i++)
            {
                var a = new Vector2(pts[i - 1].x, pts[i - 1].z);
                var b = new Vector2(pts[i].x, pts[i].z);
                if (BoneVillage.Segment(p, a, b) < w.halfWidth + reach + 0.5f) return true;
            }
        }
        return false;
    }
}
