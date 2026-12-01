// A meteor's strike past the chemistry cells (D41, the user: a meteor into the ocean, from a boat, onto a boat from the land or from another boat): where a cast lands and what it does there, on the piece's own meteor and the game's strikes.json, against a host faked here (an isle of 64 by 64 chemistry cells west of x = 0, the sea elsewhere, boats as grids of 25 cm patches sailing straight), without Unity.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using Chem;
using NUnit.Framework;
using CellWorld = Chem.World;

public class MeteorStrikeTests
{
    public const string RingGolden = "9151b4a2";
    const double IsleWest = -96, IsleSouth = -48;

    sealed class Hull : IStruckBoat
    {
        public int Id { get; set; }
        public double X, Z, Length, Beam, SpeedX, SpeedZ;
        public double Deck = 0.5, Spacing = 0.25;
        public int TicksPerSecond = 6;

        int Columns => (int)Math.Round(Length / Spacing);
        int Rows => (int)Math.Round(Beam / Spacing);

        public int PatchCount => Columns * Rows;

        (double x, double z) MiddleAt(long tick) => (X + SpeedX * tick / TicksPerSecond, Z + SpeedZ * tick / TicksPerSecond);

        public bool Holds(double x, double z, long tick)
        {
            var (mx, mz) = MiddleAt(tick);
            return Math.Abs(x - mx) <= Length / 2 && Math.Abs(z - mz) <= Beam / 2;
        }

        public (double x, double y, double z) PatchAt(int patch, long tick)
        {
            var (mx, mz) = MiddleAt(tick);
            int c = patch % Columns, r = patch / Columns;
            return (mx - Length / 2 + (c + 0.5) * Spacing, Deck, mz - Beam / 2 + (r + 0.5) * Spacing);
        }

        public double DeckAt(double x, double z, long tick) => Deck;

        public bool Sheltered(int patch) => false;

        public string MaterialOf(int patch) => "plank";
    }

    sealed class Host : IStrikeTargets
    {
        public readonly List<IStruckBoat> boats = new List<IStruckBoat>();

        public IReadOnlyList<IStruckBoat> Boats => boats;

        public double SurfaceAt(double x, double z) => 0;

        public StrikeGround GroundAt(double x, double z)
        {
            if (x < IsleWest || x >= 0 || z < IsleSouth || z >= -IsleSouth) return StrikeGround.Sea;
            return StrikeGround.Cells((int)Math.Floor((x - IsleWest) / 1.5), (int)Math.Floor((z - IsleSouth) / 1.5));
        }
    }

    static StrikeRules rules;

    static StrikeRules Rules()
    {
        if (rules != null) return rules;
        rules = StrikeRules.FromJson(File.ReadAllText(Path.Combine(ChemistryTests.RulesFolder(), StrikeRules.FileName)));
        return rules;
    }

    static StrikeSpell Meteor()
    {
        var chem = ChemistryTests.TheRules();
        var s = chem.Spell(chem.Sim.Weather.MeteorSpell);
        return new StrikeSpell(s.Id, s.Radius, s.Power, s.Push, chem.Sim.Weather.MeteorFallTicks, chem.Sim.TicksPerSecond);
    }

    static Hull Canoe(int id, double x, double z, double speedX = 0, double speedZ = 0) =>
        new Hull { Id = id, X = x, Z = z, Length = 6, Beam = 1.5, SpeedX = speedX, SpeedZ = speedZ };

    static MeteorStrike Strike(Host host, double fromX, double fromZ, double aimX, double aimZ, long tick = 0) =>
        MeteorStrike.Resolve(new MeteorCast(fromX, fromZ, aimX, aimZ, tick), Meteor(), Rules(), host);

