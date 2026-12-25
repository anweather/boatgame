// The rogue wave (X23, docs/design/spells/rogue-wave.md): a wave group on a ring that rises beyond the aim, runs in to peak there 9 m from trough to crest about 40 s after the cast and runs out past it toward the caster, fading; on the game's strikes.json, without Unity.
using System;
using System.IO;
using System.Linq;
using System.Threading;
using NUnit.Framework;

public class RogueWaveTests
{
    public const string RogueGolden = "d1eaf909";
    const int Tps = 6;

    static StrikeRules rules;

    static StrikeRules Rules() => rules ??= StrikeRules.FromJson(File.ReadAllText(Path.Combine(ChemistryTests.RulesFolder(), StrikeRules.FileName)));

    static WaveGroup Cast(double fromX = 0, double fromZ = -300, double aimX = 0, double aimZ = 0, long tick = 600) =>
        RogueWave.Of(new MeteorCast(fromX, fromZ, aimX, aimZ, tick), Rules(), Tps);

    static (long tick, double height) Highest(WaveGroup w, double x, double z)
    {
        (long, double) best = (w.StartTick, 0);
        for (long t = w.StartTick; t <= w.EndTick; t++)
        {
            double h = w.HeightAt(x, z, t);
            if (h > best.Item2) best = (t, h);
        }
        return best;
    }

    static double TroughToCrest(WaveGroup w, double x, double z)
    {
        double high = 0, low = 0;
        for (long t = w.StartTick; t <= w.EndTick; t++)
        {
            double h = w.HeightAt(x, z, t);
            high = Math.Max(high, h);
            low = Math.Min(low, h);
        }
        return high - low;
    }

    [Test, Category("Smoke")]
    public void ItsNumbersAreTheDesignsFromTheRules()
    {
        var w = Cast();
        TestContext.Out?.WriteLine($"crests {w.PhaseSpeed:0.00} m/s, the group {w.GroupSpeed:0.00} m/s ({w.GroupSpeed * 3.6 / 1.852:0.0} knots), a period of {w.Period:0.00} s; it starts {w.Height * 2:0.00} m trough to crest, peaks {w.PeakSeconds:0.0} s after the cast, ends {(w.EndTick - w.StartTick) / (double)Tps:0} s after it");
        Assert.That(w.RunsIn, Is.True);
        Assert.That((w.X, w.Z), Is.EqualTo((0.0, 0.0)), "the focus is the aim within the reach");
        Assert.That(w.PhaseSpeed, Is.EqualTo(8.84).Within(0.01));
        Assert.That(w.GroupSpeed, Is.EqualTo(4.42).Within(0.01));
        Assert.That(w.Period, Is.EqualTo(5.66).Within(0.01));
        Assert.That(w.Height * 2, Is.EqualTo(3.36).Within(0.05), "about 3 m from trough to crest when it rises");
        Assert.That(w.PeakSeconds, Is.EqualTo(39.4).Within(0.2), "the user: peaking at the aim about 40 s later");
        var far = RogueWave.Of(new MeteorCast(0, 0, 0, 500, 0), Rules(), Tps);
        Assert.That((far.X, far.Z), Is.EqualTo((0.0, 300.0)), "past the reach it stands up at 300 m");
    }

    [Test]
    public void ItRisesBeyondTheAimAndNotOnTheCastersSide()
    {
        var w = Cast();
        long risen = w.StartTick + 6 * Tps;
        double r0 = Rules().RogueStartRadius;
        double beyond = Enumerable.Range(0, 80).Max(i => Math.Abs(w.HeightAt(0, r0 - 40 + i, risen)));
        double near = Enumerable.Range(0, 80).Max(i => Math.Abs(w.HeightAt(0, -r0 - 40 + i, risen)));
        double aside = Enumerable.Range(0, 80).Max(i => Math.Abs(w.HeightAt(r0 - 40 + i, 0, risen)));
        TestContext.Out?.WriteLine($"risen: {beyond:0.00} m beyond the aim, {near:0.00} on the caster's side, {aside:0.00} to one side");
        Assert.That(beyond, Is.EqualTo(w.Height).Within(0.15), "its whole start height its start radius beyond, a little higher as it has come in");
        Assert.That(near, Is.EqualTo(0));
        Assert.That(aside, Is.EqualTo(0), "only a sector, 20 degrees either side");
        Assert.That(w.HeightAt(0, r0, w.StartTick - 1), Is.EqualTo(0), "nothing before the cast");
        double first = Enumerable.Range(0, 80).Max(i => Math.Abs(w.HeightAt(0, r0 - 40 + i, w.StartTick + 2)));
        Assert.That(first, Is.LessThan(w.Height * 0.25), "it rises over the first seconds, not at once");
        double edge = Math.Sqrt(Math.Pow(Math.Tan(Rules().RogueSectorDegrees * Math.PI / 180) * (r0 + 40), 2) + Math.Pow(Rules().RogueWaistWidth / 2, 2)) + 3, inside = Math.Tan(10 * Math.PI / 180) * r0;
        Assert.That(Enumerable.Range(0, 80).Max(i => Math.Abs(w.HeightAt(edge, r0 - 40 + i, risen))), Is.EqualTo(0), "nothing past its sector, 20 degrees either side widened by its waist");
        Assert.That(Enumerable.Range(0, 80).Max(i => Math.Abs(w.HeightAt(inside, r0 - 40 + i, risen))), Is.GreaterThan(w.Height * 0.8), "nearly all of it within 15");
    }

