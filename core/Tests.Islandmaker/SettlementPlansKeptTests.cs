// Every test-ground village's plan, the fishing quarter's and what is drawn of each, kept value for value by a digest taken before their makers were handed their ground (C162): a maker that reads its ground through ISettlementGround lays the very plan it laid when it named its ground. Since the plans became one type (C163) each village's settlement plan is read back into the old drawing's shape (VillageDrawing and VillageHouse, kept here as they were) and must give the very digest kept of the old drawing, and each settlement plan whole is kept by a digest of its own, taken while the old drawing still stood beside it and was shown the same. The quarter's own, and the households' for its yards, were retaken when its hill ways were worn (#1616); no other village's moved. A field added since that a village leaves empty (#1028: a building's own kit and hand, a plan's pieces) is left out of the digest, and filled it moves it.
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
        yield return new TestCaseData("fjord", "362727868A08DAAA", (System.Func<string>)(() => PlanDigest.Of(TestGroundVillages.Fjord, AsOld(TestGroundVillages.Plan(FjordVillage.Key)))));
        yield return new TestCaseData("coastal", "DFEA4A9C530031A1", (System.Func<string>)(() => PlanDigest.Of(TestGroundVillages.Coastal, AsOld(TestGroundVillages.Plan(CoastalVillage.Key)))));
        yield return new TestCaseData("field", "FB5D7D6941FB8043", (System.Func<string>)(() => PlanDigest.Of(TestGroundVillages.Field, AsOld(TestGroundVillages.Plan(FieldVillage.Key)))));
        yield return new TestCaseData("forest", "1DDF6BBE1021501E", (System.Func<string>)(() => PlanDigest.Of(TestGroundVillages.ForestPads, ForestVillage.Stumps, AsOld(TestGroundVillages.Plan(ForestVillage.Key)))));
        yield return new TestCaseData("mountain", "545B4B94D01D5675", (System.Func<string>)(() => PlanDigest.Of(TestGroundVillages.MountainPads, AsOld(TestGroundVillages.Plan(MountainVillage.Key)))));
        yield return new TestCaseData("tundra", "4E4444607150C916", (System.Func<string>)(() => PlanDigest.Of(TestGroundVillages.TundraPads, AsOld(TestGroundVillages.Plan(TundraVillage.Key)), TundraWet())));
        yield return new TestCaseData("households", "20A7EC3853C63D0C", (System.Func<string>)Households);
        yield return new TestCaseData("quarter", "DC86799EAAA8AA10", (System.Func<string>)(() => PlanDigest.Of(TestGroundVillages.Quarter)));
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

    static IEnumerable<TestCaseData> Settled()
    {
        yield return new TestCaseData(FjordVillage.Key, "62B4500F17CFE093");
        yield return new TestCaseData(CoastalVillage.Key, "54FF53F8BB08ED8C");
        yield return new TestCaseData(FieldVillage.Key, "55AD802EA7DA174E");
        yield return new TestCaseData(ForestVillage.Key, "4C9229D3F7ABC05B");
        yield return new TestCaseData(MountainVillage.Key, "FBC25B7226EA0A3C");
        yield return new TestCaseData(TundraVillage.Key, "73A8F5B61551FB9F");
        yield return new TestCaseData(FishingQuarter.Key, "C8EBEF29B5307C12");
    }

    [TestCaseSource(nameof(Settled))]
    public void EverySettlementPlanIsTheOneKept(string key, string kept)
    {
        string now = PlanDigest.Of(TestGroundVillages.Plan(key));
        TestContext.Out?.WriteLine($"{key} {now}");
        Assert.AreEqual(kept, now, $"the {key}'s settlement plan moved");
    }

    [Test]
    public void AFieldAddedSinceMovesTheDigestOnceItIsFilled()
    {
        var plain = new SettlementPlan("made");
        var filled = new SettlementPlan("made");
        Assert.AreEqual(PlanDigest.Of(plain), PlanDigest.Of(filled));
        filled.pieces.Add((new KitRecipe("plain", "post", BuildingRole.Street, false, 1f, 1f, 1), Vector3.zero, 0f));
        Assert.AreNotEqual(PlanDigest.Of(plain), PlanDigest.Of(filled), "a plan's piece");
        SettlementBuilding House(string kit, bool mirrored) => new(Vector2.zero, Vector2.up, 4f, 5f, 0f, 2f, 1f, CityLooks.WornPlank, CityLooks.Turf, false, false, 7, default, null, kit, mirrored);
        Assert.AreNotEqual(PlanDigest.Of(House(null, false)), PlanDigest.Of(House(FjordTownKit.Loft, false)), "a building's kit");
        Assert.AreNotEqual(PlanDigest.Of(House(null, false)), PlanDigest.Of(House(null, true)), "its hand");
    }

    [TestCaseSource(nameof(Kept))]
    public void EveryVillagesPlanIsTheOneKept(string village, string kept, System.Func<string> digest)
    {
        string now = digest();
        TestContext.Out?.WriteLine($"{village} {now}");
        Assert.AreEqual(kept, now, $"the {village}'s plan moved");
    }
}

