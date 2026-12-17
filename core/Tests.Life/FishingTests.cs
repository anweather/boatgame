using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// Fishing on a line (G03): where the shoals are round the home island and when they feed, fixed by the seed; the signs a fisher reads; the take on a hand line; the fight's tension and the hand's answer; spoiling and salting; a bite on a trailed line (B293) becoming a fight; and a day's fishing from a raft, a fisher who reads the signs beside one who does not.
public class FishingTests
{
    const int Seed = 1;
    static readonly string[] OpenFish = { "flying fish", "skipjack", "tuna" };

    static FishingGrounds HomeGrounds(int seed = Seed) => new(seed, new PlanWater(seed, Biomes.Find("palms").fish, OpenFish));

    static List<LineShoal> RoundHome(FishingGrounds g)
    {
        var home = IslandPlan.Home(g.seed);
        var list = new List<LineShoal>();
        g.Near(home.centre, home.half + 300f, list);
        return list;
    }

    [Test]
    public void TheShoalsAreTheSeedsAndTheirWaters()
    {
        var a = RoundHome(HomeGrounds());
        var b = RoundHome(HomeGrounds());
        var other = RoundHome(HomeGrounds(2));
        Assert.Greater(a.Count, 50);
        Assert.AreEqual(a.Count, b.Count);
        for (int i = 0; i < a.Count; i++)
        {
            Assert.AreEqual(a[i].kind, b[i].kind);
            Assert.AreEqual(a[i].at, b[i].at);
        }
        Assert.AreNotEqual(string.Join(",", a.Select(s => s.id)), string.Join(",", other.Select(s => s.id)));
        var g = HomeGrounds();
        var listed = new HashSet<string>(Biomes.Find("palms").fish.Concat(OpenFish));
        foreach (var s in a)
        {
            Assert.IsTrue(listed.Contains(s.kind.name), s.kind.name);
            Assert.IsTrue(s.kind.Suits(s.bed, true), $"{s.kind.name} over {s.bed:0.0} m");
            if (s.kind.ways.edge) Assert.IsTrue(g.DropOff(s.at), $"{s.kind.name} at {s.at} is on a drop-off");
        }
        foreach (var grp in a.GroupBy(s => s.kind.name).OrderBy(x => x.Key))
            TestContext.Out?.WriteLine($"{grp.Key}: {grp.Count()} shoals over {grp.Min(s => s.bed):0} to {grp.Max(s => s.bed):0} m");
        Assert.IsTrue(a.Any(s => s.kind.Family == FishFamily.Reef) && a.Any(s => s.kind.Family == FishFamily.Forage) && a.Any(s => s.kind.Family == FishFamily.Hunter));
        Assert.IsNull(LineFishKind.Of("giant clam"));
        Assert.IsNull(LineFishKind.Of("ghost shrimp"));
    }

    [Test]
    public void EachKindFeedsAtItsHoursShiftedByTheDay()
    {
        var shoals = RoundHome(HomeGrounds());
        int shifted = 0;
        foreach (var s in shoals)
        {
            for (int day = 0; day < 4; day++)
            {
                float shift = s.Shift(day);
                Assert.LessOrEqual(Mathf.Abs(shift), LineShoal.DayShift * 0.5f);
                foreach (var f in s.kind.ways.feeds)
                {
                    float mid = (f.from + (f.to < f.from ? f.to + 24f : f.to)) * 0.5f + shift;
                    Assert.IsTrue(s.Feeding(mid % 24f, day), $"{s.kind.name} feeds at {mid % 24f:0.0} on day {day}");
                }
                Assert.IsFalse(s.Feeding((s.kind.ways.feeds[0].from + shift - 0.1f + 24f) % 24f, day), $"{s.kind.name} not before its hour");
            }
            if (Mathf.Abs(s.Shift(0) - s.Shift(1)) > 0.2f) shifted++;
        }
        Assert.Greater(shifted, shoals.Count / 2, "most shoals feed at another hour the next day");
        var reef = shoals.First(s => s.kind.Family == FishFamily.Reef);
        Assert.IsFalse(reef.Feeding(2f, 0), "reef fish do not feed at night");
        var forage = shoals.First(s => s.kind.Family == FishFamily.Forage);
        Assert.Less(forage.SwimsAt(8.25f, 0), 2.1f, "forage fed up near the surface");
        Assert.Greater(forage.SwimsAt(13f, 0), 5f, "and deep at noon");
    }

