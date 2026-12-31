// A plank walk on an island's own broken rock (703): its line is fitted to the rock as it is worked out, the walk and the stair up to it are laid there, and the niche, the hollow and the stair are cut into it. All of it follows from the place (PlankPlaces) and the rock, so everybody has the same.
using System.Collections.Generic;
using UnityEngine;

public sealed class PlankHewn : IRockHewn
{
    public const int Seed = 7;

    public readonly PlankPlace place;
    public PlankWalk walk { get; private set; }
    public PlankStair stair { get; private set; }

    public PlankHewn(PlankPlace place) => this.place = place;

    public RockCuts Cut(BrokenCliffs of)
    {
        var seen = new BrokenCliffs.Seen { Unhewn = true };
        bool Solid(Vector3 p) => of.InHole(p.x, p.z) ? of.At(p, seen, out _) != RockSide.Air : p.y < of.Drawn(p.x, p.z);
        Lay(Solid);
        return new RockCuts(new StairCut(stair), new RoomCut(walk, walk.niche), new RoomCut(walk, walk.hollow));
    }

    public void Lay(System.Func<Vector3, bool> solid)
    {
        var points = PlankSites.Onto(place.line, place.seaLeft, l => new PlankAskedRock(l, solid), place.high);
        var line = new PlankLine(-place.before, points, place.seaLeft);
        walk = new PlankWalk(line, new PlankAskedRock(line, solid), place.length, place.high, Seed, PlankStair.PastTheFirst);
        stair = new PlankStair(walk);
    }

    public PlankFeet Feet()
    {
        var feet = new PlankFeet();
        feet.Lay(walk);
        stair.Lay(feet);
        return feet;
    }
}

public sealed class PlankPlace
{
    public int world, key;
    public Vector2 centre;
    public float length, high, before;
    public bool seaLeft;
    public List<Vector2> line;
}
