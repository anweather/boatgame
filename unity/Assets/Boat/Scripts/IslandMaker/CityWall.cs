using System.Collections.Generic;
using UnityEngine;

// A great city's landward edge (C52, the owner: "walls that can go around the land part of the city ... we don't want walls at the waterfront"): a line round the city's built ground from shore to shore, laid after everything else is placed, a sweep of bearings from the market taking the farthest plot, square, green or street among the houses on each and standing off it by the kind's clear room, moved out to a ridge's crest or a cliff within reach (Follow), kept ShoreClear off the sea, a lake or a stream and WaterfrontClear off the waterfront, the quay and the yard, and cut where it would come nearer, enclosing a short street that ends outside (a stub) and opening a gate where a road leaves; each end of a run toward the shore (C55, the owner: "run to the water and end in a coastal tower") carried on down the ground to the high-water line (ToTheShore: the shortest way within ShoreTurnMost of its line that crosses no built ground, waterfront, stream, lake or other run, down a sea cliff of up to RockMost onto the rock at its foot, its last metres turned square onto the water) and ended in its kind's coastal tower (CityWallTower) standing at the water, an end that cannot reach the sea that way left where it is with its reason (CityWall.inland: a cliff, a stream, a higher sea cliff, the waterfront) or joined to a run within JoinReach; its kind is the theme's (WallStyle: the bone city's rib wall, the chalk city's bank and ditch; the rest open until the owner rules), and a town, a city under HousesLeast homes or one with under LengthLeast of landward side has none (CityWall.none says why); and its line kept simple (C56, the owner: houses a road leads out to stay outside, every walled city has a gate inland): laid round the main built ground only (the built cover closed by MainClose and opened by MainReach), the houses BeyondReach beyond it that the first line would wrap left outside (CityWall.outside) with a gate where their road crosses, a land gate and its lane laid where no gate on the land side has a way leading LeadsOutLeast out from the wall (LandGate, LeadsOut; C107: Malok's one gate's lane ran on beside the wall, never 12 m out), and only the two outermost ends toward the sea keeping a coastal tower (Flanks); and (C58, the owner: "carry it to the water", "small turrets") an end stopped by outlying houses carried on beside them to the water past their road's gate (PastTheOutlying: a search on the grid keeping their room, the few at their root it cannot pass taken back in), and each inner end at the water ending in its kind's turret (CityWall.turrets); and (C60, the owner: "a tower on the cliff top") an end left at the foot of a cliff whose top runs out to a sea cliff over RockMost given the full coastal tower on that top, set back from the edge where its drum's ground falls under DrumFallMost (OnTheCliffTop, CityWallTower.cliffTop), the cliff standing for the wall between. C112: once the street beds are cut, a cliff-top tower whose foot a bed's cut face has made unsafe is set back again along its own line (CliffTopsOnTheGroundAsLaid; Lor's, beside Keho Lane), a safe one left where it stands. C128 (the user, 2026-12-05: chalk's gates on its main roads): a gate on no major road, a major road's gate within FoldGates of it, has its street led round outside the wall to that road (ToTheMainRoads, Folded: the street cut back inside to where it meets a major road and outside to where a lane of at most FoldJoin joins it to the major road outside), so arriving overland leads in through a main road's gate; GatesOffTheMainRoads and MainRoadsUngated say what is left. C138 (the user, 2026-12-07: Tonos's roads leave by one gate each): where the street network outside the line reaches it at two crossings or more, one of them on a run, and runs on outside over CityJoins.OutsideMost (longer than C98's corner), so a road goes out of one gate and back in by another, the line is laid again with that network's streets as built ground and the outlying things within LoopTakeClose of it taken back in (OutAndBackIn, TakeIn), kept only where the streets then cross the line fewer times (Crossings); RoadsOutAndBackIn counts what is left.
public enum WallKind
{
    Open,
    Wall,
    Bank,
    Fence,
    Stones,
}

public enum WallFollows
{
    Ground,
    Shore,
    Cliff,
    Ridge,
}

