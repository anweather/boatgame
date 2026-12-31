// The valley's chemistry made ready ahead of play: its files read on a worker and its world made and stepped here, the way the game does it, is tick for tick the world read, made and stepped on one thread; a world made whole on a worker still refuses to be stepped here (the evening of 24 December: refused at every step).
using System;
using System.IO;
using System.Threading;
using NUnit.Framework;
using UnityEngine;

public class ValleyMadeAheadTests
{
    static string Streaming(string folder)
    {
        string path = Path.Combine("unity", "Assets", "StreamingAssets", folder);
        var dir = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (dir != null && !Directory.Exists(Path.Combine(dir.FullName, path))) dir = dir.Parent;
        return Path.Combine(dir.FullName, path);
    }

    static T OnAWorker<T>(Func<T> work)
    {
        T made = default;
        var worker = new Thread(() => made = work());
        worker.Start();
        worker.Join();
        return made;
    }

    static Vector2 Landing(ValleyChemistry v) => IslandPlan.ValleyShore(IslandPlan.MakeValley(1, v.cells.ground));

    [Test]
    public void ReadOnAWorkerAndMadeHereItStepsAsTheWorldMadeWholeHere()
    {
        string rules = Streaming("Chemistry"), isle = Streaming("ValleyIsle");
        var ahead = OnAWorker(() => ValleyChemistry.Ahead.Read(rules, isle)).MakeWhereItIsStepped();
        var whole = ValleyChemistry.Read(rules, isle);
        var players = new[] { Landing(whole) };
        for (int t = 0; t < 12; t++)
        {
            if (t == 3)
                foreach (var v in new[] { ahead, whole })
                {
                    var (x, y) = v.CellOf(players[0]);
                    Assert.That(v.MeadowNear(x, y, out var meadow), Is.True);
                    Assert.That(v.Light(meadow.x, meadow.y), Is.GreaterThan(0), "it burns");
                }
            ahead.Step(players);
            whole.Step(players);
        }
        Assert.That(ahead.Awake, Is.GreaterThan(0));
        Assert.That(ahead.Hash(), Is.EqualTo(whole.Hash()));
    }

    [Test]
    public void AWorldMadeWholeOnAWorkerIsRefusedHere()
    {
        string rules = Streaming("Chemistry"), isle = Streaming("ValleyIsle");
        var elsewhere = OnAWorker(() => ValleyChemistry.Read(rules, isle));
        Assert.Throws<InvalidOperationException>(() => elsewhere.Step(new[] { Landing(elsewhere) }));
    }

    [Test]
    public void TheGameMakesNoWorldOnAWorker()
    {
        string shown = File.ReadAllText(Path.Combine(Streaming("Chemistry"), "..", "..", "Boat", "Scripts", "ValleyChem", "ValleyChemShown.cs"));
        Assert.That(shown, Does.Contain("Ahead.Read(rules, isle, stands: "));
        Assert.That(shown, Does.Not.Contain("ValleyChemistry.Read("));
        Assert.That(shown, Does.Not.Contain("new ValleyChemistry("));
    }
}
