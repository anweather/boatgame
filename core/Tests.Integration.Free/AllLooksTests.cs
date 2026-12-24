using System.Linq;
using NUnit.Framework;

// One switch for every new look of the sky and the sea: each at the strength it was judged at, its own switch's number kept, nothing changed without it.
public class AllLooksTests
{
    static readonly string[] None = { "Boat.exe" }, All = { "Boat.exe", AllLooks.Flag };

    static float[] Looks(string[] args) => new[]
    {
        CloudFluff.Asked(args), CloudGold.Strength(args), CloudRim.Strength(args), CloudSea.Asked(args), AllLooks.Strength(args, "-cirrus-combed"), SunsetBlue.Strength(args), Afterglow.Strength(args),
        MoonSilver.Strength(args), EveningLight.Asked(args), SeaBlue.Strength(args), FoamTorn.Strength(args), SeaGlow.Strength(args), FogDrifts.Strength(args), UnderwaterClear.Asked(args),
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
        Assert.That(AllOfIt("-not", "village-weather"), Does.Not.Contain("-town-sound").And.Contain("-trodden-ground"), "the trodden ground is a part of its own too");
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
        var names = new[] { CloudFluff.Flag, CloudGold.Flag, CloudRim.Flag, CloudSea.Flag, "-cirrus-combed", SunsetBlue.Flag, Afterglow.Flag, MoonSilver.Flag, EveningLight.Flag, SeaBlue.Flag, FoamTorn.Flag, SeaGlow.Flag, FogDrifts.Flag, UnderwaterClear.Flag, ShadeKept.Flag };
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

    static readonly string[] WithShaders = { CloudFluff.Flag, CloudGold.Flag, CloudRim.Flag, CloudSea.Flag, "-cirrus-combed", Afterglow.Flag, MoonSilver.Flag, FogDrifts.Flag, SeaBlue.Flag, FoamTorn.Flag, SeaGlow.Flag };

    static (string sky, string sea) DrawnInABuild(string[] args)
    {
        float Of(string look) => AllLooks.Strength(args, look);
        string asked = SkyLooks.Drawn(Of(CloudFluff.Flag), Of(CloudGold.Flag), Of(CloudRim.Flag), Of(CloudSea.Flag), Of("-cirrus-combed") > 0f, Of(Afterglow.Flag), Of(MoonSilver.Flag), Of(FogDrifts.Flag));
        bool slow = args.Contains("-slow-sun"), steady = SunsDisc.Steady(slow, asked, SunsetBlue.Strength(args));
        string sea = SeaLooks.Drawn(Of(SeaBlue.Flag), Of(FoamTorn.Flag), Of(SeaGlow.Flag), Of(MoonSilver.Flag));
        return (SkyLooks.For(asked, steady, false), SeaLooks.For(sea, args.Contains("-beach"), steady, false));
    }

    static void HeldByABuild(string[] args)
    {
        var (sky, sea) = DrawnInABuild(args);
        string said = string.Join(" ", args);
        Assert.That(SkyLooks.NeedSingleLooks, Does.Not.Contain(sky), said);
        Assert.That(SeaLooks.NeedSingleLooks, Does.Not.Contain(sea), said);
        bool any = WithShaders.Take(8).Any(look => AllLooks.Strength(args, look) > 0f), whole = AllLooks.Strength(args, CloudFluff.Flag) >= 1f;
        if (any) Assert.That(sky, whole ? Is.AnyOf(SkyLooks.All, SkyLooks.Mixed) : Is.EqualTo(SkyLooks.Mixed), said);
        if (new[] { SeaBlue.Flag, FoamTorn.Flag, SeaGlow.Flag, MoonSilver.Flag }.Any(look => AllLooks.Strength(args, look) > 0f)) Assert.That(sea, Is.EqualTo(SeaLooks.All), said);
    }

    [Test]
    public void APlayersBuildHoldsEveryMixThatNotCanAskFor()
    {
        foreach (var light in new[] { new string[0], new[] { CloudsLight.Flag } })
            for (int left = 0; left < 1 << WithShaders.Length; left++)
            {
                var names = WithShaders.Where((_, i) => (left >> i & 1) != 0).Select(n => n.Substring(1)).ToArray();
                var not = names.Length > 0 ? new[] { AllNew.Without }.Concat(names).ToArray() : names;
                HeldByABuild(AllOfIt(light.Concat(not).ToArray()));
                HeldByABuild(All.Concat(light).Concat(not).ToArray());
            }
    }

    [Test]
    public void APlayersBuildHoldsEveryPartLeftOutAndEveryLookAlone()
    {
        var parts = new[] { "all-looks", "slow-sun", "beach", "wind-shadow", "people" };
        Assert.That(parts.Select(p => "-" + p), Is.SubsetOf(AllNew.Parts.Select(p => p.flag)));
        for (int left = 1; left < 1 << parts.Length; left++) HeldByABuild(AllOfIt(new[] { AllNew.Without }.Concat(parts.Where((_, i) => (left >> i & 1) != 0)).ToArray()));
        foreach (var p in AllNew.Parts) HeldByABuild(AllOfIt(AllNew.Without, p.flag.Substring(1)));
        foreach (string look in WithShaders)
        {
            HeldByABuild(None.Append(look).ToArray());
            HeldByABuild(None.Append(look).Append("0.5").ToArray());
            HeldByABuild(All.Append(look).Append("0.5").ToArray());
        }
        Assert.That(DrawnInABuild(None), Is.EqualTo((SkyLooks.None, SeaLooks.None)));
        Assert.That(DrawnInABuild(All), Is.EqualTo((SkyLooks.All, SeaLooks.All)));
        Assert.That(DrawnInABuild(None.Append("-slow-sun").ToArray()), Is.EqualTo((SkyLooks.Mixed, SeaLooks.All)));
    }

    [Test]
    public void ALookDrawnByTheMixForWantOfItsOwnShaderIsSaid()
    {
        Assert.That(AllLooks.DrawnByTheMix(SkyLooks.None, SkyLooks.None), Is.Null);
        Assert.That(AllLooks.DrawnByTheMix(SkyLooks.All, SkyLooks.All), Is.Null);
        Assert.That(AllLooks.DrawnByTheMix(SkyLooks.LowSun, SkyLooks.For(SkyLooks.LowSun, true, true)), Is.Null);
        Assert.That(AllLooks.DrawnByTheMix(SkyLooks.LowSun, SkyLooks.For(SkyLooks.LowSun, true, false)), Does.StartWith("LOOKS drawn by SKY_MIXED").And.Contain("SKY_LOW_SUN").And.Contain("--single-looks"));
        Assert.That(AllLooks.DrawnByTheMix(SkyLooks.None, SkyLooks.For(SkyLooks.None, true, false)), Does.Contain("steady dusk"));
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
