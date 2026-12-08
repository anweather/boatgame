// A meteor cast in play (D41, the module meteor): its numbers read from the chemistry rules without the piece, held to the piece's own reading; the rock's fall; the aim where the look meets the sea or the ground; the ring wave as water added to the sea, its drawn numbers against its felt height; a cast held until its landing tick and resolved then, a boat's harm counted where she has no patches (StrikeTally), laid on her patches where she has them (MeteorHolesTests).
using System;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;

public class MeteorPlayTests
{
    sealed class Deck : IStruckBoat
    {
        public int Id { get; set; }
        public double X, Z;

        public bool Holds(double x, double z, long tick) => Math.Abs(x - X) <= 2 && Math.Abs(z - Z) <= 1.2;

        public int PatchCount => 8;

        public (double x, double y, double z) PatchAt(int patch, long tick) => (X - 1.75 + (patch % 4) * 1.0, 0.5, Z - 0.5 + (patch / 4) * 1.0);

        public double DeckAt(double x, double z, long tick) => 0.5;

        public bool Sheltered(int patch) => false;

        public string MaterialOf(int patch) => "plank";
    }

    sealed class Waters : IStrikeTargets
    {
        public readonly List<IStruckBoat> boats = new List<IStruckBoat>();

        public IReadOnlyList<IStruckBoat> Boats => boats;

        public double SurfaceAt(double x, double z) => 0;

        public StrikeGround GroundAt(double x, double z) => x < -100 ? StrikeGround.Cells((int)Math.Floor(x / 1.5), (int)Math.Floor(z / 1.5)) : StrikeGround.Sea;
    }

    static string Folder => ChemistryTests.RulesFolder();

    static StrikeSpell Spell() => MeteorSpell.FromRules(File.ReadAllText(Path.Combine(Folder, MeteorSpell.SpellsFile)), File.ReadAllText(Path.Combine(Folder, MeteorSpell.SimFile)));

    static StrikeRules Rules() => StrikeRules.FromJson(File.ReadAllText(Path.Combine(Folder, StrikeRules.FileName)));

    [Test, Category("Smoke")]
    public void TheMeteorsNumbersReadWithoutThePieceAreThePiecesOwn()
    {
        var chem = ChemistryTests.TheRules();
        var piece = chem.Spell(chem.Sim.Weather.MeteorSpell);
        var read = Spell();
        Assert.That((read.Id, read.Radius, read.Power, read.Push, read.FallTicks, read.TicksPerSecond),
            Is.EqualTo((piece.Id, piece.Radius, piece.Power, piece.Push, chem.Sim.Weather.MeteorFallTicks, chem.Sim.TicksPerSecond)));
        Assert.That(read.Radius, Is.EqualTo(4), "the spell's own radius, not its crater's (2)");
    }

    [Test]
    public void TheRockFallsFromHighBeyondThePointOntoItInTheSpellsFall()
    {
        var spell = Spell();
        var cast = new MeteorCast(0, 0, 30, 40, 600);
        var fall = new MeteorFall(cast, 30, 0.2, 40, spell);
        Assert.That(fall.LandsAt - fall.CastTick, Is.EqualTo(11));
        Assert.That(fall.Seconds, Is.EqualTo(11.0 / 6.0).Within(1e-12));
        var top = fall.At(600);
        Assert.That(top.y, Is.EqualTo(MeteorFall.High + 0.2).Within(1e-9));
        Assert.That(Math.Sqrt((top.x - 30) * (top.x - 30) + (top.z - 40) * (top.z - 40)), Is.EqualTo(MeteorFall.Beyond).Within(1e-9));
        Assert.That(top.x, Is.GreaterThan(30), "from beyond the point, away from the caster, so she sees it come");
        Assert.That(fall.At(611), Is.EqualTo((30.0, 0.2, 40.0)));
        Assert.That(fall.At(700), Is.EqualTo((30.0, 0.2, 40.0)), "it stays where it landed");
        Assert.That(fall.Falling(605) && !fall.Falling(611) && !fall.Falling(599), Is.True);
        Assert.That(fall.At(605.5).y, Is.EqualTo(0.2 + MeteorFall.High / 2).Within(1e-9));
        Assert.That(fall.Speed, Is.GreaterThan(100), "a fast rock, its fall seen for under two seconds");
    }

