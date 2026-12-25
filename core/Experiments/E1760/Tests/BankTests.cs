// The sand bank and the spires (#1760): the bank's size, depths and wandering ridges, a channel a ship can take right through, bars dry at low water and awash at high, an edge that falls to the deep, the same seed the same bed; the spires' number and heights, no two alike, each cut back at the waterline, and an arch a raft can thread.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class BankTests
{
    static readonly Lazy<SandBank> bank = new(() => new SandBank(1));
    static readonly Lazy<SpireField> field = new(() => new SpireField(new SandBank(1)));

    static IEnumerable<Vector2> Over(float every)
    {
        for (float z = -1900f; z < 1900f; z += every)
            for (float x = -1900f; x < 1900f; x += every) yield return new Vector2(x, z);
    }

    [Test]
    public void TheBankIsShallowAndOneToThreeKilometresLongAndItsBarsDryAtLowWaterAlone()
    {
        var on = Over(16f).Where(bank.Value.OnBank).ToArray();
        Assert.That(on.Length * 256f / 1e6f, Is.InRange(1f, 6f));
        var deep = on.Select(p => -bank.Value.At(p).high).ToArray();
        Assert.Greater(deep.Count(d => d is > 1f and < 8f) / (float)deep.Length, 0.8f);
        Assert.Greater(deep.Count(d => d < SandBank.Tide), 20);
        Assert.AreEqual(0, deep.Count(d => d < -SandBank.Tide));
    }

    [Test]
    public void TheGreatChannelTakesAShipRightThroughAtLowWater()
    {
        foreach (var c in new[] { bank.Value, new SandBank(2), new SandBank(3) })
            foreach (var p in c.channels[0].line)
                Assert.Less(c.At(p).high, -SandBank.Tide - ShipPlan.Draft - 2f, $"seed {c.seed}, {p}");
    }

    [Test]
    public void RidgesLieAHundredToThreeHundredMetresApartAndAreNotEven()
    {
        var along = new List<float>();
        for (int line = -4; line <= 4; line++)
        {
            float a = (SandBank.Turn + 28f) * Mathf.Deg2Rad, last = float.NaN;
            Vector2 way = new(Mathf.Cos(a), Mathf.Sin(a)), side = new(-way.y, way.x);
            float High(float t) => Enumerable.Range(-3, 7).Average(k => bank.Value.Smooth(side * (line * 90f) + way * (t + k * 9f)).high);
            for (float t = -650f; t < 650f; t += 10f)
            {
                if (!bank.Value.OnBank(side * (line * 90f) + way * t) || High(t) < High(t - 10f) || High(t) <= High(t + 10f) || High(t) < High(t - 50f) + 0.25f || High(t) < High(t + 50f) + 0.25f) continue;
                if (!float.IsNaN(last)) along.Add(t - last);
                last = t;
            }
        }
        Assert.Greater(along.Count, 15);
        Assert.That(along.Average(), Is.InRange(100f, 300f));
        Assert.Greater(along.Max() / along.Min(), 1.6f);
    }

    [Test]
    public void TheEdgeFallsToTheDeepAndThereIsNoRing()
    {
        Assert.Less(bank.Value.At(new Vector2(0f, -1900f)).high, -30f);
        var rim = Over(20f).Where(p => bank.Value.OnBank(p) && !bank.Value.OnBank(p * 1.06f)).Select(p => bank.Value.At(p).high).ToArray();
        Assert.Greater(rim.Max() - rim.Min(), 2.5f);
    }

    [Test]
    public void TheSameSeedMakesTheSameBedAndAnotherSeedAnother()
    {
        var again = new SandBank(1);
        var other = new SandBank(2);
        Assert.IsTrue(Over(150f).All(p => again.At(p).high == bank.Value.At(p).high));
        Assert.IsTrue(Over(150f).Any(p => Mathf.Abs(other.At(p).high - bank.Value.At(p).high) > 1f));
    }

    [Test]
    public void SpiresAreFewUnlikeAndCutBackAtTheWaterline()
    {
        var all = field.Value.spires;
        Assert.That(all.Count, Is.InRange(5, 15));
        Assert.IsTrue(all.All(s => s.spec.high is >= 13f and <= 92f));
        Assert.Greater(all.Max(s => s.spec.high) / all.Min(s => s.spec.high), 4f);
        Assert.Greater(all.Max(s => s.spec.round / s.spec.high) / all.Min(s => s.spec.round / s.spec.high), 3f);
        float Wide(Spire s, float y) => Enumerable.Range(0, 24).Average(k =>
        {
            float a = k * Mathf.PI / 12f, r = s.reach;
            while (r > 0f && s.Whole(new Vector3(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r)) > 0f) r -= 0.2f;
            return r;
        });
        foreach (var s in all) Assert.Less(Wide(s, 0.5f), Wide(s, 6f) - 0.2f, s.spec.shape.ToString());
    }

    [Test]
    public void NoStoneOfTwoCubicMetresHangsByLessThanFortyCentimetres()
    {
        const float Cell = 0.65f;
        System.Threading.Tasks.Parallel.ForEach(field.Value.spires, s =>
        {
            float most = s.Hanging(Cell, 0.2f).Select(piece => piece.Count * Cell * Cell * Cell).DefaultIfEmpty(0f).Max();
            Assert.Less(most, 2f, $"{s.spec.shape} {s.spec.high:0} m");
        });
    }

    [Test]
    public void BreaksAreAFewGreatOnesBesideManySmallAndTheBedsLieOneWayThickAndThin()
    {
        var wides = field.Value.spires.SelectMany(s => s.falls).Select(f => f.wide).ToArray();
        Assert.Greater(wides.Max() / wides.Min(), 6f);
        var strata = field.Value.spires[0].spec.strata;
        Assert.IsTrue(field.Value.spires.All(s => s.spec.strata == strata));
        Assert.Greater(strata.Thickest / strata.Thinnest, 8f);
        Assert.That(strata.Tilt, Is.InRange(4f, 14f));
    }

    [Test]
    public void ASpireIsDrawnTheSameWhateverElseIsDrawnBesideIt()
    {
        var s = field.Value.spires[4];
        var alone = s.Drawn(1.5f).at.ToHashSet();
        var beside = new HashSet<Vector3>[6];
        System.Threading.Tasks.Parallel.For(0, beside.Length, k => beside[k] = s.Drawn(k % 2 == 0 ? 1.5f : 0.9f).at.ToHashSet());
        for (int k = 0; k < beside.Length; k += 2) Assert.IsTrue(alone.SetEquals(beside[k]));
    }

    [Test]
    public void ARaftCanThreadTheArchAtLowAndAtHighWater()
    {
        var arch = field.Value.spires.Single(s => s.spec.shape == SpireShape.Arch);
        Vector2 way = arch.HoleWay, side = new(way.y, -way.x);
        for (float t = -40f; t <= 40f; t += 1f)
        {
            bool Free(float aside) => Enumerable.Range(0, 12).All(k => !arch.Solid(new Vector3(arch.HoleAt.x - arch.spec.at.x, -1f + 0.5f * k, arch.HoleAt.y - arch.spec.at.y) + new Vector3(way.x * t + side.x * aside, 0f, way.y * t + side.y * aside)));
            Assert.IsTrue(Enumerable.Range(-3, 7).All(k => Free(k * 0.5f)), $"{t} m along");
            Assert.Less(field.Value.bank.At(arch.HoleAt + way * t).high, -SandBank.Tide - 1f);
        }
    }
}