    static void Print(string what, MeteorStrike s) =>
        TestContext.Out?.WriteLine($"{what}: on {s.On}{(s.On == StrikeOn.Boat ? " " + s.Boat : "")} at ({s.X:0.##}, {s.Z:0.##}) tick {s.LandsAt}{(s.Short ? ", short" : "")}; boats in the burst: {string.Join(", ", s.Boats.Select(b => $"{b.Boat} ({b.Heat.Count} patches, {b.Heat.Max(h => h.Heat):0} to {b.Heat.Min(h => h.Heat):0} heat, a blow of {b.Blow.Size:0} N s)"))}");

    [Test, Category("Smoke")]
    public void TheStrikeRulesLoadFromTheirFileAndAreChecked()
    {
        var r = Rules();
        Assert.That(StrikeRules.Names.Count(), Is.EqualTo(70), "the meteor's 18, the rogue's 20, the lightning's 9, the iceberg's 22 and the tearing's radius");
        Assert.That(r.CellMetres, Is.EqualTo(ChemistryTests.CellMetres));
        Assert.That(r.PatchHeatPerCoreHeat, Is.EqualTo(ChemistryTests.HeatUnit), "the patches take the core's heat 1 as 10 of theirs a second, as the materials' rows do");
        string text = File.ReadAllText(Path.Combine(ChemistryTests.RulesFolder(), StrikeRules.FileName));
        Assert.Throws<FormatException>(() => StrikeRules.FromJson(text.Replace("\"reach\": 120,", "")), "a number missing");
        Assert.Throws<FormatException>(() => StrikeRules.FromJson(text.Replace("\"reach\": 120,", "\"reach\": 120, \"range\": 4,")), "a number the strike does not know");
        Assert.Throws<FormatException>(() => StrikeRules.FromJson(text.Replace("\"edgeShare\": 0.15", "\"edgeShare\": 1.5")), "a share past 1");
        Assert.Throws<FormatException>(() => StrikeRules.FromJson(text.Replace("\"reach\": 120,", "\"reach\": [120],")), "not a number");
        Assert.That((r.TearRadius, r.TearRadiusOf("plank"), r.TearRadiusOf("canvas"), r.TearRadiusOf("mast timber")), Is.EqualTo((1.5, 1.5, 0.0, 0.0)), "a material the tearing does not name is never torn");
        Assert.That(r.TearRadiusOf("tarred plank"), Is.EqualTo(1.2).Within(1e-12), "her tarred hull planks tear at 0.8 of it");
        Assert.Throws<FormatException>(() => StrikeRules.FromJson(text.Replace("\"plank\": 1,", "\"plank\": 1.5,")), "a material's share past 1");
    }

    [Test]
    public void TheMeteorsNumbersAreTheSpellsInTheChemistryRules()
    {
        var m = Meteor();
        Assert.That((m.Id, m.Radius, m.Power, m.Push, m.FallTicks, m.TicksPerSecond), Is.EqualTo(("meteor", 4, 3, 4, 11, 6)));
        Assert.That(MeteorStrike.BurstRadiusOf(m, 1, Rules()), Is.EqualTo(6.75), "the core's burst is 9 by 9 cells: 4.5 cells of 1.5 m from its middle to its side");
        Assert.That(MeteorStrike.BurstRadiusOf(m, 2, Rules()), Is.EqualTo(8.25), "held, a cell wider, as the core's burst grows");
    }

