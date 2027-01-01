// The great fall's path walked by the player's own body (688): on the island as the game raises it, with all that is solid there, and nothing to stand on but a strip along the path, a body comes from the shore behind the water, out on the far side and up onto the heath, and the same way back.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable, Category("Long")]
public class GreatFallWalkTests
{
    const float Strip = 2.4f, Cell = 0.25f, Near = 0.6f;

    static bool Crosses(List<Vector2> way, Vector3 a, Vector3 b, Vector3 c)
    {
        var (lo, hi) = (Vector3.Min(a, Vector3.Min(b, c)), Vector3.Max(a, Vector3.Max(b, c)));
        return way.Any(p => p.x > lo.x - Strip && p.x < hi.x + Strip && p.y > lo.z - Strip && p.y < hi.z + Strip);
    }

    internal static List<Vector2> Evenly(List<Vector2> way)
    {
        var to = new List<Vector2> { way[0] };
        for (int k = 1; k < way.Count; k++)
        {
            int parts = Mathf.CeilToInt((way[k] - way[k - 1]).magnitude);
            for (int n = 1; n <= parts; n++) to.Add(Vector2.Lerp(way[k - 1], way[k], n / (float)parts));
        }
        return to;
    }

    internal static HeldPlaces Walked(HeldPlaces.Asked island, List<Vector2> way, Vector3 from)
    {
        bool Off(float x, float z) => way.All(p => (p - new Vector2(x, z)).sqrMagnitude > Strip * Strip);
        var a = new HeldPlaces.Asked { name = "the path", cell = Cell, edgeIsFree = false, water = island.water, ground = (x, z) => Off(x, z) ? float.NaN : island.ground(x, z) };
        (a.lo, a.hi) = (new Vector2(way.Min(p => p.x), way.Min(p => p.y)) - Vector2.one * (Strip + 1f), new Vector2(way.Max(p => p.x), way.Max(p => p.y)) + Vector2.one * (Strip + 1f));
        foreach (var solid in island.solids)
        {
            var near = new HeldPlaces.Solid(solid.name);
            var t = solid.triangles;
            for (int k = 0; k + 2 < t.Count; k += 3) if (Crosses(way, t[k], t[k + 1], t[k + 2])) near.Face(t[k], t[k + 1], t[k + 2]);
            if (near.triangles.Count > 0) a.solids.Add(near);
        }
        a.from.Add(from);
        return new HeldPlaces(a);
    }

    [TestCase(1)]
    [TestCase(2)]
    [TestCase(8)]
    public void ABodyGoesTheWholeWayAndBack(int world) => Goes(world);

    [TestCase(1)]
    [TestCase(2)]
    [TestCase(8)]
    public void ABodyGoesTheWholeWayAndBackBySlabs(int world)
    {
        bool was = IslandWorld.Current.PathSteps;
        IslandWorld.Current.PathSteps = true;
        try { Goes(world); }
        finally { IslandWorld.Current.PathSteps = was; }
    }

    static void Goes(int world)
    {
        var source = MadeIslands.Use(IslandWorld.Current);
        int key = GreatFallSite.KeyOf(source, world);
        Assert.That(key, Is.Not.Zero);
        var raised = HeldIsland.Raised(HeldAsked.Plan(world, key.ToString()), world);
        var land = raised.Of<RiverRaisingStep.Made>().land;
        var great = land.great;
        var way = Evenly(great.way);
        var island = HeldIsland.Asked(raised, "the great fall", Cell);
        float Feet(Vector2 p) => great.Stands(p, great.fall.foot + 3f, out float ledge) ? ledge : land.At(p).ground;
        Vector3 At(Vector2 p) => new(p.x, Feet(p), p.y);
        bool all = true;
        foreach (bool back in new[] { false, true })
        {
            var along = back ? Enumerable.Reverse(way).ToList() : way;
            var walked = Walked(island, along, At(along[0]) + Vector3.up * 0.2f);
            int come = 0;
            while (come < along.Count && Comes(walked, At(along[come]))) come++;
            TestContext.Out?.WriteLine($"world {world}, {(back ? "back" : "there")}: {come} of {along.Count}{(come < along.Count ? $", stopped at {great.In(along[come])}, {Feet(along[come]):0.0} m up; there: {Stands(walked, At(along[come]))}" : "")}");
            all &= come == along.Count;
        }
        Assert.That(all, "the whole way there and back");
    }

    internal static string Stands(HeldPlaces walked, Vector3 at)
    {
        var said = new List<string>();
        foreach (var solid in walked.asked.solids)
        {
            var t = solid.triangles;
            float low = float.MaxValue, high = float.MinValue;
            for (int k = 0; k < t.Count; k++)
                if (new Vector2(t[k].x - at.x, t[k].z - at.z).magnitude < 1.5f) (low, high) = (Mathf.Min(low, t[k].y - at.y), Mathf.Max(high, t[k].y - at.y));
            if (high > low) said.Add($"{solid.name} from {low:0.0} to {high:0.0}");
        }
        return string.Join(", ", said);
    }

    internal static bool Comes(HeldPlaces walked, Vector3 at)
    {
        for (int k = 0; k < 9; k++)
            if (walked.ComeTo(at + new Vector3((k % 3 - 1) * Near, 0f, (k / 3 - 1) * Near))) return true;
        return false;
    }
}
