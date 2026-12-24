// What the ice wall hands to the card in one step (#1647, HandedOver): each list of IceWallDrawn's steps under a frame's share, where the whole at once is some six times as much.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

public class IceHandedOverTests
{
    [Test]
    public void NoStepOfTheWallIsPastAFramesShare()
    {
        var m = new IceWallMake(1, 0f, 100.0, 100.0, new List<IceBreaks.Bite>(), true, true).Make();
        var steps = new Dictionary<string, long>
        {
            ["the wall's points"] = m.wallPoints.Count * 12L,
            ["its normals"] = m.wallNormals.Length * 12L,
            ["its places and look"] = m.wallUv.Count * 8L + m.wallLook.Count * 8L,
            ["its shelter"] = m.wallShelter.Count * 12L,
            ["its triangles"] = m.wallTriangles.Count * 4L,
            ["the brash's points"] = m.brashPoints.Count * 12L,
            ["its normals and places"] = m.brashNormals.Length * 12L + m.brashUv.Count * 8L,
            ["its look and shelter"] = m.brashLook.Count * 8L + m.brashShelter.Count * 12L,
            ["its triangles again"] = m.brashTriangles.Count * 4L,
            ["the surge"] = m.surgePoints.Count * 12L + m.surgeUv.Count * 8L + m.surgeTriangles.Count * 4L,
            ["the mist"] = m.mistPoints.Count * 12L + m.mistUv.Count * 8L + m.mistColors.Count * 16L + m.mistTriangles.Count * 4L,
        };
        foreach (var (what, bytes) in steps) TestContext.Out?.WriteLine($"{what}: {bytes / 1048576.0:0.00} MB, {HandedOver.Ms(bytes):0.00} ms");
        TestContext.Out?.WriteLine($"all of it: {steps.Values.Sum() / 1048576.0:0.00} MB, {HandedOver.Ms(steps.Values.Sum()):0.0} ms");
        foreach (var (what, bytes) in steps) Assert.That(HandedOver.Ms(bytes), Is.LessThan(HandedOver.MostMs), what);
    }
}
