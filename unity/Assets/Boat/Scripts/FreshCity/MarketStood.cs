using UnityEngine;

// What stands in a market that has no hall (#1794, ThingsRecipe.stalls): rounds of stalls that face in, the first round about the middle where people meet, the next with its backs to the houses, a walk of WalkBetween left between two rounds and a gap wherever a way comes in; and between the stalls what shades them, one to every other stall of a round. Nothing is stood where a way, a door or another thing is (FreshLife.Put).
public static class MarketStood
{
    public const float FirstRound = 5.4f, WalkBetween = 3.5f, StallEvery = 3.3f, FromTheRim = 0.4f, WayIn = 2.2f, ShadeBehind = 1.6f;

    public static void In(FreshLife life)
    {
        var things = life.level.Recipe.things;
        var plan = life.plan;
        int left = things.stalls;
        for (float round = FirstRound; left > 0 && round < plan.marketRadius - FromTheRim; round += WalkBetween)
        {
            int places = Mathf.FloorToInt(round * Mathf.PI * 2f / StallEvery);
            for (int k = 0; k < places && left > 0; k++)
            {
                float a = (k + 0.5f * (round > FirstRound ? 1f : 0f)) * Mathf.PI * 2f / places;
                var way = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                var at = plan.market + way * round;
                var along = new Vector2(way.y, -way.x);
                if (WhereOneComesIn(plan, at) || !life.Put(things.stall, at, -way, along)) continue;
                left--;
                if (things.shade != null && k % 2 == 0) life.Put(things.shade, at + way * ShadeBehind + along * (StallEvery * 0.5f), -way, along);
            }
        }
    }

    static bool WhereOneComesIn(CityPlan plan, Vector2 at)
    {
        foreach (var s in plan.streets)
            if (s.way.points.Count > 1 && s.way.Nearest(at, out _) < s.way.halfWidth + WayIn * 0.5f) return true;
        return false;
    }
}
