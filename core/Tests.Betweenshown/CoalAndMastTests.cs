using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The two uses of a thing between two, played by script on one machine that keeps the things: the coal goes from a fire to a beacon by hands that grow too hot and dies on the ground; the mast goes between palms to its crutches, and a hard knock brings a nut down on a head.
public class CoalAndMastTests
{
    sealed class Flat : IGroundBetween
    {
        public float Ground(Vector3 at) => 0f;
        public float Sea(Vector3 at) => at.x > 20f ? 1f : -5f;
        public Vector3? Stops(Vector3 from, Vector3 to) => null;
    }

    const float Dt = 1f / 30f;
    static readonly Flat flat = new();
    static readonly Vector3 fire = new(0f, 0.5f, 0f), beacon = new(0f, 0.7f, BetweenSites.CoalWay);

    static HandsOfOne Body(int who, float x, float z, float yaw = 0f) => HandsAt.Of(who, new Vector3(x, 1.6f, z), yaw);

    static HandAsk Takes(SharedThing x, int hand, HandsOfOne by, double now, int end = 0) => new() { deed = HandDeed.Take, thing = x.id, end = end, hand = hand, seen = x.grips[end].turn, from = by.chest, moment = now };

    [Test]
    public void OneAloneBurnsBothHandsAndTwoBringItThere()
    {
        foreach (int many in new[] { 1, 2 })
        {
            var things = new BetweenTwo();
            var coal = new CoalByHand(things, fire, beacon);
            double now = 0;
            float z = 0f;
            for (; now < 60 && !coal.Lit; now += Dt)
            {
                var crew = Enumerable.Range(0, many).Select(w => Body(w, w * 0.9f - 0.4f, z)).ToArray();
                things.Step(now, crew, flat);
                coal.Step(now, Dt, crew[0], Vector3.forward);
                var g = coal.coal.grips[0];
                if (g.Held) z += 2.6f * Dt;
                bool wants = !g.Held && !coal.coal.flies || g.Held && coal.Heat(g.who, g.hand) > 0.8f;
                if (!wants) continue;
                var cool = (from w in Enumerable.Range(0, many) from h in new[] { 0, 1 } orderby coal.Heat(w, h) select (w, h)).First();
                if (!g.Held) z = Mathf.MoveTowards(z, coal.coal.a.z - 0.3f, 2.6f * Dt);
                if (coal.Heat(cool.w, cool.h) < CoalByHand.TooHot) HandsOnThings.Does(things.things, cool.w, Takes(coal.coal, cool.h, crew[cool.w], now), 0f);
            }
            if (many == 2) Assert.That((coal.Lit, coal.coal.stays, coal.Burnt), Is.EqualTo((true, true, 0)), $"two bring it, {now:0} s, to {z:0} m");
            else Assert.That(coal.Lit, Is.False, $"one alone cannot, but did in {now:0} s");
        }
    }

    [Test]
    public void AHandLetsGoAndTheCoalDiesOnTheGroundAndGlowsAnewInTheFire()
    {
        var things = new BetweenTwo();
        var coal = new CoalByHand(things, fire, beacon);
        var me = new[] { Body(0, 0f, 0f) };
        things.Take(coal.coal, 0, ThingGrip.Left, me[0].chest, 0);
        double fell = -1, back = -1;
        for (double now = 0; now < 12; now += Dt)
        {
            things.Step(now, me, flat);
            coal.Step(now, Dt, me[0], Vector3.forward);
            if (fell < 0 && !coal.coal.Held) fell = now;
            if (fell >= 0 && back < 0 && coal.InTheFire) back = now;
        }
        Assert.That(fell, Is.EqualTo(1f / CoalByHand.Burns).Within(0.1));
        Assert.That(coal.Burnt, Is.EqualTo(1));
        Assert.That(back - fell, Is.GreaterThan(CoalByHand.Dies).And.LessThan(CoalByHand.Dies + 1.5));
        Assert.That((coal.coal.mark, coal.Heat(0, 0), coal.Lit), Is.EqualTo((1f, 0f, false)));
        Assert.That(coal.May(coal.coal, 0), Is.True);
    }

