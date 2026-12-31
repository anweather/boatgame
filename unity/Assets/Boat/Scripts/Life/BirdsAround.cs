// What the birds' look asks of the world, every two seconds (710): which colonies may be seen from a place, the islands under them, and for each frigatebirds' colony whom it could rob, the nearest first. It touches nothing the picture reads, so it is asked on a worker; Flocks takes it up in one picture. The islands a robber looks at lie further off than those the eye's own look keeps, so they are named to Colony as wanted: forgotten and made again at every look they were 26 ms of one picture at the river's mouth.
using System.Collections.Generic;
using UnityEngine;

public sealed class BirdsAround
{
    public readonly List<Colony> colonies = new();
    public readonly List<IslandPlan> islands = new();
    public readonly Dictionary<Colony, List<Colony>> robbable = new();
    public readonly Vector2 eye, sceneBy;

    BirdsAround(Vector2 eye) => (this.eye, sceneBy) = (eye, World.By);

    public bool StillStands => sceneBy == World.By;

    public static BirdsAround Of(int seed, Vector2 eye, float drawWithin)
    {
        var around = new BirdsAround(eye);
        Colony.Near(seed, eye, drawWithin, around.colonies, around.islands);
        var looked = new List<IslandPlan>();
        var wanted = new List<IslandPlan>();
        foreach (var colony in around.colonies)
        {
            if (!colony.kind.pirate) continue;
            Colony.Robbable(seed, colony, around.robbable[colony] = new List<Colony>(), looked);
            wanted.AddRange(looked);
        }
        Colony.KeepRobbable(wanted);
        return around;
    }
}
