using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The rope ladders of the ship made as a home are the ones the hands climb (ShipClimb): a rung as drawn at each rung a hand takes.
public class ShipMadeClimbTests
{
    [Test]
    public void TheHandsClimbTheRungsSheHas()
    {
        var laid = ShipLaid.Of(new ShipDress { age = ShipAge.New, sailsSet = false, oarsDrawn = false, played = true });
        for (int i = 0; i < ShipClimb.Count; i++)
        {
            var l = ShipPlan.Ladders[i];
            var skins = laid.parts.Find(p => p.name == $"mast {l.mast.index}" && !p.far).skins;
            for (int k = 1; k < ShipClimb.Rungs(i); k += 5)
            {
                var rung = ShipClimb.Rung(i, k, 0f);
                Assert.IsTrue(skins.Any(s => s.vertices.Any(p => (p - rung).magnitude < ShipParts.LadderWide)), $"no rung {k} on the {l.mast.name}'s ladder at {rung}");
            }
        }
    }
}
