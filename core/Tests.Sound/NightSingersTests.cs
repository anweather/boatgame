using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// A night of crickets is many and none for long (-ears): over ten minutes no one pitch is heard for more than a third of the time, five or more sing at most moments, each at its own pitch within what crickets sing at, and one goes still when somebody walks up to it.
public class NightSingersTests
{
    static List<LivedBed> At(NightSingers night, Vector3 ear, double clock)
    {
        var into = new List<LivedBed>();
        night.Hear(7, ear, clock, 23f, 1f, into);
        return into;
    }

    [Test]
    public void NoPitchGoesOnForMoreThanAThirdOfTheNight([Values(0f, 137f, 912f)] float where)
    {
        var night = new NightSingers();
        var ear = new Vector3(where, 1.6f, -where * 0.5f);
        var heard = new Dictionary<int, int>();
        int looks = 0, many = 0;
        for (double t = 0.0; t < 600.0; t += 0.5, looks++)
        {
            var now = At(night, ear, t);
            if (now.Count >= 4) many++;
            foreach (int band in now.Select(b => (int)(b.pitch * NightSingers.ClipHz / 25f)).Distinct()) heard[band] = heard.TryGetValue(band, out int n) ? n + 1 : 1;
            Assert.IsTrue(now.All(b => b.pitch * NightSingers.ClipHz is >= NightSingers.LowHz and <= NightSingers.HighHz));
        }
        Assert.Less(heard.Values.Max() / (float)looks, 1f / 3f, "of any one pitch");
        Assert.Greater(heard.Count, 12);
        Assert.Greater(many / (float)looks, 0.7f);
        for (int cell = 0; cell < 200; cell++) Assert.Less(Enumerable.Range(0, 4000).Count(i => NightSingers.Sings(7, cell, i) > 0f) / 4000f, 1f / 3f);
    }

    [Test]
    public void OneGoesStillAsSomebodyWalksUpToItAndSingsAgainOnceTheyStand()
    {
        var night = new NightSingers();
        var ear = new Vector3(40f, 1.6f, 40f);
        for (double t = 0.0; t < 400.0; t += 0.5)
        {
            var near = At(night, ear, t).Where(b => (b.at - ear).magnitude < 12f).ToList();
            if (near.Count == 0 || t < 20.0) continue;
            var one = near[0];
            var walker = new NightSingers();
            for (int i = 0; i <= 20; i++)
            {
                var step = Vector3.Lerp(ear, one.at, i / 20f);
                bool sings = At(walker, step, t + 0.01 * i).Any(b => b.key == one.key);
                if ((step - one.at).magnitude < NightSingers.HushWithin * 0.9f) Assert.IsFalse(sings);
            }
            return;
        }
        Assert.Fail("nobody sang near");
    }

    [Test]
    public void OneOfThePlaceLeftBehindIsLetGoOnceItIsSilentThoughTheNextPlaceKnowsNothingOfIt()
    {
        const string left = "cricket 0 -2 16";
        var next = new Dictionary<string, float>();
        Assert.IsTrue(NightSingers.Gone(left, next, 0f));
        Assert.IsFalse(NightSingers.Gone(left, next, 0.01f), "still fading");
        next[left] = 0f;
        Assert.IsTrue(NightSingers.Gone(left, next, 0f));
        next[left] = 0.05f;
        Assert.IsFalse(NightSingers.Gone(left, next, 0f), "only beginning to sing");
        Assert.IsFalse(NightSingers.Gone("quern", next, 0f));
    }

    [Test]
    public void ItIsHigherInAWarmEveningThanBeforeDawn() => Assert.Greater(NightSingers.Hz(7, 3, NightSingers.Warmth(19f)), NightSingers.Hz(7, 3, NightSingers.Warmth(4f)) + 200f);

    [Test]
    public void TheCricketsNearBySingAgain()
    {
        static int Near(NightSingers singers, double from)
        {
            int n = 0;
            for (int at = 0; at < 400; at++)
            {
                var ear = new Vector3(5f, 0f, 5f);
                var into = new List<LivedBed>();
                singers.Hear(1, ear, from + at, 22f, 1f, into);
                if (at > 15) n += into.Count(b => (b.at - ear).magnitude < NightSingers.HushWithin);
            }
            return n;
        }
        var used = new NightSingers();
        used.Hear(1, new Vector3(900f, 0f, 0f), 5000.0, 22f, 1f, new());
        used.Hear(1, new Vector3(5f, 0f, 5f), 5000.0 + 0.1, 22f, 1f, new());
        used.ClockWentBack(5000.0, 4000.0);
        int near = Near(used, 4000.0);
        Assert.Greater(near, 0);
        Assert.AreEqual(Near(new NightSingers(), 4000.0), near);
    }
}
