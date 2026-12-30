using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The coal and the mast played by two over a bad line made here (150 to 250 ms each way, a fifth of the messages lost), each machine with its own copy, its own player at once and its friend as they were a while ago, the hands closing and opening as buttons do: the coal comes to the beacon and burns there on both, the mast to its crutches on both, and nobody is pulled off their feet by a friend seen late.
public class UsesOnTheLineTests
{
    sealed class Flat : IGroundBetween
    {
        public float Ground(Vector3 at) => 0f;
        public float Sea(Vector3 at) => -5f;
        public Vector3? Stops(Vector3 from, Vector3 to) => null;
    }

    const float Dt = 1f / 30f, Late = 0.15f;
    static readonly Flat flat = new();

    sealed class Player
    {
        public int who;
        public BetweenTwo things = new();
        public CoalByHand coal;
        public MastByTwo mast;
        public readonly HandsBetween hands = new();
        public Vector3 at;
        public float yaw;
        public bool left, right;
        public Vector3 look = Vector3.forward;
        public readonly List<(double when, Vector3 at, float yaw)> was = new();
        public HandsOfOne Body => HandsAt.Of(who, at + Vector3.up * 1.6f, yaw);

        public HandsOfOne SeenAt(double when)
        {
            var then = was.LastOrDefault(w => w.when <= when);
            return then.when == 0 ? Body : HandsAt.Of(who, then.at + Vector3.up * 1.6f, then.yaw);
        }
    }

    sealed class Line
    {
        readonly System.Random chance;
        readonly List<(double at, Action comes)> under = new();

        public Line(int seed) => chance = new System.Random(seed);

        public void Sends(double now, Action comes)
        {
            if (chance.NextDouble() > 0.2) under.Add((now + Late + 0.1 * chance.NextDouble(), comes));
        }

        public void Brings(double now)
        {
            var come = under.Where(m => m.at <= now).OrderBy(m => m.at).ToList();
            under.RemoveAll(m => m.at <= now);
            foreach (var m in come) m.comes();
        }
    }

    static (Player host, Player friend, double took) Plays(int seed, float most, Action<Player> makes, Action<Player, Player, double> does, Func<Player, bool> done)
    {
        var line = new Line(seed);
        var two = new[] { new Player { who = 0 }, new Player { who = 1 } };
        foreach (var p in two)
        {
            makes(p);
            p.hands.May = (x, h) => p.coal == null || p.coal.May(x, h);
            p.things.Becomes(p.who, p.who == 0, 100);
        }
        double now = 100;
        for (int tick = 0; now < 100 + most && !two.All(done); now += Dt, tick++)
        {
            line.Brings(now);
            foreach (var p in two) p.was.Add((now, p.at, p.yaw));
            foreach (var p in two)
            {
                var other = two[1 - p.who];
                var crew = new[] { p.Body, other.SeenAt(now - Late - 0.05) };
                p.things.Step(now, crew, flat);
                does(p, other, now);
                p.hands.Step(p.things, new HandsSeen { left = p.left, right = p.right, freeLeft = true, freeRight = true, able = true, eyes = p.at + Vector3.up * 1.6f, look = p.look, body = p.Body }, now);
                p.coal?.Step(now, Dt, p.Body, Quaternion.Euler(0f, p.yaw, 0f) * Vector3.forward);
                p.mast?.Step(now, crew);
            }
            if (tick % 3 != 0) continue;
            if (two[1].things.Asked() is { } asks) line.Sends(now, () => two[0].things.Hears(1, asks, now));
            var told = two[0].things.Told();
            line.Sends(now, () => two[1].things.Hears(told));
        }
        return (two[0], two[1], now - 100);
    }

