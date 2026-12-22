using UnityEngine;

// Where the village dock's things stand, as plain sums (R47, from Village): the mast, the flax rack and the mould shelf by the dock's landward end, how deep a pile is driven, where the head's four piles and the walk's two tie posts stand, and the head torches' places on their piles.
public static class DockPlan
{
    public static Vector3 ByTheDockEnd(IslandPlan plan, Vector3 toSea, float dockWidth, float landward, float aside) => new Vector3(plan.dockFrom.x, 0f, plan.dockFrom.y) - toSea * landward + new Vector3(toSea.z, 0f, -toSea.x) * (dockWidth * 0.5f + aside);

    public static Vector3 MastAt(IslandPlan plan, Vector3 toSea, float dockWidth) => ByTheDockEnd(plan, toSea, dockWidth, 1.5f, 1.3f);

    public static Vector3 RackAt(IslandPlan plan, Vector3 toSea, float dockWidth) => ByTheDockEnd(plan, toSea, dockWidth, 3.5f, -2.6f - dockWidth);

    public static Vector3 ShelfAt(IslandPlan plan, Vector3 toSea, float dockWidth) => ByTheDockEnd(plan, toSea, dockWidth, 2.4f, 3.2f);

    public static float PileBed(IslandPlan plan, Vector3 top) => Mathf.Max(plan.Height(new Vector2(top.x, top.z)), -8f) - 0.5f;

    public static Vector3 HeadPile(int i, float length) => new Vector3(i % 2 == 0 ? -OwnRaftPlan.HeadPostOut : OwnRaftPlan.HeadPostOut, 0f, length + (i < 2 ? 0.1f : OwnRaftPlan.HeadPostAlong));

    public static float HeadPileAbove(int i) => i < 2 ? 0.15f : 1.9f;

    public static Vector3 TorchOnPile(Vector3 pile, float torchLength) => pile + new Vector3(Mathf.Sign(pile.x) * 0.2f, 2.1f - torchLength * 0.5f, 0f);

    public static Vector3 WalkPost(int side, float dockWidth, float length) => new Vector3(side * (dockWidth * 0.5f + OwnRaftPlan.PostOut), 0f, length * OwnRaftPlan.WalkPost);
}
