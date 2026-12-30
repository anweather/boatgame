using System.Collections.Generic;
using UnityEngine;

// A great city's second landmarks (C122, #940; the order The Witcher 3's builders kept for Beauclair: raise the great building, then add a landmark for the side that sees none): last but for the dressing in CityLayouts.Lay, a city whose plan rules name one (CityPlanRules.second, a building of its own guide) and whose streets see no landmark over more than BlindMost of their length, or whose quay, market or a gate sees none (CitySights), gets that building where the most of the blind places see it, up to Most of them: on an open plot that holds it, else on free ground beside a street, so no street, house or square moves. GreatLeast is how high every kit's great building stands over its floor (GreatAfloat for a hulk), which CityLandmarksTests holds.
public static class CityLandmarks
{
    public const float GreatLeast = 15f, GreatAfloat = 12f, BlindMost = 0.15f, LeastGain = 0.04f, SpotEvery = 12f, SpotApart = 10f, NodeWorth = 8f;
    public const int Most = 4, BlindRead = 120, Finalists = 6;

    public static int Lay(CityWork w)
    {
        var plan = w.plan;
        var type = CityThemes.Second(plan.theme);
        if (type == null) return 0;
        var sights = CitySights.Of(w.shape, plan);
        float before = sights.Share(v => !v.Any);
        int laid = 0;
        while (laid < Most)
        {
            var blind = sights.views.FindAll(v => !v.Any);
            bool nodes = blind.Exists(v => v.spot != CitySights.Spot.Street);
            if (!nodes && sights.Share(v => !v.Any) <= BlindMost) break;
            var put = Best(w, type, sights, blind);
            if (put == null) break;
            if (put.over != null)
            {
                w.Unplace(put.over);
                plan.open.Remove(put.over);
            }
            w.MarkPlot(put.body.plot);
            plan.plots.Add(put.body.plot);
            sights.Add(put.body);
            laid++;
        }
        if (laid > 0) plan.gave.Add($"{laid} {type.name}{(laid > 1 ? "s" : "")} laid for the streets that saw no landmark: {before * 100f:0}% of them before, {sights.Share(v => !v.Any) * 100f:0}% after");
        return laid;
    }

    sealed class Seat
    {
        public CityPlot over;
        public CitySights.Body body;
        public float gain;
    }

    static Seat Best(CityWork w, BuildingType type, CitySights sights, List<CitySights.View> blind)
    {
        var read = blind.FindAll(v => v.spot != CitySights.Spot.Street);
        var streets = blind.FindAll(v => v.spot == CitySights.Spot.Street);
        int every = Mathf.Max(1, Mathf.CeilToInt(streets.Count / (float)BlindRead));
        for (int k = 0; k < streets.Count; k += every) read.Add(streets[k]);
        float Worth(CitySights.View v) => v.spot == CitySights.Spot.Street ? every : NodeWorth;
        var seats = Seats(w, type);
        foreach (var s in seats)
            foreach (var v in read)
                if (Glimpsed(sights, v, s.body)) s.gain += Worth(v);
        seats.Sort((a, b) => b.gain.CompareTo(a.gain));
        Seat best = null;
        bool bestNode = false;
        for (int k = 0; k < Mathf.Min(Finalists, seats.Count); k++)
        {
            var s = seats[k];
            s.body = CitySights.Landmark(s.body.plot);
            s.gain = 0f;
            bool node = false;
            foreach (var v in blind)
            {
                if (!sights.Sees(v.at, v.eye, s.body)) continue;
                s.gain += v.spot == CitySights.Spot.Street ? 1f : NodeWorth;
                node |= v.spot != CitySights.Spot.Street;
            }
            if (best != null && s.gain <= best.gain) continue;
            best = s;
            bestNode = node;
        }
        return best != null && (bestNode || best.gain >= LeastGain * sights.views.Count || blind.Count - best.gain <= BlindMost * sights.views.Count) ? best : null;
    }

    static bool Glimpsed(CitySights sights, CitySights.View v, CitySights.Body b)
    {
        float need = CitySights.Need((b.mid - v.at).magnitude);
        return b.top - b.foot >= need && sights.Clear(new Vector3(v.at.x, v.eye, v.at.y), new Vector3(b.mid.x, b.top - need, b.mid.y), b);
    }

    static List<Seat> Seats(CityWork w, BuildingType type)
    {
        var plan = w.plan;
        var seats = new List<Seat>();
        var taken = new HashSet<Vector2Int>();
        void Try(CityPlot p, CityPlot over)
        {
            var cell = new Vector2Int(Mathf.RoundToInt(p.Building.x / SpotApart), Mathf.RoundToInt(p.Building.y / SpotApart));
            if (taken.Contains(cell) || !Grounded(w, p) || over == null && !w.Fits(p) || !CityPlotRules.StandsClear(w, p) || type.noisy && plan.plots.Exists(q => q.standing == global::Standing.High && (q.at - p.at).magnitude < CityStandings.QuietApart)) return;
            Floored(w, p);
            taken.Add(cell);
            p.quarter = CityPlans.QuarterAt(plan, p.at)?.name;
            seats.Add(new Seat { over = over, body = CitySights.Laid(p) });
        }
        foreach (var o in plan.open)
            if (o.width + 0.01f >= type.width && o.depth + 0.01f >= type.depth) Try(new CityPlot { type = type, zone = type.zone, at = o.at, front = o.front, width = o.width, depth = o.depth, street = o.street, side = o.side }, o);
        foreach (var s in plan.streets)
        {
            if (s.kind == CityStreetKind.Bridge || s.kind == CityStreetKind.Stair) continue;
            float width = type.width + CityPlans.PlotGap, depth = type.depth + CityPlans.PlotGap;
            for (float t = SpotEvery * 0.5f; t < s.Length; t += SpotEvery)
            {
                var at = CityLines.Along(s.way, t, out var dir);
                foreach (int side in new[] { -1, 1 })
                {
                    var n = new Vector2(-dir.y, dir.x) * side;
                    Try(new CityPlot { type = type, zone = type.zone, at = at + n * (s.way.halfWidth + CityPlans.StreetClear + CityPlans.PlotGap + depth * 0.5f), front = -n, width = width, depth = depth, street = s, side = side }, null);
                }
            }
        }
        return seats;
    }

    public static bool Grounded(CityWork w, CityPlot p)
    {
        float lowest = float.MaxValue, highest = float.MinValue;
        foreach (var q in p.Points(CityPlans.Cell, true))
        {
            float h = w.shape.Height(q);
            lowest = Mathf.Min(lowest, h);
            highest = Mathf.Max(highest, h);
        }
        return highest - lowest <= CityPlans.BuildingMostRise && lowest >= (w.wet ? CityPlans.WetLowest : CityPlans.PlotLowest);
    }

    public static void Floored(CityWork w, CityPlot p)
    {
        p.floor = CityShore.Line(w.shape, w.plan);
        foreach (var q in p.Points(CityPlans.Cell, true)) p.floor = Mathf.Max(p.floor, w.shape.Height(q));
    }
}