    [Test]
    public void ItPeaksNineMetresAtTheAimAndSpreadsAndFadesPastIt()
    {
        var w = Cast();
        var (peakTick, peak) = Highest(w, 0, 0);
        double peakSeconds = (peakTick - w.StartTick) / (double)Tps;
        var table = new[] { -174.0, -100, -50, -20, 0, 20, 50, 100, 200, 300 }.Select(d => (d, h: TroughToCrest(w, 0, -d))).ToArray();
        TestContext.Out?.WriteLine("trough to crest by distance past the aim (toward the caster; less is beyond): " + string.Join(", ", table.Select(p => $"{p.d} m {p.h:0.00} m")));
        TestContext.Out?.WriteLine($"its highest at the aim {peak:0.00} m over the sea at {peakSeconds:0.0} s");
        Assert.That(TroughToCrest(w, 0, 0), Is.EqualTo(9.0).Within(0.4), "the user: 9 m from trough to crest");
        Assert.That(peak, Is.EqualTo(Rules().RogueHeight).Within(0.05), "its crest the rules' height, every crest of it in step at the aim");
        Assert.That(peakSeconds, Is.EqualTo(39.4).Within(4.0), "the crest at the aim within half a period of the group's middle");
        Assert.That(table.Single(p => p.d == 100).h, Is.EqualTo(3.1).Within(0.3), "about 3 m 100 m past");
        Assert.That(table.Single(p => p.d == 300).h, Is.EqualTo(0.85).Within(0.15), "under a metre 300 m past, where the caster stands");
        Assert.That(table.Single(p => p.d == -100).h, Is.LessThan(table.Single(p => p.d == 0).h), "lower on its way in");
        Assert.That(table.Single(p => p.d == -100).h, Is.GreaterThan(table.Single(p => p.d == -174).h), "and higher the nearer the aim");
    }

    [Test]
    public void ItsFaceStandsAsAWallAndItsBackIsLong()
    {
        var w = Cast();
        long peak = (long)Math.Round(w.PeakTick);
        double steepFront = 0, steepBack = 0, crestAt = 0, troughAt = 0, high = double.MinValue, low = double.MaxValue;
        for (double z = 30; z >= -30; z -= 0.1)
        {
            double h = w.HeightAt(0, z, peak);
            if (h > high) (high, crestAt) = (h, z);
        }
        for (double z = crestAt; z >= crestAt - 15; z -= 0.1)
        {
            double h = w.HeightAt(0, z, peak);
            if (h < low) (low, troughAt) = (h, z);
        }
        for (double z = crestAt + 30; z >= troughAt; z -= 0.1)
        {
            double slope = (w.HeightAt(0, z, peak) - w.HeightAt(0, z - 0.1, peak)) / 0.1;
            if (z < crestAt) steepFront = Math.Max(steepFront, slope);
            else steepBack = Math.Max(steepBack, -slope);
        }
        TestContext.Out?.WriteLine($"at its peak: its crest {high:0.00} m at {crestAt:0.0} m, the trough ahead {low:0.00} m at {troughAt:0.0} m: the face {crestAt - troughAt:0.0} m across, {Math.Atan(steepFront) * 180 / Math.PI:0} degrees at its steepest; its back {Math.Atan(steepBack) * 180 / Math.PI:0} degrees at most");
        Assert.That(crestAt - troughAt, Is.InRange(Rules().RogueFrontShare * Rules().RogueLength, Rules().RogueFrontShare * Rules().RogueLength + 2.5), "the face the rules' front share of a wave length across, a little more where its crests bend at the focus");
        Assert.That(Math.Atan(steepFront) * 180 / Math.PI, Is.GreaterThan(65), "the user: a steeper wall, its face a cliff of water");
        Assert.That(Math.Atan(steepBack) * 180 / Math.PI, Is.LessThan(25), "its back long and low");
    }