public sealed class VillageDrawing
{
    public readonly List<EarthPad> pads = new();
    public readonly List<VillageHouse> houses = new();
    public readonly List<(Vector2[] line, VillageBound kind)> bounds = new();
    public readonly List<(Vector2 at, Vector2 along, float half, VillageBound kind)> gates = new();
    public readonly List<(Vector2[] line, float half)> ways = new();
    public readonly List<(Vector2 at, float heading, bool over)> boats = new();
    public readonly List<(Vector2 from, Vector2 to)> racks = new();
    public readonly List<(QuarterThing kind, Vector2 at, float turn)> things = new();
    public readonly List<(Vector2[] outline, float high)> heaps = new();
}

public readonly struct VillageHouse
{
    public readonly Vector2 at, front;
    public readonly float wide, deep, floor, eaves, rise;
    public readonly string wall, roof;
    public readonly bool lean, chimney;
    public readonly int seed;
    public readonly VillageWalling walling;

    public VillageHouse(Vector2 at, Vector2 front, float wide, float deep, float floor, float eaves, float rise, string wall, string roof, bool lean, bool chimney, int seed, VillageWalling walling)
    {
        this.walling = walling;
        this.at = at;
        this.front = front.normalized;
        this.wide = wide;
        this.deep = deep;
        this.floor = floor;
        this.eaves = eaves;
        this.rise = rise;
        this.wall = wall;
        this.roof = roof;
        this.lean = lean;
        this.chimney = chimney;
        this.seed = seed;
    }

    public float Turn => FishingQuarter.Bearing(-front);

    public bool AFrame => eaves < CottageDress.AFrameUnder;

    public Vector2 Across => new(-front.y, front.x);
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

    static readonly (Type of, string field)[] AddedSince = { (typeof(SettlementBuilding), nameof(SettlementBuilding.kit)), (typeof(SettlementBuilding), nameof(SettlementBuilding.mirrored)), (typeof(SettlementBuilding), nameof(SettlementBuilding.sideOn)), (typeof(SettlementBuilding), nameof(SettlementBuilding.doorOff)), (typeof(SettlementBuilding), nameof(SettlementBuilding.porch)), (typeof(SettlementPlan), nameof(SettlementPlan.pieces)), (typeof(SettlementPlan), nameof(SettlementPlan.decks)), (typeof(SettlementHousehold), nameof(SettlementHousehold.people)) };

    static bool AddedAndEmpty(FieldInfo f, object o) => AddedSince.Contains((f.DeclaringType, f.Name)) && f.GetValue(o) is (null or false or 0 or 0f or ICollection { Count: 0 });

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
            foreach (var f in t.GetFields(Fields).Where(f => !Skipped(f.FieldType) && !AddedAndEmpty(f, o)).OrderBy(f => f.Name, StringComparer.Ordinal))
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
