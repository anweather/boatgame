// Views (D36): every biome has sights of its own; an island's first sight has a way to it; every sight is in sight from its vantage and big enough in the eye; nothing is found by luck alone; nearly every island has a vantage that shows something no way reaches; the rope bridge looks down on a cave out of reach; trails mostly keep their sight hidden until near the end; and the same island always gets the same views.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[Category("Long")]
public class ViewsTests
{
    static IEnumerable<(IslandShape, IslandSites)> Islands(int seed)
    {
        for (int k = 0; k < Biomes.All.Length * 2; k++)
        {
            var shape = IslandMaker.Fitted(IslandRecipe.Of(Biomes.All[k % Biomes.All.Length], seed * 977 + k * 131, k < Biomes.All.Length ? IslandScale.Medium : IslandScale.Large), out _);
            yield return (shape, IslandMaker.Settle(shape, SiteGrant.Own));
        }
    }

    [Test]
    public void EveryBiomeHasSightsOfItsOwn()
    {
        foreach (var b in Biomes.All)
        {
            int own = SightTypes.All.Count(t => !t.teaser && t.biomes.Contains(b.id));
            Assert.GreaterOrEqual(own, 3, b.id);
        }
    }

    [Test]
    public void EveryIslandKeepsTheViewRules()
    {
        int islands = 0, lacking = 0;
        foreach (var (shape, plan) in Islands(3))
        {
            islands++;
            var faults = plan.views.Faults(shape);
            if (faults.Remove("no vantage shows anything out of reach")) lacking++;
            Assert.IsEmpty(faults, shape.recipe.Line() + ": " + string.Join("; ", faults));
            Assert.Greater(plan.views.sights.Count, 0, shape.recipe.Line());
        }
        Assert.LessOrEqual(lacking, islands / 10, "islands where no vantage shows anything out of reach");
    }

    [Test]
    public void TheRopeBridgeLooksDownOnACaveOutOfReach()
    {
        int bridges = 0, caves = 0;
        for (int k = 0; k < 60 && bridges < 6; k++)
        {
            var shape = IslandMaker.Fitted(IslandRecipe.Of(Biomes.Find(k % 2 == 0 ? "jungle" : "bamboo"), 300 + k * 17, k % 3 == 0 ? IslandScale.Huge : IslandScale.Large), out _);
            var plan = SitePlanner.Plan(shape, SiteGrant.Own);
            if (!plan.sites.Any(x => x.type.work == SiteWork.Gorge)) continue;
            IslandMaker.Shape(shape, plan);
            if (shape.gorge == null) continue;
            bridges++;
            var falls = plan.views.sights[0];
            Assert.AreEqual("falls", falls.type.id, shape.recipe.Line());
            Assert.AreEqual(VantageKind.Bridge, falls.vantage.kind);
            Assert.AreEqual(ApproachKind.Trail, falls.approach);
            var cave = plan.views.sights.FirstOrDefault(x => x.type.id == "gorgecave");
            if (cave == null) continue;
            caves++;
            Assert.AreSame(falls.vantage, cave.vantage);
            Assert.IsFalse(cave.reached, "no way goes down to the cave: " + shape.recipe.Line());
        }
        Assert.GreaterOrEqual(bridges, 4);
        Assert.GreaterOrEqual(caves * 2, bridges, "most bridges look down on a cave");
    }

    [Test]
    public void TrailsMostlyKeepTheirSightHiddenUntilTheEnd()
    {
        var reveals = new List<float>();
        foreach (var (_, plan) in Islands(4))
            foreach (var s in plan.views.sights)
                if (s.reveal >= 0f) reveals.Add(s.reveal);
        Assert.GreaterOrEqual(reveals.Count, 20);
        Assert.GreaterOrEqual(reveals.Count(r => r <= 0.25f) * 3, reveals.Count, "a third of trails or more hide their sight for three quarters of the way");
    }

    [Test]
    public void TheSameIslandGetsTheSameViews()
    {
        string Lines()
        {
            var shape = IslandMaker.Fitted(IslandRecipe.Of(Biomes.Find("cone"), 4242, IslandScale.Large), out _);
            var plan = IslandMaker.Settle(shape, SiteGrant.Own);
            return string.Join("\n", plan.views.sights.Select(s => $"{s.Line()} {s.at.x:0.0},{s.at.y:0.0}"));
        }
        Assert.AreEqual(Lines(), Lines());
    }

    [Test]
    public void ASummitSeesAcrossTheSeaAsFarAsTheCurveAllows()
    {
        Assert.IsTrue(Views.AcrossTheSea(100f, 0f, 19000f, 2000000f));
        Assert.IsFalse(Views.AcrossTheSea(100f, 0f, 21000f, 2000000f));
        Assert.IsTrue(Views.AcrossTheSea(100f, 100f, 39000f, 2000000f));
        Assert.AreEqual(5000f, Views.SeenMetres(SightTypes.Find("lonetree")), 1f);
    }
}
