// SceneIds (T19) on the committed scene: the same scene with its ids renumbered as a rebuild renumbers them gives the same file, and every reference still finds its object.
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;

public class SceneIdsTests
{
    static string Scene()
    {
        var dir = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (dir != null && !File.Exists(Path.Combine(dir.FullName, "unity/Assets/Boat/Scenes/SailingTest.unity"))) dir = dir.Parent;
        Assert.That(dir, Is.Not.Null, "the scene file");
        return File.ReadAllText(Path.Combine(dir.FullName, "unity/Assets/Boat/Scenes/SailingTest.unity"));
    }

    static string Renumbered(string scene, long salt)
    {
        var ids = new Dictionary<long, long>();
        foreach (Match m in Regex.Matches(scene, @"^--- !u!\d+ &(\d+)", RegexOptions.Multiline))
        {
            long id = long.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture);
            if (id < SceneIds.KeptBelow || id == long.MaxValue) continue;
            ids[id] = 100000 + (long)(SceneIds.Hash(id.ToString(CultureInfo.InvariantCulture) + salt) % 4_000_000_000UL);
        }
        string swap(Match m) => ids.TryGetValue(long.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture), out var to) ? m.Groups[1].Value + to.ToString(CultureInfo.InvariantCulture) + m.Groups[3].Value : m.Value;
        scene = Regex.Replace(scene, @"(^--- !u!\d+ &)(\d+)()", swap, RegexOptions.Multiline);
        return Regex.Replace(scene, @"(\{fileID: )(\d+)(\})", swap);
    }

    [Test]
    public void ARenumberedSceneComesOutTheSame()
    {
        var scene = Scene();
        var a = SceneIds.Stable(Renumbered(scene, 1));
        var b = SceneIds.Stable(Renumbered(scene, 2));
        Assert.That(a, Is.Not.EqualTo(Renumbered(scene, 1)));
        Assert.That(b, Is.EqualTo(a));
        Assert.That(SceneIds.Stable(a), Is.EqualTo(a));
    }

    [Test, Category("Smoke")]
    public void EveryReferenceFindsItsObject()
    {
        var made = SceneIds.Stable(Renumbered(Scene(), 3));
        var heads = new HashSet<long>();
        foreach (Match m in Regex.Matches(made, @"^--- !u!\d+ &(-?\d+)", RegexOptions.Multiline)) Assert.That(heads.Add(long.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture)), Is.True, "an id given twice");
        foreach (Match m in Regex.Matches(made, @"\{fileID: (-?\d+)\}"))
        {
            long id = long.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture);
            if (id != 0) Assert.That(heads.Contains(id), Is.True, "a reference to " + id);
        }
        Assert.That(Regex.Matches(made, @"^--- ", RegexOptions.Multiline).Count, Is.EqualTo(Regex.Matches(Scene(), @"^--- ", RegexOptions.Multiline).Count));
    }
}
