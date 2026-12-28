using System.Linq;
using NUnit.Framework;

// The looks of the sky and the sea are the game's own (D65): each at the strength it was judged at with no switch, its own switch's number kept, one left out by its name and all of them by one word.
public class AllLooksTests
{
    static readonly string[] Plain = { "Boat.exe" }, Before = { "Boat.exe", AllNew.Without, "all-looks" };

    static float[] Looks(string[] args) => new[]
    {
        CloudFluff.Asked(args), CloudGold.Strength(args), CloudRim.Strength(args), CloudSea.Asked(args), SunsetBlue.Strength(args), Afterglow.Strength(args),
        MoonSilver.Strength(args), EveningLight.Asked(args), SeaBlue.Strength(args), FoamTorn.Strength(args), SeaGlow.Strength(args), FogDrifts.Strength(args), LeafLight.Asked(args), UnderwaterClear.Asked(args), CirrusCombed.Strength(args),
    };

    [Test]
    public void EveryLookIsWholeWithNoSwitch()
    {
        Assert.That(Looks(Plain), Is.All.EqualTo(1f));
        Assert.That(ShadeKept.Asked(Plain), Is.EqualTo(0f));
        Assert.That(Looks(new[] { "Boat.exe", AllLooks.Flag }), Is.EqualTo(Looks(Plain)), "the word that once turned them on may still be typed");
        Assert.That(AllLooks.Said(Plain), Is.Null);
    }

    [Test]
    public void OneWordGivesTheSkyAndTheSeaOfBefore()
    {
        Assert.That(Looks(Before), Is.All.EqualTo(0f));
        Assert.That(ShadeKept.Asked(Before), Is.EqualTo(1f));
        Assert.That(AllLooks.Said(Before), Is.EqualTo("LOOKS the sky and the sea of before (-not all-looks)"));
        Assert.That(CloudGold.Strength(Before.Append(CloudGold.Flag).ToArray()), Is.EqualTo(1f), "and one look by itself over them");
    }

    [Test]
    public void OneLookIsLeftOutByItsNameAndTheLogSaysSo()
    {
        var args = new[] { "Boat.exe", AllNew.Without, "cloud-gold", "shade-kept", "beach" };
        Assert.That(CloudGold.Strength(args), Is.EqualTo(0f));
        Assert.That(ShadeKept.Asked(args), Is.EqualTo(1f));
        Assert.That(CloudFluff.Asked(args), Is.EqualTo(1f));
        Assert.That(AllLooks.Said(args), Is.EqualTo("LOOKS left out: -cloud-gold, -shade-kept"));
    }

    [Test]
    public void ALooksOwnNumberIsKept()
    {
        var args = Plain.Concat(new[] { CloudFluff.Flag, "0", MoonSilver.Flag, "0.5", ShadeKept.Flag, "0.7" }).ToArray();
        Assert.That(CloudFluff.Asked(args), Is.EqualTo(0f));
        Assert.That(MoonSilver.Strength(args), Is.EqualTo(0.5f));
        Assert.That(ShadeKept.Asked(args), Is.EqualTo(0.7f));
        Assert.That(CloudGold.Strength(args), Is.EqualTo(1f));
    }

    [Test]
    public void TheListOfLooksIsTheirOwnSwitches()
    {
        var own = new[] { CloudFluff.Flag, CloudGold.Flag, CloudRim.Flag, CloudSea.Flag, SunsetBlue.Flag, Afterglow.Flag, MoonSilver.Flag, FogDrifts.Flag, ShadeKept.Flag, EveningLight.Flag, LeafLight.Flag, SeaBlue.Flag, FoamTorn.Flag, SeaGlow.Flag, UnderwaterClear.Flag, CirrusCombed.Flag };
        Assert.That(AllLooks.Every, Is.EquivalentTo(own));
        foreach (string look in AllLooks.Every.Append(AllLooks.Flag)) Assert.That(CommandLine.Switches.Single(s => s.name == look).ToString(), Is.Not.Null, look);
    }

