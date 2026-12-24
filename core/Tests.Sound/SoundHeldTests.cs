using System;
using System.IO;
using System.Linq;
using NUnit.Framework;

// How much sound is held at once with -ears, added up from the plans, the banks' own lists and the clips that go round: the most any one place can ask for stays under eighty megabytes, and the banks under twenty-five in the build.
public class SoundHeldTests
{
    const double Mb = 1024.0 * 1024.0;

    static double Kept(double seconds) => seconds * Noise.Rate * 2.0 / Mb;

    static double Loops(params PartsPlan[] plans) => plans.GroupBy(p => p.name).Sum(g => Kept(g.First().seconds));

    static string Root([System.Runtime.CompilerServices.CallerFilePath] string here = "") => Path.GetFullPath(Path.Combine(Path.GetDirectoryName(here), "../../unity/Assets/Resources"));

    static double Living(string bank)
    {
        var clips = new LivingClips(File.ReadAllText(Path.Combine(Root(), "LivingSound/clips.txt")));
        return Kept(clips.all.Values.Where(c => c.bank == bank).SelectMany(c => c.takes).Max(t => t.from + t.length) / (double)Noise.Rate);
    }

    static string[] Towns => new LivingClips(File.ReadAllText(Path.Combine(Root(), "LivingSound/clips.txt"))).Banks.Where(b => b != LivingClips.Common && b != LivingClips.Beds).ToArray();

    [Test, Description("The ship at a town's quay in a storm, rain on everything, a wood of every kind behind: a loop unheard for two minutes is let go, so the calm sea, the hold and the waterfall are not held with it.")]
    public void TheMostHeldAtOnceIsUnderEightyMegabytes()
    {
        double rings = OneShotSizes.All.Sum(s => s.seconds * s.many) * Noise.Rate * 4.0 / Mb, asked = OneShotKept.Megabytes;
        double touch = Kept(TouchPieces.Length / (double)Noise.Rate), sea = Loops(Enum.GetValues(typeof(EarLoop)).Cast<EarLoop>().Where(l => l is not (EarLoop.Breeze or EarLoop.Below)).Select(SeaTakes.Of).ToArray());
        double takes = Enum.GetValues(typeof(EarSound)).Cast<EarSound>().GroupBy(s => SeaTakes.Of(s).bank).Sum(g => Kept(SeaTakes.Of(g.First()).lengths.Sum() / (double)Noise.Rate));
        double weather = Loops(RecordedParts.RainLight, RecordedParts.RainHeavy, RecordedParts.Surf, RecordedParts.Fire), falls = Loops(RecordedParts.Falls, RecordedParts.Stream), places = Loops(RecordedParts.Places) + Kept(WoodRecipes.Needles.seconds);
        double town = Towns.Max(Living), living = Living(LivingClips.Common) + Living(LivingClips.Beds) + town + Kept(LivingBeds.TalkSeconds + LivingBeds.WorkSeconds) + Kept(60.0), speech = Kept(new FileInfo(Path.Combine(Root(), "LivingSound/speech.ogg")).Length > 0 ? 45.0 : 0.0);
        double most = rings + asked + touch + sea + takes + weather + places + living + speech;
        TestContext.Out?.WriteLine($"rings {rings:0.0}, asked {asked:0.0}, touch {touch:0.0}, sea {sea:0.0}, its takes {takes:0.0}, weather {weather:0.0}, falls {falls:0.0}, places {places:0.0}, living {living:0.0}, speech {speech:0.0}: {most:0.0} MB");
        Assert.Less(most, 80.0);
    }

    const double ACity = 26.0, ItsShortOnes = 5.0;

    [Test, Description("A city with a list of its own (TownSound) has no sea and no living bank with it; what any one of its spots holds is measured by tools/sound/in-play/in-play.test.mjs (MostHeld).")]
    public void ANewCityHoldsNoMoreThanATownAtItsQuay()
    {
        double rings = OneShotSizes.All.Sum(s => s.seconds * s.many) * Noise.Rate * 4.0 / Mb, touch = Kept(TouchPieces.Length / (double)Noise.Rate);
        double takes = Enum.GetValues(typeof(EarSound)).Cast<EarSound>().GroupBy(s => SeaTakes.Of(s).bank).Sum(g => Kept(SeaTakes.Of(g.First()).lengths.Sum() / (double)Noise.Rate));
        double weather = Loops(RecordedParts.RainLight, RecordedParts.RainHeavy, RecordedParts.Surf, RecordedParts.Fire), places = Loops(RecordedParts.Places) + Kept(WoodRecipes.Needles.seconds);
        Assert.Less(rings + OneShotKept.Megabytes + touch + takes + weather + places + ACity + ItsShortOnes, 80.0);
        foreach (string list in new[] { "peak-hanging", "hollow", "the-deep" })
        {
            var town = TownSounds.Read(File.ReadAllText(Path.Combine(Root(), "TownSound", list + ".json")));
            Assert.Less(town.clips.Values.Where(c => !c.Loops).SelectMany(c => c.takes).Where(t => t[1] < 1.0).Sum(t => t[1]) * Noise.Rate * 4.0 / Mb, ItsShortOnes + 2.5, list);
        }
    }

    [Test]
    public void TheBanksAreUnderTwentyFiveMegabytesInTheBuild()
    {
        double all = new[] { "SoundParts", "LivingSound", "TownSound" }.Sum(f => Directory.GetFiles(Path.Combine(Root(), f), "*", SearchOption.AllDirectories).Where(p => p.EndsWith(".ogg") || p.EndsWith(".mp3")).Sum(p => new FileInfo(p).Length)) / Mb;
        TestContext.Out?.WriteLine($"{all:0.0} MB");
        Assert.Less(all, 25.0);
    }

    [Test]
    public void EveryShortSoundFitsTheLongestClip()
    {
        float longest = OneShotSizes.All.Max(s => s.seconds);
        Assert.LessOrEqual(AskedRecipes.Played.Max(r => r.recipe.seconds), longest);
        Assert.LessOrEqual(WhaleRecipes.All.Max(r => r.seconds), longest);
        Assert.LessOrEqual(TouchMixer.Longest, OneShotSizes.All[1].seconds);
    }

    [Test]
    public void PackedSamplesComeBackAsTheyWere()
    {
        var was = Enumerable.Range(0, 1000).Select(i => (float)Math.Sin(i * 0.1) * 0.9f).ToArray();
        var packed = HeldSamples.Of(was);
        for (int i = 0; i < was.Length; i++) Assert.AreEqual(was[i], packed[i], 2e-5f);
        CollectionAssert.AreEqual(packed.Unpacked().Skip(10).Take(20), packed.Cut(10, 20));
        Assert.AreEqual(5, packed.Cut(995, 50).Length);
    }
}
