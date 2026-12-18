// Every chance moment (D23) is begun in play: the type that begins it is made by a file a MonoBehaviour of the game reaches (B497: lightning on the mast and the chafed line were built and tested in the core, and nothing in play ever made one), but for those listed as not yet in play with the task that puts them there.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;

public class ChanceMomentsInPlayTests
{
    static readonly Dictionary<ChanceKind, string> BegunBy = new()
    {
        [ChanceKind.Lightning] = "MastLightning",
        [ChanceKind.ChafedLine] = "LineChafe",
        [ChanceKind.BigSea] = "FreakWaves",
        [ChanceKind.Bite] = "FishingLine",
    };

    static readonly Dictionary<ChanceKind, string> NotYetInPlay = new()
    {
        [ChanceKind.Lightning] = "B511",
        [ChanceKind.ChafedLine] = "B512",
    };

    static readonly string[] NotPlay = { "/Tests/", "/Measure/", "/Net/Runs/", "/Editor/" };

    static Dictionary<string, string> sources;

    static Dictionary<string, string> Sources()
    {
        if (sources != null) return sources;
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (d != null && !Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "Boat", "Scripts"))) d = d.Parent;
        Assert.That(d, Is.Not.Null, "the game's scripts");
        var root = Path.Combine(d.FullName, "unity", "Assets", "Boat", "Scripts");
        sources = Directory.EnumerateFiles(root, "*.cs", SearchOption.AllDirectories)
            .Where(f => !NotPlay.Any(n => f.Replace('\\', '/').Contains(n)))
            .ToDictionary(f => f, File.ReadAllText);
        return sources;
    }

    static bool IsPlay(string text) => Regex.IsMatch(text, @":\s*(NetworkBehaviour|MonoBehaviour)\b");

    public static string PlayReach(string type)
    {
        var src = Sources();
        var seen = new HashSet<string>();
        var names = new Queue<string>();
        foreach (var (file, text) in src)
            if (text.Contains($"new {type}(") && seen.Add(file))
            {
                if (IsPlay(text)) return file;
                names.Enqueue(Path.GetFileNameWithoutExtension(file));
            }
        while (names.Count > 0)
        {
            var word = new Regex($@"\b{Regex.Escape(names.Dequeue())}\b");
            foreach (var (file, text) in src)
            {
                if (seen.Contains(file) || !word.IsMatch(text)) continue;
                seen.Add(file);
                if (IsPlay(text)) return file;
                names.Enqueue(Path.GetFileNameWithoutExtension(file));
            }
        }
        return null;
    }

    [Test]
    public void EveryKindNamesTheTypeThatBeginsIt()
    {
        foreach (ChanceKind kind in Enum.GetValues(typeof(ChanceKind)))
            if (kind != ChanceKind.None) Assert.That(BegunBy.ContainsKey(kind), $"{kind}: which type begins it in play?");
    }

    [Test]
    public void EveryKindIsBegunInPlayButThoseWaitingOnTheirTask()
    {
        foreach (var (kind, type) in BegunBy)
        {
            var reach = PlayReach(type);
            if (NotYetInPlay.TryGetValue(kind, out var task))
                Assert.That(reach, Is.Null, $"{kind} is made in play now ({reach}): take it off NotYetInPlay ({task}) and D23's table's mark");
            else
                Assert.That(reach, Is.Not.Null, $"{kind}: nothing in play makes a {type}, so the moment never happens");
        }
    }
}
