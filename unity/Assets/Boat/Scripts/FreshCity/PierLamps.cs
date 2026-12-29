using UnityEngine;

// Two lamps on a land-first city's pier (#1794): one a third of the way out and one near its end, on either side, so a boat finds it at night.
public static class PierLamps
{
    public const float Out = 3.3f, First = 0.3f, Last = 0.82f;

    public static void Stand(CityPlan plan)
    {
        var side = new Vector2(plan.seaward.y, -plan.seaward.x);
        foreach (var (share, hand) in new[] { (First, 1f), (Last, -1f) })
            plan.furniture.Add(new CityThing { kind = "lamp post", at = Vector2.Lerp(plan.quay, plan.quayEnd, share) + side * (hand * Out), facing = side * -hand });
    }
}
