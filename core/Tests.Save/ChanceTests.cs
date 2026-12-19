using System.Collections.Generic;
using NUnit.Framework;

// Chance moments (D23, B289): one draw from the seed, the place and the shared clock, the same on two machines stepped at different rates and after a save and load; at most one waiting and about six an hour; each kind's odds rising with its sign; never settled before it has been seen 5 s; a crew member's book following the host's, settling each moment as the host does and never one twice.
public class ChanceTests
{
    const int Seed = 1;
    static readonly ISaveFormat Json = new SaveJson();

    static ChanceSettled Run(ChanceBook book, double from, double to, double step, float sign)
    {
        long steps = (long)System.Math.Ceiling((to - from) / step);
        for (long i = 0; i <= steps; i++)
            if (book.Step(System.Math.Min(to, from + i * step), sign) is ChanceEnd.Happened or ChanceEnd.Passed) return book.Last;
        return default;
    }

    [Test]
    public void TheSameOnTwoMachinesAndAfterASaveAndLoad()
    {
        int happened = 0;
        for (long place = 0; place < 300; place++)
        {
            double began = 1000.0 + place * 7.25;
            var host = new ChanceBook(Seed);
            Assert.IsTrue(host.Begin(ChanceKind.ChafedLine, place, began, 0.8f));
            var client = new ChanceBook(Seed);
            client.Took(host.Waiting);
            var a = Run(host, began, began + 1200, 1.0 / 60.0, 0.8f);
            var b = Run(client, began + 0.3, began + 1200, 1.0 / 23.0, 0.8f);
            Assert.AreEqual(a.end, b.end, $"place {place}");
            Assert.AreEqual(a.tick, b.tick, $"place {place}");
            Assert.AreEqual(a.Which(2), b.Which(2), $"place {place}");

            var saving = new ChanceBook(Seed);
            saving.Took(new ChanceMoment { kind = (int)ChanceKind.ChafedLine, place = place, began = began });
            double savedAt = began + 3.0 + (place % 11) * 4.5;
            var early = Run(saving, began, savedAt, 1.0 / 30.0, 0.8f);
            ChanceSettled c;
            if (early.end != ChanceEnd.None) c = early;
            else
            {
                var save = new SaveGame { world = savedAt, chance = saving.Shared };
                var read = SaveGame.Parse(Json.Write(save), Json, out string problem);
                Assert.IsNull(problem);
                Assert.AreEqual(saving.Shared, read.chance, "the moment and the quiet saved whole");
                var loaded = new ChanceBook(Seed);
                loaded.Load(read.chance, read.world);
                Assert.IsTrue(loaded.IsWaiting);
                c = Run(loaded, read.world, began + 1200, 1.0 / 50.0, 0.8f);
            }
            Assert.AreEqual(a.end, c.end, $"place {place}, saved at {savedAt - began:0.0} s");
            Assert.AreEqual(a.tick, c.tick, $"place {place}, saved at {savedAt - began:0.0} s");
            if (a.end == ChanceEnd.Happened) happened++;
        }
        Assert.AreEqual(300, happened, "a line held loaded for 20 minutes parts in the end");
        TestContext.Out?.WriteLine($"300 moments: host at 60 a second, a second machine at 23 a second, a save and load: all the same");
    }

    [Test]
    public void AtMostOneWaitingAndAboutSixAnHour()
    {
        var book = new ChanceBook(Seed);
        var begun = new List<double>();
        double start = 31.0;
        int refused = 0;
        for (double t = start; t < start + 3600.0; t += 0.1)
        {
            double m = (t - start) / 60.0;
            float glow = m < 20 ? 0.7f : 0f, load = m >= 5 ? 0.8f : 0.3f, storm = m >= 25 && m < 35 ? 0.9f : 0f, fish = m >= 40 ? 0.8f : 0f;
            var offers = new (ChanceKind kind, float sign)[] { (ChanceKind.Lightning, glow), (ChanceKind.ChafedLine, load), (ChanceKind.BigSea, storm), (ChanceKind.Bite, fish) };
            if (book.IsWaiting)
            {
                foreach (var o in offers)
                    if (o.sign > 0f && book.Begin(o.kind, 1, t, o.sign)) Assert.Fail("a second one began while one waited");
                    else refused++;
                var w = book.Waiting.Kind;
                float sign = 0f;
                foreach (var o in offers) if (o.kind == w) sign = o.sign;
                book.Step(t, sign);
                continue;
            }
            foreach (var o in offers)
                if (book.Begin(o.kind, 1, t, o.sign))
                {
                    begun.Add(t);
                    break;
                }
        }
        for (int i = 1; i < begun.Count; i++) Assert.GreaterOrEqual(begun[i] - begun[i - 1], ChanceBook.Gap - 1e-6, "none within ten minutes of the last");
        Assert.That(begun.Count, Is.InRange(5, 7), "about one in ten minutes");
        TestContext.Out?.WriteLine($"an hour of signs on all the while: {begun.Count} chance moments, begun at minutes {string.Join(", ", begun.ConvertAll(b => ((b - start) / 60.0).ToString("0.0")))}");
    }

