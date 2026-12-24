// The home village singing the old song at its fire as a machine shows it (FireSong, FireSung, SungLines): each line is sung or is silence for the same length; every mouth moves only while a line is sung, and in a silence nobody's does, their eyes go down and the oldest looks up at the crew and down again before the next breath; the children stop running and nobody jumps; a line on its first night is its bringer's alone; two machines told the same have the same second of it, though one was told later; and the sound falls silent where the mouths do.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class FireSungTests
{
    const int Day = 3;
    const float Hour = 18.6f, Step = 0.05f;

    static HomeVillageAlive alive;

    static string People(params string[] parts)
    {
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (!Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "Boat", "People"))) d = d.Parent;
        return Path.Combine(d.FullName, "unity", "Assets", "Boat", "People", Path.Combine(parts));
    }

    [OneTimeSetUp]
    public void Made()
    {
        var rows = new PeopleRows(File.ReadAllText(People("people.txt")), File.ReadAllText(People("parts.txt")));
        alive = HomeVillageAlive.Of(IslandPlan.Home(1), rows, PersonFrame.Read(File.ReadAllText(People("bodies.txt"))), Day, null, at => "Isle");
    }

    static readonly int TwoLines = FireSong.With(FireSong.With(0, SongPieces.SailLine), SongPieces.EveningLine);

    static Vector3 Crew => new(alive.plan.site.middle.x + 3f, alive.plan.Ground(alive.plan.site.middle) + 1.6f, alive.plan.site.middle.y + 6f);

    [Test]
    public void WhoIsAtTheFireByTheHour()
    {
        var shown = new FireSung(alive);
        for (float hour = 17f; hour < 22.5f; hour += 0.25f)
        {
            var here = AtTheFire(shown, alive.SecondsAt(hour));
            TestContext.Out?.WriteLine($"{hour:0.00}: {here.Count}, children {here.Count(i => alive.life.people[i].StayAt(alive.SecondsAt(hour)).post.Rings)} running; {string.Join(" ", here.Select(i => alive.life.people[i].name))}");
        }
        Assert.GreaterOrEqual(AtTheFire(shown, alive.SecondsAt(Hour)).Count, 20);
    }

    static (FireSung shown, float from) Sung(FireSong song)
    {
        float from = alive.SecondsAt(Hour);
        var shown = new FireSung(alive);
        shown.Begins(song, from);
        return (shown, from);
    }

    static List<int> AtTheFire(FireSung shown, float t) => Enumerable.Range(0, alive.life.people.Count).Where(i => shown.AtTheFire(i, t)).ToList();

    static LiveNow Now(FireSung shown, int who, float t) => shown.Now(who, alive.life.Now(alive.life.people[who], shown.Own(who, t)), t, Crew);

    [Test]
    public void ALackingLineLastsAsLongAsItWouldHave()
    {
        FireSong none = new(0), all = new(15);
        for (int l = 0; l < SongPieces.Lines; l++)
        {
            Assert.AreEqual(all.lines[l].from, none.lines[l].from, 1e-4f);
            Assert.AreEqual(all.lines[l].to, none.lines[l].to, 1e-4f);
            Assert.That(all.lines[l].to - all.lines[l].from, Is.InRange(9f, 14f));
            TestContext.Out?.WriteLine($"line {l + 1}: breath at {all.lines[l].breath:0.0}, sung {all.lines[l].from:0.0} to {all.lines[l].to:0.0}");
        }
        Assert.That(all.Seconds, Is.InRange(50f, 70f), "the whole of it is about a minute");
    }

    [Test]
    public void TheVillagesOwnLineIsSungAndThenTheOldestLooksUp()
    {
        var song = new FireSong(FireSong.With(0, SongPieces.VillageLine));
        var (shown, from) = Sung(song);
        CollectionAssert.AreEqual(new[] { (SongPieces.SailLine, true), (SongPieces.EveningLine, false) }, song.lines.Select(l => (l.line, l.sung)));
        Assert.Greater(AtTheFire(shown, from).Max(i => Enumerable.Range(0, 20).Max(k => shown.Voice(i, from + song.lines[0].from + 2f + k * 0.1f) ?? 0f)), 0.2f);
        var lacks = song.lines[1];
        Assert.AreEqual(Crew, Now(shown, shown.TheOldest(from), from + Mathf.Lerp(lacks.from, lacks.to, 0.75f)).looks.Value);
        Assert.That(song.Seconds, Is.InRange(25f, 40f));
    }

    [Test]
    public void MouthsMoveWithTheLinesAndInASilenceNobodySingsOrHums()
    {
        var song = new FireSong(TwoLines);
        var (shown, from) = Sung(song);
        var here = AtTheFire(shown, from);
        TestContext.Out?.WriteLine($"{here.Count} at the fire: {string.Join(", ", here.Select(i => alive.life.people[i].name))}");
        Assert.GreaterOrEqual(here.Count, 12);
        for (float since = 0f; since < song.Seconds; since += Step)
        {
            var part = song.At(since, out var line);
            int open = here.Count(i => shown.Voice(i, from + since) > 0.05f);
            if (part != SongPart.Sung) Assert.AreEqual(0, open, $"{since:0.0} s, {part}");
        }
        foreach (var l in song.lines.Where(l => l.sung))
            for (float into = 1f; into < 8f; into += 1f)
                Assert.GreaterOrEqual(Enumerable.Range(0, 10).Max(k => here.Count(i => shown.Voice(i, from + l.from + into + k * 0.1f) > 0.2f)), here.Count / 2, $"line {l.line + 1} at {into}");
    }

    static float Pitch(LiveNow n) => n.looks is { } to ? Mathf.Atan2(to.y - n.at.y - 0.8f, new Vector2(to.x - n.at.x, to.z - n.at.z).magnitude) * Mathf.Rad2Deg : 0f;

    [Test]
    public void InTheSilenceEyesGoDownAndTheOldestLooksUpAtTheCrew()
    {
        var song = new FireSong(TwoLines);
        var (shown, from) = Sung(song);
        int oldest = shown.TheOldest(from);
        Assert.AreEqual(HomeCast.Neth, oldest);
        foreach (var l in song.lines.Where(l => !l.sung))
        {
            float early = from + Mathf.Lerp(l.from, l.to, 0.3f), late = from + Mathf.Lerp(l.from, l.to, 0.75f);
            foreach (int i in AtTheFire(shown, from))
            {
                Assert.Less(Pitch(Now(shown, i, early)), -40f, $"{alive.life.people[i].name} looks down");
                if (i != oldest) Assert.Less(Pitch(Now(shown, i, late)), -40f, $"{alive.life.people[i].name} still does");
            }
            Assert.AreEqual(Crew, Now(shown, oldest, late).looks.Value, "the oldest looks up at the crew");
            Assert.AreNotEqual(Crew, Now(shown, oldest, from + l.to + 0.1f).looks.Value);
        }
        foreach (var l in song.lines.Where(l => l.sung))
            foreach (int i in AtTheFire(shown, from)) Assert.Greater(Pitch(Now(shown, i, from + l.from + 3f)), -40f);
    }

    [Test]
    public void TheChildrenStopRunningAndNobodyJumps()
    {
        var song = new FireSong(TwoLines);
        var (shown, from) = Sung(song);
        var ringers = AtTheFire(shown, from).Where(i => alive.life.people[i].StayAt(from).post.Rings).ToList();
        TestContext.Out?.WriteLine($"running round the fire: {string.Join(", ", ringers.Select(i => alive.life.people[i].name))}");
        Assert.IsNotEmpty(ringers);
        foreach (int i in AtTheFire(shown, from))
        {
            var was = Now(shown, i, from - Step);
            for (float since = 0f; since < song.Seconds + 12f; since += Step)
            {
                var n = Now(shown, i, from + since);
                Assert.Less((n.at - was.at).magnitude, 0.45f, $"{alive.life.people[i].name} at {since:0.00} s");
                if (since > FireSong.Settles && since < song.Seconds) Assert.Less((n.at - was.at).magnitude, 1e-3f, $"{alive.life.people[i].name} is still while they sing");
                was = n;
            }
        }
    }

    [Test]
    public void ALineOnItsFirstNightIsItsBringersAlone()
    {
        var song = new FireSong(TwoLines, FireSong.With(0, SongPieces.EveningLine));
        var (shown, from) = Sung(song);
        var guest = Crew + Vector3.right;
        shown.SingsAlone = l => l == SongPieces.EveningLine ? guest : null;
        var l = song.lines[SongPieces.EveningLine];
        Assert.IsTrue(l.alone);
        foreach (int i in AtTheFire(shown, from))
            for (float into = 0f; into < l.to - l.from; into += 0.3f)
            {
                Assert.AreEqual(0f, shown.Voice(i, from + l.from + into) ?? 0f);
                Assert.AreEqual(guest, Now(shown, i, from + l.from + into).looks.Value);
            }
        Assert.Greater(Enumerable.Range(0, 20).Max(k => shown.Voice(HomeCast.Nel, from + song.lines[SongPieces.SailLine].from + 2f + k * 0.1f) ?? 0f), 0.2f);
    }

    [Test]
    public void TwoMachinesHaveTheSameSecondOfItThoughOneWasToldLater()
    {
        var song = new FireSong(TwoLines);
        var (one, from) = Sung(song);
        FireSung other = null;
        for (float since = 0f; since < song.Seconds + 5f; since += 0.37f)
        {
            if (other == null && since > 14f)
            {
                other = new FireSung(alive);
                other.Begins(new FireSong(song.known, song.fresh), from);
            }
            if (other == null) continue;
            for (int i = 0; i < alive.life.people.Count; i++)
            {
                LiveNow a = Now(one, i, from + since), b = Now(other, i, from + since);
                Assert.AreEqual((a.seen, a.at, a.turn, a.act, a.share, a.looks), (b.seen, b.at, b.turn, b.act, b.share, b.looks), $"{alive.life.people[i].name} at {since:0.0}");
                Assert.AreEqual(one.Voice(i, from + since), other.Voice(i, from + since));
            }
        }
        Assert.IsNotNull(other);
    }

    [Test]
    public void BrokenOffTheyGoOnWithWhatTheyDid()
    {
        var song = new FireSong(15);
        var (shown, from) = Sung(song);
        shown.BreaksOff(from + 20f);
        Assert.IsTrue(shown.On(from + 20.5f));
        Assert.IsFalse(shown.On(from + 25f));
        foreach (int i in AtTheFire(shown, from + 20f)) Assert.LessOrEqual(shown.Voice(i, from + 20.2f) ?? 0f, 0f);
    }
}
