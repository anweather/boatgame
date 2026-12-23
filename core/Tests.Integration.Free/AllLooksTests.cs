using System.Linq;
using NUnit.Framework;

// One switch for every new look of the sky and the sea: each at the strength it was judged at, its own switch's number kept, nothing changed without it.
public class AllLooksTests
{
    static readonly string[] None = { "Boat.exe" }, All = { "Boat.exe", AllLooks.Flag };

    static float[] Looks(string[] args) => new[]
    {
        CloudFluff.Asked(args), CloudGold.Strength(args), CloudRim.Strength(args), CloudSea.Asked(args), AllLooks.Strength(args, "-cirrus-combed"), SunsetBlue.Strength(args), Afterglow.Strength(args),
        MoonSilver.Strength(args), EveningLight.Asked(args), SeaBlue.Strength(args), FoamTorn.Strength(args), SeaGlow.Strength(args), FogDrifts.Strength(args),
    };

    [Test]
    public void NoneWithoutItAndEveryOneWholeWithIt()
    {
        Assert.That(Looks(None), Is.All.EqualTo(0f));
        Assert.That(ShadeKept.Asked(None), Is.EqualTo(1f));
        Assert.That(Looks(All), Is.All.EqualTo(1f));
        Assert.That(ShadeKept.Asked(All), Is.EqualTo(0f));
    }

    [Test]
    public void ALooksOwnNumberIsKept()
    {
        var args = All.Concat(new[] { CloudFluff.Flag, "0", MoonSilver.Flag, "0.5", ShadeKept.Flag, "0.7" }).ToArray();
        Assert.That(CloudFluff.Asked(args), Is.EqualTo(0f));
        Assert.That(MoonSilver.Strength(args), Is.EqualTo(0.5f));
        Assert.That(ShadeKept.Asked(args), Is.EqualTo(0.7f));
        Assert.That(CloudGold.Strength(args), Is.EqualTo(1f));
    }

    static float Seen(string[] args, string look, bool single) => AllLooks.Strength(args, look, single: single);

    [Test]
    public void ABuildWithoutTheSingleLooksShowsAllOrNone()
    {
        foreach (string look in AllLooks.Drawn)
        {
            Assert.That(Seen(None.Append(look).ToArray(), look, false), Is.EqualTo(0f), look);
            Assert.That(Seen(All.Concat(new[] { look, "0" }).ToArray(), look, false), Is.EqualTo(1f), look);
            Assert.That(Seen(None.Append(look).ToArray(), look, true), Is.EqualTo(1f), look);
        }
        Assert.That(Seen(new[] { SunsetBlue.Flag }, SunsetBlue.Flag, false), Is.EqualTo(1f));
    }

    [Test]
    public void ALookNotHeededIsSaidAndOnlyThen()
    {
        Assert.That(AllLooks.Refused(None, false), Is.Null);
        Assert.That(AllLooks.Refused(All, false), Is.Null);
        Assert.That(AllLooks.Refused(None.Append(CloudFluff.Flag).ToArray(), true), Is.Null);
        Assert.That(AllLooks.Refused(None.Append(CloudFluff.Flag).ToArray(), false), Does.StartWith("-cloud-fluff: ").And.Contain("all or none and shows none").And.Contain("--single-looks"));
        Assert.That(AllLooks.Refused(All.Concat(new[] { MoonSilver.Flag, "0", SeaGlow.Flag, "0" }).ToArray(), false), Does.StartWith("-moon-silver -sea-glow: ").And.Contain("shows all"));
    }

    [Test]
    public void AllOrNoneIsDrawnByWhatEveryBuildHolds()
    {
        foreach (var args in new[] { None, All })
        {
            float Of(string look) => Seen(args, look, false);
            string sky = SkyLooks.Drawn(Of(CloudFluff.Flag), Of(CloudGold.Flag), Of(CloudRim.Flag), Of(CloudSea.Flag), Of("-cirrus-combed") > 0f, Of(Afterglow.Flag), Of(MoonSilver.Flag), Of(FogDrifts.Flag));
            string sea = SeaLooks.Drawn(Of(SeaBlue.Flag), Of(FoamTorn.Flag), Of(SeaGlow.Flag), Of(MoonSilver.Flag));
            Assert.That(SkyLooks.NeedSingleLooks, Does.Not.Contain(sky));
            Assert.That(SeaLooks.NeedSingleLooks, Does.Not.Contain(sea));
        }
    }

    [Test]
    public void TheOneReaderTakesNumbersInAnyCountryAndHoldsThemInTheirBounds()
    {
        Assert.That(CommandLine.Strength(new[] { "-a" }, "-a", 0f), Is.EqualTo(1f));
        Assert.That(CommandLine.Strength(new[] { "-a", "-b" }, "-a", 0f), Is.EqualTo(1f));
        Assert.That(CommandLine.Strength(new[] { "-a", "1.5" }, "-a", 0f), Is.EqualTo(1.5f));
        Assert.That(CommandLine.Strength(new[] { "-a", "1.5" }, "-a", 0f, most: 1f), Is.EqualTo(1f));
        Assert.That(CommandLine.Strength(new[] { "-a", "-3" }, "-a", 0f), Is.EqualTo(0f));
        Assert.That(CommandLine.Strength(new[] { "-b" }, "-a", 0.25f), Is.EqualTo(0.25f));
    }

    [Test]
    public void TheWeakerMachinesCloudsAreNoLook() => Assert.That(CloudsLight.Flag, Is.EqualTo("-clouds-light"));
}
