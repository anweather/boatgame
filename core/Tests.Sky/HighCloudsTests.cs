using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

// The high cloud's kinds (HighClouds, CirrusSmoke, #1814): off unless asked for and only in the sky with every look; which kind stands is the weather's word alone, in order as a front or a great storm draws near, rippled before a small storm, a plume behind one that has gone; nothing jumps from one to the next; the shader draws by the same numbers; and its tile is the same every time and with no seam, any share of the sky can be asked of its smoke, and neither it nor its fibres run one way so that lines would meet in a point.
public class HighCloudsTests
{
    const int N = CirrusSmoke.Side;
    static readonly byte[] texture = CirrusSmoke.Texture();

    static float At(int x, int y, int part) => texture[((y & (N - 1)) * N + (x & (N - 1))) * CirrusSmoke.Channels + part] / 255f;

    static float Step(int part, int dx, int dy, Func<int, (int x, int y)> from) => Enumerable.Range(0, N).Average(i => MathF.Abs(At(from(i).x + dx, from(i).y + dy, part) - At(from(i).x, from(i).y, part)));

    [Test]
    public void OffUnlessAskedForAndOnlyWithEveryLook()
    {
        Assert.That(HighClouds.Asked(new[] { "Boat.exe" }), Is.False);
        Assert.That(HighClouds.Asked(new[] { "Boat.exe", HighClouds.Flag }), Is.True);
        Assert.That(HighClouds.Asked(new[] { "Boat.exe", HighClouds.Flag, "-not", "cirrus-combed" }), Is.False, "the thin cloud left out is left out");
        Assert.That(HighClouds.HeldBy(new[] { "Boat.exe", HighClouds.Flag }), Is.EqualTo(HighClouds.Kind.None));
        Assert.That(HighClouds.HeldBy(new[] { "Boat.exe", HighClouds.Flag, "-seed" }), Is.EqualTo(HighClouds.Kind.None));
        foreach (var name in HighClouds.Names) Assert.That(HighClouds.Still(HighClouds.HeldBy(new[] { HighClouds.Flag, name }), 1, default).Most.ToString().ToLowerInvariant(), Is.EqualTo(name));
        Assert.That(HighClouds.Drawn(SkyLooks.All), Is.False, "no switch was given to this run");
    }

    [Test]
    public void TheSameSmokeEveryTime() => Assert.That(CirrusSmoke.Texture(), Is.EqualTo(texture));

    static string KeptFile([CallerFilePath] string here = "") => Path.Combine(Path.GetDirectoryName(here), "../../unity/Assets/Resources", CirrusSmoke.Kept + ".bytes");

    [Test]
    public void TheGameCarriesTheSmokeTheSumsMake()
    {
        string file = KeptFile();
        if (Environment.GetEnvironmentVariable("SMOKE_KEPT_ANEW") == "1") File.WriteAllBytes(file, texture);
        var kept = File.ReadAllBytes(file);
        Assert.That(kept.Length, Is.EqualTo(texture.Length));
        Assert.That(Enumerable.Range(0, kept.Length).Max(i => Math.Abs(kept[i] - texture[i])), Is.LessThanOrEqualTo(2), "make it again with SMOKE_KEPT_ANEW=1");
    }

    [Test]
    public void TheTileMeetsItselfWithNoSeam()
    {
        for (int part = 0; part < CirrusSmoke.Channels; part++)
        {
            float across = Enumerable.Range(0, 16).Average(k => Step(part, 1, 0, i => (k * 61 + 9, i))), down = Enumerable.Range(0, 16).Average(k => Step(part, 0, 1, i => (i, k * 61 + 9)));
            Assert.That(Step(part, 1, 0, i => (N - 1, i)), Is.LessThan(across * 2.5f), $"part {part}");
            Assert.That(Step(part, 0, 1, i => (i, N - 1)), Is.LessThan(down * 2.5f), $"part {part}");
        }
    }

    [Test]
    public void AnyShareOfTheSkyCanBeAskedOfTheSmoke()
    {
        foreach (float share in new[] { 0.1f, 0.3f, 0.5f, 0.8f }) Assert.That(Enumerable.Range(0, N * N).Average(i => texture[i * CirrusSmoke.Channels] > 255f * (1f - share) ? 1f : 0f), Is.EqualTo(share).Within(0.01f));
    }

    [Test]
    public void TheSmokeRunsNoWayMoreThanAnother()
    {
        float along = Enumerable.Range(0, 64).Average(k => Step(0, 6, 0, i => (i, k * 16))), across = Enumerable.Range(0, 64).Average(k => Step(0, 0, 6, i => (k * 16, i)));
        Assert.That(along / across, Is.InRange(0.8f, 1.25f));
    }

    [Test]
    public void TheRipplesAreFewAndTheFibresEven()
    {
        Assert.That(Enumerable.Range(0, N * N).Average(i => texture[i * CirrusSmoke.Channels + 1] / 255f), Is.InRange(0.05f, 0.4f));
        Assert.That(Enumerable.Range(0, N * N).Average(i => texture[i * CirrusSmoke.Channels + 3] / 255f), Is.EqualTo(0.5f).Within(0.05f));
    }

