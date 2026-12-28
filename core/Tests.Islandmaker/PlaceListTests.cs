// The one list of places (PlaceList): every class that says its own places is in it and every place in it is laid, drawn and made by its own kit; adding a place is one line there, so nothing the places share (the grounds, the plans, the drawer, the building kinds, the island tool, the kit bench, the walls' test) names a place, its kit or its key.
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using NUnit.Framework;

public class PlaceListTests
{
    static readonly string[] Shared =
    {
        "unity/Assets/Boat/Scripts/IslandMaker/City/Grounds/SettlementGrounds.cs", "unity/Assets/Boat/Scripts/IslandMaker/City/Grounds/QuarterPieces.cs", "unity/Assets/Boat/Scripts/IslandMaker/City/SettlementKinds.cs",
        "core/Islands/Program.cs", "core/Islands/PlacesTool.cs", "core/Tests.Islandmaker/WaysThroughWallsTests.cs",
        "tools/kit-bench/bench.mjs", "tools/kit-bench/lib.mjs", "tools/kit-bench/scenes.mjs", "tools/kit-bench/Meshes/Program.cs", "tools/kit-bench/Meshes/Scene.cs",
    };

    static string Repo()
    {
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (d != null && !Directory.Exists(Path.Combine(d.FullName, "tools", "kit-bench"))) d = d.Parent;
        Assert.IsNotNull(d, "the repository's root");
        return d.FullName;
    }

    static (System.Type type, MadePlace[] places)[] Saying() =>
        typeof(PlaceList).Assembly.GetTypes().Select(t => (t, f: t.GetField("Places", BindingFlags.Public | BindingFlags.Static)))
            .Where(x => x.f != null && x.f.FieldType == typeof(MadePlace[])).Select(x => (x.t, (MadePlace[])x.f.GetValue(null))).ToArray();

    [Test]
    public void EveryPlaceThatSaysItselfIsInTheOneList()
    {
        var saying = Saying();
        Assert.GreaterOrEqual(saying.Length, 4);
        foreach (var (type, places) in saying)
            foreach (var p in places) CollectionAssert.Contains(PlaceList.All, p, $"{type.Name}'s {p.key} is not in PlaceList.All: add its line there");
        CollectionAssert.AllItemsAreUnique(PlaceList.All.Select(p => p.key));
        CollectionAssert.AllItemsAreUnique(PlaceList.All.Select(p => p.kit).Where(k => k != null).Distinct().SelectMany(k => k.kinds), "two places call two kinds by one name");
    }

    [Test]
    public void APlaceIsOneLineInOneFile()
    {
        string root = Repo(), list = File.ReadAllText(Path.Combine(root, "unity/Assets/Boat/Scripts/IslandMaker/City/Grounds/PlaceList.cs"));
        foreach (var (type, _) in Saying()) Assert.AreEqual(1, Regex.Matches(list, $@"\b{type.Name}\b").Count, $"{type.Name} in PlaceList.cs");
        var words = Saying().Where(s => s.type != typeof(FjordTownDrawn)).SelectMany(s => s.places.Select(p => p.key).Concat(new[] { s.type.Name, Regex.Replace(s.type.Name, "(Drawn|Ground|Made)$", "") })).Distinct().ToArray();
        foreach (string file in Shared)
        {
            string code = File.ReadAllText(Path.Combine(root, file));
            foreach (string w in words) Assert.IsFalse(Regex.IsMatch(code, $@"(?<![\w-]){Regex.Escape(w)}(Kit|Works|Drawn|Ground)?(?![\w-])"), $"{file} names {w}: ask the list of places");
        }
    }

    [Test]
    public void EveryPlaceIsLaidDrawnAndMadeByItsOwnKit()
    {
        foreach (var p in PlaceList.All.Where(p => p.ready()))
        {
            Assert.AreSame(p.Plan, TestGroundVillages.Plan(p.key));
            Assert.AreSame(p.Ground, TestGrounds.Of(p.key));
            Assert.AreEqual(p.key, p.Plan.key);
            if (p.standsOn == null) Assert.IsNotEmpty(p.Plan.buildings, p.key);
            foreach (var b in p.Plan.buildings) Assert.IsTrue(b.kit == null || p.kit.Has(b.kit), $"{p.key}'s {b.household.name} is of a kind its kit has not: {b.kit}");
        }
        Assert.Throws<System.Collections.Generic.KeyNotFoundException>(() => TestGroundVillages.Plan("nowhere"));
    }

    static bool Number(UnityEngine.Vector3 p) => float.IsFinite(p.x) && float.IsFinite(p.y) && float.IsFinite(p.z);

    [Test]
    public void EveryPointOfEveryPlaceIsANumber()
    {
        var bad = new System.Collections.Generic.List<string>();
        foreach (var p in PlaceList.All.Where(p => p.ready() && p.kit != null))
        {
            var made = p.Plan.buildings.Where(b => b.kit != null).Select(b => (name: b.household.name, recipe: SettlementKinds.Make(b, CottageDress.Below(b, p.Ground.Height))));
            foreach (var (name, r) in made.Concat(p.Plan.pieces.Select(t => (name: t.recipe.type, t.recipe))))
            {
                foreach (var g in r.grown)
                    if (g.vertices.Count(v => !Number(v)) + g.normals.Count(v => !Number(v)) is var n && n > 0) bad.Add($"{p.key}'s {name}, its {g.look}: {n}");
                foreach (var b in r.near.Concat(r.block).Concat(r.inside).Concat(r.within))
                    if (!Number(b.at) || !Number(b.size)) bad.Add($"{p.key}'s {name}, a box of {b.look}");
            }
        }
        Assert.IsEmpty(bad, string.Join("; ", bad));
    }
}
