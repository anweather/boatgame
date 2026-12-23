// The kit's general step that makes a recipe light (KitThin and its parts): a row of boards is one box, a ring of stones a few; a ball keeps its shape within the tolerance; a rope keeps its thickness; what stands in a closed box is not drawn.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class KitThinTests
{
    static KitSolid Box(Vector3 at, Vector3 size, float yaw = 0f, string look = CityLooks.Stone) => new(SolidShape.Box, look, 0, at, size, Quaternion.Euler(0f, yaw, 0f), 0);

    [Test]
    public void ARowOfBoardsIsLaidAsAFewBoxes()
    {
        var boards = Enumerable.Range(0, 30).Select(k => Box(new Vector3(0f, 0f, 0.31f * k), new Vector3(1.3f, 0.05f, 0.29f), k % 3 - 1f)).ToList();
        Assert.LessOrEqual(KitRows.Merged(boards, 0.05f).Count, 3);
        Assert.AreEqual(30, KitRows.Merged(boards, 0.001f).Count, "a finer tolerance keeps the gaps");
    }

    [Test]
    public void ARingOfStonesIsAFewBoxes()
    {
        var ring = Enumerable.Range(0, 22).Select(k =>
        {
            float a = 2f * Mathf.PI * k / 22f;
            return Box(new Vector3(2.3f * Mathf.Cos(a), 0f, 2.3f * Mathf.Sin(a)), new Vector3(0.34f, 0.25f, 0.62f), -a * Mathf.Rad2Deg);
        }).ToList();
        Assert.LessOrEqual(KitRows.Merged(ring, 0.1f).Count, 14);
    }
}
