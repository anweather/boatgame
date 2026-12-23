using System.Collections.Generic;
using UnityEngine;

// Where a crew's coins are kept (#1563) and where somebody's own mat lies (#1567), read from the plan the village is laid by; the ship's strongbox is StrongboxAboard's: the crew's chest on the sail walk's boards under the shelter, in the corner nobody works in, its front to the fire; and a small mat beside the door of whoever asks for something, on the side where nothing stands. Plain, so that the core walks them and the picture bench draws them.
public static class HoardPlaces
{
    public static readonly Vector2 ChestAt = new(-2.7f, -8f);
    public const float MatWide = 0.6f, MatDeep = 0.5f, MatHolds = 0.42f, Enough = 0.7f, StandsUnder = 1.2f;

    public static TradeFrame Chest(HomeVillagePlan plan)
    {
        var at = plan.site.At(ChestAt.x, ChestAt.y);
        return new TradeFrame(new Vector3(at.x, HomeVillageAlive.Ground(plan, at), at.y), plan.site.Facing);
    }

    public static TradeFrame[] Mats(HomeVillagePlan plan, TalkTown town)
    {
        var low = new List<Vector2>();
        foreach (var (recipe, corner, turn) in HomeVillageWorks.Of(plan))
            foreach (var solid in recipe.near)
            {
                var at = corner + Quaternion.Euler(0f, turn, 0f) * solid.at;
                var flat = new Vector2(at.x, at.z);
                float up = at.y - plan.Ground(flat);
                if (up > 0.04f && up < StandsUnder) low.Add(flat);
            }
        var mats = new TradeFrame[town.homes.Count];
        for (int k = 0; k < mats.Length; k++) mats[k] = MatOf(plan, town, town.homes[k], low);
        return mats;
    }

    static TradeFrame MatOf(HomeVillagePlan plan, TalkTown town, TalkHome home, List<Vector2> low)
    {
        var across = new Vector2(home.front.y, -home.front.x);
        var best = home.door;
        float most = float.NegativeInfinity;
        for (int a = 0; a < 6; a++)
            for (int c = 0; c < 6; c++)
                foreach (int side in new[] { 1, -1 })
                {
                    float ahead = 0.6f + 0.25f * a, aside = 0.8f + 0.2f * c;
                    var at = home.door + home.front * ahead + across * (side * aside);
                    float room = Mathf.Min(Room(town.ground, at), Enough);
                    foreach (var p in low) room = Mathf.Min(room, (p - at).magnitude);
                    room -= (ahead + aside) * 0.08f;
                    if (room > most) (most, best) = (room, at);
                }
        return new TradeFrame(new Vector3(best.x, plan.Ground(best), best.y), Mathf.Atan2(home.front.x, home.front.y) * Mathf.Rad2Deg);
    }

    public static float Room(TownGround ground, Vector2 at)
    {
        float room = 1.2f;
        foreach (var some in new[] { ground.things, ground.buildings })
            foreach (var x in some) room = Mathf.Min(room, x.Outside(at));
        foreach (var x in ground.benches) room = Mathf.Min(room, (x.at - at).magnitude - 0.6f);
        return room;
    }

    public static bool OnMat(TradeFrame mat, Vector3 at)
    {
        var local = mat.Local(at);
        return new Vector2(local.x, local.z).magnitude < MatHolds && Mathf.Abs(local.y) < 0.6f;
    }
}
