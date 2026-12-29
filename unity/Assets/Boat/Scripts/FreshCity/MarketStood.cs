using UnityEngine;

// What stands in a market that has no hall (#1794, ThingsRecipe.stalls): rounds of stalls that face in, thick from the middle out, the first round close about what stands there, the last with its backs to the houses, a walk left between two rounds and a gap wherever a way comes in; between the stalls goods set down in heaps, a lamp to every few of them, and what shades them. Nothing is stood where a way, a door or another thing is (FreshLife.Put).
public static class MarketStood
{
    public const float FirstRound = 4.4f, WalkBetween = 3.4f, StallEvery = 3f, FromTheRim = 0.4f, WayIn = 1.4f, ShadeBehind = 1.6f, HeapBeside = 1.5f;
    public const int LampEvery = 3;

    public static void In(FreshLife life)
    {
        var things = life.level.Recipe.things;
        var plan = life.plan;
        int left = things.stalls, stood = 0;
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
                stood++;
                var beside = at + along * HeapBeside;
                if (stood % LampEvery == 0) life.Put("lamp post", beside - way * 0.4f, -way, along);
                else if (things.heap != null && !WhereOneComesIn(plan, beside)) life.Put(things.heap, beside + way * 0.3f, -way, along);
                if (things.shade != null && round > FirstRound && k % 2 == 0) life.Put(things.shade, at + way * ShadeBehind + along * (StallEvery * 0.5f), -way, along);
            }
        }
    }

    static bool WhereOneComesIn(CityPlan plan, Vector2 at)
    {
        foreach (var s in plan.streets)
            if (s.way.points.Count > 1 && s.way.Nearest(at, out _) < s.way.halfWidth * 0.7f + WayIn * 0.5f) return true;
        return false;
    }
}
