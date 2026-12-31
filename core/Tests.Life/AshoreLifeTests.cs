// The animals ashore (#246) on made-up ground, with no island raised: each where the seed, the hour and the clock put it, no faster than it can go; each fleeing its own way; two machines that saw the same crew a little late and a little off holding nearly the same animals; the hush; the hand's four deeds; and every body whole in every pose.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class AshoreLifeTests
{
    const int N = 201;
    const float Step = 2f, Half = 200f, Hour = 50f;

    sealed class Mound : IMadeGround
    {
        public static float High(Vector2 p)
        {
            float r = p.magnitude / 150f;
            return r < 1f ? 1f + 34f * Mathf.Pow(1f - r, 1.4f) + 1.6f * Mathf.Sin(p.x * 0.05f) * Mathf.Cos(p.y * 0.06f) * (1f - r) : 1f - (r - 1f) * 22f;
        }

        public float Shape(Vector2 local, out float coral, out float rock, out float ashore)
        {
            coral = rock = 0f;
            ashore = 150f - local.magnitude;
            return High(local);
        }

        public MadeLook UnderAt(Vector2 local, out float sand)
        {
            sand = 0f;
            return GroundAt(local);
        }

        public MadeLook GroundAt(Vector2 p) => (p - new Vector2(-60f, 50f)).magnitude < 9f ? MadeLook.Lake : High(p) < 0f ? MadeLook.Sea : p.magnitude > 132f ? MadeLook.Beach : MadeLook.Mid;

        public Vector3 WayAt(Vector2 local) => Vector3.zero;
        public Color Look(MadeLook look) => Color.white;
        public Color Look(MadeLook look, Vector2 local) => Color.white;
        public Color LookAt(Vector2 local) => Color.white;
        public Color Stone(IslandRocks.Kind kind) => Color.white;
        public float Peak => 35f;
        public IReadOnlyList<WornPath> WornPaths(int seed) => Array.Empty<WornPath>();
    }

    static AshoreGround Ground(string biome, int seed = 7, float radius = 150f)
    {
        var heights = new float[N * N];
        for (int j = 0; j < N; j++)
            for (int i = 0; i < N; i++) heights[j * N + i] = Mound.High(new Vector2(-Half + i * Step, -Half + j * Step));
        var planted = new PlantedIsland { biome = biome, seed = seed, weatherFrom = new Vector2(0.8f, 0.6f), peak = 35f, view = Vector2.zero };
        planted.trodden.Add(new List<Vector2> { new(0f, -143f), new(0f, -90f), new(4f, -40f), Vector2.zero });
        var tall = new List<PlantedPiece>();
        for (int k = 0; k < 26; k++)
        {
            float a = k * 2.4f, r = 50f + k * 2.6f;
            var p = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r;
            tall.Add(new PlantedPiece { kind = IslandPlant.ButtressTree, at = new Vector3(p.x, Mound.High(p), p.y), high = 1f, size = 1f, stem = 0.6f });
        }
        return new AshoreGround(planted, new Mound(), heights, N, Step, Half, radius, tall, new List<Vector3>());
    }

    static readonly string[] Biomes = { "downs", "thorn", "birdmount", "pines", "palms", "jungle", "mangrove", "organ", "cone", "moor" };

    static AshoreLife Life(string biome, int seed = 7, float radius = 150f) => new(Ground(biome, seed, radius), Hour, _ => 18f, new Vector2(3000f, 1000f), new Vector2(60f, -260f));

    static AshoreNow At(double clock, float hour0 = 0f) => new() { clock = clock, hour = Mathf.Repeat(hour0 + (float)(clock / Hour), 24f), hourSeconds = Hour, wind = new Vector2(4f, 1f) };

    static IEnumerable<(AshoreLife life, AshoreHerd herd)> EveryKind()
    {
        var met = new HashSet<AshoreKind>();
        foreach (var biome in Biomes)
        {
            var life = Life(biome);
            foreach (var h in life.herds)
                if (met.Add(h.kind)) yield return (life, h);
        }
        Assert.AreEqual(12, met.Count, "twelve kinds live on the ten kinds of island");
    }

    static float Fastest(AshoreKind kind) => kind switch
    {
        AshoreKind.Gull => 16f, AshoreKind.Puffin => 17f, AshoreKind.FruitBat => 24f, AshoreKind.Lark => 13f, AshoreKind.Deer => 4f, AshoreKind.Goat => 3f, AshoreKind.Rabbit => 5f, AshoreKind.Seal => 3f, AshoreKind.Firefly => 2f, _ => 3.5f,
    };

    [Test]
    public void TheSameAnimalsStandInTheSamePlaces()
    {
        foreach (var biome in Biomes)
        {
            AshoreLife a = Life(biome), b = Life(biome);
            Assert.AreEqual(a.herds.Count, b.herds.Count);
            for (int i = 0; i < a.herds.Count; i++)
                for (int k = 0; k < a.herds[i].count; k++)
                {
                    var now = At(12345.6);
                    Assert.IsTrue(a.herds[i].Pose(k, now).at.Equals(b.herds[i].Pose(k, now).at));
                }
        }
    }

    [Test]
    public void NoneJumpsInAWholeDay()
    {
        foreach (var (_, h) in EveryKind())
            for (int k = 0; k < Mathf.Min(h.count, 4); k++)
            {
                var was = h.Place(k, 0.0, At(0.0), 0f);
                float most = 0f;
                double when = 0;
                for (double t = 0.1; t < Hour * 25; t += 0.1)
                {
                    var at = h.Place(k, t, At(t), 0f);
                    float pace = (at - was).magnitude / 0.1f;
                    was = at;
                    if (pace <= most) continue;
                    most = pace;
                    when = t;
                }
                Assert.Less(most, Fastest(h.kind), $"{h.kind} {k} at {when:0.0} s, hour {when / Hour % 24:0.0}");
            }
    }

    [Test]
    public void NoneStandsUnderTheGroundOrInTheSea()
    {
        foreach (var (life, h) in EveryKind())
            for (int k = 0; k < h.count; k++)
                for (double t = 0; t < Hour * 24; t += 7.3)
                {
                    var p = h.Place(k, t, At(t), 0f);
                    float ground = life.ground.Height(new Vector2(p.x, p.z));
                    Assert.Greater(p.y, ground - 0.02f, $"{h.kind} {k}");
                    if (h.kind != AshoreKind.Seal) Assert.Greater(p.y, 0f, $"{h.kind} {k} in the sea");
                }
    }

    [Test]
    public void SteppingFromNothingIsQuick()
    {
        var life = Life("downs");
        life.Step(At(3.0e6), new AshoreTrack());
        foreach (var h in life.herds) Assert.AreEqual(AshoreTrack.TickOf(3.0e6), h.stepped);
    }

    static void Walk(AshoreLife life, AshoreTrack crew, double from, double till, Func<double, Vector2> at, float hour0 = 0f)
    {
        for (long t = AshoreTrack.TickOf(from); t <= AshoreTrack.TickOf(till); t++)
        {
            double clock = t * (double)AshoreTrack.Tick;
            crew.Begin(t);
            crew.Put(t, 0, at(clock));
            life.Step(At(clock, hour0), crew);
        }
    }

    [Test]
    public void EachFleesWhenRunAtAndComesBackWhenLeft()
    {
        foreach (var (life, h) in EveryKind())
        {
            if (h.flees <= 0f) continue;
            foreach (var other in life.herds) other.Forget();
            var crew = new AshoreTrack();
            double noon = Hour * 10 + 24 * Hour * 100;
            var calm = h.Place(1, noon, At(noon), 0f);
            var there = new Vector2(calm.x, calm.z);
            var way = new Vector2(1f, 0.3f).normalized;
            Walk(life, crew, noon - 20, noon, c => there + way * (float)((noon - c) * 4.0));
            float gone = h.Gone(1, noon + 1);
            Assert.Greater(gone, h.kind == AshoreKind.Crab ? -1f : 0.1f * h.flees, $"{h.kind} run at");
            Walk(life, crew, noon + 0.25, noon + 90, c => there + way * 400f);
            Assert.Less(h.Gone(1, noon + 90), 0.02f, $"{h.kind} left alone for a minute and a half");
        }
    }

    [Test]
    public void CreepingGetsNearerThanRunning()
    {
        foreach (var (life, h) in EveryKind())
        {
            if (h.flees <= 0f || h.kind == AshoreKind.Firefly) continue;
            float Nearest(float pace)
            {
                foreach (var other in life.herds) other.Forget();
                var crew = new AshoreTrack();
                double start = Hour * 10 + 24 * Hour * 100;
                var calm = h.Place(1, start, At(start), 0f);
                var from = new Vector2(calm.x, calm.z) + new Vector2(0f, 1f) * (h.far * 2f + 4f);
                for (float gone = 0f; gone < h.far * 2f + 4f; gone += pace * AshoreTrack.Tick)
                {
                    double clock = start + gone / pace;
                    Walk(life, crew, clock, clock, _ => from - new Vector2(0f, gone));
                    if (h.Gone(1, clock + 0.25) > 0.02f * h.flees) return h.far * 2f + 4f - gone;
                }
                return 0f;
            }
            Assert.Less(Nearest(0.5f), Nearest(4.4f), h.kind.ToString());
        }
    }

    [Test]
    public void TwoMachinesHoldNearlyTheSameAnimals()
    {
        var off = new Dictionary<AshoreKind, List<float>>();
        foreach (var biome in Biomes)
        {
            AshoreLife a = Life(biome), b = Life(biome);
            AshoreTrack ca = new(), cb = new();
            double start = 24 * Hour * 50 + 9 * Hour;
            var stops = a.herds.Select(h => h.home + new Vector2(1f, 2f)).Append(a.ground.landing).ToList();
            float[] when = new float[stops.Count + 1];
            for (int i = 0; i < stops.Count; i++) when[i + 1] = when[i] + 6f + (stops[(i + 1) % stops.Count] - stops[i]).magnitude / (i % 2 == 0 ? 1.5f : 4f);
            Vector2 Crew(double c)
            {
                float t = Mathf.Repeat((float)(c - start), when[^1]);
                int i = 0;
                while (t >= when[i + 1]) i++;
                return Vector2.Lerp(stops[i], stops[(i + 1) % stops.Count], Mathf.Clamp01((t - when[i]) / (when[i + 1] - when[i] - 6f)));
            }
            for (double c = start; c < start + 240; c += AshoreTrack.Tick)
            {
                double clock = Math.Floor(c * 4) / 4;
                int n = (int)((clock - start) * 4);
                Walk(a, ca, clock, clock, Crew);
                Walk(b, cb, clock, clock, x => Crew(x - 0.2) + new Vector2(Seeded.Unit(3, n) - 0.5f, Seeded.Unit(4, n) - 0.5f) * 0.4f);
                if (n < 40) continue;
                var now = At(clock);
                for (int i = 0; i < a.herds.Count; i++)
                    for (int k = 0; k < a.herds[i].count; k++)
                    {
                        AshorePose p = a.herds[i].Pose(k, now), q = b.herds[i].Pose(k, now);
                        if (p.gone && q.gone) continue;
                        if (!off.TryGetValue(p.kind, out var list)) off[p.kind] = list = new List<float>();
                        list.Add((p.at - q.at).magnitude);
                    }
            }
        }
        foreach (var (kind, list) in off.OrderBy(x => x.Key))
        {
            list.Sort();
            TestContext.Out.WriteLine($"{kind}: 9 in 10 within {list[(int)(list.Count * 0.9f)] * 100:0} cm, 99 in 100 within {list[(int)(list.Count * 0.99f)] * 100:0} cm, at most {list[^1] * 100:0} cm");
        }
        foreach (var (kind, list) in off.OrderBy(x => x.Key))
        {
            float most = list[^1], usual = list[(int)(list.Count * 0.99f)];
            Assert.Less(usual, kind is AshoreKind.Deer or AshoreKind.Seal ? 4f : 2.5f, kind.ToString());
            Assert.Less(most, kind is AshoreKind.Deer or AshoreKind.Goat or AshoreKind.Gull ? 9f : 6f, kind.ToString());
        }
    }

    [Test]
    public void OneWhoCameLateAgreesWithinAMinute()
    {
        AshoreLife a = Life("cone"), b = Life("cone");
        AshoreTrack ca = new(), cb = new();
        double start = 24 * Hour * 50 + 9 * Hour;
        var stands = new Vector2(a.herds[1].home.x + 6f, a.herds[1].home.y);
        Vector2 Crew(double c) => stands + new Vector2(Mathf.Cos((float)(c - start) * 0.1f), Mathf.Sin((float)(c - start) * 0.1f)) * 7f;
        Walk(a, ca, start, start + 40, Crew);
        for (double c = start + 40.25; c <= start + 100; c += AshoreTrack.Tick)
        {
            Walk(a, ca, c, c, Crew);
            Walk(b, cb, c, c, Crew);
        }
        for (int i = 0; i < a.herds.Count; i++)
            for (int k = 0; k < a.herds[i].count; k++) Assert.Less((a.herds[i].Pose(k, At(start + 100)).at - b.herds[i].Pose(k, At(start + 100)).at).magnitude, 0.05f, a.herds[i].kind.ToString());
    }

    static (AshoreLife life, T herd) Find<T>(AshoreKind kind) where T : AshoreHerd
    {
        foreach (var biome in Biomes)
        {
            var life = Life(biome);
            if (life.herds.Find(h => h.kind == kind) is T found) return (life, found);
        }
        throw new InvalidOperationException(kind.ToString());
    }

    [Test]
    public void TheCrabsGoUnderBeforeTheWeather()
    {
        var (_, crabs) = Find<CrabBeach>(AshoreKind.Crab);
        AshoreNow fair = At(Hour * 18), comes = fair;
        comes.coming = 0.7f;
        Assert.GreaterOrEqual(Enumerable.Range(0, crabs.count).Count(k => !crabs.Pose(k, fair).gone), crabs.count / 2);
        Assert.AreEqual(0, Enumerable.Range(0, crabs.count).Count(k => !crabs.Pose(k, comes).gone));
    }

    [Test]
    public void TheGoatsWayIsTheEasyOne()
    {
        var (life, goats) = Find<WalkingHerd>(AshoreKind.Goat);
        var g = life.ground;
        Vector2 from = goats.trail.At(0f), to = goats.trail.At(goats.trail.length);
        float Steepest(Func<float, Vector2> at)
        {
            float most = 0f;
            for (int k = 0; k + 4 < 200; k += 2)
            {
                Vector2 a = at(k / 200f), b = at((k + 4) / 200f);
                most = Mathf.Max(most, Mathf.Abs(g.Height(b) - g.Height(a)) / Mathf.Max((b - a).magnitude, 0.01f));
            }
            return most;
        }
        Assert.LessOrEqual(Steepest(t => goats.trail.At(t * goats.trail.length)), Steepest(t => Vector2.Lerp(from, to, t)) + 0.03f);
    }

    [Test]
    public void TheGeeseScoldAStrangerAfterDarkOnly()
    {
        var (life, geese) = Find<WalkingHerd>(AshoreKind.Goose);
        float Loud(float hour)
        {
            double at = 24 * Hour * 20 + hour * Hour;
            foreach (var h in life.herds) h.Forget();
            var there = geese.Place(1, at, At(at), 0f);
            Walk(life, new AshoreTrack(), at - 4, at, _ => new Vector2(there.x + 5f, there.z));
            return geese.Voice(1, At(at), geese.Alert(1, at));
        }
        Assert.Greater(Loud(22f), 0.8f);
        Assert.Less(Loud(12f), 0.05f);
    }

    [Test]
    public void AtAHushNothingSings()
    {
        foreach (var (life, h) in EveryKind())
        {
            double clock = Hour * (h.kind is AshoreKind.Frog or AshoreKind.Firefly or AshoreKind.FruitBat ? 21 : 10) + 24 * Hour * 3;
            var now = At(clock);
            now.hushes = new[] { new AshoreHush { from = clock - 10, till = clock + 30, at = h.home, reach = 300f } };
            for (int k = 0; k < h.count; k++)
            {
                Assert.Less(h.Voice(k, now, h.Alert(k, clock)), 0.01f, h.kind.ToString());
                if (h.kind == AshoreKind.Firefly) Assert.IsTrue(h.Pose(k, now).gone);
                if (h.kind == AshoreKind.Lark) Assert.Less(h.Pose(k, now).at.y - life.ground.Height(new Vector2(h.Pose(k, now).at.x, h.Pose(k, now).at.z)), 0.1f);
            }
            var after = At(clock + 60);
            after.hushes = now.hushes;
            if (h.kind == AshoreKind.Frog) Assert.Greater(Enumerable.Range(0, h.count).Max(k => h.Voice(k, after, 0f)), 0.8f, "they begin again");
        }
    }

    [Test]
    public void ACrabIsLiftedFromBehindAndNipsFromTheFront()
    {
        var (_, crabs) = Find<CrabBeach>(AshoreKind.Crab);
        var pose = crabs.Pose(0, At(Hour * 18));
        pose.gone = false;
        Assert.AreEqual(AshoreDeed.Lifted, AshoreHeld.Close(crabs, 0, pose, pose.at - pose.Ahead * 0.2f));
        Assert.AreEqual(AshoreDeed.Nipped, AshoreHeld.Close(crabs, 0, pose, pose.at + pose.Ahead * 0.2f));
        Assert.AreEqual(AshoreDeed.None, AshoreHeld.Close(crabs, 0, pose, pose.at + pose.Ahead * 2f));
    }

    [Test]
    public void TheRopedGoatFollowsAndWalksHomeWhenLetGo()
    {
        var (life, goats) = Find<WalkingHerd>(AshoreKind.Goat);
        int herd = life.herds.IndexOf(goats), k = goats.roped;
        double start = 24 * Hour * 10 + 10 * Hour;
        var at = goats.Place(k, start, At(start), 0f);
        var from = new Vector2(at.x, at.z);
        var crew = new AshoreTrack();
        Walk(life, crew, start - 5, start, _ => from);
        Assert.IsTrue(life.Told(new AshoreTold { herd = herd, which = k, deed = AshoreDeed.Led, take = true, clock = start }));
        Assert.IsFalse(life.Told(new AshoreTold { herd = herd, which = k, deed = AshoreDeed.Led, take = true, who = 1, clock = start + 1 }), "held already");
        Vector2 Leads(double c) => from + new Vector2(1f, 0f) * (float)((c - start) * 1.2);
        Walk(life, crew, start, start + 20, Leads);
        var led = life.Pose(herd, k, At(start + 20), crew);
        Assert.AreEqual(AshoreHeld.Rope_, (new Vector2(led.at.x, led.at.z) - Leads(start + 20)).magnitude, 0.4f);
        Assert.IsTrue(life.Told(new AshoreTold { herd = herd, which = k, deed = AshoreDeed.Led, take = false, clock = start + 20, at = new Vector2(led.at.x, led.at.z) }));
        Assert.Less((life.Pose(herd, k, At(start + 20.1), crew).at - led.at).magnitude, 0.6f);
        Walk(life, crew, start + 20, start + 120, _ => from + new Vector2(300f, 0f));
        Assert.AreEqual(0, life.held.Count);
    }

    [Test]
    public void AFriendWhoComesAshoreLateHearsOfTheGoatOnTheRopeAndHearingItTwiceChangesNothing()
    {
        var (host, goats) = Find<WalkingHerd>(AshoreKind.Goat);
        var (late, _) = Find<WalkingHerd>(AshoreKind.Goat);
        int herd = host.herds.IndexOf(goats), k = goats.roped;
        double start = 24 * Hour * 10 + 10 * Hour;
        var at = goats.Place(k, start, At(start), 0f);
        var from = new Vector2(at.x, at.z);
        Vector2 Leads(double c) => from + new Vector2(1f, 0f) * (float)(Math.Max(0.0, c - start) * 1.2);
        AshoreTrack crew = new(), crewLate = new();
        Walk(host, crew, start - 5, start, Leads);
        var taken = new AshoreTold { herd = herd, which = k, deed = AshoreDeed.Led, take = true, clock = start };
        Assert.IsTrue(host.Told(taken));
        Walk(host, crew, start, start + 30, Leads);
        Walk(late, crewLate, start + 20, start + 30, Leads);
        Assert.IsNull(late.HeldOf(herd, k), "the taking was told before the friend was there");
        Assert.IsFalse(host.Told(taken), "told again it changes nothing where it is known");
        Assert.IsTrue(late.Told(taken));
        Walk(host, crew, start + 30, start + 40, Leads);
        Walk(late, crewLate, start + 30, start + 40, Leads);
        Assert.Less((host.Pose(herd, k, At(start + 40), crew).at - late.Pose(herd, k, At(start + 40), crewLate).at).magnitude, 1f);
        Assert.AreEqual(1, late.held.Count);
    }

    [TestCase(AshoreKind.Crab, AshoreDeed.Lifted)]
    [TestCase(AshoreKind.Goat, AshoreDeed.Led)]
    [TestCase(AshoreKind.Goose, AshoreDeed.Egg)]
    public void WhatWasTakenLaterIsNotHeldWhenAnEarlierSaveIsOpened(AshoreKind kind, AshoreDeed deed)
    {
        var (life, h) = Find<AshoreHerd>(kind);
        int herd = life.herds.IndexOf(h), k = kind == AshoreKind.Goat ? ((WalkingHerd)h).roped : 0, eggs = (h as WalkingHerd)?.eggs ?? 0;
        double start = 24 * Hour * 10 + 10 * Hour;
        Assert.IsTrue(life.Told(new AshoreTold { herd = herd, which = k, deed = deed, take = true, clock = start }));
        life.Step(At(start - 1), new AshoreTrack());
        Assert.AreEqual(1, life.held.Count, "a friend's clock may be a little behind");
        life.ClockWentBack(start - 1, start - 300);
        life.Step(At(start - 300), new AshoreTrack());
        Assert.IsEmpty(life.held);
        Assert.AreEqual(eggs, (h as WalkingHerd)?.eggs ?? 0);
    }

    [TestCase(0)]
    [TestCase(3)]
    [TestCase(9)]
    [TestCase(41)]
    public void AFriendWhoseLineFellOftenHoldsAnimalsAsAnybodyDoes(int who)
    {
        int seat = AshoreTrack.Seat(who);
        foreach (var (kind, deed) in new[] { (AshoreKind.Crab, AshoreDeed.Lifted), (AshoreKind.Goat, AshoreDeed.Led), (AshoreKind.Goose, AshoreDeed.Egg) })
        {
            var (life, h) = Find<AshoreHerd>(kind);
            int herd = life.herds.IndexOf(h), k = h is WalkingHerd goats && kind == AshoreKind.Goat ? goats.roped : 0;
            double start = 24 * Hour * 10 + 10 * Hour;
            var crew = new AshoreTrack();
            var hand = life.Pose(herd, k, At(start), crew).at + Vector3.up;
            for (long t = AshoreTrack.TickOf(start); t <= AshoreTrack.TickOf(start + 2); t++)
            {
                crew.Begin(t);
                crew.Put(t, seat, new Vector2(hand.x, hand.z));
            }
            life.hands[seat] = hand;
            Assert.IsTrue(life.Told(new AshoreTold { herd = herd, which = k, deed = deed, take = true, who = who, clock = start }), $"{kind}");
            Assert.DoesNotThrow(() => life.Draw(new AshoreBody(), hand + Vector3.back * 4f, Vector3.forward, -1f, At(start + 2), crew), $"{kind} in the hand of player {who}");
            Assert.IsTrue(life.Told(new AshoreTold { herd = herd, which = k, deed = deed, take = false, who = who, clock = start + 2, at = new Vector2(hand.x, hand.z) }));
        }
    }

    [Test]
    public void TheGoatOfAFriendWhoLeftCanBeLedByWhoIsStillThere()
    {
        var (life, goats) = Find<WalkingHerd>(AshoreKind.Goat);
        int herd = life.herds.IndexOf(goats), k = goats.roped;
        double start = 24 * Hour * 10 + 10 * Hour;
        var crew = new AshoreTrack();
        Walk(life, crew, start - 5, start, _ => goats.nest);
        life.hands[1] = Vector3.zero;
        life.Told(new AshoreTold { herd = herd, which = k, deed = AshoreDeed.Led, take = true, who = 1, clock = start });
        life.LetGoOfTheGone(At(start + 8), crew);
        Assert.IsTrue(life.HeldOf(herd, k).Holds, "a friend who is there keeps hold, their line still or not");
        life.hands[1] = null;
        life.LetGoOfTheGone(At(start + 10), crew);
        Assert.IsTrue(life.HeldOf(herd, k).Holds);
        life.LetGoOfTheGone(At(start + 12), crew);
        Assert.IsFalse(life.HeldOf(herd, k).Holds);
        Assert.IsTrue(life.Told(new AshoreTold { herd = herd, which = k, deed = AshoreDeed.Led, take = true, who = 0, clock = start + 13 }));
    }

    [Test]
    public void AnEggTakenIsGoneForAFriendWhoComesLateAndForAnIslandMadeAgain()
    {
        var (life, geese) = Find<WalkingHerd>(AshoreKind.Goose);
        var (crabs, crab) = Find<AshoreHerd>(AshoreKind.Crab);
        const long downs = 71, palms = -8812345678901L;
        int herd = life.herds.IndexOf(geese), eggs = geese.eggs;
        double start = 24 * Hour * 10 + 10 * Hour;
        AshoreKept host = new(), friend = new();
        friend.Hears(new AshoreTold { island = downs, herd = herd, deed = AshoreDeed.Egg, take = true, who = 0, clock = start - 900 });
        void Told(AshoreTold one)
        {
            host.Hears(one);
            if (one.island == downs) life.Told(one);
        }
        void Egg(double at, bool take, Vector2 where, int who = 0) => Told(new AshoreTold { island = downs, herd = herd, deed = AshoreDeed.Egg, take = take, who = who, clock = at, at = where });
        Egg(start, true, default);
        Egg(start, true, default);
        Egg(start + 9, false, geese.nest + new Vector2(40f, 0f));
        life.Step(At(start + 60), new AshoreTrack());
        Egg(start + 60, true, default, 2);
        Egg(start + 66, false, geese.nest, 2);
        Told(new AshoreTold { island = palms, herd = crabs.herds.IndexOf(crab), which = 1, deed = AshoreDeed.Lifted, take = true, who = 2, clock = start + 70 });
        Told(new AshoreTold { island = palms, herd = crabs.herds.IndexOf(crab), which = 0, deed = AshoreDeed.Nipped, take = true, who = 2, clock = start + 71 });
        Assert.AreEqual((eggs - 1, 4, 1), (geese.eggs, host.Of(downs).Count, host.Of(palms).Count));
        friend.Takes(host.Text);
        Assert.AreEqual(host.Text, friend.Text, "the host's whole and nothing of one's own");
        var (late, theirs) = Find<WalkingHerd>(AshoreKind.Goose);
        late.Anew(friend.Of(downs));
        Assert.AreEqual(eggs - 1, theirs.eggs, "one is gone, and the one laid back is there");
        late.Anew(friend.Of(downs));
        Assert.AreEqual(eggs - 1, theirs.eggs, "told again, nothing changes");
        crabs.Anew(friend.Of(palms));
        Assert.IsTrue(crabs.HeldOf(crabs.herds.IndexOf(crab), 1).Holds, "a crab in somebody's hand is in it");
        friend.Takes("");
        late.Anew(friend.Of(downs));
        Assert.AreEqual(eggs, theirs.eggs, "one's own save: every nest full");
    }

    [Test]
    public void AGoatLetGoFarFromHomeIsStillOnHerWayBackForWhoComesLate()
    {
        var (host, goats) = Find<WalkingHerd>(AshoreKind.Goat);
        var (late, _) = Find<WalkingHerd>(AshoreKind.Goat);
        int herd = host.herds.IndexOf(goats), k = goats.roped;
        double start = 24 * Hour * 10 + 10 * Hour, let = start + 120, now = let + 70;
        var from = host.Pose(herd, k, At(let), new AshoreTrack()).at;
        var far = new Vector2(from.x, from.z) + Vector2.ClampMagnitude(-new Vector2(from.x, from.z) * 10f, 140f);
        var kept = new AshoreKept();
        kept.Hears(new AshoreTold { herd = herd, which = k, deed = AshoreDeed.Led, take = true, clock = start - 60 });
        kept.Hears(new AshoreTold { herd = herd, which = k, deed = AshoreDeed.Led, take = false, clock = start - 50, at = far });
        foreach (var one in new[] { new AshoreTold { herd = herd, which = k, deed = AshoreDeed.Led, take = true, clock = start }, new AshoreTold { herd = herd, which = k, deed = AshoreDeed.Led, take = false, clock = let, at = far } })
        {
            kept.Hears(one);
            host.Told(one);
        }
        Assert.AreEqual(2, kept.Of(0).Count, "the last time alone");
        var crew = new AshoreTrack();
        for (double c = let; c <= now; c += 1.0)
        {
            host.Pose(herd, k, At(c), crew);
            host.Step(At(c), crew);
        }
        late.Anew(kept.Of(0));
        late.Step(At(now), crew);
        Vector3 a = host.Pose(herd, k, At(now), crew).at, b = late.Pose(herd, k, At(now), crew).at;
        Assert.Less((a - b).magnitude, 0.01f);
        Assert.IsNotNull(late.HeldOf(herd, k), "more than a minute after");
        kept.Hears(new AshoreTold { herd = herd, which = k + 1, deed = AshoreDeed.Led, take = true, clock = let + AshoreKept.LongOver + 1 });
        Assert.AreEqual(1, kept.Of(0).Count, "long over, and kept no more");
    }

    [Test]
    public void WhenTheHostIsGoneTheFriendsGoatIsStillTheirsAndTheHostsIsLetGo()
    {
        var (life, goats) = Find<WalkingHerd>(AshoreKind.Goat);
        int herd = life.herds.IndexOf(goats), k = goats.roped, other = k == 0 ? 1 : 0;
        double start = 24 * Hour * 10 + 10 * Hour;
        var kept = new AshoreKept();
        var crew = new AshoreTrack();
        Walk(life, crew, start - 5, start, _ => goats.nest);
        long tick = AshoreTrack.TickOf(start);
        crew.Put(tick, 1, new Vector2(3f, 4f));
        foreach (var one in new[] { new AshoreTold { herd = herd, which = k, deed = AshoreDeed.Led, take = true, who = 1, clock = start - 1 }, new AshoreTold { herd = herd, which = other, deed = AshoreDeed.Led, take = true, who = 0, clock = start - 1 } })
        {
            kept.Hears(one);
            life.Told(one);
        }
        life.Becomes(1, 0, crew);
        kept.Becomes(1, 0);
        Assert.AreEqual((0, true, false), (life.HeldOf(herd, k).who, life.HeldOf(herd, k).Holds, life.HeldOf(herd, other).Holds));
        Assert.IsTrue(crew.At(tick, 0, out var at) && at == new Vector2(3f, 4f) && !crew.At(tick, 1, out _), "and one's own steps are one's own");
        Assert.AreEqual((1, 0, k), (kept.Of(0).Count, kept.Of(0)[0].who, kept.Of(0)[0].which));
    }

    [Test]
    public void TheGooseComesAfterHerEggAndForgivesItsReturn()
    {
        var (life, geese) = Find<WalkingHerd>(AshoreKind.Goose);
        Assert.IsTrue(geese.nests);
        int herd = life.herds.IndexOf(geese), eggs = geese.eggs;
        double start = 24 * Hour * 10 + 10 * Hour;
        var crew = new AshoreTrack();
        Walk(life, crew, start - 3, start, _ => geese.nest + new Vector2(0.5f, 0f));
        life.Told(new AshoreTold { herd = herd, which = 0, deed = AshoreDeed.Egg, take = true, clock = start });
        Assert.AreEqual(eggs - 1, geese.eggs);
        Walk(life, crew, start, start + 8, c => geese.nest + new Vector2(1f, 0f) * (0.5f + (float)(c - start)));
        var cross = life.Pose(herd, 0, At(start + 8), crew);
        Assert.Less((new Vector2(cross.at.x, cross.at.z) - geese.nest - new Vector2(8.5f, 0f)).magnitude, 1.6f, "at the thief's heels");
        Assert.AreEqual(1f, cross.own);
        life.Told(new AshoreTold { herd = herd, which = 0, deed = AshoreDeed.Egg, take = false, clock = start + 9, at = geese.nest });
        Assert.AreEqual(eggs, geese.eggs);
        life.Step(At(start + 10), crew);
        Assert.AreEqual(0, life.held.Count);
    }

    [Test]
    public void TheGullsComeToAFish()
    {
        var (_, gulls) = Find<GullShore>(AshoreKind.Gull);
        double clock = 24 * Hour * 10 + 10 * Hour;
        var now = At(clock + 14);
        var fish = gulls.home + new Vector2(4f, 3f);
        now.food = new[] { new AshoreFood { at = fish, since = clock } };
        for (int k = 0; k < gulls.count; k++)
        {
            var at = gulls.Pose(k, now).at;
            Assert.Less((new Vector2(at.x, at.z) - fish).magnitude, 4f);
        }
    }

    [Test]
    public void EveryBodyIsWholeInEveryPose()
    {
        foreach (AshoreKind kind in Enum.GetValues(typeof(AshoreKind)))
        {
            int nearMost = 0, farMost = 0;
            for (int n = 0; n < 200; n++)
            {
                float U(int k) => Seeded.Unit(n, k);
                var body = new AshoreBody();
                AshoreShapes.Put(body, new AshorePose { kind = kind, up = new Vector3(U(1) - 0.5f, 1f, U(2) - 0.5f), facing = U(3) * 6f, size = 1f, tint = U(4), stride = U(5) * 9f, go = U(6) * 2f, climb = U(7) - 0.5f, bow = U(8) * 2f - 1f, look = U(9) - 0.5f, rest = U(10), wings = U(11), beat = U(12) * 9f, roll = U(13) - 0.5f, own = U(14), fore = U(15), hind = U(16), paw = U(17), heard = U(18), lies = (int)(U(19) * 8.99f) - 4 }, new Vector3(0f, 1f, n % 2 == 0 ? 3f : 60f));
                Assert.Greater(body.Tris, 0);
                Assert.Less(body.Tris, 700, kind.ToString());
                for (int i = 0; i < body.corners; i++)
                {
                    Assert.Less(body.verts[i].magnitude, 3.2f, $"{kind} {n}");
                    Assert.AreEqual(1f, body.normals[i].magnitude, 0.02f, $"{kind} {n}");
                }
                for (int i = 0; i < body.indices; i++) Assert.Less(body.tris[i], body.corners);
                if (n % 2 == 0) nearMost = Mathf.Max(nearMost, body.Tris);
                else farMost = Mathf.Max(farMost, body.Tris);
            }
            TestContext.Out.WriteLine($"{kind}: at most {nearMost} triangles near, {farMost} far");
        }
    }

    [Test]
    public void AnIsletHasBirdsAndCrabsAndNoDeer()
    {
        foreach (var biome in Biomes)
        {
            var may = AshoreTable.Of(biome);
            Assert.IsTrue(may.Where(m => m.least < 25f).All(m => m.kind is AshoreKind.Crab or AshoreKind.Gull or AshoreKind.Puffin or AshoreKind.Frog or AshoreKind.Firefly), biome);
            Assert.IsTrue(may.Any(m => m.least < 25f && m.kind is AshoreKind.Crab or AshoreKind.Gull), biome);
            Assert.IsTrue(may.All(m => m.kind != AshoreKind.Deer || m.least >= 100f));
        }
        Assert.AreNotEqual(string.Join(",", Life("downs", 7).herds.Select(h => (h.kind, h.count))), string.Join(",", Life("downs", 12).herds.Select(h => (h.kind, h.count))), "two islands of a kind differ");
        for (var kind = AshoreKind.Crab; (int)kind < AshorePose.Count; kind++) Assert.IsNotEmpty(AshoreTable.Tells(kind).tells);
    }

    [Test]
    public void TheFrogsSingAfterDarkAndHushRoundWhoeverComes()
    {
        var ground = Ground("jungle");
        var life = new AshoreLife(ground, Hour, _ => 8f, null, null);
        var frogs = life.herds.OfType<FrogBank>().Single();
        List<HeardThing> Heard(float hour, Vector2? who)
        {
            foreach (var h in life.herds) h.Forget();
            var heard = new List<HeardThing>();
            var crew = new AshoreTrack();
            for (int k = 0; k < 400; k++)
            {
                double clock = 5000.0 + k * 0.05;
                long tick = AshoreTrack.TickOf(clock);
                if (tick != crew.Newest)
                {
                    crew.Begin(tick);
                    if (who is { } p) crew.Put(tick, 0, p);
                }
                var now = new AshoreNow { clock = clock, hour = hour, hourSeconds = Hour, held = true };
                life.Step(now, crew);
                if (k > 100) AshoreHeard.Hear(life, new Vector3(frogs.home.x + 12f, 2f, frogs.home.y), clock - 0.05, now, heard);
            }
            return heard.FindAll(h => h.name == HeardHere.Frog);
        }
        int alone = Heard(21f, null).Count;
        Assert.Greater(alone, 25);
        Assert.IsEmpty(Heard(12f, null), "not by day");
        Assert.Less(Heard(21f, frogs.home).Count, alone, "fewer round whoever stands there");
        Assert.Greater(Heard(21f, null).Select(h => h.pitch).Distinct().Count(), 10, "each its own voice");
    }

    [Test]
    public void GullsPutUpByTheCrewCircleOnBeatingWings()
    {
        var life = Life("birdmount");
        int herd = life.herds.FindIndex(h => h.kind == AshoreKind.Gull), count = life.herds[herd].count, flying = 0, still = 0;
        var crew = new AshoreTrack();
        var low = new float[count];
        var high = new float[count];
        var stood = new bool[count];
        long was = -1;
        double begins = 10 * Hour;
        for (int f = 0; f < 30 * 60; f++)
        {
            double clock = begins + f / 30.0;
            long tick = AshoreTrack.TickOf(clock);
            if (tick != was)
            {
                was = tick;
                crew.Begin(tick);
                crew.Put(tick, 0, life.herds[herd].home);
            }
            life.Step(At(clock), crew);
            bool ends = f % 90 == 0;
            for (int k = 0; k < count; k++)
            {
                var pose = life.Pose(herd, k, At(clock), crew);
                if (ends && f > 300 && !stood[k])
                {
                    flying++;
                    if (high[k] - low[k] < 1.5f) still++;
                }
                if (ends) (low[k], high[k], stood[k]) = (9f, -9f, false);
                stood[k] |= pose.wings < 0.95f;
                float lift = pose.go * Mathf.Sin(pose.beat);
                (low[k], high[k]) = (Mathf.Min(low[k], lift), Mathf.Max(high[k], lift));
            }
        }
        TestContext.Out.WriteLine($"{flying} stretches of three seconds circling over the crew, {still} on wings that hardly move");
        Assert.Greater(flying, 30);
        Assert.Less(still, flying / 10);
    }

    [Test]
    public void NoBirdOfAColonyHangsOnStiffWingsForLong()
    {
        foreach (var kind in BirdKind.All)
            for (int bird = 0; bird < 9; bird++)
            {
                float stiff = 0f, longest = 0f;
                for (float t = 0f; t < 60f; t += 0.1f)
                {
                    stiff = BirdWings.Depth(kind, BirdDoing.Soaring, false, false, bird, t) < 0.5f ? stiff + 0.1f : 0f;
                    longest = Mathf.Max(longest, stiff);
                }
                Assert.Less(longest, 6f, kind.name);
            }
    }
}