    [Test]
    public void SignsShowOnlyWhatFeeds()
    {
        var g = HomeGrounds();
        var shoals = RoundHome(g);
        var home = IslandPlan.Home(Seed);
        var scratch = new List<LineShoal>();
        var signs = new List<FishSign>();
        int birdsByDay = 0;
        for (float hour = 0f; hour < 24f; hour += 0.5f)
        {
            FishSigns.Read(g, home.DockHead, hour, 0, scratch, signs);
            foreach (var sign in signs)
            {
                var s = shoals.Concat(scratch).First(x => x.at == sign.at);
                Assert.IsTrue(s.Feeding(hour, 0), $"{sign.kind} over a {s.kind.name} not feeding at {hour}");
                if (sign.kind == SignKind.BirdsWorking)
                {
                    Assert.IsTrue(FishSigns.Light(hour));
                    birdsByDay++;
                }
                else Assert.IsTrue(s.kind.Family is FishFamily.Hunter or FishFamily.Roamer);
            }
            if (!FishSigns.Light(hour)) Assert.IsFalse(signs.Any(x => x.kind == SignKind.BirdsWorking), $"no birds at {hour}");
        }
        Assert.Greater(birdsByDay, 0);
        FishSigns.Read(g, home.DockHead, 12.5f, 0, scratch, signs);
        Assert.IsFalse(signs.Any(x => shoals.Concat(scratch).First(s => s.at == x.at).kind.Family == FishFamily.Hunter), "no boil at noon");
        Assert.AreEqual(WaterShade.Pale, g.Shade(home.centre + new Vector2(0f, -140f)));
        Assert.AreEqual(WaterShade.Blue, g.Shade(home.centre + new Vector2(0f, -300f)));
        Assert.IsTrue(FishSigns.NearestEdge(g, home.centre + new Vector2(0f, -160f), 12f, null, out var edge));
        Assert.IsTrue(g.DropOff(edge));
        Assert.IsFalse(FishSigns.NearestEdge(g, home.centre + new Vector2(0f, -160f), 22f, null, out _), "no colour to read at night");
    }

    static (LineShoal shoal, float hour) Feeding(FishingGrounds g, FishFamily family)
    {
        foreach (var s in RoundHome(g).Where(x => x.kind.Family == family && x.bed > 5f))
            for (float h = 0f; h < 24f; h += 0.25f)
                if (s.Feeding(h, 0)) return (s, h);
        return (null, 0f);
    }

    [Test]
    public void AHandLineIsTakenOnlyInTheFeedAtItsDepth()
    {
        var g = HomeGrounds();
        var (s, hour) = Feeding(g, FishFamily.Reef);
        Assert.IsNotNull(s);
        var line = new HandLine();
        line.Drop(g, s.at, 100f);
        Assert.IsTrue(line.Touched, "the lead on the bed");
        double now = 1000.0, knock = double.NaN;
        for (; now < 1100.0; now += 0.1)
        {
            Assert.IsNull(line.Step(g, now, hour, 0, LineHand.Hold));
            if (line.Knocking) { knock = line.KnockAt; break; }
        }
        Assert.IsFalse(double.IsNaN(knock), "a feeding reef shoal takes a bait on the bed");
        Assert.LessOrEqual(knock - 1000.0, s.kind.ways.wait * 1.5 + HandLine.Tick);
        var again = new HandLine();
        again.Drop(g, s.at, 100f);
        double t2 = 1000.0;
        for (; t2 < 1100.0 && !again.Knocking; t2 += 0.1) again.Step(g, t2, hour, 0, LineHand.Hold);
        Assert.AreEqual(knock, again.KnockAt, "the same wait for the same place and moment");
        for (double t = now; t < now + HandLine.StrikeWithin + 0.3; t += 0.1) line.Step(g, t, hour, 0, LineHand.Hold);
        Assert.IsFalse(line.Baited, "not struck: the bait is stolen");
        var fight = again.Step(g, t2 + 0.5, hour, 0, LineHand.Haul);
        Assert.IsNotNull(fight, "struck at the knock: a fish on");
        Assert.AreEqual(s.kind, fight.fish.kind);

        var shallow = new HandLine();
        shallow.Drop(g, s.at, 0.5f);
        var off = new HandLine();
        off.Drop(g, s.at, 100f);
        float night = 2f;
        for (double t = 0; t < 300.0; t += 0.5)
        {
            shallow.Step(g, t, hour, 0, LineHand.Hold);
            off.Step(g, t, night, 0, LineHand.Hold);
        }
        Assert.IsFalse(shallow.Knocking || !shallow.Baited, "at the wrong depth nothing takes it");
        Assert.IsFalse(off.Knocking || !off.Baited, "off the feed nothing takes it");
    }

