// The pack meeting a sailor (K44, D24): clicks from within 120 m, then twenty seconds at least without a sound, then the rush, never one without both; it knocks the sailor down once, empties their hands and is gone until its next hunt; a held torch, deep water and a boat's deck keep it off; a sailor who goes far enough off loses it; it never leaves ground it can walk or goes faster than its rush; the same walk meets the same rush.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class PackRushTests
{
    const float Dt = 0.05f;

    sealed class Met
    {
        public double clicked = -1.0, silent = -1.0, rushed = -1.0, knocked = -1.0, nearestAtClick;
        public int clicks, knocks, rushes, clicksInTheSilence;
        public Knock knock;
        public float fastest, offAtKnock;
        public bool onGoodGround = true;
        public readonly List<Vector2> path = new();
    }

    static Met Meet(DinosaurTests.Isle isle, int day, System.Func<double, PackRush, SailorNear> sailor, float hours = 3f)
    {
        var rush = new PackRush(isle.pack, isle.range.narrow, LegendSettings.Default);
        var met = new Met();
        double from = isle.range.WorldAt(day + 17.05 / 24.0);
        var before = PackDoing.Hunting;
        Vector2[] was = null;
        for (double t = 0.0; t < hours * 50.0; t += Dt)
        {
            var who = sailor(t, rush);
            var knock = rush.Step(from + t, Dt, 0f, who, out int clicked);
            if (clicked >= 0)
            {
                met.clicks++;
                if (rush.Doing != PackDoing.Clicking && rush.Doing != PackDoing.Silent) met.clicksInTheSilence++;
            }
            if (rush.Doing != before)
            {
                if (rush.Doing == PackDoing.Clicking && met.clicked < 0.0)
                {
                    met.clicked = t;
                    met.nearestAtClick = rush.Nearest(who.at);
                }
                if (rush.Doing == PackDoing.Silent) met.silent = t;
                if (rush.Doing == PackDoing.Rushing)
                {
                    met.rushed = t;
                    met.rushes++;
                }
                before = rush.Doing;
            }
            if (knock.HasValue)
            {
                met.knock = knock.Value;
                met.knocked = t;
                met.knocks++;
                met.offAtKnock = rush.Nearest(who.at);
            }
            if (was != null)
                for (int k = 0; k < was.Length; k++) met.fastest = Mathf.Max(met.fastest, (rush.at[k] - was[k]).magnitude / Dt);
            was = (Vector2[])rush.at.Clone();
            foreach (var p in rush.at)
            {
                met.path.Add(p);
                met.onGoodGround &= isle.shape.Height(p) > 0.2f && !LegendGround.Fresh(isle.shape, p);
            }
        }
        return met;
    }

    static Vector2 Beside(DinosaurTests.Isle isle, int day)
    {
        var at = isle.pack.RoundsOf(0, day).legs[3].trail;
        return isle.range.narrow.At(isle.range.narrow.NearestOpen(at.At(at.length) + new Vector2(20f, 10f), 40f));
    }

    static IEnumerable<(DinosaurTests.Isle isle, int day)> Evenings => DinosaurTests.Isles.SelectMany(i => Enumerable.Range(3, 3).Select(d => (i, d)));

    [Test]
    public void NoRushWithoutItsClicksAndItsSilence()
    {
        int rushes = 0;
        foreach (var (isle, day) in Evenings)
        {
            var at = Beside(isle, day);
            var met = Meet(isle, day, (_, _) => new SailorNear { at = at });
            string who = $"seed {isle.seed} day {day}";
            Assert.IsTrue(met.onGoodGround, who);
            Assert.LessOrEqual(met.fastest, LegendSettings.Default.packRush + 0.3f, who);
            if (met.rushes == 0) continue;
            rushes++;
            Assert.AreEqual(1, met.rushes, who + ": one rush a hunt");
            Assert.AreEqual(1, met.knocks, who);
            Assert.LessOrEqual(met.nearestAtClick, 120.0, who);
            Assert.GreaterOrEqual(met.silent - met.clicked, LegendSettings.Default.clicksLeast - 0.1, who);
            Assert.GreaterOrEqual(met.clicks, 7, who);
            Assert.AreEqual(0, met.clicksInTheSilence, who);
            Assert.GreaterOrEqual(met.rushed - met.silent, 20.0 - 0.1, who);
            Assert.GreaterOrEqual(met.knocked - met.rushed, 1.0, who + ": there is time to turn");
            Assert.IsTrue(met.knock.emptiesHands);
            Assert.AreEqual(2.5f, met.knock.downSeconds);
        }
        Assert.GreaterOrEqual(rushes, 6, "most evenings a sailor who stands by their path is rushed");
    }

    [Test]
    public void TheyGoRoundTheSailorAtADistanceUntilTheyRush()
    {
        var settings = LegendSettings.Default;
        float holds = settings.packRush * settings.turnSeconds + settings.knockReach;
        int silences = 0;
        foreach (var (isle, day) in Evenings)
        {
            var at = Beside(isle, day);
            var rush = new PackRush(isle.pack, isle.range.narrow, settings);
            double from = isle.range.WorldAt(day + 17.05 / 24.0);
            for (double t = 0.0; t < 150.0; t += Dt)
            {
                float was = rush.Nearest(at);
                var doing = rush.Doing;
                rush.Step(from + t, Dt, 0f, new SailorNear { at = at }, out _);
                if (doing != rush.Doing || doing != PackDoing.Clicking && doing != PackDoing.Silent) continue;
                Assert.That(rush.Nearest(at), Is.GreaterThanOrEqualTo(Mathf.Min(was, holds) - 1e-3f), $"seed {isle.seed} day {day}");
                if (doing != PackDoing.Silent || rush.Since < settings.silenceLeast - Dt) continue;
                silences++;
                Assert.GreaterOrEqual(rush.Nearest(at), holds, $"seed {isle.seed} day {day}: far enough off to turn");
            }
        }
        Assert.Greater(silences, 0);
    }

    [Test]
    public void ATorchDeepWaterAndADeckKeepItOff()
    {
        foreach (var (isle, day) in Evenings.Take(4))
        {
            var at = Beside(isle, day);
            Assert.AreEqual(0, Meet(isle, day, (_, _) => new SailorNear { at = at, torch = true }).clicks);
            Assert.AreEqual(0, Meet(isle, day, (_, _) => new SailorNear { at = at, depth = 1.2f }).clicks);
            Assert.AreEqual(0, Meet(isle, day, (_, _) => new SailorNear { at = at, aboard = true }).clicks);
            Assert.AreEqual(0, Meet(isle, day, (_, r) => new SailorNear { at = at, torch = r.Doing == PackDoing.Silent && r.Since > 15f }).rushes, "lit in the silence");
            Assert.AreEqual(0, Meet(isle, day, (_, r) => new SailorNear { at = at, torch = r.Doing == PackDoing.Rushing }).knocks, "lit in the rush");
        }
    }

    [Test]
    public void ASailorWhoGoesFarEnoughOffHasLostIt()
    {
        var (isle, day) = Evenings.First();
        var at = Beside(isle, day);
        var met = Meet(isle, day, (_, r) => new SailorNear { at = r.Doing == PackDoing.Hunting ? at : at + new Vector2(400f, 0f) });
        Assert.AreEqual(0, met.rushes);
    }

    [Test]
    public void TheSameWalkMeetsTheSameRush()
    {
        var (isle, day) = Evenings.First();
        var at = Beside(isle, day);
        Met Walk() => Meet(isle, day, (t, _) => new SailorNear { at = at + new Vector2((float)t * 0.2f, 0f) });
        CollectionAssert.AreEqual(Walk().path, Walk().path);
    }
}