    [Test]
    public void AHotHandIsRefusedAndTrembles()
    {
        var things = new BetweenTwo();
        var coal = new CoalByHand(things, fire, beacon);
        var me = new[] { Body(0, 0f, 0f) };
        Assert.That(coal.Trembles(0, 0, 3), Is.EqualTo(Vector3.zero));
        things.Take(coal.coal, 0, ThingGrip.Left, me[0].chest, 0);
        for (double now = 0; now < 1.9; now += Dt) coal.Step(now, Dt, me[0], Vector3.forward);
        Assert.That((coal.May(coal.coal, 0), coal.May(coal.coal, 1)), Is.EqualTo((false, true)));
        Assert.That(coal.Trembles(0, 0, 3).magnitude, Is.GreaterThan(0.001f));
    }

    static MastByTwo Grove(BetweenTwo things) => new(things, new Vector3(0f, 0.1f, 0f), Vector3.forward, new[] { new Vector3(0.9f, 0f, 9f), new Vector3(-0.9f, 0f, 14f) }, new[] { new Vector3(1.2f, 6f, 9f), new Vector3(-1.2f, 6f, 14f) }, new Vector3(0f, 0f, 24f));

    static (Vector3 a, Vector3 b) Carries(BetweenTwo things, MastByTwo mast, System.Func<float, float> aside, float seconds, System.Action<double, HandsOfOne[]> sees = null)
    {
        Vector3 a = new(0f, 1.6f, -3f), b = new(0f, 1.6f, 2f);
        bool taken = false;
        for (double now = 0; now < seconds; now += Dt)
        {
            var crew = new[] { HandsAt.Of(0, a, 0f), HandsAt.Of(1, b, 0f) };
            things.Step(now, crew, flat);
            mast.Step(now, crew);
            sees?.Invoke(now, crew);
            if (!taken)
            {
                taken = things.Take(mast.mast, 0, ThingGrip.Both, crew[0].chest, now) && HandsOnThings.Does(things.things, 1, Takes(mast.mast, ThingGrip.Both, crew[1], now, 1), 0f);
                Assert.That(taken, Is.True);
                continue;
            }
            if (mast.Stepped) break;
            var (pa, pb) = (crew[0].Palm(2), crew[1].Palm(2));
            a += mast.Walks(new Vector3(Mathf.Clamp(aside(a.z) - a.x, -1f, 1f), 0f, 2.2f) * Dt, crew[0], pb, Dt);
            b += LongCarry.Walks(new Vector3(Mathf.Clamp(aside(b.z) - b.x, -1f, 1f), 0f, 2.2f) * Dt, pb, pa, 5f, Dt);
        }
        return (a, b);
    }

    [Test]
    public void StraightBetweenThePalmsItComesToItsCrutchesAndNothingFalls()
    {
        var things = new BetweenTwo();
        var mast = Grove(things);
        Carries(things, mast, _ => 0f, 30f);
        Assert.That(mast.Stepped, Is.True);
        Assert.That(mast.nuts.All(n => n.stays), Is.True);
        Assert.That(mast.mast.Middle, Is.EqualTo(new Vector3(0f, MastByTwo.CrutchHigh, 24f)).Using<Vector3>((p, q) => (p - q).magnitude < 0.001f ? 0 : 1));
        Assert.That(mast.mast.Held, Is.False);
    }

    [Test]
    public void WalkedIntoAPalmANutComesDownOnAHeadOnce()
    {
        var things = new BetweenTwo();
        var mast = Grove(things);
        int hits = 0;
        float shook = 0f;
        Carries(things, mast, z => z > 7.5f ? 3f : 0f, 8f, (now, crew) =>
        {
            shook = Mathf.Max(shook, Mathf.Abs(mast.Shaking(0, now)));
            if (mast.Hits(crew[0].chest + Vector3.up * 0.5f) || mast.Hits(crew[1].chest + Vector3.up * 0.5f)) hits++;
        });
        Assert.That(mast.nuts[0].stays, Is.False, "the first palm lost its nut");
        Assert.That(shook, Is.GreaterThan(0.2f));
        Assert.That(hits, Is.LessThanOrEqualTo(2));
        Assert.That(mast.Hits(mast.nuts[0].a), Is.False, "a nut that lies hits nobody");
    }