    static float RateAMinute(ChanceKind kind, float sign, int places = 4000)
    {
        int hit = 0;
        var rule = ChanceRule.Of(kind);
        for (long p = 0; p < places; p++)
        {
            var book = new ChanceBook(Seed);
            double began = 500.0 + p * 3.0;
            if (!book.Begin(kind, p, began, sign)) return 0f;
            long first = ChanceBook.FirstTick(book.Waiting);
            double last = (first + (rule.Once ? 0 : 60.0 / ChanceBook.Tick - 1)) * ChanceBook.Tick;
            var s = Run(book, began, last, 0.05, sign);
            if (s.end == ChanceEnd.Happened) hit++;
        }
        return hit / (float)places;
    }

    [Test]
    public void EachKindsOddsRiseWithItsSign()
    {
        var signs = new Dictionary<ChanceKind, float[]>
        {
            [ChanceKind.Lightning] = new[] { 0.25f, 0.5f, 1f, 2f },
            [ChanceKind.ChafedLine] = new[] { 0.5f, 0.65f, 0.8f, 1f },
            [ChanceKind.BigSea] = new[] { 0.8f, 0.9f, 1f, 1.25f },
            [ChanceKind.Bite] = new[] { 0.25f, 0.5f, 1f, 1.5f },
        };
        foreach (var (kind, at) in signs)
        {
            var rule = ChanceRule.Of(kind);
            Assert.AreEqual(0f, rule.Odds(0f), $"{kind}: no sign, no chance");
            if (rule.from > 0f) Assert.AreEqual(0f, rule.Odds(rule.from - 0.01f), $"{kind}: under its mark, none");
            float before = 0f;
            var line = new List<string>();
            foreach (float s in at)
            {
                float measured = RateAMinute(kind, s);
                Assert.Greater(rule.Odds(s), before, $"{kind} at {s}");
                Assert.AreEqual(rule.Odds(s), measured, 0.035f, $"{kind} at {s}: the draws give the odds");
                before = rule.Odds(s);
                line.Add($"{s:0.00} {measured:0.000}");
            }
            TestContext.Out?.WriteLine($"{kind} ({(rule.Once ? "a sign" : "a minute")}): {string.Join(", ", line)}");
        }
        Assert.AreEqual(1f / 6f, ChanceRule.Lightning.Odds(1f), 1e-6f, "about 1 in 6 a minute of glow on the tallest mast");
        Assert.AreEqual(1f / 4f, ChanceRule.ChafedLine.Odds(0.75f), 1e-6f, "about 1 in 4 a minute of hard load once frayed");
        Assert.AreEqual(1f / 3f, ChanceRule.Bite.Odds(1f), 1e-6f, "about 1 in 3 a twitch");
    }

    [Test]
    public void SeenFiveSecondsBeforeItSettlesAndGoneWithItsSign()
    {
        for (long p = 0; p < 500; p++)
        {
            var book = new ChanceBook(Seed);
            double began = 100.0 + p * 1.37;
            Assert.IsTrue(book.Begin(ChanceKind.Lightning, p, began, 2f));
            var s = Run(book, began, began + 3600, 0.02, 2f);
            Assert.AreEqual(ChanceEnd.Happened, s.end, $"place {p}");
            Assert.GreaterOrEqual(s.At, began + ChanceBook.Seen, $"place {p}: seen 5 s first");
        }
        var eased = new ChanceBook(Seed);
        Assert.IsFalse(eased.Begin(ChanceKind.ChafedLine, 9, 10.0, 0.4f), "no sign, no moment");
        Assert.IsTrue(eased.Begin(ChanceKind.ChafedLine, 9, 10.0, 0.9f));
        Assert.AreEqual(ChanceEnd.Waiting, eased.Step(12.0, 0.9f));
        Assert.AreEqual(ChanceEnd.Passed, eased.Step(13.0, 0.3f), "the line eased: nothing happens");
        Assert.IsFalse(eased.IsWaiting);
        Assert.IsFalse(eased.Begin(ChanceKind.ChafedLine, 9, 14.0, 0.9f), "the budget's quiet holds after it passed");
        Assert.IsTrue(eased.Begin(ChanceKind.ChafedLine, 9, 10.0 + ChanceBook.Gap, 0.9f));
    }
    static void Note(List<string> log, ChanceBook book, ChanceEnd end)
    {
        if (end is ChanceEnd.Happened or ChanceEnd.Passed) log.Add($"{(ChanceKind)book.Last.moment.kind} {book.Last.moment.place} {book.Last.moment.began:0.00} {end} {book.Last.tick} {book.Last.Which(3)}");
    }

