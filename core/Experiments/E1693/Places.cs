using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

// The thousand places of #1662 and the course the ship was on at each (#1693, as #1687 took them): 60 to 180 degrees off the wind, by the place.
public static class Places
{
    public static float Course(Parting p) => 60f + 120f * p.Unit(1687);

    public static List<Parting> All(int each)
    {
        var all = new List<Parting>();
        for (int seed = 1; seed <= 10; seed++)
        {
            int world = seed;
            var kept = new ConcurrentDictionary<Vector2, System.Lazy<Coast>>();
            Vector2 At(int n) => World.HomeCentre + Searching.Compass(Seeded.Unit(world, 1662, n, 101) * 360f) * (Mathf.Sqrt(Seeded.Unit(world, 1662, n, 100)) * 37000f);
            var open = Enumerable.Range(0, each * 2).Where(n => !WashUpPlan.ShallowsNear(world, At(n))).ToArray();
            var tries = new Parting[open.Length];
            Parallel.For(0, tries.Length, i =>
            {
                var at = At(open[i]);
                var plans = new List<IslandPlan>();
                IslandPlan.Near(world, at, 9000f, plans);
                var coasts = plans.Select(plan => kept.GetOrAdd(plan.centre, _ => new System.Lazy<Coast>(() => new Coast(plan))).Value).Where(c => c.any).ToList();
                if (coasts.Count == 0) return;
                tries[i] = new Parting { seed = world, n = open[i], lostAt = at, coasts = coasts };
            });
            all.AddRange(tries.Where(p => p != null).Take(each));
        }
        return all;
    }
}
