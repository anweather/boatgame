using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// The box round the plants of one draw (PlantBox): every corner of every plant is in it with room for the wind, and it is no larger than the plants need, so a draw far from a fire is left out of that fire's shadows.
public class PlantBoxTests
{
    static readonly Vector3 Middle = new(0.1f, 0.6f, 0f), Half = new(0.7f, 0.6f, 0.5f);

    static List<Matrix4x4> Places()
    {
        var made = new List<Matrix4x4>();
        for (int i = 0; i < 40; i++) made.Add(Matrix4x4.TRS(new Vector3(100f + i * 0.4f, i % 5, -50f - i % 7), Quaternion.Euler(i % 9, i * 31f, i % 4), Vector3.one * (1f + i % 3)));
        return made;
    }

    [Test]
    public void EveryPlantIsInItWithRoomForTheWind()
    {
        var places = Places();
        var (low, high) = PlantBox.Round(places, Middle, Half);
        foreach (var m in places)
            for (int k = 0; k < 8; k++)
            {
                var corner = m.MultiplyPoint3x4(Middle + Vector3.Scale(Half, new Vector3((k & 1) * 2 - 1, (k & 2) - 1, (k & 4) / 2 - 1)));
                foreach (var blown in new[] { Vector3.right, Vector3.left, Vector3.forward, Vector3.back, Vector3.up, Vector3.down })
                {
                    var p = corner + blown * PlantBox.Spare;
                    Assert.IsTrue(p.x >= low.x && p.y >= low.y && p.z >= low.z && p.x <= high.x && p.y <= high.y && p.z <= high.z, $"{p} out of {low} to {high}");
                }
            }
    }

    [Test]
    public void ItIsNoLargerThanItsPlantsNeed()
    {
        var one = new List<Matrix4x4> { Matrix4x4.TRS(new Vector3(200f, 3f, 10f), Quaternion.identity, Vector3.one * 2f) };
        var (low, high) = PlantBox.Round(one, Middle, Half);
        Assert.That(((low + high) * 0.5f - new Vector3(200.2f, 4.2f, 10f)).magnitude, Is.LessThan(0.01f));
        Assert.That(high.x - low.x, Is.InRange(2.8f, 5f));
        Assert.That(PlantBox.Round(new List<Matrix4x4>(), Middle, Half).high, Is.EqualTo(Vector3.zero));
    }
}
