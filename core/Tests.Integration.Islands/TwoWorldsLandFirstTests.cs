// Two players' worlds side by side with the great cities made land first (#1794, -land-first): whoever asks for the islands, in whatever order, on whatever thread, with an island's choice handed out with the game, found by the sums or read back from this machine, and the first or the second time in one run, every city's island is the same recipe, the same sites, plan and works in every value and the same ground underfoot. The same with the switch off, and a world of today's made after one of the new ones is still today's.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;

[TestFixture, NonParallelizable]
public sealed class TwoWorldsLandFirstTests
{
    static string Resources(string folder)
    {
        for (var up = new DirectoryInfo(AppContext.BaseDirectory); up != null; up = up.Parent)
            if (Directory.Exists(Path.Combine(up.FullName, "unity/Assets/Resources", folder))) return Path.Combine(up.FullName, "unity/Assets/Resources", folder);
        throw new DirectoryNotFoundException(folder);
    }

    static List<(string, string)> Read(string folder) => Directory.GetFiles(Resources(folder), "*.json").Select(f => (Path.GetFileName(f), File.ReadAllText(f))).ToList();

    static ILandFirst Cities(bool handed)
    {
        string chosen = File.ReadAllText(Path.Combine(Resources(CityRecipes.Folder), LandFirstCities.Chosen + ".txt"));
        return new HulkCitiesFirst(new LandFirstCities(Read(CityRecipes.Folder), handed ? chosen : chosen.Split('\n')[0], CityRecipes.TownsKept()), Read(HulkRecipe.Folder));
    }

    string was, folder;

    [SetUp]
    public void OnAFolderOfItsOwn()
    {
        was = IslandsKept.Folder;
        folder = Path.Combine(Path.GetTempPath(), "two-worlds-" + Guid.NewGuid().ToString("N"));
        IslandsKept.Folder = null;
        LandFirst.By = null;
    }

    [TearDown]
    public void TakenBack()
    {
        LandFirst.By = null;
        IslandsKept.Folder = was;
        if (Directory.Exists(folder)) Directory.Delete(folder, true);
    }

    static string World(int seed, bool backwards = false)
    {
        var world = new IslandWorld();
        var made = MadeIslands.Use(world);
        var cities = made.PlacedIn(seed).Where(p => made.GrantOf(seed, p) == SiteGrant.City).OrderBy(p => p.key).ToList();
        var said = new SortedDictionary<int, string>();
        foreach (var p in backwards ? Enumerable.Reverse(cities) : cities)
        {
            var (shape, sites) = made.SettledOf(seed, p);
            var all = new List<IslandPlan>();
            made.In(seed, p.i, p.j, all);
            var plan = all.Single(q => (q.centre - p.centre).magnitude < 1f);
            var ground = new System.Text.StringBuilder();
            for (int j = -40; j <= 40; j++)
                for (int i = -40; i <= 40; i++) ground.Append(BitConverter.SingleToInt32Bits(plan.HeightOrShips(p.centre + new Vector2(i, j) * (plan.half / 40f)))).Append(' ');
            string recipe = string.Join(",", KeptGraph.FieldsOf(typeof(IslandRecipe)).Select(f => f.GetValue(p.recipe)).Select(v => v is Biome b ? b.id : v is float x ? x.ToString("R") : v?.ToString()));
            said[p.key] = $"{seed} {sites.order?.theme?.id} {(shape.worn != null ? "land first" : "today's")} recipe {IslandsKept.Short(recipe)} island {Everything.Of(sites, shape)} ground {IslandsKept.Short(ground.ToString())}";
        }
        MadeIslands.Stop(world);
        return string.Join("\n", said.Values);
    }

    static string Fresh(int seed, bool on, bool handed = true, bool backwards = false)
    {
        LandFirst.By = on ? Cities(handed) : null;
        return World(seed, backwards);
    }

