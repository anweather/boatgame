// Everything an island's making gives, over seeds 1 to 20, held to a digest each taken on code without the faster making (develop's at 9f81fbde, then the play stack's at d9bc4f16; the isles' and the cities' again when the plans took new fields, each island that moved named in that commit; all 60 on stack/1224-next as they stood at abf210f8d, where the plans had new fields and the cliffs fresh scars: taken as they were, not proved island by island): the home island, a made island and a great city, each planned, its ground's tiles worked out and raised by every raising step's made half (its grid, rocks, palms, plants, stones and looks), every number to the last bit. A digest moves only where a change means to move an island, and is retaken in that change's own commit. All were taken once more on the play stack at 25a75dd0 when the drawing's own cuts were left out of them (#1647, OnlyHowItIsCut: how the ground, the rocks and the path's stones are parted into squares for drawing; the ground, the rocks and every face of the stones are still in). All 60 were taken again on stack/1224-evening: two merges of 24 December had moved them on purpose and kept no new ones, the ten more mends of the first three hours (50636c3e9: bushes with stems, split logs, landings, grass that thins out) and the last things on the ground (6437af6f3: the dry reef, landings, hillsides), found by making home and the near isle of seed 1 at each merge; the evening's own joins, the hanging stones' among them, moved neither of those two. The cities and the other seeds were taken as they stood, not traced one by one. The home island's twenty were taken again when the logs round its fire were laid across and its brooms and paddles leaned with their heads at the wall's face; with those two put back all but the seeds whose walk-in hut's broom moved were as before. The home island's twenty were taken once more where those two branches met (batch/faults-on-develop): both had moved home. On 27 December the home island's twenty were taken again for the cooking smoke (0a2fa6c06): the village's ground says where the great tree's crown is (VillageGroundMap.crown), and with that one field left out all twenty were as before. The cities' twenty were taken again for the cities' own colours (acfd9fce2): their materials name the ground they come from (CityMaterials.biome) and two roofs have looks of their own; with those put back all twenty were as before. The home island's twenty were taken once more on 27 December for the houses, sheds and racks that stood in the sea and now stand ashore (88facc1d9, HomeVillage.Ashore and Shore): sixteen moved, worlds 1, 2, 8 and 16 did not, and with those two moves put back all twenty were as before. The cities' twenty again when the cities' branches were joined (#1794): today's planner had been mended by briefs 495, 502 and 503 (streets in their hill, level squares, floors raised to a street, chalk's dug rib), so all moved; home and the near isles kept theirs to the bit, the fields a plan got since left out while empty.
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
        "380db00dbc77953d",
        "3883d14a8ea1a23e",
        "ba30bc2e94562136",
        "bae362fa6a411387",
        "dfed3b8b3909645d",
        "12a09e18c58677e9",
        "fa0b1831f52739bf",
        "40f4db65ebdb686e",
        "53fa784813c6d72c",
        "5bf14c69f77bac56",
        "0286635bf6959777",
        "683f880b091b4a10",
        "380c570909807c11",
        "893baad4fea18e12",
        "ebcb2b1e0e8a678f",
        "a001d6bab1ccbcd6",
        "d6080c24eaf80d93",
        "5193f51f8db40326",
        "2f99c4c8f763ae36",
        "a16f63403ac3243a"
    };

    static readonly string[] Isles =
    {
        "8b4a88533aa0f182",
        "f6cf9d0d9ceb2c42",
        "63f416c636290fe8",
        "682434ec1e17215e",
        "7717878c5eec8e95",
        "107f0b5d04f18aa6",
        "8292e4977ac8861e",
        "cf3e82087712b8d3",
        "57f4090393e3a7f9",
        "e7a195940ca205e7",
        "4011dfccdb641cc0",
        "4121d67fa35de973",
        "d5977f2d39970a4e",
        "20950c253708de06",
        "43e4ed8588a6f72b",
        "c4420b659a273b8a",
        "82a00c17a3e0bd35",
        "758fd7545ac5a947",
        "26755f7d8fc3f099",
        "2e5118885f1812f9"
    };

    static readonly string[] Cities =
    {
        "709267d852d374a0",
        "6dc949ea08a277fd",
        "ba4a4807fa805954",
        "939b1e98384290dd",
        "91521de881fb90a2",
        "b36dd9599468d433",
        "cfc9cb9db585e200",
        "fecc0fe0cb1f4183",
        "a4fa52bc932de09b",
        "4b244aa79881bb87",
        "6d228233c650d15e",
        "b3b9fd015f81179d",
        "292f8e4e8f0a1655",
        "b3797c3bc6edfa97",
        "851c113c76280b9b",
        "b7553f1307f16c80",
        "8d02d3c3c0b2dfc1",
        "e6157ca914536fb6",
        "f0a12c28d4e96eef",
        "299b349442471ce1"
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

        static readonly (Type of, string field)[] AddedSince =
        {
            (typeof(RaisedIsland), nameof(RaisedIsland.raisedSteps)),
            (typeof(ForestTrees.Tree), nameof(ForestTrees.Tree.blown)), (typeof(ForestTrees.Tree), nameof(ForestTrees.Tree.kept)), (typeof(ForestTrees.Tree), nameof(ForestTrees.Tree.sunk)),
            (typeof(ForestTrees.Tree), nameof(ForestTrees.Tree.broad)), (typeof(ForestTrees.Tree), nameof(ForestTrees.Tree.tilt)), (typeof(ForestTrees.Tree), nameof(ForestTrees.Tree.roofed)),
            (typeof(PlantedPiece), nameof(PlantedPiece.blown)), (typeof(PlantedPiece), nameof(PlantedPiece.sunk)), (typeof(PlantedPiece), nameof(PlantedPiece.tilt)),
            (typeof(FloraPiece), nameof(FloraPiece.lean)), (typeof(PlantedIsland), nameof(PlantedIsland.wind)),
            (typeof(IslandPlan), nameof(IslandPlan.cityGround)), (typeof(IslandPlan), nameof(IslandPlan.streetsByTheMetre)), (typeof(IslandPlan), nameof(IslandPlan.living)),
            (typeof(IslandRecipe), nameof(IslandRecipe.body)), (typeof(CityPlan), nameof(CityPlan.lashed)), (typeof(CityPlot), nameof(CityPlot.onPoles)),
            (typeof(GroundStep.Made), nameof(GroundStep.Made.skinLooks)), (typeof(GroundStep.Made), nameof(GroundStep.Made.skinOvers)), (typeof(StreetBeds), nameof(StreetBeds.byTheMetre)), (typeof(StreetBeds), nameof(StreetBeds.runs)),
        };

        static bool AddedAndEmpty(FieldInfo f, object o) => AddedSince.Contains((f.DeclaringType, f.Name)) && (f.GetValue(o) is null or false or 0f or 0 or ICollection { Count: 0 } || f.GetValue(o) is Vector2 v && v == Vector2.zero);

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
