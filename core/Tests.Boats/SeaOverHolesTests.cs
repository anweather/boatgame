// The sea asked once for every hole in the ship's hull (#1674, SeaOverHoles): on seed 1's sea in a storm, the ship heeled and pitched, each hole has the height it had when asked alone, to the bit, and so has what leaks in; her leak and her spurts at one moment share one asking; and a later moment or a new hole asks again.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class SeaOverHolesTests
{
    static readonly Patches set = BoatPatches.Ship();
    static readonly int[] hull = BoatFire.HullOf(set);
    static readonly Quaternion heeled = Quaternion.Euler(4f, 35f, 14f);
    static readonly Vector3 at = new(40f, 0.3f, -25f);

    static Vector3 ToWorld(Vector3 p) => at + heeled * p;

    static OpenSea Storm(double time)
    {
        var waves = new SeaWaves();
        waves.Build(1, SeaWaves.WithFarSwell(new SeaWeather { windStrength = 6f, windToward = new Vector2(0.6f, 0.8f) }, 1, 0.0, 1f));
        waves.Advance(time, 0.0, 0.0);
        return new OpenSea(waves);
    }

    [Test]
    public void EveryHoleHasTheHeightItHadAskedAloneAndLeaksTheSame([Values(1, 9, 60, 200)] int holes)
    {
        int apart = hull.Length / holes;
        bool Holed(int i) => System.Array.IndexOf(hull, i) is var k && k >= 0 && k % apart == 0 && k / apart < holes;
        var flow = new Vector3[hull.Length];
        var many = new SeaOverHoles(set, hull);
        int leaking = 0;
        for (int t = 0; t < 10; t++)
        {
            var sea = Storm(t * 7.3);
            many.Ask(t, Holed, ToWorld, (places, n, into) => sea.SampleMany(places, n, into, flow));
            float Alone(Vector3 p)
            {
                var w = ToWorld(p);
                return p.y + sea.HeightAt(w) - w.y;
            }
            Assert.That(many.Holes.Count, Is.EqualTo(holes));
            foreach (int i in many.Holes) Assert.That(many.Over(i), Is.EqualTo(Alone(set.PlaceOf(i))), $"patch {i} at {t}");
            var before = BoatFire.Leak(set, hull, Holed, Alone);
            Assert.That(BoatFire.LeakUnder(set, many.Holes, many.Over), Is.EqualTo(before));
            leaking += before.leaks;
        }
        TestContext.Out?.WriteLine($"{holes} holes, {leaking} leaks in 10 moments, the same to the bit");
        if (holes > 1) Assert.That(leaking, Is.GreaterThan(0));
    }

    [Test]
    public void TheLeakAndTheSpurtsAtOneMomentShareOneAsking()
    {
        var holes = hull.Take(9).ToList();
        int asked = 0;
        var many = new SeaOverHoles(set, hull);
        void Ask(double moment) => many.Ask(moment, holes.Contains, ToWorld, (_, _, _) => asked++);
        Ask(1.0);
        Ask(1.0);
        Assert.That(asked, Is.EqualTo(1), "one moment");
        Ask(1.1);
        Assert.That(asked, Is.EqualTo(2), "a later one");
        holes.Add(hull[20]);
        Ask(1.1);
        Assert.That(asked, Is.EqualTo(3), "a new hole");
        holes.Clear();
        Ask(1.2);
        Assert.That(asked, Is.EqualTo(3), "a whole hull asks nothing");
        Assert.That(many.Holes, Is.Empty);
    }
}