    [Test]
    public void ItStandsAsAWallAbout120MetresAcross()
    {
        var w = Cast();
        double atAim = TroughToCrest(w, 0, 0);
        double Across(double share)
        {
            double far = 0;
            for (double x = 0; x <= 200; x += 1)
            {
                if (TroughToCrest(w, x, 0) < atAim * share) break;
                far = x;
            }
            return 2 * far;
        }
        double full = Across(0.98), half = Across(0.5);
        TestContext.Out?.WriteLine($"at the aim {atAim:0.00} m from trough to crest: it stands within 2 percent of that {full:0} m across, half of it {half:0} m across; 30 m to one side {TroughToCrest(w, 30, 0):0.00} m, 55 m {TroughToCrest(w, 55, 0):0.00} m");
        Assert.That(full, Is.InRange(110, 130), "the user: much wider, about 120 m, a wall across the sea");
        Assert.That(TroughToCrest(w, 55, 0), Is.EqualTo(atAim).Within(0.05), "its whole height 55 m to one side");
        Assert.That(half, Is.LessThan(170), "and gone not far past it");
    }

    [Test]
    public void ItBreaksOnlyNearTheAimNearItsPeak()
    {
        var w = Cast();
        double Steepest(double z, long from, long to)
        {
            double s = 0;
            for (long t = from; t <= to; t++)
                for (double dz = -6; dz <= 6; dz += 1) s = Math.Max(s, w.SteepnessAt(0, z + dz, t));
            return s;
        }
        long peak = (long)Math.Round(w.PeakTick);
        double atPeak = Steepest(0, peak - 30, peak + 30), atStart = Steepest(Rules().RogueStartRadius, w.StartTick, w.StartTick + 60), past = Steepest(-150, peak, w.EndTick);
        TestContext.Out?.WriteLine($"steepest: {atStart:0.000} as it rises, {atPeak:0.000} at the aim, {past:0.000} 150 m past (breaks over {Rules().RogueBreaksOver})");
        Assert.That(atPeak, Is.GreaterThan(Rules().RogueBreaksOver), "steeper than the break rule at its peak: it breaks");
        Assert.That(atStart, Is.LessThan(Rules().RogueBreaksOver));
        Assert.That(past, Is.LessThan(Rules().RogueBreaksOver));
    }

    [Test]
    public void ItsWaterRunsInTowardTheAimAndOnPastIt()
    {
        var w = Cast();
        var rise = new RingRise(w);
        var (bx, bz) = w.WayAt(0, 200);
        var (px, pz) = w.WayAt(0, -200);
        var (sx, sz) = w.WayAt(140, 150);
        var (wx, wz) = w.WayAt(50, 150);
        Assert.That((bx, bz), Is.EqualTo((0.0, -1.0)).Using<(double, double)>((a, b) => Math.Abs(a.Item1 - b.Item1) < 1e-6 && Math.Abs(a.Item2 - b.Item2) < 1e-6), "in toward the aim, beyond it");
        Assert.That(pz, Is.EqualTo(-1.0).Within(1e-6), "on toward the caster past it");
        Assert.That(sx, Is.LessThan(-0.3), "in toward the aim from the arc's side");
        Assert.That(sz, Is.LessThan(-0.8));
        Assert.That((wx, wz), Is.EqualTo((0.0, -1.0)).Using<(double, double)>((a, b) => Math.Abs(a.Item1 - b.Item1) < 1e-6 && Math.Abs(a.Item2 - b.Item2) < 1e-6), "straight in across the waist: a wall, not a ring");
        Assert.That(rise.CrestVelocity.z, Is.EqualTo(-w.PhaseSpeed).Within(1e-9), "its crests run from beyond toward the caster");
    }