    static HighClouds.Told Front(float km)
    {
        var told = new HighClouds.Told();
        told.Front(1f, km, Vector2.up);
        return told.Shared();
    }

    static HighClouds.Told Storm(float size, float nears, float gone)
    {
        var told = new HighClouds.Told();
        told.Storm(1f, gone, Vector2.zero, Vector2.right, 3000f, size, nears);
        return told.Shared();
    }

    [Test]
    public void AFrontSendsThreadsThenTheSheetThenTheVeil()
    {
        Assert.That(new[] { 21f, 18f, 15f, 12f, 8f, 1f }.Select(km => Front(km).Most), Is.EqualTo(new[] { HighClouds.Kind.Threads, HighClouds.Kind.Threads, HighClouds.Kind.Sheet, HighClouds.Kind.Sheet, HighClouds.Kind.Veil, HighClouds.Kind.Veil }));
        for (float km = 0f; km < 24f; km += 0.1f) Assert.That(Enumerable.Range(0, HighClouds.Names.Length).Sum(k => Front(km).Of((HighClouds.Kind)k)), Is.EqualTo(1f).Within(1e-4f));
    }

    [Test]
    public void AStormBeginsWithThreadsAndThenSaysHowGreatItIs()
    {
        foreach (float size in new[] { 0.1f, 0.9f }) Assert.That(Storm(size, 1f, 0f).Most, Is.EqualTo(HighClouds.Kind.Threads));
        Assert.That(Storm(0.9f, 0.75f, 0f).Most, Is.EqualTo(HighClouds.Kind.Sheet));
        Assert.That(Storm(0.9f, 0.5f, 0f).Most, Is.EqualTo(HighClouds.Kind.Veil));
        Assert.That(Storm(0.1f, 0.6f, 0f).Most, Is.EqualTo(HighClouds.Kind.Ripples));
        Assert.That(Storm(0.9f, -0.2f, 1f).Most, Is.EqualTo(HighClouds.Kind.Plume));
    }

    [Test]
    public void NothingJumpsAsTheWeatherMoves()
    {
        var pace = PaceSettings.Default;
        var systems = new WeatherCells.Systems();
        var at = new Vector2(-24000f, 41000f);
        float worst = 0f;
        int seen = 0;
        string when = "", before = "";
        for (int seed = 1; seed <= 3; seed++)
        {
            var last = new float[HighClouds.Names.Length];
            var told = new HighClouds.Told();
            for (int n = 0; n < 1200; n++)
            {
                double now = pace.Weather(6000.0 + n * 5.0);
                WeatherCells.Now(seed, now, pace, at, systems);
                var here = WeatherCells.At(seed, at, Vector2.zero, systems);
                var wanted = HighClouds.At(seed, at, here, systems);
                told = n == 0 ? wanted : told.Toward(wanted, 5f);
                for (int k = 0; k < last.Length; k++)
                {
                    float much = told.Of((HighClouds.Kind)k) * here.cirrus;
                    if (n > 0 && Mathf.Abs(much - last[k]) > worst) (worst, when) = (Mathf.Abs(much - last[k]), $"seed {seed}, step {n}, {HighClouds.Names[k]} {last[k]:0.00} to {much:0.00}: front {told.front:0.00} at {told.ahead:0.0} km, ripples {told.ripples:0.00}, plume {told.plume:0.00}, before {before}");
                    last[k] = much;
                    if (much > 0.5f) seen |= 1 << k;
                }
                before = $"front {told.front:0.00} at {told.ahead:0.0} km, ripples {told.ripples:0.00}, plume {told.plume:0.00}";
            }
        }
        Assert.That(worst, Is.LessThan(0.12f), "in five seconds of play: " + when);
        Assert.That(seen, Is.EqualTo(31), "each kind was met");
    }

    [Test]
    public void AnotherStormsPlumeComesOnlyOnceTheFirstIsGone()
    {
        HighClouds.Told one = Storm(0.9f, -0.2f, 1f), two = one;
        two.storm = new Vector2(30000f, 0f);
        var now = one.Toward(two, 4f);
        Assert.That(now.storm, Is.EqualTo(one.storm));
        for (int n = 0; n < 60; n++) now = now.Toward(two, 4f);
        Assert.That(now.storm.x, Is.EqualTo(30000f).Within(1f));
        Assert.That(now.plume, Is.EqualTo(1f).Within(0.01f));
    }

    [Test]
    public void TheShaderDrawsByTheSameNumbers()
    {
        string hlsl = File.ReadAllText(Path.Combine(Root(), "unity/Assets/Boat/Scripts/Sky/Shaders/HighClouds.hlsl"));
        foreach (var (name, value) in new[] { ("ThreadsFull", HighClouds.ThreadsWhole), ("SheetNearer", HighClouds.SheetFrom), ("SheetPast", HighClouds.SheetTill), ("VeilFull", HighClouds.VeilWhole) })
            Assert.That(float.Parse(Regex.Match(hlsl, $@"\b{name} = ([\d.]+)").Groups[1].Value, CultureInfo.InvariantCulture), Is.EqualTo(value), name);
    }

    static string Root()
    {
        var folder = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (!Directory.Exists(Path.Combine(folder.FullName, "unity"))) folder = folder.Parent;
        return folder.FullName;
    }
}