    [Test]
    public void TheAimIsWhereTheLookMeetsTheSeaOrNearerGround()
    {
        double Flat(double x, double z) => 0.0;
        double down = 10 * Math.PI / 180;
        var look = (Math.Cos(down), -Math.Sin(down), 0.0);
        Assert.That(MeteorAim.Point((0, 2, 0), look, Flat, double.NaN, out var p, out bool ground), Is.True);
        Assert.That(p.x, Is.EqualTo(2 / Math.Tan(down)).Within(0.02));
        Assert.That(p.y, Is.EqualTo(0).Within(0.01));
        Assert.That(ground, Is.False);
        Assert.That(MeteorAim.Point((0, 2, 0), look, Flat, 5.0, out var g, out ground), Is.True);
        Assert.That(ground, Is.True, "a deck or a rock nearer than the sea is aimed at");
        Assert.That(g.x, Is.EqualTo(5 * Math.Cos(down)).Within(1e-9));
        Assert.That(MeteorAim.Point((0, 2, 0), (1, 0.2, 0), Flat, double.NaN, out _, out _), Is.False, "a look at the sky aims at nothing");
        double Swell(double x, double z) => 1.5 * Math.Sin(x / 6.0);
        Assert.That(MeteorAim.Point((0, 3, 0), (1, -0.05, 0), Swell, double.NaN, out var s, out _), Is.True);
        Assert.That(s.y - Swell(s.x, s.z), Is.EqualTo(0).Within(0.01), "on the surface, not the level");
        Assert.That(s.x, Is.LessThan(3 / 0.05), "it meets a crest before the level");
    }

    [Test]
    public void TheAimAsksTheSeaManyStepsAtOnceAndOneAtATimeOnlyForTheLastCentimetres()
    {
        double Swell(double x, double z) => 0.8 * Math.Sin(x / 7.0) + 0.3 * Math.Sin(z / 3.0);
        foreach (double far in new[] { 20.0, 60.0, 100.0, 250.0, 390.0 })
        {
            var look = (far, -2.5, 6.0);
            int one = 0, batches = 0;
            bool walked = MeteorAim.Point((0, 2.5, 0), look, Swell, double.NaN, out var slow, out _);
            bool batched = MeteorAim.Point((0, 2.5, 0), look, (x, z) => { one++; return Swell(x, z); }, (xs, zs, n, into) =>
            {
                batches++;
                for (int i = 0; i < n; i++) into[i] = Swell(xs[i], zs[i]);
            }, double.NaN, out var fast, out _);
            Assert.That(batched, Is.EqualTo(walked));
            Assert.That(fast, Is.EqualTo(slow), $"looking {far} m off");
            Assert.That(one, Is.LessThanOrEqualTo(10), "one at a time only for the centimetres");
            Assert.That(batches, Is.LessThanOrEqualTo(4), "the steps a batch at a time");
        }
        int sky = 0;
        Assert.That(MeteorAim.Point((0, 2.5, 0), (1, 0.02, 0), Swell, (xs, zs, n, into) =>
        {
            sky += n;
            for (int i = 0; i < n; i++) into[i] = Swell(xs[i], zs[i]);
        }, double.NaN, out _, out _), Is.False);
        Assert.That(sky, Is.EqualTo(MeteorAim.MostSteps - 1), "a look over the horizon walks every step to the farthest");
    }

    [Test]
    public void TheRingInTheSeaIsTheRingWavesOwnAndItsDrawnNumbersMatchIt()
    {
        var rules = Rules();
        var strike = MeteorStrike.Resolve(new MeteorCast(0, 0, 40, 0, 600), Spell(), rules, new Waters());
        var rise = new RingRise(strike.Wave);
        double world = (strike.LandsAt + 30) / 6.0;
        double worst = 0;
        int counted = 0;
        for (double r = 0; r < 60; r += 0.37)
        {
            double x = 40 + r * 0.6, z = r * 0.8;
            double felt = rise.HeightAt(x, z, world);
            Assert.That(felt, Is.EqualTo(strike.Wave.HeightAt(x, z, world * 6)), "the ring's own sums, the tick the world's seconds times six");
            Assert.That(rise.Drawn(world, out var place, out var crests), Is.True);
            double off = r - place.middle;
            double drawn = Math.Abs(off) >= place.halfWidth ? 0 : crests.height * (0.5 + 0.5 * Math.Cos(Math.PI * off / place.halfWidth)) * Math.Cos(crests.perMetre * (r - crests.shift));
            worst = Math.Max(worst, Math.Abs(drawn - felt));
            if (Math.Abs(felt) > 0.05) counted++;
        }
        Assert.That(counted, Is.GreaterThan(20), "the ring is there to be measured");
        Assert.That(worst, Is.LessThan(0.003), "the shader's sums draw the ring the hulls feel, to 3 mm");
        Assert.That(rise.Started(strike.LandsAt / 6.0) && !rise.Started((strike.LandsAt - 1) / 6.0), Is.True);
        Assert.That(rise.Over(strike.Wave.EndTick / 6.0) && !rise.Over((strike.Wave.EndTick - 1) / 6.0), Is.True);
        Assert.That(rise.Drawn(strike.Wave.EndTick / 6.0, out _, out _), Is.False, "an ended ring is not drawn");
    }

