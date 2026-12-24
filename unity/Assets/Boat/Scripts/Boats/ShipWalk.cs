using UnityEngine;

// Walking the ship's levels (B261), the plan without the engine: where the feet stand at a place in the hull's frame (the highest deck, stair or floor under them no more than a step up and no more than a short drop down from where they were; ShipParts.Floors and ShipPlan.Stairs), and a step taken only where a surface carries on and no wall, bulkhead, rail or mast stands across it at the walker's knees to head (ShipParts.Walls); a step against a wall slides along it. whether a jump goes over her side (OverHerSide: only out past her side or her ends, never into her hatch or against a deck above, B361); Sailor walks the ship by it; ShipWalkTests (core) prove it. A battened hatch (B417) stops a body climbing the stair under it where its head meets the cover, and is a floor at the main deck over its opening.
public static class ShipWalk
{
    public const float StepUp = 0.35f, Drop = 0.45f, Radius = 0.25f, Knee = 0.3f, Head = 1.75f;

    public static bool Walks(BoatDesign d) => d != null && d.levels;

    public const float SideFrom = 0.3f;

    public static bool OverHerSide(BoatDesign d, Vector3 to) =>
        to.z < ShipPlan.Stern + SideFrom || to.z > ShipPlan.Bow - SideFrom || Mathf.Abs(to.x) > HullPlan.HalfWidthAt(d, to.z, to.y) - SideFrom;

    public static bool InHatch(float x, float z) => Mathf.Abs(x) < ShipPlan.HatchHalf && z > ShipPlan.HatchAft && z < ShipPlan.HatchFore;

    public static bool UnderCover(Vector3 feet) => InHatch(feet.x, feet.z) && feet.y < ShipPlan.MainDeck - CoverClear && feet.y + Head > ShipPlan.MainDeck;

    public const float CoverClear = 0.1f;

    public static bool SurfaceAt(Vector3 feet, out float y, bool hatchShut = false)
    {
        y = float.NegativeInfinity;
        if (hatchShut && InHatch(feet.x, feet.z)) Highest(ShipPlan.MainDeck, feet.y, ref y);
        foreach (var f in ShipParts.Floors)
            if (f.Holds(feet.x, feet.z)) Highest(f.y, feet.y, ref y);
        foreach (var s in ShipPlan.Stairs)
            if (OnStair(s, feet.x, feet.z, out float sy)) Highest(sy, feet.y, ref y);
        bool found = !float.IsNegativeInfinity(y);
        if (!found) y = feet.y;
        return found;
    }

    static void Highest(float s, float feetY, ref float y)
    {
        if (s > feetY + StepUp || s < feetY - Drop) return;
        y = Mathf.Max(y, s);
    }

    public static bool OnStair(ShipPlan.Stair s, float x, float z, out float y)
    {
        y = 0f;
        float run = s.head.z - s.foot.z;
        if (Mathf.Abs(run) < 1e-4f) return false;
        float t = (z - s.foot.z) / run;
        if (t < 0f || t > 1f) return false;
        float middle = Mathf.Lerp(s.foot.x, s.head.x, t);
        if (Mathf.Abs(x - middle) > s.width * 0.5f) return false;
        y = Mathf.Lerp(s.foot.y, s.head.y, t);
        return true;
    }

    public static bool Blocked(Vector3 feet, out ShipParts.Wall by)
    {
        var p = new Vector2(feet.x, feet.z);
        foreach (var w in ShipParts.Walls)
        {
            if (w.bottom >= feet.y + Head || w.top <= feet.y + Knee) continue;
            if (w.Distance(p) < Radius) { by = w; return true; }
        }
        by = default;
        foreach (var m in ShipPlan.Masts)
            if (m.RoundAt(feet.y, out float z, out float across) && (p - new Vector2(0f, z)).magnitude < across * 0.5f + Radius) { by = new ShipParts.Wall(m.name, new Vector2(0f, z), new Vector2(0f, z), m.Foot, m.truck, false); return true; }
        return false;
    }

    static float Nearest(Vector3 feet)
    {
        var p = new Vector2(feet.x, feet.z);
        float near = float.PositiveInfinity;
        foreach (var w in ShipParts.Walls)
        {
            if (w.bottom >= feet.y + Head || w.top <= feet.y + Knee) continue;
            near = Mathf.Min(near, w.Distance(p));
        }
        foreach (var m in ShipPlan.Masts)
            if (m.RoundAt(feet.y, out float z, out float across)) near = Mathf.Min(near, (p - new Vector2(0f, z)).magnitude - across * 0.5f);
        return near;
    }

    static bool Takes(Vector3 from, Vector3 to, out Vector3 at, bool hatchShut)
    {
        at = to;
        if (!SurfaceAt(new Vector3(to.x, from.y, to.z), out float y, hatchShut)) return false;
        at.y = y;
        if (hatchShut && UnderCover(at) && !(UnderCover(from) && at.y <= from.y)) return false;
        if (!Blocked(at, out _)) return true;
        return Nearest(at) > Nearest(from) + 1e-4f;
    }

    public static Vector3 Step(Vector3 from, Vector3 to, bool hatchShut = false)
    {
        if (!SurfaceAt(from, out float here, hatchShut)) return to;
        from.y = here;
        if (Takes(from, to, out var at, hatchShut)) return at;
        if (Takes(from, new Vector3(to.x, from.y, from.z), out at, hatchShut)) return at;
        if (Takes(from, new Vector3(from.x, from.y, to.z), out at, hatchShut)) return at;
        return from;
    }

    public static float FloorUnder(Vector3 feet, float otherwise, bool hatchShut = false) => SurfaceAt(feet, out float y, hatchShut) ? y : otherwise;

    public static float TopAt(float x, float z, float otherwise)
    {
        float y = float.NegativeInfinity;
        foreach (var f in ShipParts.Floors)
            if (f.Holds(x, z) && f.deck != ShipPlan.Deck.Nest) y = Mathf.Max(y, f.y);
        return float.IsNegativeInfinity(y) ? otherwise : y;
    }
}
