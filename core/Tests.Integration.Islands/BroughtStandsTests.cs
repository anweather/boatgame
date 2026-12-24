using NUnit.Framework;
using UnityEngine;

// What a crew brings to the three far towns (BroughtPlaces) stands on those towns' own ground and in nobody's house: the hooks and the dish on the rock where the lift comes up, the fire and the bench on the Lip's boards, the box and the timber on the cave's floor, the gate's lamp by the water, the glass in open water beside the bell.
public class BroughtStandsTests
{
    [Test]
    public void ThePeaksLieOnRockAndOnTheLip()
    {
        foreach (var thing in new[] { Brought.Fish, Brought.Salt })
        {
            var at = BroughtPlaces.Of(FarTown.Peak, thing).at;
            Assert.Greater(PeakRock.Rock(at + Vector3.down * 0.35f), 0f, $"{thing}: rock under it");
            Assert.Less(PeakRock.Rock(at + Vector3.up * 1f), 0f, $"{thing}: air over it");
            Assert.Less(PeakHanging.Housed(at + Vector3.up), 0f, $"{thing}: in no house");
        }
        var lip = System.Array.Find(PeakWays.All, w => w.name == PeakWays.Lip);
        foreach (var at in new[] { BroughtPlaces.Lip, BroughtPlaces.LipBench, BroughtPlaces.Of(FarTown.Peak, Brought.Timber).at })
        {
            Assert.AreEqual(lip.line[0].y, at.y, 0.05f);
            Assert.That(at.x, Is.InRange(lip.line[1].x, lip.line[0].x));
            Assert.Less(Mathf.Abs(at.z - lip.line[0].z), lip.half);
        }
        Assert.Greater(Mathf.Abs(BroughtPlaces.LipBench.z - lip.line[0].z), 0.6f, "one still walks past the bench to the end");
    }

    [Test]
    public void TheHollowsLieOnItsFloorAndItsStageOnTheWater()
    {
        var solid = new HollowSolid();
        foreach (var thing in new[] { Brought.Timber, Brought.Nut, Brought.Cloth })
        {
            var at = BroughtPlaces.Of(FarTown.Hollow, thing).at;
            Assert.AreEqual(at.y, solid.Ground(at.x, at.z, at.y + 1.6f), 0.3f, $"{thing}");
            foreach (var s in HollowSites.All)
                if (Mathf.Abs(s.at.y - at.y) < 3f) Assert.Greater(s.Off(at.x, at.z), 0.5f, $"{thing} in {s.name}");
        }
        foreach (var gift in new[] { TownGift.LidLamp, TownGift.SaltCake })
        {
            var at = BroughtPlaces.GivesAt(FarTown.Hollow, gift).at;
            Assert.That(at.y - solid.Ground(at.x, at.z, at.y + 1.6f), Is.InRange(-0.05f, 0.7f), $"{gift}");
        }
        var post = BroughtPlaces.GatePost(false);
        TestContext.Out?.WriteLine($"the gate's post: ground {solid.Ground(post.x, post.z, post.y + 1.6f):0.00}, {HollowPlan.Nearest(new Vector2(post.x, post.z), System.Array.ConvertAll(HollowPlan.Kerb.at, p => new Vector2(p.x, p.z)), out _):0.0} m from the kerb's middle");
        Assert.Less(BroughtPlaces.Stage.y, HollowPlan.Kerb.at[^1].y);
        Assert.Greater(BroughtPlaces.Stage.y, HollowPlan.Lake);
    }

    [Test]
    public void TheGlassHangsInOpenWaterInSightOfTheBell()
    {
        var bell = new DeepRide();
        var field = new DeepField(new DeepTown());
        for (int k = 0; k < 2; k++)
        {
            var at = BroughtPlaces.GlassAt(k);
            TestContext.Out?.WriteLine($"glass {k}: rock {field.Rock(at + Vector3.up * 0.3f):0.0} m off, a house {field.Off(at + Vector3.up * 0.3f):0.0}");
            Assert.Greater(field.Off(at + Vector3.up * 0.3f), 0.3f, $"glass {k} stands clear");
        }
        var off = BroughtPlaces.GlassAt(0) - bell.at;
        Assert.That(off.magnitude, Is.InRange(DeepRide.Wide + 1f, 8f));
        var dish = BroughtPlaces.Of(FarTown.Deep, Brought.Flame);
        Assert.Less(new Vector2(dish.at.x, dish.at.z).magnitude + 0.36f, DeepRide.Wide, "the shell floats in the round of water");
        Assert.That(dish.at.y, Is.InRange(DeepRide.WaterIn(DeepRide.Below), 0.6f));
    }
}
