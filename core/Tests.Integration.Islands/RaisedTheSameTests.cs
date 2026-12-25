// Everything an island's making gives, over seeds 1 to 20, held to a digest each taken on code without the faster making (develop's at 9f81fbde, then the play stack's at d9bc4f16; the isles' and the cities' again when the plans took new fields, each island that moved named in that commit; all 60 on stack/1224-next as they stood at abf210f8d, where the plans had new fields and the cliffs fresh scars: taken as they were, not proved island by island): the home island, a made island and a great city, each planned, its ground's tiles worked out and raised by every raising step's made half (its grid, rocks, palms, plants, stones and looks), every number to the last bit. A digest moves only where a change means to move an island, and is retaken in that change's own commit. All were taken once more on the play stack at 25a75dd0 when the drawing's own cuts were left out of them (#1647, OnlyHowItIsCut: how the ground, the rocks and the path's stones are parted into squares for drawing; the ground, the rocks and every face of the stones are still in). The home island's twenty were taken again when the logs round its fire were laid across and its brooms and paddles leaned with their heads at the wall's face; with those two put back all but the seeds whose walk-in hut's broom moved were as before.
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
        "8c2de1b473c81dd4",
        "3430eb29251df9cf",
        "c9c532a9c3fc259b",
        "9f299672d010b105",
        "dbc9f64888a82c4a",
        "8b0b5ad88ca9bdf8",
        "1e493bb573eca18b",
        "fee038b6bdb57221",
        "7b0c5b5c480b89e1",
        "85270f284a99e8d0",
        "0402c5e5a490f3d2",
        "b4c705cef3dd8c8a",
        "31998de9d9445898",
        "b4ecb1e23082f19d",
        "b5733d352cbb662e",
        "f0f7c245054345b8",
        "00f795c50b13de56",
        "6154a3af5a9d1466",
        "eef9bbeaa923dfb6",
        "66a4df21bbd492f5"
    };

    static readonly string[] Isles =
    {
        "976c32e19623f0ca",
        "f7e733f20571e4fc",
        "86b430ce1bb71273",
        "1b45e0a60cbde5b5",
        "b480d2ab80bcf100",
        "a3dedc0b46dff899",
        "098a777e1457e8bd",
        "eca5966ee2a23f0e",
        "311ab82dc0b90dd2",
        "a57a32d6a2eaf433",
        "b3e9a74eb51f9af0",
        "81f7183c57100af4",
        "91996d61c74c2b23",
        "0b600ff118203c99",
        "74497d89d5b41559",
        "e8945596660e1716",
        "322e7722aee779fb",
        "b11cbcdac1e1f799",
        "c7b0c678983d457f",
        "c9adbec960f90400"
    };

    static readonly string[] Cities =
    {
        "7f8b82dfad537b4c",
        "eed35c54661d8e6b",
        "596d06e0899d1746",
        "7677bc479303de5e",
        "2d88ac4aca5d16f6",
        "d4ca7955b16ed64f",
        "191dff122ace19b5",
        "ca8aee9350bd295d",
        "aa1ebc765d72ca1e",
        "ad6e95969062b8c4",
        "59c9d5ae83bbaa35",
        "03c805dca8e818ea",
        "298a7aefcff740bd",
        "d61cdb5843f93f8c",
        "beeae96fe2597057",
        "418ea5f75e5cdc67",
        "334b1995e92b1450",
        "0fcab94d146a4d19",
        "e0ebce1ebb8affd9",
        "f86e76c915e2bc1b"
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
