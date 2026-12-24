using UnityEngine;

// Where the home village as made has its board and its stall for a trade (#1560, #1564), read from the plan the village itself is laid by (HomeVillagePlan, HomeVillageWorks): the board on its two posts by the way up from the dock, facing the way, and the keeper's stall across from it; and of a village whose board and stall are pieces of its plan, which is laid about its isle's own middle (the near village's), both from there. Plain, so that the core walks them and the picture bench draws them.
public static class VillageTrade
{
    static TradeFrame Of(HomeVillagePlan plan, Vector2 spot, float faces)
    {
        var foot = plan.site.At(spot.x, spot.y);
        return new TradeFrame(new Vector3(foot.x, plan.Ground(foot), foot.y), plan.site.Facing + faces);
    }

    public static TradeFrame Board(HomeVillagePlan plan) => Of(plan, HomeVillageWorks.Board, 90f);

    public static TradeFrame Stall(HomeVillagePlan plan) => Of(plan, HomeVillageWorks.StallAt, 270f);

    public static TradeMat Laid(HomeVillagePlan plan, TradeFrame frame, TradeMat mat) => Laid(plan, frame, mat, Vector3.zero);

    public static TradeMat Laid(HomeVillagePlan plan, TradeFrame frame, TradeMat mat, Vector3 isle) => new(mat.middle, mat.wide, mat.deep, (x, z) =>
    {
        var p = frame.Point(new Vector3(x, 0f, z)) - isle;
        return plan.Ground(new Vector2(p.x, p.z)) + isle.y - frame.at.y;
    });

    public static TradeFrame NewHomes(HomeVillagePlan plan, HomePieceKind kind, Vector3 isle)
    {
        var p = plan.Piece(kind);
        return new TradeFrame(new Vector3(p.at.x + isle.x, plan.Ground(p.at) + isle.y, p.at.y + isle.z), p.turn);
    }

    static TradeFrame Of(HomeVillagePlan plan, HomePieceKind piece, float faces, Vector3 isle)
    {
        var foot = plan.Piece(piece).at;
        return new TradeFrame(new Vector3(foot.x + isle.x, plan.Ground(foot) + isle.y, foot.y + isle.z), plan.site.Facing + faces);
    }

    public static TradeFrame Board(HomeVillagePlan plan, Vector3 isle) => Of(plan, HomePieceKind.AskBoard, 0f, isle);

    public static TradeFrame Stall(HomeVillagePlan plan, Vector3 isle) => Of(plan, HomePieceKind.Stall, 270f, isle);
}
