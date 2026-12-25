// The canoes of the home village lying on its beach when a great wave cast from that beach runs in, and when a small ring does (the user, 24 December: "the canoes that are moored up on the beach are not really affected by the waves").
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using Unity.Mathematics;
using UnityEngine;

[NonParallelizable]
public class BoatsLeftAshoreTests
{
    const double At = 5000.0;
    const int Tps = 6;
    const string Shed = "the canoe shed";

    sealed class Beach : IBeach
    {
        public HomeVillagePlan plan;
        public SurfBed bed;

        public float Ground(Vector2 p) => plan.Ground(p);

        public float Offshore(Vector2 p) => bed.ShoreAt(p).offshore;

        public Vector2 Shoreward(Vector2 p) => bed.ShoreAt(p).shoreward;

        public bool Free(Vector2 p) => plan.huts.TrueForAll(h => h.Outside(p) >= BoatLeftAshore.Room);
    }

    static HomeVillageAlive alive;
    static RaisedIsland raised;
    static Beach beach;
    static bool madeWas;

    static string People(params string[] parts)
    {
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (!Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "Boat", "People"))) d = d.Parent;
        return Path.Combine(d.FullName, "unity", "Assets", "Boat", "People", Path.Combine(parts));
    }

    static HomeVillageAlive Village()
    {
        var rows = new PeopleRows(File.ReadAllText(People("people.txt")), File.ReadAllText(People("parts.txt")));
        var made = HomeVillageAlive.Of(IslandPlan.MakeHome(1), rows, PersonFrame.Read(File.ReadAllText(People("bodies.txt"))), 3);
        made.NightLaid();
        return made;
    }

    [OneTimeSetUp]
    public void Raised()
    {
        madeWas = HomeVillageLaid.Made;
        HomeVillageLaid.Made = true;
        SlowSun.Use(new SlowSun(SlowSun.Asked));
        PlanFacesFilled.Fill();
        alive = Village();
        raised = new RaisedIsland(IslandPlan.MakeHome(1), 1);
        foreach (var step in RaisingStep.ByMake) if (step is GroundStep) step.Make(raised);
        var (cells, ways) = ShoreField.Make(raised.heights, raised.n, raised.step, false);
        float side = raised.n * raised.step;
        beach = new Beach { plan = alive.plan, bed = new SurfBed { cells = new(cells), ways = new(ways), n = raised.n, step = raised.step, corner = new float2(raised.plan.centre.x - side * 0.5f, raised.plan.centre.y - side * 0.5f), present = true } };
    }

    [OneTimeTearDown]
    public void AsItWas()
    {
        SlowSun.Use(SlowSun.None);
        HomeVillageLaid.Made = madeWas;
    }

    static float Land(Vector2 p) => BeachPlants.GroundAt(raised.heights, raised.n, raised.step, raised.plan.half, p - raised.plan.centre);

    static BoatsLeftAshore Boats()
    {
        var rule = new BoatsLeftAshore(beach);
        foreach (var s in HomeVillageParts.Canoes(alive.plan)) rule.boats.Add(new BoatLeftAshore(s.name, s.hut, s.at, s.turn, s.lng));
        return rule;
    }

    static Vector2 Line(BoatLeftAshore b)
    {
        var p = b.home;
        for (int i = 0; i < 200 && beach.Offshore(p) < 0f; i++) p -= beach.Shoreward(p) * 0.5f;
        return p;
    }

    static (WaveGroup wave, SeaFlood flood) Great(StrikeRules r)
    {
        var line = Line(Boats().boats[0]);
        var back = beach.Shoreward(line);
        var aim = line - back * 70f;
        var wave = RogueWave.Of(new MeteorCast(line.x, line.y, aim.x, aim.y, (long)(At * Tps)), r, Tps);
        var shore = SeaLandfall.Ahead(Land, aim, back, 60f, 260f);
        Assert.That(shore, Is.Not.Null);
        return (wave, Flood(wave, shore.Value, aim, 95f));
    }

    static SeaFlood Flood(WaveGroup wave, Vector2 shore, Vector2 from, float radius)
    {
        var rise = new RingRise(wave);
        return SeaLandfall.Of(Land, shore, from, 4f, radius, (p, t) => (float)rise.HeightAt(p.x, p.y, t), At, At + 90.0, wave.RunsIn);
    }

    static StrikeRules Rules() => StrikeRules.FromJson(File.ReadAllText(People("..", "..", "StreamingAssets", "Chemistry", StrikeRules.FileName)));

    static BoatsLeftAshore After(SeaFlood flood, float frame)
    {
        var rule = Boats();
        rule.Comes(flood);
        for (double t = flood.Begins - 1.0; t < flood.Ends + 1.0; t += frame) rule.Water(t);
        return rule;
    }

    [Test]
    public void AGreatWaveLiftsTheCanoesTurnsThemAndLeavesThemWhereItEnds()
    {
        var (_, flood) = Great(Rules());
        var rule = After(flood, 0.02f);
        foreach (var h in alive.plan.huts.Where(h => h.name != Shed)) Assert.That(Enumerable.Range(0, 300).Max(k => flood.HeightAt(h.at, beach.Offshore(h.at), flood.peaks + k * 0.1 - 5.0)) + SeaFlood.Under(beach.Offshore(h.at)), Is.LessThan(h.floor), h.name + " stays dry");
        TestContext.Out?.WriteLine($"flood {flood.high:0.00} m at the line, peaks {flood.peaks - At:0.0} s after the cast");
        foreach (var b in rule.boats) TestContext.Out?.WriteLine($"{b.name}: line {beach.Offshore(b.home):0.0} m, ground {beach.Ground(b.home):0.00}, went {b.Went:0.0} m, lies {(b.At - b.home).magnitude:0.0} m off, turned {Mathf.DeltaAngle(b.homeTurn, b.Turn):0}");
        Assert.That(rule.boats.Count(b => b.Astray), Is.GreaterThanOrEqualTo(2));
        Assert.That(rule.boats.Where(b => b.Astray).Max(b => b.Went), Is.GreaterThan(2f));
        foreach (var b in rule.boats)
        {
            Assert.That(b.Afloat, Is.False, b.name);
            Assert.That((b.At - b.home).magnitude, Is.LessThan(40f), b.name);
            Assert.That(beach.Free(b.At), Is.True, b.name);
        }
    }

    [Test]
    public void TheWaveAloneIsNothingWhereTheCanoesLie()
    {
        var (_, flood) = Great(Rules());
        foreach (var b in Boats().boats) Assert.That(flood.HeightAt(b.home, beach.Offshore(b.home), flood.Begins), Is.Zero, b.name);
    }

    [Test]
    public void SmallSurfMovesNothing()
    {
        var line = Line(Boats().boats[0]);
        Assert.That(SeaFlood.HighOf(0.2f), Is.Zero);
        Assert.That(After(new SeaFlood(line, 70f, SeaFlood.HighOf(0.3f), At), 0.02f).Lifted, Is.Zero);
    }

    [Test]
    public void EveryMachineHasTheCanoesInTheSamePlace()
    {
        var (_, flood) = Great(Rules());
        BoatsLeftAshore a = After(flood, 0.013f), b = After(flood, 0.31f);
        for (int i = 0; i < a.boats.Count; i++)
        {
            Assert.That(a.boats[i].At, Is.EqualTo(b.boats[i].At));
            Assert.That(a.boats[i].Turn, Is.EqualTo(b.boats[i].Turn));
        }
    }

    [Test]
    public void SomebodyOfTheHousePullsEachBackWithoutALeap()
    {
        var (_, flood) = Great(Rules());
        var village = Village();
        var rule = Boats();
        rule.Comes(flood);
        rule.Water(flood.Ends + 1.0);
        int astray = rule.boats.Count(b => b.Astray);
        const float Frame = 0.1f;
        float t = village.SecondsAt(9.5f);
        double world = flood.Ends + 1.0;
        var was = rule.boats.ToDictionary(b => b, b => b.At);
        var walked = village.life.people.ToDictionary(p => p, p => village.life.Where(p, t).at);
        float fastest = 0f, leap = 0f;
        for (int k = 0; k < 20000 && !rule.Quiet; k++, t += Frame, world += Frame)
        {
            rule.Hands(village, t, world, b => HomeCast.GrownOf(b.house));
            foreach (var b in rule.boats)
            {
                fastest = Mathf.Max(fastest, (b.At - was[b]).magnitude / Frame);
                was[b] = b.At;
            }
            foreach (var p in rule.Pulls.Select(p => p.who))
            {
                var at = village.life.Where(p, t).at;
                float step = new Vector2(at.x - walked[p].x, at.z - walked[p].z).magnitude;
                if (step > 0.2f) TestContext.Out?.WriteLine($"  leap {p.name} {step:0.00} at {k * Frame:0.0} s, {p.StayAt(t - Frame)?.post?.place} {p.StayAt(t - Frame)?.Walks} to {p.StayAt(t)?.Walks} {p.StayAt(t)?.backward}");
                leap = Mathf.Max(leap, k == 0 ? 0f : (new Vector2(at.x - walked[p].x, at.z - walked[p].z)).magnitude);
            }
            foreach (var p in village.life.people) walked[p] = village.life.Where(p, t).at;
        }
        TestContext.Out?.WriteLine($"{astray} astray, all home after {world - flood.Ends:0} s, the fastest {fastest:0.00} m/s, the longest step of who pulls {leap:0.00} m in a tenth of a second");
        Assert.That(astray, Is.GreaterThan(0));
        Assert.That(rule.boats.Exists(b => b.Astray), Is.False);
        Assert.That(fastest, Is.LessThan(BoatPull.Pace + 0.05f));
        Assert.That(leap, Is.LessThan(0.5f));
    }

    [Test]
    public void NobodyAsleepIsCalled()
    {
        var (_, flood) = Great(Rules());
        var village = Village();
        var rule = Boats();
        rule.Comes(flood);
        rule.Water(flood.Ends + 1.0);
        float t = village.SecondsAt(2f);
        rule.Hands(village, t, flood.Ends + 100.0, b => HomeCast.GrownOf(b.house));
        foreach (var p in rule.Pulls) Assert.That(p.who.StayAt(t).post is { abed: true }, Is.False);
    }

    [Test]
    public void TheSeaIsDrawnAsHighAsTheCanoesFindIt()
    {
        string drawn = File.ReadAllText(People("..", "Scripts", "Sea", "Shaders", "SeaFlood.hlsl"));
        string N(float v) => v.ToString("0.0##", System.Globalization.CultureInfo.InvariantCulture);
        foreach (string says in new[] { $"1.0 + since / {N(SeaFlood.Rise)}", $"1.0 - since / {N(SeaFlood.Falls)}", $"inland / {N(SeaFlood.Runs)}", $"off / {N(SeaFlood.Along)}", $"{N(SeaFlood.Loses)} * inland, 0.0) - share * _SeaFloodSince.y", $"smoothstep(0.0, {N(SeaFlood.Offshore)}, offshore)", $"_SeaFlood.z * {N(SeaFlood.Inner)}" })
            Assert.That(drawn, Does.Contain(says));
    }

    [Test]
    public void TheSeaDrawsBackAsTheWaveIsCalledAndComesBackWithIt()
    {
        var (_, flood) = Great(Rules());
        Vector2 line = flood.at;
        float Sea(double since) => flood.HeightAt(line, 0f, At + since);
        Assert.That(Sea(0.0), Is.Zero);
        Assert.That(Sea(2.0), Is.LessThan(-0.2f), "two seconds after the cast");
        for (double t = SeaFlood.DrawsOver; At + t < flood.Rises - SeaFlood.Returns; t += 0.5) Assert.That(Sea(t), Is.EqualTo(-SeaFlood.DrawsMost).Within(0.01f));
        Assert.That(flood.HeightAt(line, 0f, flood.peaks), Is.EqualTo(flood.high).Within(0.05f));
        for (double t = 0.0; At + t < flood.Ends; t += 0.05) Assert.That(Mathf.Abs(Sea(t + 0.05) - Sea(t)), Is.LessThan(0.2f), "no jump");
        Assert.That(flood.HeightAt(line, SeaFlood.Offshore, At + 10.0), Is.Zero, "the open sea stays");
    }
}