    static HookedFish Fish(string name, float kg, int id = 7) => new(LineFishKind.Of(name), kg, Seed, id);

    static FightEnd Play(FishFight f, System.Func<FishFight, LineHand> hand, float most = 600f)
    {
        while (f.End == FightEnd.On && f.Time < most) f.Step(0.05f, hand(f));
        return f.End;
    }

    static LineHand Reads(FishFight f)
    {
        if (f.Doing == FishDoing.Resting || f.Pull(true) * FishFight.Snatch + FishFight.HaulEffort < 0.75f * FishFight.Breaks) return LineHand.Haul;
        if (f.Doing == FishDoing.Turning) return LineHand.Ease;
        return f.Pull(true) < 0.75f * FishFight.Breaks ? LineHand.Hold : LineHand.Ease;
    }

    [Test]
    public void TheLinePartsWhenHauledInARunAndHoldsWhenPlayed()
    {
        var big = Fish("skipjack", 8f);
        Assert.AreEqual(FightEnd.Parted, Play(new FishFight(big, 10f), _ => LineHand.Haul), "hauled through its first run");
        var played = new FishFight(big, 10f);
        Assert.AreEqual(FightEnd.Landed, Play(played, Reads), "eased in its runs and hauled while it rests");
        TestContext.Out?.WriteLine($"an 8 kg skipjack played: landed in {played.Time:0.0} s, its strength left {played.Fresh:0.00}");
        var tuna = Fish("tuna", 25f);
        Assert.AreEqual(FightEnd.Parted, Play(new FishFight(tuna, 10f), _ => LineHand.Hold), "a big fresh tuna held in its run parts the line");
        var small = Fish("parrotfish", 1.5f);
        Assert.AreEqual(FightEnd.Landed, Play(new FishFight(small, 6f), _ => LineHand.Haul), "a small fish can be hauled straight in");
        var slack = new FishFight(Fish("reef snapper", 3f), 20f);
        Assert.AreEqual(FightEnd.ThrewHook, Play(slack, _ => LineHand.Ease), "given slack, a fresh fish throws the hook");

        var a = new FishFight(big, 10f);
        var b = new FishFight(big, 10f);
        Play(a, Reads);
        for (int k = 0; k < 7; k++) b.Step(0.05f, Reads(b));
        while (b.End == FightEnd.On) b.Step(0.05f, Reads(b));
        Assert.AreEqual(a.Time, b.Time, 1e-3f, "the plan of its runs is the fish's, the same every time");
    }

    [Test]
    public void AFishTurnsBeforeItRuns()
    {
        var f = new FishFight(Fish("jack", 5f), 15f);
        var was = FishDoing.Resting;
        int runs = 0;
        while (f.Time < 60f && f.End == FightEnd.On)
        {
            f.Step(0.05f, LineHand.Ease);
            if (f.Doing == FishDoing.Running && was != FishDoing.Running)
            {
                Assert.AreEqual(FishDoing.Turning, was, "a run is warned of: the line saws first");
                runs++;
            }
            if (f.Doing != FishDoing.Running && f.Slack > 0f) f.Step(0.05f, LineHand.Hold);
            was = f.Doing;
        }
        Assert.Greater(runs, 2);
    }

