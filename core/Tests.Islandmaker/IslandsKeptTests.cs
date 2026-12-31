// The island cache (T124): a cached island and its city are the made ones, byte for byte in what is kept and bit for bit in their ground; what the catalogs hold comes back as the catalogs' own objects and nothing else of theirs is copied; a changed fingerprint makes the island again and lets the old ones go; a file that will not read is made again, never trusted.
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using NUnit.Framework;
using UnityEngine;

public class IslandsKeptTests
{
    static (PlacedIsland p, WorldSites ws) Mawas()
    {
        var (placed, ws) = CityThemesTests.World1(13);
        int key = ws.cityKeys.First(k => ws.ThemeOf(k).id == CityPlanTests.ThemesInPlay[0]);
        return (placed.First(x => x.key == key), ws);
    }

    static string Folder()
    {
        var at = Path.Combine(Path.GetTempPath(), "boat-islands-kept-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(at);
        return at;
    }

    static ulong Ground(IslandShape shape)
    {
        ulong h = 1469598103934665603UL;
        float reach = shape.recipe.Reach;
        for (float y = -reach; y <= reach; y += 3.3f)
            for (float x = -reach; x <= reach; x += 3.3f)
                h = (h ^ (uint)BitConverter.SingleToInt32Bits(shape.Height(new Vector2(x, y)))) * 1099511628211UL;
        return h;
    }

    [Test]
    public void ACatalogEntrysSumIsTheSameInEveryProcess() => Assert.AreEqual(1389646701, KeptCatalogs.Shallow(new object()));

    [Test, Category("Long")]
    public void ACachedIslandAndCityAreTheMadeOnes()
    {
        var (p, ws) = Mawas();
        var shape = IslandMaker.Fitted(p.recipe, out _);
        var sites = IslandMaker.Settle(shape, ws.GrantOf(p), ws.OrderOf(p));
        var bytes = IslandsKept.Bytes("test", shape, sites);
        Assert.IsTrue(IslandsKept.FromBytes("test", bytes, out var kept));
        CollectionAssert.AreEqual(bytes, IslandsKept.Bytes("test", kept.shape, kept.sites), "what is kept is the same, byte for byte");
        Assert.AreEqual(Ground(shape), Ground(kept.shape), "the ground the same at every point, bit for bit");
        var city = kept.sites.city;
        Assert.AreEqual(sites.city.plots.Count, city.plots.Count);
        Assert.AreEqual(sites.city.people, city.people);
        Assert.AreSame(sites.city.theme, city.theme, "the theme is the catalog's own");
        Assert.AreSame(shape.recipe.biome, kept.shape.recipe.biome, "the biome is the catalog's own");
        for (int k = 0; k < city.plots.Count; k++) Assert.AreSame(sites.city.plots[k].type, city.plots[k].type, "a plot's building type is the theme's own");
        Assert.AreEqual(sites.city.plots.IndexOf(sites.city.great), city.plots.IndexOf(city.great), "the great building is one of the plots, as it was");
        Assert.IsTrue(kept.sites.views.Sees(kept.shape, new Vector3(0f, 40f, 0f), new Vector3(30f, 2f, 0f)) == sites.views.Sees(shape, new Vector3(0f, 40f, 0f), new Vector3(30f, 2f, 0f)), "the views' own sight line is kept");
    }

    [Test, Category("Long")]
    public void NothingTheStaticsHoldIsCopied()
    {
        var statics = new HashSet<object>(ReferenceEqualityComparer.Instance);
        var owners = new Dictionary<object, string>(ReferenceEqualityComparer.Instance);
        foreach (var t in typeof(IslandsKept).Assembly.GetTypes())
        {
            if (t.ContainsGenericParameters || t.Name.EndsWith("Tests") || t.GetCustomAttributes(typeof(TestFixtureAttribute), true).Length > 0) continue;
            foreach (var f in t.GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
            {
                if (f.IsLiteral || f.FieldType.IsPrimitive) continue;
                object v;
                try { v = f.GetValue(null); }
                catch (TypeInitializationException) { continue; }
                string held = t.Name + "." + f.Name;
                Walk(v, statics, o => owners.TryAdd(o, held));
            }
        }
        var (placed, ws) = CityThemesTests.World1(1);
        var (mawas, mawasSites) = Mawas();
        var islands = new List<(PlacedIsland p, WorldSites ws)> { (mawas, mawasSites) };
        islands.AddRange(placed.OrderBy(x => World.Distance(x.centre, World.HomeCentre)).Take(6).Select(x => (x, ws)));
        foreach (var (p, w) in islands)
        {
            var shape = IslandMaker.Fitted(p.recipe, out _);
            var sites = IslandMaker.Settle(shape, w.GrantOf(p), w.OrderOf(p));
            Assert.IsTrue(IslandsKept.FromBytes("test", IslandsKept.Bytes("test", shape, sites), out var kept));
            var made = new HashSet<object>(ReferenceEqualityComparer.Instance);
            Walk((kept.shape, kept.sites), made, null);
            var copied = new List<string>();
            var original = new HashSet<object>(ReferenceEqualityComparer.Instance);
            Walk((shape, sites), original, o =>
            {
                if (!statics.Contains(o) || made.Contains(o)) return;
                if (o is Array a && a.Length == 0) return;
                copied.Add(o.GetType().Name + " held by " + owners[o]);
            });
            CollectionAssert.IsEmpty(copied.Distinct(), $"island {p.key}: shared with the statics, and copied by the cache");
        }
    }

    static void Walk(object root, HashSet<object> seen, Action<object> each)
    {
        var stack = new Stack<object>();
        if (root != null) stack.Push(root);
        while (stack.Count > 0)
        {
            var o = stack.Pop();
            var t = o.GetType();
            if (o is string || o is Type || o is MemberInfo || o is Delegate) continue;
            if (!t.IsValueType && !seen.Add(o)) continue;
            if (!t.IsValueType) each?.Invoke(o);
            if (o is Array a)
            {
                if (!t.GetElementType().IsPrimitive)
                    foreach (var e in a)
                        if (e != null) stack.Push(e);
                continue;
            }
            if (t.Namespace != null && t.Namespace.StartsWith("System") && !(o is IEnumerable) && !t.IsValueType) continue;
            if (o is IEnumerable list && t.Namespace != null && t.Namespace.StartsWith("System.Collections"))
            {
                foreach (var e in list)
                    if (e != null) stack.Push(e);
                continue;
            }
            foreach (var f in KeptGraph.FieldsOf(t))
            {
                if (f.FieldType.IsPrimitive || f.FieldType.IsPointer) continue;
                var v = f.GetValue(o);
                if (v != null) stack.Push(v);
            }
        }
    }

    [Test]
    public void AChangedFingerprintMakesItAgainAndLetsTheOldGo()
    {
        var placed = CityThemesTests.World1(1).placed.OrderBy(x => World.Distance(x.centre, World.HomeCentre)).First(x => CityThemesTests.World1(1).ws.GrantOf(x) != SiteGrant.City);
        var w1 = CityThemesTests.World1(1).ws;
        string at = Folder();
        try
        {
            var first = IslandsKept.SettledIn(at, "one", 1, placed.key, placed.recipe, w1.GrantOf(placed), w1.OrderOf(placed), out bool kept1);
            var second = IslandsKept.SettledIn(at, "one", 1, placed.key, placed.recipe, w1.GrantOf(placed), w1.OrderOf(placed), out bool kept2);
            Assert.IsFalse(kept1, "made the first time");
            Assert.IsTrue(kept2, "read back the second");
            Assert.AreEqual(Ground(first.shape), Ground(second.shape));
            Assert.IsTrue(Directory.Exists(Path.Combine(at, "one")));
            IslandsKept.SettledIn(at, "two", 1, placed.key, placed.recipe, w1.GrantOf(placed), w1.OrderOf(placed), out bool kept3);
            Assert.IsFalse(kept3, "another fingerprint makes it again");
            Assert.IsFalse(Directory.Exists(Path.Combine(at, "one")), "the old fingerprint's islands let go");
            var file = Directory.GetFiles(Path.Combine(at, "two"), "*" + IslandsKept.Extension).Single();
            var bytes = File.ReadAllBytes(file);
            for (int k = bytes.Length / 2; k < bytes.Length; k += 97) bytes[k] ^= 0x5a;
            File.WriteAllBytes(file, bytes);
            var again = IslandsKept.SettledIn(at, "two", 1, placed.key, placed.recipe, w1.GrantOf(placed), w1.OrderOf(placed), out bool kept4);
            Assert.IsFalse(kept4, "a spoilt file is made again");
            Assert.AreEqual(Ground(first.shape), Ground(again.shape));
            File.WriteAllBytes(file, new byte[] { 1, 2, 3 });
            IslandsKept.SettledIn(at, "two", 1, placed.key, placed.recipe, w1.GrantOf(placed), w1.OrderOf(placed), out bool kept5);
            Assert.IsFalse(kept5, "a file that will not read is made again");
        }
        finally { Directory.Delete(at, true); }
    }

    static Dictionary<string, (string folder, string[] references)> AsmdefsOn(string root)
    {
        var all = new Dictionary<string, (string, string[])>();
        foreach (var f in Directory.GetFiles(Path.Combine(root, "unity", "Assets"), "*.asmdef", SearchOption.AllDirectories))
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(f));
            var refs = doc.RootElement.TryGetProperty("references", out var r) ? r.EnumerateArray().Select(x => x.GetString()).ToArray() : new string[0];
            all[doc.RootElement.GetProperty("name").GetString()] = (Path.GetRelativePath(root, Path.GetDirectoryName(f)).Replace('\\', '/'), refs);
        }
        return all;
    }

