// Everything an island's making gives, over seeds 1 to 20, held to a digest each taken on code without the faster making (develop's at 9f81fbde, then the play stack's at d9bc4f16; the isles' and the cities' again when the plans took new fields, each island that moved named in that commit): the home island, a made island and a great city, each planned, its ground's tiles worked out and raised by every raising step's made half (its grid, rocks, palms, plants, stones and looks), every number to the last bit. A digest moves only where a change means to move an island, and is retaken in that change's own commit; a field added to a plan since and left empty is not told (AddedSince).
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable, Property("Alone", "fills the islands' plan's village hooks and puts its own islands' world in place, which every island fixture reads")]
public class RaisedTheSameTests
{
    static readonly string[] Homes =
    {
        "ee2a4510b1975ad6",
        "0ca8d824c12fb11f",
        "ff1c35d32f80bc03",
        "9e6f4ef42a6b4e72",
        "f827634d9b8852df",
        "3bd324a7fc3a8b1d",
        "8c7b6fe0326271dd",
        "87518e50f3f8e774",
        "3af039d12ec56117",
        "3d2f45530d842640",
        "aaa725ab71427aee",
        "b8e43339ee13cc9d",
        "1821d841d13c99c0",
        "32014c606578390c",
        "818527f3e08f1898",
        "ce2baaaea88bac69",
        "134963873401c350",
        "544f07e66f6b6fe6",
        "fff4bf4edc17ae81",
        "e1266086fcde6699"
    };

    static readonly string[] Isles =
    {
        "a119349bc0d57f37",
        "5c27bb7ce03ad348",
        "78eccbb452a8909e",
        "e2c165a28673d0c2",
        "b2e4cc43c1481b83",
        "1c388fb32f6568f9",
        "657ea5d45e7a963d",
        "fb918082642fd583",
        "8007cfe1e6e424ea",
        "8c84b8a9486e061f",
        "a97c436946711fc5",
        "7bc46baf96cc7066",
        "698ed991b4cc2c7a",
        "52a843e5d4c88f49",
        "6977cfb76f4981c0",
        "dda0ea712dfc0a8f",
        "3f6690cbd7051a98",
        "3e31ce62e1edf594",
        "6587504a562198a1",
        "f6fd3c2a9cadb81a"
    };

    static readonly string[] Cities =
    {
        "bbe64d6671aa67d8",
        "3390d832477fd84e",
        "cbe6031effece7b5",
        "2d91ab1e0b458ec1",
        "5e7f1e8d59cbe70d",
        "182c16bdd67e244b",
        "02cbf27b4fd2c03f",
        "7da6103a9fa81743",
        "afa1ddd2f8b91233",
        "1d4523143f521579",
        "84f32c1e3279c3b4",
        "3453eced6b53d3c6",
        "b507844ebecb9415",
        "81dee40bf9d95a4a",
        "934317bcde7730d5",
        "cf37eee4dd908d96",
        "81002a953c8010e5",
        "6d922592a3b089e0",
        "545fe59f10641d89",
        "c2f67a4f17283856"
    };

    IslandWorld before;
    readonly List<Action> put = new();

    [SetUp]
    public void InAWorldOfItsOwn()
    {
        var (works, ground, areas, fine, reach) = (IslandPlan.VillageWorks, IslandPlan.VillageGroundOf, IslandPlan.FineAreasOf, IslandPlan.VillageWorksDrawnFine, IslandPlan.VillageReachOf);
        put.Add(() => (IslandPlan.VillageWorks, IslandPlan.VillageGroundOf, IslandPlan.FineAreasOf, IslandPlan.VillageWorksDrawnFine, IslandPlan.VillageReachOf) = (works, ground, areas, fine, reach));
        HomeVillageLaid.Fill();
        before = IslandWorld.Use(new IslandWorld(new IslandOptions(homeGrown: true)));
    }

    [TearDown]
    public void AsItWas()
    {
        IslandWorld.Use(before);
        foreach (var p in put) p();
        put.Clear();
    }

    [Test]
    public void SeedOnesNearIsleIsMadeTheSame() => Same(Isles, 1, Isle);

    [Test, Category("Long")]
    public void TheHomeIslandIsMadeTheSame([NUnit.Framework.Range(1, 20)] int seed) => Same(Homes, seed, s => Raised(new Digest(), IslandWorld.Current.Home(s), s));

    [Test, Category("Long")]
    public void ANearIsleIsMadeTheSame([NUnit.Framework.Range(2, 20)] int seed) => Same(Isles, seed, Isle);

    [Test, Category("Long")]
    public void AGreatCityIsMadeTheSame([NUnit.Framework.Range(1, 20)] int seed) => Same(Cities, seed, City);

    static void Same(string[] kept, int seed, Func<int, string> make)
    {
        string print = make(seed);
        TestContext.Out?.WriteLine($"{seed} {print}");
        Assert.AreEqual(kept[seed - 1], print, "seed " + seed);
    }

    static (List<PlacedIsland> placed, WorldSites sites) World(int seed)
    {
        var placed = IslandLayout.All(seed, IslandWorld.Current.HandMade(seed));
        return (placed, WorldSites.Make(seed, placed));
    }