public sealed class WallStyle
{
    public WallKind kind;
    public string name, gate, pier, tower, turret, watchtower;
    public float high, thick, outer, outerDeep, clear, gateHigh, pierWide, postEvery, towerHigh, towerWide, turretHigh, turretWide, watchHigh, watchWide;

    public float Inner => thick * 0.5f;

    public float Outer => thick * 0.5f + outer;
}

public sealed class CityGate
{
    public Vector2 at, along, outward;
    public float width, foot;
    public CityStreet street;
    public readonly List<CityStreet> streets = new();
}

public sealed class CityWallTower
{
    public Vector2 at, facing;
    public float high, wide, foot, ground, fromWater, carried, overSea, fromEdge, fromEnd;
    public IslandGround stands;
    public CityWallRun run;
    public bool atStart, past, cliffTop;
    public int terraces;
}

public sealed class CityWallRun
{
    public bool closed;
    public int loop, shoreStart, shoreEnd;
    public readonly List<Vector2> line = new();
    public readonly List<float> foot = new();
    public readonly List<WallFollows> follows = new();

    public float Length
    {
        get
        {
            float t = 0f;
            for (int k = 1; k < line.Count; k++) t += (line[k] - line[k - 1]).magnitude;
            if (closed && line.Count > 2) t += (line[0] - line[line.Count - 1]).magnitude;
            return t;
        }
    }

    public IEnumerable<(Vector2 a, Vector2 b)> Segments()
    {
        for (int k = 1; k < line.Count; k++) yield return (line[k - 1], line[k]);
        if (closed && line.Count > 2) yield return (line[line.Count - 1], line[0]);
    }

    public bool ToTheShore(int segment) => segment < shoreStart || segment >= line.Count - 1 - shoreEnd;

    public IEnumerable<(Vector2 a, Vector2 b)> Landward()
    {
        int k = 0;
        foreach (var s in Segments())
            if (!ToTheShore(k++)) yield return s;
    }

    public IEnumerable<(Vector2 a, Vector2 b)> Shoreward()
    {
        int k = 0;
        foreach (var s in Segments())
            if (ToTheShore(k++)) yield return s;
    }
}

public sealed class CityWall
{
    public WallStyle style;
    public string none;
    public readonly List<CityWallRun> runs = new();
    public readonly List<List<Vector2>> bounds = new();
    public readonly List<CityGate> gates = new();
    public readonly List<Vector2> piers = new();
    public readonly List<CityWallTower> towers = new();
    public readonly List<CityWallTower> turrets = new();
    public readonly List<CityWallTower> watchtowers = new();
    public readonly List<(Vector2 at, string why)> inland = new();
    public readonly List<CityPlot> outside = new();
    public readonly List<CityArea> outsideAreas = new();
    public readonly List<Vector2> seaEnds = new();
    public readonly List<object> backIn = new();
    public CityStreet landGate;
    public int stubs, ridges, cliffs, cut, loopsIn;

    public bool Stands => runs.Count > 0;

    public float Length
    {
        get
        {
            float t = 0f;
            foreach (var r in runs) t += r.Length;
            return t;
        }
    }

    public float Nearest(Vector2 p)
    {
        float best = float.MaxValue;
        foreach (var r in runs)
            foreach (var (a, b) in r.Segments()) best = Mathf.Min(best, CityLines.Segment(p, a, b));
        return best;
    }

    public bool Inside(Vector2 p)
    {
        foreach (var l in bounds)
        {
            bool odd = false;
            for (int i = 0, j = l.Count - 1; i < l.Count; j = i++)
                if ((l[i].y > p.y) != (l[j].y > p.y) && p.x < (l[j].x - l[i].x) * (p.y - l[i].y) / (l[j].y - l[i].y) + l[i].x) odd = !odd;
            if (odd) return true;
        }
        return false;
    }

    public bool InAGate(Vector2 p, float slack = 0f)
    {
        foreach (var g in gates)
        {
            var d = p - g.at;
            if (Mathf.Abs(Vector2.Dot(d, g.along)) <= g.width * 0.5f + slack && Mathf.Abs(Vector2.Dot(d, g.outward)) <= g.street.way.halfWidth + 20f) return true;
        }
        return false;
    }
}
