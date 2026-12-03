using System.Collections.Generic;
using UnityEngine;

// Whether a plan's terrace stair fits its ground (C100, the user: "Fix the plan"), by the rules play lays a stair by (C91, City/CLAUDE.md, "When a stair fits"): its drop shared evenly among flights of at most MostSteps steps of Riser up and Tread along, laid as a switchback along the face either way or straight off the edge with the lanes to either side, each flight in the nearest lane (searched a Search at a time to OutMost) a Lane farther out than the one above it where its treads lie; it fits where one of the four layouts has no tread more than Buried under the ground, none more than ProudMost over it, every tread clear of a building and of every other street, and its foot, PastTheFoot on from the last flight's end, on land within FootOffMost of the foot's height. Plain sums on the plan and a ground.
public static class TerraceStairFit
{
    public const int MostSteps = 18;
    public const float Riser = 0.3f, Tread = 0.55f, Wide = 3f, Lane = Wide + 0.2f, OffTheEdgeFrom = 0.3f, Buried = 0.15f, ProudMost = 6f, FootOffMost = 1f, PastTheFoot = 1.5f, EdgeIn = 0.3f, Search = 0.25f, OutMost = 30f;

    public static int[] Steps(float drop)
    {
        int all = Mathf.Max(1, Mathf.RoundToInt(drop / Riser));
        int n = (all + MostSteps - 1) / MostSteps;
        var each = new int[n];
        for (int i = 0; i < n; i++) each[i] = all / n + (i < all % n ? 1 : 0);
        return each;
    }

    public static Vector2 Out(CityStair t)
    {
        var d = new Vector2(t.foot.x - t.top.x, t.foot.z - t.top.z);
        if (d.sqrMagnitude > 0.25f) return d.normalized;
        var pts = t.street.way.points;
        for (int k = pts.Count - 1; k >= 1; k--)
        {
            var e = new Vector2(t.top.x - pts[k - 1].x, t.top.z - pts[k - 1].z);
            if (e.sqrMagnitude > 1f) return e.normalized;
        }
        return Vector2.right;
    }

    public static bool Fits(CityPlan plan, CityStair t, System.Func<Vector2, float> ground) => Why(plan, t, ground) == null;

    public static string Why(CityPlan plan, CityStair t, System.Func<Vector2, float> ground)
    {
        string best = null;
        int furthest = -1;
        foreach (bool face in new[] { true, false })
            foreach (int side in new[] { 1, -1 })
            {
                var (why, flight) = Try(plan, t, ground, face, side);
                if (why == null) return null;
                if (flight <= furthest) continue;
                best = $"{(face ? "along the face" : "off the edge")}, flight {flight + 1}: {why}";
                furthest = flight;
            }
        return best;
    }

    static (string why, int flight) Try(CityPlan plan, CityStair t, System.Func<Vector2, float> ground, bool face, int sign)
    {
        var top = new Vector2(t.top.x, t.top.z);
        var o = Out(t);
        var s = new Vector2(o.y, -o.x) * sign;
        var along = face ? s : o;
        var lanes = face ? o : s;
        var steps = Steps(t.top.y - t.foot.y);
        float y = t.top.y, u = face ? Wide * 0.5f : OffTheEdgeFrom, least = face ? Wide * 0.5f : 0f;
        Vector2 At(float l, float v) => top + lanes * l + along * v;
        for (int i = 0; i < steps.Length; i++)
        {
            float dir = i % 2 == 0 ? 1f : -1f, foot = y - steps[i] * Riser;
            bool last = i == steps.Length - 1;
            string first = null, onTheGround = null;
            bool firstOver = false;
            float found = float.NaN;
            for (float l = least; l <= least + OutMost; l += Search)
            {
                string why = OnTheGround(ground, At(l, u), along * dir, lanes, y, steps[i], out bool over);
                if (first == null || (over && !firstOver)) (first, firstOver) = (why, over);
                if (why != null) continue;
                why = Clear(plan, t.street, At(l, u), along * dir, lanes, steps[i]);
                if (why == null && last) why = Foot(ground(At(l, u + dir * (steps[i] * Tread + PastTheFoot))), foot);
                onTheGround ??= why;
                if (why != null) continue;
                found = l;
                break;
            }
            if (float.IsNaN(found)) return (onTheGround ?? first, i);
            y = foot;
            u += dir * steps[i] * Tread;
            least = found + Lane;
        }
        return (null, steps.Length);
    }

    static string Foot(float under, float y)
    {
        if (under <= 0f) return "its foot in the sea";
        if (Mathf.Abs(under - y) > FootOffMost) return $"its foot {Mathf.Abs(under - y):0.0} m off the ground";
        return null;
    }

    static string OnTheGround(System.Func<Vector2, float> ground, Vector2 head, Vector2 down, Vector2 across, float y, int n, out bool over)
    {
        over = false;
        for (int k = 0; k < n; k++)
        {
            float tread = y - k * Riser;
            var q = head + down * ((k + 0.5f) * Tread);
            for (int e = -1; e <= 1; e++)
            {
                float g = ground(q + across * (e * (Wide * 0.5f - EdgeIn)));
                if (g - tread > Buried) return $"a tread {g - tread:0.00} m under the ground";
                if (tread - Riser - g <= ProudMost) continue;
                over = true;
                return $"a tread {tread - Riser - g:0.0} m over the ground";
            }
        }
        return null;
    }

    static string Clear(CityPlan plan, CityStreet own, Vector2 head, Vector2 down, Vector2 across, int n)
    {
        for (int k = 0; k < n; k++)
        {
            var q = head + down * ((k + 0.5f) * Tread);
            for (int e = -1; e <= 1; e++)
                if (Blocked(plan, own, q + across * (e * (Wide * 0.5f - EdgeIn)))) return "a building or another street in its way";
        }
        return null;
    }

    static bool Blocked(CityPlan plan, CityStreet own, Vector2 p)
    {
        foreach (var b in plan.plots)
        {
            if (b.type.floating) continue;
            var f = b.front.sqrMagnitude > 1e-6f ? b.front.normalized : Vector2.up;
            var d = p - b.Building;
            if (Mathf.Abs(Vector2.Dot(d, f)) <= b.BuildingDepth * 0.5f && Mathf.Abs(d.x * f.y - d.y * f.x) <= b.BuildingWidth * 0.5f) return true;
        }
        foreach (var s in plan.streets)
        {
            if (s == own || s.kind == CityStreetKind.Bridge || s.way.points.Count < 2) continue;
            if (s.way.Nearest(p, out _) < s.way.halfWidth) return true;
        }
        return false;
    }

    public static List<CityStair> Unfit(CityPlan plan, System.Func<Vector2, float> ground) => plan.stairs.FindAll(t => !Fits(plan, t, ground));
}
