// The cliff city on its hill (707, -city-on-its-hill): without the switch no city is asked for it, in the bird cliffs' kit alone it has looks, and every worn tread of the great stair has a dark line under its edge, near and farther off, so that from below the steps are told apart.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class CityOnItsHillSwitchTests
{
    [Test]
    public void WithoutTheSwitchNoCityIsTied()
    {
        Assert.IsFalse(HillLooks.On);
        Assert.IsNull(HillLooks.Of(new CityPlan { rock = true }));
        Assert.AreEqual(1, SameWorld.Same.Count(s => s.flag == HillLooks.Flag), "two friends have it alike or are told");
    }

    [Test]
    public void EveryTreadHasADarkLineUnderItsWornEdge()
    {
        var looks = KitBuildings.Of("rookery").hill;
        Assert.AreNotEqual(looks.worn, looks.tread);
        const float Wide = 6f, Rise = 1.2f;
        var treads = Enumerable.Repeat(0.4f, 6).ToArray();
        var r = new KitRecipe("rookery", StreetSteps.Name, BuildingRole.Street, false, Wide, 2.4f, 7) { Bones = BoneForm.Plain };
        r.Begin(KitPart.Stair, looks.worn);
        HillTreads.Lay(r, looks, Wide, Rise, treads, 7, Vector2.zero);
        foreach (var drawn in new[] { r.near, r.plain })
        {
            var lines = drawn.Where(s => s.look == looks.tread && s.size.y < 0.1f && s.size.x > Wide * 0.6f).ToList();
            Assert.AreEqual(treads.Length, lines.Count);
            for (int k = 0; k < treads.Length; k++)
            {
                float top = Rise / treads.Length * (k + 1) + StreetSteps.Over;
                Assert.Less(lines[k].at.y, top - 0.05f, "under the edge");
                Assert.Greater(lines[k].at.y - 0.05f, top - Rise / treads.Length, "over the tread below");
                Assert.Less(lines[k].at.z - lines[k].size.z * 0.5f, 0.4f * k, "before the stone");
            }
        }
    }
}