    [Test]
    public void AFishSpoilsInNinetyMinutesOfPlayUnlessSalted()
    {
        const double M = 60.0, Caught = 600.0;
        var kind = LineFishKind.Of("reef snapper");
        var fresh = new CaughtFish(kind, 3f, Caught);
        Assert.AreEqual(Freshness.Fresh, fresh.At(Caught + 20 * M));
        Assert.AreEqual(Freshness.GoingOff, fresh.At(Caught + 50 * M));
        Assert.AreEqual(Freshness.Spoiled, fresh.At(Caught + 95 * M));
        Assert.IsNull(fresh.Good(Caught + 95 * M));
        float salt = 0.5f;
        var salted = new CaughtFish(kind, 3f, Caught);
        Assert.IsFalse(salted.Salt(ref salt, Caught + 40 * M), "a quarter of its weight in salt: 0.75 kg");
        salt = 5f;
        Assert.IsTrue(salted.Salt(ref salt, Caught + 40 * M));
        Assert.AreEqual(4.25f, salt, 1e-5f);
        Assert.AreEqual(Freshness.Salted, salted.At(Caught + 1000 * M));
        Assert.AreEqual(CaughtFish.SaltedGood, salted.Good(Caught + 1000 * M));
        Assert.IsFalse(fresh.Salt(ref salt, Caught + 95 * M), "too late: spoiled");
        Assert.AreEqual(Goods.FreshFishMinutes, CaughtFish.SpoilsAfterMinutes, "the fish keeps as the goods say");
        var aboard = new CaughtFish(kind, 3f, 0.0);
        Assert.AreEqual(Freshness.Spoiled, aboard.At(4.5 * GameDay.Seconds), "four and a half game days of the world's clock later");
        Assert.AreEqual(Freshness.GoingOff, aboard.At(2.5 * GameDay.Seconds));
        Assert.AreEqual(Freshness.Fresh, aboard.At(2.0 * GameDay.Seconds));
    }

    [Test]
    public void ABiteOnATrailedLineIsAFishFromTheShoalUnderIt()
    {
        var g = HomeGrounds();
        var s = RoundHome(g).First(x => x.kind.Family == FishFamily.Forage);
        var moment = new ChanceMoment { kind = (int)ChanceKind.Bite, place = 5, began = 500.0 };
        var bite = new ChanceSettled(moment, ChanceEnd.Happened, 102, Seed);
        var scratch = new List<LineShoal>();
        var fish = HookedFish.FromBite(bite, g, s.at, scratch);
        Assert.IsNotNull(fish);
        Assert.AreEqual(s.kind, fish.kind);
        Assert.AreEqual(fish.kg, HookedFish.FromBite(bite, g, s.at, scratch).kg);
        var far = World.HomeCentre + new Vector2(5000f, 5000f);
        var open = HookedFish.FromBite(bite, g, far, scratch);
        if (open != null) Assert.Contains(open.kind.name, OpenFish);
    }

    sealed class Fisher
    {
        public string name;
        public bool reads;
        public Vector2 at, goal;
        public bool moving;
        public float depth;
        public readonly HandLine line = new();
        public FishFight fight;
        public double busyUntil, since;
        public int spot, caught, parted, thrown, stolen;
        public float kg;
        public double down, moved, fought;
        public float firstAt = -1f;
        public readonly List<CaughtFish> hold = new();
        public readonly List<Vector2> tried = new();
    }

    sealed class DayRow
    {
        public string who;
        public float dayMinutes;
        public int day, caught, parted, thrown, stolen, spoiled, salted;
        public float kg, first, salt;
        public double down, moved, fought;
        public string kinds;
    }

    const float RoundStep = 25f, ShortLine = 3f, ChaseHours = 0.75f, RaftSpeed = 0.8f, From = 5f, To = 20f, Step = 0.1f, ReadEvery = 2f, NoTakeFor = 40f;

    static Vector2 RoundPoint(IslandPlan home, int k)
    {
        var out_ = (home.DockHead - home.centre).normalized;
        if (k < 4) return home.DockHead + out_ * (RoundStep * (k + 1));
        float r = (home.DockHead - home.centre).magnitude + RoundStep * 4f;
        float a = Mathf.Atan2(out_.x, out_.y) + (k - 3) * RoundStep / r;
        return home.centre + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * r;
    }