    [Test]
    public void ItsDrawnNumbersMatchWhatTheHullsFeel()
    {
        var w = Cast(-120, -200, 40, 60);
        var rise = new RingRise(w);
        var r = Rules();
        double taperFrom = Math.Tan((r.RogueSectorDegrees - r.RogueTaperDegrees) * Math.PI / 180) / Math.Tan(r.RogueSectorDegrees * Math.PI / 180);
        double front = w.FrontShare;
        foreach (double seconds in new[] { 8.0, 30, 39, 45, 80 })
        {
            double world = w.StartTick / (double)Tps + seconds, worst = 0;
            int counted = 0;
            Assert.That(rise.Drawn(world, out var place, out var crests, out var way), Is.True);
            for (double i = -260; i <= 260; i += 3.7)
                for (double j = -120; j <= 120; j += 7.3)
                {
                    double x = w.X + i * way.x + j * way.z, z = w.Z + i * way.z - j * way.x;
                    double felt = rise.HeightAt(x, z, world);
                    double dx = x - place.x, dz = z - place.z, rr = Math.Sqrt(dx * dx + dz * dz);
                    double along = dx * way.x + dz * way.z, across = Math.Abs(dx * way.z - dz * way.x);
                    double width = Math.Sqrt(Math.Pow(Math.Abs(along) * way.tan, 2) + way.waist * way.waist);
                    double share = across / width;
                    double sector = share >= 1 ? 0 : share <= taperFrom ? 1 : 0.5 + 0.5 * Math.Cos(Math.PI * (share - taperFrom) / (1 - taperFrom));
                    double past = Math.Max(0, across - way.waist);
                    double rs = along * Math.Sqrt(along * along + past * past) / Math.Sqrt(along * along + w.Focus.BendRadius * w.Focus.BendRadius);
                    double off = rs - place.middle;
                    double u = (crests.shift - rs) * crests.perMetre / (2 * Math.PI);
                    u -= Math.Floor(u);
                    double crest = u < front ? Math.Cos(Math.PI * u / front) : Math.Cos(Math.PI * (1 - u) / (1 - front));
                    double drawn = Math.Abs(off) >= place.halfWidth ? 0 : crests.height * sector * (0.5 + 0.5 * Math.Cos(Math.PI * off / place.halfWidth)) * crest;
                    worst = Math.Max(worst, Math.Abs(drawn - felt));
                    if (Math.Abs(felt) > 0.1) counted++;
                }
            TestContext.Out?.WriteLine($"{seconds} s: {counted} places over 10 cm, drawn against felt at most {worst * 1000:0.0} mm apart");
            Assert.That(counted, Is.GreaterThan(30));
            Assert.That(worst, Is.LessThan(0.01), "the shader's sums draw the wave the hulls feel, to a centimetre");
        }
    }

    static string Hash(WaveGroup w)
    {
        uint hash = 2166136261;
        foreach (var (x, z) in new[] { (0.0, 0.0), (0.0, -100.0), (0.0, -300.0), (30.0, 150.0), (-5.0, 8.0) })
            for (long t = w.StartTick; t < w.StartTick + 1200; t += 5)
            {
                long um = w.HeightUmAt(x, z, t + 0.5);
                for (int b = 0; b < 8; b++)
                {
                    hash ^= (byte)(um >> (8 * b));
                    hash *= 16777619;
                }
            }
        return hash.ToString("x8");
    }

    [Test]
    public void ItGivesTheSameHeightsTwiceAndOnAnotherThread()
    {
        string first = Hash(Cast()), second = Hash(Cast()), other = null;
        var thread = new Thread(() => other = Hash(Cast()));
        thread.Start();
        thread.Join();
        TestContext.Out?.WriteLine($"the rogue's heights at the aim, 100 m and 300 m past and two places more, every 5 ticks for 200 s: {first}");
        Assert.That(second, Is.EqualTo(first));
        Assert.That(other, Is.EqualTo(first));
        Assert.That(first, Is.EqualTo(RogueGolden));
    }

    [Test]
    public void AGroupMissesAHullOnlyWhereItAddsNothingThere()
    {
        var r = Rules();
        var groups = new[]
        {
            ("a rogue", Cast(-200, -250, 30, 10)),
            ("a meteor's ring", new WaveGroup(30, 10, 600, Tps, 1.0, r.WaveLength, 6.75, r.WaveRingLengths, r.WaveFadeSeconds, r.WaveEndsBelow)),
        };
        const double Moment = 0.3, Long = 14, Wide = 6;
        foreach (var (name, w) in groups)
        {
            int boxes = 0, missed = 0, wrong = 0;
            for (long t = w.StartTick - 12; t <= w.EndTick + 12; t += 12)
                for (double x = w.X - 260; x <= w.X + 260; x += 23)
                    for (double z = w.Z - 260; z <= w.Z + 260; z += 23)
                    {
                        boxes++;
                        if (!w.Misses(x, z, x + Long, z + Wide, t - Moment, t + Moment)) continue;
                        missed++;
                        foreach (double tick in new[] { t - Moment, t, t + Moment })
                            for (double px = x; px <= x + Long; px += Long / 6)
                                for (double pz = z; pz <= z + Wide; pz += Wide / 3)
                                    if (w.HeightUmAt(px, pz, tick) != 0) wrong++;
                    }
            TestContext.Out?.WriteLine($"{name}: {missed} of {boxes} hulls' boxes missed, {wrong} places in them with a height");
            Assert.That(wrong, Is.Zero, $"{name}: a box it misses has no height in it");
            Assert.That(missed, Is.GreaterThan(boxes / 2), $"{name}: most boxes are away from its crests at any moment");
        }
    }
}
