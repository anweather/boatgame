using System.Linq;
using NUnit.Framework;

// One switch for every new look of the sky and the sea: each at the strength it was judged at, its own switch's number kept, nothing changed without it.
public class AllLooksTests
{
    static readonly string[] None = { "Boat.exe" }, All = { "Boat.exe", AllLooks.Flag };

    static float[] Looks(string[] args) => new[]
    {
        CloudFluff.Asked(args), CloudGold.Strength(args), CloudRim.Strength(args), CloudSea.Asked(args), CirrusCombed.Strength(args), SunsetBlue.Strength(args), Afterglow.Strength(args),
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

    static string[] AllOfIt(params string[] more) => AllNew.Given(new[] { "Boat.exe", AllNew.Flag }.Concat(more).ToArray());

    [Test]
    public void AllNewIsEveryPartAndEveryLookAsIfTyped()
    {
        Assert.That(AllNew.Given(None), Is.SameAs(None));
        Assert.That(AllNew.Said(None), Is.Null);
        var args = AllOfIt();
        foreach (var p in AllNew.Parts) Assert.That(args.Count(a => a == p.flag), Is.EqualTo(1), p.flag);
        Assert.That(Looks(args), Is.All.EqualTo(1f));
        Assert.That(ShadeKept.Asked(args), Is.EqualTo(0f));
        Assert.That(AllNew.Said(args), Does.EndWith("off: none"));
    }

    [Test]
    public void OneWordTurnsOnTheVillagesWeatherAndAllItStandsOnAndAllNewTakesItToo()
    {
        string[] all = { "-people-make-way", "-towns-in-the-rain", "-town-sound", "-trodden-ground" }, typed = { "Boat.exe", "-village-weather" };
        foreach (string flag in all) Assert.That(AllNew.Given(typed).Count(a => a == flag), Is.EqualTo(1), flag);
        Assert.That(AllNew.Given(typed), Does.Not.Contain("-people"));
        foreach (string flag in all) Assert.That(AllOfIt(), Does.Contain(flag));
        Assert.That(AllNew.Given(new[] { "Boat.exe", "-people-make-way" }), Is.EqualTo(new[] { "Boat.exe", "-people-make-way" }));
        Assert.That(AllNew.Given(new[] { "Boat.exe", "-village-weather", "-not", "town-sound" }), Does.Not.Contain("-town-sound"));
        var without = AllOfIt("-not", "village-weather");
        Assert.That(without, Does.Not.Contain("-people-make-way").And.Not.Contain("-towns-in-the-rain").And.Not.Contain("-town-sound"));
        Assert.That(without, Does.Contain("-trodden-ground"), "a part of its own, so it stays when the villages' weather is left out");
    }

    [Test]
    public void AllNewLeavesOutWhatNotNames()
    {
        var args = AllOfIt(AllNew.Without, "beach", "talk", ShadeKept.Flag.Substring(1), CloudFluff.Flag.Substring(1), AllNew.Without, "nothing-of-ours");
        Assert.That(args, Does.Not.Contain("-beach").And.Not.Contain("-talk").And.Contain("-people"));
        Assert.That(CloudFluff.Asked(args), Is.EqualTo(0f));
        Assert.That(ShadeKept.Asked(args), Is.EqualTo(1f));
        Assert.That(CloudGold.Strength(args), Is.EqualTo(1f));
        string said = AllNew.Said(args);
        Assert.That(said, Does.Contain("off: the beach and the shallows (-beach), the village speaks when a hand is raised (-talk)"));
        Assert.That(said, Does.Contain("looks left out: -shade-kept, -cloud-fluff").And.EndWith("-not names no part: -nothing-of-ours"));
    }

    [Test]
    public void EveryLookCanBeLeftOut()
    {
        var names = new[] { CloudFluff.Flag, CloudGold.Flag, CloudRim.Flag, CloudSea.Flag, "-cirrus-combed", SunsetBlue.Flag, Afterglow.Flag, MoonSilver.Flag, EveningLight.Flag, SeaBlue.Flag, FoamTorn.Flag, SeaGlow.Flag, FogDrifts.Flag, ShadeKept.Flag };
        var args = AllOfIt(new[] { AllNew.Without }.Concat(names.Select(n => n.Substring(1))).ToArray());
        Assert.That(Looks(args), Is.EqualTo(Looks(None)));
        Assert.That(ShadeKept.Asked(args), Is.EqualTo(ShadeKept.Asked(None)));
    }

    [Test]
    public void AllNewKeepsWhatWasTypedWithItsNumber()
    {
        var args = AllOfIt("-beach", "0.4", "-ship-made", "last-night");
        Assert.That(CommandLine.Strength(args, "-beach", 0f, 1f), Is.EqualTo(0.4f));
        Assert.That(args[System.Array.IndexOf(args, "-ship-made") + 1], Is.EqualTo("last-night"));
        Assert.That(args.Count(a => a == "-beach"), Is.EqualTo(1));
    }

    [Test]
    public void EveryPartAndLookIsASwitchOfTheGame()
    {
        var known = CommandLine.Switches.Select(s => s.name).Concat(WeatherKinds.Settings.Select(s => s.Flag)).ToArray();
        Assert.That(PaceSettings.FromFlags(AllOfIt(), "-", PaceSettings.Default, out _).Sun.On, Is.True);
        foreach (var p in AllNew.Parts) Assert.That(known, Does.Contain(p.flag));
        Assert.That(CommandLine.Switches.Count(s => s.name == AllNew.Flag), Is.EqualTo(1));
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
