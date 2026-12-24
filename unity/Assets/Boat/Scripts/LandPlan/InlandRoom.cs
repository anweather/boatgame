using System.Collections.Generic;
using UnityEngine;

// The room left for the plants inland (B96): clear of what lies on the beach, of the palms' stems and the other round things handed in and of the places a body washes up, and each apart from those already kept, by their kinds' own spacing.
sealed class InlandRoom
{
    readonly Dictionary<long, List<Vector2>> beach;
    readonly Dictionary<long, List<InlandPlants.Round>> rounds;
    readonly List<Vector2> spots;
    readonly Dictionary<long, List<int>> near = new();
    public readonly List<InlandPlants.Piece> pieces = new();

    public InlandRoom(List<BeachPlants.Piece> onTheBeach, List<InlandPlants.Round> clearOf, List<PalmPlan.Standing> palms, List<Vector2> washUpSpots)
    {
        beach = BeachBuckets(onTheBeach);
        rounds = RoundBuckets(clearOf, palms);
        spots = washUpSpots;
    }

    public bool For(InlandPlants.Piece p) => ClearOfBeachAndRounds(p) && ClearOfSpots(p);

    static Dictionary<long, List<Vector2>> BeachBuckets(List<BeachPlants.Piece> beach)
    {
        var into = new Dictionary<long, List<Vector2>>();
        if (beach == null) return into;
        foreach (var p in beach)
        {
            var points = BeachPlants.Footprint(p);
            if (p.kind == BeachPlants.Kind.Vine)
                for (float t = 0.25f; t < 1f; t += 0.25f) points.Add(Vector2.Lerp(p.Local, p.Tip, t));
            foreach (var q in points) PlantBuckets.Add(into, q, q);
        }
        return into;
    }

    static Dictionary<long, List<InlandPlants.Round>> RoundBuckets(List<InlandPlants.Round> clearOf, List<PalmPlan.Standing> palms)
    {
        var into = new Dictionary<long, List<InlandPlants.Round>>();
        if (clearOf != null)
            foreach (var r in clearOf) PlantBuckets.Add(into, r.at, r);
        if (palms != null)
            foreach (var p in palms) PlantBuckets.Add(into, p.foot, new InlandPlants.Round { at = p.foot, reach = InlandPlants.ClearOfStem });
        return into;
    }

    const int Look = 2;

    bool ClearOfBeachAndRounds(InlandPlants.Piece p)
    {
        int bx = Mathf.FloorToInt(p.at.x / PlantBuckets.Size), bz = Mathf.FloorToInt(p.at.z / PlantBuckets.Size);
        float reach = p.Reach;
        for (int z = bz - Look; z <= bz + Look; z++)
            for (int x = bx - Look; x <= bx + Look; x++)
            {
                long key = PlantBuckets.Bucket(x, z);
                if (beach.TryGetValue(key, out var points))
                    foreach (var q in points)
                        if ((q - p.Local).magnitude < reach + InlandPlants.ClearOfBeach) return false;
                if (rounds.TryGetValue(key, out var list))
                    foreach (var r in list)
                        if ((r.at - p.Local).magnitude < reach + r.reach + InlandPlants.ClearOfRound) return false;
            }
        return true;
    }

    bool ClearOfSpots(InlandPlants.Piece p)
    {
        float clear = p.Reach + BeachPlants.WashUpSpotClear;
        foreach (var s in spots)
            if ((s - p.Local).sqrMagnitude < clear * clear) return false;
        return true;
    }

    static float Spacing(InlandPlants.Kind kind) => kind == InlandPlants.Kind.Fern ? 0.75f : kind == InlandPlants.Kind.Thicket ? 0.9f : 1f;

    public bool Apart(InlandPlants.Piece p)
    {
        int bx = Mathf.FloorToInt(p.at.x / PlantBuckets.Size), bz = Mathf.FloorToInt(p.at.z / PlantBuckets.Size);
        for (int z = bz - Look; z <= bz + Look; z++)
            for (int x = bx - Look; x <= bx + Look; x++)
            {
                if (!near.TryGetValue(PlantBuckets.Bucket(x, z), out var list)) continue;
                foreach (int k in list)
                {
                    var o = pieces[k];
                    float apart = (o.Reach + p.Reach) * Mathf.Min(Spacing(o.kind), Spacing(p.kind));
                    if ((o.Local - p.Local).magnitude < apart) return false;
                }
            }
        return true;
    }

    public void Keep(InlandPlants.Piece p)
    {
        PlantBuckets.Add(near, p.Local, pieces.Count);
        pieces.Add(p);
    }
}
