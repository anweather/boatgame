// Every test-ground village's plan, the fishing quarter's and what is drawn of each, kept value for value by a digest taken before their makers were handed their ground (C162): a maker that reads its ground through ISettlementGround lays the very plan it laid when it named its ground.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class SettlementPlansKeptTests
{
    static IEnumerable<TestCaseData> Kept()
    {
        yield return new TestCaseData("fjord", "6BD95AF076AC9395", (System.Func<string>)(() => PlanDigest.Of(FjordVillage.Plan, FjordVillageDrawn.Of(FjordVillage.Plan))));
        yield return new TestCaseData("coastal", "DFEA4A9C530031A1", (System.Func<string>)(() => PlanDigest.Of(CoastalVillage.Plan(), CoastalVillageDrawn.Of(CoastalVillage.Plan()))));
        yield return new TestCaseData("field", "8C1CF9D80DED9D54", (System.Func<string>)(() => PlanDigest.Of(FieldVillage.Make(), FieldVillageDrawn.Of(FieldVillage.Make()))));
        yield return new TestCaseData("forest", "5B43E4763C0BFF9D", (System.Func<string>)(() => PlanDigest.Of(ForestVillage.Pads, ForestVillage.Stumps, ForestVillageDrawn.Of())));
        yield return new TestCaseData("mountain", "D490247973485EB3", (System.Func<string>)(() => PlanDigest.Of(MountainVillage.Pads, MountainVillageDrawn.Of())));
        yield return new TestCaseData("tundra", "C9B1FB0956A11EEE", (System.Func<string>)(() => PlanDigest.Of(TundraVillage.Pads, TundraVillageDrawn.Of(), TundraWet())));
        yield return new TestCaseData("households", "40D08736225A119B", (System.Func<string>)Households);
        yield return new TestCaseData("quarter", "23AEA1EA03ECE428", (System.Func<string>)(() => PlanDigest.Of(FishingQuarter.Plan(TestGrounds.Of(TestGrounds.Valley)))));
    }

    static string Households()
    {
        var parts = new List<object>();
        foreach (var place in CottageInteriors.Places) parts.Add(CottageInteriors.Of(place));
        foreach (var key in YardSites.All) parts.Add(YardSites.Of(key));
        return PlanDigest.Of(parts.ToArray());
    }

    static List<bool> TundraWet()
    {
        var wet = new List<bool>();
        for (float x = 0f; x <= 400f; x += 4f)
            for (float z = 0f; z <= 400f; z += 4f) wet.Add(TundraVillage.Wet(new Vector2(x, z)));
        return wet;
    }

    [TestCaseSource(nameof(Kept))]
    public void EveryVillagesPlanIsTheOneKept(string village, string kept, System.Func<string> digest)
    {
        string now = digest();
        TestContext.Out?.WriteLine($"{village} {now}");
        Assert.AreEqual(kept, now, $"the {village}'s plan moved");
    }
}