    [Test]
    public void AMeteorCastFromTheLandIntoTheOceanSplashesSteamsAndSendsARingWave()
    {
        var host = new Host();
        var s = Strike(host, -10, 0, 30, 5, 120);
        Print("from the isle into the sea", s);
        Assert.That(s.On, Is.EqualTo(StrikeOn.Sea));
        Assert.That((s.X, s.Z, s.LandsAt, s.Short), Is.EqualTo((30.0, 5.0, 131L, false)), "where it was aimed, the spell's 11 ticks of fall after the cast");
        Assert.That((s.Splash.X, s.Splash.Z, s.Splash.Tick, s.Splash.Radius, s.Splash.Height, s.Splash.Ticks), Is.EqualTo((30.0, 5.0, 131L, 6.75, 8.0, 15L)));
        Assert.That((s.Steam.X, s.Steam.Z, s.Steam.Tick, s.Steam.Radius, s.Steam.Amount, s.Steam.LifeTicks), Is.EqualTo((30.0, 5.0, 131L, 6.75, 162.0, 120L)), "81 cells' worth of the core's steam at level 2, for 20 s");
        Assert.That((s.Wave.X, s.Wave.Z, s.Wave.StartTick, s.Wave.StartRadius, s.Wave.Height, s.Wave.Length), Is.EqualTo((30.0, 5.0, 131L, 6.75, 1.2, 12.0)));
        Assert.That(s.Boats, Is.Empty);
        Assert.That(s.Cells.Spell, Is.Null, "nothing for the cells");
    }

    [Test]
    public void AMeteorCastFromAMovingBoatLandsWhereItWasAimedInTheWorld()
    {
        var host = new Host();
        var own = Canoe(1, 40, 20, speedX: 3);
        host.boats.Add(own);
        var s = Strike(host, 40, 20, 40, -20);
        Print("from a boat sailing east at 3 m/s, aimed 40 m south", s);
        Assert.That(s.On, Is.EqualTo(StrikeOn.Sea));
        Assert.That((s.X, s.Z), Is.EqualTo((40.0, -20.0)), "the aim is fixed in the world: the deck's 5.5 m east in the fall does not carry it");
        Assert.That(s.Boats, Is.Empty, "her own boat is far outside the burst");
        Assert.That(s.Wave, Is.Not.Null);
        var ashore = Strike(host, 40, 20, -10, 10);
        Print("from the same boat onto the isle", ashore);
        Assert.That(ashore.On, Is.EqualTo(StrikeOn.Cells));
        Assert.That((ashore.Cells.X, ashore.Cells.Y), Is.EqualTo((57, 38)));
        Assert.That(ashore.Wave, Is.Null);
    }

    [Test]
    public void AMeteorCastFromTheLandOntoABoatHeatsHerPatchesAndStrikesABlow()
    {
        var host = new Host();
        var canoe = Canoe(7, 20, 0, speedZ: 1.2);
        host.boats.Add(canoe);
        var lands = Meteor().FallTicks;
        var middle = (x: 20.0, z: 1.2 * lands / 6.0);
        var s = Strike(host, -20, 0, middle.x, middle.z);
        Print("from the isle onto a canoe", s);
        Assert.That(s.On, Is.EqualTo(StrikeOn.Boat));
        Assert.That(s.Boat, Is.EqualTo(7));
        Assert.That((s.Wave.X, s.Wave.Z, s.Wave.StartTick, s.Wave.StartRadius), Is.EqualTo((s.X, s.Z, s.LandsAt, 6.75)), "a smaller ring from where she was struck (the user, 2026-11-29: \"Smaller ring too\")");
        Assert.That(s.Wave.Height, Is.EqualTo(Rules().WaveBoatShare * Rules().WaveHeight).And.EqualTo(0.6), "half a sea hit's");
        Assert.That(s.Wave.EndTick - s.Wave.StartTick, Is.LessThan(Strike(new Host(), -20, 0, 30, 0).Wave.EndTick - 11), "and over sooner");
        var hit = s.Boats.Single();
        Assert.That(hit.Boat, Is.EqualTo(7));
        Assert.That(hit.Heat.Count, Is.EqualTo(canoe.PatchCount), "a 6 m canoe lies inside a 6.75 m burst at its middle");
        Assert.That(hit.Heat.Max(h => h.Heat), Is.EqualTo(600).Within(15), "the middle (its nearest patch 18 cm off): power 3 for 20 s, at the patches' 10 to the core's 1");
        Assert.That(hit.Blow.Y, Is.LessThan(-0.95 * hit.Blow.Size), "from above, at her middle: down through her");
        Assert.That(hit.Blow.Size, Is.EqualTo(2000).Within(50), "push 4 at 500 N s each, from the middle");
    }

