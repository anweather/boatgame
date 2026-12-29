using System.Collections.Generic;
using UnityEngine;

// The pieces of a street on the giant's back (#1794), as building kit recipes: a stretch of great rope laid along a line and bound down every few metres, with the knot it ends in, and a run of thicket poles to climb by. Where they lie: City/Look/GirthRopes.
public static class GirthRopeKit
{
    public const string Name = "a girth rope";
    public const float Bound = 3.6f, KnotTwice = 2.6f, Lashing = 0.028f, RungThick = 0.075f;

    static KitRecipe Begun(string city, int seed) => new(city, Name, BuildingRole.Street, true, 0f, 0f, seed);

    static KitRecipe Shut(KitRecipe r)
    {
        r.Shut("a rope over the ground: stepped over");
        return r;
    }

    public static KitRecipe Rope(string city, IReadOnlyList<Vector3> path, float round, float from, bool ends, int seed)
    {
        var r = Begun(city, seed);
        var g = new Grown(r) { thrifty = true };
        GiantGrowth.Laid(g, path, round, 3, false, from);
        float gone = 0f, next = Bound * 0.5f;
        g.shown = GrownShown.Whole;
        for (int i = 1; i < path.Count; i++)
        {
            var way = path[i] - path[i - 1];
            for (; next <= gone + way.magnitude; next += Bound) GiantGrowth.Turns(g, path[i - 1] + way.normalized * (next - gone), way, round, 3, Lashing);
            gone += way.magnitude;
        }
        g.shown = GrownShown.Always;
        if (ends) GiantGrowth.Fist(g, path[^1] + Vector3.up * round, round * KnotTwice, seed + 1, false);
        return Shut(r);
    }

    public static KitRecipe Rungs(string city, List<Vector3[]> poles, int seed)
    {
        var r = Begun(city, seed);
        var g = new Grown(r) { thrifty = true };
        for (int k = 0; k < poles.Count; k++)
        {
            string look = (seed + k * 7) % 5 < 2 ? GiantGrowth.WornThicket : GiantGrowth.Thicket;
            g.Tube(poles[k], _ => RungThick, 6, (_, _) => look);
        }
        return Shut(r);
    }
}
