// The hunt between machines (#1634, D19): a telling comes out of its bytes as it went in; two machines told the same, one of them late, draw the pack in the same places; a drawn foot does not slide in the rush; the lowest number near runs the hunt and another goes on from where it was; the prey is knocked once and only the prey; the clicks come from the one that clicked, and in the silence there is no sound of them.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class PackToldTests
{
    static DinosaurIsle Isle => DinosaurIsleTests.Raised(1).isle;

    static Vector2 Beside(DinosaurIsle isle, int day)
    {
        var at = isle.pack.RoundsOf(0, day).legs[3].trail;
        return isle.range.narrow.At(isle.range.narrow.NearestOpen(at.At(at.length) + new Vector2(18f, 9f), 40f));
    }

    static List<PackHunt.Mate> One(Vector2 at, int who = 0, bool torch = false) => new() { new PackHunt.Mate { who = who, near = new SailorNear { at = at, torch = torch } } };

    static (List<PackTold> told, double from) Hunted(System.Func<double, List<PackHunt.Mate>> mates, double hours = 1.6, int day = 4)
    {
        var isle = Isle;
        var hunt = new PackHunt(isle);
        var told = new List<PackTold>();
        double from = isle.range.WorldAt(day + 17.05 / 24.0);
        for (double t = from; t < from + hours * 50.0; t += 1.0 / 60.0) hunt.Go(t, 0f, mates(t - from), told);
        return (told, from);
    }

    [Test]
    public void ATellingComesOutAsItWentIn()
    {
        var t = new PackTold { clock = 123456.789, doing = PackDoing.Rushing, since = 3.25f, clicker = 2, prey = 1, knocks = 0, at0 = new Vector2(-312.4f, 88.15f), at1 = new Vector2(4f, -5f), at2 = new Vector2(600.05f, 0f), turn0 = 3.1f, turn1 = -3.1f, turn2 = 0.2f };
        Assert.IsTrue(PackTold.Read(t.Write(), out var r));
        Assert.AreEqual((t.clock, t.doing, t.since, t.clicker, t.prey, t.knocks), (r.clock, r.doing, r.since, r.clicker, r.prey, r.knocks));
        for (int k = 0; k < 3; k++)
        {
            Assert.AreEqual(0f, (t.At(k) - r.At(k)).magnitude, 0.04f);
            Assert.AreEqual(t.Turn(k), r.Turn(k), 1e-3f);
        }
        Assert.IsFalse(PackTold.Read(new byte[5], out _));
        Assert.IsFalse(PackTold.Read(null, out _));
    }

    [Test]
    public void TheHuntIsToldFromItsFirstClickToTheKnock()
    {
        var at = Beside(Isle, 4);
        var (told, _) = Hunted(_ => One(at));
        Assert.Greater(told.Count, 100);
        Assert.AreEqual(1, told.Count(t => t.knocks >= 0), "one knock");
        Assert.AreEqual(0, told.First(t => t.knocks >= 0).prey);
        Assert.IsTrue(told.Any(t => t.clicker >= 0));
        Assert.IsFalse(told.Any(t => t.clicker >= 0 && t.doing != PackDoing.Clicking && t.doing != PackDoing.Silent));
        Assert.Less(told.Count(t => t.clock < told[0].clock + 10.0), 80, "a few times a second");
        for (int k = 1; k < told.Count; k++) Assert.Greater(told[k].clock, told[k - 1].clock);
    }

    [Test]
    public void TheHuntIsToldAgainWhenAnEarlierSaveIsOpened()
    {
        var isle = Isle;
        var at = Beside(isle, 4);
        var hunt = new PackHunt(isle);
        double from = isle.range.WorldAt(4 + 17.05 / 24.0);
        List<PackTold> late = new(), early = new();
        double t = from;
        while (late.Count < 20) hunt.Go(t += 1.0 / 60.0, 0f, One(at), late);
        hunt.ClockWentBack(t, t - 600.0);
        for (double e = t - 600.0; e < t - 598.0; e += 1.0 / 60.0) hunt.Go(e, 0f, One(at), early);
        for (int k = 1; k < early.Count; k++) Assert.Less(early[k].clock - early[k - 1].clock, PackWatch.Every + 2f * PackHunt.Step, "a few times a second, and not only at the turns it takes");
        Assert.Greater(early.Count, 5);
        var watch = new PackWatch();
        foreach (var one in late) watch.Told(one);
        watch.Forget();
        Assert.IsFalse(watch.Has(t - 600.0));
        foreach (var one in early) watch.Told(one);
        Assert.IsTrue(watch.Has(early.Last().clock));
    }

    [Test]
    public void TwoMachinesDrawTheSameRush()
    {
        var at = Beside(Isle, 4);
        var (told, from) = Hunted(_ => One(at));
        PackWatch near = new(), late = new();
        int a = 0, b = 0, shown = 0;
        float worst = 0f, slides = 0f;
        var feet = new Dictionary<(int, int), Vector2>();
        for (double t = told[0].clock; t < told[told.Count - 1].clock; t += 1.0 / 30.0)
        {
            while (a < told.Count && told[a].clock <= t) near.Told(told[a++]);
            while (b < told.Count && told[b].clock + 0.12 <= t)
            {
                PackTold.Read(told[b++].Write(), out var sent);
                late.Told(sent);
            }
            if (!near.Has(t) || !late.Has(t)) continue;
            for (int k = 0; k < 3; k++)
            {
                RaptorActs.Now one = near.Of(k, t), two = late.Of(k, t);
                worst = Mathf.Max(worst, (one.at - two.at).magnitude);
                shown++;
                if (one.rush < 0.5f || !one.walking) continue;
                for (int f = 0; f < 2; f++)
                {
                    var foot = Gait.RaptorRush.At(f, one.gone, one.trail, 0.1f);
                    if (foot.down && feet.TryGetValue((k, f), out var was) && (was - foot.at).magnitude < 1f) slides = Mathf.Max(slides, (was - foot.at).magnitude);
                    if (foot.down) feet[(k, f)] = foot.at;
                    else feet.Remove((k, f));
                }
            }
        }
        System.Console.WriteLine($"two machines at most {worst:0.00} m apart over {shown} looks; a foot down moves at most {slides:0.00} m");
        Assert.Greater(shown, 500);
        Assert.Less(worst, 0.12f);
        Assert.Less(slides, 0.45f);
    }

    [Test]
    public void TheLowestNumberNearRunsItAndAnotherGoesOn()
    {
        var at = Beside(Isle, 4);
        Assert.AreEqual(-1, PackHunt.Master(new List<PackHunt.Mate>()));
        Assert.AreEqual(2, PackHunt.Master(One(at, 5).Concat(One(at, 2)).ToList()));
        var (told, from) = Hunted(_ => One(at, 3), 0.5);
        var last = told.Last(t => t.doing is PackDoing.Clicking or PackDoing.Silent);
        var next = new PackHunt(Isle);
        next.GoOn(last, last.clock + 0.3);
        Assert.AreEqual(last.doing, next.Doing);
        var on = new List<PackTold>();
        for (double t = last.clock + 0.3; t < last.clock + 60.0; t += 1.0 / 60.0) next.Go(t, 0f, One(at, 3), on);
        Assert.Less((on[0].at0 - last.at0).magnitude, 1.5f, "from where it was");
        Assert.AreEqual(1, on.Count(t => t.knocks >= 0));
        Assert.AreEqual(3, on.First(t => t.knocks >= 0).prey);
    }

    [Test]
    public void ACampATorchAndAnEmptyBeachAreLeftAlone()
    {
        var at = Beside(Isle, 4);
        var camp = new DinosaurSigns(Isle).camp.Value;
        Assert.AreEqual(0, Hunted(_ => One(camp)).told.Count);
        Assert.AreEqual(0, Hunted(_ => One(at, 0, true)).told.Count);
        Assert.AreEqual(0, Hunted(_ => new List<PackHunt.Mate>()).told.Count);
        var (two, _) = Hunted(_ => One(at, 0, true).Concat(One(at + new Vector2(2f, 0f), 1)).ToList());
        Assert.IsTrue(two.All(t => t.prey == 1), "it goes for the one with no light");
    }

    [Test]
    public void TheClicksComeFromTheOneThatClicksAndTheSilenceIsSilent()
    {
        var isle = Isle;
        var voices = new DinosaurVoices(new DinosaurShow(isle));
        var at = Beside(isle, 4);
        var heard = new List<DinosaurVoices.Heard>();
        foreach (var t in Hunted(_ => One(at)).told)
        {
            heard.Clear();
            voices.Told(t, heard);
            if (t.clicker >= 0)
            {
                Assert.AreEqual(2, heard.Count);
                Assert.AreEqual(HeardHere.Ferns, heard[1].name);
                Assert.That(heard[1].late, Is.InRange(DinosaurVoices.FernsAfter, DinosaurVoices.FernsAfter + DinosaurVoices.FernsMore), "the ferns move after the click");
                Assert.IsTrue(Enumerable.Range(0, RaptorPack.Count).Any(k => k != t.clicker && (new Vector2(heard[1].at.x, heard[1].at.z) - t.At(k)).magnitude < 0.01f), "where another of them is");
                Assert.AreEqual(DinosaurVoices.Click, heard[0].name);
                Assert.Less((new Vector2(heard[0].at.x, heard[0].at.z) - t.At(t.clicker)).magnitude, 0.01f);
            }
            else if (t.doing == PackDoing.Silent) Assert.AreEqual(0, heard.Count);
        }
    }

    [Test]
    public void ATreadIsFeltThroughTheRockBeforeItIsHeard()
    {
        var isle = Isle;
        var voices = new DinosaurVoices(new DinosaurShow(isle));
        var leg = isle.herds.RoundsOf(0, 0, 4).legs[0];
        double from = isle.range.WorldAt(4.0) + leg.leaves + 8.0;
        var walker = isle.herds.At(0, 0, from + 5.0).at;
        List<DinosaurVoices.Heard> At(float metres)
        {
            var heard = new List<DinosaurVoices.Heard>();
            for (double t = from; t < from + 10.0; t += 0.05) voices.Between(t, t + 0.05, walker + new Vector2(metres, 0f), 0f, heard);
            return heard;
        }
        var near = At(80f);
        var steps = near.Where(h => h.name == DinosaurVoices.Step && h.near > 10f).ToList();
        Assert.Greater(steps.Count, 5);
        foreach (var s in steps)
        {
            var tread = near.First(h => h.name == HeardHere.Tread && (h.at - s.at).magnitude < 0.01f);
            Assert.Less(tread.late, s.late, "felt first");
        }
        var far = At(270f).Where(h => (new Vector2(h.at.x, h.at.z) - walker).magnitude < 30f).ToList();
        Assert.IsTrue(far.Any(h => h.name == HeardHere.Tread), "far off the ground alone tells of it");
        Assert.IsFalse(far.Any(h => h.name == DinosaurVoices.Step));
    }

    [Test]
    public void EveryFootfallIsHeardOnce()
    {
        var isle = Isle;
        var voices = new DinosaurVoices(new DinosaurShow(isle));
        var leg = isle.herds.RoundsOf(0, 0, 4).legs[0];
        double from = isle.range.WorldAt(4.0) + leg.leaves + 8.0, to = from + 20.0;
        int One(double step)
        {
            var heard = new List<DinosaurVoices.Heard>();
            for (double t = from; t < to - 1e-9; t += step) voices.Between(t, System.Math.Min(to, t + step), isle.herds.At(0, 0, t).at, 0f, heard);
            foreach (var h in heard) Assert.IsNotNull(h.name);
            return heard.Count(h => h.name == DinosaurVoices.Step && h.pitch < 1.5f && (new Vector2(h.at.x, h.at.z) - isle.herds.At(0, 0, from + 10.0).at).magnitude < 35f);
        }
        int fine = One(1.0 / 60.0);
        Assert.That(fine, Is.InRange(24, 62));
        Assert.AreEqual(fine, One(0.25), 2, "whatever the frames");
    }

    [Test]
    public void NobodyIsHuntedWhereNoPackIsNorOnceItHasGone()
    {
        const int me = 0;
        var watch = new PackWatch();
        Assert.IsFalse(watch.After(me, 100.0), "no pack anywhere");
        PackTold Told(double clock, PackDoing doing) => new() { clock = clock, doing = doing, prey = me, clicker = -1, knocks = -1 };
        for (int k = 0; k < 3; k++) watch.Told(Told(100.0 + k, PackDoing.Hunting));
        Assert.IsFalse(watch.After(me, 102.5), "it goes its rounds");
        for (int k = 3; k < 6; k++) watch.Told(Told(100.0 + k, PackDoing.Clicking));
        Assert.IsTrue(watch.After(me, 105.5));
        Assert.IsFalse(watch.After(me + 1, 105.5), "it is after somebody else");
        for (int k = 6; k < 9; k++) watch.Told(Told(100.0 + k, PackDoing.Leaving));
        Assert.IsFalse(watch.After(me, 108.5), "it gives up");
        Assert.IsFalse(watch.After(me, 200.0), "nothing was heard of it for long");
    }
}
