using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The wings of sailcloth where they are lent (PlaceWings of the hanging side) and as they are made (WingMade): the rack stands in the hollow's air and not in its rock, the run to the Lip's end is clear of people at every hour, one wakes on the boards, whoever leaps meets no rock, and the wing is cheap enough to have four of in sight.
public class PlaceWingsTests
{
    static readonly PlaceWings Wings = PeakHangingGround.Wings;

    static Vector3 InPlace(int wing, Vector3 own)
    {
        own.x *= WingCarry.Folded;
        return Wings.Peg(wing) - Vector3.up * 1.18f + Quaternion.Euler(0f, Wings.rackYaw, 0f) * own;
    }

    [Test]
    public void TheRackAndItsWingsLieInTheAir()
    {
        for (int wing = 0; wing < WingKeeping.Wings; wing++)
            for (float s = 0f; s <= 1f; s += 0.25f)
                foreach (float v in new[] { 0f, 0.5f, 1f })
                    foreach (float side in new[] { -1f, 1f })
                    {
                        var p = InPlace(wing, WingMade.On(s, v, side));
                        Assert.LessOrEqual(PeakRock.Rock(p), 0f, $"wing {wing} at {p} is in the rock");
                        Assert.IsTrue(Wings.Allowed(p));
                    }
        Assert.IsTrue(Wings.AtTheRack(new Vector3(39.5f, 20.05f, 108.6f)));
        Assert.IsFalse(Wings.AtTheRack(Wings.stand), "both hands on the Lip are no hands at the rack");
    }

    [Test]
    public void TheRunIsClearOfPeopleAtEveryHour()
    {
        foreach (PlaceHour hour in System.Enum.GetValues(typeof(PlaceHour)))
            foreach (var p in PeakFolk.At(hour).Where(p => p.at.y > 19f && p.at.y < 22f && p.at.x > 21f && p.at.x < 44f))
                Assert.Greater(Mathf.Abs(p.at.z - Wings.stand.z), 1.2f, $"somebody at {p.at} at {hour}");
    }

    [Test]
    public void OneWakesOnTheBoardsAndTheWingOpensThere()
    {
        var lip = PeakWays.All.First(w => w.name == PeakWays.Lip);
        Assert.Less(Mathf.Abs(Wings.stand.z - lip.line[0].z), lip.half);
        Assert.That(Wings.stand.x, Is.InRange(lip.line[1].x, lip.line[0].x));
        Assert.IsTrue(Wings.Opens(Wings.stand) && Wings.Allowed(Wings.stand));
        Assert.IsFalse(Wings.Opens(Wings.rack));
        Assert.IsFalse(Wings.Allowed(new Vector3(48.4f, 20f, 108f)), "it goes down the stair");
        Assert.IsTrue(Wings.Allowed(lip.line[1] + new Vector3(-1f, -0.5f, 0f)), "one is stopped at the end of the boards");
        Assert.AreEqual(-90f, Wings.Yaw, 4f);
    }

    [Test]
    public void ThereIsNoRockWhereOneLeaps([Values(0f, 2f)] float wind)
    {
        var day = new WingDay { hour = 17f, wind = new Vector2(0f, wind), wall = Wings.wall, intoWall = Wings.intoWall, sea = -PeakHeight };
        var f = new WingFlight(new Vector3(22f, 20.03f, 111.2f), -Mathf.PI / 2f, 4f, day.Air) { surface = (_, _) => -PeakHeight, water = (_, _) => true, rock = (_, b) => PeakRock.Rock(b) > 0f };
        for (int i = 0; i < 60 * 40; i++) f.Goes(1f / 60f, new WingWish(Vector2.zero, f.wing.heading, 2));
        Assert.IsTrue(f.Flies, $"{f.Ended} at {f.wing.at}");
        Assert.Less(f.wing.at.x, -200f);
    }

    const float PeakHeight = 2225f;

    [Test]
    public void AWingIsCheap()
    {
        var all = WingMade.All();
        var tris = all.ToDictionary(r => r.type, r =>
        {
            var m = new KitMesh();
            m.Add(r, Vector3.zero, Quaternion.identity);
            return m.skins.Sum(s => s.triangles.Count / 3);
        });
        foreach (var (name, n) in tris) TestContext.Out?.WriteLine($"{name}: {n}");
        Assert.Less(tris[WingMade.Cloth] + tris[WingMade.Frame], 5000);
        Assert.Greater(tris[WingMade.Cloth], 600);
        Assert.Less(tris[WingMade.Drop] * WingSeen.Drops, 1600);
    }
}
