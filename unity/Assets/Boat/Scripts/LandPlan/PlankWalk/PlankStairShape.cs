// The stair up to a plank walk (703) as it is drawn, near by the kit of steps in flights of its own and farther off as plain blocks, and as one stands on it: apart from the walk's own shape, which the page of 700 draws with no stair.
using System.Collections.Generic;
using UnityEngine;

public static partial class PlankShape
{
    public const int Flights = 3;

    public static PlankPieces[] Stair(PlankStair stair)
    {
        var whole = Steps(stair);
        var all = new PlankPieces[Flights];
        for (int k = 0; k < Flights; k++) all[k] = Flight(whole, stair, k);
        return all;
    }

    static int FlightAt(PlankStair stair, float along) => Mathf.Clamp((int)((1f - along / stair.from) * Flights), 0, Flights - 1);

    static PlankPieces Flight(PlankPieces whole, PlankStair stair, int flight)
    {
        var own = new PlankPieces();
        var to = new Dictionary<int, int>();
        for (int t = 0; t < whole.tris.Count; t++)
        {
            if (FlightAt(stair, stair.walk.line.Near(whole.at[whole.tris[t - t % 3]]).x) != flight) continue;
            int v = whole.tris[t];
            if (!to.TryGetValue(v, out int taken)) to[v] = taken = own.Take(whole, v);
            own.tris.Add(taken);
        }
        return own;
    }

    public static PlankPieces StairFarther(PlankStair stair, int flight)
    {
        var p = new PlankPieces { stuff = PlankStuff.Step, paint = new Color(0.5f, 0f, 0.7f), own = 0.5f };
        var line = stair.walk.line;
        foreach (var (from, to, up, landing) in stair.Treads())
        {
            if (landing || to > -PlankStair.TopLevel + 0.01f || FlightAt(stair, from) != flight) continue;
            Vector3 q(float along, float high, float off) => line.Place(along, high, stair.Outer(along) - PlankStair.Wide + off);
            p.Block(new[] { q(from, up - 0.45f, 0.05f), q(to, up - 0.45f, 0.05f), q(to, up - 0.45f, 1.3f), q(from, up - 0.45f, 1.3f) }, new[] { q(from, up, 0.05f), q(to, up, 0.05f), q(to, up, 1.3f), q(from, up, 1.3f) });
        }
        return p;
    }

    static PlankPieces Steps(PlankStair stair)
    {
        var p = new PlankPieces { stuff = PlankStuff.Step };
        var seen = StepsShapes.Of(stair.steps);
        for (int k = 0; k < seen.verts.Count; k++)
        {
            p.paint = seen.told[k];
            p.own = seen.told[k].a;
            p.Corner(seen.verts[k], seen.normals[k], seen.grain[k].x, seen.grain[k].y, PlankSinks.Still);
        }
        p.tris.AddRange(seen.tris);
        return p;
    }
}

public sealed partial class PlankSolid
{
    public PlankSolid(PlankWalk walk, PlankStair stair) : this(walk)
    {
        foreach (var (from, to, up, _) in stair.Treads())
        {
            Vector3 q(float along, float off) => walk.line.Place(along, up, off);
            for (float s = from; s < to - 0.01f; s += PlankFeet.Rung)
            {
                float e = Mathf.Min(s + PlankFeet.Rung, to);
                Box(q(s, stair.Outer(s) - PlankStair.Wide - IntoTheRock), q(e, stair.Outer(e) - PlankStair.Wide - IntoTheRock), q(e, stair.Outer(e) + 0.05f), q(s, stair.Outer(s) + 0.05f));
            }
        }
    }
}