    static DayRow FishADay(FishingGrounds g, bool reads, float dayMinutes, int day)
    {
        var home = IslandPlan.Home(g.seed);
        var f = new Fisher { name = reads ? "reads the signs" : "does not", reads = reads, at = home.DockHead };
        double hourSeconds = dayMinutes * 60.0 / 24.0;
        double end = (To - From) * hourSeconds, dayStart = day * 24.0 * hourSeconds + From * hourSeconds;
        var scratch = new List<LineShoal>();
        var signs = new List<FishSign>();
        double nextRead = 0.0;
        void GoTo(Vector2 p, float depth)
        {
            f.goal = p;
            f.depth = depth;
            f.moving = true;
            f.line.Up();
        }
        if (!reads) GoTo(RoundPoint(home, 0), ShortLine);
        for (double t = 0.0; t < end; t += Step)
        {
            double world = dayStart + t;
            float hour = From + (float)(t / hourSeconds);
            if (f.fight != null)
            {
                f.fought += Step;
                var hand = reads ? Reads(f.fight) : LineHand.Haul;
                var e = f.fight.Step(Step, hand);
                if (e == FightEnd.On) continue;
                if (e == FightEnd.Landed)
                {
                    f.caught++;
                    f.kg += f.fight.fish.kg;
                    f.hold.Add(new CaughtFish(f.fight.fish, world));
                    if (f.firstAt < 0f) f.firstAt = hour;
                }
                else if (e == FightEnd.Parted) f.parted++;
                else f.thrown++;
                f.busyUntil = t + (e == FightEnd.Parted ? 20.0 : 5.0);
                f.fight = null;
                f.line.Bait();
                continue;
            }
            if (t < f.busyUntil) continue;
            if (f.moving)
            {
                var way = f.goal - f.at;
                float step = RaftSpeed * Step;
                f.moved += Step;
                if (way.magnitude > step) { f.at += way.normalized * step; continue; }
                f.at = f.goal;
                f.moving = false;
                if (!f.line.Baited) f.line.Bait();
                f.line.Drop(g, f.at, f.depth);
                f.since = t;
                f.tried.Add(f.at);
                continue;
            }
            if (!f.line.Down)
            {
                f.line.Drop(g, f.at, f.depth <= 0f ? 100f : f.depth);
                f.since = t;
            }
            f.down += Step;
            var fight = f.line.Step(g, world, hour, day, f.line.Knocking ? LineHand.Haul : LineHand.Hold);
            if (fight != null)
            {
                f.fight = fight;
                f.since = t;
                continue;
            }
            if (!f.line.Baited)
            {
                f.stolen++;
                f.line.Bait();
                f.line.Drop(g, f.at, f.depth);
                f.busyUntil = t + 3.0;
                continue;
            }
            if (f.line.Knocking) continue;
            if (!reads)
            {
                if (t - f.since > hourSeconds) GoTo(RoundPoint(home, ++f.spot), ShortLine);
                continue;
            }
            if (t < nextRead) continue;
            nextRead = t + ReadEvery;
            FishSigns.Read(g, f.at, hour, day, scratch, signs);
            float reach = (float)(ChaseHours * hourSeconds) * RaftSpeed;
            var sign = signs.FirstOrDefault(x => x.distance > 15f && x.distance < reach);
            bool onSign = signs.Any(x => x.distance <= 15f);
            if (!onSign && sign.distance > 15f && (f.depth > 3f || t - f.since > NoTakeFor * 0.5))
            {
                GoTo(sign.at, 1.5f);
                continue;
            }
            if (t - f.since < NoTakeFor) continue;
            if (FishSigns.NearestEdge(g, f.at, hour, p => f.tried.Any(q => (q - p).magnitude < 35f), out var edge)) GoTo(edge, 100f);
            else f.since = t;
        }
        double keptPastDusk = dayStart + end + CaughtFish.SpoilsAfterMinutes * 60.0;
        int spoiled = f.hold.Count(x => x.At(keptPastDusk) == Freshness.Spoiled);
        float saltNeeded = f.hold.Sum(x => x.SaltNeeded), salt = saltNeeded + 0.01f;
        int salted = f.hold.Count(x => x.Salt(ref salt, dayStart + end));
        return new DayRow
        {
            who = f.name,
            dayMinutes = dayMinutes,
            day = day,
            caught = f.caught,
            parted = f.parted,
            thrown = f.thrown,
            stolen = f.stolen,
            kg = f.kg,
            first = f.firstAt,
            down = f.down / hourSeconds,
            moved = f.moved / hourSeconds,
            fought = f.fought / hourSeconds,
            spoiled = spoiled,
            salted = salted,
            salt = saltNeeded,
            kinds = string.Join(", ", f.hold.GroupBy(x => x.kind.name).OrderByDescending(x => x.Count()).Select(x => $"{x.Count()} {x.Key}")),
        };
    }

