using System;
using System.Collections.Generic;
using UnityEngine;

// What lies on the ways of one world (SeaOnTheWay), made once on a low worker from the islands somebody may tell of (KnownIsles) and clear of those nobody does (KnownIsles.Untold: the Valley Island, the castles, the spires): home is left from its dock's head, no way leads to an island nobody can tell of or into the stormy seas, and nothing lies within OffALane of the trade ships' lanes; the gulls stand as near a stream's foam line as their place allows, for there the fish gather (FishGathering). The wind that blows most is the belt's, which the streams run with. Near gives what lies about a place. What would stand within OffARoad of a whales' road does not stand (Stands): that is asked only of what is near, once each and on a worker, for a road is bent by the islands' own plans and takes seconds to find the first time.
public sealed class SeaLaid
{
    public const float OffARoad = 160f, OffALane = 260f, Square = 1500f;

    public readonly List<SeaOnTheWay.Laid> all;
    readonly SeaSquares<SeaOnTheWay.Laid> squares = new(Square);

    readonly Func<Vector2, float> offARoad;
    readonly Dictionary<int, bool> stands = new();

    SeaLaid(List<SeaOnTheWay.Laid> all, Func<Vector2, float> offARoad)
    {
        this.all = all;
        this.offARoad = offARoad;
        foreach (var l in all) squares.Add(l.at, l);
    }

    public void Near(Vector2 at, float within, List<SeaOnTheWay.Laid> into) => squares.Near(at, within, into);

    public IEnumerable<(SeaOnTheWay.Laid laid, float along, float off)> Along(Vector2 from, Vector2 way, float whole, float within)
    {
        var some = new List<(SeaOnTheWay.Laid laid, float along, float off)>();
        foreach (var l in all)
        {
            var to = World.Offset(from, l.at);
            float along = Vector2.Dot(to, way), off = to.x * way.y - to.y * way.x;
            if (along > 0f && along < whole && Mathf.Abs(off) < within) some.Add((l, along, off));
        }
        some.Sort((a, b) => a.along.CompareTo(b.along));
        return some;
    }

    public bool Stands(SeaOnTheWay.Laid l)
    {
        lock (stands)
        {
            if (!stands.TryGetValue(l.number, out bool does)) stands[l.number] = does = offARoad(l.at) >= OffARoad;
            return does;
        }
    }

    public static SeaLaid Of(KnownIsles isles, IReadOnlyList<SeaLane> lanes, WindBelts belts, Func<Vector2, float> offARoad = null)
    {
        int seed = isles.seed;
        long home = Chart.KeyOf(IslandPlan.Home(seed).centre);
        var shores = new List<LaidShore>();
        var waters = new SeaSquares<KnownIsles.Isle>(4000f);
        float widest = 0f;
        foreach (var i in isles.isles)
        {
            waters.Add(i.centre, i);
            widest = Mathf.Max(widest, i.half);
            if (i.stormy || i.byHand && i.lived == false && i.biome == "palms") continue;
            shores.Add(new LaidShore { key = i.key, at = i.key == home ? IslandPlan.Home(seed).DockHead : i.centre, half = i.half, home = i.key == home });
        }
        var untold = isles.Untold;
        var near = new List<KnownIsles.Isle>();
        float Open(Vector2 at)
        {
            waters.Near(at, widest + SeaOnTheWay.Clear, near);
            float open = SeaOnTheWay.Clear;
            foreach (var i in near) open = Mathf.Min(open, KnownIsles.FromShore(i, at));
            foreach (var u in untold) open = Mathf.Min(open, World.Distance(new Vector2(u.x, u.y), at) - u.z);
            return open;
        }
        bool Free(Vector2 at)
        {
            foreach (var lane in lanes)
                if (lane.way != null && lane.way.Within(at, OffALane, out _, out _)) return false;
            return true;
        }
        var streams = new SeaCurrents(belts, Array.Empty<(Vector2, float)>());
        if (offARoad == null)
        {
            var roads = new WhaleRoads(seed, GameDay.Seconds);
            offARoad = at => World.Distance(roads.Nearest(at).at, at);
        }
        return new SeaLaid(SeaOnTheWay.Lay(seed, shores, new SeaOnTheWay.Waters { open = Open, free = Free, fish = at => 1f - 2f * Mathf.Abs(streams.StreamShare(at) - 0.5f), windFrom = at => -streams.StreamWay(at) }), offARoad);
    }
}
