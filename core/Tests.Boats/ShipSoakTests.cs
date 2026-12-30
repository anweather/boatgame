using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The ship's lower deck inside her hull (B465): the sea outside never wets it, so a fire can take hold on it, while the water in her bilge does; her hull's own patches and her open main deck the sea still reaches.
public class ShipSoakTests
{
    static float Floating => -BoatFireTests.WaterOf(BoatDesign.Ship).Afloat(BoatDesign.Ship.mass);

    static int[] LowerDeck(Patches set) => Enumerable.Range(0, set.Count).Where(i => set.SkinOf(i).name == "lower deck").ToArray();

    static (Patches set, PatchWeather weather, BoatSoak soak) Ship()
    {
        var set = BoatPatches.Ship();
        var weather = new PatchWeather(set);
        return (set, weather, new BoatSoak(weather, set, true));
    }

    static void Soak(BoatSoak soak, Patches set, float seconds, float bilgeLevel)
    {
        int steps = Mathf.RoundToInt(seconds / set.StepSeconds);
        for (int s = 0; s < steps; s++)
        {
            float level = Floating + (s % 16 < 8 ? 0f : 0.2f);
            if (s % 8 == 0) soak.Soak(BoatFire.StillSea(level, 0f), bilgeLevel);
            set.Step(0f);
        }
    }

    [Test]
    public void TheSeaOutsideNeverWetsTheLowerDeck()
    {
        var (set, _, soak) = Ship();
        var lower = LowerDeck(set);
        Assert.Greater(lower.Length, 10);
        Assert.Greater(ShipPlan.LowerDeck - Floating, 0f);
        Assert.Less(ShipPlan.LowerDeck - Floating, 0.3f, "the floor lies within the spray band over the sea, the case of the fault");
        Soak(soak, set, 60f, float.NegativeInfinity);
        Assert.IsTrue(lower.All(i => set.WetnessOf(i) == Wetness.Dry), "no lower deck patch wet by the sea outside");
        Assert.IsTrue(Enumerable.Range(0, set.Count).Any(i => BoatPatches.RoleOf(set.SkinOf(i)).part == BoatPatches.Part.Hull && set.WetnessOf(i) == Wetness.Soaked), "her hull is soaked under the sea");
    }

    [Test]
    public void ALowerDeckPatchHeldAtItsCatchHeatBurns()
    {
        var (set, weather, soak) = Ship();
        var fire = new PatchFire(weather);
        int lit = LowerDeck(set).OrderBy(i => (set.PlaceOf(i) - new Vector3(0f, ShipPlan.LowerDeck, 0f)).sqrMagnitude).First();
        int steps = Mathf.RoundToInt(60f / set.StepSeconds);
        for (int s = 0; s < steps && !set.Burning(lit); s++)
        {
            float level = Floating + (s % 16 < 8 ? 0f : 0.2f);
            if (s % 8 == 0) soak.Soak(BoatFire.StillSea(level, 0f), float.NegativeInfinity);
            fire.HoldFlame(lit);
            fire.Step(new PatchAir(0f, 0f, Vector3.zero));
        }
        Assert.IsTrue(set.Burning(lit), "a torch held to the lower deck sets it alight");
    }

    [Test]
    public void TheBilgeOverTheFloorSoaksEveryLowerDeckPatch()
    {
        var (set, _, soak) = Ship();
        Soak(soak, set, 4f, ShipPlan.LowerDeck + 0.05f);
        Assert.IsTrue(LowerDeck(set).All(i => set.WetnessOf(i) == Wetness.Soaked));
    }

    [Test]
    public void TheSeaStillReachesHerOpenMainDeck()
    {
        var (set, _, _) = Ship();
        int main = Enumerable.Range(0, set.Count).First(i => set.SkinOf(i).name == "main deck");
        Assert.IsTrue(BoatSoak.SeaReaches(set, main));
        Assert.IsFalse(BoatSoak.SeaReaches(set, LowerDeck(set)[0]));
    }
}
