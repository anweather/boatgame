using System.Collections.Generic;
using UnityEngine;

// Washing up's plain rules (B11, R47, from WashUp): when a swimmer in open water far from any boat and any shallows is lost, how weary they grow, where the shallows are, the shores they may come to round the islands near (or the home island's beach), and the darkened edges of the view as alpha.
public static class WashUpPlan
{
    public const float LostAfter = 90f, SignFrom = 45f, BoatWithin = 60f, ShallowWithin = 150f, ShallowDepth = 1.5f;
    public const float DarkFor = 2f, LightFor = 2f, HoursOn = 3f, AboveSea = IslandPlan.WashedUpAbove, Slowest = 0.5f, ShoreReach = 12000f;

    static readonly List<IslandPlan> near = new();

    public static bool InOpenWater(bool swimming, bool hangingOn, bool aboard) => swimming && !hangingOn && !aboard;

    public static float Tick(float adrift, bool inOpenWater, bool farFromAll, float step) => inOpenWater && farFromAll ? adrift + step : 0f;

    public static bool FarFromAll(float nearestBoat, bool shallowsNear) => nearestBoat > BoatWithin && !shallowsNear;

    public static bool IsLost(float adrift) => adrift >= LostAfter;

    public static float Weariness(float adrift) => Mathf.InverseLerp(SignFrom, LostAfter, adrift);

    public static bool ShallowsNear(int seed, Vector2 xz, float within = ShallowWithin, float depth = ShallowDepth)
    {
        IslandPlan.Near(seed, xz, within, near);
        foreach (var plan in near)
        {
            if (plan.HeightOrShips(xz) > -depth) return true;
            for (float r = 25f; r <= within + 0.01f; r += 25f)
            {
                int round = Mathf.Max(8, Mathf.CeilToInt(2f * Mathf.PI * r / 25f));
                for (int k = 0; k < round; k++)
                {
                    float a = k * 2f * Mathf.PI / round;
                    if (plan.HeightOrShips(xz + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * r) > -depth) return true;
                }
            }
        }
        return false;
    }

    public struct Shore
    {
        public Vector3 at;
        public float facing, away;
        public IslandPlan plan;
    }

    public static float Reach = ShoreReach;

    public static List<Shore> ShoresOrHome(int seed, Vector2 from, out bool home) => OrHome(seed, Shores(seed, from, 360, Reach), out home);

    public static List<Shore> OrHome(int seed, List<Shore> found, out bool home)
    {
        home = found.Count == 0;
        return home ? Shores(seed, NewHomeKept.Where is { } moved ? moved.landing : IslandPlan.Home(seed).DockHead) : found;
    }

    public static List<Shore> Shores(int seed, Vector2 from, int bearings = 360, float reach = ShoreReach)
    {
        var all = new List<IslandPlan>();
        IslandPlan.Near(seed, from, reach, all);
        all.Sort((a, b) => ((a.centre - from).magnitude - a.half).CompareTo((b.centre - from).magnitude - b.half));
        var found = new List<Shore>();
        float best = float.MaxValue;
        foreach (var plan in all)
        {
            if ((plan.centre - from).magnitude - plan.half * 1.42f > best) continue;
            for (int k = 0; k < bearings; k++)
            {
                float a = k * 2f * Mathf.PI / bearings;
                var way = new Vector2(Mathf.Sin(a), Mathf.Cos(a));
                if (!Strewn.Edge(plan, way, AboveSea, out var at)) continue;
                float away = (at - from).magnitude;
                best = Mathf.Min(best, away);
                found.Add(new Shore { at = new Vector3(at.x, plan.Height(at), at.y), facing = Mathf.Atan2(-way.x, -way.y) * Mathf.Rad2Deg, away = away, plan = plan });
            }
        }
        found.Sort((a, b) => a.away.CompareTo(b.away));
        return found;
    }

    public static Color32[] Edges(int size)
    {
        var px = new Color32[size * size];
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float dx = (x + 0.5f) / size * 2f - 1f, dy = (y + 0.5f) / size * 2f - 1f;
                float a = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.45f, 1.25f, Mathf.Sqrt(dx * dx + dy * dy)));
                px[y * size + x] = new Color32(0, 0, 0, (byte)(a * 255f));
            }
        return px;
    }
}
