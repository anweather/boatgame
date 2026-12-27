// The chalk city's houses in their real shape (-chalk-houses, KitBuildings.Waits): each of its kinds has a recipe that makes a building, and is laid as that recipe with the switch and as a plain block without.
using NUnit.Framework;
using UnityEngine;

public class ChalkHousesTests
{
    static CityBlocks Laid(string kind, bool on)
    {
        var kit = System.Array.Find(ChalkKit.City.types, t => t.name == kind);
        var type = new BuildingType(kind, kit.role, kit.frontage, kit.depth) { kit = kind, kitCity = ChalkKit.Id };
        var blocks = new CityBlocks { waitingLaid = on };
        blocks.Add(new CityPlot { type = type, at = new Vector2(10f, -4f), front = Vector2.up, width = kit.frontage, depth = kit.depth }, _ => 2f, 0f);
        return blocks;
    }

    [Test]
    public void EveryKindIsItsRecipeWithTheSwitchAndAPlainBlockWithout()
    {
        Assert.IsFalse(KitBuildings.WaitingLaid, "off until the user has seen it");
        foreach (string kind in ChalkKit.City.waiting)
        {
            Assert.IsFalse(CityBlocks.FromRecipe.Contains(kind), $"{kind} is drawn without the switch already");
            Assert.AreEqual(0, Laid(kind, false).kits.Count, kind);
            var kits = Laid(kind, true).kits;
            Assert.AreEqual(1, kits.Count, kind);
            Assert.Greater(kits[0].recipe.near.Count, 10, $"{kind}'s parts");
        }
    }
}
