// The sea by ear (-ears), its rules alone: water strikes a hull only when it climbs, harder the faster; a hull in still water is silent; wood groans by what it bears and louder before it breaks; a sail is quiet while full, flutters before it stops pulling, cracks when flogged and thumps once as it fills; five seas and not one turned up; a gust is heard over the tops before the rigging and in the rigging before the ears; a crest is heard once from where it breaks; no take follows itself, and the same minute is always the same.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class SeaByEarTests
{
    const float Dt = 1f / 60f;

    sealed class Heave
    {
        public float high, period = 3f, now;

        public void SampleMany(Vector3[] at, int n, float[] height, Vector3[] velocity)
        {
            for (int i = 0; i < n; i++)
            {
                height[i] = high * Mathf.Sin(2f * Mathf.PI * now / period + 0.6f * at[i].x);
                velocity[i] = Vector3.zero;
            }
        }
    }

    static List<EarShot> Afloat(float high, float seconds = 40f, float period = 3f, float roll = 0f, float strength = 0f, bool logs = true, Action<SeaByEar, float> each = null)
    {
        var ears = new SeaByEar();
        var felt = new BoatFelt { here = true };
        if (logs) felt.Shape(true, 4f, 2.4f, 1.4f, -0.3f);
        else felt.Shape(false, 30f, 8f, 1f, 0f);
        var sea = new Heave { high = high, period = period };
        var all = new List<EarShot>();
        for (float t = 0f; t < seconds; t += Dt)
        {
            sea.now = t;
            var turned = Quaternion.Euler(0f, 0f, roll * Mathf.Sin(2f * Mathf.PI * t / period));
            felt.Water(sea.SampleMany, Matrix4x4.TRS(Vector3.zero, turned, Vector3.one), Vector3.zero, Vector3.zero, Vector3.zero);
            felt.Rig(false, 0f, 0f, 0f);
            ears.Step(felt, new SeaFelt { ear = new Vector3(0f, 1.6f, -1f), wind = new Vector3(0f, 0f, 8f), gustAtEar = 1f, gustAtRig = 1f, gustFar = 1f, strength = strength, hs = high * 2f, ashore = 1f, lee = 1f, still = 1f, flying = -1f }, (_, n, into) => Array.Clear(into, 0, n), 1000.0 + t, Dt);
            all.AddRange(ears.shots.due);
            each?.Invoke(ears, t);
        }
        return all;
    }

    static readonly EarSound[] water = { EarSound.Lap, EarSound.Slap, EarSound.Blow };

    [Test]
    public void AHullInStillWaterIsSilent() => Assert.IsEmpty(Afloat(0f));

    [Test]
    public void TheFasterTheWaterClimbsTheHarderItStrikes()
    {
        var soft = Afloat(0.2f).Where(s => water.Contains(s.sound)).ToArray();
        var hard = Afloat(0.9f).Where(s => water.Contains(s.sound)).ToArray();
        Assert.IsNotEmpty(soft);
        Assert.IsTrue(soft.All(s => s.sound == EarSound.Lap));
        Assert.IsTrue(hard.Any(s => s.sound == EarSound.Slap || s.sound == EarSound.Blow));
        Assert.Greater(hard.Average(s => s.loud), 2f * soft.Average(s => s.loud));
        Assert.Greater(HullHeard.LoudOf(2f), HullHeard.LoudOf(1f));
    }

    [Test]
    public void AnchoredInASwellTheRaftIsNotSilentAndNotAClatter()
    {
        var heard = Afloat(0.35f, 60f, 4f, 5f);
        Assert.That(heard.Count, Is.InRange(15, 200));
        Assert.IsTrue(heard.Any(s => s.sound == EarSound.Groan));
    }

    [Test]
    public void TheSameMinuteIsHeardTheSame()
    {
        CollectionAssert.AreEqual(Afloat(0.6f, 20f, 3f, 6f), Afloat(0.6f, 20f, 3f, 6f));
    }

    [Test]
    public void WoodHoldsUntilItsLoadHasMovedByItsGrip()
    {
        var part = new Stick(1f, 0f);
        Assert.AreEqual(0f, part.Slip(5f, Dt));
        Assert.AreEqual(0f, part.Slip(5.9f, Dt));
        Assert.Greater(part.Slip(6.1f, Dt), 0f);
        Assert.AreEqual(0f, part.Slip(6.1f, Dt));
        Assert.Greater(part.Slip(5f, Dt), 0f);
    }

    static EarShot[] MastUnder(float strain, float sign)
    {
        var timbers = new TimbersHeard();
        var shots = new EarShots();
        var all = new List<EarShot>();
        for (float t = 0f; t < 30f; t += Dt)
        {
            timbers.Step(new TimberLoads { mast = strain + 0.05f * Mathf.Sin(t), mastSign = sign, corners = new float[4] }, Matrix4x4.identity, 4f, 2.4f, 1.4f, true, 10.0 + t, Dt, shots);
            shots.Take(10.0 + t);
            all.AddRange(shots.due.Where(s => s.sound == EarSound.Mast));
        }
        return all.ToArray();
    }

    [Test]
    public void AMastNearBreakingCreaksOftenerAndLouderThoughItsLoadIsSteady()
    {
        var easy = MastUnder(0.3f, 0f);
        var near = MastUnder(0.95f, 1f);
        Assert.Greater(near.Length, 2 * Math.Max(easy.Length, 1));
        Assert.Greater(near.Max(s => s.loud), easy.Select(s => s.loud).DefaultIfEmpty(0f).Max());
    }

    [Test]
    public void TheShipsFramesWorkOneAfterAnother()
    {
        var frames = Afloat(0.1f, 30f, 8f, 10f, logs: false).Where(s => s.sound == EarSound.Frame).ToArray();
        Assert.Greater(frames.Length, 8);
        Assert.Greater(frames.Select(s => Mathf.RoundToInt(s.at.z)).Distinct().Count(), 4);
        Assert.IsTrue(frames.Zip(frames.Skip(1), (a, b) => b.when - a.when).All(apart => apart > 0.1));
        Assert.IsFalse(Afloat(0.1f, 30f, 8f, 10f).Any(s => s.sound == EarSound.Frame), "a raft has none");
    }

    static (float flutter, List<EarShot> shots) Sailed(params (float angle, float seconds)[] way)
    {
        var sail = new SailHeard();
        var shots = new EarShots();
        var all = new List<EarShot>();
        double now = 10;
        foreach (var (angle, seconds) in way)
            for (float t = 0f; t < seconds; t += Dt)
            {
                now += Dt;
                sail.Step(8f, angle, 1f, true, Vector3.zero, now, Dt, shots);
                shots.Take(now);
                all.AddRange(shots.due);
            }
        return (sail.Flutter, all);
    }

    [Test]
    public void AFullSailIsQuietAndOnePointedTooHighFluttersBeforeItFlogs()
    {
        Assert.AreEqual(0f, Sailed((20f, 5f)).flutter);
        var (little, soon) = Sailed((20f, 2f), (10f, 3f));
        Assert.Greater(little, 0.05f);
        Assert.IsEmpty(soon);
        var (much, flogged) = Sailed((20f, 2f), (1f, 6f));
        Assert.Greater(much, 2f * little);
        Assert.That(flogged.Count(s => s.sound == EarSound.Crack), Is.InRange(5, 20));
    }

    [Test]
    public void AnEmptySailThumpsOnceAsItFills()
    {
        var heard = Sailed((1f, 3f), (20f, 5f)).shots;
        Assert.AreEqual(1, heard.Count(s => s.sound == EarSound.Fill));
        Assert.AreEqual(0, Sailed((20f, 5f)).shots.Count(s => s.sound == EarSound.Fill));
    }

    [Test]
    public void EachStateOfTheSeaHasItsOwnSoundAndAStillOneIsNearlyNothing()
    {
        Assert.AreEqual(4, new[] { 1.2f, 2.6f, 4f, 5.4f }.Select(s => Enumerable.Range(0, OpenSeaHeard.Seas).OrderByDescending(i => OpenSeaHeard.Loud(i, s, 1f)).First()).Distinct().Count());
        float All(float s, float hs) => Mathf.Sqrt(Enumerable.Range(0, OpenSeaHeard.Seas).Sum(i => OpenSeaHeard.Loud(i, s, hs) * OpenSeaHeard.Loud(i, s, hs)));
        Assert.Less(All(0f, 0.3f), 0.06f);
        for (float s = 0.2f; s < 6f; s += 0.1f)
        {
            Assert.GreaterOrEqual(All(s + 0.1f, 1f), All(s, 1f) - 1e-3f, $"at {s}");
            Assert.AreEqual(1f, Enumerable.Range(0, OpenSeaHeard.Seas).Sum(i => OpenSeaHeard.Share(i, s) * OpenSeaHeard.Share(i, s)), 1e-3f);
        }
        Assert.Less(OpenSeaHeard.InTheEars(1f), 0.01f);
    }

    [Test]
    public void AGustIsHeardOverTheTopsThenInTheRiggingThenInTheEars()
    {
        var drift = new Vector2(6f, -9f);
        var ear = new Vector3(30f, 2f, 50f);
        float At(Vector3 p, double t)
        {
            float x = p.x - drift.x * (float)(t - 1000), z = p.z - drift.y * (float)(t - 1000);
            return Mathf.Sin(0.05f * x + 0.03f * z) + 0.4f * Mathf.Sin(0.11f * z);
        }
        for (int i = 0; i < 20; i++)
        {
            double t = 1000 + 7 * i;
            Assert.AreEqual(At(ear, t + SeaByEar.EarsLead), At(SeaByEar.GustAsked(ear, drift, SeaByEar.EarsLead), t), 1e-3f);
            Assert.AreEqual(At(ear, t + SeaByEar.EarsLead + SeaByEar.RigLead), At(SeaByEar.GustAsked(ear, drift, SeaByEar.EarsLead + SeaByEar.RigLead), t), 1e-3f);
        }
        var wind = new Vector3(drift.x, 0f, drift.y);
        Assert.AreEqual(At(ear, 1000 + SeaByEar.TopsOff / drift.magnitude), At(SeaByEar.FarGustAsked(ear, wind), 1000), 1e-3f);
        Assert.Greater(SeaByEar.TopsOff / drift.magnitude, SeaByEar.EarsLead + SeaByEar.RigLead);
    }

    [Test]
    public void InATroughTheWindDropsAndABigWaveIsHeardComing()
    {
        Assert.AreEqual(1f, OpenSeaHeard.Exposed(-0.2f, 0.5f), 1e-3f);
        Assert.Less(OpenSeaHeard.Exposed(-3f, 6f), 0.7f);
        Assert.Greater(OpenSeaHeard.Exposed(3f, 6f), 1f);
        Assert.AreEqual(0f, OpenSeaHeard.Coming(0f, 1f, 1f));
        Assert.Greater(OpenSeaHeard.Coming(-2f, 4f, 6f), 0.5f);
        Assert.AreEqual(0f, OpenSeaHeard.Coming(2f, -2f, 6f));
    }

    [Test]
    public void ACrestIsHeardOnceFromWhereItBreaks()
    {
        var crests = new CrestsHeard();
        var shots = new EarShots();
        var heard = new List<EarShot>();
        var broken = new Vector3(20f, 0f, 10f);
        for (float t = 0f; t < 8f; t += Dt)
        {
            bool breaks = t > 3f && t < 4.5f;
            crests.Step(Vector3.zero, Vector3.zero, 3f, (at, n, into) => { for (int i = 0; i < n; i++) into[i] = breaks && (at[i] - broken).magnitude < 9f ? 0.8f : 0f; }, 10.0 + t, shots);
            shots.Take(10.0 + t);
            heard.AddRange(shots.due);
        }
        Assert.AreEqual(1, heard.Count);
        Assert.Less((heard[0].at - broken).magnitude, 9f);
    }

    [Test]
    public void NoTakeFollowsItselfAndEveryTakeIsHeard()
    {
        foreach (EarSound s in Enum.GetValues(typeof(EarSound)))
        {
            int n = SeaTakes.Of(s).lengths.Length;
            var first = Enumerable.Range(0, n).Select(i => SeaTakes.TakeOf(s, i)).ToArray();
            Assert.AreEqual(n, first.Distinct().Count(), $"{s}");
            for (int i = 0; i < 6 * n; i++) Assert.AreNotEqual(SeaTakes.TakeOf(s, i), SeaTakes.TakeOf(s, i + 1), $"{s} {i}");
        }
    }

    [Test]
    public void EveryLoopsPlanFitsItsBank()
    {
        foreach (EarLoop l in Enum.GetValues(typeof(EarLoop)))
        {
            var plan = SeaTakes.Of(l);
            Assert.That(plan.seconds, Is.InRange(20f, 60f));
            foreach (var span in PartsMixer.Spans(plan, Noise.Rate)) Assert.LessOrEqual(span.from + span.length, plan.pieces[span.piece], plan.name);
        }
    }

    [Test]
    public void BelowDeckTheSeaIsBehindPlanks()
    {
        float Tops(float below)
        {
            var ears = new SeaByEar();
            ears.Step(new BoatFelt(), new SeaFelt { wind = new Vector3(0f, 0f, 15f), gustAtEar = 1f, gustAtRig = 1f, gustFar = 1f, strength = 4f, hs = 3f, below = below, ashore = 1f, lee = 1f, still = 1f, flying = -1f }, (_, n, into) => Array.Clear(into, 0, n), 1.0, Dt);
            return ears.loops[(int)EarLoop.Ears].loud + ears.loops[(int)EarLoop.Gale].loud;
        }
        Assert.Less(Tops(1f), 0.25f * Tops(0f));
    }
}
