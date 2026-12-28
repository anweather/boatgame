using System.Collections.Generic;
using UnityEngine;

// How old a great city's paving is and how well it is kept, street by street, from its plan (#1769): the market, the quay and the main street are worn and kept, the other great roads nearly so, the side streets between, the back lanes let go, each a little otherwise than the next; whatever its rank, a street is better kept the nearer it comes to the market or the quay; and one or two corners nobody has any business in are forsaken (Forsaken: the lanes' places farthest from the market with fewest doors about them, though a few homes stand within sight, well apart from one another). All of it is the plan's and its places', so every machine has the same. What one place is, where several streets meet, is PavedStreets'.
public sealed class StreetUpkeep
{
    public const float SquareFull = 6f, SquareTill = 85f, QuayFull = 15f, QuayTill = 60f, ForsakenRound = 9f, ForsakenTill = 24f, ForsakenApart = 120f, ForsakenFrom = 110f, DoorsWithin = 22f, HomesWithin = 55f;
    public const int ForsakenMost = 2, HomesLeast = 4, SeedFrom = 488;

    readonly CityPlan plan;
    public readonly List<Vector2> forsaken = new();

    public StreetUpkeep(CityPlan plan)
    {
        this.plan = plan;
        Forsake();
    }

    static float Eased(float from, float to, float v)
    {
        float t = Mathf.Clamp01((v - from) / (to - from));
        return t * t * (3f - 2f * t);
    }

    public static bool Lane(CityStreet s) => s.rank == RoadRank.Lane || s.kind == CityStreetKind.Lane;

    public static (float age, float upkeep) OfRank(CityStreet s) => s.main ? (0.5f, 0.97f) : Lane(s) ? (0.78f, 0.34f) : s.rank == RoadRank.Major ? (0.52f, 0.86f) : (0.6f, 0.64f);

    static (float age, float upkeep) Own(CityStreet s)
    {
        var (age, upkeep) = OfRank(s);
        if (s.main || s.way.points.Count == 0) return (age, upkeep);
        var p = s.way.points[s.way.points.Count / 2];
        int x = Mathf.RoundToInt(p.x), z = Mathf.RoundToInt(p.z);
        return (Mathf.Clamp01(age + 0.3f * (Seeded.Unit(SeedFrom, x, z, 1) - 0.5f)), Mathf.Clamp01(upkeep + (Lane(s) ? 0.42f : 0.24f) * (Seeded.Unit(SeedFrom, x, z, 2) - 0.5f)));
    }

    float Busy(Vector2 at)
    {
        float market = 1f - Eased(plan.marketRadius + SquareFull, plan.marketRadius + SquareTill, (at - plan.market).magnitude), quay = 1f - Eased(QuayFull, QuayTill, (at - plan.quay).magnitude);
        return Mathf.Max(market, quay);
    }

    (float age, float upkeep) Placed((float age, float upkeep) own, Vector2 at)
    {
        float busy = Busy(at), left = 0f;
        foreach (var f in forsaken) left = Mathf.Max(left, 1f - Eased(ForsakenRound, ForsakenTill, (f - at).magnitude));
        float upkeep = Mathf.Lerp(own.upkeep, Mathf.Max(own.upkeep, 0.95f), 0.85f * busy), age = Mathf.Lerp(own.age, 0.55f, 0.6f * busy);
        return (Mathf.Lerp(age, 0.97f, left), Mathf.Lerp(upkeep, 0.04f, left));
    }

    public (float age, float upkeep) At(CityStreet s, Vector2 at) => Placed(Own(s), at);

    public System.Func<Vector2, (float age, float upkeep)> Along(CityStreet s)
    {
        var own = Own(s);
        return at => Placed(own, at);
    }

    public (float age, float upkeep) Square(CityArea a, Vector2 at) => Placed(a.kind == CityYard.Square ? (0.56f, 0.97f) : a.kind == CityJoins.LaneJoint ? (0.75f, 0.42f) : (0.58f, 0.82f), at);

    public (float age, float upkeep) Door(Vector2 at) => Placed((0.6f, 0.62f + 0.3f * (Seeded.Unit(SeedFrom, Mathf.RoundToInt(at.x), Mathf.RoundToInt(at.y), 3) - 0.5f)), at);

    public (float age, float upkeep) Quay(Vector2 at) => Placed((0.6f, 0.94f), at);

    void Forsake()
    {
        var spots = new List<(float score, Vector2 at)>();
        foreach (var s in plan.streets)
            if (Lane(s) && s.way.points.Count > 1)
                foreach (var p in s.way.points) Weigh(new Vector2(p.x, p.z), spots);
        spots.Sort((a, b) => a.score != b.score ? a.score.CompareTo(b.score) : a.at.x != b.at.x ? a.at.x.CompareTo(b.at.x) : a.at.y.CompareTo(b.at.y));
        foreach (var (_, at) in spots)
        {
            if (forsaken.Exists(f => (f - at).magnitude < ForsakenApart)) continue;
            forsaken.Add(at);
            if (forsaken.Count == ForsakenMost) return;
        }
    }

    void Weigh(Vector2 at, List<(float score, Vector2 at)> spots)
    {
        float far = (at - plan.market).magnitude;
        if (far < plan.marketRadius + ForsakenFrom || Busy(at) > 0f) return;
        int near = 0, homes = 0;
        foreach (var p in plan.plots)
        {
            float away = (p.at - at).magnitude;
            if (away < DoorsWithin) near++;
            if (away < HomesWithin) homes++;
        }
        if (homes >= HomesLeast) spots.Add((near * 60f - Mathf.Min(far, 320f) * 0.25f, at));
    }
}