    [Test]
    public void AnIslandThatCameWithTheGameIsReadAndNeitherMadeNorKeptAgain()
    {
        var w1 = CityThemesTests.World1(1).ws;
        var placed = CityThemesTests.World1(1).placed.OrderBy(x => World.Distance(x.centre, World.HomeCentre)).First(x => w1.GrantOf(x) != SiteGrant.City);
        string came = Folder(), own = Folder(), was = IslandsKept.Shipped;
        try
        {
            var made = IslandsKept.SettledIn(came, "as it came", 1, placed.key, placed.recipe, w1.GrantOf(placed), w1.OrderOf(placed), out _);
            IslandsKept.Shipped = came;
            var read = IslandsKept.SettledIn(own, "as it came", 1, placed.key, placed.recipe, w1.GrantOf(placed), w1.OrderOf(placed), out bool kept);
            Assert.IsTrue(kept);
            Assert.AreEqual(Ground(made.shape), Ground(read.shape));
            Assert.IsFalse(Directory.Exists(Path.Combine(own, "as it came")));
        }
        finally
        {
            IslandsKept.Shipped = was;
            foreach (string at in new[] { came, own }) if (Directory.Exists(at)) Directory.Delete(at, true);
        }
    }

    [Test]
    public void ATornFileIsMadeAgainOnceAndOneThatCannotBeWrittenLeavesNothing()
    {
        var w1 = CityThemesTests.World1(1).ws;
        var placed = CityThemesTests.World1(1).placed.OrderBy(x => World.Distance(x.centre, World.HomeCentre)).First(x => w1.GrantOf(x) != SiteGrant.City);
        string at = Folder(), was = IslandsKept.Shipped;
        IslandsKept.Shipped = null;
        bool Kept()
        {
            IslandsKept.SettledIn(at, "torn", 1, placed.key, placed.recipe, w1.GrantOf(placed), w1.OrderOf(placed), out bool kept);
            return kept;
        }
        try
        {
            Assert.IsFalse(Kept());
            Assert.IsTrue(Kept());
            string file = Directory.GetFiles(at, "*", SearchOption.AllDirectories).Single();
            var whole = File.ReadAllBytes(file);
            foreach (var torn in new[] { whole.Take(whole.Length / 2).ToArray(), new byte[whole.Length], new byte[0] })
            {
                File.WriteAllBytes(file, torn);
                Assert.IsFalse(Kept(), "a torn one is not read");
                Assert.IsTrue(Kept(), "and is made again once, not at every start");
            }
            File.Delete(file);
            Directory.CreateDirectory(file);
            Assert.IsFalse(Kept(), "it cannot be put there, and the island is made all the same");
            Assert.IsEmpty(Directory.GetFiles(at, "*", SearchOption.AllDirectories), "no half file is left to fill the disk");
        }
        finally
        {
            IslandsKept.Shipped = was;
            Directory.Delete(at, true);
        }
    }

