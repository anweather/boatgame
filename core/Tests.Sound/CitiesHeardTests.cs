using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;

// The new cities' sounds as the game holds and asks for them (Resources/TownSound, TownBank, TownHearing): every list reads, its clips are there; a clip is asked for once, cut as its list says, given back a block at a time and let go when nobody has heard it for a while; the basket's drum is heard only while it rides and its brake as it stands; in a cloud what is far falls silent and what is near does not; a sound of the light goes where the light lies; and under the great roof of the city in the cave a blow comes back late from the far walls.
public class CitiesHeardTests
{
    static readonly string Kept = Path.Combine(Root(), "unity", "Assets", "Resources", "TownSound");

    static string Root()
    {
        var d = new DirectoryInfo(AppContext.BaseDirectory);
        while (d != null && !Directory.Exists(Path.Combine(d.FullName, "core", "Tests.Sound"))) d = d.Parent;
        return d.FullName;
    }

    static TownSounds Of(string place) => TownSounds.Read(File.ReadAllText(Path.Combine(Kept, place + ".json")));

    static readonly TownSounds Peak = Of("peak-hanging"), Hollow = Of("hollow"), Deep = Of("the-deep");

    static double Loud(TownSounds town, string name, double[] ear, TownNow now) => TownHearing.Heard(town, new TownShape(), ear, now).Where(v => town.sounds[v.sound].name == name).Select(v => v.loud).DefaultIfEmpty(0.0).Max();

    [Test]
    public void TheListReadsWithItsWindAndEveryClipIsThere()
    {
        Assert.IsNotNull(Peak.windByDay);
        Assert.IsNotNull(Peak.windFrom);
        foreach (var town in new[] { Peak, Hollow, Deep })
        {
            foreach (var s in town.sounds) Assert.IsTrue(town.clips.ContainsKey(s.clip), s.name);
            foreach (var c in town.clips.Values) FileAssert.Exists(Path.Combine(Kept, c.file));
        }
    }

    [Test]
    public void AClipIsAskedForOnceCutAsItsListSaysAndLetGoWhenUnheard()
    {
        var bank = new TownBank();
        var asked = new List<string>();
        Assert.IsNull(bank.Of("a", 0.0, asked.Add));
        Assert.IsNull(bank.Of("a", 1.0, asked.Add));
        Assert.AreEqual(1, asked.Count);
        var whole = new HeldSamples(Enumerable.Range(0, 1000).Select(i => (short)i).ToArray(), 100);
        var parts = TownBank.Cut(new TownSounds.Clip { takes = new[] { new[] { 0.0, 1.0 }, new[] { 2.0, 3.0 } } }, whole);
        Assert.AreEqual(2, parts.Length);
        Assert.AreEqual(200, parts[1].all[0]);
        Assert.AreEqual(300, parts[1].Length);
        Assert.AreEqual(100, parts[1].rate);
        Assert.AreEqual(15, TownBank.Cut(new TownSounds.Clip { loopFrom = 0.15, loopLong = 4.0 }, whole)[0].all[0]);
        bank.Came("a", parts);
        Assert.AreSame(parts, bank.Of("a", 2.0, asked.Add));
        bank.LetGo(40.0);
        Assert.AreEqual(1, bank.Asked);
        var gone = new List<HeldSamples>();
        bank.LetGo(2.0 + TownBank.LetsGoAfter + 1.0, gone.Add);
        Assert.AreEqual(0, bank.Asked);
        CollectionAssert.AreEqual(parts, gone);
        bank.Came("a", parts);
        Assert.AreEqual(0.0, bank.Megabytes);
    }

    [Test]
    public void ATakeIsReadABlockAtATimeAndIsStillPastItsEnd()
    {
        var read = new TakeRead(new HeldSamples(new short[] { 32767, 32767, 32767 }));
        var block = new float[2];
        read.Read(block);
        CollectionAssert.AreEqual(new[] { 1f, 1f }, block);
        read.Read(block);
        CollectionAssert.AreEqual(new[] { 1f, 0f }, block);
        read.From(2);
        read.Read(block);
        CollectionAssert.AreEqual(new[] { 1f, 0f }, block);
    }

