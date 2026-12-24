// Five hundred seeded walks through the people of three places (#149, PeopleMakeWay, WayWalk): the caps at dusk, the stilts and the home village, by one player and by four, walking, running at people, stopping in the middle, standing in the narrow and four abreast. Nobody goes into a wall or steps nearer to a player than 0.45 m, nobody is stuck, and two seconds after the last player is gone everybody is on their way again but the few who are still stepping round each other; the few pairs that overlap are ones the clock itself lays on each other.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class MakeWayWalksTests
{
    static string People(string name)
    {
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (!Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "Boat", "People"))) d = d.Parent;
        return File.ReadAllText(Path.Combine(d.FullName, "unity", "Assets", "Boat", "People", name));
    }

    static WayPlace Place(string name)
    {
        var rows = new PeopleRows(People("people.txt"), People("parts.txt"));
        var frames = PersonFrame.Read(People("bodies.txt"));
        return name switch { "the caps" => WayPlace.Caps(rows, frames), "the stilts" => WayPlace.Stilts(rows, frames), _ => WayPlace.Home(rows, frames) };
    }

    [TestCase("the caps", 200)]
    [TestCase("the stilts", 150)]
    [TestCase("the home village", 150)]
    public void SeededWalksGoThroughNobodyAndNoWallAndLeaveEverybodyOnTheirWay(string name, int walks)
    {
        var place = Place(name);
        var sum = new WayJudged();
        for (int k = 0; k < walks; k++) sum.Add(WayJudged.Of(place, WayWalk.Of(place, k, k % 2 == 0 ? 1 : 4)));
        TestContext.Out.WriteLine($"{name}, {walks} walks: {sum}");
        foreach (var s in sum.said.Take(30)) TestContext.Out.WriteLine("  " + s);
        Assert.Greater(sum.met, walks);
        Assert.Greater(sum.aside, walks / 3);
        Assert.AreEqual(0, sum.walls);
        Assert.AreEqual(0, sum.tooNear);
        Assert.LessOrEqual(sum.through, walks / 20);
        Assert.LessOrEqual(sum.left, sum.met / 40);
        Assert.Less(sum.longestBehind, 20f);
    }

    [Test]
    public void BetweenAWallAndFourWhoRunNobodyStepsNearerAtAnyMomentAndFrameRate([Values(20f, 30f, 45f, 60f)] float rate)
    {
        var place = Place("the caps");
        var sum = new WayJudged();
        for (int k = -40; k < 40; k++)
        {
            var walk = WayWalk.Of(place, 91, 4);
            walk.start += k * 0.037f;
            sum.Add(WayJudged.Of(place, walk, rate));
        }
        Assert.Greater(sum.runInto, 0, "they are run at");
        Assert.AreEqual(0, sum.walls);
        Assert.AreEqual(0, sum.tooNear, string.Join("\n", sum.said.Where(s => s.Contains("stepped to")).Take(12)));
    }

    [Test]
    public void TheCapsStandInsAreDrawnWhereTheClockHasThemUntilAPlayerComes()
    {
        var settlement = TestGroundVillages.Plan(CapLanding.Key);
        var folk = CapCompany.Gathered(new CapTown(CapLanding.Plan, settlement).Folk(CapHour.Dusk, settlement), CapLanding.Plan);
        var strolls = folk.Select(f => CapStroll.Of(f, CapLanding.Plan)).Where(s => s != null).ToList();
        var way = new CapFolkWay(strolls, folk.Where(f => CapStroll.Of(f, CapLanding.Plan) == null), WayPlace.Kept(CapLanding.Key));
        var players = new WayPlayer[1];
        const float dt = 1f / 30f;
        for (float t = 100f; t < 101f; t += dt)
        {
            way.Step(t, dt, players, 0, true);
            foreach (var s in strolls) Assert.AreEqual(s.At(t), way.Drawn(s, t));
        }
        var met = strolls.OrderBy(s => (s.At(104f).at - new Vector3(296f, s.At(104f).at.y, 195f)).magnitude).First();
        var stands = met.At(104f).at;
        float off = 0f, nearest = 99f;
        for (float t = 101f; t < 106f; t += dt)
        {
            players[0] = new WayPlayer { at = stands };
            way.Step(t, dt, players, 1, true);
            foreach (var s in strolls)
            {
                var (at, _, _) = way.Drawn(s, t);
                off = Mathf.Max(off, (at - s.At(t).at).magnitude);
                if (t > 102f) nearest = Mathf.Min(nearest, new Vector2(at.x - stands.x, at.z - stands.z).magnitude);
            }
        }
        Assert.Greater(off, 0.3f);
        Assert.GreaterOrEqual(nearest, PeopleMakeWay.PlayerApart - 0.01f);
    }

    [Test]
    public void WhatALoadCallsIsShortAndNeverTheSameTwiceRunning()
    {
        foreach (var voice in CityVoices.All.Concat(CityVoices.Villages))
            for (int time = 0; time < 6; time++)
            {
                string said = WayCalls.Say(voice, 1, 7, time);
                Assert.LessOrEqual(said.Split(' ').Length, 7, said);
                Assert.AreNotEqual(said, WayCalls.Say(voice, 1, 7, time + 1));
            }
    }
}
