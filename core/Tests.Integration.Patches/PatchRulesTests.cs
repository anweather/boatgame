using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// Every number of the patches is data (X19): the shipped file is the built-in numbers; X11's 3 m deck at the file's numbers, at half and at double pace, the file changed while it burns; a ship twice as flammable beside one that is not; a changed file changes the next step and not the past; the dials go into a record and back; a file that will not read keeps the last rules.
public class PatchRulesTests
{
    const float Side = 3f, Size = 0.25f;
    static readonly System.DateTime Written = new(2030, 1, 1, 0, 0, 0, System.DateTimeKind.Utc);

    static string Shipped()
    {
        var dir = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        string rel = Path.Combine("unity", "Assets", "StreamingAssets", PatchRulesFile.Name);
        while (dir != null && !File.Exists(Path.Combine(dir.FullName, rel))) dir = dir.Parent;
        Assert.IsNotNull(dir, "the shipped file is found");
        return Path.Combine(dir.FullName, rel);
    }

    sealed class Scratch : System.IDisposable
    {
        public readonly string dir = Path.Combine(Path.GetTempPath(), "patch-rules-" + System.Guid.NewGuid().ToString("N"));
        public Scratch() => Directory.CreateDirectory(dir);
        public string File(string name) => Path.Combine(dir, name);
        public void Dispose() => Directory.Delete(dir, true);
    }

    static (Patches set, Patches.Skin deck) Deck()
    {
        var set = new Patches();
        int n = Mathf.RoundToInt(Side / Size);
        var deck = set.AddGrid("deck", PatchMaterial.Plank, Vector3.zero, Vector3.right * Size, Vector3.forward * Size, n, n);
        set.Finish();
        return (set, deck);
    }

    static string S(float t) => float.IsPositiveInfinity(t) ? "never" : $"{t:0} s";

    [Test]
    public void TheShippedFileIsTheBuiltInNumbers()
    {
        string path = Shipped();
        var read = PatchRules.FromJson(File.ReadAllText(path));
        Assert.AreEqual(PatchRules.Default, read, "the file's numbers are the code's first numbers: change both, or the kept hash moves");
        Assert.AreEqual(PatchRules.Default, PatchRules.FromJson(PatchRules.Default.ToJson()), "written and read again, the same");
        Assert.AreEqual(File.ReadAllText(path).Replace("\r\n", "\n"), PatchRules.Default.ToJson(), "the file is the built-in numbers as ToJson writes them");
        TestContext.Out?.WriteLine($"{path}: {PatchRule.All.Count} rules, {read.Materials.Count} materials");
        foreach (var r in PatchRule.All) TestContext.Out?.WriteLine($"| {r.name} | {read[r]} | {r.what} |");
    }

    static float DeckBurns(PatchRulesFile file, string scratch, float paceAfter, float changeAt)
    {
        var (set, deck) = Deck();
        set.Rules = file.Rules;
        int corner = deck.At(0, 0);
        Assert.IsTrue(set.Light(corner));
        bool changed = false;
        for (int s = 0; s < 4 * 1800; s++)
        {
            if (!changed && set.Seconds >= changeAt)
            {
                changed = true;
                if (paceAfter != 1f)
                {
                    File.WriteAllText(scratch, file.Rules.With(PatchRule.FirePace, paceAfter).ToJson());
                    File.SetLastWriteTimeUtc(scratch, Written.AddSeconds(1));
                }
            }
            if (s % 4 == 0 && file.Poll()) set.Rules = file.Rules;
            set.Step(0f);
            if (set.CountOf(set.Caught) == set.Count) return (float)set.Seconds;
            if (set.BurningCount == 0) break;
        }
        return float.PositiveInfinity;
    }

