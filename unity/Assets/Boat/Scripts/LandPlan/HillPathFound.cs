using System.Collections.Generic;
using UnityEngine;

// How an island's hill path is found (B81, D2): the way out of the village nearest the summit's, then walked up the slope a step at a time, across it at the grade, turning back in a hairpin where a leg has run long enough, for each grade and both senses, the one that winds about twice the straight way taken; else searched for (HillPathSearch); on the grown home found again past the ground it keeps (Again); and the line walked made a path, smoothed, spaced evenly and levelled within the grade.
public static class HillPathFound
{
    public const float AgainOff = 7f, AgainFrom = 10f;
    public const float LegsApart = 14f, Swing = 50f, Bend = 18f;
    public static readonly float[] Grades = { 0.15f, 0.12f, 0.18f, 0.1f, 0.21f };

    public static HillPath Find(IslandPlan plan)
    {
        if (plan.kind != IslandKind.High || plan.villageRound <= 0f || plan.hills == 0) return null;
        var summit = Summit(plan, out float peak);
        return Find(plan, summit, peak);
    }

    internal sealed class Again
    {
        public readonly List<Vector3> kept = new();
        public Vector2 going;
        public float steepest;
        public GrownHome grown;

        public bool Near(Vector2 xz) => grown.KeptOutside(xz) < AgainOff;

        public bool Clear(HillPath p)
        {
            for (int i = kept.Count; i < p.points.Count; i++)
                if (Near(new Vector2(p.points[i].x, p.points[i].z))) return false;
            return true;
        }
    }

    public static HillPath FoundAgain(IslandPlan plan, HillPath today, IslandPlan todays)
    {
        if (today == null || plan.Grown == null) return null;
        var again = new Again { grown = plan.Grown, steepest = today.Steepest(todays, out _) };
        int from = 1;
        for (int i = 0; i < today.points.Count; i++)
            if (plan.Grown.KeptOutside(new Vector2(today.points[i].x, today.points[i].z)) < AgainFrom) from = i + 1;
        if (from >= today.points.Count - 1) return today;
        from = Mathf.Max(from, 2);
        for (int i = 0; i < from; i++) again.kept.Add(today.points[i]);
        var last = again.kept[from - 1] - again.kept[from - 2];
        again.going = new Vector2(last.x, last.z).normalized;
        var was = plan.path;
        plan.path = null;
        float peak = plan.Height(today.Top);
        var found = Find(plan, today.Top, peak, again) ?? Relevelled(plan, today, peak, again);
        plan.path = was;
        return found ?? today;
    }

    static HillPath Relevelled(IslandPlan plan, HillPath today, float peak, Again again)
    {
        var line = Begun(plan, Vector2.zero, again);
        for (int i = again.kept.Count; i + 1 < today.points.Count; i++) line.Add(new Vector2(today.points[i].x, today.points[i].z));
        var p = Made(plan, line, today.Top, peak, today.grade, today.turns, again);
        return again.Clear(p) && p.Steepest(plan, out _) <= again.steepest && p.SteepestDrawn(plan) <= HillPath.WalkableDrawn ? p : null;
    }

    static HillPath Find(IslandPlan plan, Vector2 summit, float peak, Again again = null)
    {
        var way = WayOut(plan, summit);
        float walkable = again != null ? Mathf.Min(HillPath.Walkable, again.steepest) : HillPath.Walkable;
        foreach (float g in Grades)
        {
            HillPath best = null;
            for (int sense = 1; sense >= -1; sense -= 2)
            {
                var p = Walk(plan, way, summit, peak, g, sense, again);
                if (p != null && again != null && !again.Clear(p)) p = null;
                if (p != null && (p.Steepest(plan, out _) > walkable || p.SteepestDrawn(plan) > HillPath.WalkableDrawn)) p = null;
                if (p != null && p.Winds >= 1.5f && p.Winds <= 3.2f && (best == null || Mathf.Abs(p.Winds - 2f) < Mathf.Abs(best.Winds - 2f))) best = p;
            }
            if (best != null) return best;
        }
        return HillPathSearch.Searched(plan, way, summit, peak, again);
    }

    internal static List<Vector2> Begun(IslandPlan plan, Vector2 wayOut, Again again)
    {
        var line = new List<Vector2>();
        if (again != null)
            foreach (var q in again.kept) line.Add(new Vector2(q.x, q.z));
        else
            for (float r = 6f; r < 20f; r += HillPath.Step) line.Add(plan.village + wayOut * r);
        return line;
    }

