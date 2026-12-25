// The coastal village's boats as they lie by day and as its people haul them up before a storm (#1153): each of the plan's boats taken to the nearest free ground over the storm's reach round the capstan, turned keel up, clear of every building, way and boat already there; no chance, the same places every time.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class StormReady
{
    public const float RoundMost = 30f, FromBuilding = 0.5f, FromWay = 0.2f, FromBoat = 0.5f, Steepest = 0.25f;

    public static List<DrawnBoat> Everyday(CoastalVillagePlan plan)
    {
        var list = new List<DrawnBoat>();
        foreach (var w in plan.works.Where(w => w.kind == CoastalWorkKind.Boat)) list.Add(new DrawnBoat((w.points[0] + w.points[1]) * 0.5f, w.facing, w.length, w.width, false));
        foreach (var c in plan.clutter.Where(c => c.kind == CoastalClutterKind.OldBoat)) list.Add(new DrawnBoat(c.at, HomeVillageSite.Compass(c.turn), 4.6f, 1.5f, true));
        return list;
    }

    public static List<DrawnBoat> Hauled(CoastalVillagePlan plan, List<DrawnBoat> everyday, System.Func<float, float, float> height)
    {
        var capstan = plan.works.First(w => w.kind == CoastalWorkKind.Capstan).points[0];
        var list = everyday.Where(b => b.keelUp).ToList();
        foreach (var b in everyday.Where(b => !b.keelUp).OrderByDescending(b => b.length)) list.Add(Place(plan, list, b, capstan, height));
        return list;
    }

    static DrawnBoat Place(CoastalVillagePlan plan, List<DrawnBoat> laid, DrawnBoat b, Vector2 capstan, System.Func<float, float, float> height)
    {
        for (float r = 3f; r <= RoundMost; r += 0.5f)
            for (int k = 0; k < 36; k++)
                foreach (float turn in new[] { 0f, 30f, -30f, 60f, -60f, 90f })
                {
                    float facing = Mathf.Atan2(b.along.x, b.along.y) * Mathf.Rad2Deg + turn;
                    var at = new DrawnBoat(capstan + HomeVillageSite.Compass(k * 10f) * r, HomeVillageSite.Compass(facing), b.length, b.beam, true);
                    if (Fits(plan, laid, at, height)) return at;
                }
        return b;
    }

    static bool Fits(CoastalVillagePlan plan, List<DrawnBoat> laid, DrawnBoat b, System.Func<float, float, float> height)
    {
        float lo = float.MaxValue, hi = float.MinValue;
        for (float t = -0.5f; t <= 0.5f; t += 0.125f)
        {
            var p = b.at + b.along * (b.length * t);
            float h = height(p.x, p.y), half = b.beam * 0.5f;
            lo = Mathf.Min(lo, h);
            hi = Mathf.Max(hi, h);
            if (h < CoastalVillage.StormReach) return false;
            foreach (var o in plan.buildings)
                if (Outside(o, p) < half + FromBuilding) return false;
            foreach (var w in plan.ways)
                if (w.From(p) < w.half + half + FromWay) return false;
            foreach (var w in plan.works)
                if (w.kind is CoastalWorkKind.Slipway or CoastalWorkKind.Capstan && Vector2.Distance(p, w.points[0]) < 1.5f + half || w.kind == CoastalWorkKind.Slipway && CoastalVillage.FromLine(w.points, p) < w.width * 0.5f + half) return false;
            foreach (var o in laid)
                if (YardSite.ToSegment(p, o.at - o.along * (o.length * 0.5f), o.at + o.along * (o.length * 0.5f)) < half + o.beam * 0.5f + FromBoat) return false;
        }
        return (hi - lo) / b.length < Steepest;
    }

    static float Outside(CoastalBuilding b, Vector2 p)
    {
        var d = p - b.at;
        float x = Mathf.Abs(Vector2.Dot(d, b.Along)) - b.width * 0.5f, z = Mathf.Abs(Vector2.Dot(d, b.front)) - b.depth * 0.5f;
        return x <= 0f && z <= 0f ? Mathf.Max(x, z) : new Vector2(Mathf.Max(x, 0f), Mathf.Max(z, 0f)).magnitude;
    }
}
