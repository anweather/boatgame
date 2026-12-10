// Every test-ground village's plan, the fishing quarter's and what is drawn of each, kept value for value by a digest taken before their makers were handed their ground (C162): a maker that reads its ground through ISettlementGround lays the very plan it laid when it named its ground.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using NUnit.Framework;
using UnityEngine;

public class SettlementPlansKeptTests
{
    static IEnumerable<TestCaseData> Kept()
    {
        yield return new TestCaseData("fjord", "6BD95AF076AC9395", (System.Func<string>)(() => PlanDigest.Of(TestGroundVillages.Fjord, FjordVillageDrawn.Of(TestGroundVillages.Fjord))));
        yield return new TestCaseData("coastal", "DFEA4A9C530031A1", (System.Func<string>)(() => PlanDigest.Of(TestGroundVillages.Coastal, CoastalVillageDrawn.Of(TestGroundVillages.Coastal))));
        yield return new TestCaseData("field", "8C1CF9D80DED9D54", (System.Func<string>)(() => PlanDigest.Of(TestGroundVillages.Field, FieldVillageDrawn.Of(TestGroundVillages.Field))));
        yield return new TestCaseData("forest", "5B43E4763C0BFF9D", (System.Func<string>)(() => PlanDigest.Of(TestGroundVillages.ForestPads, ForestVillage.Stumps, ForestVillageDrawn.Of())));
        yield return new TestCaseData("mountain", "D490247973485EB3", (System.Func<string>)(() => PlanDigest.Of(TestGroundVillages.MountainPads, MountainVillageDrawn.Of())));
        yield return new TestCaseData("tundra", "C9B1FB0956A11EEE", (System.Func<string>)(() => PlanDigest.Of(TestGroundVillages.TundraPads, TundraVillageDrawn.Of(), TundraWet())));
        yield return new TestCaseData("households", "40D08736225A119B", (System.Func<string>)Households);
        yield return new TestCaseData("quarter", "23AEA1EA03ECE428", (System.Func<string>)(() => PlanDigest.Of(TestGroundVillages.Quarter)));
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
            for (float z = 0f; z <= 400f; z += 4f) wet.Add(TundraVillage.Wet(SettlementGrounds.Tundra, new Vector2(x, z)));
        return wet;
    }

    static IEnumerable<TestCaseData> OldAndNew()
    {
        yield return new TestCaseData(FjordVillage.Key, (System.Func<VillageDrawing>)(() => FjordVillageDrawn.Of(TestGroundVillages.Fjord)));
        yield return new TestCaseData(CoastalVillage.Key, (System.Func<VillageDrawing>)(() => CoastalVillageDrawn.Of(TestGroundVillages.Coastal)));
        yield return new TestCaseData(FieldVillage.Key, (System.Func<VillageDrawing>)(() => FieldVillageDrawn.Of(TestGroundVillages.Field)));
        yield return new TestCaseData(ForestVillage.Key, (System.Func<VillageDrawing>)ForestVillageDrawn.Of);
        yield return new TestCaseData(MountainVillage.Key, (System.Func<VillageDrawing>)MountainVillageDrawn.Of);
        yield return new TestCaseData(TundraVillage.Key, (System.Func<VillageDrawing>)TundraVillageDrawn.Of);
    }

    static VillageDrawing AsOld(SettlementPlan v)
    {
        var d = new VillageDrawing();
        d.pads.AddRange(v.pads);
        foreach (var b in v.buildings) d.houses.Add(new VillageHouse(b.at, b.front, b.wide, b.deep, b.floor, b.eaves, b.rise, b.wall, b.roof, b.lean, b.chimney, b.seed, b.walling));
        d.bounds.AddRange(v.bounds);
        d.gates.AddRange(v.gates);
        d.ways.AddRange(v.ways);
        d.boats.AddRange(v.boats);
        d.racks.AddRange(v.racks);
        d.things.AddRange(v.things);
        d.heaps.AddRange(v.heaps);
        return d;
    }

    [TestCaseSource(nameof(OldAndNew))]
    public void EachMakersSettlementPlanIsItsOldDrawingValueForValue(string key, System.Func<VillageDrawing> old)
    {
        Assert.AreEqual(PlanDigest.Of(old()), PlanDigest.Of(AsOld(TestGroundVillages.Plan(key))), $"the {key}'s plan moved");
    }