    [Test]
    public void AMeteorCastFromOneBoatOntoAnotherStrikesTheOtherAlone()
    {
        var host = new Host();
        var own = Canoe(1, 10, 10, speedX: 2);
        var other = Canoe(2, 10, -20, speedX: -2);
        host.boats.Add(own);
        host.boats.Add(other);
        int lands = Meteor().FallTicks;
        var at = (x: 10 - 2.0 * lands / 6, z: -20.0);
        var s = Strike(host, 10, 10, at.x + 1, at.z);
        Print("from one canoe onto another, both sailing", s);
        Assert.That(s.On, Is.EqualTo(StrikeOn.Boat));
        Assert.That(s.Boat, Is.EqualTo(2));
        Assert.That(s.Boats.Select(b => b.Boat), Is.EqualTo(new[] { 2 }));
        var missed = Strike(host, 10, 10, 10, -20);
        Print("aimed where she was at the cast", missed);
        Assert.That(missed.On, Is.EqualTo(StrikeOn.Sea), "she sailed 3.7 m on in the fall, off the point: a near miss");
        Assert.That(missed.Boats.Select(b => b.Boat), Is.EqualTo(new[] { 2 }), "but inside the burst: her near end takes its heat and a blow");
        Assert.That(missed.Boats[0].Blow.Y, Is.GreaterThan(-missed.Boats[0].Blow.Size), "from the side as well as above");
    }

    [Test]
    public void AMeteorThatFallsShortOfAnAimHitsTheCastersOwnBoat()
    {
        var host = new Host();
        var own = Canoe(1, 0, 30, speedX: 4);
        host.boats.Add(own);
        var s = Strike(host, 2, 30, 8, 30);
        Print("aimed 6 m ahead of a canoe sailing at 4 m/s", s);
        Assert.That(s.On, Is.EqualTo(StrikeOn.Boat), "she sails 7.3 m in the 1.83 s fall: the rock falls short onto her own deck");
        Assert.That(s.Boat, Is.EqualTo(1));
        Assert.That(s.Boats.Single().Boat, Is.EqualTo(1));
        var far = Strike(host, 2, 30, 102, 30);
        Print("aimed 100 m off, inside the 120 m reach", far);
        Assert.That(far.Short, Is.False);
        Assert.That((far.X, far.Z), Is.EqualTo((102.0, 30.0)), "where it was aimed (the user, 2026-11-29: a longer reach)");
        var past = Strike(host, 2, 30, 152, 30);
        Print("aimed 150 m off, past the 120 m reach", past);
        Assert.That(past.Short, Is.True);
        Assert.That((past.X, past.Z), Is.EqualTo((122.0, 30.0)), "at the reach along the line to the aim");
        Assert.That(past.On, Is.EqualTo(StrikeOn.Sea));
    }

    [Test]
    public void AStrikeOnTheCellsIsTheCoresOwnMeteorCastAndDrawsNothing()
    {
        var host = new Host();
        host.boats.Add(Canoe(1, 5, 5));
        var s = Strike(host, 5, 5, -48, 0, 6);
        Print("from a boat onto the isle's middle", s);
        Assert.That(s.On, Is.EqualTo(StrikeOn.Cells));
        Assert.That((s.Cells.Spell, s.Cells.X, s.Cells.Y, s.Cells.Dir, s.Cells.Charge, s.Cells.Tick), Is.EqualTo(("meteor", 32, 32, 0, 1, 17L)));
        var handed = new CellWorld(ChemistryTests.TheRules(), 64, 64, ChemistryTests.Seed, "grass");
        var direct = new CellWorld(ChemistryTests.TheRules(), 64, 64, ChemistryTests.Seed, "grass");
        for (long t = 0; t < 600; t++)
        {
            if (t == s.Cells.Tick)
            {
                handed.Cast(new CastCommand(s.Cells.Spell, s.Cells.X, s.Cells.Y, s.Cells.Dir, s.Cells.Charge));
                direct.Cast("meteor", 32, 32, 0);
            }
            handed.Step();
            direct.Step();
        }
        TestContext.Out?.WriteLine($"the core's meteor at tick 17, 600 ticks on: handed {handed.CellHash()}, cast {direct.CellHash()}, rng {handed.RngState}");
        Assert.That(handed.CellHash(), Is.EqualTo(direct.CellHash()));
        Assert.That(handed.CellHash(), Is.Not.EqualTo(new CellWorld(ChemistryTests.TheRules(), 64, 64, ChemistryTests.Seed, "grass").CellHash()));
        Assert.That(handed.RngState, Is.EqualTo(ChemistryTests.Seed), "the dice' stream untouched (D2, D23)");
    }

