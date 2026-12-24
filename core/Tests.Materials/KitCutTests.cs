using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;

// The kit's shader throws no dot away unless something is burnt through (#1647): a shader that can makes a card draw every wall behind a wall, so each clip of the kit's own files stands under KIT_CUT, the word is one of the pass's forms, and the form that cuts holds the rain too.
public class KitCutTests
{
    static string Folder
    {
        get
        {
            var at = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
            while (at != null && !Directory.Exists(Path.Combine(at.FullName, "unity/Assets"))) at = at.Parent;
            return Path.Combine(at.FullName, "unity/Assets/Boat/Scripts/Materials/Shaders");
        }
    }

    [Test]
    public void NothingIsCutButUnderItsOwnWord()
    {
        int cuts = 0;
        foreach (var file in Directory.GetFiles(Folder, "Kit*").Where(f => !f.EndsWith(".meta")))
        {
            bool under = false;
            foreach (var line in File.ReadAllLines(file).Select(l => l.Trim()).Where(l => !l.StartsWith("//")))
            {
                if (line == "#ifdef KIT_CUT") under = true;
                else if (line.StartsWith("#endif")) under = false;
                if (!Regex.IsMatch(line, @"\b(clip\s*\(|discard\b)")) continue;
                cuts++;
                Assert.That(under, Is.True, $"{Path.GetFileName(file)}: {line}");
            }
        }
        Assert.That(cuts, Is.EqualTo(1), "a deck and a sail burnt through are cut");
    }

    [Test]
    public void TheFormThatCutsHoldsTheRain()
    {
        string kit = File.ReadAllText(Path.Combine(Folder, "Kit.shader"));
        Assert.That(kit, Does.Contain("#pragma multi_compile_fragment _ KIT_WET KIT_CUT"));
        Assert.That(kit, Does.Match(@"#if defined\(KIT_CUT\) && !defined\(KIT_WET\)\s+#define KIT_WET 1"));
    }
}
