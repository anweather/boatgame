using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// What an ear hears of a place's living (-ears; LivingHeard, LivingDeeds, LivingClips): the same strokes on every machine however the seconds are cut, nothing far off, work by the hour, three sounds of its own for every town, the cock before the sun, the hush before rain, and every clip a rule asks for truly in the banks.
public class LivingHeardTests
{
    sealed class Yard : ILivingPlace
    {
        public string Town { get; set; } = "home";
        public int Seed { get; set; } = 7;
        public int People => souls.Count;
        public Vector3 Middle => Vector3.zero;
        public float Reach => 30f;
        public float Hour { get; set; } = 9f;
        public float RainWithin { get; set; } = float.PositiveInfinity;
        public bool OwnBeasts { get; set; }
        public readonly List<LivingThing> things = new();
        public readonly List<LivingSoul> souls = new();
        public IReadOnlyList<LivingThing> Things => things;
        public void Near(Vector3 ear, float metres, List<LivingSoul> into)
        {
            into.Clear();
            into.AddRange(souls.Where(s => (s.at - ear).magnitude <= metres));
        }
        public IReadOnlyList<HumLine> Murmurs(int count) => new HumLine[0];
        public void Speaks(Vector3 ear, double clock) { }
    }

    static readonly string[] Towns = { "bone", "cap", "chalk", "cone", "giant", "hulks", "rookery", "salt", "stilt" };

    static List<LivedStroke> Heard(ILivingPlace place, double from, double to, double step, Vector3 ear = default)
    {
        var heard = new LivingHeard();
        var all = new List<LivedStroke>();
        var some = new List<LivedStroke>();
        for (double t = from; t < to - 1e-6; t += step)
        {
            heard.Between(place, ear, t, System.Math.Min(to, t + step), some);
            all.AddRange(some);
        }
        return all;
    }

    static LivingSoul Soul(int id, string does, float metres, bool talks = false) => new() { id = id, does = does, at = new Vector3(metres, 0f, 0f), age = LivingAge.Grown, talks = talks, voice = talks ? 1f : 0f, crafts = !talks };

    static string Said(IEnumerable<LivedStroke> all) => string.Join(" ", all.Where(s => s.group != LivingHeard.BeastGroup).OrderBy(s => s.when).ThenBy(s => s.who).Select(s => $"{s.who}:{s.clip}:{s.take}:{s.when:0.000}"));

    [Test]
    public void TheSameStrokesHoweverTheSecondsAreCut()
    {
        var yard = new Yard();
        yard.souls.Add(Soul(1, "scraping a hull", 4f));
        yard.souls.Add(Soul(2, "weaving at the loom", 9f));
        yard.things.Add(new LivingThing("yard", new Vector3(0f, 0f, 12f)));
        var fine = Heard(yard, 1000.0, 1120.0, 0.1);
        Assert.Greater(fine.Count, 30);
        Assert.AreEqual(Said(fine), Said(Heard(yard, 1000.0, 1120.0, 1.7)));
    }

    [Test]
    public void WorkComesInBoutsWithRestsAndNoStrokeFallsLikeAMachine()
    {
        var yard = new Yard();
        yard.souls.Add(Soul(1, "hammering", 4f));
        var at = Heard(yard, 1000.0, 1300.0, 0.1).Where(s => s.clip == "mallet").Select(s => s.when).OrderBy(x => x).ToArray();
        var gaps = at.Skip(1).Zip(at, (b, a) => b - a).ToArray();
        Assert.Greater(gaps.Count(g => g > 5.0), 4, "rests");
        var quick = gaps.Where(g => g < 1.5).ToArray();
        Assert.Greater(quick.Max() - quick.Min(), 0.05, "no even beat");
    }

    [Test]
    public void WhatIsFarOffIsNotHeardAndANightIsNearlyStill()
    {
        var yard = new Yard();
        yard.souls.Add(Soul(1, "weaving at the loom", 60f));
        Assert.IsEmpty(Heard(yard, 1000.0, 1060.0, 0.1).Where(s => s.clip == "loom"));
        yard.things.Add(new LivingThing("yard", new Vector3(0f, 0f, 12f)));
        yard.Hour = 1.5f;
        Assert.IsEmpty(Heard(yard, 1000.0, 1200.0, 0.1).Where(s => s.clip is "mallet" or "saw"), "nobody works the yard at night");
    }

    [Test]
    public void EveryTownHasThreeSoundsNobodyElseHas()
    {
        foreach (var town in Towns)
        {
            var own = LivingDeeds.OwnOf(town).ToArray();
            Assert.GreaterOrEqual(own.Length, 3, town);
            foreach (var other in Towns.Where(t => t != town)) CollectionAssert.IsEmpty(own.Intersect(LivingDeeds.OwnOf(other)), town + " and " + other);
            Assert.IsNotNull(CityVoiceless(town), town);
        }
    }

