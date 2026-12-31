using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// What everybody of the castle town does, by a life that has been asked at every step of hours and has let go of old beats, against one made new at that moment: the same place, act, look and share; and the kept one, asked at every frame, throws away little.
public class NobodyDoesAnotherThingTests
{
    const float Hour = 200f;

    static readonly Lazy<(List<CastlePerson> folk, PeopleRows rows, Dictionary<string, PersonFrame> frames)> kept = new(() =>
    {
        var at = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (!Directory.Exists(Path.Combine(at.FullName, "unity", "Assets"))) at = at.Parent;
        string folder = Path.Combine(at.FullName, "unity", "Assets", "Resources", CastleKept.Folder);
        return (CastleKept.Read(File.ReadAllBytes(Path.Combine(folder, CastleKept.File + ".bytes"))).folk, new PeopleRows(File.ReadAllText(Path.Combine(folder, "people.txt")), ""), PersonFrame.Read(File.ReadAllText(Path.Combine(folder, "bodies.txt"))));
    });

    static CastleAlive Alive() => new(1, kept.Value.folk, Vector2.zero, kept.Value.rows, kept.Value.frames, Hour, 3);

    static object Said(LiveNow n) => (n.seen, n.speaks, n.walks, n.at, n.turn, n.seat, n.actTime, (n.act?.name, n.was?.name, n.wasTime, n.wasSeat, n.share, n.pace, n.looks));

    static ulong Print(VillageLife life, IEnumerable<LivePerson> people, float from, float to, float step)
    {
        ulong sum = 17;
        for (float t = from; t < to; t += step)
            foreach (var p in people)
                foreach (char c in Said(life.Now(p, t)).ToString()) sum = unchecked((sum ^ c) * 1099511628211UL);
        return sum;
    }

    [Test]
    public void AfterHoursAskedTheyDoWhatALifeMadeNewSays()
    {
        VillageLife old = Alive().life, fresh;
        var some = old.people.Where(p => p.index % 3 == 0).ToList();
        float from = 9f * Hour;
        for (int k = 0; k < 1200; k++)
        {
            float t = from + k * 0.9f;
            foreach (var p in some) old.Now(p, t);
            if (k % 200 != 199) continue;
            fresh = Alive().life;
            foreach (var p in some) Assert.That(Said(old.Now(p, t)), Is.EqualTo(Said(fresh.Now(fresh.people[p.index], t))), $"{p.index} at {t}");
        }
        TestContext.Out?.WriteLine($"the castle's day prints {Print(old, some, 10f * Hour, 11f * Hour, 0.7f):x}");
    }

    [Test]
    public void AMinuteOfThemThrowsAwayLittle()
    {
        var life = Alive().life;
        float from = 10.5f * Hour;
        for (int k = 0; k < 1200; k++) foreach (var p in life.people) life.Now(p, from + k / 60f);
        long was = GC.GetAllocatedBytesForCurrentThread();
        for (int k = 1200; k < 1200 + 3600; k++) foreach (var p in life.people) life.Now(p, from + k / 60f);
        double kb = (GC.GetAllocatedBytesForCurrentThread() - was) / 1024.0 / 60.0;
        TestContext.Out?.WriteLine($"{kb:0.0} KB a second for {life.people.Count} people");
        Assert.That(kb, Is.LessThan(100.0));
    }
}
