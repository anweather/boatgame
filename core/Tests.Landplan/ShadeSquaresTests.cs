using System.Linq;
using NUnit.Framework;
using UnityEngine;

// What throws a wood's shade in squares (ShadeSquares): every tree in one square whose box holds it, and none that is within reach of the eye left out however it has walked since it was last looked.
public class ShadeSquaresTests
{
    static ShadeSquares Wood(int trees)
    {
        var wood = new ShadeSquares();
        for (int k = 0; k < trees; k++)
        {
            var at = At(k);
            wood.Add(k % 3, Matrix4x4.TRS(at, Quaternion.identity, Vector3.one), at - new Vector3(4f, 1f, 4f), at + new Vector3(4f, 30f, 4f));
        }
        return wood;
    }

    static Vector3 At(int k) => new((k * 37) % 401 - 200, k % 11, (k * 53) % 397 - 198);

    [Test]
    public void EveryTreeIsOnceInASquareThatHoldsIt()
    {
        var wood = Wood(600);
        Assert.That(wood.All.Sum(one => one.places.Count), Is.EqualTo(600));
        foreach (var one in wood.All)
            foreach (var place in one.places)
            {
                Vector3 at = new(place.m03, place.m13, place.m23);
                Assert.That(at.x - 4f >= one.lo.x && at.z - 4f >= one.lo.z && at.y - 1f >= one.lo.y && at.x + 4f <= one.hi.x && at.z + 4f <= one.hi.z && at.y + 30f <= one.hi.y, Is.True);
            }
        Assert.That(wood.All.Max(one => one.hi.x - one.lo.x), Is.LessThanOrEqualTo(ShadeSquares.Across + 8.01f));
    }

    [Test]
    public void NoneWithinReachIsLeftOutAsTheEyeWalks()
    {
        var wood = Wood(600);
        for (int step = 0; step < 300; step++)
        {
            var eye = new Vector3(step * 0.7f - 100f, 2f, step * 0.3f - 40f);
            wood.Look(eye, 80f);
            var near = wood.Near.ToHashSet();
            foreach (var one in wood.All)
                if ((Vector3.Max(one.lo, Vector3.Min(one.hi, eye)) - eye).magnitude < 80f) Assert.That(near.Contains(one), Is.True, $"at step {step}");
            Assert.That(near.Count, Is.LessThan(wood.All.Count));
        }
    }

    [Test]
    public void AShorterReachIsTakenAtOnce()
    {
        var wood = Wood(600);
        wood.Look(Vector3.zero, 80f);
        int far = wood.Near.Count;
        wood.Look(Vector3.zero, 40f);
        Assert.That(wood.Near.Count, Is.LessThan(far));
    }
}
