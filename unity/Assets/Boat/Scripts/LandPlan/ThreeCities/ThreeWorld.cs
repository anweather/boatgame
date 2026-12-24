// What a world hands the rule that finds the three cities a place (ThreeSites): its islands as circles, its great cities, which of them the old song sends every crew to, the one that builds ships, what is kept clear for the places made by hand, the trade ships' lanes as points along them, and whether a place lies in the stormy seas. Whoever knows the islands' maker fills it; the rule changes none of it.
using System.Collections.Generic;
using UnityEngine;

public sealed class ThreeIsle
{
    public int key;
    public Vector2 at;
    public float reach;
    public bool big, ordinary;
}

public sealed class ThreeWorld
{
    public int seed;
    public List<ThreeIsle> isles = new List<ThreeIsle>();
    public List<Vector2> cities = new List<Vector2>();
    public List<int> called = new List<int>();
    public Vector2 yard;
    public bool buildsShips;
    public List<Vector3> kept = new List<Vector3>();
    public List<Vector2> lanes = new List<Vector2>();
    public System.Func<Vector2, bool> stormy;

    public float Shore(Vector2 at, int but)
    {
        float least = float.PositiveInfinity;
        foreach (var i in isles)
            if (i.key != but) least = Mathf.Min(least, World.Distance(i.at, at) - i.reach);
        foreach (var k in kept) least = Mathf.Min(least, World.Distance(new Vector2(k.x, k.y), at) - k.z);
        return least;
    }

    public float Lane(Vector2 at)
    {
        float least = float.PositiveInfinity;
        foreach (var l in lanes) least = Mathf.Min(least, World.Distance(l, at));
        return least;
    }
}