    static MeteorStrike[] EveryCase()
    {
        var host = new Host();
        host.boats.Add(Canoe(1, 10, 10, speedX: 2));
        host.boats.Add(Canoe(2, 10, -20, speedX: -2));
        return new[] { Strike(host, -20, 0, 30, 30), Strike(host, 10, 10, 30, 30), Strike(host, -20, 0, 6.5, -20), Strike(host, 10, 10, 6.5, -20), Strike(host, 10, 10, 12, 10), Strike(host, 10, 10, -48, 0) };
    }

    static string Said(MeteorStrike[] all) =>
        string.Join("|", all.Select(s => $"{s.On} {s.Boat} {s.X:R} {s.Z:R} {s.LandsAt} {s.Wave?.EndTick} {string.Join(",", s.Boats.Select(b => $"{b.Boat}:{b.Heat.Sum(h => h.Heat):R}:{b.Blow.X:R}:{b.Blow.Y:R}:{b.Blow.Z:R}"))}"));

    [Test]
    public void NoCaseDrawsFromTheDiceAndEachResolvesTheSameTwice()
    {
        var all = EveryCase();
        string once = Said(all), again = Said(EveryCase());
        var world = new CellWorld(ChemistryTests.TheRules(), 64, 64, ChemistryTests.Seed, "grass");
        var cells = all.Single(s => s.On == StrikeOn.Cells).Cells;
        for (long t = 0; t < 600; t++)
        {
            if (t == cells.Tick) world.Cast(new CastCommand(cells.Spell, cells.X, cells.Y, cells.Dir, cells.Charge));
            world.Step();
        }
        TestContext.Out?.WriteLine(once.Replace("|", "\n") + $"\nthe isle 600 ticks on: rng {world.RngState}");
        Assert.That(again, Is.EqualTo(once));
        Assert.That(all.Select(s => s.On), Is.EqualTo(new[] { StrikeOn.Sea, StrikeOn.Sea, StrikeOn.Boat, StrikeOn.Boat, StrikeOn.Boat, StrikeOn.Cells }));
        Assert.That(world.RngState, Is.EqualTo(ChemistryTests.Seed), "the dice' stream untouched (D2, D23)");
    }

