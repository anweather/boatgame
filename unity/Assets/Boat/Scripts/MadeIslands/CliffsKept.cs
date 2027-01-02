// What an island's broken cliffs leave as it is (#1660): the ground under every way, site, landing, stream, lake, field, city and tree of a made island, and the home island's village, path, streams and trees; and which rock an island's cliffs are.
using System.Collections.Generic;
using UnityEngine;

public static class CliffsKept
{
    public const float WayBeside = 1.5f, WayFades = 2.2f, SiteBeside = 2f, SiteFades = 6f, SiteMiddle = 6f, GentlestKept = 0.9f, LandingRound = 25f, BesideWater = 1f, WallBeside = 2f, TreeRound = 1.3f, TreeFades = 0.6f;

    static readonly List<Vector2> None = new();

    public static string RockOf(string biome) => biome switch
    {
        "downs" => "chalk",
        "thorn" or "dam" => "sandstone",
        "organ" => WallSets.Columns,
        "pines" => "granite",
        _ => "basalt",
    };

    public static LayerPage PageOf(string biome) => biome switch
    {
        "downs" => LayerPage.ChalkWithFlints,
        "thorn" or "birdmount" or "rust" or "dam" => LayerPage.SandstoneLedges,
        "pines" => LayerPage.JointedGranite,
        "organ" => LayerPage.OrganPipes,
        "geode" => LayerPage.GeodeCrust,
        "jungle" or "cone" or "moor" or "bamboo" or "ashgarden" or "glowmoss" or "palms" => LayerPage.BasaltFlows,
        _ => null,
    };

    public const float WetFrom = 0.6f;

    public static List<KeptRound> Of(MadeGround ground, IslandSites sites, IEnumerable<ForestTrees.Tree> trees, IEnumerable<GrownPalm> palms, System.Func<Vector2, bool> built, int n, float step, List<Vector3> trail = null)
    {
        var standing = new List<Vector2>();
        foreach (var t in trees) standing.Add(t.Local);
        foreach (var p in palms) standing.Add(p.Foot);
        return Of(ground, ground, sites, standing, null, built, n, step, trail);
    }

