// People who meet somebody in their way (FolkManners): a walker slows, stands at 1.2 m and goes on when the way is clear, a wide pass or one behind them slows nobody, and who stands takes half a step away, aside where a wall is behind, and none where there is nowhere.
using NUnit.Framework;
using UnityEngine;

public class FolkMannersTests
{
    static readonly Vector2 North = new(0f, 1f);

    [Test]
    public void AWalkerSlowsStandsAndGoesOn()
    {
        Assert.AreEqual(1f, FolkManners.GoesOn(new Vector3(0f, 0f, -3f), North, 1f, Vector3.zero));
        Assert.AreEqual(0f, FolkManners.GoesOn(new Vector3(0f, 0f, -1.2f), North, 1f, Vector3.zero));
        Assert.That(FolkManners.GoesOn(new Vector3(0f, 0f, -1.5f), North, 1f, Vector3.zero), Is.InRange(0.3f, 0.7f));
        Assert.AreEqual(1f, FolkManners.GoesOn(new Vector3(1f, 0f, -1.2f), North, 1f, Vector3.zero), "passed wide");
        Assert.AreEqual(1f, FolkManners.GoesOn(new Vector3(0f, 0f, 1f), North, 1f, Vector3.zero), "behind them");
        Assert.AreEqual(1f, FolkManners.GoesOn(new Vector3(0f, 3f, -1.2f), North, 1f, Vector3.zero), "on another floor");
    }

    [Test]
    public void WhoStandsTakesHalfAStepWhereThereIsRoom()
    {
        var at = new Vector3(0f, 0f, 0.8f);
        var back = FolkManners.GivesTo(at, Vector3.zero, (_, _) => true).Value;
        Assert.AreEqual(FolkManners.Half, back.y, 1e-5f);
        Assert.AreEqual(0f, back.x, 1e-5f);
        var side = FolkManners.GivesTo(at, Vector3.zero, (_, z) => z < 1f).Value;
        Assert.Greater(Mathf.Abs(side.x), 0.2f);
        Assert.IsNull(FolkManners.GivesTo(at, Vector3.zero, (_, _) => false));
    }
}