    static Vector2 Summit(IslandPlan plan, out float peak)
    {
        peak = float.MinValue;
        var at = plan.centre;
        float reach = plan.radius * 1.4f;
        for (float z = -reach; z <= reach; z += 3f)
            for (float x = -reach; x <= reach; x += 3f)
            {
                var p = plan.centre + new Vector2(x, z);
                float h = plan.Height(p);
                if (h > peak)
                {
                    peak = h;
                    at = p;
                }
            }
        var rough = at;
        for (float z = -3f; z <= 3f; z += 0.5f)
            for (float x = -3f; x <= 3f; x += 0.5f)
            {
                var p = rough + new Vector2(x, z);
                float h = plan.Height(p);
                if (h > peak)
                {
                    peak = h;
                    at = p;
                }
            }
        return at;
    }

    static Vector2 WayOut(IslandPlan plan, Vector2 summit)
    {
        float facing = Mathf.Atan2(plan.villageWay.x, plan.villageWay.y) * Mathf.Rad2Deg;
        var toTop = (summit - plan.village).normalized;
        var best = toTop;
        float most = float.MinValue;
        for (int i = 0; i < 5; i++)
        {
            float a = (facing + 76f + i * 52f) * Mathf.Deg2Rad;
            var w = new Vector2(Mathf.Sin(a), Mathf.Cos(a));
            float d = Vector2.Dot(w, toTop);
            if (d > most)
            {
                most = d;
                best = w;
            }
        }
        return best;
    }

    static Vector2 Gradient(IslandPlan plan, Vector2 p)
    {
        const float d = 1.5f;
        float dx = plan.Height(p + new Vector2(d, 0f)) - plan.Height(p - new Vector2(d, 0f));
        float dz = plan.Height(p + new Vector2(0f, d)) - plan.Height(p - new Vector2(0f, d));
        return new Vector2(dx, dz) / (2f * d);
    }

    static HillPath Walk(IslandPlan plan, Vector2 wayOut, Vector2 summit, float peak, float g, int sense, Again again)
    {
        var line = Begun(plan, wayOut, again);
        var p = line[line.Count - 1];
        float leg = 0f, nearest = (summit - p).magnitude, sinceNearer = 0f;
        int s = sense, turns = 0;
        var going = again != null ? again.going : wayOut;
        for (int k = 0; k < 2500; k++)
        {
            if ((p - summit).magnitude < HillPath.Pad * 0.9f) return Made(plan, line, summit, peak, g, turns, again);
            var grad = Gradient(plan, p);
            float slope = grad.magnitude;
            var toTop = (summit - p).normalized;
            bool approach = (p - summit).magnitude <= HillPath.Pad * 2f;
            float swing = approach ? 0f : Swing * s * Mathf.Deg2Rad;
            var aim = toTop * Mathf.Cos(swing) + new Vector2(-toTop.y, toTop.x) * Mathf.Sin(swing);
            var way = aim;
            float rise = Vector2.Dot(grad, aim);
            float longest = Mathf.Lerp(20f, 38f, Seeded.Path(plan.seed, turns));
            if (Mathf.Abs(rise) > g && !approach)
            {
                way = Traverse(grad, aim, g * Mathf.Sign(rise), s);
                longest = Mathf.Max(longest, Mathf.Clamp(LegsApart * slope / g, 26f, 90f) * (Vector2.Dot(way, toTop) > 0.3f ? 1.5f : 0.7f));
            }
            if (!approach)
            {
                bool shore = plan.Height(p + way * 6f) < 2f;
                bool village = (p + way * 4f - plan.village).magnitude < plan.villageRound * 1.6f || again != null && again.Near(p + way * 4f);
                if (leg > 8f && (leg > longest || shore || village))
                {
                    s = -s;
                    leg = 0f;
                    turns++;
                    swing = -swing;
                    aim = toTop * Mathf.Cos(swing) + new Vector2(-toTop.y, toTop.x) * Mathf.Sin(swing);
                    rise = Vector2.Dot(grad, aim);
                    way = Mathf.Abs(rise) > g ? Traverse(grad, aim, g * Mathf.Sign(rise), s) : aim;
                }
                else if (shore && leg <= 8f) return null;
                leg += HillPath.Step;
            }
            going = Bent(plan, p, going, way, toTop);
            p += going * HillPath.Step;
            line.Add(p);
            float far = (summit - p).magnitude;
            if (far < nearest - 2f)
            {
                nearest = far;
                sinceNearer = 0f;
            }
            else if ((sinceNearer += HillPath.Step) > 220f) return null;
        }
        return null;
    }