    public static List<KeptRound> Of(MadeGround ground, IMadeGround drawn, IslandSites sites, List<Vector2> trees, List<Vector2> palms, System.Func<Vector2, bool> built, int n, float step, List<Vector3> trail = null)
    {
        var kept = new List<KeptRound>();
        var shape = ground.shape;
        float half = ground.reach;
        void Lay(Vector2 at, float whole, float fades, bool stays) => kept.Add(new KeptRound(new Vector3(at.x, High(at), at.y), whole, fades, stays));
        void Round(Vector2 at, float whole, float fades) => Lay(at, whole, fades, false);
        void Flat(Vector2 middle, float round)
        {
            for (float z = -round; z <= round; z += step)
                for (float x = -round; x <= round; x += step)
                {
                    var at = middle + new Vector2(x, z);
                    if (x * x + z * z > round * round || Mathf.Abs(at.x) > half - step || Mathf.Abs(at.y) > half - step) continue;
                    if (Gentle(at)) Round(at, step * 0.75f, WayFades);
                }
        }
        float High(Vector2 at) => drawn.Shape(at, out _, out _, out _);
        bool Gentle(Vector2 at)
        {
            float u = High(at + new Vector2(2f, 0f)) - High(at - new Vector2(2f, 0f)), v = High(at + new Vector2(0f, 2f)) - High(at - new Vector2(0f, 2f));
            return u * u + v * v < 16f * GentlestKept * GentlestKept;
        }
        foreach (var w in shape.ways) Line(w.points, w.halfWidth + WayBeside, Round);
        if (trail != null) Line(trail, PlantedIsland.TroddenHalf + WayBeside, Round);
        if (sites != null)
            foreach (var site in sites.sites)
            {
                Flat(site.at, site.type.radius + SiteBeside);
                Round(site.at, Mathf.Min(site.type.radius + SiteBeside, SiteMiddle), SiteFades);
                foreach (var mouth in site.mouths) Round(mouth.at, mouth.width + SiteBeside, SiteFades);
            }
        if (sites?.city is { } city)
        {
            foreach (var s in city.streets) Line(s.way.points, s.way.halfWidth + WayBeside, Round);
            foreach (var a in city.areas)
                if (a.radius > 0f) Round(a.at, a.radius + WayBeside, WayFades);
            foreach (var p in city.plots)
                if (CityClear.Drawn(p)) Round(p.Building, new Vector2(p.BuildingWidth, p.BuildingDepth).magnitude * 0.5f, WayFades);
        }
        foreach (var l in IslandCheck.Landings(shape))
        {
            Flat(l.shore, LandingRound);
            Round(l.shore, SiteMiddle, SiteFades);
        }
        foreach (var at in trees) Round(at, TreeRound, TreeFades);
        foreach (var at in palms ?? None) Lay(at, TreeRound, TreeFades, true);
        UnderRiverWalls(drawn, Round);
        var wet = Wet(ground, drawn, n, step);
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                var at = new Vector2(i * step - half, j * step - half);
                var g = MadeGround.GroundOf(ground.GroundAt(at));
                if (g == IslandGround.Road || wet[j * n + i] || g == IslandGround.Field || (built != null && built(at) && Gentle(at))) Round(at, step * 0.75f, WayFades);
            }
        return kept;
    }

    static void UnderRiverWalls(IMadeGround drawn, System.Action<Vector2, float, float> round)
    {
        if (RiverGround.In(drawn)?.land is not { } river) return;
        foreach (var wall in river.walls)
            if (wall.great == null) Line(wall.line.ConvertAll(p => new Vector3(p.x, 0f, p.y)), WallBeside, round);
    }

    static bool[] Wet(MadeGround ground, IMadeGround drawn, int n, float step)
    {
        Vector2 At(int k) => new(k % n * step - ground.reach, k / n * step - ground.reach);
        var wet = new bool[n * n];
        for (int k = 0; k < wet.Length; k++) wet[k] = MadeGround.GroundOf(ground.GroundAt(At(k))) is IslandGround.River or IslandGround.Lake;
        LetPuddlesGo(wet, n, Mathf.CeilToInt(PuddleMost / (step * step)));
        if (RiverGround.In(drawn)?.land is not { } river) return wet;
        for (int k = 0; k < wet.Length; k++) wet[k] |= river.Reached(At(k)) && river.WaterNear(At(k), 0f, BesideWater);
        return wet;
    }

    public const float ViewKept = 4.5f;

    public static void Footpath(List<KeptRound> kept, PlantedIsland planted, IMadeGround drawn)
    {
        void Round(Vector2 at, float whole, float fades) => kept.Add(new KeptRound(new Vector3(at.x, drawn.Shape(at, out _, out _, out _), at.y), whole, fades));
        foreach (var run in planted.trodden) Line(run.ConvertAll(p => new Vector3(p.x, 0f, p.y)), PlantedIsland.TroddenHalf + WayBeside, Round);
        if (planted.view.HasValue) Round(planted.view.Value, ViewKept, WayFades);
    }

    public const float PuddleMost = 130f;

    static float Widest(WornPath path)
    {
        float most = 0f;
        foreach (float half in path.halfWide) most = Mathf.Max(most, half);
        return most;
    }

    static void LetPuddlesGo(bool[] wet, int n, int fewest)
    {
        var seen = new bool[wet.Length];
        var line = new List<int>();
        for (int from = 0; from < wet.Length; from++)
        {
            if (!wet[from] || seen[from]) continue;
            line.Clear();
            line.Add(from);
            seen[from] = true;
            for (int at = 0; at < line.Count; at++)
                for (int c = 0; c < 9; c++)
                {
                    int i = line[at] % n + c % 3 - 1, j = line[at] / n + c / 3 - 1, o = j * n + i;
                    if (i < 0 || j < 0 || i >= n || j >= n || !wet[o] || seen[o]) continue;
                    seen[o] = true;
                    line.Add(o);
                }
            if (line.Count >= fewest) continue;
            foreach (int k in line) wet[k] = false;
        }
    }

    public static List<KeptRound> OfHome(IslandPlan plan, IEnumerable<ForestTrees.Tree> trees, float[] heights, int n, float step)
    {
        var standing = new List<Vector2>();
        foreach (var t in trees) standing.Add(t.Local);
        return OfHome(plan, standing, null, heights, n, step);
    }

    public static List<KeptRound> OfHome(IslandPlan plan, List<Vector2> trees, List<Vector2> palms, float[] heights, int n, float step)
    {
        var kept = new List<KeptRound>();
        float half = plan.half;
        float High(Vector2 at) => heights[Mathf.Clamp(Mathf.RoundToInt((at.y + half) / step), 0, n - 1) * n + Mathf.Clamp(Mathf.RoundToInt((at.x + half) / step), 0, n - 1)];
        void Lay(Vector2 at, float whole, float fades, bool stays) => kept.Add(new KeptRound(new Vector3(at.x, High(at), at.y), whole, fades, stays));
        void Round(Vector2 at, float whole, float fades) => Lay(at, whole, fades, false);
        foreach (var path in plan.WornPaths())
        {
            var line = new List<Vector3>();
            foreach (var p in path.line) line.Add(new Vector3(p.x, 0f, p.y));
            Line(line, Widest(path) + WayBeside, Round);
        }
        foreach (var at in trees) Round(at, TreeRound, TreeFades);
        foreach (var at in palms ?? None) Lay(at, TreeRound, TreeFades, true);
        if (plan.Places != null)
            foreach (var place in plan.Places.all) Round(place.local, 14f, SiteFades);
        if (plan.Grown == null) return kept;
        foreach (var s in plan.Grown.streams)
        {
            var line = new List<Vector3>();
            foreach (var p in s.at) line.Add(new Vector3(p.x - plan.centre.x, 0f, p.y - plan.centre.y));
            Line(line, 5f, Round);
        }
        var kepts = new bool[n * n];
        LowWork.For(0, n, j =>
        {
            for (int i = 0; i < n; i++) kepts[j * n + i] = plan.Grown.KeptWeight(new Vector2(i * step - half, j * step - half) + plan.centre) < 1f;
        });
        for (int k = 0; k < kepts.Length; k++)
            if (kepts[k]) Round(new Vector2(k % n * step - half, k / n * step - half), step * 0.75f, WayFades);
        return kept;
    }

    public static List<Vector3> TrailOver(IslandGrowth growth, IslandSites sites) => growth.shape.recipe.Years > 0 && sites?.city == null && growth.trail.points.Count > 1 ? growth.trail.points : null;

    static void Line(List<Vector3> points, float whole, System.Action<Vector2, float, float> round)
    {
        for (int k = 1; k < points.Count; k++)
        {
            Vector2 a = new(points[k - 1].x, points[k - 1].z), b = new(points[k].x, points[k].z);
            int parts = Mathf.Max(1, Mathf.CeilToInt((b - a).magnitude / 2f));
            for (int t = 0; t <= parts; t++) round(Vector2.Lerp(a, b, t / (float)parts), whole, WayFades);
        }
    }
}