    [Test]
    public void TheBasketsDrumIsHeardWhileItRidesAndItsBrakeAsItStands()
    {
        const string Drum = "the drum that draws one up, and its brake";
        double[] below = { 154, -50, 82 }, head = { 154, 5.6, 82 };
        double At(double[] ear, double? gone) => Loud(Peak, Drum, ear, new TownNow { clock = 500.0 + (gone ?? 0.0), hour = 9.0, evening = gone });
        Assert.AreEqual(0.0, At(head, null), "nobody rides");
        Assert.AreEqual(0.0, At(head, 30.0), "far below still");
        Assert.Greater(At(below, 65.0), 0.05);
        Assert.Greater(At(head, 74.2), 0.4, "the brake");
        Assert.AreEqual(0.0, At(head, 90.0), "long since up");
    }

    [Test]
    public void InTheCloudWhatIsNearIsHeardAndNothingFar()
    {
        foreach (double off in new[] { 0.0, 5.0, TownHearing.GreyFrom }) Assert.AreEqual(1.0, TownHearing.InTheGrey(1.0, off), 1e-9);
        foreach (double off in new[] { TownHearing.GreyTo, 100.0, 5000.0 }) Assert.AreEqual(0.0, TownHearing.InTheGrey(1.0, off), 1e-9);
        Assert.AreEqual(1.0, TownHearing.InTheGrey(0.0, 5000.0));
        double[] far = { 95, 13.6, 25 }, near = { 95, 13.6, 86 };
        TownNow Now(double grey) => new() { clock = 900.0, hour = 11.0, grey = grey };
        Assert.Greater(Loud(Peak, "the market's murmur", far, Now(0.0)), 0.004);
        Assert.AreEqual(0.0, Loud(Peak, "the market's murmur", far, Now(1.0)));
        Assert.AreEqual(Loud(Peak, "the market's murmur", near, Now(0.0)), Loud(Peak, "the market's murmur", near, Now(1.0)), 1e-9);
        Assert.AreEqual(0.0, Loud(Peak, "the grey", near, Now(0.0)));
        Assert.Greater(Loud(Peak, "the grey", near, Now(1.0)), 0.05);
    }

    [Test]
    public void InTheCaveASoundComesByItsWaysAndNotStraight()
    {
        double[] ear = { 0, 0, 0 };
        const string Smith = "the smith";
        TownNow Now(Func<double[], double[]> comes) => new() { clock = 700.0, hour = 11.0, comes = comes };
        double Most(Func<double[], double[]> comes) => Enumerable.Range(0, 60).Max(i => TownHearing.Heard(Hollow, new TownShape(), ear, new TownNow { clock = 700.0 + i * 0.5, hour = 11.0, comes = comes }).Where(v => Hollow.sounds[v.sound].name == Smith).Select(v => v.loud).DefaultIfEmpty(0.0).Max());
        Assert.IsEmpty(TownHearing.Heard(Hollow, new TownShape(), ear, Now(_ => null)).Where(v => Hollow.sounds[v.sound].place != "round"), "nothing is heard through the rock");
        double near = Most(_ => new[] { 16.0, 0.0, 1.0, 5.0, 0.0, 0.0 }), far = Most(_ => new[] { 120.0, 0.3, 0.6, 5.0, 0.0, 0.0 });
        Assert.Greater(near, 0.4);
        Assert.That(far, Is.InRange(0.004, near * 0.2));
        foreach (var v in TownHearing.Heard(Hollow, new TownShape(), ear, Now(_ => new[] { 16.0, 0.3, 1.0, 5.0, 0.0, 0.0 })).Where(v => Hollow.sounds[v.sound].place != "round"))
        {
            CollectionAssert.AreEqual(new[] { 5.0, 0.0, 0.0 }, v.at);
            Assert.AreEqual(0.3, v.dull);
        }
    }

    [Test]
    public void OnesBreathGoesInAndThenOutAndOnlyWhereTheRockIsClose()
    {
        int Of(string name) => Hollow.sounds.FindIndex(s => s.name == name);
        var now = new TownNow { hour = 11.0, close = 1.0 };
        var into = TownHearing.Strokes(Hollow, Of("one's own breath, in"), 0, 1000.0, 1100.0, now);
        var gone = TownHearing.Strokes(Hollow, Of("one's own breath, out"), 0, 1000.0, 1106.0, now);
        Assert.Greater(into.Count, 20);
        foreach (var i in into) Assert.That(gone.Where(g => g.start > i.start).Min(g => g.start) - i.start, Is.InRange(1.2, 2.2));
        now.close = 0.0;
        Assert.IsEmpty(TownHearing.Strokes(Hollow, Of("one's own breath, in"), 0, 1000.0, 1100.0, now));
    }

