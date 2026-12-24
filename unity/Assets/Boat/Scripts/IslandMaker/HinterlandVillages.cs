using System.Collections.Generic;
using UnityEngine;

// The villages of a city's hinterland on the ground (C95): each place's village laid by the layout, the hand and the turn that stand firmest and clear of the roads; and every place's road begun at the way it leaves and ended at its yard.
internal sealed class HinterlandVillages
{
    const float VillageMargin = 22f, VillageLowest = 1.5f, VillageSteepest = 0.35f, HamletShort = 24f, RoadFromVillage = 2f;
    const float FarmsteadShort = BoneFarmstead.Deep * 0.5f + 2f;
    const int VillageFrom = 9700;

    readonly IslandShape shape;
    readonly CityPlan plan;
    readonly Hinterland h;

    HinterlandVillages(IslandShape shape, CityPlan plan, Hinterland h)
    {
        this.shape = shape;
        this.plan = plan;
        this.h = h;
    }

    public static void Lay(IslandShape shape, CityPlan plan, Hinterland h)
    {
        var laying = new HinterlandVillages(shape, plan, h);
        if (plan != null && plan.theme != null && h.shares.settlements) laying.Villages();
        laying.Roads();
    }

    void Roads()
    {
        foreach (var place in h.places)
        {
            if (place.road == null) continue;
            float stop = place.kind == HinterlandPlaceKind.Farmstead ? FarmsteadShort : place.kind == HinterlandPlaceKind.Hamlet ? HamletShort : 0f;
            var pts = place.road.points;
            FromAVillage(pts);
            while (stop > 0f && pts.Count > 2 && (new Vector2(pts[pts.Count - 1].x, pts[pts.Count - 1].z) - place.at).magnitude < stop) pts.RemoveAt(pts.Count - 1);
            place.road.Seal();
            place.road.laid = true;
            place.road.hinterland = true;
            shape.ways.Add(place.road);
        }
        foreach (var v in h.villages)
            foreach (var w in v.ways) shape.ways.Add(w);
    }

    void FromAVillage(List<Vector3> pts)
    {
        var first = new Vector2(pts[0].x, pts[0].z);
        foreach (var v in h.villages)
        {
            if ((v.at - first).sqrMagnitude > RoadFromVillage * RoadFromVillage) continue;
            float inside = v.reach - VillageMargin;
            while (pts.Count > 2 && (new Vector2(pts[0].x, pts[0].z) - v.middle).magnitude < inside) pts.RemoveAt(0);
            var from = new Vector2(pts[0].x, pts[0].z);
            var join = v.at;
            float best = float.MaxValue;
            foreach (var w in v.ways)
                for (int i = 1; i < w.points.Count; i++)
                {
                    var a = new Vector2(w.points[i - 1].x, w.points[i - 1].z);
                    var ab = new Vector2(w.points[i].x, w.points[i].z) - a;
                    float t = ab.sqrMagnitude > 1e-6f ? Mathf.Clamp01(Vector2.Dot(from - a, ab) / ab.sqrMagnitude) : 0f;
                    var q = a + ab * t;
                    if ((q - from).sqrMagnitude < best)
                    {
                        best = (q - from).sqrMagnitude;
                        join = q;
                    }
                }
            pts.Insert(0, new Vector3(join.x, shape.Height(join), join.y));
            return;
        }
    }

    void Villages()
    {
        foreach (var place in h.places)
        {
            if (place.kind != HinterlandPlaceKind.Village) continue;
            var best = Best(place);
            if (best == null) continue;
            best.unfirm = best.parts.RemoveAll(p => p.piece is VillagePiece.House or VillagePiece.Hut && !Firm(p.at));
            best.onRoads = best.parts.RemoveAll(p => OnARoad(p.at, Mathf.Max(p.frontage, p.depth) * 0.5f, place.at));
            h.villages.Add(best);
        }
    }

    VillageLaid Best(HinterlandPlace place)
    {
        int seed = Mathf.FloorToInt(Seeded.Unit(VillageFrom, Mathf.RoundToInt(place.at.x * 4f), Mathf.RoundToInt(place.at.y * 4f)) * 1e6f);
        int layout = Mathf.FloorToInt(Seeded.Unit(seed, 1) * BoneVillage.Layouts) % BoneVillage.Layouts;
        bool mirrored = Seeded.Unit(seed, 2) < 0.5f;
        var along = Arriving(place);
        VillageLaid best = null;
        int most = -1;
        for (int k = 0; k < BoneVillage.Layouts * 2; k++)
        {
            int tryLayout = (layout + k / 2) % BoneVillage.Layouts;
            bool tryHand = k % 2 == 0 ? mirrored : !mirrored;
            foreach (float turn in new[] { 0f, 30f, -30f, 60f, -60f, 90f, -90f, 135f, -135f, 180f })
            {
                float a = turn * Mathf.Deg2Rad;
                var dir = new Vector2(along.x * Mathf.Cos(a) - along.y * Mathf.Sin(a), along.x * Mathf.Sin(a) + along.y * Mathf.Cos(a));
                var v = Village(place, seed, tryLayout, tryHand, dir, out int good, out bool whole);
                if (whole) return v;
                if (good > most)
                {
                    most = good;
                    best = v;
                }
            }
        }
        return best;
    }

