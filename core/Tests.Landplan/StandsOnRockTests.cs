// What a great city has laid over and against its island's broken rock (brief 719, StandsOnRock): a wall stops whoever stands at its foot and nobody on its top, and a look is handed only what lies in it.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class StandsOnRockTests
{
    static StandsOnRock AWall()
    {
        var wall = new WalkedColumns.Solid("wall");
        wall.Box(new Vector3(0f, 2f, 0f), new Vector3(1f, 4f, 10f), Quaternion.identity);
        return new StandsOnRock(null, (_, _) => 0f, new[] { wall });
    }

    [TestCase(0, 0, 0f, true)]
    [TestCase(1, 4, 0f, true)]
    [TestCase(0, 0, 4f, false)]
    [TestCase(0, 0, -3f, false)]
    [TestCase(4, 0, 0f, false)]
    public void AWallStopsWhoeverStandsAtItsFoot(int x, int z, float floor, bool stops) => Assert.That(AWall().Bars(x, z, floor), Is.EqualTo(stops));

    [TestCase(-5f, 5f, 1)]
    [TestCase(3f, 5f, 0)]
    public void ALookIsHandedOnlyWhatLiesInIt(float from, float to, int many)
    {
        var solids = new List<WalkedColumns.Solid>();
        AWall().Into(solids, Vector2.one * from, Vector2.one * to);
        Assert.That(solids.Count, Is.EqualTo(many));
    }
}
