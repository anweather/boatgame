using System.Collections.Generic;
using UnityEngine;

// The ground by a cliff city's quay as its people have trodden it (707): bare along the shore either side of the landing where boats are drawn up, bare ways from there to the market, patches where work is done, and plants left in tufts between. Plain sums of the plan, so the ground's map, the grass and the plants agree.
public static class QuayTrodden
{
    public const float AlongShore = 52f, Every = 7f, ShoreHalf = 4.6f, WayHalf = 2f, Wear = 0.8f, GrassGone = 1.05f, Least = 0.55f, SpotFrom = 3.5f, SpotTo = 7.5f, TuftsOver = 64f;
    public const int WorkedSpots = 9, TuftsMany = 420, Seed = 7072;

    static float U(int k, int n) => Seeded.Unit(Seed, k, n);

    public static Vector2 Shore(CityPlan plan) => new(plan.seaward.y, -plan.seaward.x);

    public static List<(Vector2[] line, float half, float wear)> Ways(CityPlan plan)
    {
        var all = new List<(Vector2[], float, float)>();
        if (HillLooks.Of(plan) == null || plan.seaward.sqrMagnitude < 0.5f) return all;
        Vector2 sea = plan.seaward.normalized, along = Shore(plan), from = plan.quay - sea * 7f;
        foreach (float hand in new[] { -1f, 1f })
        {
            int many = Mathf.RoundToInt(AlongShore / Every), h = hand > 0f ? 40 : 0;
            var line = new Vector2[many + 1];
            for (int k = 0; k <= many; k++) line[k] = from + along * (hand * Every * k) - sea * (3f * Mathf.Sin(k * 1.1f + h) + 2f * U(k + h, 1));
            all.Add((line, ShoreHalf, Wear));
            Vector2 end = line[many], bend = Vector2.Lerp(end, plan.market, 0.5f) + along * (hand * 6f);
            all.Add((new[] { end, bend, plan.market }, WayHalf, 0.95f));
            all.Add((new[] { line[many / 2], Vector2.Lerp(line[many / 2], plan.market, 0.45f) - along * (hand * 4f), plan.market }, WayHalf * 0.8f, 0.9f));
        }
        for (int k = 0; k < WorkedSpots; k++)
        {
            var at = from + along * ((U(k, 2) * 2f - 1f) * AlongShore) - sea * (2f + 24f * U(k, 3));
            all.Add((new[] { at - along * 1.5f, at + along * 1.5f + sea * (2f * U(k, 4)) }, Mathf.Lerp(SpotFrom, SpotTo, U(k, 5)), Mathf.Lerp(0.6f, 0.9f, U(k, 6))));
        }
        return all;
    }

    public static IEnumerable<Vector2> Tufts(CityPlan plan)
    {
        if (HillLooks.Of(plan) == null) yield break;
        Vector2 sea = plan.seaward.normalized, along = Shore(plan);
        for (int k = 0; k < TuftsMany; k++)
        {
            int clump = k / 7;
            var at = plan.quay + along * ((U(clump, 11) * 2f - 1f) * TuftsOver) - sea * (3f + 38f * U(clump, 12));
            yield return at + new Vector2(U(k, 13) - 0.5f, U(k, 14) - 0.5f) * 2.2f;
        }
    }
}