    [Test]
    public void ThePatchHeatFallsFromTheBurstsMiddleToItsEdge()
    {
        var host = new Host();
        var middle = Canoe(1, 30, 0);
        var edge = new Hull { Id = 2, X = 30 + 6.75 - 0.5, Z = 0, Length = 1, Beam = 6 };
        host.boats.Add(middle);
        host.boats.Add(edge);
        var s = Strike(host, -10, 0, 30, 0);
        Print("a canoe under the middle, a raft at the edge", s);
        var r = s.BurstRadius;
        var atMiddle = s.Boats.Single(b => b.Boat == 1).Heat;
        var atEdge = s.Boats.Single(b => b.Boat == 2).Heat;
        foreach (var h in atMiddle.Concat(atEdge)) Assert.That(h.Heat, Is.EqualTo(600 * (1 - 0.85 * h.Distance / r)).Within(1e-9));
        double hottest = atMiddle.Max(h => h.Heat), edgeHeat = atEdge.Min(h => h.Heat);
        TestContext.Out?.WriteLine($"heat at the middle {hottest:0.0} (patch {atMiddle.Min(h => h.Distance):0.000} m off), at the edge {edgeHeat:0.0} ({atEdge.Max(h => h.Distance):0.00} m off); catch heats: {string.Join(", ", ChemistryTests.FromPatches.Select(m => $"{m.Patch} {m.CatchHeat}"))}");
        Assert.That(hottest, Is.GreaterThan(580));
        Assert.That(edgeHeat, Is.InRange(90, 100));
        foreach (var m in ChemistryTests.FromPatches) Assert.That(hottest, Is.GreaterThan(m.CatchHeat), m.Patch + " catches at the middle");
        Assert.That(edgeHeat, Is.LessThan(ChemistryTests.FromPatches.Single(m => m.Patch == "plank").CatchHeat), "at the edge a plank only smokes");
        Assert.That(edgeHeat, Is.GreaterThan(ChemistryTests.FromPatches.Single(m => m.Patch == "canvas").CatchHeat), "but canvas catches");
        Assert.That(atEdge.Count, Is.LessThan(edge.PatchCount), "the patches past the edge take nothing");
        var blowEdge = s.Boats.Single(b => b.Boat == 2).Blow;
        Assert.That(blowEdge.X, Is.GreaterThan(0.8 * blowEdge.Size), "at the edge the blow is outward");
        Assert.That(blowEdge.Size, Is.LessThan(0.4 * s.Boats.Single(b => b.Boat == 1).Blow.Size));
    }

    static WaveGroup Ring() => Strike(new Host(), -10, 0, 30, 0, 60).Wave;

    [Test]
    public void TheRingRunsAtTheDeepWaterSpeedsForItsLength()
    {
        var w = Ring();
        TestContext.Out?.WriteLine($"a {w.Length} m ring: crests {w.PhaseSpeed:0.000} m/s, the ring {w.GroupSpeed:0.000} m/s ({w.GroupSpeed / 6:0.0000} m a tick), a period of {w.Period:0.000} s; {w.RingWidth} m wide; over at tick {w.EndTick} ({(w.EndTick - w.StartTick) / 6.0:0.0} s), {w.ReachAt(w.EndTick):0} m out");
        Assert.That(w.PhaseSpeed, Is.EqualTo(Math.Sqrt(9.81 * 12 / (2 * Math.PI))).Within(1e-12));
        Assert.That(w.PhaseSpeed, Is.EqualTo(4.33).Within(0.005));
        Assert.That(w.GroupSpeed, Is.EqualTo(w.PhaseSpeed / 2));
        Assert.That(w.Period, Is.EqualTo(2.77).Within(0.005));
        foreach (var turn in new[] { 0u, 1u << 28, 1u << 30, 3u << 29, 1u << 31, 0xFFFFFFFFu, 123456789u })
            Assert.That(WaveGroup.Cos(turn) / (double)(1 << 30), Is.EqualTo(Math.Cos(turn / 4294967296.0 * 2 * Math.PI)).Within(1e-7), "cos in whole numbers");
        foreach (var x in new[] { 0.0, 0.3, 1, 2.5, 7 })
            Assert.That(WaveGroup.ExpDown((long)(x * (1 << 30))) / (double)(1 << 30), Is.EqualTo(Math.Exp(-x)).Within(1e-7), "e to the minus x in whole numbers");
    }

    static (long tick, double height) Highest(WaveGroup w, double x, double z, long from, long to)
    {
        (long, double) best = (from, 0);
        for (long t = from; t <= to; t++)
        {
            double h = Math.Abs(w.HeightAt(x, z, t));
            if (h > best.Item2) best = (t, h);
        }
        return best;
    }

