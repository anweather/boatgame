// Every kind of building that has a recipe in a great city's kit is drawn from it, in all nine cities (#1785), a street's own pieces apart, which no plot is given to: laid as its recipe always (CityBlocks.FromRecipe) or by its city's switch while it waits (KitCity.waiting), else its name stands in Left with a reason. In the seven cities of -city-houses-whole nothing in a recipe hangs in the air, a floor stands clear of the ground on a slope, and a raised door has steps down.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class CityHousesWholeTests
{
    static readonly Dictionary<string, string> Left = new()
    {
        ["chalk: market house"] = "the chalk city's own switch (-chalk-houses) does not name it: brief 493's",
    };

    static IEnumerable<string> Cities => KitBuildings.All.Select(c => c.id);

    static IEnumerable<string> Seven => KitBuildings.All.Where(c => c.braced).Select(c => c.id);

    static CityBlocks Laid(KitCity city, KitType kind, bool on, System.Func<Vector2, float> ground)
    {
        var type = new BuildingType(kind.name, kind.role, kind.frontage, kind.depth) { kit = kind.name, kitCity = city.id };
        var blocks = new CityBlocks { waitingLaid = on };
        blocks.Add(new CityPlot { type = type, at = new Vector2(10f, -4f), front = Vector2.up, width = kind.frontage, depth = kind.depth }, ground, 0f);
        return blocks;
    }

    [TestCaseSource(nameof(Cities))]
    public void EveryKindWithARecipeIsDrawnFromItOrLeftWithAReason(string id)
    {
        var city = KitBuildings.Of(id);
        var plain = new List<string>();
        foreach (var t in city.types)
        {
            if (t.role == BuildingRole.Street || Left.ContainsKey($"{id}: {t.name}")) continue;
            if (!CityBlocks.FromRecipe.Contains(t.name) && !KitBuildings.Waits(id, t.name)) plain.Add(t.name);
            else if (t.role != BuildingRole.Market && Laid(city, t, true, _ => 2f).kits.Count != 1) plain.Add($"{t.name}, though it is named");
        }
        Assert.IsEmpty(plain, $"{id}: plain boxes where there is a recipe");
        foreach (string kind in city.waiting) Assert.IsNotNull(city.types.FirstOrDefault(t => t.name == kind), $"{id} waits for {kind}, which its kit has not");
    }

    [Test]
    public void TheSwitchIsOffAndOffIsAsBefore()
    {
        Assert.IsFalse(CommandLine.Has(KitBuildings.WholeFlag), "off until the user has seen it");
        foreach (string id in Seven)
        {
            var city = KitBuildings.Of(id);
            Assert.AreEqual(KitBuildings.WholeFlag, KitBuildings.FlagOf(id));
            foreach (string kind in city.waiting) Assert.AreEqual(0, Laid(city, city.types.First(t => t.name == kind), false, _ => 2f).kits.Count, $"{id}: {kind}");
        }
        Assert.AreEqual(7, Seven.Count());
        Assert.AreEqual(KitBuildings.WaitingFlag, KitBuildings.FlagOf(ChalkKit.Id));
    }

    [TestCaseSource(nameof(Seven))]
    public void NothingInARecipeHangsInTheAir(string id)
    {
        var city = KitBuildings.Of(id);
        foreach (var t in city.types)
            foreach (int v in KitBuildings.Variants(1, 6)) Assert.AreEqual(0, KitBraces.InTheAir(KitBuildings.Make(city, t, 1 + v, v)), $"{t.name}, variation {v}");
    }

    [TestCaseSource(nameof(Seven))]
    public void OnASlopeAFloorIsClearAndADoorCanBeWalkedOutOf(string id)
    {
        var city = KitBuildings.Of(id);
        foreach (float slope in new[] { -0.12f, 0.12f })
        {
            float Ground(Vector2 p) => 6f + p.y * slope;
            foreach (var t in city.types)
            {
                if (t.role is BuildingRole.Street or BuildingRole.Market or BuildingRole.Shipyard || t.water || t.floating || t.wades) continue;
                var k = Laid(city, t, true, Ground).kits.Single();
                Assert.LessOrEqual(KitOnGround.Gap(k.recipe, k.corner, Vector2.up, k.mirrored, Ground), 0.05f, $"{t.name}: a foot in the air at {slope}");
                if (k.recipe.Rides) continue;
                foreach (var d in k.recipe.doors)
                {
                    var way = KitDoorstep.Underfoot(k.recipe, d, k.corner, Vector2.up, k.mirrored, Ground);
                    Assert.LessOrEqual(KitDoorstep.Buried(way, d.at.y), 0.05f, $"{t.name}: its door in the ground at {slope}");
                    Assert.LessOrEqual(KitDoorstep.Drop(way, d.at.y, out _), 0.4f, $"{t.name}: a drop before its door at {slope}");
                }
            }
        }
    }
}
