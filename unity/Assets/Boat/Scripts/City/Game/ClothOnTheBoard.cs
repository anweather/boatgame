using UnityEngine;

// Where the village's cloth hangs in the made village (HomeVillageWorks.Board): a peg low on the ask board's face toward the way up from the dock (Low, in the board's own frame: its foot on the ground, +x to its right), under the ask tokens and clear of them, read from the plan the village is laid by, so that the core walks it.
public static class ClothOnTheBoard
{
    public const float BoardFaces = 90f;
    public static readonly Vector3 Low = new(0.42f, 0.72f, 0.12f);

    public static (Vector3 at, Quaternion turn) Peg(HomeVillagePlan plan)
    {
        var foot = plan.site.At(HomeVillageWorks.Board.x, HomeVillageWorks.Board.y);
        var turn = Quaternion.Euler(0f, plan.site.Facing + BoardFaces, 0f);
        return (new Vector3(foot.x, plan.Ground(foot), foot.y) + turn * Low, turn);
    }
}