    static string CityVoiceless(string town) => LivingDeeds.Things.Any(r => r.town == town) ? town : null;

    [Test]
    public void TheCockCrowsBeforeTheSunAndAnotherAnswersFartherOff()
    {
        var yard = new Yard { Hour = 4.6f };
        var crows = Heard(yard, 1000.0, 1200.0, 0.1).Where(s => s.clip == "cock").OrderBy(s => s.when).ToArray();
        Assert.Greater(crows.Length, 6);
        var far = crows.Where(s => s.who == LivingHeard.FirstBeast + 6).ToArray();
        Assert.Greater(far.Length, 2);
        foreach (var answer in far) Assert.IsTrue(crows.Any(c => c.who == LivingHeard.FirstBeast && answer.when - c.when is > 2.0 and < 4.0), "an answer comes after a call");
        yard.OwnBeasts = true;
        CollectionAssert.IsEmpty(Heard(yard, 1000.0, 1200.0, 0.1).Where(s => s.clip is "cock" or "hens" or "dog"), "where the animals themselves are heard, no other cock");
        yard.OwnBeasts = false;
        yard.Hour = 13f;
        Assert.IsEmpty(Heard(yard, 1000.0, 1200.0, 0.1).Where(s => s.clip == "cock"));
    }

    [Test]
    public void InsectsRiseInTheEveningAndHushBeforeRain()
    {
        Assert.AreEqual(0f, LivingHeard.CricketsAt(14f));
        Assert.Greater(LivingHeard.CricketsAt(21f), LivingHeard.CricketsAt(19f));
        Assert.AreEqual(1f, LivingHeard.CricketsAt(1f), 1e-4f);
        Assert.Greater(LivingHeard.BirdsAt(6f), LivingHeard.BirdsAt(13f));
        Assert.AreEqual(1f, LivingHeard.Hush(float.PositiveInfinity));
        Assert.Less(LivingHeard.Hush(0.05f), 0.3f);
    }

    [Test]
    public void TwiceThePeopleAreALittleLouderAndTheTalkComesFromWhereTheyAre()
    {
        var heard = new LivingHeard();
        var yard = new Yard();
        var beds = new List<LivedBed>();
        var some = new List<LivedStroke>();
        LivedBed Talk(int people)
        {
            yard.souls.Clear();
            for (int i = 0; i < people; i++) yard.souls.Add(Soul(i, "talking", 12f, true));
            heard.Between(yard, Vector3.zero, 1000.0, 1000.1, some);
            heard.Beds(yard, Vector3.zero, 1000.0, beds);
            return beds.First(b => b.clip == LivingHeard.TalkBed);
        }
        float four = Talk(4).loud, eight = Talk(8).loud;
        Assert.AreEqual(3f, Noise.Db(eight / four), 0.1f);
        Assert.AreEqual(12f, Talk(4).at.x, 0.01f);
        Assert.AreEqual(0f, Talk(0).loud);
    }

    static string Root()
    {
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (!Directory.Exists(Path.Combine(d.FullName, "unity", "Assets"))) d = d.Parent;
        return d.FullName;
    }

    static string Kept(string file) => Path.Combine(Root(), "unity", "Assets", "Resources", "LivingSound", file);

    [Test]
    public void EveryClipARuleAsksForIsInTheBanks()
    {
        var clips = new LivingClips(File.ReadAllText(Kept("clips.txt")));
        foreach (var r in LivingDeeds.Things.Concat(LivingDeeds.Hands))
        {
            Assert.IsTrue(clips.all.TryGetValue(r.clip, out var c), r.clip);
            Assert.GreaterOrEqual(c.takes.Length, 2, r.clip + " is one take, a machine gun");
            Assert.IsTrue(c.bank == LivingClips.Common || c.bank == r.town, r.clip + " lies in another town's bank");
        }
        foreach (var name in new[] { "laughw", "laughm", "laughc", "whisper", "yawn", "cough", "throat", "humw", "humm", "cock", "dog", "hens", LivingHeard.Crickets, LivingHeard.DawnBirds, "floor-talk" }) Assert.IsTrue(clips.all.ContainsKey(name), name);
        foreach (var bank in clips.Banks) Assert.IsTrue(File.Exists(Kept(bank + ".ogg")), bank);
        long bytes = Directory.GetFiles(Kept("")).Sum(f => new FileInfo(f).Length);
        Assert.Less(bytes, 5_000_000);
    }

    [Test]
    public void EveryRecordingIsNamedWithItsPage()
    {
        string credits = File.ReadAllText(Kept("CREDITS.md"));
        foreach (System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(File.ReadAllText(Path.Combine(Root(), "docs", "research", "sound", "living", "living.json")), @"-(\d+)\.mp3")) StringAssert.Contains($"https://freesound.org/s/{m.Groups[1].Value}/", credits);
    }
}
