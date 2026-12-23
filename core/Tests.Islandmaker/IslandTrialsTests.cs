// The trials of a made island's ground (experiments #1208 and #1300): with both off nothing is asked and every island of seed 1 is the ground it was, bit for bit; and, for each trial's own tests, a world laid out afresh with a trial on, each island beside its recipe with it off; and what an island's landings and ways come to.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public sealed class TrialIsland
{
    public int seed;
    public PlacedIsland placed;
    public IslandRecipe off, on;
    public SiteGrant grant;
}

public static class IslandTrialsAsked
{
    public static List<TrialIsland> Of(int seed, bool spits, bool slides)
    {
        var placed = IslandLayout.All(seed, IslandWorld.Current.HandMade(seed));
        var sites = WorldSites.Make(seed, placed);
        var was = placed.ToDictionary(p => p.key, p => p.recipe);
        IslandTrials.Ask(seed, placed, sites, spits, slides);
        return placed.Where(p => IslandTrials.Asked(p.recipe)).Select(p => new TrialIsland { seed = seed, placed = p, off = was[p.key], on = p.recipe, grant = sites.GrantOf(p) }).ToList();
    }

    public static IEnumerable<TrialIsland> Some(int seed, int count, bool spits, bool slides) =>
        Of(seed, spits, slides).OrderBy(i => Seeded.Unit(seed, i.placed.key, 1208)).Take(count);

    public static ulong Digest(IslandShape shape)
    {
        ulong h = 1469598103934665603UL;
        float reach = shape.recipe.Reach, step = reach / 60f;
        for (float y = -reach; y <= reach; y += step)
            for (float x = -reach; x <= reach; x += step)
            {
                var p = new Vector2(x, y);
                h = (h ^ (uint)BitConverter.SingleToInt32Bits(shape.Height(p))) * 1099511628211UL;
                h = (h ^ (uint)shape.GroundAt(p)) * 1099511628211UL;
            }
        return h;
    }

    public static (int ways, int overGrade, int allowed) Ways(IslandShape shape)
    {
        int ways = 0, over = 0, allowed = 0;
        foreach (var w in shape.ways)
        {
            if (w.kind == WayKind.Bridge) continue;
            ways++;
            allowed += w.steps + 2;
            for (int k = 1; k < w.points.Count; k++)
            {
                float run = new Vector2(w.points[k].x - w.points[k - 1].x, w.points[k].z - w.points[k - 1].z).magnitude;
                if (run >= 1e-3f && Mathf.Abs(w.points[k].y - w.points[k - 1].y) > run * w.grade + 1e-3f) over++;
            }
        }
        return (ways, over, allowed);
    }

    public static double MillisecondsOf(Action work)
    {
        const string Named = "an island trial timed";
        Cost.CountThisThread();
        double Spent() => Cost.SpentSince(Array.Empty<long>(), n => n == Named);
        double best = double.MaxValue;
        for (int run = 0; run < 3; run++)
        {
            double before = Spent();
            using (Cost.Of(Named)) work();
            best = Math.Min(best, Spent() - before);
        }
        return best;
    }
}

public class IslandTrialsTests
{
    const ulong SeedOnesGround = 7923951774368816664UL;

    [Test]
    public void OffEveryIslandOfSeedOneIsAsItWasToTheBit()
    {
        Assert.IsFalse(SandSpits.On || SlidFlank.On, "both trials are off unless asked for");
        var placed = IslandLayout.All(1, IslandWorld.Current.HandMade(1));
        var sites = WorldSites.Make(1, placed);
        IslandTrials.Ask(1, placed, sites);
        Assert.IsFalse(placed.Any(p => IslandTrials.Asked(p.recipe)));
        ulong h = 1469598103934665603UL;
        void Mix(float v) => h = (h ^ (uint)BitConverter.SingleToInt32Bits(v)) * 1099511628211UL;
        foreach (var p in placed.Where(p => !p.recipe.Grown))
        {
            var shape = new IslandShape(p.recipe);
            float reach = p.recipe.Reach, step = reach / 12f;
            for (float y = -reach; y <= reach; y += step)
                for (float x = -reach; x <= reach; x += step)
                {
                    var at = new Vector2(x, y);
                    float height = shape.Height(at, out float inland, out bool lake), beach = shape.BeachAt(at);
                    Mix(height);
                    Mix(inland);
                    Mix(beach);
                    Mix(shape.CliffAt(at, beach));
                    Mix(shape.ReefAt(at, inland));
                    h = (h ^ ((uint)shape.GroundAt(at) + (lake ? 100u : 0u))) * 1099511628211UL;
                }
        }
        Assert.AreEqual(SeedOnesGround, h, "the ground of develop before the trials, on every island of seed 1 but its cities' own");
    }
}
