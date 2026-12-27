using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The home village's houses as they are seen from afar (#1766): each fills the room its whole house does, for a couple of hundred triangles, and all ten together keep to what the village may cost past its line.
public class HomeAfarTests
{
    const int Each = 380, All = 2411;
    const float Off = 0.7f;

    [Test]
    public void EveryHouseFillsTheRoomOfItsWholeSelfAndStaysCheap()
    {
        if (PlaceList.Find(HomeVillageMade.Key) == null) HomeIslandGround.Fill();
        var plan = HomeVillageMade.Plan;
        var made = HomeVillageMade.Settlement(plan);
        int all = 0;
        foreach (var b in made.buildings)
        {
            float Below(Vector2 p) => CottageDress.Below(b, (x, z) => plan.Ground(new Vector2(x, z)))(p);
            var whole = new AfarWhole(KitMesh.Of(made.Make(b, Below)));
            var shape = HomeAfar.Of(b, plan, Below);
            var points = shape.faces.SelectMany(f => f.at).ToList();
            var lo = points.Aggregate(Vector3.Min);
            var hi = points.Aggregate(Vector3.Max);
            for (int c = 0; c < 3; c++)
            {
                Assert.That(lo[c], Is.EqualTo(whole.lo[c]).Within(Off), $"{b.kit} {b.seed}, its low side {c}");
                Assert.That(hi[c], Is.EqualTo(whole.hi[c]).Within(Off), $"{b.kit} {b.seed}, its high side {c}");
            }
            Assert.That(shape.Triangles, Is.LessThan(Each), $"{b.kit} {b.seed}");
            all += shape.Triangles;
        }
        Assert.That(all, Is.LessThanOrEqualTo(All));
    }

    static List<(SettlementBuilding house, KitRecipe recipe)> Houses(HomeVillagePlan plan)
    {
        var made = HomeVillageMade.Settlement(plan);
        return made.buildings.Select(b => (b, made.Make(b, CottageDress.Below(b, (x, z) => plan.Ground(new Vector2(x, z)))))).ToList();
    }

    static CityAfar Kept(List<(SettlementBuilding house, KitRecipe recipe)> houses, HomeVillagePlan plan, string folder)
    {
        var (village, painted) = HomeAfar.Together(houses, plan);
        return CityAfarKept.Laid(village, painted, folder);
    }

    [Test]
    public void TheVillageAfarIsWorkedOutOnceAndThenReadAsItWas()
    {
        if (PlaceList.Find(HomeVillageMade.Key) == null) HomeIslandGround.Fill();
        var plan = HomeVillageMade.Plan;
        var houses = Houses(plan);
        string folder = Path.Combine(Path.GetTempPath(), "home-afar-" + System.Guid.NewGuid().ToString("N"));
        try
        {
            var first = Kept(houses, plan, folder);
            var again = Kept(houses, plan, folder);
            Assert.That(Directory.GetFiles(folder), Has.Length.EqualTo(1));
            Assert.That(again.made, Has.Count.EqualTo(houses.Count));
            for (int i = 0; i < houses.Count; i++)
            {
                Assert.That(again.made[i].skin.vertices, Is.EqualTo(first.made[i].skin.vertices), $"house {i}");
                Assert.That(again.made[i].skin.normals, Is.EqualTo(first.made[i].skin.normals), $"house {i}");
                Assert.That(again.made[i].skin.uvs, Is.EqualTo(first.made[i].skin.uvs), $"house {i}");
                Assert.That(again.made[i].skin.triangles, Is.EqualTo(first.made[i].skin.triangles), $"house {i}");
            }
            Assert.That(again.sheet.Pixels, Is.EqualTo(first.sheet.Pixels));
            Assert.That(again.sheet.High, Is.EqualTo(first.sheet.High));
            var fewer = Kept(houses.Take(3).ToList(), plan, folder);
            Assert.That(fewer.made, Has.Count.EqualTo(3), "another village is not given this one's picture");
            Assert.That(fewer.print, Is.Not.EqualTo(first.print));
        }
        finally
        {
            if (Directory.Exists(folder)) Directory.Delete(folder, true);
        }
    }
}