    [Test]
    public void TheCoresFingerprintCoversEveryAssemblyTheIslandMakerReferences()
    {
        var root = IslandsKeptInTheCore.Root();
        var asmdefs = AsmdefsOn(root);
        var sources = IslandsKeptInTheCore.Sources(root);
        var reached = new HashSet<string>();
        var stack = new Stack<string>(new[] { "Boat.IslandMaker" });
        while (stack.Count > 0)
        {
            var name = stack.Pop();
            if (!reached.Add(name)) continue;
            foreach (var r in asmdefs[name].references) stack.Push(r);
        }
        foreach (var name in reached)
            CollectionAssert.Contains(sources, asmdefs[name].folder, name + " is reached by the island maker, so its folder is in the fingerprint");
        foreach (var name in new[] { "Boat.World", "Boat.Paths", "Boat.Materials", "Boat.CityKindFaces", "Boat.Kit" })
            Assert.IsTrue(reached.Contains(name), name);
        CollectionAssert.Contains(sources, "core/UnityMath");
        CollectionAssert.DoesNotContain(sources, asmdefs["Boat.KitDrawn"].folder, "a folder of an assembly the island maker cannot reach is not");
    }

    [Test]
    public void TheGamesFingerprintIsMadeOfEveryAssemblyReachedFromTheIslandMaker()
    {
        var root = IslandsKeptInTheCore.Root();
        var asmdefs = AsmdefsOn(root);
        var fromAsmdefs = IslandsKept.Reached("Boat.IslandMaker", n => asmdefs[n].references);
        var folders = fromAsmdefs.Select(n => asmdefs[n].folder).Append("core/UnityMath").OrderBy(x => x, StringComparer.Ordinal).ToList();
        CollectionAssert.AreEqual(folders, IslandsKeptInTheCore.Sources(root).OrderBy(x => x, StringComparer.Ordinal).ToList(), "the game and the core take the same list");
        var graph = new Dictionary<string, string[]>
        {
            ["Boat.IslandMaker"] = new[] { "Boat.World", "Boat.Kit", "UnityEngine.CoreModule", "netstandard" },
            ["Boat.Kit"] = new[] { "Boat.Materials", "Boat.World", "Boat.IslandMaker" },
            ["Boat.Materials"] = new[] { "Boat.Deep" },
            ["Boat.World"] = new string[0],
            ["Boat.Deep"] = new string[0],
        };
        CollectionAssert.AreEqual(new[] { "Boat.Deep", "Boat.IslandMaker", "Boat.Kit", "Boat.Materials", "Boat.World" }, IslandsKept.Reached("Boat.IslandMaker", n => graph[n]), "every assembly of ours reached, each once, in order");
    }

    [Test]
    public void PastWhatTheDiskIsLetHoldTheOldestGoesFirst()
    {
        string at = Path.Combine(TestContext.CurrentContext.WorkDirectory, "isles-held-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(at);
        try
        {
            foreach (var (name, day) in new[] { ("a", 1), ("b", 3), ("c", 2) })
            {
                string file = Path.Combine(at, name + IslandsKept.Extension);
                File.WriteAllBytes(file, new byte[100]);
                File.SetLastWriteTimeUtc(file, new DateTime(2026, 1, day));
            }
            RockKept.LetTheOldestGo(at, IslandsKept.Extension, 250);
            Assert.That(Array.ConvertAll(Directory.GetFiles(at), Path.GetFileNameWithoutExtension), Is.EquivalentTo(new[] { "b", "c" }));
        }
        finally { Directory.Delete(at, true); }
    }
}
