using NUnit.Framework;
using UnityEngine;

// The village's cloth on the made home village's board (#1655, ClothOnTheBoard) on worlds 1 to 3: over the ground and under the tokens, a hand's breadth before the board and not in it, and within an arm of somebody who stands on the ground before it.
public class ClothOnTheBoardTests
{
    [Test]
    public void ItHangsWhereAHandReachesItOnEveryWorld([Values(1, 2, 3)] int seed)
    {
        var island = IslandPlan.Home(seed);
        var plan = HomeVillage.Lay(HomeVillageLaid.Site(island), HomeVillageLayout.Made);
        var (at, turn) = ClothOnTheBoard.Peg(plan);
        var middle = at + turn * GiftCloth.Middle;
        float ground = plan.Ground(new Vector2(middle.x, middle.z));
        Assert.That(at.y - GiftCloth.Cord - GiftCloth.Deep - ground, Is.InRange(0.1f, 0.8f), "over the ground");
        Assert.Less(ClothOnTheBoard.Low.y, 1.26f - (AskToken.Drop + AskToken.High) * 1.5f, "under the lower row of tokens");
        var post = plan.site.At(HomeVillageWorks.Board.x, HomeVillageWorks.Board.y);
        var out_ = Quaternion.Inverse(turn) * (middle - new Vector3(post.x, middle.y, post.y));
        Assert.That(out_.z, Is.InRange(0.08f, 0.3f), "before the slats, not in them");
        Assert.Less(Mathf.Abs(out_.x), 0.85f, "on the board");
        var stands = at + turn * new Vector3(0f, 0f, 0.7f);
        var eye = new Vector3(stands.x, plan.Ground(new Vector2(stands.x, stands.z)) + 1.6f, stands.z);
        Assert.Less((middle - eye).magnitude, 1.9f, "an arm's reach and a little stoop");
    }
}