    static IEnumerable<TestCaseData> Settled()
    {
        yield return new TestCaseData(FjordVillage.Key, "938E73ACCBB5AB71");
        yield return new TestCaseData(CoastalVillage.Key, "54FF53F8BB08ED8C");
        yield return new TestCaseData(FieldVillage.Key, "CCF19319F6CA5A0B");
        yield return new TestCaseData(ForestVillage.Key, "E34083A312E10D82");
        yield return new TestCaseData(MountainVillage.Key, "27F38CC3620928B1");
        yield return new TestCaseData(TundraVillage.Key, "887F3EFB39E0894D");
        yield return new TestCaseData(FishingQuarter.Key, "09D9628565049A36");
    }

    [TestCaseSource(nameof(Settled))]
    public void EverySettlementPlanIsTheOneKept(string key, string kept)
    {
        string now = PlanDigest.Of(TestGroundVillages.Plan(key));
        TestContext.Out?.WriteLine($"{key} {now}");
        Assert.AreEqual(kept, now, $"the {key}'s settlement plan moved");
    }

    [TestCaseSource(nameof(Kept))]
    public void EveryVillagesPlanIsTheOneKept(string village, string kept, System.Func<string> digest)
    {
        string now = digest();
        TestContext.Out?.WriteLine($"{village} {now}");
        Assert.AreEqual(kept, now, $"the {village}'s plan moved");
    }
}

public static class PlanDigest
{
    const BindingFlags Fields = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    public static string Of(params object[] parts)
    {
        var text = new StringBuilder();
        var seen = new Dictionary<object, int>(ReferenceEqualityComparer.Instance);
        foreach (var part in parts) Walk(part, text, seen, 0);
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text.ToString())))[..16];
    }

    static bool Plain(Type t) => t.IsPrimitive || t.IsEnum || t == typeof(string) || t == typeof(decimal);

    static bool Skipped(Type t) => typeof(Delegate).IsAssignableFrom(t) || t.IsInterface && !typeof(IEnumerable).IsAssignableFrom(t) || t.GetInterfaces().Any(i => i.Name.EndsWith("Ground", StringComparison.Ordinal));

    static bool Ours(Type t) => t.Namespace == null && !t.IsGenericType;

    static bool Unitys(Type t) => t.Namespace == "UnityEngine" && t.IsValueType;

    static void Walk(object o, StringBuilder text, Dictionary<object, int> seen, int depth)
    {
        if (depth > 40) throw new InvalidOperationException("the plan is deeper than a plan should be");
        if (o == null)
        {
            text.Append("~;");
            return;
        }
        var t = o.GetType();
        if (Skipped(t)) return;
        switch (o)
        {
            case float f:
                text.Append(BitConverter.SingleToInt32Bits(f)).Append(';');
                return;
            case double d:
                text.Append(BitConverter.DoubleToInt64Bits(d)).Append(';');
                return;
        }
        if (Plain(t))
        {
            text.Append(o).Append(';');
            return;
        }
        if (!t.IsValueType)
        {
            if (seen.TryGetValue(o, out int at))
            {
                text.Append('@').Append(at).Append(';');
                return;
            }
            seen[o] = seen.Count;
        }
        text.Append(t.Name).Append('{');
        if (o is IEnumerable many && !Ours(t))
        {
            foreach (var item in many) Walk(item, text, seen, depth + 1);
        }
        else
        {
            foreach (var f in t.GetFields(Fields).Where(f => !Skipped(f.FieldType)).OrderBy(f => f.Name, StringComparer.Ordinal))
            {
                text.Append(f.Name).Append('=');
                Walk(f.GetValue(o), text, seen, depth + 1);
            }
            if (Ours(t))
                foreach (var p in t.GetProperties(BindingFlags.Instance | BindingFlags.Public).Where(p => p.GetIndexParameters().Length == 0 && p.CanRead && (Plain(p.PropertyType) || Unitys(p.PropertyType))).OrderBy(p => p.Name, StringComparer.Ordinal))
                {
                    text.Append(p.Name).Append(':');
                    object value;
                    try
                    {
                        value = p.GetValue(o);
                    }
                    catch (TargetInvocationException)
                    {
                        text.Append("!;");
                        continue;
                    }
                    Walk(value, text, seen, depth + 1);
                }
        }
        text.Append('}');
    }
}
