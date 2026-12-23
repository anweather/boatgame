// The home village by ear (HomeVillageHeard, TownHearing): its list reads, every clip of it is in the game, each thing is heard at its hour and place and not at another, talk behind a wall is dulled, the wet hushes the crickets and brings the drips, and all of it together at the square is quieter than a sea that is no louder than the lagoon's own.
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable]
public class HomeVillageHeardTests
{
    static HomeVillagePlan plan;
    static TownSounds town;
    static TownShape shape;
    static bool wasMade;

    [OneTimeSetUp]
    public void Laid()
    {
        wasMade = HomeVillageLaid.Made;
        HomeVillageLaid.Made = true;
        plan = HomeVillageLaid.PlanOf(IslandPlan.Home(1));
        var heard = HomeVillageHeard.Of(plan);
        town = TownSounds.Read(heard.list);
        shape = new TownShape();
        foreach (var r in heard.rooms)
        {
            double a = r.turn * System.Math.PI / 180.0;
            shape.rooms.Add(new TownShape.Room(D(r.at), D(r.size), System.Math.Sin(a), System.Math.Cos(a), r.doors.Select(D).ToArray()));
        }
        foreach (var c in heard.canopies) shape.canopies.Add(new double[] { c.x, c.y, c.z, c.w });
    }

    [OneTimeTearDown]
    public void Left() => HomeVillageLaid.Made = wasMade;

    static double[] D(Vector3 v) => new double[] { v.x, v.y, v.z };

    static Vector3 Ear(float u, float v)
    {
        var p = plan.site.At(u, v);
        return new Vector3(p.x, HomeVillageAlive.Ground(plan, p) + 1.6f, p.y);
    }

    static double Loud(string name, Vector3 ear, float hour, float wet = 0f)
    {
        int i = town.sounds.FindIndex(s => s.name == name);
        Assert.GreaterOrEqual(i, 0, name);
        double most = 0.0;
        for (int k = 0; k < 240; k++)
            foreach (var h in TownHearing.Heard(town, shape, D(ear), new TownNow { clock = 5000 + k * 0.5, hour = hour, wet = wet }))
                if (h.sound == i) most = System.Math.Max(most, h.loud);
        return most;
    }

    [Test]
    public void EveryClipIsInTheGame()
    {
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (!Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "Resources", "TownSound"))) d = d.Parent;
        foreach (var c in town.clips.Values) FileAssert.Exists(Path.Combine(d.FullName, "unity", "Assets", "Resources", "TownSound", c.file));
        foreach (var s in town.sounds) Assert.IsTrue(town.clips.ContainsKey(s.clip), s.name);
    }

    [Test]
    public void EachIsHeardAtItsHour()
    {
        var square = Ear(3f, 4f);
        Assert.Greater(Loud("the loom", Ear(1.5f, -3f), 9f), 0.05);
        Assert.AreEqual(0.0, Loud("the loom", Ear(1.5f, -3f), 21f));
        Assert.Greater(Loud("a mallet at the boats", Ear(8f, 40f), 9f), 0.02);
        Assert.Greater(Loud("the birds at five", square, 5.2f), 0.02);
        Assert.AreEqual(0.0, Loud("the birds at five", square, 12f));
        Assert.Greater(Loud("crickets", Ear(-14f, -10f), 22f), 0.02);
        Assert.AreEqual(0.0, Loud("crickets", Ear(-14f, -10f), 12f));
        Assert.Greater(Loud("talk round the fire", square, 18.8f), 0.05);
    }

    [Test]
    public void TheWetHushesTheCricketsAndBringsTheDripsAndTheTalkGoesIn()
    {
        var square = Ear(3f, 4f);
        Assert.AreEqual(0.0, Loud("crickets", Ear(-14f, -10f), 22f, 1f));
        Assert.AreEqual(0.0, Loud("talk round the fire", square, 18.8f, 1f));
        var door = plan.huts.First(h => h.household.People > 0 && h.form != HomeForm.Shed).DoorOut;
        var ear = new Vector3(door.x, HomeVillageAlive.Ground(plan, door) + 1.6f, door.y);
        Assert.AreEqual(0.0, Loud("drips off the roofs", ear, 15f));
        Assert.Greater(Loud("drips off the roofs", ear, 15f, 1f), 0.03);
        Assert.Greater(Loud("talk under the roofs in the rain", ear, 15f, 1f), 0.01);
    }

    [Test]
    public void TalkBehindAWallIsAMutterBesideTalkInTheRoom()
    {
        var h = plan.huts.First(x => x.household.People > 0 && x.form != HomeForm.Shed);
        var within = new Vector3(h.at.x + 0.6f, h.floor + 1.5f, h.at.y);
        var back = h.at - h.Front * (0.5f * h.deep + 1.6f);
        var outside = new Vector3(back.x, h.floor + 1.5f, back.y);
        double inRoom = Loud("talk behind a wall", within, 20.4f), beyond = Loud("talk behind a wall", outside, 20.4f);
        TestContext.Out.WriteLine($"in the room {inRoom:0.000}, behind the wall {beyond:0.000}");
        Assert.Greater(inRoom, 0.1);
        Assert.That(beyond, Is.InRange(0.004, inRoom * 0.6));
    }

    [Test]
    public void AllTogetherAreUnderTheSea()
    {
        double most = 0.0;
        foreach (float hour in new[] { 5.2f, 9f, 12.5f, 15f, 18.8f, 22f })
        {
            double sum = 0.0;
            for (int k = 0; k < 40; k++)
                foreach (var h in TownHearing.Heard(town, shape, D(Ear(-1.3f, 26f)), new TownNow { clock = 7000 + k, hour = hour })) sum += h.loud * h.loud * 0.0072;
            double db = 10.0 * System.Math.Log10(sum / 40 + 1e-12);
            TestContext.Out.WriteLine($"at {hour:0.0} on the way to the dock: {db:0.0} dB of full");
            most = System.Math.Max(most, sum / 40);
        }
        Assert.Less(10.0 * System.Math.Log10(most), -36.0, "the village's middle loudness where the beach begins, its clips at -21 dB");
    }
}
