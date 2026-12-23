using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// What changes on the screen in one frame when broken rock changes its fineness (#1660): of a chunk's own dots only a few, never one left empty and never one drawn by both skins, and nothing is taken away while a fade still draws it.
public sealed class RockFadeTests
{
    const int Wide = 256, High = 256;
    const double Frame = 1.0 / 60.0;

    [Test]
    public void EveryDotIsDrawnByOneSkinAndFewChangeInAFrame()
    {
        var dots = new float[Wide * High];
        for (int k = 0; k < dots.Length; k++) dots[k] = RockFade.Dither(k % Wide + 800, k / Wide + 400);
        var before = new bool[dots.Length];
        int most = 0, all = 0;
        for (int f = 0; f <= Mathf.CeilToInt(RockFade.Seconds * 60f) + 1; f++)
        {
            float share = RockFade.ShareAt(f * Frame);
            Vector2 coming = RockFade.Coming(share), going = RockFade.Going(share);
            int changed = 0;
            for (int k = 0; k < dots.Length; k++)
            {
                bool now = RockFade.Takes(coming, dots[k]);
                if (share < 1f) Assert.That(RockFade.Takes(going, dots[k]), Is.Not.EqualTo(now), $"dot {k} at a share of {share}");
                if (now != before[k]) changed++;
                before[k] = now;
            }
            most = Mathf.Max(most, changed);
            all += changed;
        }
        TestContext.Out.WriteLine($"of {dots.Length} dots at most {most} ({100f * most / dots.Length:0.0}%) change in one frame of sixty a second; before, all of them did");
        Assert.That(before.All(b => b), "the new skin is whole at the end");
        Assert.That(all, Is.EqualTo(dots.Length), "each dot changes once");
        Assert.That(most, Is.LessThan(dots.Length * 0.045f));
    }

    [Test]
    public void AnEyeSailingByNeverSeesAChunkChangeAtOnce()
    {
        var of = CliffHeadland.Made();
        var s = CliffHeadland.Stream(of);
        List<CliffKey> on = new(), off = new(), gone = new();
        var bands = new List<(CliffKey key, Vector2 band)>();
        var drawn = s.Holding.Where(s.Shown).ToDictionary(k => k, _ => RockFade.Whole);
        float most = 0f;
        int fades = 0, together = 0, shows = 0;
        for (int f = 0; f < 3600; f++)
        {
            double now = f * Frame;
            var eye = new Vector3(330f - f * 0.075f, 3f, 40f);
            var was = new Dictionary<CliffKey, Vector2>(drawn);
            s.Look(eye);
            while (s.Asks(out var key)) s.Made(key, false);
            var job = s.Next();
            if (job.work != CliffWork.Nothing) s.Did(job, on, off, now);
            if (job.work == CliffWork.Lay) s.Baked(job.key);
            if (job.work == CliffWork.LetGo) Assert.That(drawn.ContainsKey(job.key), Is.False, $"{job.key} is given back while it is drawn");
            if (job.work == CliffWork.Show)
            {
                shows++;
                foreach (var key in on) Assert.That(drawn.ContainsKey(key), Is.False, $"{key} comes in while it is still going out");
            }
            fades += s.fade.Count;
            together = Mathf.Max(together, s.fade.Drawn);
            s.fade.Step(now, bands, gone);
            foreach (var (key, band) in bands) drawn[key] = band;
            foreach (var key in gone) drawn.Remove(key);
            foreach (var key in was.Keys.Union(drawn.Keys))
            {
                float a = was.TryGetValue(key, out var x) ? x.y - x.x : 0f, b = drawn.TryGetValue(key, out var y) ? y.y - y.x : 0f;
                most = Mathf.Max(most, Mathf.Abs(a - b));
            }
        }
        TestContext.Out.WriteLine($"{shows} changes of fineness in a minute's sail, at most {together} chunks fading together; the most of one chunk's dots that change in a frame {100f * most:0.0}%");
        Assert.That(shows, Is.GreaterThan(15));
        Assert.That(most, Is.LessThan(0.045f));
        Assert.That(drawn.Keys, Is.EquivalentTo(s.Holding.Where(k => s.Shown(k) || s.fade.Holds(k))), "what is drawn is what the stream shows and what still fades");
    }
}
