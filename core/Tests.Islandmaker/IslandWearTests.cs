// An island worn by its age and its weather side (experiment #1301): off, young, or of a landform that does not wear, its ground is today's to the bit; old, its slopes facing the weather are cut into valleys running to the sea, with cliffs between their mouths, while its lee keeps today's smooth shield (a ridge's sides face the weather by its line and a twin's by each lobe's middle, not by the bearing from the island's middle, so their lee by that bearing holds some of their weather side); it keeps its landings; the cone is young and the jungle old; the switch leaves a recipe alone when off and Fitted carries the wear to a recipe rolled again.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class IslandWearTests
{
    static readonly Vector2 Weather = WorldSites.WeatherFrom(1);

    static IslandRecipe Of(string biome, Landform form, IslandScale scale = IslandScale.Medium)
    {
        var b = Biomes.All.First(x => x.id == biome);
        for (int s = 1; s < 500; s++)
        {
            var r = IslandRecipe.Of(b, 1301 * 1000 + s, scale);
            if (r.form == form) return r;
        }
        Assert.Fail($"no {form} {biome} in 500 seeds");
        return null;
    }

    static float[] Grid(IslandShape shape, int n)
    {
        float reach = shape.recipe.Reach;
        var h = new float[n * n];
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++) h[y * n + x] = shape.Height(new Vector2(-reach + 2f * reach * x / (n - 1), -reach + 2f * reach * y / (n - 1)));
        return h;
    }

    static float Departure(IslandShape worn, IslandShape today, bool windward)
    {
        float reach = today.recipe.Reach, sum = 0f;
        int n = 0;
        for (int y = 0; y < 80; y++)
            for (int x = 0; x < 80; x++)
            {
                var p = new Vector2(-reach + 2f * reach * x / 79f, -reach + 2f * reach * y / 79f);
                float facing = Vector2.Dot(p.normalized, Weather);
                if (windward ? facing < 0.5f : facing > -0.5f) continue;
                float a = today.Height(p);
                if (a <= 1f) continue;
                sum += Mathf.Abs(worn.Height(p) - a);
                n++;
            }
        return sum / Mathf.Max(n, 1) / today.recipe.peak;
    }

    [Test]
    public void UnwornYoungOrUnwearingGroundIsTodaysToTheBit()
    {
        var dome = Of("jungle", Landform.Dome);
        var today = Grid(new IslandShape(dome), 61);
        Assert.IsFalse(dome.worn);
        CollectionAssert.AreEqual(today, Grid(new IslandShape(dome.WornAt(Weather, 0.1f)), 61), "young");
        CollectionAssert.AreEqual(today, Grid(new IslandShape(dome.WornAt(Weather, IslandShape.YoungBelow)), 61), "at the young line");
        var mesa = Of("organ", Landform.Mesa);
        CollectionAssert.AreEqual(Grid(new IslandShape(mesa), 61), Grid(new IslandShape(mesa.WornAt(Weather, 0.95f)), 61), "a mesa does not wear");
    }

    [Test]
    public void AnOldIslandIsCutOnItsWeatherSideAndKeepsItsLeeAndItsLandings()
    {
        foreach (var (biome, form) in new[] { ("jungle", Landform.Dome), ("cone", Landform.Dome), ("pines", Landform.Dome), ("thorn", Landform.Ridge), ("palms", Landform.Twins) })
        {
            var r = Of(biome, form);
            var today = new IslandShape(r);
            var old = new IslandShape(r.WornAt(Weather, 0.9f));
            float wind = Departure(old, today, true), lee = Departure(old, today, false);
            Assert.Greater(wind, 0.02f, $"{biome} {form}: the weather side cut");
            Assert.Greater(wind, lee * (form == Landform.Dome ? 3f : 1.5f), $"{biome} {form}: the weather side more than the lee ({wind:0.000} against {lee:0.000})");
            Assert.IsTrue(IslandCheck.Fit(old), $"{biome} {form}: fit");
            Assert.GreaterOrEqual(IslandCheck.Landings(old).Count, IslandCheck.Landings(today).Count, $"{biome} {form}: landings");
            var middle = new IslandShape(r.WornAt(Weather, 0.6f));
            float mid = Departure(middle, today, true);
            Assert.Greater(mid, 0f, $"{biome} {form}: a middle age cuts a little");
            Assert.Less(mid, wind, $"{biome} {form}: less than an old one");
        }
    }

    [Test]
    public void OldWeatherShoresStandAsCliffsBetweenTheValleyMouths()
    {
        var r = Of("jungle", Landform.Dome);
        var old = new IslandShape(r.WornAt(Weather, 0.95f));
        int cliffs = 0, floors = 0;
        for (int b = 0; b < 360; b += 2)
        {
            var d = IslandShape.Compass(b);
            if (Vector2.Dot(d, Weather) < 0.7f) continue;
            float s = 0f;
            while (old.Inland(d * (s + 1f), out _) > 0f && s < r.Reach) s += 1f;
            var at = d * (s - 2f);
            if (old.BeachAt(at) > 0.3f) continue;
            if (old.CliffAt(at, old.BeachAt(at)) > 0.5f) cliffs++;
            else floors++;
        }
        Assert.Greater(cliffs, 0, "cliffs on the weather shore");
        Assert.Greater(floors, 0, "valley mouths open between them");
    }

    [Test]
    public void TheConeIsYoungAndTheJungleOld()
    {
        var cone = Biomes.All.First(b => b.id == "cone");
        var jungle = Biomes.All.First(b => b.id == "jungle");
        for (int s = 0; s < 200; s++)
        {
            Assert.Less(IslandRecipe.AgeOf(cone, s), IslandShape.YoungBelow);
            Assert.Greater(IslandRecipe.AgeOf(jungle, s), 0.5f);
            Assert.AreEqual(IslandRecipe.AgeOf(jungle, s), IslandRecipe.AgeOf(jungle, s));
        }
    }

    [Test]
    public void TheSwitchLeavesARecipeAloneWhenOffAndFittedCarriesTheWear()
    {
        var r = Of("jungle", Landform.Dome);
        IslandWear.On = false;
        Assert.AreSame(r, IslandWear.Of(r, 1));
        Assert.IsTrue(IslandWear.Given(new[] { "x", IslandWear.Asked }));
        Assert.IsFalse(IslandWear.Given(new[] { "x" }));
        var worn = r.Worn(Weather);
        Assert.IsTrue(worn.worn);
        Assert.AreEqual(IslandRecipe.AgeOf(r.biome, r.seed), worn.age);
        Assert.IsTrue(IslandMaker.Fitted(worn, out _).recipe.worn);
    }
}
