using System.Collections.Generic;
using System.Diagnostics;
using NUnit.Framework;
using UnityEngine;

// The patches' step costs little (D38, X11): for 20,000 patches (the ship's reckoned count), with none burning and with 500 burning, timed in the core and the Editor.
public class PatchCostTests
{
    const float Size = 0.25f;

    static double Timed(Patches set, float drying)
    {
        long began = Stopwatch.GetTimestamp();
        set.Step(drying);
        return (Stopwatch.GetTimestamp() - began) * 1000.0 / Stopwatch.Frequency;
    }

    [Test]
    public void TheStepCostsLittleForTheShipsReckonedTwentyThousandPatches()
    {
        var set = new Patches();
        var deck = set.AddGrid("deck", PatchMaterial.Plank, Vector3.zero, Vector3.right * Size, Vector3.forward * Size, 200, 100);
        set.Finish();
        float drying = Patches.Drying(1f, 9f);
        for (int s = 0; s < 40; s++) set.Step(drying);
        double still = 0, stillWorst = 0;
        for (int s = 0; s < 200; s++)
        {
            double ms = Timed(set, drying);
            still += ms;
            stillWorst = System.Math.Max(stillWorst, ms);
        }
        var lit = new HashSet<int>();
        for (int k = 0; k < 500; k++) lit.Add(deck.At(4 + (k % 25) * 8, 2 + (k / 25) * 5));
        for (int i = 0; i < set.Count; i++) if (!lit.Contains(i)) set.Wet(i, Wetness.Soaked);
        foreach (int i in lit) set.Light(i);
        double fire = 0, fireWorst = 0;
        int burningLeast = int.MaxValue;
        for (int s = 0; s < 100; s++)
        {
            double ms = Timed(set, drying);
            fire += ms;
            fireWorst = System.Math.Max(fireWorst, ms);
            burningLeast = Mathf.Min(burningLeast, set.BurningCount);
        }
        TestContext.Out?.WriteLine($"{set.Count} patches, {set.Links} links: a step {still / 200:0.000} ms (worst {stillWorst:0.000}) with none burning; {fire / 100:0.000} ms (worst {fireWorst:0.000}) with {burningLeast} burning (the rest soaked and steaming round them; a Debug build, on the PC beside the other clone's work)");
        Assert.AreEqual(20000, set.Count);
        Assert.GreaterOrEqual(burningLeast, 500);
        Assert.Less(fire / 100, 2.0, "well under a frame's share");
    }
}