    static string[] AllOfIt(params string[] more) => AllNew.Given(new[] { "Boat.exe", AllNew.Flag }.Concat(more).ToArray());

    [Test]
    public void AllNewIsEveryPartAndEveryLookAsIfTyped()
    {
        Assert.That(AllNew.Given(Plain), Is.SameAs(Plain));
        Assert.That(AllNew.Said(Plain), Is.Null);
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
        var args = AllOfIt(new[] { AllNew.Without }.Concat(AllLooks.Every.Select(n => n.Substring(1))).ToArray());
        Assert.That(Looks(args), Is.EqualTo(Looks(Before)));
        Assert.That(ShadeKept.Asked(args), Is.EqualTo(ShadeKept.Asked(Before)));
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
    public void ABuildStartsWithEverythingNewAndTheToolsAskForTheGameOfBefore()
    {
        string[] Build(params string[] typed) => AllNew.Started(Plain.Concat(typed).ToArray(), true);
        Assert.That(AllNew.TheNormalGame, Is.False, "not in the core's tests");
        Assert.That(AllNew.Started(Plain), Is.SameAs(Plain));
        foreach (var p in AllNew.Parts) Assert.That(Build().Count(a => a == p.flag), Is.EqualTo(1), p.flag);
        Assert.That(Build(), Is.EquivalentTo(AllOfIt()));
        Assert.That(Build(AllNew.Flag), Is.EqualTo(AllOfIt()));
        Assert.That(Build(AllNew.Without, "people"), Does.Not.Contain("-people").And.Contain("-talk"));
        Assert.That(Build(AllNew.Nothing), Is.EqualTo(Plain.Append(AllNew.Nothing)));
        Assert.That(Build(AllNew.Nothing, AllNew.Flag, "-people"), Is.EqualTo(new[] { "Boat.exe", AllNew.Nothing, "-people" }), "nothing new wins, and what is typed by name stays");
        Assert.That(AllNew.Said(Build(AllNew.Nothing)), Does.StartWith("NEW PARTS none"));
        Assert.That(Build(Build().Skip(1).ToArray()), Is.EqualTo(Build()), "a game that starts itself again is the same game");
        var bare = Build(AllNew.Nothing, "-people");
        Assert.That(Build(bare.Skip(1).ToArray()), Is.EqualTo(bare));
    }

    [Test]
    public void EveryPartAndLookIsASwitchOfTheGame()
    {
        var known = CommandLine.Switches.Select(s => s.name).Concat(WeatherKinds.Settings.Select(s => s.Flag)).ToArray();
        Assert.That(PaceSettings.FromFlags(AllOfIt(), "-", PaceSettings.Default, out _).Sun.On, Is.True);
        foreach (var p in AllNew.Parts) Assert.That(known, Does.Contain(p.flag));
        Assert.That(CommandLine.Switches.Count(s => s.name == AllNew.Flag), Is.EqualTo(1));
    }

    static readonly string[] WithShaders = { CloudFluff.Flag, CloudGold.Flag, CloudRim.Flag, CloudSea.Flag, CirrusCombed.Flag, Afterglow.Flag, MoonSilver.Flag, FogDrifts.Flag, SeaBlue.Flag, FoamTorn.Flag, SeaGlow.Flag };

    static (string sky, string sea) DrawnInABuild(string[] args)
    {
        float Of(string look) => AllLooks.Strength(args, look);
        string asked = SkyLooks.Drawn(Of(CloudFluff.Flag), Of(CloudGold.Flag), Of(CloudRim.Flag), Of(CloudSea.Flag), CirrusCombed.Strength(args) > 0f, Of(Afterglow.Flag), Of(MoonSilver.Flag), Of(FogDrifts.Flag));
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
        bool any = WithShaders.Take(8).Any(look => AllLooks.Strength(args, look) > 0f);
        if (any) Assert.That(sky, Is.AnyOf(SkyLooks.All, SkyLooks.Mixed), said);
        if (AllLooks.Strength(args, CloudFluff.Flag) < 1f) Assert.That(sky, Is.Not.EqualTo(SkyLooks.All), said);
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
                HeldByABuild(Plain.Concat(light).Concat(not).ToArray());
            }
    }