    [Test]
    public void ACrewMembersBookFollowsTheHostsAndSettlesTheSame()
    {
        var host = new ChanceBook(Seed);
        var crew = new ChanceBook(Seed);
        var own = new ChanceBook(Seed);
        own.Begin(ChanceKind.Bite, 77, 20.0, 1f);
        double joined = 900.0;
        var hostLog = new List<string>();
        var crewLog = new List<string>();
        var sent = new Queue<(double at, ChanceShared state)>();
        double start = 31.0, end = start + 3 * 3600.0, crewNow = start;
        bool inSession = false;
        for (double t = start; t < end; t += 1.0 / 60.0)
        {
            double m = (t - start) / 60.0;
            float sign = (m % 13) < 9 ? 0.85f : 0f;
            long place = (long)(m / 13);
            if (!host.IsWaiting) host.Begin(ChanceKind.ChafedLine, place, t, sign);
            Note(hostLog, host, host.Step(t, sign));
            sent.Enqueue((t + 0.15, host.Shared));
            if (!inSession && t >= joined)
            {
                crew = own;
                crew.Join(host.Shared, t);
                inSession = true;
                sent.Clear();
            }
            if (!inSession) continue;
            while (sent.Count > 0 && sent.Peek().at <= t)
            {
                var heard = sent.Dequeue().state;
                crew.Heard(heard, t);
                crew.Heard(heard, t);
            }
            while (crewNow + 1.0 / 23.0 <= t)
            {
                crewNow += 1.0 / 23.0;
                double cm = (crewNow - start) / 60.0;
                float crewSign = (cm % 13) < 9 ? 0.85f : 0f;
                Assert.IsFalse(crew.Begin(ChanceKind.ChafedLine, 500 + (long)cm, crewNow, 1f), "a crew member's machine begins none of its own");
                Note(crewLog, crew, crew.Step(crewNow, crewSign));
            }
        }
        System.Predicate<string> sinceJoining = l => double.Parse(l.Split(' ')[2], System.Globalization.CultureInfo.InvariantCulture) >= joined;
        var after = hostLog.FindAll(sinceJoining);
        Assert.That(after.Count, Is.GreaterThanOrEqualTo(10), "moments over the session");
        CollectionAssert.AreEqual(after, crewLog.FindAll(sinceJoining), "every moment begun after the join settled the same, at the same tick and with the same outcome, once");
        Assert.IsFalse(crewLog.Exists(l => l.StartsWith("Bite")), "the crew member's own waiting moment gave way to the host's on joining");
        TestContext.Out?.WriteLine($"three hours, a crew member joined at {joined / 60.0:0} min, the host's state heard twice each frame 0.15 s late: {after.Count} moments, all the same on both");
    }

    [Test]
    public void AMomentHeardAgainIsNotDrawnAgain()
    {
        var host = new ChanceBook(Seed);
        Assert.IsTrue(host.Begin(ChanceKind.Lightning, 4, 50.0, 2f));
        var stale = host.Shared;
        var crew = new ChanceBook(Seed);
        crew.Join(default, 49.0);
        crew.Heard(stale, 49.0);
        Assert.AreEqual(1, crew.Begun);
        var s = Run(crew, 50.0, 3600.0, 0.1, 2f);
        Assert.AreEqual(ChanceEnd.Happened, s.end);
        crew.Heard(stale, 3650.0);
        Assert.IsFalse(crew.IsWaiting, "the host still waiting on a moment this machine has settled: not taken again");
        Assert.AreEqual(1, crew.Begun);
        crew.Heard(new ChanceShared { waiting = new ChanceMoment { kind = (int)ChanceKind.Bite, place = 1, began = 40.0 }, quietUntil = 40.0 + ChanceBook.Gap }, 3650.0);
        Assert.IsFalse(crew.IsWaiting, "one begun before the last taken: not taken");
        var next = new ChanceMoment { kind = (int)ChanceKind.Bite, place = 1, began = 50.0 + ChanceBook.Gap };
        crew.Heard(new ChanceShared { waiting = next, quietUntil = next.began + ChanceBook.Gap }, next.began);
        Assert.IsTrue(crew.IsWaiting);
        Assert.AreEqual(next, crew.Waiting);
        Assert.AreEqual(next.began + ChanceBook.Gap, crew.Shared.quietUntil);

        var alone = new ChanceBook(Seed);
        alone.Heard(stale, 50.0);
        Assert.IsFalse(alone.IsWaiting, "alone or hosting, nothing heard is taken");
        crew.Leave();
        Run(crew, next.began, next.began + 60.0, 0.1, 0f);
        Assert.IsTrue(crew.Begin(ChanceKind.ChafedLine, 2, next.began + ChanceBook.Gap, 0.9f), "the session over, its own again");
    }
}
