// Every form of the dear shaders (the cliffs, the clouds, the sky, the land, the sea) that the game can ask for is in a build that is made for it: the switches of the start files, of a plain game, of the game of before and of one with a look left out, every setting's detail, every weather, hour, height and place, walked through one by one, and what each asks for looked for among what the build keeps (FormsBuilt), of all the forms the shaders' own lines give. And how many are kept, so that a new keyword line says what it costs. What the walk takes for given of the game's code is read from it below.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;

public class FormsAskedTests
{
    const string Cliff = FormsNeverMet.Cliff, Land = FormsNeverMet.Land, Many = FormsNeverMet.ManyInOneDraw, CitysFace = FormsNeverMet.CitysFace;

    static readonly (string name, string file)[] Shaders =
    {
        (Cliff, "Land/Shaders/BrokenCliff.shader"), (Land, "Land/Shaders/Land.shader"), ("Hidden/Boat/Cloud Pass", "Sky/Shaders/CloudPass.shader"), ("Boat/Sky", "Sky/Shaders/Sky.shader"),
        ("Boat/Sea", "Sea/Shaders/Sea.shader"), ("Boat/Peak Cap", "Sky/Shaders/PeakCap.shader"), (CloudsBeforeLand.Shader, "Sky/Shaders/CloudsBefore.shader"),
    };

    static readonly string[] Pipelines = { "_ADDITIONAL_LIGHT_SHADOWS", "_CLUSTER_LIGHT_LOOP", "_SCREEN_SPACE_OCCLUSION", "_CASTING_PUNCTUAL_LIGHT_SHADOW", "_REFLECTION_PROBE_BLENDING", "_REFLECTION_PROBE_BOX_PROJECTION" };

    static readonly FormsBuilt Plain = new() { mountain = true, lowHaze = true }, Played = new() { mountain = true, lowHaze = true, forPlay = true };

    static string Root
    {
        get
        {
            var at = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
            while (at != null && !Directory.Exists(Path.Combine(at.FullName, "unity/Assets/Boat"))) at = at.Parent;
            return at.FullName;
        }
    }

    static string Code(string file) => File.ReadAllText(Path.Combine(Root, "unity/Assets/Boat/Scripts", file));

    sealed class Stage
    {
        public string shader, pass, kind;
        public string[] words;
        public string[][] forms;
        public bool casting;

        public override string ToString() => $"{shader}, {pass}, {kind}";

        public HashSet<string> Of(IEnumerable<string> on) => new(on.Where(words.Contains));

        public bool EverDrawn(string[] on) => SandPatchPlan.EverDrawn(!words.Contains(SandPatchPlan.PatchKeyword) || on.Contains(SandPatchPlan.PatchKeyword), on.Contains(SandPatchPlan.OverlayKeyword), on.Contains("LOD_FADE_CROSSFADE"), casting);

        public List<HashSet<string>> Kept(FormsBuilt build)
        {
            var kept = build.Kept(shader, forms, EverDrawn);
            return forms.Where((_, i) => kept[i]).Select(f => new HashSet<string>(f)).ToList();
        }
    }

    static IEnumerable<Stage> StagesOf(string shader, string text)
    {
        foreach (string part in text.Split("ENDHLSL").Where(p => p.Contains("HLSLPROGRAM")))
        {
            string[] halves = part.Split("HLSLPROGRAM");
            string body = halves[1], name = Regex.Match(halves[0], @"\bName ""(\w+)""").Groups[1].Value;
            foreach (string kind in new[] { "vertex", "fragment" })
            {
                var rows = new List<string[]>();
                bool paved = false;
                foreach (Match line in Regex.Matches(body, @"#pragma (multi_compile|shader_feature)(\w*)([^\n]*)"))
                {
                    string how = line.Groups[2].Value;
                    if (how.Contains("instancing")) { rows.Add(new[] { "", Many }); continue; }
                    if (how.Contains(kind == "vertex" ? "fragment" : "vertex")) continue;
                    var words = line.Groups[3].Value.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(w => w.Trim()).ToArray();
                    if (line.Groups[1].Value == "shader_feature") { paved |= words.Contains(FormsNeverMet.Paved); continue; }
                    if (!Pipelines.Contains(words[^1])) rows.Add(words.Select(w => w == "_" ? "" : w).ToArray());
                }
                if (paved) rows.Add(new[] { "", FormsNeverMet.Paved });
                var forms = rows.Aggregate(new[] { new string[0] }, (sets, row) => sets.SelectMany(s => row.Select(w => w == "" ? s : s.Append(w).ToArray())).ToArray());
                forms = forms.Where(f => !(f.Contains(FormsNeverMet.Paved) && f.Contains(Many))).ToArray();
                yield return new Stage { shader = shader, pass = name == "" ? "the one pass" : name, kind = kind, words = rows.SelectMany(r => r).Where(w => w != "").Distinct().ToArray(), forms = forms, casting = name == "ShadowCaster" };
            }
        }
    }

