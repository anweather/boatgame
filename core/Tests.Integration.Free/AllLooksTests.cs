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