    [Test]
    public void TheCoalComesToTheBeaconOnBothMachines([NUnit.Framework.Range(1, 8)] int seed)
    {
        Vector3 fire = new(0f, 0.42f, 0f), beacon = new(0f, 0.7f, BetweenSites.CoalWay);
        var (host, friend, took) = Plays(seed, 240f, p =>
        {
            p.coal = new CoalByHand(p.things, fire, beacon);
            p.at = new Vector3(p.who * 0.9f - 0.45f, 0f, -0.6f);
        }, (p, other, now) =>
        {
            var x = p.coal.coal;
            var g = x.grips[0];
            int cool = p.coal.Heat(p.who, 0) <= p.coal.Heat(p.who, 1) ? 0 : 1;
            bool pulse = (now + p.who * 0.13) % 0.5 < 0.25, mine = g.who == p.who;
            float side = p.who * 0.9f - 0.45f, z = mine ? p.at.z + 1f : g.Held ? x.a.z - 0.2f : x.a.z - 0.5f;
            p.at = Vector3.MoveTowards(p.at, new Vector3(side, 0f, Mathf.Min(z, BetweenSites.CoalWay)), 2.6f * Dt);
            p.look = (x.EndAt(0, now) - (p.at + Vector3.up * 1.6f)).normalized;
            bool wants = p.coal.Heat(p.who, cool) < 0.4f && (g.Held ? p.coal.Heat(g.who, g.hand) > (mine ? 0.75f : 0.45f) : !x.Sunk);
            (p.left, p.right) = (wants && pulse && cool == 0, wants && pulse && cool == 1);
        }, p => p.coal.Lit);
        TestContext.Out?.WriteLine($"seed {seed}: the coal {took:0} s");
        Assert.That((host.coal.Lit, friend.coal.Lit), Is.EqualTo((true, true)), $"{took:0} s, {host.coal.coal.a}");
    }

    [Test]
    public void TheMastComesToItsCrutchesOnBothMachinesAndNobodyIsDragged([NUnit.Framework.Range(1, 8)] int seed)
    {
        float swings = 0f;
        var (host, friend, took) = Plays(seed, 120f, p =>
        {
            p.mast = new MastByTwo(p.things, new Vector3(0f, 0.1f, 0f), Vector3.forward, new[] { new Vector3(1f, 0f, 9f), new Vector3(-1f, 0f, 14f), new Vector3(1.1f, 0f, 19f) }, new[] { new Vector3(1.2f, 6f, 9f), new Vector3(-1.2f, 6f, 14f), new Vector3(1.2f, 6f, 19f) }, new Vector3(0f, 0f, BetweenSites.MastWay));
            p.at = new Vector3(0f, 0f, p.who == 0 ? -3.2f : 1.8f);
        }, (p, other, now) =>
        {
            p.look = (p.mast.mast.End(p.who) - (p.at + Vector3.up * 1.6f)).normalized;
            p.left = now > 100.5;
            if (!p.mast.mast.ByTwo) return;
            var going = new Vector3(Mathf.Clamp(-p.at.x, -1f, 1f), 0f, p.who == 0 ? 2f : 2.4f) * Dt;
            var walks = p.mast.Walks(going, p.Body, other.SeenAt(now - Late - 0.05).Palm(2), Dt);
            swings = Mathf.Max(swings, (walks - going).magnitude / Dt);
            p.at += walks;
        }, p => p.mast.Stepped);
        TestContext.Out?.WriteLine($"seed {seed}: the mast {took:0} s, the feet moved at most {swings:0.0} m/s beside their own going");
        Assert.That((host.mast.Stepped, friend.mast.Stepped), Is.EqualTo((true, true)), $"{took:0} s, {host.mast.mast.Middle}");
        Assert.That(swings, Is.LessThan(LongCarry.DrawsMost + 0.1f));
        Assert.That(host.mast.nuts.Select(n => n.stays), Is.EqualTo(friend.mast.nuts.Select(n => n.stays)));
        Assert.That(host.mast.nuts.All(n => n.stays), Is.True, "a straight walk knocks nothing, though the friend is seen late");
    }
}
