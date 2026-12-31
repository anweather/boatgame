// The grass's shader stops at a dot as soon as it knows nothing shows there (brief 561): it may only stop on the very value it has just thrown the dot away by, or the dot is left standing black (a share of exactly nothing passes clip and did so once).
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;

public class GrassLeavesEarlyTests
{
    static string[] Lines()
    {
        var at = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (!Directory.Exists(Path.Combine(at.FullName, "unity/Assets"))) at = at.Parent;
        return File.ReadAllLines(Path.Combine(at.FullName, "unity/Assets/Boat/Scripts/Look/Shaders/Grass.shader")).Select(l => l.Trim()).ToArray();
    }

    [Test]
    public void ItLeavesOnlyByWhatThrewTheDotAway()
    {
        var lines = Lines();
        var leaves = Enumerable.Range(0, lines.Length).Where(k => lines[k].StartsWith("[branch] if (NothingRound(")).ToArray();
        Assert.That(leaves.Length, Is.GreaterThanOrEqualTo(4));
        foreach (int k in leaves)
        {
            string by = Regex.Match(lines[k], @"NothingRound\((.*)\)\) return").Groups[1].Value;
            Assert.That(lines[k - 1], Is.EqualTo($"clip({by});"), $"line {k + 1}");
        }
    }

    [Test]
    public void AShareOfNothingIsThrownAway() => Assert.That(Lines().Any(l => l == "clip(grow);"), Is.False);
}
