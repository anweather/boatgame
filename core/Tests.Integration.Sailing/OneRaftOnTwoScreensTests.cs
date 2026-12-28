// One raft in one place on two friends' screens (#1772): the core's raft under sail with three aboard, and tied at the dock, said over a wire that is late, loses, and stops, to a friend whose machine stands still for a while. As drawn she is where the host has her at the same shared moment, but for the moments after a stop in which she glides to her place; a report that takes this frame's clock and the last frame's place sets her metres off after a stop of the friend's of about a second (the 3 to 4 m of the Mac's round), and one written when the frame is drawn does not.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class OneRaftOnTwoScreensTests
{
    const float Dt = CoreBody.PhysicsStep, Seconds = 70f, WindLevel = 3f, Limit = 2f;

    static List<Vector3> sailed, tied;

    static List<Vector3> Way(bool atTheDock)
    {
        var w = SeaWeather.OfWind(WindLevel);
        w.gusts = 0f;
        w.windToward = new Vector2(0f, 1f);
        var waves = new SeaWaves();
        waves.Build(1, w);
        var raft = new CoreBoat(BoatDesign.Raft, new OpenSea(waves) { strength = w.windStrength }, Vector3.zero, 60f) { wind = w.Wind };
        foreach (float z in new[] { -1f, 0f, 1f }) raft.passengers.Add((75f, new Vector3(0f, 0.9f, z)));
        raft.step.SetAll(atTheDock ? 0f : 1f);
        if (atTheDock)
        {
            raft.step.tied = true;
            raft.step.painterCleat = new Vector3(0f, 0.2f, BoatDesign.Raft.length * 0.5f);
            raft.step.post = raft.body.TransformPoint(raft.step.painterCleat) + Vector3.up;
            raft.step.tieLength = 2f;
        }
        raft.LayOnSea();
        var way = new List<Vector3>();
        for (float t = 0f; t < 20f + Seconds; t += Dt)
        {
            var sail = raft.step.Sail;
            sail.sheet = Mathf.MoveTowards(sail.sheet, sail.BestSheet(), 40f * Dt);
            raft.Tick();
            if (t >= 20f) way.Add(raft.body.position);
        }
        return way;
    }

    static System.Func<double, Vector3> Along(List<Vector3> way) => clock =>
    {
        double at = System.Math.Clamp(clock / Dt, 0.0, way.Count - 1.001);
        int i = (int)at;
        return Vector3.Lerp(way[i], way[i + 1], (float)(at - i));
    };

    [OneTimeSetUp]
    public void Sails()
    {
        sailed = Way(false);
        tied = Way(true);
    }

    static TwoScreens Case(string which, List<Vector3> way)
    {
        var two = new TwoScreens(Along(way));
        switch (which)
        {
            case "nothing amiss": break;
            case "late 0.15 s": two.wire.late = 0.15; break;
            case "one packet in ten lost": two.wire.late = 0.03; two.wire.lost = 0.1f; break;
            case "the wire silent for 3 s": two.wire.silent = t => t > 20.0 && t < 23.0; break;
            case "the host stands still 0.6 s": two.hostStops = new[] { (20.0, 0.6), (30.5, 0.6), (41.2, 0.6) }; break;
            case "the host stands still 3 s": two.hostStops = new[] { (20.0, 3.0) }; break;
            case "the friend stands still 0.6 s": two.friendStops = Stops(0.6); break;
            case "the friend stands still 1 s": two.friendStops = Stops(1.0); break;
            case "the friend stands still 1.4 s": two.friendStops = Stops(1.4); break;
            case "the friend stands still 5 s": two.friendStops = new[] { (15.0, 5.0), (35.0, 5.0) }; break;
            case "the first drawing's stops": two.friendStops = new[] { (12.0, 3.5), (16.0, 9.5), (26.2, 2.5), (29.6, 1.2), (31.5, 0.9) }; break;
            case "ten frames a second": two.friendFrame = 0.1; break;
        }
        return two.Run(Seconds);
    }

    static (double, double)[] Stops(double seconds) => new[] { (12.3, seconds), (20.15, seconds), (28.6, seconds), (37.45, seconds), (46.9, seconds) };

    static readonly string[] Cases =
    {
        "nothing amiss", "late 0.15 s", "one packet in ten lost", "the wire silent for 3 s", "the host stands still 0.6 s", "the host stands still 3 s",
        "the friend stands still 0.6 s", "the friend stands still 1 s", "the friend stands still 1.4 s", "the friend stands still 5 s", "the first drawing's stops", "ten frames a second",
    };

    [Test]
    public void AReportWrittenWhenTheFrameIsDrawnHasHerWhereTheHostHasHer([ValueSource(nameof(Cases))] string which, [Values(false, true)] bool atTheDock)
    {
        var two = Case(which, atTheDock ? tied : sailed);
        var (inUpdate, asDrawn, drawn) = (two.WorstReported(false), two.WorstReported(true), two.DrawnApart(0.5f));
        TestContext.Out?.WriteLine($"| {which} | {(atTheDock ? "tied" : "sailing")} | {inUpdate.apart:0.00} (a frame of {inUpdate.at.took:0.00} s) | {asDrawn.apart:0.00} | {drawn.most:0.00}, over 0.5 m for {drawn.seconds:0.00} s |");
        Assert.Less(asDrawn.apart, 1f, "the report");
        Assert.Less(drawn.seconds, 1.5, "she is back in her place soon after every stop");
    }

    [TestCase("the friend stands still 0.6 s"), TestCase("the friend stands still 1 s"), TestCase("the friend stands still 1.4 s")]
    public void AReportWrittenInUpdateSetThisFramesClockBesideTheLastFramesRaft(string which)
    {
        var worst = Case(which, sailed).WorstReported(false);
        Assert.Greater(worst.apart, Limit);
        Assert.Greater(worst.at.took, 0.5, "the frame after the stop");
    }
}
