using System.Collections.Generic;
using UnityEngine;

// The streets of a city that is lashed to its ground and never cut into it (#1794, CityPlan.lashed): along both sides of each street a great rope laid of three strands over the ground as it lies, bound down every few metres, and between the two, where the ground climbs, poles to step on as on a ladder; a rope ends in a knot as big as a man's chest. Where another street or a square crosses, the rope lies open. Each stretch is a building kit recipe of its own, so it thins out with distance as the houses do.
public static class GirthRopes
{
    public const float Stretch = 9f, MainRound = 0.2f, SideRound = 0.15f, In = 0.12f, Every = 1.5f, RungsFrom = 0.13f, RungRise = 0.19f, ClosestRungs = 0.34f, FarthestRungs = 1.2f, OpenBy = 0.25f, LeastRope = 2.5f, OnGround = 0.85f;

    public sealed class Laid
    {
        public int stretches, rungs, knots;
        public float metres;

        public string Said() => string.Format(System.Globalization.CultureInfo.InvariantCulture, "girth ropes: {0:0} m in {1} stretches, {2} rungs, {3} knots", metres, stretches, rungs, knots);
    }

    public static Laid Lay(CityPlan plan, CityBlocks blocks, System.Func<Vector2, float> ground)
    {
        var laid = new Laid();
        if (!plan.lashed) return laid;
        var kit = CityThemes.KitOf(plan.theme);
        foreach (var s in plan.streets)
        {
            if (s.kind == CityStreetKind.Bridge || s.way.points.Count < 2) continue;
            var line = Paced(s.way.points);
            bool lane = s.kind == CityStreetKind.Lane;
            if (!lane)
                foreach (int hand in new[] { -1, 1 }) Rope(laid, plan, s, kit, blocks, line, hand, ground);
            Rungs(laid, plan, s, kit, blocks, line, ground);
        }
        return laid;
    }

    static List<Vector2> Paced(List<Vector3> points)
    {
        var line = new List<Vector2>();
        foreach (var p in points) line.Add(new Vector2(p.x, p.z));
        float all = 0f;
        for (int k = 1; k < line.Count; k++) all += (line[k] - line[k - 1]).magnitude;
        int many = Mathf.Max(1, Mathf.RoundToInt(all / Every)), at = 1;
        var paced = new List<Vector2> { line[0] };
        float gone = 0f;
        for (int b = 1; b <= many; b++)
        {
            float want = all * b / many;
            while (at < line.Count - 1 && gone + (line[at] - line[at - 1]).magnitude < want) gone += (line[at] - line[at++ - 1]).magnitude;
            float run = (line[at] - line[at - 1]).magnitude;
            paced.Add(Vector2.Lerp(line[at - 1], line[at], run > 1e-4f ? Mathf.Clamp01((want - gone) / run) : 1f));
        }
        return paced;
    }

    static Vector2 Side(List<Vector2> line, int k)
    {
        var way = (line[Mathf.Min(line.Count - 1, k + 1)] - line[Mathf.Max(0, k - 1)]).normalized;
        return new Vector2(way.y, -way.x);
    }

    static bool Open(CityPlan plan, CityStreet own, Vector2 p, float past)
    {
        foreach (var a in plan.areas)
            if (a.radius > 0f && a.Off(p) < past) return true;
        foreach (var s in plan.streets)
            if (s != own && s.way.Near(p) && s.way.Nearest(p, out _) < s.way.halfWidth + past) return true;
        return false;
    }

    static void Put(CityBlocks blocks, KitRecipe r, Vector3 foot) => blocks.kits.Add(new CityBlocks.Laid(r, foot, Quaternion.identity, false));

    static void Rope(Laid laid, CityPlan plan, CityStreet s, KitCity kit, CityBlocks blocks, List<Vector2> line, int hand, System.Func<Vector2, float> ground)
    {
        float round = s.main ? MainRound : SideRound;
        var run = new List<Vector3>();
        for (int k = 0; k <= line.Count; k++)
        {
            var p = k < line.Count ? line[k] + Side(line, k) * (hand * (s.way.halfWidth - In)) : default;
            if (k < line.Count && !Open(plan, s, p, OpenBy))
            {
                run.Add(new Vector3(p.x, ground(p) + round * OnGround, p.y));
                continue;
            }
            Stretches(laid, kit, blocks, run, round, k == line.Count);
            run.Clear();
        }
    }

    static void Stretches(Laid laid, KitCity kit, CityBlocks blocks, List<Vector3> run, float round, bool last)
    {
        float all = 0f;
        for (int k = 1; k < run.Count; k++) all += (run[k] - run[k - 1]).magnitude;
        if (all < LeastRope) return;
        int each = Mathf.RoundToInt(Stretch / Every);
        float from = 0f;
        for (int k = 0; k < run.Count - 1; k += each)
        {
            int to = Mathf.Min(run.Count - 1, k + each);
            var foot = run[k];
            var path = run.GetRange(k, to - k + 1).ConvertAll(p => p - foot);
            bool ends = last && to == run.Count - 1;
            Put(blocks, GirthRopeKit.Rope(kit.id, path, round, from, ends, laid.stretches), foot);
            if (ends) laid.knots++;
            float gone = 0f;
            for (int i = 1; i < path.Count; i++) gone += (path[i] - path[i - 1]).magnitude;
            from += gone;
            laid.metres += gone;
            laid.stretches++;
        }
    }

    static Vector3[] Pole(Vector2 on, Vector2 side, Vector3 foot, System.Func<Vector2, float> ground)
    {
        Vector2 a = on - side, b = on + side;
        float ya = ground(a), yb = ground(b), lift = Mathf.Max(0f, ground(on) - (ya + yb) * 0.5f) + GirthRopeKit.RungThick * 0.8f;
        return new[] { new Vector3(a.x, ya + lift, a.y) - foot, new Vector3(b.x, yb + lift, b.y) - foot };
    }

    static void Rungs(Laid laid, CityPlan plan, CityStreet s, KitCity kit, CityBlocks blocks, List<Vector2> line, System.Func<Vector2, float> ground)
    {
        var poles = new List<Vector3[]>();
        Vector3 foot = default;
        float half = s.way.halfWidth - In, wait = 0f, gone = 0f;
        for (int k = 1; k < line.Count; k++)
        {
            Vector2 way = line[k] - line[k - 1], side = Side(line, k);
            float far = way.magnitude, grade = Mathf.Abs(ground(line[k]) - ground(line[k - 1])) / Mathf.Max(0.1f, far), every = Mathf.Clamp(RungRise / Mathf.Max(grade, 0.01f), ClosestRungs, FarthestRungs);
            gone += far;
            if (poles.Count > 0 && gone > Stretch) Climbed();
            if (grade < RungsFrom)
            {
                wait = 0f;
                continue;
            }
            for (; wait < far; wait += every)
            {
                var on = line[k - 1] + way * (wait / far);
                if (Open(plan, s, on, 0f)) continue;
                if (poles.Count == 0) (foot, gone) = (new Vector3(on.x, ground(on), on.y), 0f);
                poles.Add(Pole(on, side * half, foot, ground));
                laid.rungs++;
            }
            wait -= far;
        }
        if (poles.Count > 0) Climbed();
        void Climbed()
        {
            Put(blocks, GirthRopeKit.Rungs(kit.id, poles, laid.rungs), foot);
            poles.Clear();
        }
    }
}
