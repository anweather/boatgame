using System;
using System.Collections.Generic;
using UnityEngine;

// The water in the valleys it wore (#1770): an old island's streams that run to the sea and those that run into its lakes, as river works laid like any other (RiverWork) before the ways are, led round the small places, below the large ones and into the water they meet; where one would drop over a cliff it is two. Where a bed drops steeply its water lands in a pool wider than the stream, so a valley one follows ends at a fall. Only on land that is wet, and only where the islands' streams are rivers one can follow (#1756, IslandWorld.RiversToFollow): a painted stripe is worse than none, so without that switch worn land lays none but on a great island, in place of the many it has today, and hands its lines on (IslandSource, IValleyLines).
public static class OldStreams
{
    public const float LeastWet = 0.5f, Cut = 0.8f, ClearOfRiver = 45f, ClearOfPlace = 8f, Reach = 14f, DropFrom = 0.55f, PoolHalf = 4.6f, PoolCut = 0.5f, LeastPoolDrop = 3f;
    public const float JoinsWithin = 12f, GoesRound = 32f;
    public const int FewestIn = 4, SeaLooked = 170, Shortest = 6, MostOfAGreat = 8;
    public const float PlungeMost = 12f;

    public static bool Plunges(GorgePlan plan)
    {
        for (int k = 1; k < plan.river.Count; k++)
            if (plan.river[k - 1].bed - plan.river[k].bed > PlungeMost) return true;
        return false;
    }

    public static void Lay(IslandShape shape, IslandSites plan)
    {
        var old = shape.Old;
        if (old == null || !shape.recipe.brooks && !old.Whole || shape.recipe.wetness < LeastWet && !shape.Clothed) return;
        if (shape.recipe.brooks)
            foreach (var line in old.inlets) Run(shape, plan, line, FewestIn);
        int laid = 0;
        foreach (var line in old.streams)
        {
            if (laid >= (shape.recipe.brooks ? int.MaxValue : MostOfAGreat)) break;
            if (Run(shape, plan, line, Shortest)) laid++;
        }
    }

    static bool Run(IslandShape shape, IslandSites plan, List<Vector3> line, int least)
    {
        var runs = ToItsLake(shape, line, out var lake);
        if (runs.Count < least) return false;
        if (!shape.recipe.brooks) return Clear(shape, plan, runs, ClearOfRiver) && !Plunges(Bedded(shape, runs, lake?.surface ?? 0f)) && Lay(shape, line, Bedded(shape, runs, lake?.surface ?? 0f));
        runs = ToARiver(shape, runs, out var into);
        if (runs.Count < least) return false;
        runs = RoundThePlaces(plan, runs);
        if (runs.Count < least) return false;
        bool any = false;
        foreach (var part in Parted(Bedded(shape, runs, into?.bed ?? lake?.surface ?? 0f), least)) any |= Lay(shape, line, part);
        return any;
    }

    static bool Lay(IslandShape shape, List<Vector3> line, GorgePlan bed)
    {
        int open = Landable(shape, line);
        var work = new RiverWork(bed, Reach);
        shape.rivers.Add(work);
        if (Landable(shape, line) >= open) return true;
        shape.rivers.Remove(work);
        return false;
    }

    public static List<GorgePlan> Parted(GorgePlan whole, int least)
    {
        var parts = new List<GorgePlan>();
        for (int from = 0; from < whole.river.Count;)
        {
            int to = from + 1;
            while (to < whole.river.Count && whole.river[to - 1].bed - whole.river[to].bed <= PlungeMost) to++;
            if (to - from >= least)
            {
                var part = new GorgePlan();
                part.river.AddRange(whole.river.GetRange(from, to - from));
                parts.Add(part);
            }
            from = to;
        }
        return parts;
    }

    static List<Vector3> RoundThePlaces(IslandSites plan, List<Vector3> line)
    {
        var round = new List<Vector3>(line);
        int from = 0;
        for (int k = 0; k < round.Count; k++)
            foreach (var s in plan.sites)
            {
                float clear = s.type.radius + ClearOfPlace;
                var off = new Vector2(round[k].x, round[k].y) - s.at;
                if (off.magnitude >= clear) continue;
                if (s.type.radius > GoesRound) from = k + 1;
                else round[k] = At(s.at + (off.magnitude > 0.1f ? off.normalized : Vector2.right) * clear, round[k].z);
            }
        return round.GetRange(from, round.Count - from);
    }

