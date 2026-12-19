// The carried things' kit parts (B237, CarriedParts): each lies within the thing's own box, so its collider and the hands' holds still fit it, and the bundle's leaves are of a few lengths, tied twice.
using NUnit.Framework;
using UnityEngine;

public class CarriedPartsTests
{
    static void Within(System.Collections.Generic.IEnumerable<BuiltParts.Part> parts, Vector3 box, float slack, string what)
    {
        foreach (var p in parts)
        {
            var reach = p.turn * new Vector3(p.size.x, p.size.y, p.size.z) * 0.5f;
            float rx = Mathf.Max(Mathf.Abs(reach.x), p.size.x * 0.5f), ry = Mathf.Max(Mathf.Abs(reach.y), p.size.y * 0.5f);
            Assert.That(Mathf.Abs(p.at.x) + Mathf.Min(rx, Mathf.Max(p.size.x, p.size.y) * 0.5f), Is.LessThanOrEqualTo(box.x * 0.5f + slack), what + " across");
            Assert.That(Mathf.Abs(p.at.y) + Mathf.Min(ry, Mathf.Max(p.size.x, p.size.y) * 0.5f), Is.LessThanOrEqualTo(box.y * 0.5f + slack), what + " up");
            Assert.That(Mathf.Abs(p.at.z) + p.size.z * 0.5f, Is.LessThanOrEqualTo(box.z * 0.5f + slack), what + " along");
        }
    }

    [Test]
    public void TheBundleOfFlaxIsLeavesOfAFewLengthsTiedTwiceWithinItsBox()
    {
        var parts = CarriedParts.FlaxBundle(0.2f, 0.16f, 1.2f);
        var leaves = parts.FindAll(p => p.look == KitLook.Flax);
        Assert.That(leaves.Count, Is.EqualTo(CarriedParts.FlaxAcross * CarriedParts.FlaxUp));
        Assert.That(parts.FindAll(p => p.look == KitLook.Rope).Count, Is.GreaterThanOrEqualTo(CarriedParts.FlaxTies));
        float least = float.MaxValue, most = 0f;
        foreach (var l in leaves) { least = Mathf.Min(least, l.size.z); most = Mathf.Max(most, l.size.z); }
        Assert.That(most - least, Is.GreaterThan(0.03f));
        Within(leaves, new Vector3(0.2f, 0.16f, 1.2f), 0.03f, "leaf");
    }

    [Test]
    public void TheRollAndTheResinLieWithinTheirThings()
    {
        Within(CarriedParts.SailRoll(0.3f, 1.4f), new Vector3(0.3f, 0.3f, 1.4f), 0.03f, "roll");
        Within(CarriedParts.ResinLump(0.2f), new Vector3(0.2f, 0.2f, 0.2f), 0.02f, "resin");
        Assert.That(CarriedParts.SailRoll(0.3f, 1.4f).FindAll(p => p.look == KitLook.Rope).Count, Is.GreaterThanOrEqualTo(CarriedParts.RollTies));
    }
}