    [Test]
    public void TheRingsWaterMovesUpAsItRisesAndOutWithACrest()
    {
        var strike = MeteorStrike.Resolve(new MeteorCast(0, 0, 0, 0, 0), Spell(), Rules(), new Waters());
        var rise = new RingRise(strike.Wave);
        double world = 5.0;
        double best = 0, bx = 0;
        for (double x = 7; x < 30; x += 0.05)
        {
            double h = rise.HeightAt(x, 0, world);
            if (h > best) (best, bx) = (h, x);
        }
        var crest = rise.FlowAt(bx, 0, world);
        Assert.That(crest.x, Is.EqualTo(2 * Math.PI / strike.Wave.Period * best).Within(1e-9), "outward under a crest, as deep water moves");
        Assert.That(crest.z, Is.EqualTo(0).Within(1e-9));
        double dt = 0.05, x0 = bx + strike.Wave.Length / 4;
        var rising = rise.FlowAt(x0, 0, world);
        Assert.That(rising.y, Is.EqualTo((rise.HeightAt(x0, 0, world + dt) - rise.HeightAt(x0, 0, world - dt)) / (2 * dt)).Within(1e-12));
        Assert.That(rising.y, Is.GreaterThan(0.1), "a crest coming: the water rises");
    }

    [Test]
    public void ACastIsHeldUntilItLandsAndABoatsHarmIsCountedWhereSheHasNoPatches()
    {
        var heat = new StrikeTally();
        var play = new MeteorPlay(Spell(), Rules(), heat);
        var sea = new Waters();
        var deck = new Deck { Id = 7, X = 20, Z = 0 };
        sea.boats.Add(deck);
        Assert.That(play.TickAt(100.0), Is.EqualTo(600));
        var flight = play.Cast(new MeteorCast(0, 0, 20, 0, 600), (x, z) => 0.1);
        play.Cast(new MeteorCast(0, 0, 0, 500, 603), (x, z) => 0.0);
        Assert.That(flight.Fall.ToY, Is.EqualTo(0.1));
        Assert.That(play.Land(610, sea), Is.Empty);
        Assert.That(play.Flying.Count, Is.EqualTo(2));
        var landed = play.Land(611, sea);
        Assert.That(landed.Count, Is.EqualTo(1));
        Assert.That((landed[0].On, landed[0].Boat), Is.EqualTo((StrikeOn.Boat, 7)));
        Assert.That(landed[0].Wave.Height, Is.EqualTo(0.6).Within(1e-12), "a smaller ring from her");
        Assert.That(heat.Patches, Is.EqualTo(8));
        Assert.That(heat.Torn, Is.EqualTo(6), "the planks within tear.radius 1.5 m of where it landed");
        Assert.That(heat.Taken, Is.GreaterThan(0));
        Assert.That(play.Flying.Count, Is.EqualTo(1));
        var far = play.Land(700, sea);
        Assert.That((far[0].On, far[0].Short, far[0].Z), Is.EqualTo((StrikeOn.Sea, true, 120.0)), "past the reach it falls short, at 120 m");
        Assert.That(play.Flying, Is.Empty);
    }

    [Test]
    public void APeerRebuildsTheKeepersStrikeFromWhatItLandedOnAlone()
    {
        var sea = new Waters();
        sea.boats.Add(new Deck { Id = 7, X = 20, Z = 0 });
        var keeper = new MeteorPlay(Spell(), Rules(), new StrikeTally());
        var peer = new MeteorPlay(Spell(), Rules(), new StrikeTally());
        foreach (var cast in new[] { new MeteorCast(0, 0, 20, 0, 600), new MeteorCast(0, 0, 50, 30, 640), new MeteorCast(-150, 0, -160, 5, 700) })
        {
            keeper.Cast(cast, (x, z) => 0.0);
            peer.Cast(cast, (x, z) => 0.0);
            var master = keeper.Land(cast.Tick + 11, sea)[0];
            var rebuilt = peer.Rebuilt(cast, master.On, master.Boat);
            Assert.That((rebuilt.On, rebuilt.Boat, rebuilt.X, rebuilt.Z, rebuilt.LandsAt), Is.EqualTo((master.On, master.Boat, master.X, master.Z, master.LandsAt)));
            Assert.That((rebuilt.Splash.Height, rebuilt.Splash.Ticks, rebuilt.Steam.Amount, rebuilt.Cells.X, rebuilt.Cells.Y), Is.EqualTo((master.Splash.Height, master.Splash.Ticks, master.Steam.Amount, master.Cells.X, master.Cells.Y)));
            if (master.Wave == null) Assert.That(rebuilt.Wave, Is.Null);
            else
                for (double r = 7; r < 60; r += 1.3)
                    Assert.That(rebuilt.Wave.HeightUmAt(master.X + r, master.Z, master.LandsAt + 40.5), Is.EqualTo(master.Wave.HeightUmAt(master.X + r, master.Z, master.LandsAt + 40.5)), "the same ring to the micrometre");
            Assert.That(peer.Flying, Is.Empty, "the heard cast's own fall is taken off");
        }
    }
}