    static Vector3 At(Vector2 p, float half) => new(p.x, p.y, half);

    static RiverPoint Met(IslandShape shape, Vector2 p)
    {
        RiverPoint met = null;
        float least = JoinsWithin * JoinsWithin;
        foreach (var r in shape.rivers)
            foreach (var o in r.plan.river)
                if ((o.at - p).sqrMagnitude is var far && far < least) (least, met) = (far, o);
        return met;
    }

    static List<Vector3> ToARiver(IslandShape shape, List<Vector3> line, out RiverPoint into)
    {
        into = null;
        for (int k = 0; k < line.Count; k++)
        {
            var p = new Vector2(line[k].x, line[k].y);
            into = Met(shape, p);
            if (into == null) continue;
            var joined = line.GetRange(0, k);
            joined.Add(new Vector3(into.at.x, into.at.y, line[k].z));
            return joined;
        }
        return line;
    }

    public static GorgePlan Kept(IslandShape shape)
    {
        if (shape.Old?.gorge is not { } young) return null;
        int cut = Mathf.Max(0, young.falls - OldLand.AboveFalls);
        var plan = new GorgePlan { falls = young.falls - cut, bridge = young.bridge - cut, walkFrom = young.walkFrom - cut, bridgeA = young.bridgeA, bridgeB = young.bridgeB, rimWalkFrom = young.rimWalkFrom, lookout = young.lookout, deck = young.deck, fallDrop = young.fallDrop, aboveDeck = young.aboveDeck, belowDeck = young.belowDeck };
        plan.river.AddRange(young.river.GetRange(cut, young.river.Count - cut));
        return plan;
    }

    static List<Vector3> ToItsLake(IslandShape shape, List<Vector3> line, out HillLake lake)
    {
        lake = null;
        for (int k = 0; k < line.Count; k++)
        {
            lake = shape.LakeOn(new Vector2(line[k].x, line[k].y));
            if (lake != null) return line.GetRange(0, k + 1);
        }
        return line;
    }

    static int Landable(IslandShape shape, List<Vector3> line)
    {
        var mouth = line[line.Count - 1];
        int nearest = Mathf.RoundToInt(IslandShape.Bearing(new Vector2(mouth.x, mouth.y)) / IslandCheck.BearingStep), many = 0;
        for (int k = -3; k <= 3; k++)
            if (IslandCheck.Landable(q => shape.Height(q), q => shape.GroundAt(q), IslandShape.Compass((nearest + k) * IslandCheck.BearingStep), Mathf.Min(shape.recipe.Reach, new Vector2(mouth.x, mouth.y).magnitude + SeaLooked), out _)) many++;
        return many;
    }

    static bool Clear(IslandShape shape, IslandSites plan, List<Vector3> line, float ofARiver)
    {
        foreach (var q in line)
        {
            var p = new Vector2(q.x, q.y);
            if (shape.rivers.Exists(r => r.plan.river.Exists(o => (o.at - p).sqrMagnitude < ofARiver * ofARiver))) return false;
            if (plan.sites.Exists(s => (s.at - p).magnitude < s.type.radius + ClearOfPlace)) return false;
        }
        return true;
    }

    static GorgePlan Bedded(IslandShape shape, List<Vector3> line, float into)
    {
        var plan = new GorgePlan();
        float lowest = float.MaxValue;
        for (int k = 0; k < line.Count; k++)
        {
            var at = new Vector2(line[k].x, line[k].y);
            float ground = Mathf.Max(shape.Natural(at), 0f), bed = Mathf.Max(into, Mathf.Min(lowest, ground - Cut)), half = line[k].z;
            if (k > 0 && lowest - bed > Mathf.Max(LeastPoolDrop, DropFrom * (at - plan.river[k - 1].at).magnitude))
            {
                half = PoolHalf;
                bed = Mathf.Max(into, bed - PoolCut);
            }
            lowest = bed;
            plan.river.Add(new RiverPoint { at = at, ground = ground, bed = bed, halfWidth = half, wall = Gorge.StreamBank });
        }
        return plan;
    }
}
