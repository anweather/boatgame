using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The places on a great city's streets that a standing measurement is given besides its own (-city-stand-shots <folder>: a picture at each, CityStandMeasured): its market from two sides, its main street, side streets, back lanes, where a lane meets a street, its other squares, the square by the shore from within and from above, the market from a roof, and a house and a cottage near the market and on the steepest ground, at a grown person's eyes; the same places by the same rules as the streets' test bench has them (tools/ashore-bench/Laid/CityLaid.cs).
public static class CityStreetEyes
{
    public const float Up = 1.65f, Down = 0.75f, Ahead = 12f, RoofUp = 13f, ShoreUp = 24f, HouseOff = 5f, HouseLook = 2.2f, AtTheDoor = 1.2f;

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

    public static CityArea ShoreSquare(CityPlan p) => p.areas.Where(CityPlaces.IsPlace).OrderBy(a => (a.at - p.quay).magnitude).First();

    public static CityArea HahoStone(CityPlan p) => p.areas.FirstOrDefault(a => a.name != null && a.name.Contains("Haho")) ?? p.areas.Where(CityPlaces.IsPlace).OrderBy(a => a.radius).First();

    public static IEnumerable<Place> Squares(CityPlan p, SquaresLaid lived)
    {
        var haho = HahoStone(p);
        Vector2 toMarket = (p.market - haho.at).normalized, aside = new(toMarket.y, -toMarket.x);
        yield return new Place("haho", haho.at + toMarket * (haho.radius - 1f), haho.at, Up, 1.2f);
        yield return new Place("haho-across", haho.at - (toMarket + aside).normalized * (haho.radius - 1f), haho.at, Up, 1.2f);
        if (lived == null) yield break;
        foreach (var (name, about) in new[] { ("market", p.market), ("haho", haho.at) })
        {
            var square = lived.squares.OrderBy(q => (q.laid.site.at - about).magnitude).First().laid;
            foreach (var t in square.things.Where(t => t.kind == SquareKind.Fountain || t.kind == SquareKind.WallFountain).Take(1))
            {
                var off = t.kind == SquareKind.WallFountain ? t.on.front : (t.on.mid - about).sqrMagnitude > 4f ? (about - t.on.mid).normalized : (p.quay - about).normalized;
                yield return new Place(name + " fountain", t.on.mid + off * 6.5f, t.on.mid, Up, 1f);
                yield return new Place(name + " water", t.on.mid + off * 2.6f, t.on.mid, Up, 0.6f);
            }
            foreach (var t in square.things.Where(t => t.kind == SquareKind.ClothStall).OrderBy(t => (t.on.mid - about).magnitude).Take(1))
                yield return new Place(name + " stalls", t.on.mid + t.on.front * 4.5f + t.on.Side * 3.5f, t.on.mid, Up, 1.2f);
            foreach (var t in square.things.Where(t => t.kind == SquareKind.Kiosk).OrderBy(t => (t.on.mid - about).magnitude).Take(1))
                yield return new Place(name + " kiosk", t.on.mid + t.on.front * 5f + t.on.Side * 2f, t.on.mid, Up, 1.4f);
            foreach (var t in square.things.Where(t => t.kind == SquareKind.Row && t.word == "walk").Skip(1).Take(1))
            {
                var under = t.on.mid + t.on.front * (t.on.deep * 0.5f - 1.2f);
                yield return new Place(name + " under the walk", under, under + t.on.Side * Ahead, Up, 1.5f);
            }
        }
    }

    public static List<Place> Of(CityPlan p, System.Func<Vector2, float> ground)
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
        var shore = ShoreSquare(p);
        Vector2 inland = (p.market - p.quay).normalized, within = inland * (shore.radius - 2f), over = inland * (shore.radius + 16f);
        places.Add(new Place("shore-to-the-sea", shore.at + within, shore.at - inland * shore.radius));
        places.Add(new Place("shore-to-the-city", shore.at - within, shore.at + inland * shore.radius));
        places.Add(new Place("hill-from-the-shore", shore.at + inland * (shore.radius * 0.35f), shore.at + inland * (shore.radius + 60f), Up, 4f));
        places.Add(new Place("hill-from-the-shore-aside", shore.at + new Vector2(inland.y, -inland.x) * (shore.radius * 0.5f), shore.at + inland * (shore.radius + 60f), 3f, 4f));
        places.Add(new Place("shore-from-above", shore.at - over, shore.at, ShoreUp, 0f));
        places.Add(new Place("shore-from-the-side", shore.at + new Vector2(inland.y, -inland.x) * (shore.radius + 16f), shore.at, ShoreUp, 0f));
        places.Add(new Place("roof", p.market + (p.market - p.quay).normalized * (p.marketRadius + 8f), p.market, RoofUp, 0f));
        float Slope(CityPlot h) => Mathf.Abs(ground(h.Building + h.Side * h.BuildingWidth * 0.5f) - ground(h.Building - h.Side * h.BuildingWidth * 0.5f));
        void House(string name, CityPlot h)
        {
            Vector2 door = h.Building + h.front * (h.BuildingDepth * 0.5f), corner = door + h.Side * (h.BuildingWidth * 0.5f);
            places.Add(new Place(name + " front", door + h.front * HouseOff, door, Up, HouseLook));
            places.Add(new Place(name + " corner", corner + (h.front + h.Side).normalized * HouseOff, corner, Up, Down));
            places.Add(new Place(name + " door", door + h.front * AtTheDoor, door - h.front * 3f, Up, 1.2f));
        }
        foreach (var (kind, name) in new[] { ("flint house", "house"), ("lean-to cottage", "cottage") })
        {
            var all = p.plots.Where(h => h.type.kit == kind).ToList();
            if (all.Count == 0) continue;
            House(name, all.OrderBy(h => (h.at - p.market).magnitude).First());
            House(name + " steep", all.OrderByDescending(Slope).First());
        }
        if (p.plots.All(h => h.type.kit != "flint house"))
            foreach (var h in p.plots.Where(h => h.type.kit != null && h.type.kit.Length > 0).GroupBy(h => h.type.kit).OrderByDescending(g => g.Count()).Take(4).Select(g => g.OrderBy(h => (h.at - p.market).magnitude).First()))
            {
                Vector2 door = h.Building + h.front * (h.BuildingDepth * 0.5f), corner = door + h.Side * (h.BuildingWidth * 0.5f);
                places.Add(new Place("kind " + h.type.kit, corner + (h.front * 1.6f + h.Side).normalized * 9f, h.Building, Up, 3f));
            }
        return places;
    }
}
