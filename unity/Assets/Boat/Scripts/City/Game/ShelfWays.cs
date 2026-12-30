using System.Collections.Generic;
using UnityEngine;

// The ground under whoever goes to the crew's wall (-our-shelf, ShelfVisits), whichever village it stands in: how high a foot stands there and the way from one place to another, in the world's own metres, for the home village as it is (OfHome), as the great storm left it (ShelfAfterTheStorm) and the new home (OfTheNew, whose plan has its own middle).
public sealed class ShelfWays
{
    const float Step = 0.8f;

    readonly System.Func<Vector2, float> high;
    readonly System.Func<Vector2, Vector2, IReadOnlyList<Vector2>> walk;

    public ShelfWays(System.Func<Vector2, float> high, System.Func<Vector2, Vector2, IReadOnlyList<Vector2>> walk) => (this.high, this.walk) = (high, walk);

    public static ShelfWays OfHome(HomeVillagePlan plan, TownRoutes routes) => new(p => HomeVillageAlive.Ground(plan, p), (a, b) => routes.Walk(a, b, true));

    public static ShelfWays OfTheNew(HomeVillagePlan plan, Vector2 centre, System.Func<Vector2, Vector2, IReadOnlyList<Vector2>> way) => new(p => plan.Ground(p - centre), (a, b) =>
    {
        var on = new List<Vector2>();
        foreach (var p in way(a - centre, b - centre)) on.Add(p + centre);
        return on;
    });

    public Vector3 Stands(Vector2 p) => new(p.x, high(p), p.y);

    Vector3 Foot(Vector2 p) => Stands(p) + Vector3.up * HomeVillageAlive.Lifted;

    public LiveStay Goes(Vector2 from, Vector2 to, float at, float pace, string going = "walking") => Along(walk(from, to), at, pace, going);

    public LiveStay Along(IReadOnlyList<Vector2> way, float at, float pace, string going = "walking")
    {
        var path = new List<Vector3> { Foot(way[0]) };
        for (int i = 1; i < way.Count; i++)
        {
            int parts = Mathf.Max(1, Mathf.CeilToInt((way[i] - way[i - 1]).magnitude / Step));
            for (int k = 1; k <= parts; k++) path.Add(Foot(Vector2.Lerp(way[i - 1], way[i], (float)k / parts)));
        }
        if (path.Count == 1) path.Add(path[0]);
        var along = new float[path.Count];
        for (int i = 1; i < along.Length; i++) along[i] = along[i - 1] + (path[i] - path[i - 1]).magnitude;
        return new LiveStay { from = at, to = at + Mathf.Max(0.5f, along[^1] / pace), path = path.ToArray(), along = along, going = going };
    }

    public static LiveStay Until(LiveStay walk, int leg, float t)
    {
        var cut = new LiveStay { from = walk.from, to = t, path = walk.path[..(leg + 1)], along = walk.along[..(leg + 1)], going = walk.going, backward = walk.backward };
        return cut;
    }
}
