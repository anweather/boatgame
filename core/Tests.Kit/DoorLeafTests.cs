// A door's leaf on its hinge (C62), on a plain made-up plot: shut it fills its doorway whichever jamb it hangs from; it swings into the room, or out over its porch, never the other way; it opens until it would touch what stands in its way and no further, and folds right back where nothing does; its latch cord hangs out only while it is shut and unlocked, a bar only while it is locked, and a store's never opens; of the ways it could be hung the one that opens widest is taken.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class DoorLeafTests
{
    const float Wide = 1f, High = 2f, Thick = 0.06f;
    static readonly Vector3 Hinge = new(4f, 0.2f, 1f);

    static KitLeaf Leaf(int side, int swing, bool store = false)
    {
        var door = new KitRecipe("chalk", "door", BuildingRole.House, false, Wide, Thick, 1);
        door.Begin(KitPart.Panel, CityLooks.WornPlank);
        door.Box(CityLooks.WornPlank, new Vector3(0f, 0f, -Thick), new Vector3(Wide, High, 0f));
        var leaf = new KitLeaf(door, Hinge, side, swing, Wide, High, Thick, Hinge.z - Thick, store);
        leaf.cord.Add(new KitSolid(SolidShape.Round, CityLooks.Rope, 0, new Vector3(0.9f, 1f, -Thick - 0.02f), new Vector3(0.02f, 0.3f, 0.02f), Quaternion.identity, 0));
        leaf.bar.Add(new KitSolid(SolidShape.Box, CityLooks.Stone, 0, Hinge, new Vector3(1.4f, 0.1f, 0.1f), Quaternion.identity, 0));
        return leaf;
    }

    static KitRecipe Plot(params (Vector3 lo, Vector3 hi)[] things)
    {
        var r = new KitRecipe("chalk", "house", BuildingRole.House, false, 8f, 8f, 1);
        r.Begin(KitPart.Post, CityLooks.Stone);
        foreach (var (lo, hi) in things) r.Box(CityLooks.Stone, lo, hi);
        return r;
    }

    static void Bounds(KitLeaf leaf, float degrees, out Vector3 lo, out Vector3 hi) => leaf.Bounds(degrees, out lo, out hi);

    [Test]
    public void ShutItFillsItsDoorwayWhicheverJambItHangsFrom()
    {
        foreach (int side in new[] { 1, -1 })
        {
            Bounds(Leaf(side, 1), 0f, out var lo, out var hi);
            Assert.AreEqual(side > 0 ? Hinge.x : Hinge.x - Wide, lo.x, 1e-3f);
            Assert.AreEqual(side > 0 ? Hinge.x + Wide : Hinge.x, hi.x, 1e-3f);
            Assert.AreEqual(Hinge.y, lo.y, 1e-3f);
            Assert.AreEqual(Hinge.y + High, hi.y, 1e-3f);
            Assert.AreEqual(Hinge.z - Thick, lo.z, 1e-3f, "no prouder than the wall's face");
            Assert.AreEqual(Hinge.z, hi.z, 1e-3f);
        }
    }

    [Test]
    public void ItSwingsIntoTheRoomOrOutOverItsPorchAndNeverTheOtherWay()
    {
        foreach (int side in new[] { 1, -1 })
        {
            Bounds(Leaf(side, 1), 90f, out var lo, out var hi);
            Assert.AreEqual(Hinge.z + Wide, hi.z, 0.01f, "square into the room");
            Assert.GreaterOrEqual(lo.z, Hinge.z - 0.01f);
            Bounds(Leaf(side, -1), 90f, out lo, out hi);
            Assert.AreEqual(Hinge.z - Wide, lo.z, 0.01f + Thick, "square out over the porch");
            Assert.LessOrEqual(hi.z, Hinge.z + 0.01f);
        }
    }

    [Test]
    public void ItOpensUntilItWouldTouchWhatStandsInItsWay()
    {
        foreach (int side in new[] { 1, -1 })
        {
            Assert.AreEqual(KitLeaf.Most, Leaf(side, 1).ClearTo(Plot()), 1e-3f, "nothing in its way: right back");
            float x = Hinge.x + side * 0.6f;
            var chest = Plot((new Vector3(x - 0.05f, 0f, Hinge.z + 0.6f), new Vector3(x + 0.05f, 1f, Hinge.z + 0.7f)));
            Assert.That(Leaf(side, 1).ClearTo(chest), Is.InRange(35f, 47f), "stopped by a post at 45 degrees");
            Assert.AreEqual(KitLeaf.Most, Leaf(side, -1).ClearTo(chest), 1e-3f, "a post in the room does not stop it swinging out");
            var shelf = Plot((new Vector3(x - 0.05f, 2.4f, Hinge.z + 0.6f), new Vector3(x + 0.05f, 2.6f, Hinge.z + 0.7f)));
            Assert.AreEqual(KitLeaf.Most, Leaf(side, 1).ClearTo(shelf), 1e-3f, "it passes under a shelf");
            var walled = Plot((new Vector3(Hinge.x - 2f, 0f, Hinge.z - 0.1f), new Vector3(Hinge.x + 2f, 3f, Hinge.z)));
            Assert.Less(Leaf(side, 1).ClearTo(walled), 0f, "a doorway walled up takes no leaf");
        }
    }

    [Test]
    public void ItsCordHangsOutOnlyWhileItIsShutAndUnlockedAndItsBarOnlyWhileItIsLocked()
    {
        var leaf = Leaf(1, 1);
        leaf.opens = 90f;
        bool Cord(KitLeaf.Drawn d, KitLeaf of) => of.As(d).Any(s => s.look == CityLooks.Rope);
        bool Bar(KitLeaf.Drawn d, KitLeaf of) => of.As(d).Any(s => s.look == CityLooks.Stone);
        Assert.IsTrue(Cord(KitLeaf.Drawn.Shut, leaf));
        Assert.IsFalse(Cord(KitLeaf.Drawn.Open, leaf));
        Assert.IsFalse(Cord(KitLeaf.Drawn.Barred, leaf));
        Assert.IsTrue(Bar(KitLeaf.Drawn.Barred, leaf));
        Assert.IsFalse(Bar(KitLeaf.Drawn.Shut, leaf));
        Assert.IsFalse(Bar(KitLeaf.Drawn.Open, leaf));
        float Deep(KitLeaf.Drawn d, KitLeaf of) => of.As(d).Where(s => s.look == CityLooks.WornPlank).Max(s => { s.Bounds(out _, out var hi); return hi.z; });
        Assert.Greater(Deep(KitLeaf.Drawn.Open, leaf), Hinge.z + 0.9f);
        Assert.Less(Deep(KitLeaf.Drawn.Shut, leaf), Hinge.z + 0.01f);
        var store = Leaf(1, 1, true);
        store.opens = 90f;
        foreach (KitLeaf.Drawn d in System.Enum.GetValues(typeof(KitLeaf.Drawn)))
        {
            Assert.IsTrue(Bar(d, store), "a store's is always barred");
            Assert.Less(Deep(d, store), Hinge.z + 0.01f);
        }
    }

    [Test]
    public void OfTheWaysItCouldHangTheOneThatOpensWidestIsTaken()
    {
        var post = Plot((new Vector3(Hinge.x + 0.55f, 0f, Hinge.z + 0.6f), new Vector3(Hinge.x + 0.65f, 1f, Hinge.z + 0.7f)));
        KitLeaf stopped = Leaf(1, 1), free = Leaf(-1, 1);
        foreach (var order in new[] { new[] { stopped, free }, new[] { free, stopped } })
        {
            var choice = new KitLeaf.Choice();
            foreach (var l in order) choice.ways.Add(new[] { l });
            Assert.AreSame(free, choice.Settle(post).Single());
            Assert.Greater(free.opens, 100f);
        }
    }

    [Test]
    public void AnOpenLeafStandsClearOfTheRoomsWalkingSpaceAndOnItsOwnPlot()
    {
        var leaf = Leaf(1, 1);
        leaf.opens = 90f;
        Assert.IsTrue(leaf.RestsClear(Plot()));
        leaf.opens = -1f;
        Assert.IsFalse(leaf.RestsClear(Plot()), "a leaf that cannot be hung");
        var narrow = new KitRecipe("chalk", "house", BuildingRole.House, false, 3.9f, 8f, 1);
        leaf.opens = 90f;
        Assert.IsFalse(leaf.RestsClear(narrow), "off its plot");
        var shallow = new KitRecipe("chalk", "house", BuildingRole.House, false, 8f, 1.5f, 1);
        Assert.IsFalse(leaf.RestsClear(shallow), "through its plot's back");
    }

    [Test]
    public void ALeafSwungInNeverComesOverTheStreetAndOneSwungOutDoes()
    {
        var inward = Leaf(1, 1);
        inward.opens = 180f;
        Assert.LessOrEqual(inward.OverTheStreet(), 0.01f);
        var outward = Leaf(1, -1);
        outward.opens = 90f;
        Assert.AreEqual(0f, outward.OverTheStreet(), 0.07f, "a metre of porch is enough for a metre of door");
    }

    [Test]
    public void ARoundPostStopsADoorOnlyWhereItIs()
    {
        var post = new KitSolid(SolidShape.Round, CityLooks.Stone, 0, new Vector3(1f, 1f, 1f), new Vector3(1f, 2f, 1f), Quaternion.identity, 0);
        Assert.IsTrue(KitLeaf.Holds(post, new Vector3(1.45f, 1f, 1f)));
        Assert.IsFalse(KitLeaf.Holds(post, new Vector3(1.45f, 1f, 1.45f)), "its corner is air");
        Assert.IsFalse(KitLeaf.Holds(post, new Vector3(0.45f, 1f, 1f)));
        Assert.IsFalse(KitLeaf.Holds(post, new Vector3(1f, 2.1f, 1f)));
        Assert.IsFalse(KitLeaf.Holds(post, new Vector3(1f, -0.1f, 1f)));
        var box = new KitSolid(SolidShape.Box, CityLooks.Stone, 0, new Vector3(1f, 1f, 1f), new Vector3(2f, 2f, 0.4f), Quaternion.Euler(0f, 90f, 0f), 0);
        Assert.IsTrue(KitLeaf.Holds(box, new Vector3(1f, 1f, 1.9f)), "a turned board");
        Assert.IsFalse(KitLeaf.Holds(box, new Vector3(1.9f, 1f, 1f)));
        Assert.IsFalse(KitLeaf.Holds(box, new Vector3(0.1f, 1f, 1f)));
    }
}
