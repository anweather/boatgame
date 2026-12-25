// A far city is made when somebody comes near it and given back once everybody has been far off for a while (ComesAndGoes); and no two parts of the game write their rows of the menu's Debug page over each other's.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

public class ComesAndGoesTests
{
    const float Frame = 1f / 60f;

    [Test]
    public void AtHomeNothingOfItIsThere()
    {
        var city = new ComesAndGoes();
        for (int i = 0; i < 6000; i++) Assert.IsFalse(city.Step(84000f, Frame));
        Assert.IsFalse(city.Step(6700f, Frame));
    }

    [Test]
    public void ItComesOnceSomebodyIsNearAndStaysWhileTheyTurnAboutAtItsEdge()
    {
        var city = new ComesAndGoes();
        Assert.IsTrue(city.Step(ComesAndGoes.Comes - 1f, Frame));
        for (int i = 0; i < 6000; i++) Assert.IsTrue(city.Step(ComesAndGoes.Goes - 1f, Frame));
        for (int k = 0; k < 10; k++)
        {
            for (float t = 0f; t < ComesAndGoes.Lingers - 1f; t += 1f) Assert.IsTrue(city.Step(ComesAndGoes.Goes + 500f, 1f));
            Assert.IsTrue(city.Step(ComesAndGoes.Goes - 1f, 1f));
        }
    }

    [Test]
    public void ItGoesOnceEverybodyHasBeenFarForAWhileAndComesAgain()
    {
        var city = new ComesAndGoes();
        city.Step(100f, Frame);
        for (float t = 0f; t <= ComesAndGoes.Lingers + 1f; t += 1f) city.Step(20000f, 1f);
        Assert.IsFalse(city.Here);
        Assert.IsFalse(city.Step(ComesAndGoes.Comes + 100f, Frame));
        Assert.IsTrue(city.Step(ComesAndGoes.Comes - 100f, Frame));
    }

    sealed class Read
    {
        public bool whole = true;
    }

    static void Until(System.Func<bool> so, System.Action step)
    {
        for (int i = 0; i < 2000 && !so(); i++)
        {
            step();
            System.Threading.Thread.Sleep(1);
        }
        Assert.IsTrue(so());
    }

    [Test]
    public void ATownIsWholeWhileSomebodyIsNearAndLightOnceEverybodyHasGone([Values(true, false)] bool beginsThere)
    {
        int opened = 0;
        var town = new ReadWhileNear<Read>(() => { System.Threading.Interlocked.Increment(ref opened); return new Read(); }, r => { r.whole = false; return r; }, beginsThere);
        Assert.AreEqual(beginsThere, town.First.whole);
        Until(() => town.Now != null, () => town.Step(false));
        for (int i = 0; i < 20; i++) town.Step(false);
        Assert.AreEqual((1, beginsThere), (opened, town.Whole));
        for (int times = 0; times < 3; times++)
        {
            Until(() => town.Whole, () => town.Step(true));
            Assert.IsTrue(town.Now.whole);
            for (int i = 0; i < 20; i++) town.Step(true);
            Assert.AreEqual(times + (beginsThere ? 1 : 2), opened, "read once a coming");
            var was = town.Now;
            town.LetGo();
            town.LetGo();
            Assert.IsFalse(was.whole || town.Whole);
            Assert.AreSame(was, town.Now, "what one asks of it from afar is still there");
        }
    }

    [Test]
    public void ATownLetGoWhileItIsReadIsLightWhenItComes()
    {
        var gate = new System.Threading.ManualResetEventSlim();
        var town = new ReadWhileNear<Read>(() => { gate.Wait(); return new Read(); }, r => { r.whole = false; return r; }, true);
        town.LetGo();
        gate.Set();
        Until(() => town.Now != null, () => town.Step(false));
        Assert.IsFalse(town.Now.whole || town.Whole);
        Until(() => town.Whole, () => town.Step(true));
        Assert.IsTrue(town.Now.whole);
    }

    [Test]
    public void ItIsMeasuredRoundTheWorld() => Assert.Less(ComesAndGoes.Off(new Vector3(World.West + 200f, 0f, 0f), new Vector3(World.East - 200f, 50f, 0f)), 401f);

    static string Scripts([System.Runtime.CompilerServices.CallerFilePath] string here = "") => Path.GetFullPath(Path.Combine(Path.GetDirectoryName(here), "..", "..", "unity", "Assets", "Boat", "Scripts"));

    [Test]
    public void NoTwoPartsWriteTheirDebugRowsOverEachOthers()
    {
        var placed = new Dictionary<int, List<string>>();
        foreach (string file in Directory.GetFiles(Scripts(), "*.cs", SearchOption.AllDirectories))
        {
            string text = File.ReadAllText(file);
            foreach (Match use in Regex.Matches(text, @"MenuRows\.Place\(([\w.]+),"))
            {
                string name = use.Groups[1].Value.Split('.').Last();
                var said = Regex.Match(text, @"const int [^;]*?\b" + name + @" = (\d+)");
                if (!said.Success) continue;
                int row = int.Parse(said.Groups[1].Value);
                if (!placed.TryGetValue(row, out var by)) placed[row] = by = new List<string>();
                by.Add(Path.GetFileNameWithoutExtension(file));
            }
        }
        Assert.Greater(placed.Count, 10);
        Assert.IsEmpty(placed.Where(p => p.Value.Count > 1).Select(p => $"{p.Key}: {string.Join(", ", p.Value)}"));
    }
}