    static readonly Lazy<Stage[]> Stages = new(() => Shaders.SelectMany(s => StagesOf(s.name, Code(s.file))).ToArray());

    static readonly bool[] Both = { false, true };

    static string[] StartFile(string file)
    {
        string line = File.ReadAllLines(file).Single(l => l.Contains("Boat.exe"));
        return Regex.Matches(line.Substring(line.IndexOf("Boat.exe", StringComparison.Ordinal) + 9), @"""[^""]*""|\S+").Select(m => m.Value).ToArray();
    }

    static IEnumerable<string[]> StartFiles() => Directory.GetFiles(Path.Combine(Root, "docs/work/reviews/seventh-build/folder"), "*.cmd").Select(StartFile);

    static IEnumerable<string[]> Typed()
    {
        foreach (var file in StartFiles()) yield return file;
        yield return new string[0];
        yield return new[] { AllNew.Nothing };
        yield return new[] { AllNew.Without, "all-looks" };
        yield return new[] { AllNew.Nothing, AllNew.Without, "all-looks" };
        foreach (string look in AllLooks.Every)
        {
            yield return new[] { AllNew.Without, look.Substring(1) };
            yield return new[] { look, "0.5" };
            yield return new[] { AllNew.Without, "all-looks", look };
        }
        foreach (string flag in AllNew.AlwaysInPlay.Select(n => "-" + n))
        {
            yield return new[] { AllNew.Without, flag.Substring(1) };
            yield return new[] { flag };
            yield return new[] { flag, "0" };
        }
    }

    static string SkysLook(string[] args)
    {
        string asked = SkyLooks.Drawn(CloudFluff.Asked(args), CloudGold.Strength(args), CloudRim.Strength(args), CloudSea.Asked(args), CirrusCombed.Strength(args) > 0f, Afterglow.Strength(args), MoonSilver.Strength(args), FogDrifts.Strength(args));
        return SkyLooks.For(asked, SunsDisc.Steady(true, asked, SunsetBlue.Strength(args)), false, false);
    }

    static IEnumerable<string[]> SkysWords(string[] args)
    {
        string look = SkysLook(args);
        bool every = look == SkyLooks.All, storms = args.Contains(StormOnTheSea.Flag), sea = CloudSea.Asked(args) > 0f, stars = args.Contains(ManyStars.Flag), dark = args.Contains(DarkNights.Flag);
        var always = new List<string> { look };
        if (every && args.Contains(NoStripes.Flag)) always.Add(NoStripes.Keyword);
        if (every && args.Contains(ClearEvening.Flag) && Afterglow.Strength(args) > 0f) always.Add(ClearEvening.Keyword);
        if (every && HighClouds.Asked(args)) always.Add(HighClouds.Keyword);
        if (args.Contains(LowHaze.Flag)) always.Add(LowHaze.Keyword);
        if (args.Contains(CloudsAtOnce.Flag)) always.Add(CloudsAtOnce.Keyword);
        foreach (bool flash in Both) foreach (bool storm in Both) foreach (bool round in Both) foreach (bool aloft in Both) foreach (bool coast in Both) foreach (bool rays in Both) foreach (bool fromPass in Both)
        {
            if (storm && !storms || aloft && !sea || coast && round) continue;
            yield return always.Append(flash ? SkyParts.Flash : "").Append(storm ? SkyParts.Storm : "").Append(round ? CloudsBeforeLand.Keyword : "").Append(aloft ? SkyParts.Aloft : "").Append(coast ? SkyParts.Coast : "").Append(rays ? SkyParts.Rays : "")
                .Append(SkyParts.Skybox(fromPass, rays, stars, dark) ?? "").Append(SkyParts.Pour).ToArray();
        }
    }

    static IEnumerable<string[]> SeasWords(string[] args)
    {
        string asked = SeaLooks.Drawn(SeaBlue.Strength(args), FoamTorn.Strength(args), SeaGlow.Strength(args), MoonSilver.Strength(args));
        bool beach = args.Contains("-beach") || FogDrifts.Strength(args) > 0f || UnderwaterClear.Asked(args) > 0f;
        foreach (bool lamp in Both) foreach (bool low in Both) foreach (bool steady in Both) foreach (bool out_ in Both) foreach (bool high in Both) foreach (bool met in Both)
            yield return new[] { SeaLooks.For(asked, beach, steady, false, args.Contains(ManyStars.Flag), lamp, low), out_ ? "SEA_KEPT_OUT" : "", high ? "SEA_FROM_HIGH" : "", met ? "SEA_MET" : "", args.Contains(LowHaze.Flag) ? LowHaze.Keyword : "" };
    }

    static readonly string[] Rocks = { "", "_ROCK_COLUMNS", "_ROCK_LAYERS", "_ROCK_GORGE", "_ROCK_GORGE_LAYERS", "_ROCK_PEAK", "_ROCK_STEM", "_ROCK_FLOWS", "_ROCK_CALM", "_ROCK_FEET", "_ROCK_FEET_LAYERS", "_ROCK_MASSES", "_ROCK_GMASSES", "_ROCK_MASSES_WORN", "_ROCK_GMASSES_WORN", "_ROCK_POOLS" };

    static IEnumerable<string[]> CliffsWords(string[] args)
    {
        string haze = args.Contains(LowHaze.Flag) ? LowHaze.Keyword : "";
        foreach (bool dark in Both) foreach (bool lowDetail in Both)
        {
            if (dark && !args.Contains(DarkPlaces.Flag)) continue;
            var here = new[] { haze, dark ? "DARK_PLACES" : "", lowDetail ? "_ROCK_PLAIN" : "" };
            foreach (string rock in Rocks) foreach (bool fades in Both) yield return here.Append(rock).Append(fades ? FormsNeverMet.Fades : "").ToArray();
            yield return here.Append(FormsNeverMet.DoorsRock).Append(Many).ToArray();
            yield return here.Append(FormsNeverMet.Paved).ToArray();
        }
    }

    static IEnumerable<string[]> LandsWords(string[] args)
    {
        string haze = args.Contains(LowHaze.Flag) ? LowHaze.Keyword : "";
        var grounds = new List<string[]> { new[] { "" } };
        foreach (string near in new[] { "LAND_UNDERFOOT", "LAND_LEFT" }) foreach (bool stream in Both) grounds.Add(new[] { near, stream ? FormsNeverMet.Streams : "" });
        if (args.Contains(CityRockSwitch.Asked)) grounds.AddRange(grounds.Select(g => g.Append(CitysFace).ToArray()).ToArray());
        grounds.Add(new[] { FormsNeverMet.WornRock });
        foreach (bool runs in Both) foreach (bool live in Both) foreach (var ground in grounds) foreach (bool fades in Both)
            yield return ground.Append(haze).Append(runs ? "SAND_RUNS" : "").Append(live ? SandPatchPlan.PatchKeyword : "").Append(fades ? "LOD_FADE_CROSSFADE" : "").ToArray();
        foreach (bool runs in Both) foreach (var ground in grounds)
            yield return ground.Append(haze).Append(runs ? "SAND_RUNS" : "").Append(SandPatchPlan.PatchKeyword).Append(SandPatchPlan.OverlayKeyword).ToArray();
    }

    static IEnumerable<string[]> Asked(string shader, string[] args) => shader == Cliff ? CliffsWords(args) : shader == Land ? LandsWords(args) : shader == "Boat/Sea" ? SeasWords(args) : SkysWords(args);

    static void EveryFormAskedForIsKept(FormsBuilt build, IEnumerable<string[]> typed, int least)
    {
        var games = typed.Select(t => AllNew.Started(t, true, build.forPlay)).ToArray();
        var missing = new SortedSet<string>();
        int asked = 0;
        foreach (var stage in Stages.Value)
        {
            var kept = stage.Kept(build).Select(Said).ToHashSet();
            foreach (string form in games.SelectMany(g => Asked(stage.shader, g)).Where(w => !stage.casting || !w.Contains(SandPatchPlan.OverlayKeyword)).Select(w => Said(stage.Of(w))).Distinct())
            {
                asked++;
                if (!kept.Contains(form)) missing.Add($"{stage}: {(form == "" ? "no word" : form)}");
            }
        }
        Assert.That(missing, Is.Empty);
        Assert.That(asked, Is.GreaterThan(least));
    }

    static string Said(IEnumerable<string> words) => string.Join(" ", words.OrderBy(w => w, StringComparer.Ordinal));

    [Test]
    public void APlainBuildHasEveryFormAnySwitchSettingWeatherOrPlaceAsksFor() => EveryFormAskedForIsKept(Plain, Typed(), 500);

    [Test]
    public void APlayBuildHasEveryFormItsStartFilesAskForAndNothingTypedAsksForAnother() => EveryFormAskedForIsKept(Played, Typed(), 200);

    [Test]
    public void ABuildWithoutTheNewLooksOfThePlayBuildWouldLackThem()
    {
        var sky = Stages.Value.Single(s => s.shader == "Boat/Sky" && s.kind == "fragment");
        var asked = StartFiles().SelectMany(f => SkysWords(AllNew.Started(f, true, false))).Select(w => Said(sky.Of(w))).Distinct();
        Assert.That(asked.Except(sky.Kept(Played).Select(Said)), Is.Empty);
        var plain = SkysWords(AllNew.Started(new string[0], true, false)).Select(w => Said(sky.Of(w))).Distinct();
        Assert.That(plain.Except(sky.Kept(Played).Select(Said)), Is.Not.Empty, "the walk sees a form that is not there");
    }

    [Test]
    public void EveryFormLeftOutOfAPlayBuildEndsAtOneThatIsKept()
    {
        foreach (var stage in Stages.Value)
        {
            var kept = stage.Kept(Played).Select(Said).ToHashSet();
            var rules = FormsNeverMet.Rules.Concat(FormsNeverMet.InPlay).Where(r => r.Of(stage.shader, stage.words.Contains)).ToArray();
            foreach (var given in stage.forms.Where(f => Plain.Asked(stage.shader, f, stage.EverDrawn)))
            {
                var form = new HashSet<string>(given);
                for (int turn = 0; turn < 12 && !kept.Contains(Said(form)); turn++)
                    form = rules.FirstOrDefault(r => r.never(form) && stage.forms.Any(f => r.InItsPlace(form).SetEquals(f)))?.InItsPlace(form) ?? form;
                Assert.That(kept, Does.Contain(Said(form)), $"{stage}: {Said(given)}");
            }
        }
    }

    [TestCase(Cliff, "ForwardLit", 368, 184)]
    [TestCase("Hidden/Boat/Cloud Pass", "Trace", 80, 16)]
    [TestCase("Hidden/Boat/Cloud Pass", "Line", 12, 4)]
    [TestCase("Boat/Sky", "the one pass", 60, 6)]
    [TestCase(Land, "ForwardLit", 220, 110)]
    [TestCase("Boat/Sea", "ForwardLit", 80, 24)]
    public void SoManyFormsOfADearPassAreCompiled(string shader, string pass, int plain, int played)
    {
        var stage = Stages.Value.Single(s => s.shader == shader && s.pass == pass && s.kind == "fragment");
        Assert.That((stage.Kept(Plain).Count, stage.Kept(Played).Count), Is.EqualTo((plain, played)));
    }

    [Test]
    public void APlayBuildTakesNoWordAwayWhateverIsTyped()
    {
        foreach (var typed in Typed())
        {
            var args = AllNew.Started(typed, true, true);
            Assert.That(SkysLook(args), Is.EqualTo(SkyLooks.All), string.Join(" ", typed));
            foreach (string flag in AllNew.AlwaysInPlay.Select(n => "-" + n)) Assert.That(args.Count(a => a == flag), Is.EqualTo(1), flag);
            Assert.That(HighClouds.Asked(args), Is.True);
            Assert.That(AllLooks.Every.Where(l => args.Contains(l)), Is.Empty);
        }
        Assert.That(AllNew.Started(new[] { "-hour", "9.5", "-cloud-fluff", "0.5", "-day-minutes", "96" }, true, true).Take(4), Is.EqualTo(new[] { "-hour", "9.5", "-day-minutes", "96" }), "another word keeps its number");
        Assert.That(AllNew.Started(new[] { "-not", "talk", "dark-nights" }, true, true), Does.Not.Contain("-talk").And.Contain("-dark-nights"));
    }

    [Test]
    public void EveryStartFileTypesWhatAPlayBuildAlwaysHas()
    {
        var files = StartFiles().ToArray();
        Assert.That(files, Has.Length.EqualTo(11));
        foreach (var file in files)
            foreach (string flag in new[] { NoStripes.Flag, ClearEvening.Flag, HighClouds.Flag }) Assert.That(file, Does.Contain(flag));
    }

    [Test]
    public void ACliffsRockIsOneOfTheKindsWalkedHereAndOnlyTheDoorsHasLooseStones()
    {
        string step = Code("Land/Raising/BrokenCliffsStep.cs");
        var named = Regex.Matches(step + Code("Land/Raising/BrokenCliffsStepWorn.cs"), @"Keyword = ""(_ROCK_\w+)""").Select(m => m.Groups[1].Value);
        Assert.That(named, Is.EquivalentTo(Rocks.Where(r => r != "")));
        Assert.That(step, Does.Contain("rock is DoorCliffs ? ColumnsKeyword :"));
        Assert.That(Regex.Matches(step, @"RenderMeshInstanced\((\w+)").Select(m => m.Groups[1].Value), Is.EqualTo(new[] { "parameters" }));
        Assert.That(step, Does.Contain("new RenderParams(g.stoneLook)").And.Contain("g.stoneLook = LookOf(island.owner.brokenCliff, g, true);").And.Contain("g.rockLook = LookOf(island.owner.brokenCliff, g);").And.Contain("enableInstancing = manyInOneDraw"));
        Assert.That(step, Does.Contain("StandInFades.Of(RockLookOf(g, key),").And.Not.Contain("StandInFades.Of(g.stoneLook"));
        var stones = Directory.GetFiles(Path.Combine(Root, "unity/Assets/Boat/Scripts"), "*.cs", SearchOption.AllDirectories).Select(f => (name: Path.GetFileNameWithoutExtension(f), said: Regex.Match(File.ReadAllText(f), @"public LooseStones Stones( =>)? ([^;\n]+;[^\n]*)")))
            .Where(f => f.said.Success && f.said.Groups[2].Value != "null;").Select(f => f.name + ": " + f.said.Groups[2].Value.Trim());
        Assert.That(stones, Is.EquivalentTo(new[] { "DoorCliffs: { get; }", "CastleShore: cliffs.Stones;" }));
        Assert.That(Code("CastleTown/InWorld/CastleShore.cs"), Does.Match(@"IslandCliffs cliffs"));
    }

    [Test]
    public void AStreamIsPutOnTheNearGroundAlone()
    {
        var put = Directory.GetFiles(Path.Combine(Root, "unity/Assets/Boat"), "*.cs", SearchOption.AllDirectories).SelectMany(f => Regex.Matches(File.ReadAllText(f), @"StreamsShown\.On\((.*?)\)(?: :|;)").Select(m => m.Groups[1].Value));
        Assert.That(put, Is.EquivalentTo(new[] { "NearOf(land, p.left)", "grass" }));
        Assert.That(Code("Land/Raising/UnderfootStep.cs"), Does.Contain("if (!shows && !copy.IsKeywordEnabled(WordLeft)) StreamsShown.Off(copy);"));
    }
}
