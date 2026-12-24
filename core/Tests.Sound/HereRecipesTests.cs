// The voices of what was new and silent (HereRecipes, HeardHere): each name asked for has its four takes, none like another, whole and ended; what is low is low and what is high is high; the uneven moments are the same however the frames fall; the voices kept for short sounds go to what matters most; what floats is heard as the rule says.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class HereRecipesTests
{
    static IEnumerable<string> Names => HeardHere.Ways.Select(w => w.name);

    static float Below(float[] s, float hz)
    {
        float held = 0f, low = 0f, all = 0f, k = Noise.Pass(hz);
        foreach (float x in s)
        {
            held += (x - held) * k;
            low += held * held;
            all += x * x;
        }
        return low / all;
    }

    [Test]
    public void EachHasFourTakesNoneLikeAnother([ValueSource(nameof(Names))] string name)
    {
        var takes = HereRecipes.TakesOf(name);
        Assert.AreEqual(HeardHere.AFew, takes.Length);
        Assert.AreEqual(1, AskedRecipes.Played.Count(p => p.recipe.name == name && p.group == HeardHere.Of(name).group), "it can be asked for");
        var made = takes.Select(t => t.Once()).ToArray();
        for (int i = 0; i < made.Length; i++)
        {
            Assert.IsTrue(made[i].All(x => !float.IsNaN(x) && Mathf.Abs(x) <= 1f));
            Assert.Less(made[i].Skip(made[i].Length - 200).Max(Mathf.Abs), 0.06f, $"take {i} is cut off");
            Assert.Less(made[i].Take(20).Max(Mathf.Abs), 0.35f, $"take {i} begins with a click");
            for (int j = 0; j < i; j++)
            {
                double both = 0.0, a = 0.0, b = 0.0;
                for (int k = 0; k < made[i].Length; k++)
                {
                    both += made[i][k] * made[j][k];
                    a += made[i][k] * made[i][k];
                    b += made[j][k] * made[j][k];
                }
                Assert.Less(both / System.Math.Sqrt(a * b), 0.97, $"takes {i} and {j} are one");
            }
        }
    }

    [Test]
    public void NoTakeComesTwiceRunning([ValueSource(nameof(Names))] string name)
    {
        for (int n = 1; n < 60; n++)
        {
            if (n % HeardHere.AFew != 0) Assert.AreNotEqual(AskedRecipes.TakeOf(name, n), AskedRecipes.TakeOf(name, n - 1));
            Assert.AreNotEqual(AskedRecipes.PitchOf(name, n), AskedRecipes.PitchOf(name, n - 1));
        }
    }

    [Test]
    public void TheGroundIsUnderEveryVoiceAndTheFernsOverIt()
    {
        Assert.Greater(Below(HereRecipes.TakesOf(HeardHere.Tread)[0].Once(), 120f), 0.6f);
        Assert.Less(Below(HereRecipes.TakesOf(HeardHere.Ferns)[0].Once(), 300f), 0.1f);
        Assert.Less(Below(HereRecipes.TakesOf(HeardHere.FewCoins)[0].Once(), 300f), 0.1f);
        Assert.Greater(Below(HereRecipes.TakesOf(HeardHere.HouseFalls)[0].Once(), 300f), Below(HereRecipes.TakesOf(HeardHere.RoofLifts)[0].Once(), 300f));
    }

    [Test]
    public void TheUnevenMomentsAreTheSameWhateverTheFrames()
    {
        int Heard(double step)
        {
            int n = 0;
            for (int k = 0; k * step < 600.0; k++)
                if (Uneven.Between(7, 1000.0 + k * step, 1000.0 + (k + 1) * step, 3.1f, 0.8f, out _)) n++;
            return n;
        }
        int fine = Heard(1.0 / 64.0);
        Assert.That(fine, Is.InRange(191, 196));
        Assert.AreEqual(fine, Heard(0.25), 1);
        var gaps = Enumerable.Range(0, 100).Select(n => Uneven.When(7, n + 1, 3.1f, 0.8f) - Uneven.When(7, n, 3.1f, 0.8f)).ToList();
        Assert.Greater(gaps.Min(), 0.0);
        Assert.Greater(gaps.Max() - gaps.Min(), 1.5, "never even");
    }

    [Test]
    public void TheLeastImportantGivesWay()
    {
        var busy = new[] { true, true, true, true };
        Assert.AreEqual(2, VoiceRoom.For(new[] { true, true, false, true }, new[] { 1, 1, 9, 1 }, 0, 1), "a free one first");
        Assert.AreEqual(1, VoiceRoom.For(busy, new[] { 5, 1, 5, 2 }, 2, 5), "then what matters least");
        Assert.AreEqual(3, VoiceRoom.For(busy, new[] { 5, 5, 5, 5 }, 3, 5), "all alike: the next going round, as before");
        Assert.AreEqual(VoiceRoom.None, VoiceRoom.For(busy, new[] { 5, 6, 5, 7 }, 0, 1), "a drip takes nobody's place");
        Assert.AreEqual(HeardHere.Usual, HeardHere.Matters("Bell: rung"));
        Assert.Less(HeardHere.Matters(HeardHere.Drips), HeardHere.Usual);
        Assert.Greater(HeardHere.Matters(HeardHere.HouseFalls), HeardHere.Usual);
    }

    static List<HeardThing> Over(double seconds, System.Action<double, double, List<HeardThing>> rule)
    {
        var heard = new List<HeardThing>();
        for (int k = 0; k < seconds * 50.0; k++) rule(k / 50.0, (k + 1) / 50.0, heard);
        return heard;
    }

    [Test]
    public void WhatFloatsIsHeardAsItLies()
    {
        int loose = Over(300.0, (a, b, h) => AfloatHeard.Canoe(3, Vector3.zero, false, 1f, a, b, h)).Count, towed = Over(300.0, (a, b, h) => AfloatHeard.Canoe(3, Vector3.zero, true, 1f, a, b, h)).Count;
        Assert.Greater(loose, 2 * towed);
        Assert.Greater(towed, 20);
        Assert.IsTrue(Over(120.0, (a, b, h) => AfloatHeard.Cask(3, Vector3.zero, 0.5f, 1f, a, b, h)).All(h => h.name == HeardHere.CaskBumps));
        Assert.IsTrue(Over(120.0, (a, b, h) => AfloatHeard.Cask(3, Vector3.zero, 9f, 1f, a, b, h)).All(h => h.name == HeardHere.CaskRolls));
        Assert.IsEmpty(Over(120.0, (a, b, h) => AfloatHeard.Seals(3, 5, _ => Vector3.zero, 20f, a, b, h)), "a boat close by hushes them");
        var rock = Over(120.0, (a, b, h) => AfloatHeard.Seals(3, 5, _ => Vector3.zero, 200f, a, b, h));
        Assert.Greater(rock.Count(h => h.name == HeardHere.SealBreath), 60);
        Assert.That(rock.Count(h => h.name == HeardHere.SealMoan), Is.InRange(12, 26));
        Assert.Greater(HeardHere.Of(HeardHere.SealMoan).far, 4f * HeardHere.Of(HeardHere.SealBreath).far, "the moan is what one hears first");
    }
}
