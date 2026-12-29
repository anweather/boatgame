// What the game would hand the graphics card of a city of hulks (#1794), counted without drawing it: each ship a group of its own, for each rides by itself, whole to 60 m and in her large parts past it, her rooms only from within 14 m; what lies between the ships whole to 90 m; only what is in the picture. Asked at the bench's eyes and at a place every 8 m of every way, twelve ways round.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public sealed class HulkWeighed
{
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    sealed class Part
    {
        public string name;
        public Vector3 lo, hi, middle;
        public int rooms, whole, plain;
        public float wholeTo;

        public int At(Vector3 eye)
        {
            float away = (middle - eye).magnitude;
            return away < HulkScene.RoomsTo && rooms > 0 ? rooms : away < wholeTo ? whole : plain;
        }
    }

    readonly Part[] parts;
    readonly HulkCity city;
    readonly Vector3 light;

    public HulkWeighed(HulkCity city, List<HulkScene.Thing> things, List<HulkPerson> folk, Vector3 light)
    {
        this.city = city;
        this.light = light;
        var laid = new Part[things.Count];
        Parallel.For(0, things.Count, new ParallelOptions { MaxDegreeOfParallelism = 4 }, k =>
        {
            var t = things[k];
            var whole = t.Meshed(true, false);
            Vector3 lo = Vector3.one * float.MaxValue, hi = Vector3.one * float.MinValue;
            foreach (var skin in whole.skins)
                foreach (var v in skin.vertices) (lo, hi) = (Vector3.Min(lo, v), Vector3.Max(hi, v));
            laid[k] = new Part { name = t.ship ? "ships" : t.kind.StartsWith("a raft") ? "rafts" : "things", lo = lo, hi = hi, middle = (lo + hi) * 0.5f, whole = whole.Triangles, plain = t.Meshed(false, false).Triangles, rooms = t.ship ? t.Meshed(true, true).Triangles : 0, wholeTo = t.ship ? HulkScene.WholeTo : HulkScene.ThingsTo };
        });
        int near = PeopleShapes.Figure(PeopleShapes.Frame.Stand, 0f, false, "counted").triangles.Sum(p => p.Value.Count) / 3, far = PeopleShapes.Far("counted far").triangles.Sum(p => p.Value.Count) / 3;
        parts = laid.Concat(folk.Select(o => city.World(o.at)).Select(at => new Part { name = "people", lo = at - new Vector3(0.3f, 0f, 0.3f), hi = at + new Vector3(0.3f, 1.8f, 0.3f), middle = at, whole = near, plain = far, wholeTo = SmallLevels.PeopleWholeTo })).ToArray();
    }

    Dictionary<string, long> From(Vector3 eye, Vector3 ahead)
    {
        var frame = new SeenFrame(eye, ahead, Vector3.up, CityWeighed.Fov, CityWeighed.Aspect, light);
        var sum = new Dictionary<string, long>();
        foreach (var p in parts)
            if (frame.Pictures(p.lo, p.hi)) sum[p.name] = sum.GetValueOrDefault(p.name) + p.At(eye);
        return sum;
    }

    static string Told(Dictionary<string, long> of) => string.Join(", ", of.OrderByDescending(p => p.Value).Select(p => string.Format(Inv, "{0} {1:0.0}", p.Key, p.Value / 1000f)));

    public string Said(IEnumerable<(string name, Vector3 eye, Vector3 at)> eyes)
    {
        var lines = eyes.Select(e => (e.name, of: From(e.eye, e.at - e.eye))).Select(e => string.Format(Inv, "weighed as the game draws it, {0}: {1:0.0} thousand: {2}", e.name, e.of.Values.Sum() / 1000f, Told(e.of))).ToList();
        (long most, string where, Dictionary<string, long> of) worst = (-1, "", new());
        int places = 0;
        foreach (var w in city.Plan.ways.Where(w => w.kind != HulkWayKind.Door && w.kind != HulkWayKind.Bridge))
            for (float s = 0f; s <= HulkLanding.LengthOf(w.line); s += CityWeighed.EveryMetres, places++)
            {
                var p = HulkLanding.Along(w.line, s, out _);
                var eye = city.World(new Vector3(p.x, HulkLandingWorks.Level(w, s) + CityWeighed.EyesUp, p.y));
                for (int k = 0; k < CityWeighed.Ways; k++)
                {
                    var of = From(eye, Quaternion.Euler(0f, k * 360f / CityWeighed.Ways, 0f) * Vector3.forward);
                    if (of.Values.Sum() > worst.most) worst = (of.Values.Sum(), $"{w.name}, looking {k * 360 / CityWeighed.Ways} degrees", of);
                }
            }
        lines.Add(string.Format(Inv, "weighed as the game draws it, worst of {0} street places: {1:0.0} thousand: {2} (at {3})", places, worst.most / 1000f, Told(worst.of), worst.where));
        return string.Join("\n", lines);
    }
}
