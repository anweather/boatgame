// The sea lion on a crew's oars (#1782) on a made-up beach, with no island raised: two friends who take turns get both oars, one alone gets them by a fish or by patience, nobody clumsy is ever stuck with it; it warns before it comes, is quick for ten metres and slower than a runner, follows the loudest, looks once at what is thrown; and a friend who hears of it late, one who joins and a save have the same animal in the same place.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class SeaLionTests
{
    static float Beach(Vector2 p) => p.y < 0f ? Mathf.Max(-3f, p.y * 0.12f) : Mathf.Min(1.4f, p.y * 0.1f) + Mathf.Max(0f, p.y - 24f) * 0.5f;

    static readonly Vector2 Raft = new(0f, 7f);

    static SeaLionBed.Laid Laid => SeaLionBed.Lay(Beach, _ => 5f, Raft, 1.8f).Value;

    static SeaLionRule Asleep(double clock = 1000.0)
    {
        var lion = new SeaLionRule();
        lion.Watches(77L, 3L, Laid, clock);
        lion.Says(SeaLionDoes.Comes, clock, Laid.bed, 1000f);
        var nobody = new List<SeaLionHears>();
        for (double t = clock + 0.2; lion.said.does != SeaLionDoes.Sleeps; t += 0.1) lion.Step(t, nobody, null);
        return lion;
    }

    sealed class Friend
    {
        public int who;
        public Vector2 at, was;
        public bool waves, carries, runs;
        public float down, late, bold;
        public int oar = -1;

        public void Goes(Vector2 to, float pace, float dt)
        {
            if (down > 0f) return;
            at = at + Vector2.ClampMagnitude(to - at, pace * dt);
        }

        public SeaLionHears Heard(float dt) => new() { who = who, at = at, able = down <= 0f, loud = SeaLionRule.Loud((at - was).magnitude / dt, false, waves && down <= 0f, carries) };
    }

    sealed class Run
    {
        public float took;
        public int shoves, back, roused;
        public bool gone;
    }

    static Run Played(int n, int people, bool random = false, float most = 420f)
    {
        const float dt = 0.1f;
        var lion = Asleep();
        double clock = Math.Ceiling(lion.said.since) + 1.0;
        lion.Step(clock, new List<SeaLionHears>(), null);
        var oars = new[] { SeaLionBed.Oar(lion.said.bed, Laid.down, -1).at, SeaLionBed.Oar(lion.said.bed, Laid.down, 1).at };
        var home = new bool[2];
        var held = new[] { -1, -1 };
        var crew = Enumerable.Range(0, people).Select(k => new Friend { who = k, at = Raft + new Vector2(-18f + k * 3f, 12f), was = Raft + new Vector2(-18f + k * 3f, 12f), late = 0.3f + 0.5f * Seeded.Unit(n, k, 1), bold = Seeded.Unit(n, k, 2) }).ToList();
        var run = new Run();
        var bed = lion.said.bed;
        for (float t = 0f; t < most; t += dt)
        {
            clock += dt;
            int next = !home[0] && held[0] < 0 || home[1] || held[1] >= 0 ? 0 : 1;
            foreach (var f in crew)
            {
                f.was = f.at;
                f.down = Mathf.Max(0f, f.down - dt);
                f.waves = false;
                var at = lion.said.At(clock);
                var from = f.at - at;
                if (random)
                {
                    float a = Seeded.Unit(n, f.who, (int)(t / 1.7f)) * 6.283f, r = 9f * Seeded.Unit(n, f.who, 900 + (int)(t / 1.7f));
                    f.Goes(bed + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r, 1f + 4.6f * Seeded.Unit(n, f.who, 500 + (int)(t / 1.7f)), dt);
                    f.waves = Seeded.Unit(n, f.who, 1500 + (int)(t / 1.7f)) < 0.4f;
                }
                else if (f.oar >= 0) f.Goes(Raft, 4.8f, dt);
                else if (lion.said.Ashore && f.who == (next + 1) % 2)
                {
                    var side = bed + new Vector2(f.who == 0 ? -1f : 1f, 0.3f).normalized * 9f;
                    if (from.magnitude < 3.2f + f.bold) f.Goes(f.at + from.normalized * 3f, 5.6f, dt);
                    else if (from.magnitude > 7.5f && lion.said.does is SeaLionDoes.Sleeps or SeaLionDoes.Returns) f.Goes(at, 3.2f, dt);
                    else if (lion.said.does is SeaLionDoes.Chases) f.Goes(side, 4.4f, dt);
                    f.waves = from.magnitude < 9f && Mathf.Repeat(t, 2f + f.late) > f.late;
                }
                else if (!home[next] && held[next] < 0)
                {
                    bool clear = (at - oars[next]).magnitude > SeaLionRule.Under + 0.8f + f.late && lion.said.does != SeaLionDoes.Returns || !lion.said.Ashore;
                    var wait = bed + (Raft - bed).normalized * 7.5f;
                    if (from.magnitude < 3f && lion.said.does is SeaLionDoes.Chases) f.Goes(f.at + from.normalized * 3f, 5.6f, dt);
                    else f.Goes(clear ? oars[next] : wait, clear ? 3.2f : 1.4f, dt);
                    if (clear && (f.at - oars[next]).magnitude < 1.2f && f.down <= 0f && lion.Clear(oars[next], clock))
                    {
                        f.oar = next;
                        f.carries = true;
                        held[next] = f.who;
                        lion.Lifted(f.who, home[0] || home[1]);
                    }
                }
                if (f.oar >= 0)
                {
                    oars[f.oar] = f.at;
                    if ((f.at - Raft).magnitude < 1.5f)
                    {
                        home[f.oar] = true;
                        held[f.oar] = -1;
                        f.oar = -1;
                        f.carries = false;
                    }
                }
            }
            lion.Step(clock, crew.Select(f => f.Heard(dt)).ToList(), null);
            if (lion.shoved >= 0)
            {
                run.shoves++;
                var f = crew[lion.shoved];
                f.down = 2f;
                if (f.oar >= 0) held[f.oar] = -1;
                f.oar = -1;
                f.carries = false;
            }
            run.took = t;
            run.gone = !lion.said.Here;
            if (run.gone && random || home[0] && home[1]) break;
        }
        run.back = home.Count(h => h);
        run.roused = lion.said.roused;
        return run;
    }

    [Test]
    public void TwoFriendsWhoTakeTurnsHaveBothOarsInAMinuteOrTwo()
    {
        var runs = Enumerable.Range(0, 100).Select(n => Played(n, 2)).ToList();
        var took = runs.Select(r => r.took).OrderBy(t => t).ToList();
        TestContext.Out.WriteLine($"both oars in {runs.Count(r => r.back == 2)} of 100, {took[50]:0} s in the middle, {took[5]:0} to {took[95]:0}; shoved {runs.Average(r => r.shoves):0.0} times a run, it got up {runs.Average(r => r.roused):0.0} times; it was still there in {runs.Count(r => !r.gone)}");
        Assert.AreEqual(100, runs.Count(r => r.back == 2));
        Assert.Less(took[50], 120f);
        Assert.Greater(took[50], 15f);
        Assert.Greater(runs.Count(r => !r.gone), 80, "they get them from under it, not by its going away");
    }

    [Test]
    public void OneAloneWhoWaitsHasThemWithoutBeingTouched()
    {
        var lion = Asleep();
        double clock = lion.said.since, began = clock;
        var crew = new List<SeaLionHears> { new() { who = 0, at = Laid.bed + new Vector2(0f, 14f), loud = SeaLionRule.Loud(0f, false, false, false), able = true } };
        while (lion.said.Here)
        {
            lion.Step(clock += 0.1, crew, null);
            Assert.Less(lion.shoved, 0);
            Assert.Less(clock - began, SeaLionRule.Stays + 60f);
        }
        Assert.AreEqual(0, lion.said.roused);
    }

    [Test]
    public void AFishIsAllItWanted()
    {
        var lion = Asleep();
        double clock = lion.said.since + 1.0, began = clock;
        lion.Step(clock, new List<SeaLionHears>(), null);
        var me = new List<SeaLionHears> { new() { who = 0, at = Laid.bed + new Vector2(0f, 10f), loud = 0.1f, able = true } };
        lion.Step(clock += 0.1, me, new[] { new SeaLionThing { id = 9, at = Laid.bed + new Vector2(3f, 4f), fish = true } });
        Assert.AreEqual(SeaLionDoes.Sniffs, lion.said.does);
        int eaten = -1;
        while (lion.said.Here)
        {
            lion.Step(clock += 0.1, me, null);
            if (lion.ate >= 0) eaten = lion.ate;
            Assert.Less(clock - began, 40.0);
        }
        Assert.AreEqual(9, eaten);
    }

    [Test]
    public void AThrownThingIsLookedAtOnce()
    {
        var lion = Asleep();
        double clock = lion.said.since + 1.0;
        var nobody = new List<SeaLionHears>();
        var nut = new[] { new SeaLionThing { id = 4, at = Laid.bed + new Vector2(5f, 2f) } };
        lion.Step(clock += 0.1, nobody, nut);
        Assert.AreEqual(SeaLionDoes.Sniffs, lion.said.does);
        float furthest = 0f;
        while (lion.said.does != SeaLionDoes.Sleeps)
        {
            lion.Step(clock += 0.1, nobody, null);
            furthest = Mathf.Max(furthest, (lion.said.At(clock) - Laid.bed).magnitude);
        }
        Assert.Greater(furthest, SeaLionRule.Under, "it left the oars");
        lion.Step(clock += 0.1, nobody, nut);
        Assert.AreEqual(SeaLionDoes.Sleeps, lion.said.does, "the same nut again is no news");
    }

    [Test]
    public void AThingTheRuleOfHandsThrewIsHeardToLandThoughItLiesAlreadyWhenTheWorldHasItBack()
    {
        var landings = new SeaLionLandings();
        Assert.IsFalse(landings.Lands(7, false, true, 0f, false), "what lay there from before");
        Assert.IsFalse(landings.Lands(7, true, false, 0f, false), "in the air by the rule of hands, moved and not falling");
        Assert.IsTrue(landings.Lands(7, false, true, 0.3f, false));
        Assert.IsFalse(landings.Lands(7, false, true, 0f, false), "once");
        Assert.IsFalse(landings.Lands(8, false, true, 5f, false), "thrown by the world, still falling");
        Assert.IsFalse(landings.Lands(8, false, true, 1.2f, false));
        Assert.IsTrue(landings.Lands(8, false, true, 0.2f, false));
        Assert.IsTrue(landings.Lands(9, false, true, 0f, true), "a fish laid down");
        Assert.IsFalse(landings.Lands(9, false, false, 0f, true), "a fish in a hand");
    }

    [Test]
    public void TheIslandsNumberSaysWhereItsMiddleIs()
    {
        foreach (var at in new[] { new Vector2(12034.4f, -8811.7f), new Vector2(-503.2f, 71000.6f), new Vector2(-1f, -1f), Vector2.zero })
        {
            long island = ((long)Mathf.RoundToInt(at.x) << 32) ^ (uint)Mathf.RoundToInt(at.y);
            Assert.Less((SeaLionSaid.CentreOf(island) - at).magnitude, 0.75f, $"{at}");
        }
    }

    [Test]
    public void AFriendLeftAloneWithItByAHostWhoSailedAwayGetsTheOarsAsEver()
    {
        var lion = Asleep();
        double clock = lion.said.since + 1.0;
        lion.height = null;
        bool woke = false;
        for (int i = 0; i < 6000 && lion.said.Here; i++)
        {
            var near = new SeaLionHears { who = 1, at = lion.said.bed + new Vector2(6f, 0f), loud = i < 60 ? 3f : 0f, able = true };
            lion.Step(clock += 0.1, new List<SeaLionHears> { near }, null, false);
            woke |= lion.said.does == SeaLionDoes.Wakes;
        }
        Assert.IsTrue(woke, "it hears whoever is there");
        Assert.IsFalse(lion.said.Here, "it lies on the oars for good");
    }

    [Test]
    public void ItIsPatientWithWhoeverCreepsAndWarnsWhoeverComesTooNear()
    {
        var lion = Asleep();
        double clock = lion.said.since + 1.0;
        for (int i = 0; i < 300; i++) lion.Step(clock += 0.1, new List<SeaLionHears> { new() { who = 1, at = Laid.bed + new Vector2(0f, 3.2f), loud = SeaLionRule.Loud(1f, false, false, false), able = true } }, null);
        Assert.AreEqual(SeaLionDoes.Sleeps, lion.said.does, "half a minute three steps off, creeping");
        double near = clock, woke = 0.0, came = 0.0;
        while (came == 0.0)
        {
            lion.Step(clock += 0.1, new List<SeaLionHears> { new() { who = 1, at = Laid.bed + new Vector2(0f, 2f), loud = SeaLionRule.Loud(1f, false, false, false), able = true } }, null);
            if (lion.said.does == SeaLionDoes.Wakes && woke == 0.0) woke = clock;
            if (lion.said.does is SeaLionDoes.Chases or SeaLionDoes.Shoves) came = clock;
            Assert.Less(clock - near, 10.0);
        }
        Assert.GreaterOrEqual(came - woke, SeaLionRule.Rises - 0.05, "it rears and barks before it comes");
    }

    [Test]
    public void ItIsQuickForTenMetresAndNeverCatchesARunner()
    {
        foreach (float pace in new[] { 5.6f, 2f })
        {
            var lion = Asleep();
            double clock = lion.said.since + 1.0, chased = 0.0;
            var bed = Laid.bed;
            Vector2 at = bed + new Vector2(4.5f, 0f), way = new(1f, 0.12f);
            bool shoved = false, blew = false;
            float fastest = 0f, went = 0f;
            for (int i = 0; i < 300 && !blew && !shoved; i++)
            {
                bool runs = lion.said.does == SeaLionDoes.Chases;
                if (runs) at += way.normalized * pace * 0.1f;
                var was = lion.said.At(clock);
                lion.Step(clock += 0.1, new List<SeaLionHears> { new() { who = 0, at = at, loud = 3f, able = true } }, null);
                float step = (lion.said.At(clock) - was).magnitude;
                fastest = Mathf.Max(fastest, step / 0.1f);
                if (runs) { went += step; chased += 0.1; }
                shoved |= lion.shoved >= 0;
                blew |= lion.said.does == SeaLionDoes.Blows;
            }
            Assert.LessOrEqual(fastest, SeaLionRule.Quick * 1.05f);
            Assert.LessOrEqual(went, SeaLionRule.Breath + 1f);
            Assert.AreEqual(pace < 3f, shoved, $"at {pace} m/s");
            if (pace > 3f) Assert.IsTrue(blew, "out of breath, it sits and blows");
        }
    }

    [Test]
    public void ItKeepsToTheBeachAndDoesNotClimbTheHill()
    {
        var lion = Asleep();
        lion.height = Beach;
        double clock = lion.said.since + 1.0;
        float highest = 0f;
        bool chased = false;
        for (int i = 0; i < 400 && lion.said.Here; i++)
        {
            lion.Step(clock += 0.1, new List<SeaLionHears> { new() { who = 0, at = new Vector2(lion.said.At(clock).x, 30f), loud = 9f, able = true }, new() { who = 1, at = Laid.bed + new Vector2(1f, 9f), loud = 4f, able = true } }, null);
            highest = Mathf.Max(highest, Beach(lion.said.At(clock)));
            chased |= lion.said.does == SeaLionDoes.Chases;
        }
        Assert.IsTrue(chased);
        Assert.LessOrEqual(highest, SeaLionRule.KeepsBelow + 0.05f);
    }

    [Test]
    public void ItFollowsTheLoudest()
    {
        var lion = Asleep();
        double clock = lion.said.since + 1.0;
        var bed = Laid.bed;
        List<SeaLionHears> Two(float a, float b) => new() { new() { who = 0, at = bed + new Vector2(-8f, 2f), loud = a, able = true }, new() { who = 1, at = bed + new Vector2(8f, 2f), loud = b, able = true } };
        while (lion.said.does != SeaLionDoes.Chases) lion.Step(clock += 0.1, Two(3f, 0.1f), null);
        Assert.AreEqual(0, lion.said.who);
        for (int i = 0; i < 14 && lion.said.who != 1; i++) lion.Step(clock += 0.1, Two(0.1f, 6f), null);
        Assert.AreEqual(1, lion.said.who, "the friend on the other side shouts louder and it turns");
        Assert.Greater(lion.said.to.x, bed.x);
    }

    [Test]
    public void NobodyClumsyIsStuckWithItAndItNeverJumps()
    {
        var runs = Enumerable.Range(0, 60).Select(n => Played(n, 1 + n % 3, true)).ToList();
        TestContext.Out.WriteLine($"clumsy crews: it goes after {runs.Average(r => r.took):0} s, {runs.Max(r => r.took):0} at most; {runs.Average(r => r.shoves):0.0} shoves, {runs.Max(r => r.shoves)} at most");
        Assert.IsTrue(runs.All(r => r.gone && r.took < SeaLionRule.Stays + 60f));
        Assert.LessOrEqual(runs.Max(r => r.shoves), SeaLionRule.Enough);
    }

    [Test]
    public void AFriendALateFriendAndASaveHaveTheSameAnimal()
    {
        var lion = Asleep();
        double clock = lion.said.since + 1.0;
        var theirs = lion.said;
        var late = new Queue<(double at, string text)>();
        string last = "";
        int told = 0;
        float worst = 0f;
        var bed = Laid.bed;
        for (int i = 0; i < 1500 && lion.said.Here; i++)
        {
            float a = i * 0.021f;
            var me = new SeaLionHears { who = 2, at = bed + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * (3f + 5f * Mathf.Abs(Mathf.Sin(a * 0.7f))), loud = i % 170 < 60 ? 3f : 0.2f, able = true };
            var was = lion.said.At(clock);
            lion.Step(clock += 0.1, new List<SeaLionHears> { me }, null);
            Assert.Less((lion.said.At(clock) - was).magnitude, SeaLionRule.Quick * 0.1f + 0.05f, "it never jumps");
            string text = lion.said.Text;
            Assert.IsTrue(SeaLionSaid.Read(text, out var saved));
            Assert.Less((saved.At(clock) - lion.said.At(clock)).magnitude, 0.02f);
            Assert.AreEqual(lion.said.does, saved.does);
            if (text != last)
            {
                late.Enqueue((clock + 0.15, text));
                last = text;
                told++;
            }
            while (late.Count > 0 && late.Peek().at <= clock) SeaLionSaid.Read(late.Dequeue().text, out theirs);
            worst = Mathf.Max(worst, (theirs.At(clock) - lion.said.At(clock)).magnitude);
        }
        TestContext.Out.WriteLine($"told {told} times in {1500 * 0.1f:0} s, 0.15 s late, at most {worst:0.00} m apart");
        Assert.Less(worst, 1.2f);
        Assert.IsFalse(SeaLionSaid.Read("", out _));
        Assert.IsFalse(SeaLionSaid.Read("9 " + last.Substring(2), out _), "a later game's text is not guessed at");
        Assert.IsFalse(SeaLionSaid.Read(last + " 1", out _));
    }

    [Test]
    public void TheDaysAreTheWorldsAndTheHeadInTheWaterIsTheirSign()
    {
        int days = 0;
        for (long day = 0; day < 400; day++)
        {
            bool comes = SeaLionDays.Comes(5, 1234567890123L, day);
            Assert.AreEqual(comes, SeaLionDays.Comes(5, 1234567890123L, day));
            var (from, till) = SeaLionDays.Hours(5, 1234567890123L, day);
            Assert.AreEqual(comes, SeaLionDays.Now(5, 1234567890123L, day, (from + till) * 0.5f));
            Assert.IsFalse(SeaLionDays.Now(5, 1234567890123L, day, 3f));
            if (comes) days++;
        }
        Assert.That(days, Is.InRange(180, 260));
        var lion = new SeaLionRule();
        lion.Watches(1L, 1L, Laid, 0.0);
        Assert.Less(Beach(lion.said.At(5.0)), SeaLionBed.SwimsAt, "it is afloat");
        var near = new List<SeaLionHears> { new() { who = 0, at = Raft + new Vector2(3f, 6f), loud = 0.1f, able = true } };
        double clock = 0.0;
        for (; clock < 120.0; clock += 0.1) lion.Step(clock, near, null);
        Assert.AreEqual(SeaLionDoes.Watches, lion.said.does, "it does not come while somebody is at the raft");
        for (; clock < 240.0 && !lion.laid; clock += 0.1) lion.Step(clock, new List<SeaLionHears> { new() { who = 0, at = Raft + new Vector2(0f, 60f), able = true } }, null);
        Assert.IsTrue(lion.laid, "left alone, it comes ashore and lies on the oars");
    }

    [Test]
    public void ItsBedIsOnTheSandWithAWayToTheSeaPastTheRaft()
    {
        var laid = Laid;
        Assert.That(Beach(laid.bed), Is.InRange(SeaLionBed.Low, SeaLionBed.High));
        Assert.Greater((laid.bed - Raft).magnitude, 5f);
        for (float t = 0f; t <= 1f; t += 0.05f) Assert.Greater((Vector2.Lerp(laid.bed, laid.sea, t) - Raft).magnitude, 2.5f, "it does not climb over her");
        foreach (int side in new[] { -1, 1 }) Assert.Less((SeaLionBed.Oar(laid.bed, laid.down, side).at - laid.bed).magnitude, 0.8f);
        Assert.IsNull(SeaLionBed.Lay(p => p.y * 0.9f, _ => 5f, Raft, 1.8f), "no bed on a cliff");
        Assert.IsNull(SeaLionBed.Lay(_ => 1f, _ => 5f, Raft, 1.8f), "none with no sea");
    }

    [Test]
    public void ItsPosesFollowOneAnotherSmoothlyAndItSaysWhatItDoes()
    {
        var lion = Asleep();
        double clock = lion.said.since + 6.0;
        var bed = Laid.bed;
        AshorePose was = default;
        var seen = new HashSet<SeaLionDoes>();
        var heard = new List<HeardThing>();
        float most = 0f;
        for (int i = 0; i < 2600; i++)
        {
            clock += 0.05;
            float t = i * 0.05f;
            var crew = new List<SeaLionHears> { new() { who = 0, at = bed + new Vector2(t is > 30f and < 50f ? 3.4f : 8.5f, 0f), loud = t is > 25f and < 34f or > 60f and < 75f ? 4f : 0.1f, able = true } };
            lion.Step(clock, crew, null);
            var at = lion.said.At(clock);
            var pose = SeaLionMoves.Eased(was, SeaLionMoves.Pose(lion.said, clock, Beach(at), Vector3.up, crew[0].at), 0.05f);
            if (was.kind == AshoreKind.SeaLion)
            {
                most = Mathf.Max(most, Mathf.Abs(pose.fore - was.fore));
                Assert.Less((pose.at - was.at).magnitude, 0.6f);
                Assert.Less(Mathf.Abs(pose.fore - was.fore), 0.2f);
                Assert.Less(Mathf.Abs(pose.rest - was.rest), 0.3f);
            }
            was = pose;
            seen.Add(lion.said.does);
            SeaLionMoves.Hear(lion.said, clock - 0.05, clock, pose.at, heard);
        }
        Assert.IsTrue(seen.IsSupersetOf(new[] { SeaLionDoes.Sleeps, SeaLionDoes.Wakes, SeaLionDoes.Chases, SeaLionDoes.Returns }), string.Join(" ", seen));
        Assert.Greater(heard.Count(h => h.name == HeardHere.SeaLionBark), 8);
        Assert.Greater(heard.Count(h => h.name == HeardHere.SealBreath), 2);
    }

    [Test]
    public void SavedWhileItEatsAndOpenedAgainItTakesNothingElse()
    {
        var lion = Asleep();
        double clock = lion.said.since + 2.0;
        lion.Says(SeaLionDoes.Eats, clock, lion.said.bed, 0f);
        lion.said.thing = 140;
        string kept = lion.said.Text;
        var opened = new SeaLionRule();
        opened.Opens(kept, clock);
        Assert.AreEqual(SeaLionDoes.Eats, opened.said.does);
        for (double t = clock; opened.said.does == SeaLionDoes.Eats && t < clock + 60.0; t += 0.1)
        {
            opened.Step(t, new List<SeaLionHears>(), null);
            Assert.AreEqual(-1, opened.ate, "things have other numbers once a save is opened");
        }
        Assert.AreEqual(SeaLionDoes.Leaves, opened.said.does);
        opened.Opens("", clock);
        Assert.IsFalse(opened.said.Here);
    }
}