    static Vector2 Bent(IslandPlan plan, Vector2 p, Vector2 going, Vector2 way, Vector2 toTop)
    {
        float angle = Vector2.SignedAngle(going, way);
        if (Mathf.Abs(angle) <= Bend) return way;
        var up = Gradient(plan, p);
        float toward = Mathf.Abs(angle) > 150f ? Mathf.Sign(Vector2.SignedAngle(going, up.sqrMagnitude > 1e-6f ? up : toTop)) : Mathf.Sign(angle);
        float a = toward * Bend * Mathf.Deg2Rad;
        return new Vector2(going.x * Mathf.Cos(a) - going.y * Mathf.Sin(a), going.x * Mathf.Sin(a) + going.y * Mathf.Cos(a));
    }

    static Vector2 Traverse(Vector2 grad, Vector2 toward, float grade, int side)
    {
        var aside = new Vector2(-toward.y, toward.x) * side;
        float along = Vector2.Dot(grad, toward), off = Vector2.Dot(grad, aside);
        float r = Mathf.Sqrt(along * along + off * off), d = Mathf.Atan2(off, along), turn = Mathf.Acos(Mathf.Clamp(grade / r, -1f, 1f));
        float best = float.MaxValue;
        foreach (float c in new[] { d + turn, d - turn })
        {
            float f = Mathf.Repeat(c, Mathf.PI * 2f);
            if (f < best) best = f;
        }
        return toward * Mathf.Cos(best) + aside * Mathf.Sin(best);
    }

    internal static HillPath Made(IslandPlan plan, List<Vector2> line, Vector2 summit, float peak, float g, int turns, Again again)
    {
        int held = again != null ? again.kept.Count : 0;
        line.Add(summit + (line[line.Count - 1] - summit).normalized * (HillPath.Pad * 0.85f));
        var even = Evened(line, held);
        float padLevel = peak - 0.4f;
        var level = Levels(plan, even, summit, padLevel, g, held, again);
        var path = new HillPath { grade = g, turns = turns, top = new Vector3(summit.x, padLevel, summit.y) };
        for (int i = 0; i < even.Count; i++)
        {
            path.points.Add(new Vector3(even[i].x, level[i], even[i].y));
            if (i > 0) path.length += (even[i] - even[i - 1]).magnitude;
        }
        path.straight = (summit - even[0]).magnitude;
        path.Index();
        return path;
    }

    static List<Vector2> Evened(List<Vector2> line, int held)
    {
        var smooth = new List<Vector2>(line);
        for (int pass = 0; pass < 10; pass++)
            for (int i = Mathf.Max(1, held); i + 1 < smooth.Count; i++)
                smooth[i] = smooth[i] * 0.5f + (smooth[i - 1] + smooth[i + 1]) * 0.25f;
        var even = held > 0 ? new List<Vector2>(line.GetRange(0, held)) : new List<Vector2> { smooth[0] };
        float carry = 0f;
        for (int i = Mathf.Max(1, held); i < smooth.Count; i++)
        {
            var a = smooth[i - 1];
            var b = smooth[i];
            float seg = (b - a).magnitude;
            float t = HillPath.Step - carry;
            while (t <= seg)
            {
                even.Add(a + (b - a) * (t / seg));
                t += HillPath.Step;
            }
            carry = seg - (t - HillPath.Step);
        }
        if ((even[even.Count - 1] - smooth[smooth.Count - 1]).magnitude > 0.2f) even.Add(smooth[smooth.Count - 1]);
        return even;
    }

    static float[] Levels(IslandPlan plan, List<Vector2> even, Vector2 summit, float padLevel, float g, int held, Again again)
    {
        int n = even.Count;
        var level = new float[n];
        for (int i = 0; i < n; i++) level[i] = i < held ? again.kept[i].y : plan.Height(even[i]);
        for (int pass = 0; pass < 8; pass++)
            for (int i = Mathf.Max(1, held); i + 1 < n; i++)
                level[i] = level[i] * 0.5f + (level[i - 1] + level[i + 1]) * 0.25f;
        if (held == 0) level[0] = plan.villageLevel;
        level[n - 1] = padLevel;
        float Most(Vector2 at) => (at - summit).magnitude < HillPath.Pad * 2.4f ? HillPath.Approach : g + 0.04f;
        for (int pass = 0; pass < 4; pass++)
        {
            for (int i = Mathf.Max(1, held); i < n; i++)
            {
                float most = Most(even[i]) * (even[i] - even[i - 1]).magnitude;
                level[i] = Mathf.Clamp(level[i], level[i - 1] - most, level[i - 1] + most);
            }
            for (int i = held; i < n; i++)
                if ((even[i] - summit).magnitude <= HillPath.Pad * 1.3f) level[i] = padLevel;
            for (int i = n - 2; i >= held; i--)
            {
                float most = Most(even[i]) * (even[i + 1] - even[i]).magnitude;
                level[i] = Mathf.Clamp(level[i], level[i + 1] - most, level[i + 1] + most);
            }
            if (held == 0) level[0] = plan.villageLevel;
        }
        return level;
    }
}
