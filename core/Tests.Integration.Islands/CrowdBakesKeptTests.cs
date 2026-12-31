// The people's moves for the crowd are laid once and read at every later start (CrowdBakesKept, 655): the same halves and the same clips; a changed move, a changed body or other acts lay their own.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;

[NonParallelizable]
public class CrowdBakesKeptTests
{
    static readonly string[] builds = { "man", "boy" };
    string folder;
    (string folder, string shipped) before;

    [SetUp]
    public void Keep()
    {
        before = (RockKept.Folder, RockKept.Shipped);
        folder = Path.Combine(Path.GetTempPath(), "bakes-kept-" + Guid.NewGuid().ToString("N"));
        (RockKept.Folder, RockKept.Shipped) = (folder, null);
        WorkKept.CodeFrom(() => "one build");
    }

    [TearDown]
    public void LetGo()
    {
        (RockKept.Folder, RockKept.Shipped) = before;
        WorkKept.CodeFrom(null);
        if (Directory.Exists(folder)) Directory.Delete(folder, true);
    }

    static string People(params string[] parts)
    {
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (!Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "Boat", "People"))) d = d.Parent;
        return Path.Combine(d.FullName, "unity", "Assets", "Boat", "People", Path.Combine(parts));
    }

    static PersonMoves Moves(string changed = null)
    {
        var all = new PersonMoves();
        foreach (var f in Directory.GetFiles(People("Moves"), "*.bytes"))
        {
            var data = File.ReadAllBytes(f);
            if (Path.GetFileNameWithoutExtension(f) == changed) data[^1] ^= 1;
            all.Add(Path.GetFileNameWithoutExtension(f), data);
        }
        return all;
    }

    static List<PersonFrame> Bodies(Func<string, string> text = null)
    {
        string told = File.ReadAllText(People("bodies.txt"));
        var all = PersonFrame.Read(text == null ? told : text(told));
        return builds.Select(b => all[b]).ToList();
    }

    int Kept => Directory.GetFiles(folder).Length;

    [Test]
    public void TheSecondStartReadsTheSameMoves()
    {
        var made = CrowdBakesKept.Of(Bodies(), Moves(), null);
        Assert.AreEqual(builds.Length, Kept);
        var read = CrowdBakesKept.Of(Bodies(), Moves(), null);
        Assert.AreEqual(builds.Length, Kept);
        for (int k = 0; k < made.Length; k++)
        {
            var plain = new CrowdBake(Bodies()[k], new PersonActing(Moves()));
            CollectionAssert.AreEqual(plain.halves, made[k].halves);
            CollectionAssert.AreEqual(plain.halves, read[k].halves);
            Assert.AreEqual(plain.rows, read[k].rows);
            foreach (var act in PersonActs.All) Assert.AreEqual(plain.clips[act], read[k].clips[act]);
        }
    }

    [Test]
    public void AnotherMoveAnotherBodyOrOtherActsAreLaidAnew()
    {
        CrowdBakesKept.Of(Bodies(), Moves(), null);
        var some = PersonActs.All.Take(3).ToList();
        Assert.Less(CrowdBakesKept.Of(Bodies(), Moves(), some)[0].rows, 2000);
        Assert.AreEqual(2 * builds.Length, Kept, "other acts");
        CrowdBakesKept.Of(Bodies(), Moves("Hark"), some);
        Assert.AreEqual(3 * builds.Length, Kept, "a changed move");
        CrowdBakesKept.Of(Bodies(t => t.Replace("body man 1.76 ", "body man 1.66 ")), Moves(), some);
        Assert.AreEqual(3 * builds.Length + 1, Kept, "a changed body, and that one alone");
    }
}
