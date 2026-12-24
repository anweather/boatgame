// The made islands' reefs near home (#1696), as a ship meets them: for each island with a reef, by 72 bearings, how far from the land the water first grows too thin for her, how deep it is 60 m before that (deep water gives no warning), and the same on the way straight from home.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using UnityEngine;

public static class MadeReefs
{
    public readonly struct Met
    {
        public readonly bool found;
        public readonly float toLand, depthBefore, behind;

        public Met(IslandPlan plan, float yaw)
        {
            var a = new Approach(plan, yaw);
            found = a.found;
            toLand = depthBefore = behind = 0f;
            if (!found) return;
            depthBefore = -plan.Height(a.lip - a.way * 60f);
            float most = plan.half * 2f;
            for (; toLand < most; toLand += 1f)
            {
                float h = plan.Height(a.lip + a.way * toLand);
                if (h > 0f) break;
                behind = Mathf.Max(behind, -h);
            }
        }

        public bool AReefFirst => found && toLand > 40f;
    }

    static float Yaw(Vector2 way) => Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg;

    public static string Table(int[] seeds)
    {
        var inv = CultureInfo.InvariantCulture;
        var text = new StringBuilder("km from home, compass bearing from home, at, what it is | of 72 ways in, reef more than 40 m before the land | middle metres reef to land, water 60 m before the reef, deepest behind it | straight from home: reef to land, water 60 m before\n");
        foreach (int seed in seeds)
        {
            var home = IslandPlan.MakeHome(seed);
            var source = MadeIslands.Use();
            var hand = new List<Vector3> { new(home.centre.x, home.centre.y, home.half) };
            foreach (var p in new[] { IslandPlan.Wreck(seed), IslandPlan.Forest(seed) }) hand.Add(new Vector3(p.centre.x, p.centre.y, p.half));
            var placed = IslandLayout.All(seed, hand).Where(p => p.recipe.reef != ReefKind.None).OrderBy(p => (p.centre - home.centre).magnitude).Take(16).ToList();
            var plans = new List<(string said, IslandPlan plan)> { ("the near isle", IslandPlan.MakeNearIsle(seed, NearIsleHanded.Ground())) };
            var found = new List<IslandPlan>();
            foreach (var p in placed)
            {
                IslandPlan.Near(seed, p.centre, 10f, found);
                var plan = found.FirstOrDefault(f => (f.centre - p.centre).magnitude < 1f);
                if (plan != null) plans.Add(($"{p.recipe.reef} reef, {p.recipe.biome.name} {p.recipe.scale}", plan));
            }
            foreach (var (said, plan) in plans)
            {
                var met = Enumerable.Range(0, 72).Select(k => new Met(plan, k * 5f)).ToArray();
                var first = met.Where(m => m.AReefFirst).ToArray();
                float Middle(Func<Met, float> of) => first.Length == 0 ? 0f : first.Select(of).OrderBy(x => x).ElementAt(first.Length / 2);
                var off = plan.centre - home.centre;
                var straight = new Met(plan, Yaw(off));
                text.AppendLine(string.Format(inv, "{0:0.0} km, {1:000}, ({2:0}, {3:0}), {4} | {5} | {6:0}, {7:0.0}, {8:0.0} | {9:0}, {10:0.0}", off.magnitude / 1000f, Mathf.Repeat(Yaw(off), 360f), plan.centre.x, plan.centre.y, said, first.Length, Middle(m => m.toLand), Middle(m => m.depthBefore), Middle(m => m.behind), straight.toLand, straight.depthBefore));
            }
            MadeIslands.Stop();
        }
        return text.ToString();
    }
}
