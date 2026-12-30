using System.Collections.Generic;
using UnityEngine;

// A great city's field walls laid on its hinterland (C96, the user: "Smooth them first"): along every edge of the hinterland's field plots (Hinterland.plots, each edge once) a low wall of the city's own stuff (BoneFieldWall), broken where a way crosses it (WayClear past its half width) or a stream keeps its bank (where the water's dirt stays) or a farmstead stands (FarmsteadClear) or the ground is a bank or a cut face (Lies), each unbroken run one recipe laid on the ground at its start, its lengths at their own ground, so the fields' straight edges read as lines from the air and over the 4 m ground grid's colours.
public static class CityFieldWalls
{
    public const float Step = BoneFieldWall.Step, WayClear = 1.5f, FarmsteadClear = 22f, Joined = 0.5f, SteepestAlong = 0.7f, SteepestAcross = 0.6f;

    public static bool Lays(CityPlan plan) => plan != null && plan.theme != null && Hinterland.SharesOf(plan.theme.id) is { settlements: true };

    public sealed class Said
    {
        public int edges, runs, lengths;

        public override string ToString() => $"{edges} field edges walled in {runs} runs, {lengths * Step:0} m of wall";
    }

    public static Said Lay(CityPlan plan, Hinterland hinterland, CityBlocks blocks, System.Func<Vector2, float> ground, IReadOnlyList<Way> drawn, System.Func<Vector2, bool> stream = null)
    {
        var said = new Said();
        if (!Lays(plan) || hinterland == null) return said;
        var farms = new List<Vector2>();
        foreach (var p in hinterland.places) if (p.kind == HinterlandPlaceKind.Farmstead) farms.Add(p.at);
        var done = new HashSet<(long, long)>();
        foreach (var plot in hinterland.plots)
        {
            var c = plot.Corners;
            for (int k = 0; k < 4; k++)
            {
                var a = c[k];
                var b = c[(k + 1) % 4];
                long ka = Key(a), kb = Key(b);
                if (!done.Add(ka < kb ? (ka, kb) : (kb, ka))) continue;
                said.edges++;
                Edge(plan.theme.id, a, b, blocks, ground, drawn, farms, stream, said);
            }
        }
        return said;
    }

    static long Key(Vector2 p) => ((long)Mathf.RoundToInt(p.x / Joined) << 32) ^ (uint)Mathf.RoundToInt(p.y / Joined);

    static void Edge(string city, Vector2 a, Vector2 b, CityBlocks blocks, System.Func<Vector2, float> ground, IReadOnlyList<Way> drawn, List<Vector2> farms, System.Func<Vector2, bool> stream, Said said)
    {
        float length = (b - a).magnitude;
        int n = Mathf.FloorToInt(length / Step);
        if (n < 1) return;
        var e = (b - a) / length;
        int from = -1;
        for (int k = 0; k <= n; k++)
        {
            bool clear = k < n && stream?.Invoke(a + e * ((k + 0.5f) * Step)) != true && Clear(a + e * ((k + 0.5f) * Step), drawn, farms) && Lies(a + e * ((k + 0.5f) * Step), e, ground);
            if (clear && from < 0) from = k;
            if (!clear && from >= 0)
            {
                Run(city, a + e * (from * Step), e, k - from, blocks, ground, said);
                from = -1;
            }
        }
    }

    static bool Lies(Vector2 p, Vector2 e, System.Func<Vector2, float> ground)
    {
        Vector2 on = e * (Step * 0.5f), side = new(e.y, -e.x);
        float here = ground(p);
        return Mathf.Abs(ground(p + on) - here) < SteepestAlong * on.magnitude && Mathf.Abs(ground(p - on) - here) < SteepestAlong * on.magnitude && Mathf.Abs(ground(p + side) - ground(p - side)) < SteepestAcross * 2f;
    }

    static bool Clear(Vector2 p, IReadOnlyList<Way> drawn, List<Vector2> farms)
    {
        foreach (var f in farms) if ((f - p).sqrMagnitude < FarmsteadClear * FarmsteadClear) return false;
        if (drawn != null)
            foreach (var w in drawn)
                if (w.kind != WayKind.Bridge && w.Near(p) && w.NearestWithin(p, w.halfWidth + WayClear, out float d, out _) && d < w.halfWidth + WayClear) return false;
        return true;
    }

    static void Run(string city, Vector2 start, Vector2 e, int lengths, CityBlocks blocks, System.Func<Vector2, float> ground, Said said)
    {
        float baseY = ground(start + e * (Step * 0.5f));
        var rise = new List<float>();
        for (int k = 0; k < lengths; k++) rise.Add(ground(start + e * ((k + 0.5f) * Step)) - baseY);
        var recipe = KitBuildings.FieldWall(city, rise, Mathf.RoundToInt(start.x * 3f) * 7919 + Mathf.RoundToInt(start.y * 3f));
        if (recipe == null) return;
        var front = new Vector2(e.y, -e.x);
        var corner = start + front * (BoneFieldWall.Wide * 0.5f);
        blocks.kits.Add(new CityBlocks.Laid(recipe, new Vector3(corner.x, baseY, corner.y), CityBlocks.Facing(front), false));
        said.runs++;
        said.lengths += lengths;
    }
}
