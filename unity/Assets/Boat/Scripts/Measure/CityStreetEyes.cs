using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The places on a great city's streets that a standing measurement is given besides its own (-city-stand-shots <folder>: a picture at each, CityStandMeasured): its market from two sides, its main street, side streets, back lanes, where a lane meets a street, its other squares, the square by the shore from within and from above, and the market from a roof, at a grown person's eyes; the same places by the same rules as the streets' test bench has them (tools/ashore-bench/Laid/CityLaid.cs).
public static class CityStreetEyes
{
    public const float Up = 1.65f, Down = 0.75f, Ahead = 12f, RoofUp = 13f, ShoreUp = 24f;

    public readonly struct Place
    {
        public readonly string name;
        public readonly Vector2 eye, at;
        public readonly float up, down;

        public Place(string name, Vector2 eye, Vector2 at, float up = Up, float down = Down)
        {
            this.name = name;
            this.eye = eye;
            this.at = at;
            this.up = up;
            this.down = down;
        }
    }

    public static Vector2 On(CityStreet s, float share, out Vector2 way)
    {
        float want = s.Length * share, gone = 0f;
        var pts = s.way.points;
        for (int k = 1; k < pts.Count; k++)
        {
            Vector2 a = new(pts[k - 1].x, pts[k - 1].z), b = new(pts[k].x, pts[k].z);
            float len = (b - a).magnitude;
            if (gone + len >= want || k == pts.Count - 1)
            {
                way = (b - a).normalized;
                return Vector2.Lerp(a, b, Mathf.Clamp01((want - gone) / Mathf.Max(len, 1e-4f)));
            }
            gone += len;
        }
        way = Vector2.up;
        return new Vector2(pts[0].x, pts[0].z);
    }

    public static List<Place> Of(CityPlan p)
    {
        var places = new List<Place>();
        float Off(CityStreet s) => (On(s, 0.5f, out _) - p.market).magnitude;
        void Along(string name, IEnumerable<CityStreet> of, params int[] which)
        {
            var all = of.OrderBy(Off).ToList();
            foreach (int n in which)
            {
                if (n >= all.Count) continue;
                var at = On(all[n], 0.3f, out var way);
                places.Add(new Place(name + n, at, at + way * Ahead));
            }
        }
        foreach (int n in new[] { 1, 4 })
            places.Add(new Place("market" + n, p.market + new Vector2(Mathf.Sin(n * 1.05f), Mathf.Cos(n * 1.05f)) * (p.marketRadius - 3f), p.market));
        Along("main", p.streets.Where(s => s.main && s.Length > 40f), 0);
        Along("side", p.streets.Where(s => !StreetUpkeep.Lane(s) && s.rank == RoadRank.Minor && s.Length > 40f), 2, 5);
        Along("lane", p.streets.Where(s => StreetUpkeep.Lane(s) && s.Length > 30f && Off(s) > 120f), 3, 16);
        foreach (var square in p.areas.Where(CityPlaces.IsPlace).OrderByDescending(a => a.radius).Skip(1).Take(2))
            places.Add(new Place("square" + places.Count, square.at + (p.market - square.at).normalized * (square.radius - 1.5f), square.at));
        var shore = p.areas.Where(CityPlaces.IsPlace).OrderBy(a => (a.at - p.quay).magnitude).First();
        Vector2 inland = (p.market - p.quay).normalized, within = inland * (shore.radius - 2f), over = inland * (shore.radius + 16f);
        places.Add(new Place("shore-to-the-sea", shore.at + within, shore.at - inland * shore.radius));
        places.Add(new Place("shore-to-the-city", shore.at - within, shore.at + inland * shore.radius));
        places.Add(new Place("shore-from-above", shore.at - over, shore.at, ShoreUp, 0f));
        places.Add(new Place("shore-from-the-side", shore.at + new Vector2(inland.y, -inland.x) * (shore.radius + 16f), shore.at, ShoreUp, 0f));
        places.Add(new Place("roof", p.market + (p.market - p.quay).normalized * (p.marketRadius + 8f), p.market, RoofUp, 0f));
        return places;
    }
}