    [Test]
    public void TheRingReachesABoatAtTheTickItsSpeedSays()
    {
        var w = Ring();
        var boat = (x: 30.0 + 40, z: 0.0);
        long arrives = w.ArrivesAt(40);
        double seconds = (40 - 6.75 - 9) / w.GroupSpeed;
        TestContext.Out?.WriteLine($"a boat 40 m off: the ring's front at tick {arrives} ({(arrives - w.StartTick) / 6.0:0.00} s after it lands; (40 - 6.75 - 9) m at {w.GroupSpeed:0.000} m/s is {seconds:0.00} s)");
        Assert.That(arrives - w.StartTick, Is.EqualTo((long)Math.Ceiling(seconds * 6)).Within(1));
        for (long t = w.StartTick - 30; t < arrives; t++) Assert.That(w.HeightAt(boat.x, boat.z, t), Is.EqualTo(0), "still at tick " + t);
        var (peak, height) = Highest(w, boat.x, boat.z, arrives, arrives + 120);
        long middle = w.StartTick + (long)Math.Round((40 - 6.75) / w.GroupSpeed * 6);
        TestContext.Out?.WriteLine($"its highest there {height:0.000} m at tick {peak}; the ring's middle passes at {middle}");
        Assert.That(height, Is.GreaterThan(0.2));
        Assert.That(peak, Is.EqualTo(middle).Within(10), "the ring's middle, give or take half a period");
        Assert.That(w.HeightAt(boat.x, boat.z, arrives + 25), Is.Not.EqualTo(0), "the ring 18 m wide takes 8.3 s to go by");
        Assert.That(w.HeightAt(boat.x, boat.z, arrives + 200), Is.EqualTo(0), "it has gone by");
    }

    [Test]
    public void TheRingFadesWithDistance()
    {
        var w = Ring();
        var heights = new[] { 10.0, 20, 40, 60, 100 }.Select(d => (d, h: Highest(w, 30 + d, 0, w.StartTick, w.StartTick + 400).height)).ToArray();
        TestContext.Out?.WriteLine("highest crest by distance: " + string.Join(", ", heights.Select(p => $"{p.d} m {p.h:0.000} m")));
        for (int i = 1; i < heights.Length; i++) Assert.That(heights[i].h, Is.LessThan(heights[i - 1].h));
        double want = Math.Sqrt(20.0 / 60.0) * Math.Exp(-(60 - 20) / w.GroupSpeed / w.FadeSeconds);
        Assert.That(heights[3].h / heights[1].h, Is.EqualTo(want).Within(0.08), "spread round a wider ring and faded by its time");
        Assert.That(heights[0].h, Is.LessThan(w.Height));
        Assert.That(Highest(w, 30, 40, w.StartTick, w.StartTick + 400).height, Is.EqualTo(heights.Single(p => p.d == 40).h), "round: the same 40 m north as 40 m east");
    }

    static string RingHash(WaveGroup w)
    {
        uint hash = 2166136261;
        for (long t = w.StartTick; t < w.StartTick + 240; t += 7)
            for (int i = -6; i <= 6; i++)
                for (int j = -6; j <= 6; j++)
                {
                    long um = w.HeightUmAt(w.X + i * 6.3, w.Z + j * 5.1, t + 0.5);
                    for (int b = 0; b < 8; b++)
                    {
                        hash ^= (byte)(um >> (8 * b));
                        hash *= 16777619;
                    }
                }
        return hash.ToString("x8");
    }

    [Test]
    public void TheRingGivesTheSameHeightsTwiceAndOnAnotherThread()
    {
        string first = RingHash(Ring()), second = RingHash(Ring()), other = null;
        var thread = new Thread(() => other = RingHash(Ring()));
        thread.Start();
        thread.Join();
        TestContext.Out?.WriteLine($"the ring's heights, 13 by 13 places by 35 times over 40 s: {first}");
        Assert.That(second, Is.EqualTo(first));
        Assert.That(other, Is.EqualTo(first));
        Assert.That(first, Is.EqualTo(RingGolden));
    }
}
