// What holds a body in a building it has walked into (C59, KitShell), on two plain made-up rooms joined by a doorway: every spot of a room is free to stand on with a floor under it, its walls hold on every side, the doorways are the only way out, a round hut's corners are open ground, and a room no doorway leads to is known as shut in.
using NUnit.Framework;
using UnityEngine;

public class WalledRoomTests
{
    const float Floor = 0.4f;
    static readonly KitRoom Hall = new(new Vector3(1f, Floor, 1f), new Vector3(5f, Floor + 2.5f, 6f), true), Store = new(new Vector3(2f, Floor, 6.4f), new Vector3(5f, Floor + 2.5f, 8.4f), true);
    static readonly KitRoom FrontDoor = new(new Vector3(2.5f, Floor, 0.4f), new Vector3(3.5f, Floor + 2f, 1f), false), Between = new(new Vector3(3f, Floor, 6f), new Vector3(4f, Floor + 2f, 6.4f), false);

    static KitRecipe House(params KitRoom[] thresholds)
    {
        var r = new KitRecipe("chalk", "house", BuildingRole.House, false, 6f, 9f, 1);
        r.Block(SolidShape.Box, CityLooks.Stone, new Vector3(0.6f, 0f, 0.6f), new Vector3(5.4f, 3f, 8.8f));
        r.rooms.Add(Hall);
        r.rooms.Add(Store);
        r.thresholds.AddRange(thresholds);
        return r;
    }

    static bool Walled(KitRecipe r, float x, float z)
    {
        foreach (var b in KitShell.Of(r))
            if (!b.floor && x > b.lo.x && x < b.hi.x && z > b.lo.z && z < b.hi.z && b.lo.y < Floor + 0.1f && b.hi.y > Floor + 1.8f) return true;
        return false;
    }

    static float FloorAt(KitRecipe r, float x, float z)
    {
        float top = float.NegativeInfinity;
        foreach (var b in KitShell.Of(r))
            if (b.floor && x >= b.lo.x && x <= b.hi.x && z >= b.lo.z && z <= b.hi.z) top = Mathf.Max(top, b.hi.y);
        return top;
    }

    [Test]
    public void EverySpotOfARoomAndItsDoorwaysIsFreeToStandOnWithAFloorUnderIt()
    {
        var r = House(FrontDoor, Between);
        foreach (var room in new[] { Hall, Store, FrontDoor, Between })
            for (float x = room.lo.x + 0.03f; x < room.hi.x; x += 0.31f)
                for (float z = room.lo.z + 0.03f; z < room.hi.z; z += 0.31f)
                {
                    Assert.IsFalse(Walled(r, x, z), $"a wall in the room at {x:0.00}, {z:0.00}");
                    Assert.AreEqual(Floor, FloorAt(r, x, z), 1e-4f, $"no floor at {x:0.00}, {z:0.00}");
                }
    }

    [Test]
    public void TheWallsHoldOnEverySideButAtTheDoorways()
    {
        var r = House(FrontDoor, Between);
        for (float x = 1.05f; x < 5f; x += 0.13f)
        {
            if (x < 2.5f || x > 3.5f) Assert.IsTrue(Walled(r, x, 0.8f), $"out through the front wall at {x:0.00}");
            if (x < 3f || x > 4f) Assert.IsTrue(Walled(r, x, 6.2f), $"through the wall between the rooms at {x:0.00}");
            if (x > 2f) Assert.IsTrue(Walled(r, x, 8.6f), $"out through the back wall at {x:0.00}");
        }
        for (float z = 1.05f; z < 6f; z += 0.13f)
        {
            Assert.IsTrue(Walled(r, 0.8f, z), $"out through the left wall at {z:0.00}");
            Assert.IsTrue(Walled(r, 5.2f, z), $"out through the right wall at {z:0.00}");
        }
        for (float z = 6.45f; z < 8.4f; z += 0.13f) Assert.IsTrue(Walled(r, 1.8f, z), $"out through the store's wall at {z:0.00}");
        for (float z = 0.95f; z > -0.1f; z -= 0.1f) Assert.IsFalse(Walled(r, 3f, z), $"the way out is blocked at {z:0.00}");
        Assert.IsFalse(Walled(r, 3f, -2f), "a wall out in the street");
    }

    [Test]
    public void ARoundHutsCornersAreOpenGround()
    {
        var r = new KitRecipe("chalk", "hut", BuildingRole.House, false, 8f, 8f, 1);
        r.Block(SolidShape.Cone, CityLooks.Thatch, new Vector3(1f, 0f, 1f), new Vector3(7f, 4f, 7f));
        Assert.IsTrue(KitShell.InFootprint(r, 4f, 1.1f));
        Assert.IsTrue(KitShell.InFootprint(r, 6.9f, 4f));
        Assert.IsTrue(KitShell.InFootprint(r, 2.1f, 2.1f));
        Assert.IsFalse(KitShell.InFootprint(r, 1.5f, 1.5f));
        Assert.IsFalse(KitShell.InFootprint(r, 6.5f, 6.5f));
        Assert.IsFalse(KitShell.InFootprint(r, 4f, 7.1f));
    }

    [Test]
    public void ARoomIsReachedOnlyThroughItsDoorways()
    {
        Assert.IsTrue(KitShell.Reached(House(FrontDoor, Between), Hall));
        Assert.IsTrue(KitShell.Reached(House(FrontDoor, Between), Store), "through the hall");
        Assert.IsTrue(KitShell.Reached(House(FrontDoor), Hall));
        Assert.IsFalse(KitShell.Reached(House(FrontDoor), Store), "no doorway between the rooms");
        Assert.IsFalse(KitShell.Reached(House(), Hall), "no doorway at all");
    }
}
