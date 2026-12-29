// Where the pictures of what the water left are taken from (#1819), found from the land itself so that no view is picked by hand: `fan` below a valley's mouth looking up it, `delta` from a boat before the mouth with most before it, `mouth` the same from 60 m over the water, `reach` in a stream's bed below its thickest boulders, `flat` on the widest open mud, `bar` on the widest gravel bar in the sea; a number after it takes the next such place. `above` looks down on the island from a hill's height over the sea.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

public sealed class DirtPlaces
{
    const float Up = 1.7f, Boat = 2.4f;

    readonly IslandShape shape;
    readonly StreamBeds beds;
    readonly Vector2 from;

    public DirtPlaces(IslandShape shape, StreamBeds beds)
    {
        (this.shape, this.beds) = (shape, beds);
        from = new Vector2(-(beds.ages.wide / 2), -(beds.ages.wide / 2)) * (beds.ages.cell / 256f);
    }

    Vector2 At(StreamBed s, int k) => from + new Vector2(s.x[Mathf.Clamp(k, 0, s.many - 1)], s.y[Mathf.Clamp(k, 0, s.many - 1)]) / 256f;

    Vector2 Way(StreamBed s, int k) => (At(s, k + 5) - At(s, k - 5)).normalized;

    Vector3 On(Vector2 p, float up) => new(p.x, Mathf.Max(0f, shape.Height(p)) + up, p.y);

    float Round(Vector2 at, float reach, Func<Vector2, float> of)
    {
        float sum = 0f;
        for (int k = 0; k < 49; k++) sum += of(at + new Vector2(k % 7 - 3, k / 7 - 3) * (reach / 3f));
        return sum / 49f;
    }

    bool New(Vector2 p)
    {
        var at = (p - from) / (beds.ages.cell / 256f);
        int c = Mathf.RoundToInt(at.y) * beds.ages.wide + Mathf.RoundToInt(at.x);
        return c >= 0 && c < beds.ages.start.Length && beds.ages.start[c] <= 0 && shape.Height(p) > 0.05f;
    }

    static List<T> Apart<T>(IEnumerable<T> all, Func<T, Vector2> at, float off, int many)
    {
        var kept = new List<T>();
        foreach (var one in all)
            if (kept.Count < many && kept.TrueForAll(k => (at(k) - at(one)).magnitude > off)) kept.Add(one);
        return kept;
    }

    public (Vector3, Vector3) Eye(string name)
    {
        if (name.Contains('>'))
        {
            var v = name.Split('>').Select(s => s.Split(':').Select(x => float.Parse(x, CultureInfo.InvariantCulture)).ToArray()).ToArray();
            return (On(new Vector2(v[0][0], v[0][1]), v[0][2]), On(new Vector2(v[1][0], v[1][1]), v[1][2]));
        }
        string what = name.TrimEnd('0', '1', '2', '3', '4', '5', '6', '7', '8', '9');
        int nth = name.Length > what.Length ? int.Parse(name.Substring(what.Length)) - 1 : 0;
        var left = shape.Left;
        var stations = beds.all.SelectMany(s => Enumerable.Range(0, s.many / 4).Select(k => (s, k: k * 4))).ToList();
        if (what == "above") return (new Vector3(-150f, 420f, -1250f + nth * 300f), new Vector3(0f, 0f, -60f));
        if (what is "delta" or "mouth")
        {
            var (s, k) = Apart(stations.Where(t => t.s.into < 0 && t.k >= t.s.many - 5).OrderByDescending(t => Round(At(t.s, t.k) + Way(t.s, t.k) * 40f, 45f, p => New(p) ? 1f : 0f)), t => At(t.s, t.k), 90f, nth + 1).Last();
            Vector2 mouth = At(s, s.many - 1), out1 = -(new Vector2(shape.Height(mouth + Vector2.right * 25f) - shape.Height(mouth - Vector2.right * 25f), shape.Height(mouth + Vector2.up * 25f) - shape.Height(mouth - Vector2.up * 25f))).normalized, aside = new(out1.y, -out1.x);
            if (what == "mouth") return (On(mouth + out1 * 170f + aside * 60f, 60f), On(mouth + out1 * 25f, 0f));
            var bars = Enumerable.Range(0, 41 * 41).Select(n => mouth + new Vector2(n % 41 - 20, n / 41 - 20) * 4f).Where(New).DefaultIfEmpty(mouth).ToList();
            var middle = new Vector2(bars.Average(b => b.x), bars.Average(b => b.y));
            var boat = middle + out1 * 52f + aside * 30f;
            return (new Vector3(boat.x, Boat, boat.y), On(middle - out1 * 20f, 2f));
        }
        if (what == "reach")
        {
            var (s, k) = Apart(stations.Where(t => t.k > 14 && t.k < t.s.many - 14).OrderByDescending(t => left?.stones.Sum(b => (new Vector2(b.x, b.y) - At(t.s, t.k)).magnitude < 14f ? b.z : 0f) ?? 0f), t => At(t.s, t.k), 60f, nth + 1).Last();
            return (On(At(s, k + 9), Up + 0.2f), On(At(s, k - 4), 0.6f));
        }
        if (what is "flat" or "bar")
        {
            float Open(Vector2 p)
            {
                float sand = 0f;
                left.Painted(p, shape.Height(p) > 0f ? MadeLook.Low : MadeLook.Sea, new Color(0.1f, 0.2f, 0.05f, 2f), Color.black, Color.black, ref sand, out var kinds);
                return shape.Height(p) < (what == "bar" ? 0.05f : -0.1f) ? 0f : what == "bar" ? New(p) ? Mathf.Min(1f, kinds.x) : 0f : New(p) ? kinds.y : 0f;
            }
            var c = Apart(Enumerable.Range(0, left.wide * left.wide / 9).Select(n => from + new Vector2(n % (left.wide / 3), n / (left.wide / 3)) * (left.cell * 3f)).Where(p => Open(p) > (what == "bar" ? 0.5f : 0.2f)).OrderByDescending(p => Round(p, 13f, Open)), p => p, 60f, nth + 1).Last();
            var on1 = Enumerable.Range(0, 24).Select(k => new Vector2(Mathf.Cos(k * Mathf.PI / 12f), Mathf.Sin(k * Mathf.PI / 12f))).OrderByDescending(d => Mathf.Min(shape.Height(c + d * 220f), 60f) * 0.01f + Open(c + d * 6f) + Open(c + d * 11f) + Open(c - d * 7f)).First();
            return (On(c - on1 * 7f, Up), On(c + on1 * 9f, 0.2f));
        }
        var (fs, fk) = Apart(stations.Where(t => t.s.into < 0 && t.k > 40 && t.k < t.s.many - 22).OrderByDescending(t => Round(At(t.s, t.k), 32f, p => left != null ? left.At(p).gravel + left.At(p).boulders : 0f) * Mathf.Sqrt(t.s.many)), t => At(t.s, t.k), 90f, nth + 1).Last();
        Vector2 on = Way(fs, fk), side = new(on.y, -on.x);
        return (On(At(fs, fk) + on * 62f + side * 16f, Up + 1.2f), On(At(fs, fk) - on * 40f, 5f));
    }
}
