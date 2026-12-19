// A carved boat's fittings (C176, SmallBoatParts): her rails follow her gunwale from end to end, her thwarts lie across her inside her sides, her thole pins stand on her rail round each oar's pivot, and a thing laid in her rests on her hollow, never under it.
using NUnit.Framework;
using UnityEngine;

public class SmallBoatPartsTests
{
    static readonly BoatDesign Canoe = BoatDesign.Canoe;

    [Test]
    public void HerRailsFollowHerGunwaleFromEndToEnd()
    {
        float reach = SmallBoatParts.Reach(Canoe);
        foreach (var p in SmallBoatParts.Rails(Canoe))
        {
            if (p.kind != BuiltParts.Kind.HandRail) continue;
            var on = SmallBoatParts.GunwaleAt(Canoe, p.at.z, p.at.x < 0f ? -1 : 1);
            Assert.That(Mathf.Abs(p.at.x - on.x), Is.LessThan(0.03f), "across at " + p.at.z);
            Assert.That(Mathf.Abs(p.at.y - on.y - SmallBoatParts.RailHigh * 0.5f), Is.LessThan(0.02f), "up at " + p.at.z);
            Assert.That(Mathf.Abs(p.at.z), Is.LessThanOrEqualTo(reach));
        }
    }

    [Test]
    public void HerThwartsLieAcrossHerAtHerGunwale()
    {
        foreach (var p in SmallBoatParts.Thwarts(Canoe, new[] { -1.3f, 1.3f }))
        {
            if (p.kind != BuiltParts.Kind.Board) continue;
            float half = HullPlan.HalfWidth(Canoe, p.at.z);
            Assert.That(p.size.x * 0.5f, Is.InRange(half, half + SmallBoatParts.RailThick));
            Assert.That(p.at.y, Is.LessThan(HullPlan.TopAt(Canoe, p.at.z)));
        }
    }

    [Test]
    public void HerTholePinsStandOnHerRailEitherSideOfThePivot()
    {
        var pivot = new Vector3(HullPlan.HalfWidth(Canoe, 0f), 0.05f, 0f);
        int pins = 0;
        foreach (var p in SmallBoatParts.OarPins(Canoe, 1, pivot))
        {
            if (p.kind != BuiltParts.Kind.Post) continue;
            pins++;
            Assert.That(Mathf.Abs(p.at.x - pivot.x), Is.LessThan(0.001f));
            Assert.That(p.at.y - p.size.z * 0.5f, Is.LessThan(HullPlan.TopAt(Canoe, 0f)));
            Assert.That(p.at.y + p.size.z * 0.5f, Is.GreaterThan(pivot.y));
        }
        Assert.That(pins, Is.EqualTo(2));
    }

    [Test]
    public void AThingLaidInHerRestsOnHerHollow()
    {
        foreach (float z in new[] { -1.5f, 0f, 1.5f })
            foreach (float x in new[] { 0f, 0.1f, 0.2f })
            {
                float y = SmallBoatParts.InsideAt(Canoe, x, z);
                Assert.That(y, Is.InRange(HullPlan.BottomAt(Canoe, z) - 0.001f, HullPlan.TopAt(Canoe, z) + 0.001f));
                if (Mathf.Abs(x) < HullPlan.HalfWidth(Canoe, z)) Assert.That(Mathf.Abs(HullPlan.HalfWidthAt(Canoe, z, y) - x), Is.LessThan(0.01f));
            }
    }
}
