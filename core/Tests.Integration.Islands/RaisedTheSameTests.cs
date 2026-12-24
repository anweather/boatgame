// Everything an island's making gives, over seeds 1 to 20, held to a digest each taken on code without the faster making (develop's at 9f81fbde, then the play stack's at d9bc4f16; the isles' and the cities' again when the plans took new fields, each island that moved named in that commit): the home island, a made island and a great city, each planned, its ground's tiles worked out and raised by every raising step's made half (its grid, rocks, palms, plants, stones and looks), every number to the last bit. A digest moves only where a change means to move an island, and is retaken in that change's own commit. All were taken once more on the play stack at 25a75dd0 when the drawing's own cuts were left out of them (#1647, OnlyHowItIsCut: how the ground, the rocks and the path's stones are parted into squares for drawing; the ground, the rocks and every face of the stones are still in).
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
        "3a46be49948c3088",
        "ed4cd75504a644c1",
        "03804bacd46c32f4",
        "6ef1cd67219f2c95",
        "74f7095a96d9264e",
        "f54f19bfca1cf4d4",
        "8e4a63885d0af45b",
        "b6ba23bf05b25371",
        "25507ab8a1fa45aa",
        "c34cd6aa1807240b",
        "4f2790c6b853d3e3",
        "85a3b59f80a9b8bf",
        "1f81e7d50c3ad7f7",
        "f6d8331754715feb",
        "6d584219bd4ffb85",
        "5c9676db0251b3fa",
        "ee427ca0acdfa27c",
        "30babe4a2b3d4c3b",
        "ad315c0570cd7adb",
        "14a418efaae47ead"
    };

    static readonly string[] Isles =
    {
        "e510645a27816a45",
        "f77a002b0a9eee2f",
        "5c697f7795a120c8",
        "e590415f5b0031a2",
        "bf9c8875cfb3fa57",
        "11148d3da601ba3f",
        "1f9ebad51ca7cdd1",
        "f3488002a17eb7b1",
        "ceceabff363e5ace",
        "34cc4baf5dcddb72",
        "89436d165d2fc741",
        "ca8febd47881e454",
        "2b83d9efaa6d33ca",
        "cea852b7e082672c",
        "ceac2ac4ebbbd07b",
        "12cf51229ebea483",
        "eed4df69d546473a",
        "d043d5d7005b35fd",
        "3e6869f908085f9b",
        "cff8d6bc2e58d42b"
    };

    static readonly string[] Cities =
    {
        "51d325adc140e32d",
        "d225ec942c5af15e",
        "5791c25f1f8ebb83",
        "38178ce2a7d658b3",
        "34e93e6a77977139",
        "40a9266411902945",
        "903e80b415b8118f",
        "b86fc2a2b0a0ce49",
        "548b270049021716",
        "d1471f9c803f5b04",
        "b526c9e92fd52c6f",
        "b3ce9e3bf9c40e2e",
        "8b2661ee7906ea62",
        "cde083e36629992d",
        "333d54fe09708932",
        "b5d5c08019eee1a8",
        "73d633e2c6be20f3",
        "8ba40e0f3104a5ba",
        "cfaa30ab8d63373d",
        "a730389120dfeed0"
    };

    IslandWorld before;
    readonly List<Action> put = new();

    [SetUp]
    public void InAWorldOfItsOwn()
    {
        var (works, ground, areas, fine, reach) = (IslandPlan.VillageWorks, IslandPlan.VillageGroundOf, IslandPlan.FineAreasOf, IslandPlan.VillageWorksDrawnFine, IslandPlan.VillageReachOf);
        put.Add(() => (IslandPlan.VillageWorks, IslandPlan.VillageGroundOf, IslandPlan.FineAreasOf, IslandPlan.VillageWorksDrawnFine, IslandPlan.VillageReachOf) = (works, ground, areas, fine, reach));
        HomeVillageLaid.Fill();
        before = IslandWorld.Use(new IslandWorld());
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
        digest.Object(Faces(island.Of<PathStonesStep.Made>().pieces?.Select(p => (p.levels[0].verts, p.levels[0].normals, p.levels[0].colors, p.levels[0].tris))));
        return digest.Said();
    }

    static List<int> Faces(IEnumerable<(Vector3[] at, Vector3[] ways, Color[] colours, int[] tris)> pieces)
    {
        var faces = new List<int>();
        foreach (var (at, ways, colours, tris) in pieces ?? Array.Empty<(Vector3[], Vector3[], Color[], int[])>())
            for (int t = 0; t < tris.Length; t += 3)
            {
                int sum = 17;
                for (int c = 0; c < 3; c++)
                    foreach (float f in new[] { at[tris[t + c]].x, at[tris[t + c]].y, at[tris[t + c]].z, ways[tris[t + c]].x, ways[tris[t + c]].y, ways[tris[t + c]].z, colours[tris[t + c]].r, colours[tris[t + c]].g, colours[tris[t + c]].b }) sum = unchecked(sum * 1000003 ^ BitConverter.SingleToInt32Bits(f));
                faces.Add(sum);
            }
        faces.Sort();
        return faces;
    }

    sealed class Digest
    {
        static readonly (Type of, string field)[] OnlyHowItIsCut = { (typeof(GroundStep.Made), "squares"), (typeof(RocksStep.Made), "cut"), (typeof(PathStonesStep.Made), "pieces") };

        static readonly Dictionary<Type, FieldInfo[]> fields = new();
        readonly IncrementalHash hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        readonly byte[] four = new byte[4];
        readonly HashSet<object> seen = new(ReferenceEqualityComparer.Instance);

        static readonly (Type of, string field)[] AddedSince = { (typeof(RaisedIsland), nameof(RaisedIsland.raisedSteps)) };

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
                fields[type] = ours = type.GetFields(BindingFlags.Public | BindingFlags.Instance | (pair ? BindingFlags.NonPublic : 0)).Where(f => !f.FieldType.IsInterface && !OnlyHowItIsCut.Contains((f.DeclaringType, f.Name))).ToArray();
            foreach (var f in ours)
                if (!AddedAndEmpty(f, o)) Object(f.GetValue(o));
        }

        public string Said() => Convert.ToHexString(hash.GetHashAndReset()).Substring(0, 16).ToLowerInvariant();
    }
}
