// The people who make way (#149, PeopleMakeWay, WayNotice, WayGround) on small made-up ground: a walker met head on steps aside in time and is back on the way within two seconds, one with a load calls first and holds the line, one who sits only draws the feet in, in a lane too narrow for two somebody waits, a runner is let by, nobody follows the clock less exactly when no player is near, the signs are few and never the same twice running, somebody met twice greets sooner, and a frame allocates nothing.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class PeopleMakeWayTests
{
    const float Dt = 1f / 30f;

    sealed class Few : IWayPeople
    {
        public readonly List<(Vector2 at, float turn, float pace, WayWho who)> all = new();

        public int Count => all.Count;

        public WayStood At(int i, float t)
        {
            var (at, turn, pace, who) = all[i];
            float a = turn * Mathf.Deg2Rad;
            var p = at + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * (pace * t);
            return new WayStood { at = new Vector3(p.x, 0f, p.y), turn = turn, walks = pace > 0f, who = who };
        }
    }

    sealed class Met
    {
        public float nearest = 99f, aside, behind, asideAt = -1f, least = 99f;
        public bool waited;
        public readonly List<(int who, WaySign sign, float at)> signs = new();
        public PeopleMakeWay way;
    }

    static Met Walk(Few folk, WayGround ground, System.Func<float, (Vector2 at, Vector2 going)?> player, float seconds, PeopleMakeWay way = null, float from = 0f, System.Action<float, PeopleMakeWay> each = null, bool dark = false)
    {
        var m = new Met { way = way ?? new PeopleMakeWay(4, folk.Count, ground) };
        var players = new WayPlayer[1];
        var clock = new Vector3[folk.Count];
        var was = new WaySign[folk.Count];
        for (int f = 0; f <= seconds / Dt; f++)
        {
            float t = from + f * Dt;
            var p = player(t - from);
            for (int i = 0; i < clock.Length; i++) clock[i] = folk.At(i, t).at;
            if (p is { } q) players[0] = new WayPlayer { at = new Vector3(q.at.x, 0f, q.at.y), going = q.going };
            m.way.Step(folk, clock, t, Dt, players, p == null ? 0 : 1, dark);
            each?.Invoke(t - from, m.way);
            for (int i = 0; i < folk.Count; i++)
            {
                var a = m.way.Of(i);
                var at = a.on ? a.at : clock[i];
                if (a.on && a.sign != was[i] && a.sign != WaySign.None) m.signs.Add((i, a.sign, t - from));
                was[i] = a.on ? a.sign : WaySign.None;
                if (p is { } r) m.nearest = Mathf.Min(m.nearest, new Vector2(at.x - r.at.x, at.z - r.at.y).magnitude);
                float off = Off(folk, m.way, i, t);
                if (off > 0.1f && m.asideAt < 0f) m.asideAt = t - from;
                m.aside = Mathf.Max(m.aside, off);
                m.behind = Mathf.Max(m.behind, a.behind);
                m.waited |= a.waits;
            }
        }
        return m;
    }

    static float Off(Few folk, PeopleMakeWay way, int i, float t)
    {
        var a = way.Of(i);
        if (!a.on) return 0f;
        var own = folk.At(i, t - a.behind).at;
        return new Vector2(a.at.x - own.x, a.at.z - own.z).magnitude;
    }

    static readonly WayGround open = WayCost.Open(30);

    static WayGround Lane(float half) => WayCost.Open(30, (x, _) => Mathf.Abs((x + 0.5f) * WayGround.Cell - 15f) > half);

    static (Vector2, Vector2)? Straight(Vector2 from, Vector2 going, float t) => (from + going * t, going);

    [Test]
    public void AWalkerMetHeadOnStepsAsideInTimeAndIsBackWithinTwoSeconds()
    {
        for (int seed = 0; seed < 6; seed++)
        {
            var folk = new Few();
            folk.all.Add((new Vector2(15f, 5f), 0f, 1.2f, WayWho.Walker));
            float leaves = 0f;
            var m = Walk(folk, open, t => t < 6f ? Straight(new Vector2(15f + 0.05f * seed, 20f), new Vector2(0f, -1.4f), t) : null, 8f, new PeopleMakeWay(seed, 1, open), 0f, (t, w) =>
            {
                if (t >= 7.98f) leaves = Off(folk, w, 0, t);
            });
            Assert.Greater(m.nearest, 0.6f, $"seed {seed}");
            Assert.Greater(m.aside, 0.3f);
            Assert.Less(m.aside, 1.3f);
            Assert.Less(m.asideAt, 5.2f, "early, not at the last step");
            Assert.Less(leaves, 0.05f, "back on the way two seconds after");
            Assert.Less(m.behind, 1.5f);
        }
    }

    [Test]
    public void SomebodyWithALoadCallsAndHoldsTheLineLonger()
    {
        Met Meet(WayWho who)
        {
            var folk = new Few();
            folk.all.Add((new Vector2(15f, 5f), 0f, 1.1f, who));
            return Walk(folk, open, t => Straight(new Vector2(15f, 20f), new Vector2(0f, -1.3f), t), 9f);
        }
        Met loaded = Meet(WayWho.Loaded), free = Meet(WayWho.Walker);
        Assert.IsTrue(loaded.signs.Any(s => s.sign == WaySign.Mind));
        Assert.IsFalse(free.signs.Any(s => s.sign == WaySign.Mind));
        Assert.Greater(loaded.asideAt, free.asideAt + 0.3f);
        Assert.Greater(loaded.nearest, PeopleMakeWay.PlayerApart);
    }

    [Test]
    public void SomebodyWhoSitsOnlyDrawsTheFeetIn()
    {
        var folk = new Few();
        folk.all.Add((new Vector2(15f, 15f), 0f, 0f, WayWho.Sitter));
        float most = 0f, last = 1f;
        var m = Walk(folk, open, t => Straight(new Vector2(11f, 15.9f), new Vector2(1.2f, 0f), t), 9f, null, 0f, (_, w) =>
        {
            most = Mathf.Max(most, w.Of(0).feetIn);
            last = w.Of(0).feetIn;
        });
        Assert.AreEqual(0f, m.aside);
        Assert.AreEqual(1f, most);
        Assert.AreEqual(0f, last);
    }

    [Test]
    public void WhereTheWayIsTooNarrowForTwoSomebodyWaitsBeforeIt()
    {
        var ground = WayCost.Open(30, (x, z) => (z + 0.5f) * WayGround.Cell is > 10f and < 18f && Mathf.Abs((x + 0.5f) * WayGround.Cell - 15f) > 0.42f);
        var folk = new Few();
        folk.all.Add((new Vector2(15f, 6f), 0f, 1.1f, WayWho.Walker));
        float farthest = 0f;
        var m = Walk(folk, ground, t => Straight(new Vector2(15f, 19f), new Vector2(0f, -1.3f), t), 13f, null, 0f, (t, w) =>
        {
            if (t < 6f) farthest = Mathf.Max(farthest, w.Of(0).on ? w.Of(0).at.z : 0f);
        });
        Assert.IsTrue(m.waited);
        Assert.Greater(m.nearest, PeopleMakeWay.PlayerApart);
        Assert.Less(farthest, 10.5f, "waits outside, not in the middle");
    }

    [Test]
    public void ARunnerIsLetByAndOneWhoStandsInTheLaneIsWalkedRound()
    {
        var folk = new Few();
        folk.all.Add((new Vector2(15f, 5f), 0f, 1.1f, WayWho.Walker));
        folk.all.Add((new Vector2(15.3f, 9f), 90f, 0f, WayWho.Stander));
        var runs = Walk(folk, open, t => Straight(new Vector2(15.1f, 26f), new Vector2(0f, -3.6f), t), 7f);
        Assert.Greater(runs.nearest, PeopleMakeWay.PlayerApart);
        folk.all.RemoveAt(1);
        var stands = Walk(folk, Lane(1.3f), _ => (new Vector2(15f, 12f), Vector2.zero), 14f, null, 0f, (t, w) =>
        {
            if (t > 13.9f) Assert.Greater(w.Of(0).on ? w.Of(0).at.z : 99f, 14f, "past them, not stuck");
        });
        Assert.Greater(stands.nearest, PeopleMakeWay.PlayerApart);
    }

    [Test]
    public void WithNobodyNearTheyAreExactlyWhereTheClockHasThem()
    {
        var folk = new Few();
        folk.all.Add((new Vector2(5f, 5f), 0f, 1.1f, WayWho.Walker));
        folk.all.Add((new Vector2(9f, 5f), 40f, 0f, WayWho.Stander));
        var m = Walk(folk, open, _ => (new Vector2(28f, 28f), Vector2.zero), 6f);
        Assert.AreEqual(0f, m.aside);
        Assert.AreEqual(0f, m.behind);
        Assert.IsEmpty(m.signs);
    }

    static Few Market()
    {
        var folk = new Few();
        for (int i = 0; i < 80; i++)
        {
            float a = i * 2.39996f, r = 1.15f * Mathf.Sqrt(i + 2f);
            folk.all.Add((new Vector2(15f + Mathf.Cos(a) * r, 15f + Mathf.Sin(a) * r), i * 77f, 0f, i % 9 == 4 ? WayWho.Stander | WayWho.Child : i % 5 == 0 ? WayWho.Worker : i % 3 == 0 ? WayWho.Sitter : WayWho.Stander));
        }
        return folk;
    }

    [Test]
    public void InAMarketOfEightyAFewNoticeAtATimeAndNobodyDoesTheSameTwiceRunning()
    {
        var folk = Market();
        var last = new Dictionary<int, WaySign>();
        int most = 0;
        (Vector2, Vector2) Round(float t) => (new Vector2(15f + 6f * Mathf.Cos(t * 0.2f), 15f + 6f * Mathf.Sin(t * 0.2f)), new Vector2(-Mathf.Sin(t * 0.2f), Mathf.Cos(t * 0.2f)) * 1.2f);
        var m = Walk(folk, open, t => Round(t), 180f, null, 0f, (_, w) => most = Mathf.Max(most, Enumerable.Range(0, 80).Count(i => w.Of(i).on && w.Of(i).sign is not WaySign.None and not WaySign.Mind)), true);
        Assert.LessOrEqual(most, WayNotice.MostAtOnce);
        foreach (var (who, sign, at) in m.signs)
        {
            if (last.TryGetValue(who, out var was)) Assert.AreNotEqual(was, sign, $"{who} at {at:0.0}");
            last[who] = sign;
        }
        var kinds = m.signs.GroupBy(s => s.sign).ToDictionary(g => g.Key, g => g.Count());
        TestContext.Out.WriteLine($"{m.signs.Count} signs in three minutes: {string.Join(", ", kinds.Select(k => $"{k.Key} {k.Value}"))}");
        Assert.GreaterOrEqual(kinds.Count, 5);
        Assert.Greater(m.signs.Count, 30);
        Assert.Less(m.signs.Count, 200);
        CollectionAssert.Contains(kinds.Keys, WaySign.Lamp);
    }

    [Test]
    public void SomebodyMetTwiceTodayGreetsSooner()
    {
        float First(int met)
        {
            float sum = 0f;
            for (int seed = 0; seed < 40; seed++)
            {
                var notice = new WayNotice(seed, 1);
                float far = 9f;
                for (float t = 0f; far > 0.5f; t += Dt, far -= 1.3f * Dt)
                    if (notice.Pick(0, WayWho.Stander, WayComes.Ahead, far, met, false, 0, t).sign != WaySign.None) break;
                sum += far;
            }
            return sum / 40f;
        }
        Assert.Greater(First(2), First(1) + 1f);
    }

    [Test]
    public void TheWaysGroundIsReadAsItWasWritten()
    {
        var ground = Lane(1.1f);
        using var to = new MemoryStream();
        ground.Write(to);
        var read = WayGround.Read(to.ToArray());
        for (int k = 0; k < 400; k++)
        {
            var p = new Vector2(12f + Seeded.Unit(1, k) * 6f, Seeded.Unit(2, k) * 30f);
            Assert.AreEqual(ground.Clear(p), read.Clear(p));
            Assert.AreEqual(ground.Floor(p, -1f), read.Floor(p, -1f));
        }
        Assert.AreEqual(0f, read.Clear(new Vector2(17f, 9f)));
        Assert.AreEqual(1.1f, read.Clear(new Vector2(15f, 9f)), 0.16f);
    }

    [Test]
    public void AFrameOfAHundredAndFiftyAndFourPlayersAllocatesNothing()
    {
        var cost = WayCost.Of(600);
        TestContext.Out.WriteLine(cost);
        Assert.AreEqual(0, cost.bytes);
        Assert.Greater(cost.asked, 60);
    }
}
