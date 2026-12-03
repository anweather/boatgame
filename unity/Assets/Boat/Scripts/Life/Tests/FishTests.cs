using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// The fish's arithmetic (Shoal, D14): the same schools for the same seed, each in water, hunters with
// prey to hunt, and a school's middle that moves no faster than a fish swims.
public class FishTests
{
    static List<Shoal> Round(int seed, out List<IslandPlan> islands)
    {
        var home = IslandPlan.Home(seed);
        var near = new List<Shoal>();
        islands = new List<IslandPlan>();
        Shoal.Near(seed, home.centre, 900f, near, islands);
        return near;
    }

    [Test]
    public void SameSeedSameFish()
    {
        var a = Round(1, out _);
        var b = Round(1, out _);
        var c = Round(2, out _);
        Assert.Greater(a.Count, 3, "the home island has fish");
        Assert.AreEqual(a.Count, b.Count);
        for (int i = 0; i < a.Count; i++)
        {
            Assert.AreEqual(a[i].seed, b[i].seed);
            Assert.AreEqual(a[i].Middle(1234.5), b[i].Middle(1234.5));
        }
        bool differs = a.Count != c.Count;
        for (int i = 0; i < Mathf.Min(a.Count, c.Count) && !differs; i++) differs = a[i].home != c[i].home;
        Assert.IsTrue(differs, "another seed has other fish");
    }

    [Test, Category("Smoke")]
    public void EverySchoolIsInTheWaterOverItsBed()
    {
        var near = Round(1, out var islands);
        foreach (var s in near)
        {
            if (s.kind.hunter) continue;
            for (double t = 0; t < 600; t += 7)
            {
                var m = s.Middle(t);
                Assert.Less(m.y, -0.5f, $"{s.kind.name} under the surface");
                Assert.Greater(m.y, s.bed, $"{s.kind.name} above its bed");
                Assert.LessOrEqual((new Vector2(m.x, m.z) - new Vector2(s.home.x, s.home.z)).magnitude, s.range * 1.05f, "in its home water");
            }
        }
    }

    [Test]
    public void ThereAreBothKindsOfPreyAndHuntersWithPrey()
    {
        var near = Round(1, out _);
        Assert.IsTrue(near.Exists(s => s.kind == FishKind.Reef), "reef fish in the lagoon");
        Assert.IsTrue(near.Exists(s => s.kind == FishKind.Bait), "baitfish off the reef");
        var pack = near.Find(s => s.kind == FishKind.Jack);
        Assert.IsNotNull(pack, "a pack of jacks");
        // Over one round of its strikes it strikes, at some prey, and not all the time.
        int striking = 0, steps = 0;
        for (double t = 0; t < pack.every; t += 0.5, steps++)
            if (pack.Striking(t, near, out _, out var prey))
            {
                striking++;
                Assert.IsFalse(prey.kind.hunter);
            }
        Assert.Greater(striking, 0);
        Assert.Less(striking, steps / 2);
    }

    [Test]
    public void ASchoolsMiddleMovesNoFasterThanItsFishSwim()
    {
        var near = Round(1, out _);
        foreach (var s in near)
        {
            float most = s.kind.hunter ? s.kind.burst * 1.5f : s.kind.cruise * 1.6f;
            for (double t = 0; t < 400; t += 0.5)
            {
                var a = s.kind.hunter ? s.PackMiddle(t, near) : s.Middle(t);
                var b = s.kind.hunter ? s.PackMiddle(t + 0.5, near) : s.Middle(t + 0.5);
                Assert.Less((b - a).magnitude / 0.5f, most, $"{s.kind.name} at {t}");
            }
        }
    }
}
