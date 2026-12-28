using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Step 3 of a fresh city (#1792): where each part of the city lies and in one line why, found on the land as read. First the few places the rest hang on (the quay, the ford, the market, the way inland, the great house, the works), each the best cell by its own reasons; then rough shapes grown outward from them by the walk it takes, dear over a stream, a steep bank and a ridge, so that the land's own edges end them.
public sealed class District
{
    public string kind, why;
    public Vector2 at;
    public float before, reach, apart, wants;
    public Color paint;
    public int cells;
}

public sealed class Districts
{
    public const string Quay = "quay", MarketPlace = "market", Core = "old core", Great = "great house", Works = "works", Poor = "poor rows", Upper = "upper town", Later = "new town", Gardens = "gardens";
    public const float MarketLeast = 92f, MarketMost = 180f, GreatLeast = 105f, GreatMost = 230f, CityReach = 330f, FordOff = 60f;

    public readonly LandRead read;
    public readonly List<District> all = new();
    public readonly int[] of;
    public readonly LandField fromQuay, fromMarket;
    public Vector2 quay, seaward, market, great, ford, inland, works, fields;
    public bool hasFord;

    public Districts(LandRead read)
    {
        this.read = read;
        var h = read.land.worn;
        quay = read.harbour.shore - read.harbour.seaward * 10f;
        seaward = read.harbour.seaward;
        fromQuay = Walk(quay);
        FieldsFound();
        FordFound();
        var fromFord = Walk(ford);
        var fromFields = Walk(fields);
        market = Best(p => InReach(fromQuay, quay, p, MarketLeast, MarketMost), p => fromQuay[p] + (hasFord ? fromFord[p] * 0.8f : 0f) + fromFields[p] * 0.8f + Level(p, 26f) * 60f + Flooded(p, 24f) * 200f + Mathf.Max(0f, 45f - read.toStream[p]) * 4f);
        fromMarket = Walk(market);
        great = Best(p => InReach(fromMarket, market, p, GreatLeast, GreatMost), p => -(Sees(p) * 2.2f + Mathf.Clamp(read.ridge[p], -2f, 8f) * 0.3f + Mathf.Clamp(read.Height(p) - read.Height(market), 0f, 22f) * 0.11f - Level(p, 24f) * 1.3f - fromMarket[p] * 0.004f - Flooded(p, 24f) * 5f));
        works = Best(p => InReach(fromMarket, market, p, 70f, 250f) && (p - great).magnitude > 110f, p => Downwind(p) * -1.3f + Mathf.Abs(read.toStream[p] - 14f) * 0.03f + (Downstream(p) ? 0f : 1.6f) + Level(p, 22f) * 1.2f + Flooded(p, 14f) * 2f + fromQuay[p] * 0.003f + Mathf.Max(0f, 55f - FreshLines.Off(p, quay, market)) * 0.06f);
        inland = Along(fields);
        Named();
        of = Grown();
    }

    public static float Easy(float grade) => 1f + grade * grade * 90f + Mathf.Max(0f, grade - 0.16f) * 30f;

    public float Cost(int a, int b, float step)
    {
        var h = read.land.worn;
        if (h.v[b] < 0.5f) return float.MaxValue;
        float grade = Mathf.Abs(h.v[b] - h.v[a]) / step;
        return step * (Easy(grade) + read.slope.v[b] * 1.5f + (read.toStream.v[b] < 2f ? 9f : 0f) + read.flood.v[b] * 0.6f);
    }

    public LandField Walk(Vector2 from) => read.land.worn.Walked(new[] { (read.land.worn.CellOf(from), 0f) }, Cost);

    static bool InReach(LandField far, Vector2 from, Vector2 p, float least, float most) => (p - from).magnitude is var d && d >= least && d <= most && far[p] <= most * 3f;

    Vector2 Best(System.Func<Vector2, bool> may, System.Func<Vector2, float> cost)
    {
        var h = read.land.worn;
        float least = float.MaxValue;
        var best = quay;
        for (int c = 0; c < h.v.Length; c++)
        {
            var p = h.At(c);
            if (h.v[c] < LandRead.WavesReach || (p - quay).magnitude > CityReach || !may(p)) continue;
            float s = cost(p);
            if (s >= least) continue;
            least = s;
            best = p;
        }
        return best;
    }

    float Level(Vector2 p, float round)
    {
        float low = float.MaxValue, high = float.MinValue;
        for (int k = 0; k < 12; k++)
        {
            float a = k * Mathf.PI / 6f, y = read.Height(p + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * round);
            (low, high) = (Mathf.Min(low, y), Mathf.Max(high, y));
        }
        return (high - low) / 6f;
    }

    float Flooded(Vector2 p, float round)
    {
        float wet = read.Dry(p) ? 0f : 1f;
        for (int k = 0; k < 8; k++)
        {
            float a = k * Mathf.PI / 4f;
            if (!read.Dry(p + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * round)) wet += 1f;
        }
        return wet / 9f;
    }

    public bool SeenFrom(Vector2 eye, Vector2 p, float up)
    {
        float from = Mathf.Max(0f, read.Height(eye)) + 1.6f, to = read.Height(p) + up, far = (p - eye).magnitude;
        for (float d = 8f; d < far - 12f; d += 8f)
            if (read.Height(Vector2.Lerp(eye, p, d / far)) > Mathf.Lerp(from, to, d / far)) return false;
        return true;
    }

    float Sees(Vector2 p) => (SeenFrom(market, p, 8f) ? 1f : 0f) + (SeenFrom(quay, p, 8f) ? 0.8f : 0f) + (SeenFrom(quay + seaward * 260f, p, 8f) ? 0.8f : 0f);

    float Downwind(Vector2 p) => Mathf.Clamp(Vector2.Dot(p - market, -read.land.weatherFrom) / 120f, -1f, 1f);

    bool Downstream(Vector2 p)
    {
        int at = read.streamAt[read.land.worn.CellOf(p)], by = read.streamAt[read.land.worn.CellOf(ford)];
        return at >= 0 && (by < 0 || at >> 16 == by >> 16 && (at & 65535) > (by & 65535) || read.Height(p) < read.Height(market) - 1f);
    }

    void FieldsFound()
    {
        var h = read.land.worn;
        var good = h.Like();
        for (int c = 0; c < h.v.Length; c++) good.v[c] = read.Builds(c) && read.slope.v[c] < 0.13f && h.v[c] < 40f ? 1f : 0f;
        good = good.Blurred(60f);
        float most = float.MinValue;
        for (int c = 0; c < h.v.Length; c++)
        {
            var p = h.At(c);
            float d = (p - quay).magnitude;
            if (d < 260f || d > 560f || fromQuay.v[c] > 1500f) continue;
            float s = good.v[c] - fromQuay.v[c] / 1600f;
            if (s <= most) continue;
            most = s;
            fields = p;
        }
    }

    void FordFound()
    {
        float least = float.MaxValue;
        ford = quay;
        for (int s = 0; s < read.land.streams.all.Count; s++)
        {
            var b = read.land.streams.all[s];
            if (b.many * 2f < 260f) continue;
            for (int k = b.many / 5; k < b.many - 20; k += 2)
            {
                var at = read.land.Station(b, k);
                float far = (at - quay).magnitude;
                if (far < FordOff || far > 230f) continue;
                Vector2 way = (read.land.Station(b, k + 2) - read.land.Station(b, k - 2)).normalized, side = new(way.y, -way.x);
                float banks = Mathf.Abs(read.Height(at + side * 14f) - read.Height(at - side * 14f)) + Mathf.Max(read.Height(at + side * 14f), read.Height(at - side * 14f)) - FreshLand.Bed(b, k);
                float cost = banks * 14f + far + FreshLand.Half(b, k) * 6f;
                if (cost >= least) continue;
                least = cost;
                ford = at;
                hasFord = true;
            }
        }
    }

    Vector2 Along(Vector2 to)
    {
        var came = new int[read.land.worn.v.Length];
        read.land.worn.Walked(new[] { (read.land.worn.CellOf(market), 0f) }, Cost, came);
        var way = new List<int>();
        int end = read.land.worn.CellOf(to), start = read.land.worn.CellOf(market);
        for (int c = end; c != start && way.Count < 4000; c = came[c]) way.Add(c);
        way.Reverse();
        float gone = 0f, want = 175f;
        for (int k = 1; k < way.Count; k++)
        {
            gone += (read.land.worn.At(way[k]) - read.land.worn.At(way[k - 1])).magnitude;
            if (gone >= want) return read.land.worn.At(way[k]);
        }
        return to;
    }

    void Named()
    {
        var o = read.harbour;
        float rise = read.Height(great) - read.Height(market);
        void Add(string kind, Vector2 at, float before, float reach, float apart, float wants, Color paint, string why) => all.Add(new District { kind = kind, at = at, before = before, reach = reach, apart = apart, wants = wants, paint = paint, why = why });
        Add(Quay, quay, 0f, 46f, 0f, 3600f, new Color(0.36f, 0.55f, 0.72f), $"ships' water {Mathf.RoundToInt(o.deepOff)} m off the shore, {Mathf.RoundToInt(o.sheltered * 100f)} in 100 of the open sea shut out, the best of the whole shore");
        Add(MarketPlace, market, 0f, 44f, 0f, 3400f, new Color(0.93f, 0.72f, 0.3f), hasFord ? $"where the way up from the quay, the ford and the way inland come together, {Mathf.RoundToInt(read.Height(market))} m over the sea" : "where the way up from the quay and the way inland come together");
        Add(Core, Vector2.Lerp(quay, market, 0.55f), 6f, 82f, 0f, 11000f, new Color(0.8f, 0.45f, 0.35f), "the first houses, between the landing and the market, on dry ground over the flood");
        Add(Great, great, 0f, 40f, 0f, 3400f, new Color(0.62f, 0.4f, 0.68f), $"{Mathf.RoundToInt(rise)} m over the market, seen from {(SeenFrom(market, great, 8f) ? "the market" : "the ways up")}{(SeenFrom(quay, great, 8f) ? ", the quay" : "")}{(SeenFrom(quay + seaward * 260f, great, 8f) ? " and ships coming in" : "")}");
        Add(Works, works, 0f, 62f, 2f, 6500f, new Color(0.5f, 0.42f, 0.36f), $"by the stream {(Downstream(works) ? "below" : "beside")} the market's water and {(Downwind(works) > 0.1f ? "downwind of it" : "as far out of its wind as the stream allows")}: smiths, tanners, dyers");
        var poor = Toward(works, quay, 62f);
        Add(Poor, poor, 14f, 78f, 1f, 6000f, new Color(0.62f, 0.58f, 0.48f), "beside the works and the wet ground, where the work is and nobody else would build");
        var up = Upwards();
        Add(Upper, up, 10f, 84f, 3f, 10000f, new Color(0.78f, 0.6f, 0.66f), $"below the great house, {(read.shelter[up] > 0.3f ? "in the lee of the hill" : "in clean air upwind of the works")}, with the view");
        Add(Later, inland, 22f, 92f, 3f, 15000f, new Color(0.7f, 0.68f, 0.42f), "grown later beside the way inland, when the core was full");
        Add(Gardens, Garden(), 18f, 90f, 0f, 6500f, new Color(0.45f, 0.7f, 0.35f), $"the levelest soil near the market, {(read.toStream[Garden()] < 60f ? "with the stream beside it" : "rain fed")}, too good to build on");
    }

    static Vector2 Toward(Vector2 a, Vector2 b, float far) => a + (b - a).normalized * Mathf.Min(far, (b - a).magnitude * 0.6f);

    Vector2 Upwards() => Best(p => InReach(fromMarket, market, p, 60f, 190f) && (p - great).magnitude is > 52f and < 130f && (p - works).magnitude > 110f, p => Level(p, 28f) * 1.2f - Mathf.Clamp(Vector2.Dot(p - market, read.land.weatherFrom) / 120f, -1f, 1f) + Flooded(p, 20f) * 4f + fromMarket[p] * 0.006f);

    Vector2 Garden() => Best(p => InReach(fromMarket, market, p, 70f, 230f) && (p - works).magnitude > 80f, p => Level(p, 30f) * 1.5f + Mathf.Abs(read.toStream[p] - 26f) * 0.02f - Flooded(p, 20f) * 0.8f + fromMarket[p] * 0.002f);

    int[] Grown()
    {
        var h = read.land.worn;
        var owner = new int[h.v.Length];
        System.Array.Fill(owner, -1);
        float Dear(int a, int b, float step)
        {
            if (h.v[b] < 0.8f) return float.MaxValue;
            return step * (1f + read.slope.v[b] * 3f + (read.toStream.v[b] < 3f ? 9f : 0f) + (read.slope.v[b] > LandRead.Steep ? 4f : 0f) + Mathf.Abs(h.v[b] - h.v[a]) / step * 4f);
        }
        var asks = new List<(float own, int d, int c)>();
        for (int d = 0; d < all.Count; d++)
        {
            var one = all[d];
            var far = h.Walked(new[] { (h.CellOf(one.at), 0f) }, Dear, null, one.reach * 4f);
            for (int c = 0; c < owner.Length; c++)
                if (far.v[c] < float.MaxValue && (one.kind == Gardens ? read.slope.v[c] < 0.16f : one.kind is Quay or Works || read.flood.v[c] < 0.5f)) asks.Add((far.v[c] / one.reach + one.before / 100f, d, c));
        }
        asks.Sort((a, b) => a.own != b.own ? a.own.CompareTo(b.own) : a.d != b.d ? a.d.CompareTo(b.d) : a.c.CompareTo(b.c));
        foreach (var (_, d, c) in asks)
        {
            if (owner[c] >= 0 || all[d].cells * h.cell * h.cell >= all[d].wants) continue;
            owner[c] = d;
            all[d].cells++;
        }
        return owner;
    }

    public District At(Vector2 p) => of[read.land.worn.CellOf(p)] is var d && d >= 0 && read.land.worn.Holds(p) ? all[d] : null;

    public District Kind(string kind) => all.First(d => d.kind == kind);
}
