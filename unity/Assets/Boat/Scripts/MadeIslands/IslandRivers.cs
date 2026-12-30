using System.Collections.Generic;
using UnityEngine;

// The ordinary islands' streams made rivers by the river rules (#1756, -river-to-follow): each line the island maker lets water run down, the longest first, handed to RiverRules, and the island's ground wrapped in a RiverGround. A line that comes over a cliff becomes a river from the cliff's foot on. Left as they are: a great city's island, a gorge with its own falls, a line too short to walk, one that runs through a place somebody lives, and all past what one island's wait allows.
public static class IslandRivers
{
    public const float Shortest = 140f, MostOfAll = 2600f, FromAPlace = 22f, APlace = 45f, IntoTheSea = 16f, LeastDrop = 1.5f, Cliff = 0.42f, CliffOver = 26f;
    public const float ClearOf = 0.8f;
    public const int MostLines = 3, Every = 6;

    public enum Left { No, City, Gorge, Short, Cliff, Lived, Flat, Enough }

    static readonly string[] north = { "downs", "moor", "pines", "thorn" }, warm = { "jungle", "palms", "bamboo", "mangrove", "birdmount", "organ" };

    public static RiverGround Of(IslandShape shape, IslandSites sites, IMadeGround ground, List<(GorgePlan line, Left why)> said = null)
    {
        if (sites?.city != null || shape.rivers.Count == 0) return null;
        float Height(Vector2 p) => ground.Shape(p, out _, out _, out _);
        var taken = new List<RiverCourse>();
        float all = 0f;
        var lines = shape.rivers.ConvertAll(r => r.plan);
        lines.RemoveAll(l => l.HasGorge && Tell(said, l, Left.Gorge));
        for (int k = 0; k < lines.Count; k++) lines[k] = Under(lines[k], said);
        lines.RemoveAll(l => l == null);
        lines.Sort((a, b) => Long(b).CompareTo(Long(a)));
        foreach (var line in lines)
        {
            var why = WhyNot(sites, ground, line, taken.Count, all);
            said?.Add((line, why));
            if (why != Left.No) continue;
            all += Long(line);
            int seed = shape.recipe.seed * 31 + 1756 + 100 * taken.Count;
            taken.Add(new RiverCourse("stream " + (taken.Count + 1), seed, RiverRules.Down(Line(line), Height)) { plain = true, finely = taken.Count == 0 });
        }
        if (taken.Count == 0) return null;
        var stills = new List<RiverStill>();
        foreach (var course in taken) stills.Add(RiverRules.Head(course));
        var land = new RiverLand(shape.recipe.seed, Height, taken, stills) { sea = p => ground.GroundAt(p) == MadeLook.Sea, clad = CladOf(shape.recipe.biome.id) };
        foreach (var course in taken) RiverRules.WithFalls(land, course);
        return new RiverGround(ground, land, true);
    }

    public static void Give(IslandPlan plan, IslandShape shape, IslandSites sites)
    {
        if (Of(shape, sites, plan.made) is not { } rivered) return;
        plan.made = rivered;
        if (plan.planted == null) return;
        foreach (var course in rivered.land.courses)
            for (int k = Every; k < course.steps.Length; k += Every)
                plan.planted.Add(course.steps[k - Every].at, course.steps[k].at, course.steps[k].half + ClearOf);
        foreach (var still in rivered.land.stills) plan.planted.rounds.Add(new PlantedIsland.Round { at = still.at, reach = Mathf.Max(still.half.x, still.half.y) + ClearOf });
    }

    static RiverClad CladOf(string biome) => System.Array.IndexOf(north, biome) >= 0 ? RiverClad.North : System.Array.IndexOf(warm, biome) >= 0 ? RiverClad.Warm : RiverClad.Bare;

    static Left WhyNot(IslandSites sites, IMadeGround ground, GorgePlan line, int taken, float all)
    {
        float length = Long(line);
        if (length < Shortest) return Left.Short;
        if (line.river[0].bed - line.river[^1].bed < LeastDrop) return Left.Flat;
        if (Lived(sites, ground, line)) return Left.Lived;
        return taken >= MostLines || taken > 0 && all + length > MostOfAll ? Left.Enough : Left.No;
    }

    static bool Tell(List<(GorgePlan line, Left why)> said, GorgePlan line, Left why)
    {
        said?.Add((line, why));
        return true;
    }

    static GorgePlan Under(GorgePlan line, List<(GorgePlan line, Left why)> said)
    {
        int from = 0;
        for (int k = 0; k < line.river.Count; k++)
        {
            float gone = 0f;
            for (int n = k + 1; n < line.river.Count && gone < CliffOver; n++)
            {
                gone += (line.river[n].at - line.river[n - 1].at).magnitude;
                if (gone >= CliffOver * 0.5f && line.river[k].bed - line.river[n].bed > Cliff * Mathf.Max(gone, CliffOver)) from = n;
            }
        }
        if (from == 0) return line;
        var under = new GorgePlan();
        under.river.AddRange(line.river.GetRange(from, line.river.Count - from));
        if (Long(under) >= Shortest) return under;
        Tell(said, line, Long(line) < Shortest ? Left.Short : Left.Cliff);
        return null;
    }

    static bool Lived(IslandSites sites, IMadeGround ground, GorgePlan line)
    {
        foreach (var p in line.river)
        {
            if (sites != null && sites.sites.Exists(s => s.type.kind == SiteKind.Settlement && (s.at - p.at).magnitude < APlace)) return true;
            if (ground is not HomesLand homes) continue;
            if (Built(homes, p.at)) return true;
        }
        return false;
    }

    static bool Built(HomesLand homes, Vector2 round)
    {
        for (int k = 0; k < 9; k++)
            if (homes.Bare(round + new Vector2(k % 3 - 1, k / 3 - 1) * FromAPlace)) return true;
        return false;
    }

    public static float Long(GorgePlan line)
    {
        float sum = 0f;
        for (int k = 1; k < line.river.Count; k++) sum += (line.river[k].at - line.river[k - 1].at).magnitude;
        return sum;
    }

    static List<Vector2> Line(GorgePlan plan)
    {
        const float Apart = 12f;
        var line = new List<Vector2> { plan.river[0].at };
        for (int k = 1; k < plan.river.Count; k++)
            if (k == plan.river.Count - 1 || (plan.river[k].at - line[^1]).magnitude >= Apart) line.Add(plan.river[k].at);
        if (line.Count > 1 && plan.river[^1].bed < 0.5f) line.Add(line[^1] + (line[^1] - line[^2]).normalized * IntoTheSea);
        return line;
    }
}