    static string Isle(int seed)
    {
        var (placed, sites) = World(seed);
        var home = IslandWorld.Current.Home(seed).centre;
        return Made(seed, placed.Where(p => !sites.cityKeys.Contains(p.key)).OrderBy(p => (p.centre - home).sqrMagnitude).First(), sites);
    }

    static string City(int seed)
    {
        var (placed, sites) = World(seed);
        int key = sites.cityKeys.OrderBy(k => sites.ThemeOf(k).id is "bone" or "chalk" ? 0 : 1).First();
        return Made(seed, placed.First(p => p.key == key), sites);
    }

    static string Made(int seed, PlacedIsland p, WorldSites world)
    {
        var digest = new Digest();
        var shape = IslandMaker.Fitted(p.recipe, out _);
        var sites = IslandMaker.Settle(shape, world.GrantOf(p), world.OrderOf(p));
        foreach (var part in new object[] { shape.recipe, shape.beachBearings, shape.works, shape.ways, shape.fields, shape.rivers, shape.floats, shape.banks.All.ToList(), shape.beds, shape.gorge, shape.hinterland, sites }) digest.Object(part);
        var plan = MadeIslands.Outline(p);
        plan.outline = false;
        plan.peak = p.recipe.peak;
        plan.GridPoints(out float step);
        if (sites.city != null)
        {
            var bare = new CityBare(sites.city, plan.half);
            plan.bare = bare.Bare;
            plan.built = bare.built;
        }
        plan.made = new MadeGround(shape, plan.half, step);
        return Raised(digest, plan, seed);
    }

    static string Raised(Digest digest, IslandPlan plan, int seed)
    {
        var island = new RaisedIsland(plan, seed);
        foreach (var step in RaisingStep.ByMake) step.Make(island);
        digest.Object(island);
        foreach (var made in new object[]
                 {
                     island.Of<GroundStep.Made>(), island.Of<RocksStep.Made>(), island.Of<PalmsStep.Made>(), island.Of<PlantsStep.Made>(),
                     island.Of<PathStonesStep.Made>(), island.Of<GroundLookStep.Made>(), island.Of<CliffRockStep.Made>(),
                 }) digest.Object(made);
        return digest.Said();
    }

    sealed class Digest
    {
        static readonly Dictionary<Type, FieldInfo[]> fields = new();
        readonly IncrementalHash hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        readonly byte[] four = new byte[4];
        readonly HashSet<object> seen = new(ReferenceEqualityComparer.Instance);

        static readonly (Type of, string field)[] AddedSince = { (typeof(Biome), nameof(Biome.palmsBelow)), (typeof(RaisedIsland), nameof(RaisedIsland.raisedSteps)) };

        static bool AddedAndEmpty(FieldInfo f, object o) => AddedSince.Contains((f.DeclaringType, f.Name)) && f.GetValue(o) is (null or false or 0f or 0 or ICollection { Count: 0 });

        void Int(int v)
        {
            BitConverter.TryWriteBytes(four, v);
            hash.AppendData(four);
        }

        bool Bits<T>(object o) where T : struct
        {
            if (o is not (T[] or List<T>)) return false;
            var all = o is T[] array ? array.AsSpan() : CollectionsMarshal.AsSpan((List<T>)o);
            Int(all.Length);
            hash.AppendData(MemoryMarshal.AsBytes(all));
            return true;
        }

        public void Object(object o)
        {
            switch (o)
            {
                case null: Int(-1); return;
                case float f: Int(BitConverter.SingleToInt32Bits(f)); return;
                case int i: Int(i); return;
                case long l: Int((int)l); Int((int)(l >> 32)); return;
                case byte b: Int(b); return;
                case bool b: Int(b ? 1 : 0); return;
                case Enum e: Int(Convert.ToInt32(e)); return;
                case string s: Bits<byte>(System.Text.Encoding.UTF8.GetBytes(s)); return;
                case double d: Object(BitConverter.DoubleToInt64Bits(d)); return;
                case Delegate: return;
            }
            var type = o.GetType();
            if (!type.IsValueType && !seen.Add(o)) { Int(-2); return; }
            if (Bits<float>(o) || Bits<int>(o) || Bits<byte>(o) || Bits<Vector2>(o) || Bits<Vector3>(o) || Bits<Vector4>(o) || Bits<Color>(o) || Bits<Color32>(o)) return;
            if (o is IEnumerable list)
            {
                int count = 0;
                foreach (var x in list) { Object(x); count++; }
                Int(count);
                return;
            }
            bool pair = type.IsGenericType && (type.FullName.StartsWith("System.ValueTuple") || type.GetGenericTypeDefinition() == typeof(KeyValuePair<,>));
            if (!pair && type.Namespace != null && type.Namespace.StartsWith("System")) return;
            if (!fields.TryGetValue(type, out var ours))
                fields[type] = ours = type.GetFields(BindingFlags.Public | BindingFlags.Instance | (pair ? BindingFlags.NonPublic : 0)).Where(f => !f.FieldType.IsInterface).ToArray();
            foreach (var f in ours)
                if (!AddedAndEmpty(f, o)) Object(f.GetValue(o));
        }

        public string Said() => Convert.ToHexString(hash.GetHashAndReset()).Substring(0, 16).ToLowerInvariant();
    }
}
