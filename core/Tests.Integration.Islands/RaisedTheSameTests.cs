// Everything an island's making gives, over seeds 1 to 20, held to a digest each taken on code without the faster making (develop's at 9f81fbde, then the play stack's at d9bc4f16; the isles' and the cities' again when the plans took new fields, each island that moved named in that commit): the home island, a made island and a great city, each planned, its ground's tiles worked out and raised by every raising step's made half (its grid, rocks, palms, plants, stones and looks), every number to the last bit. A digest moves only where a change means to move an island, and is retaken in that change's own commit; a field added to a plan since and left empty is not told (AddedSince). All were taken once more on the play stack at bcd1428e when the drawing's own cuts were left out of them (#1647, OnlyHowItIsCut: how the ground, the rocks and the path's stones are parted into squares for drawing; the ground, the rocks and every face of the stones are still in).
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
        "e0fda05cc0651344",
        "b35ec1036ca1cca6",
        "ea8e39b481f4a936",
        "8d1a91c86224573e",
        "d04def7155e0ed6a",
        "13875b691451f40f",
        "f8752478cd1e3eba",
        "17b702a33b338921",
        "9643c29041edbc60",
        "9709e478e7bc6774",
        "f521d3736b65ec89",
        "3fc868aa4c0f0c77",
        "6d9ac50ac17de458",
        "1ce630ae729afd6f",
        "99424d4a4fadadba",
        "7fd3e0e89474fea1",
        "52385e11b1fa2016",
        "c4efb7d587975719",
        "e3256679536d63f8",
        "eeb2bd4d1b8b2814"
    };

    static readonly string[] Isles =
    {
        "a119349bc0d57f37",
        "bb7b6defc78ef0b4",
        "d2d41672d56cf796",
        "d69b243e7966906f",
        "6d3a2599fb31b3ba",
        "8763e96966283c70",
        "0a67900bc4c85bd4",
        "d47c16f37cb966c0",
        "8f14604297ebb057",
        "40b1235f4bc0ed29",
        "44c03f4b91a707bd",
        "5a54c832b6585f50",
        "b70b693ce30d0428",
        "80b8218a477c6a15",
        "992168443934eeb4",
        "69f1e1309fc0a73f",
        "5dc34c3a4a230237",
        "87caf9de7d0adb0a",
        "edb59ef7d6f71b32",
        "74b4a8913ef2b8f5"
    };

    static readonly string[] Cities =
    {
        "22ce63c003ca992d",
        "50a964591acf5c90",
        "d51bdbfd11cde912",
        "5c632353466ed807",
        "82107a5266f30428",
        "6f2a4a8b2a7c710d",
        "96242a91fb0a3a06",
        "9507fedce00a2363",
        "f621b0359ca6fc09",
        "e61ca65f8f37ea07",
        "e5fd985749eeebdc",
        "5e03abd7874cc35b",
        "f6f76cecde0bda65",
        "ddb10780ec6ae3cc",
        "6ee76285e2ae1f75",
        "48092bbd1138ed41",
        "710e244d0ff82f8a",
        "1714de084b42ee8a",
        "18b9cee6fd37b161",
        "2b5a8087a59ec5d6"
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

        static readonly (Type of, string field)[] AddedSince = { (typeof(Biome), nameof(Biome.palmsBelow)) };

        static bool AddedAndEmpty(FieldInfo f, object o) => AddedSince.Contains((f.DeclaringType, f.Name)) && f.GetValue(o) is (null or false or 0f or ICollection { Count: 0 });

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
