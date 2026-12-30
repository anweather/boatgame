// What hands and feet are heard by (223, -ears): the table of pieces whole and in order, no piece twice running, no two steps alike, harder and heavier louder and deeper, the softer stuff duller, a step quicker when one goes faster, a creaking board always the same board, a deck firmer over a beam, two walkers clear and the rest one shuffle, rowers coming together, a hull that hits harder heard farther and once a blow, breath only when spent; and nothing of it on without the switch.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class HandsAndFeetTests
{
    static readonly float[] bank = Bank();

    static float[] Bank()
    {
        var made = new float[TouchPieces.Length];
        var m = new Maker { state = 223u };
        for (int i = 0; i < made.Length; i++) made[i] = 0.3f * m.White();
        return made;
    }

    static float Loudest(System.Action<List<TouchLaid>> lay, TouchSet? of = null)
    {
        var laid = new List<TouchLaid>();
        lay(laid);
        float most = 0f;
        foreach (var l in laid) if (of == null || l.set == of) most = Mathf.Max(most, l.loud);
        return most;
    }

    [Test]
    public void OffWithoutTheSwitch() => Assert.IsFalse(NewSounds.Ears);

    [Test]
    public void EveryPieceLiesInTheBankAfterTheLast()
    {
        Assert.AreEqual(System.Enum.GetValues(typeof(TouchSet)).Length, TouchPieces.All.Length);
        int end = 0;
        foreach (var row in TouchPieces.All)
        {
            Assert.AreEqual(0, row.Length % 3);
            Assert.GreaterOrEqual(row.Length, 6, "at least two pieces a set");
            for (int k = 0; k < row.Length; k += 3)
            {
                Assert.Greater(row[k], end);
                Assert.That(row[k + 2], Is.InRange(1, row[k + 1]));
                end = row[k] + row[k + 1];
            }
        }
        Assert.LessOrEqual(end, TouchPieces.Length);
    }

    [Test]
    public void NoPieceTwiceRunningAndEachHeard()
    {
        foreach (TouchSet set in System.Enum.GetValues(typeof(TouchSet)))
        {
            int n = TouchMixer.Pieces(set), last = -1;
            var heard = new HashSet<int>();
            for (int i = 0; i < 12 * n; i++)
            {
                int now = TouchMixer.Take(set, i);
                Assert.That(now, Is.InRange(0, n - 1));
                if (n > 2) Assert.AreNotEqual(last, now, $"{set} {i}");
                last = now;
                heard.Add(now);
            }
            Assert.AreEqual(n, heard.Count, set.ToString());
        }
    }

    [Test]
    public void NoTwoStepsAlikeAndNoneTooLoud()
    {
        var laid = new List<TouchLaid>();
        var into = new float[Noise.Rate];
        foreach (FootOn on in System.Enum.GetValues(typeof(FootOn)))
        {
            var seen = new HashSet<float>();
            for (int i = 0; i < 24; i++)
            {
                laid.Clear();
                StepsHeard.Lay(laid, new Footfall { on = on, speed = 1.4f, count = i, depth = 0.5f });
                int end = TouchMixer.Mix(HeldSamples.Of(bank), laid, into);
                float sum = 0f, most = 0f;
                for (int k = 0; k < end; k += 5)
                {
                    sum += into[k] * into[k];
                    most = Mathf.Max(most, Mathf.Abs(into[k]));
                }
                Assert.Greater(sum, 0f);
                Assert.LessOrEqual(most, 1f);
                Assert.IsTrue(seen.Add(sum), $"{on}: step {i} is one heard before");
            }
        }
    }

    [Test]
    public void FasterIsLouderAndCloser()
    {
        Assert.Greater(StepsHeard.Loud(3.2f), StepsHeard.Loud(1.4f));
        Assert.Greater(StepsHeard.Loud(1.4f), StepsHeard.Loud(0.6f));
        Assert.Less(StepsHeard.ToeAfter(3.2f), StepsHeard.ToeAfter(1.4f));
        Assert.Less(StepsHeard.ToeAfter(1.4f), StepsHeard.ToeAfter(0.6f));
        Assert.Greater(StepsGait.Stride(3f), StepsGait.Stride(1f));
    }

    [Test]
    public void ALandingIsLouderTheHigherTheFall()
    {
        float low = Loudest(l => StepsHeard.Lay(l, new Footfall { on = FootOn.Deck, drop = 1.5f })), high = Loudest(l => StepsHeard.Lay(l, new Footfall { on = FootOn.Deck, drop = 6f }));
        Assert.Greater(high, 1.3f * low);
    }

    [Test]
    public void ADeckIsHollowBetweenBeamsAndFirmOverOne()
    {
        Assert.AreEqual(1f, StepsHeard.OverBeam(0f), 1e-4f);
        Assert.AreEqual(0f, StepsHeard.OverBeam(0.5f * StepsHeard.BeamEach), 1e-4f);
        Assert.AreEqual(1f, StepsHeard.OverBeam(-StepsHeard.BeamEach), 1e-4f);
        float Hollow(float beam) => Loudest(l => StepsHeard.Lay(l, new Footfall { on = FootOn.Deck, speed = 1.4f, beam = beam }), TouchSet.DeckUnder);
        Assert.Greater(Hollow(0f), 3f * Hollow(1f));
    }

    [Test]
    public void ACreakingBoardIsAlwaysTheSameBoardAndRare()
    {
        int creaks = 0;
        for (int i = 0; i < 2000; i++)
        {
            var at = new Vector2(i * StepsHeard.BoardWide + 0.1f, 0.3f);
            float one = StepsHeard.CreakOf(3, at);
            Assert.AreEqual(one, StepsHeard.CreakOf(3, at + new Vector2(0.2f, 0.4f)));
            if (one > 0f) creaks++;
        }
        Assert.That(creaks / 2000f, Is.InRange(0.07f, 0.15f));
    }

    [Test]
    public void HarderIsLouderHeavierIsDeeperAndSofterIsDuller()
    {
        Assert.Greater(Touches.Loud(1f, 2f), Touches.Loud(1f, 1f));
        Assert.Greater(Touches.Loud(4f, 1f), Touches.Loud(1f, 1f));
        Assert.Less(Touches.Pitch(TouchStuff.Oak, 30f), Touches.Pitch(TouchStuff.Oak, 1f));
        Assert.Less(Touches.Cut(TouchStuff.Stone, TouchStuff.Cloth, 1f), Touches.Cut(TouchStuff.Stone, TouchStuff.Stone, 1f));
        Assert.Less(Touches.Cut(TouchStuff.Oak, TouchStuff.Oak, 0.3f), Touches.Cut(TouchStuff.Oak, TouchStuff.Oak, 2f));
    }

    [Test]
    public void EveryStuffAndOldNameHasASound()
    {
        foreach (TouchStuff stuff in System.Enum.GetValues(typeof(TouchStuff)))
            foreach (FootOn on in System.Enum.GetValues(typeof(FootOn)))
            {
                Assert.Greater(Loudest(l => Touches.TakeHold(l, stuff, 1f, 0.9f, 3)), 0f, stuff.ToString());
                Assert.Greater(Loudest(l => Touches.SetDown(l, stuff, 1f, HandStuffs.Under(on), 1f, 3)), 0f, stuff + " on " + on);
            }
        var laid = new List<TouchLaid>();
        foreach (var (_, recipe) in AskedRecipes.All)
        {
            laid.Clear();
            Assert.AreEqual(HandStuffs.Asked(recipe.name, laid, 2), laid.Count > 0, recipe.name);
        }
        Assert.IsTrue(HandStuffs.Asked("Trade: coins", laid, 0));
        Assert.IsFalse(HandStuffs.Asked("Bell: rung", laid, 0));
    }

    [Test]
    public void AWalkerStepsByTheirStrideAndOnceMoreToStop()
    {
        var gait = new StepsGait();
        int steps = 0;
        for (int i = 0; i < 300; i++) if (gait.Goes(1f / 60f, 1.4f / 60f, 0f, 0f, out _)) steps++;
        Assert.That(steps, Is.InRange(8, 11));
        int after = 0;
        float last = 0f;
        gait.Goes(1f / 60f, 0.2f, 0f, 0f, out _);
        for (int i = 0; i < 60; i++) if (gait.Goes(1f / 60f, 0f, 0f, 0f, out last)) after++;
        Assert.LessOrEqual(after, 1);
        gait.Rested();
        for (int i = 0; i < 60; i++) Assert.IsFalse(gait.Goes(1f / 60f, 0f, 0f, 0f, out _), "nobody standing still steps");
    }

    [Test]
    public void TwoWalkersClearAndTheRestOneShuffle()
    {
        var w = new WalkersHeard();
        const float dt = 1f / 30f;
        int most = 0, shuffles = 0, clearSteps = 0;
        for (int i = 0; i < 300; i++)
        {
            w.Begin();
            for (int p = 0; p < 8; p++)
            {
                var at = new Vector3(2f + p, 0f, Mathf.PingPong(1.3f * i * dt + p, 6f));
                w.Is(p, at, at, FootOn.Earth, Vector3.zero, dt);
            }
            if (w.End(dt)) shuffles++;
            int clear = 0;
            foreach (var x in w.All)
            {
                if (x.clear) clear++;
                if (x.clear && x.due) clearSteps++;
            }
            most = Mathf.Max(most, clear);
        }
        Assert.AreEqual(WalkersHeard.Clearly, most);
        Assert.AreEqual(6, w.Rest);
        Assert.That(clearSteps, Is.InRange(20, 45));
        Assert.That(shuffles, Is.InRange(15, 45));
        w.Begin();
        w.End(dt);
        Assert.IsEmpty(w.All);
    }

    [Test]
    public void RowersComeTogether()
    {
        Assert.AreEqual(0f, RowingHeard.Apart(0f, 0));
        Assert.Greater(RowingHeard.Apart(0f, 1), 0.15f);
        Assert.Less(RowingHeard.Apart(20f, 1), 0.05f);
        var laid = new List<TouchLaid>();
        RowingHeard.Stroke(laid, 3, 2.2f, 1f, true);
        Assert.IsFalse(laid.Exists(l => l.set == TouchSet.Oak), "a paddle has no pin");
        laid.Clear();
        RowingHeard.Stroke(laid, 3, 2.2f, 1f, false);
        Assert.IsTrue(laid.Exists(l => l.set == TouchSet.Oak));
        Assert.IsTrue(laid.Exists(l => l.set == TouchSet.Drip && l.at > 2.2f * RowingHeard.Pulls));
    }

    [Test]
    public void AHullIsHeardByHowHardAndOnceABlow()
    {
        Assert.Greater(HullsHeard.Hard(3f, 1f), HullsHeard.Hard(0.5f, 1f));
        Assert.Greater(HullsHeard.Reach(1f), HullsHeard.Reach(0.2f));
        Assert.IsTrue(HullsHeard.Strikes(1f, 5f, 0f, 1f));
        Assert.IsFalse(HullsHeard.Strikes(1f, 0.1f, HullsHeard.Hard(1f, 1f), 1f));
        Assert.IsTrue(HullsHeard.Strikes(3f, 0.1f, HullsHeard.Hard(1f, 1f), 1f));
        Assert.IsFalse(HullsHeard.Strikes(0.05f, 5f, 0f, 1f));
        foreach (HullMeets what in System.Enum.GetValues(typeof(HullMeets))) Assert.Greater(Loudest(l => HullsHeard.Struck(l, what, 1f, 1f, 1)), 0.2f);
        Assert.AreEqual(0f, Loudest(l => HullsHeard.Slid(l, HullMeets.Dock, 0.1f, 1f, 1)));
    }

    [Test]
    public void BreathOnlyWhenSpentAndAShiverOnlyInTheCold()
    {
        var body = new BodyHeard();
        var laid = new List<TouchLaid>();
        for (int i = 0; i < 600; i++)
        {
            body.Step(0.05f, false, false, false, 0f);
            body.Breathes(laid);
            body.Shivers(laid);
            body.Pulled(laid, 4f);
        }
        Assert.IsEmpty(laid);
        for (int i = 0; i < 200; i++)
        {
            body.Step(0.05f, false, true, false, 0f);
            body.Breathes(laid);
        }
        Assert.That(laid.Count, Is.InRange(3, 12));
        Assert.IsTrue(laid.TrueForAll(l => l.set == TouchSet.Breath));
        laid.Clear();
        for (int i = 0; i < 1200; i++)
        {
            body.Step(0.05f, false, false, false, 1f);
            body.Shivers(laid);
            body.Pulled(laid, 15f);
        }
        Assert.IsTrue(laid.Exists(l => l.set == TouchSet.Shiver) && laid.Exists(l => l.set == TouchSet.Cloak));
    }

    [Test]
    public void WhoFellIntoWaterOrTookALadderDoesNotLandAshoreLater()
    {
        var gait = new StepsGait { Falls = 6f };
        Assert.IsTrue(gait.Lands(out float drop), "off a dock onto sand");
        Assert.AreEqual(6f, drop);
        Assert.IsFalse(gait.Lands(out _), "once");
        gait.Falls = 6f;
        gait.Rested();
        Assert.IsFalse(gait.Lands(out _), "off a dock into the sea, and out of it later");
        gait.Falls = 6f;
        gait.Climbs(0.01f);
        Assert.IsFalse(gait.Lands(out _), "off a dock onto its ladder, and up");
    }
}