    [Test]
    public void TheDeckAtTheFilesNumbersAtHalfPaceAndAtDoubleChangedWhileItBurns()
    {
        const float changeAt = 10f;
        TestContext.Out?.WriteLine($"X11's {Side:0} m deck of dry plank lit at a corner, no sun or wind; the file's fire pace changed {changeAt:0} s in, read again while it burns:");
        TestContext.Out?.WriteLine("| the file's fire pace | all of it burnt by | the file read |");
        TestContext.Out?.WriteLine("|---|---|---|");
        var all = new Dictionary<float, float>();
        foreach (float pace in new[] { 1f, 0.5f, 2f })
        {
            using var scratch = new Scratch();
            string path = scratch.File(PatchRulesFile.Name);
            File.Copy(Shipped(), path);
            var file = new PatchRulesFile(path);
            all[pace] = DeckBurns(file, path, pace, changeAt);
            TestContext.Out?.WriteLine($"| {(pace == 1f ? "1 (the file's own)" : pace.ToString("0.#"))} | {S(all[pace])} | {file.Reads} times |");
            Assert.AreEqual(pace, file.Rules[PatchRule.FirePace], "the run took the changed file");
        }
        Assert.AreEqual(294.5f, all[1f], 1f, "X11's deck at the file's numbers since #1411");
        Assert.Greater(all[0.5f], all[1f] * 1.5f, "half pace: much slower");
        Assert.Less(all[2f], all[1f] * 0.75f, "double pace: much faster");
    }

    [Test]
    public void AChangedFileChangesTheNextStepAndNotThePast()
    {
        using var scratch = new Scratch();
        string path = scratch.File(PatchRulesFile.Name);
        File.Copy(Shipped(), path);
        var file = new PatchRulesFile(path);
        var (a, deckA) = Deck();
        var (b, deckB) = Deck();
        a.Rules = file.Rules;
        b.Rules = file.Rules;
        a.Light(deckA.At(0, 0));
        b.Light(deckB.At(0, 0));
        for (int s = 0; s < 40; s++)
        {
            a.Step(0f);
            b.Step(0f);
        }
        ulong past = b.Hash();
        Assert.AreEqual(a.Hash(), past);
        File.WriteAllText(path, File.ReadAllText(path).Replace("\"heatOut\": 3.6,", "\"heatOut\": 7.2,"));
        File.SetLastWriteTimeUtc(path, Written.AddSeconds(1));
        Assert.IsTrue(file.Poll(), "the change is seen");
        Assert.AreEqual(7.2f, file.Rules.Of(PatchMaterial.Plank).heatOut);
        b.Rules = file.Rules;
        Assert.AreEqual(past, b.Hash(), "the past stays as it was");
        a.Step(0f);
        b.Step(0f);
        TestContext.Out?.WriteLine($"after 40 steps both {past:x16}; plank's heat out 3.6 to 7.2 in the file; the next step: {a.Hash():x16} at the old numbers, {b.Hash():x16} at the new");
        Assert.AreNotEqual(a.Hash(), b.Hash(), "the next step is the file's new numbers");
        Assert.IsFalse(file.Poll(), "unchanged, not read again");
    }

    [Test]
    public void AFileThatWillNotReadKeepsTheLastRulesAndSaysWhy()
    {
        using var scratch = new Scratch();
        string path = scratch.File(PatchRulesFile.Name);
        File.WriteAllText(path, PatchRules.Default.With(PatchRule.FirePace, 3f).ToJson());
        var file = new PatchRulesFile(path);
        Assert.AreEqual(3f, file.Rules[PatchRule.FirePace]);
        File.WriteAllText(path, "{ \"rules\": { \"firePace\": ");
        File.SetLastWriteTimeUtc(path, Written.AddSeconds(1));
        Assert.IsFalse(file.Poll());
        Assert.AreEqual(3f, file.Rules[PatchRule.FirePace], "the last good rules");
        Assert.IsNotNull(file.Fault);
        TestContext.Out?.WriteLine($"half a file: kept the last rules, fault \"{file.Fault}\"");
        File.WriteAllText(path, "{ \"rules\": { \"firePace\": 0.5 } }");
        File.SetLastWriteTimeUtc(path, Written.AddSeconds(2));
        Assert.IsTrue(file.Poll());
        Assert.AreEqual(0.5f, file.Rules[PatchRule.FirePace]);
        Assert.AreEqual(PatchRules.Default.Of(PatchMaterial.Plank), file.Rules.Of(PatchMaterial.Plank), "a number the file leaves out is the built-in one");
        Assert.IsNull(file.Fault);
        Assert.Throws<System.FormatException>(() => PatchRules.FromJson("{ \"rules\": { \"noSuchRule\": 1 } }"));
    }

    static Patches.Skin Named(Patches set, string name) => set.Skins.First(s => s.name == name);

    static int Nearest(Patches set, Patches.Skin skin, Vector3 to)
    {
        int best = -1;
        float most = float.MaxValue;
        for (int i = skin.first; i < skin.End; i++)
        {
            float d = (set.PlaceOf(i) - to).sqrMagnitude;
            if (d < most)
            {
                most = d;
                best = i;
            }
        }
        return best;
    }

    static (float sail, float below) MainMastFire(Patches set)
    {
        var m = ShipPlan.MainMast;
        var main = Named(set, "main deck");
        var lower = Named(set, "lower deck");
        var course = Named(set, $"{m.name}, the course");
        Assert.IsTrue(set.Light(Nearest(set, main, new Vector3(0f, ShipPlan.MainDeck, m.z - m.diameter * 0.5f - 0.15f))));
        float sail = float.PositiveInfinity, below = float.PositiveInfinity;
        for (int s = 0; s < 4 * 600 && float.IsPositiveInfinity(sail + below); s++)
        {
            set.Step(0f);
            if (float.IsPositiveInfinity(sail) && set.CountOf(set.Caught, course) > 0) sail = (float)set.Seconds;
            if (float.IsPositiveInfinity(below) && set.CountOf(set.Caught, lower) > 0) below = (float)set.Seconds;
        }
        return (sail, below);
    }

    [Test]
    public void AShipTwiceAsFlammableBesideOneThatIsNot()
    {
        var plain = MainMastFire(BoatPatches.Ship());
        var cursed = BoatPatches.Ship();
        cursed.Dials = PatchDials.Flammable(2f);
        var twice = MainMastFire(cursed);
        TestContext.Out?.WriteLine("a fire lit on the main deck at the foot of the main mast, dry, no wind, nobody at it:");
        TestContext.Out?.WriteLine("| the ship | to the course (the lower sail) | to the lower deck |");
        TestContext.Out?.WriteLine("|---|---|---|");
        TestContext.Out?.WriteLine($"| as built | {S(plain.sail)} | {S(plain.below)} |");
        TestContext.Out?.WriteLine($"| twice as flammable ({PatchDials.Flammable(2f)}) | {S(twice.sail)} | {S(twice.below)} |");
        foreach (var (name, d) in new[] { ("catching twice as readily only", new PatchDials(2f, 1f, 1f)), ("spreading twice as fast only", new PatchDials(1f, 2f, 1f)) })
        {
            var one = BoatPatches.Ship();
            one.Dials = d;
            var t = MainMastFire(one);
            TestContext.Out?.WriteLine($"| {name} | {S(t.sail)} | {S(t.below)} |");
        }
        Assert.AreEqual(123.25f, plain.sail, 1f, "X12's ship at the numbers since #1411");
        Assert.AreEqual(288f, plain.below, 1f);
        Assert.Less(twice.sail, plain.sail * 0.75f);
        Assert.Less(twice.below, plain.below * 0.75f);
    }

    [Test]
    public void TheDialsGoIntoARecordAndBackAndGiveTheSameFire()
    {
        var a = BoatPatches.Dugout();
        a.Dials = new PatchDials(1.5f, 1.25f, 0.5f);
        a.SetDials(a.Skins[0], PatchDials.Flammable(2f));
        var record = a.DialsRecord();
        var b = BoatPatches.Dugout();
        b.UseDials(record);
        Assert.AreEqual(a.Dials, b.Dials);
        Assert.AreEqual(a.DialsOf(a.Skins[0]), b.DialsOf(b.Skins[0]));
        Assert.AreEqual(PatchDials.One, b.DialsOf(b.Skins[1]));
        a.Light(3);
        b.Light(3);
        for (int s = 0; s < 4 * 60; s++)
        {
            a.Step(0f);
            b.Step(0f);
        }
        TestContext.Out?.WriteLine($"the dugout's dials as a record: {string.Join(", ", record.Select(n => $"{n.name} {n.value}"))}; a minute after lighting, both {a.Hash():x16}");
        Assert.AreEqual(a.Hash(), b.Hash());
        var c = BoatPatches.Dugout();
        c.Light(3);
        for (int s = 0; s < 4 * 60; s++) c.Step(0f);
        Assert.AreNotEqual(a.Hash(), c.Hash(), "the dials change the fire");
    }
}
