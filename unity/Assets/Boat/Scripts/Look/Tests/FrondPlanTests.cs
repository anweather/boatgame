using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// A palm's fronds as numbers (B143, FrondPlan): the same for the same palm; fronds that differ in length,
// droop and age, from fresh green through yellowing to a few dead brown ones hanging lowest; leaflets in two
// rows, longest toward the middle of a frond, some torn short or away; the paint greener when fresh, browner
// when dead, darker by the midrib and beneath.
public class FrondPlanTests
{
    static IEnumerable<(int seed, float height)> Palms()
    {
        for (int world = 1; world <= 4; world++)
            for (int shape = 0; shape < PalmPlan.Shapes; shape++)
                yield return (PalmPlan.Seed(world, shape), PalmPlan.Height(shape));
    }

    [Test]
    public void TheSamePalmHasTheSameFronds()
    {
        for (int f = 0; f < FrondPlan.Count(37); f++)
        {
            var a = FrondPlan.Of(37, 7f, f);
            var b = FrondPlan.Of(37, 7f, f);
            Assert.AreEqual(a.way, b.way);
            Assert.AreEqual(a.age, b.age);
            Assert.AreEqual(FrondPlan.LeafletOf(37, f, 1, 5, 26, a).length, FrondPlan.LeafletOf(37, f, 1, 5, 26, b).length);
        }
    }

    [Test]
    public void FrondsDifferInLengthDroopAndAge()
    {
        int dead = 0, yellowing = 0, fresh = 0, palms = 0, withDead = 0;
        foreach (var (seed, height) in Palms())
        {
            palms++;
            float shortest = float.MaxValue, longest = 0f, least = float.MaxValue, most = 0f;
            int deadHere = 0;
            for (int f = 0; f < FrondPlan.Count(seed); f++)
            {
                var frond = FrondPlan.Of(seed, height, f);
                if (frond.dead) { dead++; deadHere++; continue; }
                shortest = Mathf.Min(shortest, frond.length);
                longest = Mathf.Max(longest, frond.length);
                least = Mathf.Min(least, frond.droop);
                most = Mathf.Max(most, frond.droop);
                if (frond.age >= 0.5f) yellowing++;
                if (frond.age < 0.3f) fresh++;
            }
            if (deadHere > 0) withDead++;
            Assert.Greater(longest / shortest, 1.08f, $"palm {seed}: fronds of different lengths");
            Assert.Greater(most - least, 0.2f, $"palm {seed}: fronds that droop differently");
            Assert.LessOrEqual(deadHere, 2, $"palm {seed}: a few dead fronds at most");
        }
        TestContext.Out?.WriteLine($"{palms} palms: {fresh} fresh fronds, {yellowing} yellowing, {dead} dead; {withDead} palms with a dead frond");
        Assert.Greater(fresh, yellowing * 3, "most fronds green");
        Assert.Greater(yellowing, 0, "some yellowing");
        Assert.Greater(withDead, palms / 4, "a dead frond on many palms");
        Assert.Less(withDead, palms, "not on every palm");
    }

    [Test]
    public void DeadFrondsHangLowestAndBrown()
    {
        foreach (var (seed, height) in Palms())
            for (int f = 0; f < FrondPlan.Count(seed); f++)
            {
                var frond = FrondPlan.Of(seed, height, f);
                if (!frond.dead) Assert.Greater(frond.rise, -0.3f, $"palm {seed} frond {f}: a live frond above the dead");
                else
                {
                    Assert.Less(frond.rise, -0.9f, $"palm {seed} frond {f}: a dead frond hangs");
                    Assert.GreaterOrEqual(frond.age, FrondPlan.DeadAge);
                    var c = FrondPlan.Colour(frond.age, 0.6f);
                    Assert.Greater(c.r, c.g * 0.95f, $"palm {seed} frond {f}: brown, not green");
                }
            }
        var green = FrondPlan.Colour(FrondPlan.Fresh, 0.6f);
        Assert.Greater(green.g, green.r * 1.6f, "a fresh frond green");
        var yellow = FrondPlan.Colour(FrondPlan.Yellowing, 0.6f);
        Assert.Greater(yellow.r, green.r * 1.8f, "a yellowing frond yellower");
    }

    [Test]
    public void LeafletsLongestMidwayAndSomeTorn()
    {
        int torn = 0, gone = 0, all = 0;
        foreach (var (seed, height) in Palms())
            for (int f = 0; f < FrondPlan.Count(seed); f++)
            {
                var frond = FrondPlan.Of(seed, height, f);
                float lastAlong = -1f;
                for (int side = -1; side <= 1; side += 2)
                {
                    lastAlong = -1f;
                    for (int k = 0; k < FrondPlan.FullLeaflets; k++)
                    {
                        var l = FrondPlan.LeafletOf(seed, f, side, k, FrondPlan.FullLeaflets, frond);
                        Assert.Greater(l.along, lastAlong, "leaflets in order along the frond");
                        Assert.That(l.along, Is.InRange(0f, 1f));
                        Assert.LessOrEqual(l.length, frond.length * 0.27f);
                        lastAlong = l.along;
                        all++;
                        if (l.length <= 0f) gone++;
                        else if (l.torn) torn++;
                    }
                }
            }
        TestContext.Out?.WriteLine($"{all} leaflets: {torn} torn short, {gone} torn away");
        Assert.Greater(torn, 0);
        Assert.Greater(gone, 0);
        Assert.Less(gone + torn, all / 4, "most leaflets whole");
        var whole = new FrondPlan.Frond { length = 4f, damage = 0f };
        float first = FrondPlan.LeafletOf(5, 0, 1, 0, 26, whole).length, middle = FrondPlan.LeafletOf(5, 0, 1, 10, 26, whole).length, last = FrondPlan.LeafletOf(5, 0, 1, 25, 26, whole).length;
        Assert.Greater(middle, first * 1.5f);
        Assert.Greater(middle, last * 1.5f);
    }

    [Test]
    public void ThePaintDarkerByTheMidribAndBeneath()
    {
        for (float age = 0f; age <= 1f; age += 0.1f)
        {
            float top = FrondPlan.U(true, age), under = FrondPlan.U(false, age);
            Assert.IsTrue(FrondPlan.IsTop(top));
            Assert.IsFalse(FrondPlan.IsTop(under));
            Assert.AreEqual(age, FrondPlan.AgeOf(top), 1e-4f);
            Assert.AreEqual(age, FrondPlan.AgeOf(under), 1e-4f);
            Color byRib = FrondPlan.Painted(top, 0f), out_ = FrondPlan.Painted(top, 0.6f), beneath = FrondPlan.Painted(under, 0.6f);
            Assert.Less(Light(byRib), Light(out_), $"age {age:F1}: darker by the midrib");
            Assert.Less(Light(beneath), Light(out_) * 0.8f, $"age {age:F1}: darker beneath");
        }
    }

    static float Light(Color c) => 0.3f * c.r + 0.59f * c.g + 0.11f * c.b;
}
