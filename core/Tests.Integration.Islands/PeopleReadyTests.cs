// A village's new day is put up a part a picture (brief 638): what the thread that draws still works out in the picture in which everybody goes over to the new day, their talk, the song's hearers and each near body's life begun anew, is under two thousandths of a second by .NET once the worker that laid the day has gone through it.
using System;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable]
public class PeopleReadyTests
{
    const double MostMs = 2.0;
    const int Seed = 1;

    static string People(params string[] parts)
    {
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (!Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "Boat", "People"))) d = d.Parent;
        return Path.Combine(d.FullName, "unity", "Assets", "Boat", "People", Path.Combine(parts));
    }

    static double Ms(Action work)
    {
        const string Part = "a part timed by a test";
        Cost.CountThisThread();
        double Spent() => Cost.SpentSince(Array.Empty<long>(), name => name == Part);
        double before = Spent();
        using (Cost.Of(Part)) work();
        return Spent() - before;
    }

    [Test]
    public void EverybodyGoesOverToANewDayInUnderTwoThousandths()
    {
        var rows = new PeopleRows(File.ReadAllText(People("people.txt")), File.ReadAllText(People("parts.txt")));
        var frames = PersonFrame.Read(File.ReadAllText(People("bodies.txt")));
        var moves = new PersonMoves();
        foreach (var f in Directory.GetFiles(People("Moves"), "*.bytes")) moves.Add(Path.GetFileNameWithoutExtension(f), File.ReadAllBytes(f));
        var acting = new PersonActing(moves);
        var alive = HomeVillageAlive.Of(IslandPlan.Home(Seed), rows, frames, 3);
        float noon = alive.SecondsAt(12f);
        void GoesOver()
        {
            var talking = new VillageTalking(alive, acting, new SpokenBook());
            new FireSung(alive);
            foreach (var p in alive.life.people) new LiveBody(p, acting, Seed);
            GC.KeepAlive(talking);
        }
        void Everybody(VillageTalking talking)
        {
            for (int i = 0; i < alive.life.people.Count; i++) talking.shown.Now(i, noon, Vector3.zero, 0.02f);
        }
        double cold = Ms(GoesOver), coldSeen = Ms(() => Everybody(new VillageTalking(alive, acting, new SpokenBook())));
        System.Threading.Tasks.Task.Run(() => PeopleReady.GoneThrough(alive, acting, Seed)).Wait();
        double over = double.MaxValue, seen = double.MaxValue;
        for (int k = 0; k < 9; k++)
        {
            over = Math.Min(over, Ms(GoesOver));
            var talking = new VillageTalking(alive, acting, new SpokenBook());
            seen = Math.Min(seen, Ms(() => Everybody(talking)));
        }
        TestContext.Out.WriteLine($"{alive.life.people.Count} people go over to a new day: {cold:0.0} ms the first time, {over:0.00} once gone through; where everybody is {coldSeen:0.0} and {seen:0.00}");
        Assert.That(over, Is.LessThan(MostMs));
        Assert.That(seen, Is.LessThan(MostMs));
    }
}