    [TestCase(1), TestCase(2), TestCase(12), TestCase(26), Category("Long")]
    public void AHostAndAGuestStandOnTheSameLand(int seed)
    {
        string host = Fresh(seed, true);
        TestContext.Out.WriteLine(host);
        Assert.That(host, Does.Contain("land first"));
        Assert.That(Fresh(seed, true, backwards: true), Is.EqualTo(host), "the guest asks the other way round");
        Assert.That(World(seed), Is.EqualTo(host), "opened again in the same run");
    }

    [TestCase(1), TestCase(2), TestCase(12), TestCase(26), Category("Long")]
    public void AnIslandsChoiceIsTheSameFoundOrReadBack(int seed)
    {
        IslandsKept.Folder = folder;
        string found = Fresh(seed, true, handed: false);
        foreach (string f in Directory.GetFiles(folder, "*" + IslandsKept.Extension, SearchOption.AllDirectories)) File.Delete(f);
        Assert.That(Directory.GetFiles(folder, "*" + ChoicesKept.Extension, SearchOption.AllDirectories), Is.Not.Empty);
        Assert.That(Fresh(seed, true, handed: false), Is.EqualTo(found), "the choice read back from this machine");
        IslandsKept.Folder = null;
        Assert.That(Fresh(seed, true), Is.EqualTo(found), "the choice handed out with the game");
    }

    [TestCase(1), TestCase(2, Category = "Long")]
    public void TwoWorldsMadeAtOnceAreTheSame(int seed)
    {
        LandFirst.By = Cities(true);
        var two = new string[2];
        Parallel.For(0, 2, k => two[k] = World(seed, k == 1));
        TestContext.Out.WriteLine(two[0]);
        Assert.That(two[1], Is.EqualTo(two[0]));
    }

    [TestCase(1), TestCase(2), TestCase(12), TestCase(26), Category("Long")]
    public void WithTheSwitchOffAWorldIsTodaysWhateverWasMadeBefore(int seed)
    {
        string today = Fresh(seed, false);
        Assert.That(today, Does.Not.Contain("land first"));
        LandFirst.By = Cities(true);
        MadeIslands.Use(new IslandWorld()).PlacedIn(seed);
        Assert.That(Fresh(seed, false, backwards: true), Is.EqualTo(today));
    }

    sealed class Everything
    {
        readonly BinaryWriter w;
        readonly Dictionary<object, int> seen = new(ReferenceEqualityComparer.Instance);

        Everything(Stream to) => w = new BinaryWriter(to);

        public static string Of(params object[] all)
        {
            using var sha = System.Security.Cryptography.SHA256.Create();
            using (var to = new System.Security.Cryptography.CryptoStream(Stream.Null, sha, System.Security.Cryptography.CryptoStreamMode.Write))
            {
                var e = new Everything(to);
                foreach (var o in all) e.Value(o);
                e.w.Flush();
            }
            return Convert.ToHexString(sha.Hash).Substring(0, 16).ToLowerInvariant();
        }

        void Value(object o)
        {
            switch (o)
            {
                case null: w.Write(-1); return;
                case float f: w.Write(f); return;
                case double d: w.Write(d); return;
                case string s: w.Write(s); return;
                case IConvertible c: w.Write(c.ToInt64(null)); return;
            }
            var type = o.GetType();
            if (!type.IsValueType)
            {
                if (seen.TryGetValue(o, out int before)) { w.Write(before); return; }
                seen[o] = seen.Count;
            }
            w.Write(type.FullName);
            if (o is Delegate call)
            {
                w.Write(call.Method.Name);
                Value(call.Target);
            }
            else if (o is System.Collections.IEnumerable list && !KeptGraph.OwnType(type))
            {
                int n = 0;
                foreach (var x in list) { Value(x); n++; }
                w.Write(n);
            }
            else foreach (var field in KeptGraph.FieldsOf(type)) Value(field.GetValue(o));
        }
    }
}
