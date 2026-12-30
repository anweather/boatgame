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
    public static readonly string[] Kinds = { Quay, MarketPlace, Core, Great, Works, Poor, Upper, Later, Gardens };
    public const float CityReach = 330f, FordOff = 60f, UpTheFace = 0.7f, InTheFace = 0.8f, NearItsReason = 45f, OffAnOldTree = 4f, InItsWay = 60f, GoodSoil = 0.8f, OffTheFields = 135f;

    public CityRecipe Recipe => read.Recipe;
    public readonly LandRead read;
    public readonly List<District> all = new();
    public readonly int[] of;
    public readonly LandField fromQuay;
    public LandField fromMarket;
    public Vector2 quay, seaward, market, great, ford, inland, works, fields, thing, joins;
    public bool hasFord;
    public GreatWhale whale;
    public readonly GreatCap queen;
    public readonly GirthRows body;

    public Districts(LandRead read)
    {
        this.read = read;
        var h = read.land.worn;
        quay = read.harbour.shore - read.harbour.seaward * 10f;
        seaward = read.harbour.seaward;
        fromQuay = Walk(quay);
        if (read.town != null)
        {
            AsATown(read.town);
            Named();
            of = Grown();
            return;
        }
        FieldsFound(new FieldsWanted());
        FordFound();
        var fromFord = Walk(ford);
        var fromFields = Walk(fields);
        var (m, g) = (Recipe.market, Recipe.great);
        market = Best(p => InReach(fromQuay, quay, p, m.least, m.most), p => fromQuay[p] + (hasFord ? fromFord[p] * 0.8f : 0f) + fromFields[p] * 0.8f + Level(p, 26f) * m.level + Flooded(p, 24f) * m.dry + (m.water > 0f ? Mathf.Abs(read.toStream[p] - m.radius - 3f) * m.water : Mathf.Max(0f, 45f - read.toStream[p]) * 4f) + StemRows.AsAMarket(read, p, m.radius));
        fromMarket = WalkedFromMarket();
        bool MayBeGreat(Vector2 p) => InReach(fromMarket, market, p, g.least, g.most);
        float AsTheGreat(Vector2 p) => -(Sees(p) * g.seen + Mathf.Clamp(read.ridge[p], -2f, 8f) * g.ridge + Mathf.Clamp(read.Height(p) - read.Height(market), 0f, g.heightMost) * g.height - Level(p, 24f) * g.level - fromMarket[p] * g.near - Flooded(p, 24f) * 5f);
        queen = StemRows.TheQueen(this, MayBeGreat, AsTheGreat);
        great = queen != null ? queen.At + (market - queen.At).normalized * (g.wide * 0.5f + StemRows.BeforeHer + g.radius) : Best(MayBeGreat, AsTheGreat);
        if (queen != null) read.caps.RemoveAll(c => (c.At - queen.At).magnitude < StemRows.HerGround || StemRows.HidesHer(quay, queen, c));
        works = Best(p => InReach(fromMarket, market, p, 70f, 250f) && (p - great).magnitude > 110f, p => Downwind(p) * -1.3f + Mathf.Abs(read.toStream[p] - 14f) * 0.03f + (Downstream(p) ? 0f : 1.6f) + Level(p, 22f) * 1.2f + Flooded(p, 14f) * 2f + fromQuay[p] * 0.003f + Mathf.Max(0f, 55f - FreshLines.Off(p, quay, market)) * 0.06f - read.living.WorksWorth(p));
        if (DikeGrid.Of(Recipe))
        {
            DikeGrid.Moved(this);
            fromMarket = WalkedFromMarket();
        }
        whale = RibRows.Main(read.land, quay);
        if (whale != null)
        {
            market = whale.At(GreatWhale.WidestAt);
            great = whale.At(1f) + whale.Way(1f) * (g.radius + RibRows.HeadOff);
            fromMarket = WalkedFromMarket();
        }
        body = GirthRows.Of(this);
        if (body != null)
        {
            (market, great, fields) = (body.Market, body.Brow, body.Meadow);
            works = body.TheWetFlank();
            fromMarket = WalkedFromMarket();
        }
        if (read.living.FieldsHigh is { } high) FieldsFound(high);
        inland = Along(fields);
        cameFromMarket = null;
        Named();
        of = Grown();
    }

    void AsATown(TownSite site)
    {
        (thing, joins, fields) = (site.thing, site.joins, site.beyond);
        FordFound();
        market = Best(p => (p - site.at).magnitude < NearItsReason, p => (p - site.at).magnitude * 0.08f + Level(p, 16f) * 1.5f + Flooded(p, 16f) * 30f);
        fromMarket = Walk(market);
        var g = Recipe.great;
        great = Best(p => InReach(fromMarket, market, p, g.least, g.most), p => -(Sees(p) * g.seen + Mathf.Clamp(read.Height(p) - read.Height(market), 0f, g.heightMost) * g.height - Level(p, 18f) * g.level - fromMarket[p] * g.near - Flooded(p, 18f) * 5f));
        works = Best(p => InReach(fromMarket, market, p, 26f, 90f) && (p - great).magnitude > 36f, p => (p - thing).magnitude * 0.05f + Level(p, 16f) * 1.2f + Flooded(p, 12f) * 4f);
        inland = Best(p => InReach(fromMarket, market, p, 40f, 100f) && (p - great).magnitude > 40f && (p - works).magnitude > 40f, p => (p - fields).magnitude * 0.04f + Level(p, 20f) * 1.5f + Flooded(p, 14f) * 4f);
    }

    public float Easy(float grade) => 1f + grade * grade * Recipe.climb.minds + Mathf.Max(0f, grade - Recipe.climb.steepFrom) * Recipe.climb.steepMinds;

    public float Cost(int a, int b, float step)
    {
        float[] h = read.land.worn.v;
        float at = h[b];
        if (at < 0.5f) return float.MaxValue;
        float grade = Mathf.Abs(at - h[a]) / step;
        return step * (Easy(grade) + read.slope.v[b] * 1.5f + (read.toStream.v[b] < 2f ? 9f : 0f) + read.flood.v[b] * 0.6f);
    }

    public LandField Walk(Vector2 from) => read.land.worn.Walked(new[] { (read.land.worn.CellOf(from), 0f) }, Cost);

    int[] cameFromMarket;

    LandField WalkedFromMarket()
    {
        cameFromMarket = new int[read.land.worn.v.Length];
        return read.land.worn.Walked(new[] { (read.land.worn.CellOf(market), 0f) }, Cost, cameFromMarket);
    }

    static bool InReach(LandField far, Vector2 from, Vector2 p, float least, float most) => (p - from).magnitude is var d && d >= least && d <= most && far[p] <= most * 3f;

    Vector2 Best(System.Func<Vector2, bool> may, System.Func<Vector2, float> cost)
    {
        var h = read.land.worn;
        float least = float.MaxValue;
        var best = quay;
        for (int c = 0; c < h.v.Length; c++)
        {
            var p = h.At(c);
            if (h.v[c] < read.WavesReach || (p - quay).magnitude > CityReach || !may(p)) continue;
            float s = cost(p) + (read.living.OnRoots(p, OffAnOldTree) ? InItsWay : 0f);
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

    public bool SeenByShips(Vector2 p) => SeenFrom(quay + seaward * 260f, p, 5f);

    float Sees(Vector2 p) => (SeenFrom(market, p, 8f) ? 1f : 0f) + (SeenFrom(quay, p, 8f) ? 0.8f : 0f) + (SeenFrom(quay + seaward * 260f, p, 8f) ? 0.8f : 0f);

    float Downwind(Vector2 p) => Mathf.Clamp(Vector2.Dot(p - market, -read.land.weatherFrom) / 120f, -1f, 1f);

    bool Downstream(Vector2 p)
    {
        int at = read.streamAt[read.land.worn.CellOf(p)], by = read.streamAt[read.land.worn.CellOf(ford)];
        return at >= 0 && (by < 0 || at >> 16 == by >> 16 && (at & 65535) > (by & 65535) || read.Height(p) < read.Height(market) - 1f);
    }

    void FieldsFound(FieldsWanted w)
    {
        var h = read.land.worn;
        var good = h.Like();
        for (int c = 0; c < h.v.Length; c++) good.v[c] = read.Builds(c) && read.slope.v[c] < w.slope && h.v[c] < w.under && h.v[c] > w.over ? read.living.Soil(c) : 0f;
        good = good.Blurred(60f);
        float most = float.MinValue;
        for (int c = 0; c < h.v.Length; c++)
        {
            var p = h.At(c);
            float d = (p - quay).magnitude;
            if (d < 260f || d > 560f || fromQuay.v[c] > w.walk || read.living.Soil(c) < 1f || h.v[c] <= w.over) continue;
            float s = good.v[c] - fromQuay.v[c] / (w.walk + 100f) + read.shelter.v[c] * w.lee;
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
        var came = cameFromMarket;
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
        foreach (var d in Recipe.districts)
        {
            var at = PlaceOf(d.kind);
            all.Add(new District { kind = d.kind, at = at, before = d.before, reach = d.reach, apart = d.apart, wants = d.wants, paint = new Color(d.paint[0], d.paint[1], d.paint[2]), why = Told(!hasFord && d.whyNoFord != null ? d.whyNoFord : d.why, at) });
        }
    }

    Vector2 PlaceOf(string kind) => kind switch { Quay => quay, MarketPlace => market, Core => Vector2.Lerp(quay, market, 0.55f), Great => great, Works => works, Poor => Toward(works, quay, 62f), Upper => Upwards(), Later => inland, _ => Garden() };

    string Told(string why, Vector2 at)
    {
        string Metres(float m) => Mathf.RoundToInt(m).ToString(System.Globalization.CultureInfo.InvariantCulture);
        return why.Replace("{deep}", Metres(read.harbour.deepOff)).Replace("{shut}", Metres(read.harbour.sheltered * 100f)).Replace("{high}", Metres(read.Height(at))).Replace("{over}", Metres(read.Height(at) - read.Height(market)))
            .Replace("{seen}", $"{(SeenFrom(market, at, 8f) ? "the market" : "the ways up")}{(SeenFrom(quay, at, 8f) ? ", the quay" : "")}{(SeenFrom(quay + seaward * 260f, at, 8f) ? " and ships coming in" : "")}")
            .Replace("{stream}", Downstream(at) ? "below" : "beside").Replace("{wind}", Downwind(at) > 0.1f ? "downwind of it" : "as far out of its wind as the stream allows")
            .Replace("{lee}", read.shelter[at] > 0.3f ? "in the lee of the hill" : "in clean air upwind of the works").Replace("{wet}", read.toStream[at] < 60f ? "with the stream beside it" : "rain fed");
    }

    static Vector2 Toward(Vector2 a, Vector2 b, float far) => a + (b - a).normalized * Mathf.Min(far, (b - a).magnitude * 0.6f);

    Vector2 Upwards() => body != null ? body.WhereItIsWarm() : Best(p => InReach(fromMarket, market, p, 60f, 190f) && (p - great).magnitude is > 52f and < 130f && (p - works).magnitude > 110f, p => Level(p, 28f) * 1.2f - Mathf.Clamp(Vector2.Dot(p - market, read.land.weatherFrom) / 120f, -1f, 1f) + Flooded(p, 20f) * 4f + fromMarket[p] * 0.006f - (Recipe.terraces.climbs > 0f && SeenByShips(p) ? 1.5f + read.Height(p) * 0.04f : 0f));

    Vector2 Garden() => Best(p => InReach(fromMarket, market, p, 70f, 230f) && (p - works).magnitude > 80f, p => Level(p, 30f) * 1.5f + Mathf.Abs(read.toStream[p] - 26f) * 0.02f - Flooded(p, 20f) * 0.8f + fromMarket[p] * 0.002f + (1f - read.living.Soil(read.land.worn.CellOf(p))) * GoodSoil + (read.living.Any && (p - fields).magnitude < OffTheFields ? 3f : 0f));

    bool Faced => Recipe.land.face > 0f;

    bool MayHang(string kind, int c) => !Faced || kind is Quay or MarketPlace or Works or Great || read.land.worn.v[c] >= Recipe.houses.above && read.slope.v[c] > InTheFace;

    int[] Grown()
    {
        var h = read.land.worn;
        var owner = new int[h.v.Length];
        System.Array.Fill(owner, -1);
        float Dear(int a, int b, float step)
        {
            if (h.v[b] < 0.8f) return float.MaxValue;
            if (Faced) return step * (1f + (read.toStream.v[b] < 3f ? 9f : 0f)) + Mathf.Abs(h.v[b] - h.v[a]) * UpTheFace;
            return step * (1f + read.slope.v[b] * 3f + (read.toStream.v[b] < 3f ? 9f : 0f) + (read.slope.v[b] > read.Steep ? 4f : 0f) + Mathf.Abs(h.v[b] - h.v[a]) / step * 4f);
        }
        var asks = new List<(float own, int d, int c)>();
        for (int d = 0; d < all.Count; d++)
        {
            var one = all[d];
            var far = h.Walked(new[] { (h.CellOf(one.at), 0f) }, Dear, null, one.reach * 4f);
            for (int c = 0; c < owner.Length; c++)
                if (far.v[c] < float.MaxValue && MayHang(one.kind, c) && (one.kind == Gardens ? read.slope.v[c] < 0.16f : one.kind is Quay or Works || read.flood.v[c] < 0.5f)) asks.Add((far.v[c] / one.reach + one.before / 100f, d, c));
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

    public District Kind(string kind) => all.Find(d => d.kind == kind) ?? all.First(d => d.kind == Core);

    const float SquaredLong = 34f, SquaredShort = 21f, OffAHouse = 1.5f;

    public IEnumerable<FieldPatch> FieldsRound(CityPlan plan, int seed)
    {
        foreach (var f in FieldPatches(seed)) yield return read.living.Any ? f.Squared(p => Bears(plan, p)) : f;
    }

    bool Bears(CityPlan plan, Vector2 p)
    {
        if (!read.land.worn.Holds(p) || read.Height(p) < 1.2f || read.toStream[p] < 3f || read.slope[p] >= FieldPatch.SteepestField * 0.9f || read.living.OnRoots(p)) return false;
        foreach (var h in plan.plots)
            if ((h.at - p).sqrMagnitude < 900f && new SquareOblong(h.at, h.front, h.width, h.depth).Off(p) < OffAHouse) return false;
        return true;
    }

    public IEnumerable<FieldPatch> FieldPatches(int seed)
    {
        var garden = all.Find(d => d.kind == Districts.Gardens);
        if (garden != null && Recipe.things.garden > 0f) yield return new FieldPatch { at = garden.at, radius = Recipe.things.garden, plotLong = 22f, plotShort = 12f, turn = 0.4f, seed = seed };
        if (Recipe.things.field > 0f) yield return new FieldPatch { at = fields, radius = Recipe.things.field, turn = 1.1f, seed = seed + 1, plotLong = read.living.Any ? SquaredLong : 46f, plotShort = read.living.Any ? SquaredShort : 28f };
    }
}
