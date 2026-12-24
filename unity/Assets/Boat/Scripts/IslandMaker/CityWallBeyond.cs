using System.Collections.Generic;
using UnityEngine;

// The outlying plots, squares and greens of a city its wall does not go round (C56): each group beyond the town's main body that the first line hugs, with what stands so close to them that no wall fits between; but nothing so close to a street or a thing inside that the wall could not pass.
internal sealed class CityWallBeyond
{
    public const float CutSlack = 1.5f, MainReach = 30f, BeyondReach = 20f, HugSlack = 2f, HugShare = 0.5f;
    const float ThingReach = 100f;

    readonly CityPlan plan;
    readonly CityWall wall;
    readonly CityWallGrid grid;
    readonly List<(object thing, List<Vector2> points)> things;
    readonly float[] from;
    readonly bool[] outside;
    readonly float room;

    CityWallBeyond(CityPlan plan, CityWall wall, CityWallGrid grid)
    {
        this.plan = plan;
        this.wall = wall;
        this.grid = grid;
        room = wall.style.Inner + wall.style.clear;
        things = CityWallOutside.Things(plan);
        from = new float[things.Count];
        outside = new bool[things.Count];
    }

    public static HashSet<object> Of(CityPlan plan, CityWall wall, CityWallGrid grid) => wall.runs.Count == 0 ? new HashSet<object>() : new CityWallBeyond(plan, wall, grid).Found();

    HashSet<object> Found()
    {
        grid.Main(MainReach);
        var candidates = new List<int>();
        for (int i = 0; i < things.Count; i++)
        {
            from[i] = float.MaxValue;
            foreach (var p in things[i].points) from[i] = Mathf.Min(from[i], grid.FromMain(p));
            if (from[i] > BeyondReach) candidates.Add(i);
        }
        var beyond = new HashSet<object>();
        if (candidates.Count == 0) return beyond;
        WithTheirNeighbours(Hugged(candidates));
        BackByTheTown();
        for (int i = 0; i < things.Count; i++)
            if (outside[i]) beyond.Add(things[i].thing);
        return beyond;
    }

    List<int> Hugged(List<int> candidates)
    {
        var groups = new JoinedGroups(candidates.Count);
        for (int i = 0; i < candidates.Count; i++)
            for (int j = i + 1; j < candidates.Count; j++)
                if (Apart(candidates[i], candidates[j]) < CityWallGrid.Close) groups.Join(i, j);
        float hug = room + CityWallLine.PushMost + HugSlack;
        var counts = new Dictionary<int, (int all, int hugged)>();
        for (int i = 0; i < candidates.Count; i++)
        {
            float nearest = float.MaxValue;
            foreach (var p in things[candidates[i]].points) nearest = Mathf.Min(nearest, wall.Nearest(p));
            counts.TryGetValue(groups.Of(i), out var g);
            counts[groups.Of(i)] = (g.all + 1, g.hugged + (nearest <= hug ? 1 : 0));
        }
        var hugged = new List<int>();
        for (int i = 0; i < candidates.Count; i++)
        {
            var g = counts[groups.Of(i)];
            if (g.hugged >= g.all * HugShare) hugged.Add(candidates[i]);
        }
        return hugged;
    }

    void WithTheirNeighbours(List<int> taken)
    {
        float gap = room * 2f + CityWalls.StreetPad;
        foreach (int i in taken) outside[i] = true;
        for (bool grew = true; grew;)
        {
            grew = false;
            for (int i = 0; i < things.Count; i++)
            {
                if (outside[i] || from[i] <= 0f || !taken.Exists(j => Apart(i, j) < gap)) continue;
                outside[i] = true;
                taken.Add(i);
                grew = true;
            }
        }
    }

    void BackByTheTown()
    {
        float apart = room + CityWallOutside.OutsideRoom(wall.style) + CutSlack;
        var roads = Roads(apart);
        for (bool back = true; back;)
        {
            back = false;
            for (int i = 0; i < things.Count; i++)
            {
                if (!outside[i] || !ByARoad(i, roads) && !ByAThingInside(i, apart)) continue;
                outside[i] = false;
                back = true;
            }
        }
    }

    List<(Vector2 at, float reach)> Roads(float apart)
    {
        var roads = new List<(Vector2 at, float reach)>();
        foreach (var s in plan.streets)
            if (!s.island && s.kind != CityStreetKind.Bridge)
                foreach (var p in CityWalls.Along(s.way, CityWalls.Step))
                    if (grid.FromMain(p) <= BeyondReach) roads.Add((p, s.way.halfWidth + CityWalls.StreetPad + apart));
        return roads;
    }

    bool ByARoad(int i, List<(Vector2 at, float reach)> roads)
    {
        foreach (var (at, reach) in roads)
        {
            if ((things[i].points[0] - at).sqrMagnitude > ThingReach * ThingReach) continue;
            foreach (var p in things[i].points)
                if ((p - at).sqrMagnitude < reach * reach) return true;
        }
        return false;
    }

    bool ByAThingInside(int i, float apart)
    {
        for (int j = 0; j < things.Count; j++)
            if (!outside[j] && (things[i].points[0] - things[j].points[0]).sqrMagnitude < ThingReach * ThingReach && Apart(i, j) < apart) return true;
        return false;
    }

    float Apart(int i, int j)
    {
        float best = float.MaxValue;
        foreach (var p in things[i].points)
            foreach (var q in things[j].points) best = Mathf.Min(best, (p - q).sqrMagnitude);
        return Mathf.Sqrt(best);
    }
}
