using NUnit.Framework;
using UnityEngine;

// Home's place (C153): the fixed point the weather, the storms, the fog, the chart, the home lane and the runs are centred on, apart from the home island's middle, held at 0 by 300.
public class HomePlaceTests
{
    [Test]
    public void HomesPlaceStaysAtZeroByThreeHundred()
    {
        Assert.That(World.HomeCentre.x, Is.EqualTo(0f));
        Assert.That(World.HomeCentre.y, Is.EqualTo(300f));
    }
}
