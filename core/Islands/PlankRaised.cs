// An island with a plank walk raised to its broken rock as a player has it (703), for the tool that finds the places and the test that holds them: its rock with the walk's rooms cut, whether a place is rock now, and whether the skin one sees and stands on comes through where one walks, sits or rings.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class PlankRaised
{
    public static readonly string[] AsPlayed = { "-broken-cliffs", "-cliffs-in-layers", "-no-columns", "-old-land", "-plank-walks" };

    public static RaisedIsland Of(IslandPlan plan, int world, bool whole = false)
    {
        var island = new RaisedIsland(plan, world);
        if (whole) BrokenCliffsStep.Begin(island);
        foreach (var step in RaisingStep.ByMake)
        {
            step.Make(island);
            if (!whole && island.Of<BrokenCliffsStep.Made>().rock != null) break;
        }
        return island;
    }

    public static RaisedIsland Of(PlankPlace place, bool whole = false)
    {
        var source = MadeIslands.Use(IslandWorld.Current);
        var placed = IslandLayout.All(place.world, source.InWorld.HandMade(place.world)).First(p => p.key == place.key);
        source.Only = placed.key;
        var plans = new List<IslandPlan>();
        source.In(place.world, placed.i, placed.j, plans);
        return Of(plans.Find(p => (p.centre - placed.centre).magnitude < 1f), place.world, whole);
    }

    public static string Wrong(RaisedIsland island, out string said)
    {
        said = null;
        if (island.Of<BrokenCliffsStep.Made>().rock is not IslandCliffs rock || island.Of<PlankWalkStep.Made>().hewn is not { walk: { } } hewn) return "no walk was laid";
        return PlankTried.Of(hewn, Solid(rock.cliffs), out said) ?? InTheWay(rock, hewn, CliffKey.Near, out _) ?? InTheWay(rock, hewn, CliffKey.Finest, out _);
    }

    public static Func<Vector3, bool> Solid(BrokenCliffs rock)
    {
        var seen = new BrokenCliffs.Seen();
        return p => rock.InHole(p.x, p.z) ? rock.At(p, seen, out _) != RockSide.Air : p.y < rock.Drawn(p.x, p.z);
    }

    public static string InTheWay(IBrokenRock rock, PlankHewn hewn, int level, out int asked, Action<Vector3, string> told = null)
    {
        var (walk, stair) = (hewn.walk, hewn.stair);
        Vector3 lo = Vector3.one * float.MaxValue, hi = Vector3.one * float.MinValue;
        for (float s = stair.from; s <= walk.length; s += 2f)
            foreach (float off in new[] { -5f, 3f })
            {
                var p = walk.line.Place(s, 0f, (s < 0f ? stair.Outer(s) : walk.Inner(s)) + off);
                (lo, hi) = (Vector3.Min(lo, p), Vector3.Max(hi, p));
            }
        (lo.y, hi.y) = (0f, walk.high + 5f);
        asked = 0;
        float proud = 0.35f + 0.3f * CliffKey.CellOf(level);
        float size = CliffKey.CellOf(level) * BrokenSkin.Cells;
        for (int x = Mathf.FloorToInt(lo.x / size); x <= Mathf.FloorToInt(hi.x / size); x++)
            for (int y = Mathf.FloorToInt(lo.y / size); y <= Mathf.FloorToInt(hi.y / size); y++)
                for (int z = Mathf.FloorToInt(lo.z / size); z <= Mathf.FloorToInt(hi.z / size); z++)
                {
                    var part = rock.Piece(new CliffKey(level, x, y, z), out _).rock;
                    for (int t = 0; t < part.curtain; t += 3)
                        for (int k = 0; k < 6; k++)
                        {
                            Vector3 a = part.corners[part.tris[t]].at, b = part.corners[part.tris[t + 1]].at, c = part.corners[part.tris[t + 2]].at;
                            var p = k < 3 ? new[] { a, b, c }[k] : k == 3 ? (a + b) * 0.5f : k == 4 ? (b + c) * 0.5f : (a + b + c) / 3f;
                            asked++;
                            if (Taken(hewn, p) is not { } where || walk.line.Near(p) is var on && on.x < 0.6f && Proud(hewn, p) < proud || where[0] == 'i' && Proud(hewn, p) < proud) continue;
                            if (told == null) return FormattableString.Invariant($"rock at {p.x:0.0}:{p.y:0.0}:{p.z:0.0}, {where}");
                            told(p, where);
                        }
                }
        return null;
    }

    static float Proud(PlankHewn hewn, Vector3 p) => Mathf.Max(new StairCut(hewn.stair).Into(p), Mathf.Max(new RoomCut(hewn.walk, hewn.walk.niche).Into(p), new RoomCut(hewn.walk, hewn.walk.hollow).Into(p)));

    const float ByTheWall = 0.35f, OverTheFloor = 0.45f, Head = 1.75f;

    static string Taken(PlankHewn hewn, Vector3 p)
    {
        var (walk, stair) = (hewn.walk, hewn.stair);
        var near = walk.line.Near(p);
        float s = near.x;
        if (s > stair.from + 0.4f && s < 0.6f && near.y > stair.Outer(s) - PlankStair.Wide + ByTheWall && near.y < stair.Outer(s) - 0.1f && p.y > stair.Up(s) + OverTheFloor && p.y < stair.Up(s) + Head) return FormattableString.Invariant($"on the stair {-s:0.0} m before the walk");
        if (s > 0.3f && s < walk.length && near.y > walk.Inner(s) + ByTheWall && near.y < walk.Outer(s) && p.y > walk.Tread(s) + OverTheFloor && p.y < walk.Tread(s) + Head) return FormattableString.Invariant($"over the boards {s:0.0} m along");
        foreach (var room in new[] { walk.niche, walk.hollow })
        {
            float face = walk.rock.Face(room.along, room.up + 0.4f);
            if (Mathf.Abs(s - room.along) < room.half - 0.3f && near.y > face - room.deep + 0.4f && near.y < face && p.y > room.up + 0.3f && p.y < room.up + room.high * 0.7f) return FormattableString.Invariant($"in a room at {room.along:0.0} m");
        }
        return null;
    }
}
