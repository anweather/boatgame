// The ship a crew buys (ShipMade, the boats' own) on the slip of the city that builds her (MadePlace.ship, the chalk city's yard): at each of her five states her keel lies on the slip's blocks and not in them, and her sides stand clear inside the staging and against the shores; the city draws no hull of its own, so the one seen building is the one a crew gets.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class ShipOnHerSlipTests
{
    static Vector3[] Hull(int state)
    {
        var all = ShipMade.Pieces(new ShipDress { age = ShipAge.New, stage = (ShipStage)(state - 1), sailsSet = false });
        return all.SelectMany(p => p.recipe.grown).SelectMany(g => g.vertices).Where(v => v.y < 0f).ToArray();
    }

    [Test]
    public void HerKeelLiesOnTheBlocks([NUnit.Framework.Range(1, 5)] int state)
    {
        var ship = PlaceList.Find(ChalkQuarter.KeyOf(state)).ship.Value;
        float least = Hull(state).Min(v => v.y) + ChalkShip.Gunwale;
        Assert.AreEqual(ChalkShip.Blocks, least, 0.06f, "her keel over the slip");
        Assert.Less(Vector3.Angle(ship.turn * Vector3.up, Vector3.up), 7f);
        Assert.Greater(Vector3.Dot(ship.turn * Vector3.forward, new Vector3(ChalkQuarterGround.SlipUp.x, 0f, ChalkQuarterGround.SlipUp.y)), 0.99f, "her stern to the water");
    }

    [Test]
    public void TheStagingStandsClearOfHerSides([Values(2, 3, 4)] int state)
    {
        foreach (var v in Hull(state))
        {
            float s = v.z + ChalkShip.Middle;
            if (s < 3.4f || s > 25f) continue;
            Assert.Less(Mathf.Abs(v.x), ChalkShip.Half(s) + ChalkShip.StageOut - 0.55f, $"{s:0.0} m from her stern");
        }
    }
}