    [Test]
    public void GoingIntoABellAndOutOfItIsHeard()
    {
        List<string> At(double close, double? since) => TownHearing.Heard(Deep, new TownShape(), new double[] { 0, -20, 0 }, new TownNow { clock = 300.0 + (since ?? 0.0), hour = 11.0, close = close, evening = since }).Select(v => Deep.sounds[v.sound].name).ToList();
        CollectionAssert.Contains(At(1.0, 0.1), "the water runs off one's head");
        CollectionAssert.Contains(At(1.0, 1.2), "and in");
        CollectionAssert.DoesNotContain(At(1.0, 0.1), "the water shuts over one");
        CollectionAssert.Contains(At(0.0, 0.1), "the water shuts over one");
        CollectionAssert.DoesNotContain(At(0.0, 0.1), "the water runs off one's head");
        CollectionAssert.DoesNotContain(At(1.0, null), "the water runs off one's head");
        CollectionAssert.Contains(At(1.0, null), "the air in a bell");
        CollectionAssert.DoesNotContain(At(0.0, null), "the air in a bell");
    }

    [Test]
    public void OnesHeartHurriesOnlyAsTheBreathEnds()
    {
        int hurried = Deep.sounds.FindIndex(s => s.name == "one's heart, when the breath ends");
        Assert.IsEmpty(TownHearing.Strokes(Deep, hurried, 0, 100.0, 130.0, new TownNow { hour = 11.0 }));
        Assert.Greater(TownHearing.Strokes(Deep, hurried, 0, 100.0, 130.0, new TownNow { hour = 11.0, stirred = 1.0 }).Count, 40);
    }

    [Test]
    public void ASoundOfTheLightGoesWhereItLies()
    {
        var town = new TownSounds { town = "a", seed = 1 };
        town.clips["loop"] = new TownSounds.Clip { file = "a.ogg", loopLong = 10.0 };
        town.sounds.Add(new TownSounds.Sound { name = "a", clip = "loop", place = "light", near = 5.0, far = 60.0, level = 1.0, lit = new[] { 0.0, 1.0 } });
        double[] ear = { 0, 0, 0 };
        Assert.IsEmpty(TownHearing.Heard(town, new TownShape(), ear, new TownNow { clock = 1.0, hour = 12.0, lit = 1.0 }));
        Assert.IsEmpty(TownHearing.Heard(town, new TownShape(), ear, new TownNow { clock = 1.0, hour = 12.0, light = new double[] { 3, 0, 0 } }));
        var heard = TownHearing.Heard(town, new TownShape(), ear, new TownNow { clock = 1.0, hour = 12.0, lit = 1.0, light = new double[] { 3, 0, 4 } });
        Assert.AreEqual(1.0, heard.Single().loud, 1e-9);
        CollectionAssert.AreEqual(new double[] { 3, 0, 4 }, heard.Single().at);
    }
}

public class UnderTheGreatRoofTests
{
    static readonly HollowSolid hall = new();

    static EchoBack.Face Look(UnityEngine.Vector3 from, UnityEngine.Vector2 way)
    {
        for (float gone = 1.5f; gone < 330f; gone += 1.5f)
        {
            var p = from + new UnityEngine.Vector3(way.x, 0f, way.y) * gone;
            if (hall.Rock(p) <= 0f) continue;
            float high = 0f;
            while (high < 40f && hall.Rock(p + UnityEngine.Vector3.up * high + new UnityEngine.Vector3(way.x, 0f, way.y) * 2f) > 0f) high += 4f;
            return EchoBack.Wall(Stuff.Stone, gone, high, p);
        }
        return default;
    }

    [Test]
    public void EachBlowComesBackLate()
    {
        foreach (var (what, from) in new[] { ("the smith", new UnityEngine.Vector3(30f, 11f, -46f)), ("the quay", new UnityEngine.Vector3(-66f, 3f, 33f)) })
        {
            var back = EchoBack.Of(from, new UnityEngine.Vector3(8f, 4.6f, 24f), Look);
            TestContext.Out.WriteLine($"{what}: {string.Join(", ", back.Select(b => $"{b.late:0.00} s at {EchoBack.Loud(b, 1f):0.000}"))}");
            Assert.IsNotEmpty(back, what);
            Assert.Greater(back[^1].late, 0.4f, what);
            Assert.Greater(back.Max(b => EchoBack.Loud(b, 1f)), 0.1f, what);
        }
    }
}