    [Test]
    public void APlayersBuildHoldsEveryPartLeftOutAndEveryLookAlone()
    {
        var parts = new[] { "all-looks", "slow-sun", "beach", "wind-shadow", "people" };
        Assert.That(parts.Skip(1).Select(p => "-" + p), Is.SubsetOf(AllNew.Parts.Select(p => p.flag)));
        for (int left = 1; left < 1 << parts.Length; left++) HeldByABuild(AllOfIt(new[] { AllNew.Without }.Concat(parts.Where((_, i) => (left >> i & 1) != 0)).ToArray()));
        foreach (var p in AllNew.Parts) HeldByABuild(AllOfIt(AllNew.Without, p.flag.Substring(1)));
        foreach (string look in WithShaders)
        {
            HeldByABuild(Before.Append(look).ToArray());
            HeldByABuild(Before.Append(look).Append("0.5").ToArray());
            HeldByABuild(Plain.Append(look).Append("0.5").ToArray());
        }
        Assert.That(DrawnInABuild(Before), Is.EqualTo((SkyLooks.None, SeaLooks.None)));
        Assert.That(DrawnInABuild(Plain), Is.EqualTo((SkyLooks.All, SeaLooks.All)));
        Assert.That(DrawnInABuild(Before.Append("-slow-sun").ToArray()), Is.EqualTo((SkyLooks.Mixed, SeaLooks.All)));
    }

    [Test]
    public void OnWindowsOnlyAGameWithTheFluffyHeapsLeftOutHasAnotherSky()
    {
        foreach (var light in new[] { new string[0], new[] { CloudsLight.Flag } })
            foreach (string look in WithShaders.Prepend(null))
            {
                var not = look == null ? light : light.Append(AllNew.Without).Append(look.Substring(1)).ToArray();
                foreach (var args in new[] { AllOfIt(not), Plain.Concat(not).ToArray() })
                {
                    float Of(string l) => AllLooks.Strength(args, l);
                    string asked = SkyLooks.Drawn(Of(CloudFluff.Flag), Of(CloudGold.Flag), Of(CloudRim.Flag), Of(CloudSea.Flag), CirrusCombed.Strength(args) > 0f, Of(Afterglow.Flag), Of(MoonSilver.Flag), Of(FogDrifts.Flag));
                    Assert.That(SkyLooks.For(asked, true, false, false), Is.EqualTo(look == CloudFluff.Flag ? SkyLooks.None : SkyLooks.All), string.Join(" ", args));
                }
            }
    }

    [Test]
    public void ALookDrawnByTheMixForWantOfItsOwnShaderIsSaid()
    {
        Assert.That(AllLooks.DrawnByTheMix(SkyLooks.None, SkyLooks.None), Is.Null);
        Assert.That(AllLooks.DrawnByTheMix(SkyLooks.All, SkyLooks.All), Is.Null);
        Assert.That(AllLooks.DrawnByTheMix(SkyLooks.Mixed, SkyLooks.None), Does.StartWith("LOOKS the sky of before, for SKY_MIXED"));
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

    [Test]
    public void AResultSaysWhichGameItIsOf()
    {
        Assert.That(AllNew.GameOf(new[] { "boat", "-nothing-new" }), Is.EqualTo("the game of before"));
        Assert.That(AllNew.GameOf(new[] { "boat", "-all-new" }), Is.EqualTo("the game as played"));
        Assert.That(AllNew.GameOf(new[] { "boat", "-all-new", "-not", "people" }), Is.EqualTo("the game as played without -people"));
    }
}
