using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;

// The new cities' sounds as the game holds and asks for them (Resources/TownSound, TownBank, TownHearing): every list reads, its clips are there; a clip is asked for once, cut as its list says, given back a block at a time and let go when nobody has heard it for a while; the basket's drum is heard only while it rides and its brake as it stands; in a cloud what is far falls silent and what is near does not; a sound of the light goes where the light lies.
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

    static readonly TownSounds Peak = Of("peak-hanging");

    static double Loud(TownSounds town, string name, double[] ear, TownNow now) => TownHearing.Heard(town, new TownShape(), ear, now).Where(v => town.sounds[v.sound].name == name).Select(v => v.loud).DefaultIfEmpty(0.0).Max();

    [Test]
    public void TheListReadsWithItsWindAndEveryClipIsThere()
    {
        Assert.IsNotNull(Peak.windByDay);
        Assert.IsNotNull(Peak.windFrom);
        foreach (var s in Peak.sounds) Assert.IsTrue(Peak.clips.ContainsKey(s.clip), s.name);
        foreach (var c in Peak.clips.Values) FileAssert.Exists(Path.Combine(Kept, c.file));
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