    [Test]
    public void ADaysFishingFromARaft()
    {
        var g = HomeGrounds();
        var rows = new List<DayRow>();
        foreach (float minutes in new[] { 20f, 48f })
            for (int day = 0; day < 3; day++)
                foreach (bool reads in new[] { true, false })
                    rows.Add(FishADay(g, reads, minutes, day));
        TestContext.Out?.WriteLine("A day's fishing from a raft off the home island's dock, 5:00 to 20:00 (seed 1); hours are the game's");
        TestContext.Out?.WriteLine("| day of | day | fisher | fish | kg | first at | lines parted | hooks thrown | baits stolen | hours line down | hours moving | hours fighting | spoiled 90 minutes of play after dusk | salt to keep them (kg) | what |");
        TestContext.Out?.WriteLine("|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|");
        foreach (var r in rows)
            TestContext.Out?.WriteLine($"| {r.dayMinutes:0} min | {r.day} | {r.who} | {r.caught} | {r.kg:0.0} | {(r.first < 0f ? "-" : $"{(int)r.first}:{(int)(r.first % 1f * 60f):00}")} | {r.parted} | {r.thrown} | {r.stolen} | {r.down:0.0} | {r.moved:0.0} | {r.fought:0.0} | {r.spoiled} | {r.salt:0.0} | {r.kinds} |");
        foreach (float minutes in new[] { 20f, 48f })
        {
            var readers = rows.Where(r => r.dayMinutes == minutes && r.who == "reads the signs").ToList();
            var others = rows.Where(r => r.dayMinutes == minutes && r.who != "reads the signs").ToList();
            Assert.Greater(readers.Sum(r => r.kg), others.Sum(r => r.kg) * 2f, $"reading the signs pays, at a day of {minutes} minutes");
            Assert.Less(readers.Sum(r => r.parted), Mathf.Max(1, others.Sum(r => r.parted)), "and loses fewer lines");
        }
        foreach (var r in rows)
        {
            Assert.AreEqual(r.caught, r.spoiled, "every fish of a day spoils 90 minutes of play after dusk unless salted");
            Assert.AreEqual(r.caught, r.salted, "and salted that evening with a quarter of its weight in salt, each keeps");
        }
        var again = FishADay(g, true, 20f, 1);
        Assert.AreEqual(rows[2].kg, again.kg, "the same day fished again is the same day");
    }

    static List<LineShoal> InSquare(FishingGrounds g, Vector2 from, int cells)
    {
        var list = new List<LineShoal>();
        int i0 = Mathf.FloorToInt(from.x / FishingGrounds.Cell), j0 = Mathf.FloorToInt(from.y / FishingGrounds.Cell);
        for (int j = j0; j < j0 + cells; j++)
            for (int i = i0; i < i0 + cells; i++)
            {
                var s = g.In(i, j);
                if (s != null) list.Add(s);
            }
        return list;
    }

    static Vector2 OpenSea(int seed)
    {
        var home = IslandPlan.Home(seed);
        return home.centre + new Vector2(home.half + 3000f, -1000f);
    }

    [Test]
    public void AGatheringOfOneLeavesTheShoalsAsTheyWere()
    {
        var from = OpenSea(Seed);
        var today = InSquare(HomeGrounds(), from, 40);
        var ones = InSquare(new FishingGrounds(Seed, new PlanWater(Seed, Biomes.Find("palms").fish, OpenFish), at => 1f), from, 40);
        Assert.Greater(today.Count, 10);
        Assert.AreEqual(today.Count, ones.Count);
        for (int k = 0; k < today.Count; k++)
        {
            Assert.AreEqual(today[k].id, ones[k].id);
            Assert.AreEqual(today[k].kind, ones[k].kind);
            Assert.AreEqual(today[k].at, ones[k].at);
        }
    }

    [Test]
    public void AGatheringMovesTheShoalsAndNoneEmptiesTheSea()
    {
        var from = OpenSea(Seed);
        float split = from.x + 20f * FishingGrounds.Cell;
        var water = new PlanWater(Seed, Biomes.Find("palms").fish, OpenFish);
        var leaning = InSquare(new FishingGrounds(Seed, water, at => at.x < split ? 0.3f : 1.7f), from, 40);
        int west = leaning.Count(s => s.at.x < split), east = leaning.Count - west;
        Assert.Greater(east, west * 2, "more where the gathering is more");
        var none = InSquare(new FishingGrounds(Seed, new PlanWater(Seed, Biomes.Find("palms").fish, OpenFish), at => 0f), from, 40);
        Assert.AreEqual(0, none.Count);
    }
}