    static Vector2 Arriving(HinterlandPlace place)
    {
        var pts = place.road?.points;
        if (pts != null && pts.Count >= 2)
        {
            var end = new Vector2(pts[pts.Count - 1].x, pts[pts.Count - 1].z);
            for (int i = pts.Count - 2; i >= 0; i--)
            {
                var p = new Vector2(pts[i].x, pts[i].z);
                if ((p - end).sqrMagnitude > 64f) return (end - p).normalized;
            }
        }
        return place.at.sqrMagnitude > 1e-6f ? place.at.normalized : Vector2.up;
    }

    bool Firm(Vector2 p)
    {
        float h = shape.Height(p);
        if (h < VillageLowest) return false;
        float gx = shape.Height(p + new Vector2(2f, 0f)) - shape.Height(p - new Vector2(2f, 0f));
        float gz = shape.Height(p + new Vector2(0f, 2f)) - shape.Height(p - new Vector2(0f, 2f));
        return Mathf.Sqrt(gx * gx + gz * gz) / 4f <= VillageSteepest;
    }

    VillageLaid Village(HinterlandPlace place, int seed, int layout, bool mirrored, Vector2 dir, out int good, out bool whole)
    {
        var side = new Vector2(dir.y, -dir.x) * (mirrored ? -1f : 1f);
        Vector2 World(Vector2 local) => place.at + side * local.x + dir * local.y;
        Vector2 Turned(Vector2 local) => (side * local.x + dir * local.y).normalized;
        var wind = plan.wind.sqrMagnitude > 1e-6f ? plan.wind.normalized : Vector2.up;
        var windLocal = new Vector2(Vector2.Dot(wind, side), Vector2.Dot(wind, dir));
        var vp = BoneVillage.Plan(layout, seed, windLocal);
        var v = new VillageLaid { at = place.at, along = dir, layout = layout, seed = seed, mirrored = mirrored };
        good = 0;
        int bad = 0;
        var lo = new Vector2(float.MaxValue, float.MaxValue);
        var hi = new Vector2(float.MinValue, float.MinValue);
        foreach (var p in vp.parts)
        {
            var w = new VillageThing { piece = p.piece, at = World(p.at), front = Turned(p.front), frontage = p.frontage, depth = p.depth, form = p.form, thing = p.thing };
            v.parts.Add(w);
            bool home = w.piece is VillagePiece.House or VillagePiece.Hut;
            if ((!home || Firm(w.at)) && !OnARoad(w.at, Mathf.Max(w.frontage, w.depth) * 0.5f, place.at)) good += home ? 3 : 1;
            else bad++;
            lo = Vector2.Min(lo, w.at);
            hi = Vector2.Max(hi, w.at);
        }
        foreach (var st in vp.streets)
        {
            var line = new List<Vector2>();
            bool firm = true;
            foreach (var q in st.points)
            {
                var p = World(q);
                line.Add(p);
                firm &= shape.Height(p) > VillageLowest;
            }
            var way = WayFinder.Along(shape.Height, line, st.spine ? WayKind.Street : WayKind.Path);
            way.laid = true;
            way.hinterland = true;
            v.ways.Add(way);
            if (firm) good += 2;
            else bad++;
        }
        whole = bad == 0;
        v.middle = (lo + hi) * 0.5f;
        v.reach = (hi - lo).magnitude * 0.5f + VillageMargin;
        return v;
    }

    bool OnARoad(Vector2 p, float reach, Vector2 village)
    {
        foreach (var place in h.places)
        {
            var pts = place.road?.points;
            if (pts == null || (new Vector2(pts[0].x, pts[0].z) - village).sqrMagnitude < RoadFromVillage * RoadFromVillage) continue;
            for (int i = 1; i < pts.Count; i++)
                if (CityLines.Segment(p, new Vector2(pts[i - 1].x, pts[i - 1].z), new Vector2(pts[i].x, pts[i].z)) < place.road.halfWidth + reach + 0.5f) return true;
        }
        return false;
    }
}
