using System.Linq;
using NUnit.Framework;
using UnityEngine;

// A hut wet and lit as the village has it (X18, VillagePatches): a lit torch leaned against its wall beside the doorway, heating the patches within its reach each step for its burning, in dry weather and in rain, and how many minutes its wall and thatch take to catch and its roof to burn through.
public class HutFireTests
{
    static readonly HutPlan.Hut AHut = HutPlan.Of(1, Vector3.zero, 30f, 0);
    const float TorchReach = 0.6f, TorchBurns = 600f, RoofGoneAt = 0.5f, Hours = 2f;

    sealed class Burnt
    {
        public float wallCaught = float.PositiveInfinity, thatchCaught = float.PositiveInfinity, roofGone = float.PositiveInfinity;
        public int wallBurnt, thatchBurnt;
    }

    static Burnt TorchAtTheDoor(float rain, Wetness wet)
    {
        var set = BuildingPatches.Hut(AHut);
        var weather = new PatchWeather(set);
        var fire = new PatchFire(weather);
        for (int i = 0; i < set.Count; i++) set.Wet(i, wet);
        var wall = set.Skins.First(s => s.material.name == PatchMaterial.Wattle.name);
        var thatch = set.Skins.First(s => s.material.name == PatchMaterial.Thatch.name);
        int beside = Enumerable.Range(wall.first, wall.Count).Where(i => set.PlaceOf(i).y < 0.6f).OrderBy(i => (set.PlaceOf(i) - AHut.Door).sqrMagnitude).First();
        var outward = set.PlaceOf(beside) - AHut.middle;
        outward.y = 0f;
        var torch = set.PlaceOf(beside) + outward.normalized * 0.3f;
        var near = fire.Within(torch, TorchReach);
        Assert.IsNotEmpty(near, "a torch leaned on the wall reaches it");
        var b = new Burnt();
        int steps = Mathf.RoundToInt(Hours * 3600f / set.StepSeconds);
        for (int s = 0; s < steps; s++)
        {
            float t = s * set.StepSeconds;
            if (t < TorchBurns) foreach (int i in near) fire.HoldFlame(i);
            fire.Step(new PatchAir(rain, 0f, Vector3.zero));
            if (float.IsPositiveInfinity(b.wallCaught) && set.CountOf(set.Caught, wall) > 0) b.wallCaught = t;
            if (float.IsPositiveInfinity(b.thatchCaught) && set.CountOf(set.Caught, thatch) > 0) b.thatchCaught = t;
            if (float.IsPositiveInfinity(b.roofGone) && set.CountOf(i => set.BurntShare(i) >= 1f, thatch) >= thatch.Count * RoofGoneAt) b.roofGone = t;
            if (t > TorchBurns && set.BurningCount == 0) break;
        }
        b.wallBurnt = set.CountOf(i => set.BurntShare(i) >= 1f, wall);
        b.thatchBurnt = set.CountOf(i => set.BurntShare(i) >= 1f, thatch);
        return b;
    }

    static string M(float s) => float.IsPositiveInfinity(s) ? "never" : $"{s / 60f:0.0} min";

    static void Say(string weather, Burnt b) =>
        TestContext.Out?.WriteLine($"| {weather} | {M(b.wallCaught)} | {M(b.thatchCaught)} | {M(b.roofGone)} | {b.wallBurnt} | {b.thatchBurnt} |");

    [Test]
    public void ATorchAtTheDoorBurnsADryHutAndNotAWetOne()
    {
        var dry = TorchAtTheDoor(0f, Wetness.Dry);
        var raining = TorchAtTheDoor(1f, Wetness.Soaked);
        TestContext.Out?.WriteLine($"a torch left lit against a hut's wall beside the doorway for {TorchBurns / 60f:0} minutes:");
        TestContext.Out?.WriteLine("| weather | the wall catches | the thatch catches | the roof gone | wall patches burnt | thatch patches burnt |");
        TestContext.Out?.WriteLine("|---|---|---|---|---|---|");
        Say("dry", dry);
        Say("rain, the hut soaked", raining);
        Assert.Less(dry.wallCaught, TorchBurns, "a dry wall catches from a torch held to it");
        Assert.Less(dry.thatchCaught, Hours * 3600f, "and the fire climbs to the thatch");
        Assert.Less(dry.roofGone, Hours * 3600f, "and the roof burns through");
        Assert.AreEqual(float.PositiveInfinity, raining.thatchCaught, "a soaked hut in the rain never catches");
    }

    [Test]
    public void OnceItsThatchIsBurntThroughTheRainPutsOutAndWetsTheWall()
    {
        var set = BuildingPatches.Hut(AHut);
        var weather = new PatchWeather(set);
        var fire = new PatchFire(weather);
        var wall = set.Skins.First(s => s.material.name == PatchMaterial.Wattle.name);
        var thatch = set.Skins.First(s => s.material.name == PatchMaterial.Thatch.name);
        int sheltered = set.CountOf(i => !weather.OpenToRain(i), wall);
        Assert.Greater(sheltered, 0, "the thatch keeps the rain off some of the wall");
        var burnt = new PatchState(0, Wetness.Soaked, false, true, true, 0, 0, 0, false);
        for (int i = thatch.first; i < thatch.End; i++) set.Put(i, burnt);
        int lit = Enumerable.Range(wall.first, wall.Count).First(i => !weather.OpenToRain(i));
        Assert.IsTrue(set.Light(lit));
        int steps = Mathf.RoundToInt((set.Rules[PatchRule.RainDouses] + 1f) / set.StepSeconds);
        for (int s = 0; s < steps; s++) fire.Step(new PatchAir(1f, 0f, Vector3.zero));
        Assert.IsTrue(weather.OpenToRain(lit), "with the thatch burnt through the wall is open to the sky");
        Assert.IsFalse(set.Burning(lit), "and the rain put it out");
        Assert.IsFalse(set.BurntThrough(lit), "before it burnt through");
        steps = Mathf.RoundToInt(set.Rules[PatchRule.RainDamps] / set.StepSeconds);
        for (int s = 0; s < steps; s++) fire.Step(new PatchAir(1f, 0f, Vector3.zero));
        Assert.AreEqual(0, set.CountOf(i => !set.Open(i) && set.WetnessOf(i) == Wetness.Dry, wall), "every wall patch left is wet");
        TestContext.Out?.WriteLine($"{sheltered} of the wall's {wall.Count} patches under the thatch; with it burnt through, the lit one put out in {set.Rules[PatchRule.RainDouses]:0} s of rain and the wall wet");
    }
}