    [Test]
    public void APalmLosesItsNutAfterAnEarlierSaveIsOpenedToo()
    {
        var things = new BetweenTwo();
        var mast = Grove(things);
        mast.Step(500, new HandsOfOne[0]);
        WentBack.Tell(500, 0, (one, was, now) => one.ClockWentBack(was, now));
        things.Loads("", 0);
        Carries(things, mast, z => z > 7.5f ? 3f : 0f, 8f);
        Assert.That(mast.nuts[0].stays, Is.False);
    }

    [Test]
    public void APalmWhoseNutWasShakenDownHasNoneAfterALoadEither()
    {
        var things = new BetweenTwo();
        var mast = Grove(things);
        Carries(things, mast, z => z > 7.5f ? 3f : 0f, 12f, (now, crew) => mast.Fallen(0));
        Assert.That(mast.nuts[0].stays && mast.nuts[0].mark == 1f, Is.True, "the world has it, and its palm is bare");
        var opened = new BetweenTwo();
        var again = Grove(opened);
        opened.Loads(things.Saved, 100);
        Assert.That(again.nuts.Select(n => (n.stays, n.mark)), Is.EqualTo(mast.nuts.Select(n => (n.stays, n.mark))));
    }

    [Test]
    public void ANutOnTheGroundIsHandedToTheWorldOnceAndItsPalmHasNoMore()
    {
        var things = new BetweenTwo();
        var mast = Grove(things);
        Assert.That(mast.Fallen(0), Is.Null, "it hangs");
        var fell = new List<Vector3>();
        Carries(things, mast, z => z > 7.5f ? 3f : 0f, 12f, (now, crew) =>
        {
            if (mast.Fallen(0) is { } at) fell.Add(at);
        });
        Assert.That(fell.Count, Is.EqualTo(1));
        Assert.That((fell[0].y, mast.nuts[0].stays), Is.EqualTo((MastByTwo.Nut.lies, true)));
    }

    [Test]
    public void NobodyWalksTheMastThroughATrunk()
    {
        var things = new BetweenTwo();
        var mast = Grove(things);
        things.Take(mast.mast, 0, ThingGrip.Both, new Vector3(0f, 1f, -2.5f), 0);
        var at = new Vector3(-3f, 1.6f, 8.5f);
        for (int i = 0; i < 300; i++)
        {
            var me = HandsAt.Of(0, at, 90f);
            at += mast.Walks(Vector3.right * (1.5f * Dt), me, null, Dt);
            things.Step(i * Dt, new[] { me }, flat);
        }
        var hands = HandsAt.Of(0, at, 90f).Palm(2);
        foreach (var palm in mast.palms) Assert.That(new Vector2(hands.x - palm.x, hands.z - palm.z).magnitude, Is.GreaterThan(MastByTwo.Trunk));
    }

    [Test]
    public void TheHandsOnTheMastLieApartOnTheirOwnSides()
    {
        var things = new BetweenTwo();
        var mast = Grove(things);
        for (float yaw = 0f; yaw < 360f; yaw += 30f)
        {
            var body = Quaternion.Euler(0f, yaw, 0f);
            for (int end = 0; end < 2; end++)
            {
                var (left, right) = (HandsAt.On(mast.mast, end, 0, yaw).on, HandsAt.On(mast.mast, end, 1, yaw).on);
                Assert.That((left - right).magnitude, Is.GreaterThan(0.2f));
                Assert.That(Vector3.Dot(right - left, body * Vector3.right), Is.GreaterThan(-0.001f), $"yaw {yaw}, end {end}");
            }
        }
    }
}
