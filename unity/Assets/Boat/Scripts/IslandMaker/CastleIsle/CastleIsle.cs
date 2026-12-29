using System.Collections.Generic;
using UnityEngine;

// The whole castle island (#1823): its land, what grows on it, what people built, and every firm thing on it. One is made for all who ask; it takes a few seconds.
public sealed class CastleIsle
{
    public readonly CastleIsleLand land = new();
    public readonly CastleKeep keep;
    public readonly CastleWoods woods;
    public readonly CastleCover cover;
    public readonly List<(string name, CastleShape shape)> built = new();

    public CastleIsle()
    {
        keep = new CastleKeep(land.Height);
        built.Add(("castle", keep.near));
        woods = new CastleWoods(land, Taken);
        cover = new CastleCover(land, woods);
    }

    public bool Taken(Vector2 p, float round)
    {
        var plan = land.plan;
        if (p.x > CastleIslePlan.CourtMin.x - 7f && p.x < CastleIslePlan.CourtMax.x + 7f && p.y > CastleIslePlan.CourtMin.y - 9f && p.y < CastleIslePlan.CourtMax.y + 7f) return !(p.x > CastleIslePlan.CourtMin.x + 4f && p.x < CastleIslePlan.CourtMax.x - 4f && p.y > CastleIslePlan.CourtMin.y + 4f && p.y < CastleIslePlan.CourtMax.y - 4f) || round > 2f || (p - CastleIslePlan.Keep).magnitude < 17f;
        if (CastleIsleLand.PondOff(p) < round * 0.4f) return true;
        foreach (var q in plan.places)
            if ((p - q.at).magnitude < q.radius + round - 0.8f && q.name != "the pond") return true;
        foreach (var w in plan.ways)
            if (w.Off(p, out _) < w.half + round * 0.62f + 0.35f) return true;
        return land.fields.Holds(p, round);
    }
}
