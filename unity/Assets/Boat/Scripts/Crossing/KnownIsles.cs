using System.Collections.Generic;
using UnityEngine;

// The islands of one world as somebody may tell of them, made once on a low worker: each by its key on the chart, where it is and how wide, what kind it is with its signs, and whether it lies in the stormy seas; the island maker's own and those made by hand, but never the Evening Door. Who lives there is asked only of an island that matters (Lived) and kept. Next is the shore told from another at an hour, the nearest, or (anotherLand) one a little farther off when that is a kind of land not walked on yet, and Way what lies half way to it.
public sealed class KnownIsles : IShoresOfAWorld
{
    public const float Clear = 150f;

    public sealed class Isle
    {
        public long key;
        public Vector2 centre;
        public float half;
        public string biome;
        public string[] signs = System.Array.Empty<string>();
        public bool stormy, byHand;
        public bool? lived;
        public PlacedIsland placed;
    }

    public readonly int seed;
    public bool villageFirst = FirstHour.On;
    public readonly List<Isle> isles = new();
    readonly Dictionary<long, Isle> byKey = new();
    readonly WorldSites sites;
    bool laned;
    List<Vector3> untold;

    public KnownIsles(int seed, PaceSettings pace)
    {
        this.seed = seed;
        var placed = IslandLayout.All(seed, IslandWorld.Current.HandMade(seed));
        sites = WorldSites.Make(seed, placed);
        var seas = Storms.SeasMiddle(seed, pace);
        void Add(Isle i)
        {
            i.key = Chart.KeyOf(i.centre);
            i.stormy = Storms.Seas(i.centre, seas, pace) > 0f;
            isles.Add(i);
            byKey[i.key] = i;
        }
        void ByHand(IslandPlan plan, string biome, bool lived, params string[] signs)
        {
            if (plan != null) Add(new Isle { centre = plan.centre, half = plan.half, biome = biome, signs = signs, lived = lived, byHand = true });
        }
        ByHand(IslandPlan.Home(seed), "palms", true);
        ByHand(IslandPlan.Wreck(seed), "palms", false);
        ByHand(IslandPlan.Forest(seed), "pines", false, "cloud on the tops");
        ByHand(IslandPlan.NearIsle(seed), "palms", true, "noddies at dusk");
        foreach (var p in placed) Add(new Isle { centre = p.centre, half = p.recipe.LandReach, biome = p.recipe.biome.id, signs = ShoreSigns.Seen(p.recipe.biome.signs, () => LandCloud.Stands(p.recipe.radius, MadeIslands.OutlinePeak(p.recipe))), placed = p });
    }

    public Isle Of(long key) => byKey.TryGetValue(key, out var i) ? i : null;

    public static float FromShore(Isle i, Vector2 at) => World.Distance(i.centre, at) - i.half;

    public Isle Nearest(Vector2 at, float within)
    {
        Isle best = null;
        float least = within;
        foreach (var i in isles)
            if (FromShore(i, at) is var far && far < least) (least, best) = (far, i);
        return best;
    }

    public IReadOnlyList<SeaLane> Lanes()
    {
        if (!laned) sites.LayWays(IslandWorld.Current.KeptAtSea(seed));
        laned = true;
        return sites.lanes;
    }

    public IEnumerable<(long key, Vector2 at)> ShipsNear(Vector2 at, double world)
    {
        Lanes();
        var ships = new List<TraderPlace>();
        sites.TradersNear(at, SeaSight.Sails, world, ships);
        foreach (var t in ships)
            if (!t.docked) yield return (t.lane.fromKey * 1000000L + t.lane.toKey * 100L + t.trader, t.at);
    }

    public SightsFromTheRaft FromTheRaft(KnownShores book, System.Func<IEnumerable<ThingMet>> laid)
    {
        var plan = IslandPlan.Home(seed);
        var sights = new SightsFromTheRaft { home = plan.DockHead, near = IslandPlan.NearIsle(seed) is { } other ? other.centre : plan.DockHead, laid = laid, halfWay = () => book.Things, ships = ShipsNear };
        foreach (var i in isles)
            if (!i.byHand || i.lived == false) sights.others.Add(new SightIsle { key = i.key, at = i.centre, half = i.half });
        return sights;
    }

    public bool Great(Isle i) => sites.GrantOf(i.placed) == SiteGrant.City;

    public bool Lived(Isle i)
    {
        lock (i)
        {
            if (i.lived is { } known) return known;
            bool lived = sites.GrantOf(i.placed) == SiteGrant.City;
            if (!lived && HomesLand.On && !WorldSites.Quiet(i.placed))
            {
                var (shape, on) = IslandHomes.Settled(seed, i.placed, sites);
                foreach (var _ in IslandHomes.On(seed, i.placed, sites, shape, on)) lived = true;
            }
            i.lived = lived;
            return lived;
        }
    }

    TalePlace VillageOverTheWater(Isle from, List<TalePlace> places)
    {
        if (from != Of(Chart.KeyOf(IslandPlan.Home(seed).centre)) || IslandPlan.NearIsle(seed) is not { } near) return null;
        long village = Chart.KeyOf(near.centre);
        return places.Find(p => p.place == village && !p.walked && !p.stormy);
    }

    public IReadOnlyList<ShoreSign> SignsOf(long key) => Of(key) is { } i ? ShoreSigns.Given(i.biome, i.signs, Lived(i)) : null;

    List<TalePlace> PlacesFrom(Isle from, HashSet<long> walked, float reachKm)
    {
        var places = new List<TalePlace>();
        foreach (var i in isles)
        {
            if (i == from || i.byHand && !i.lived.Value) continue;
            float km = Mathf.Max(0f, World.Distance(from.centre, i.centre) - i.half) / 1000f;
            if (km <= reachKm) places.Add(new TalePlace { place = i.key, biome = i.biome, signs = i.signs, metresAway = World.Offset(from.centre, i.centre), kmByBoat = km, walked = walked.Contains(i.key), stormy = i.stormy });
        }
        return places;
    }

    public ShoreTold Next(Isle from, HashSet<long> walked, AskBoat boat, float reachKm, float hour, TalkSettings s, bool anotherLand = false, float within = ShoreSigns.AnotherLandWithin)
    {
        var places = PlacesFrom(from, walked, reachKm);
        var village = villageFirst ? VillageOverTheWater(from, places) : null;
        var nearest = village ?? Tales.Nearest(places, reachKm);
        if (nearest == null) return null;
        if (anotherLand && village == null) nearest = OfAnotherLand(places, nearest, walked, within) ?? nearest;
        return ToldOf(from, from.key, nearest, boat, reachKm, hour, s);
    }

    ShoreTold ToldOf(Isle from, long by, TalePlace nearest, AskBoat boat, float reachKm, float hour, TalkSettings s)
    {
        nearest.lived = Lived(Of(nearest.place));
        var tale = Tales.Next(new[] { nearest }, boat, reachKm, hour, s);
        return new ShoreTold { from = by, to = nearest.place, at = from.centre, toward = Of(nearest.place).centre, biome = nearest.biome, sign = tale.sign.sign, lived = nearest.lived, waits = tale.waits };
    }

    public int PlacedKey(long to) => Of(to)?.placed?.key ?? 0;

    public bool VillageWaits(long home, HashSet<long> walked, float reachKm) => villageFirst && VillageOverTheWater(Of(home), PlacesFrom(Of(home), walked, reachKm)) != null;

    public List<TalePlace> PlacesFrom(long from, HashSet<long> walked, float reachKm) => PlacesFrom(Of(from), walked, reachKm);

    public ShoreTold ToldFrom(long from, long by, TalePlace place, AskBoat boat, float reachKm, float hour) => ToldOf(Of(from), by, place, boat, reachKm, hour, TalkSettings.Default);

    public ShoreTold Nearest(long from, HashSet<long> walked, AskBoat boat, float reachKm, float hour, bool anotherLand, float within) => Next(Of(from), walked, boat, reachKm, hour, TalkSettings.Default, anotherLand, within);

    public HashSet<string> LandsOf(HashSet<long> walked)
    {
        var lands = new HashSet<string>();
        foreach (long key in walked)
            if (Of(key) is { } isle) lands.Add(isle.biome);
        return lands;
    }

    TalePlace OfAnotherLand(List<TalePlace> places, TalePlace nearest, HashSet<long> walked, float within)
    {
        var stoodOn = LandsOf(walked);
        if (!stoodOn.Contains(nearest.biome)) return null;
        return Tales.Nearest(places.FindAll(p => !stoodOn.Contains(p.biome)), nearest.kmByBoat + within);
    }

    public (string thing, Vector2 at, float turn) Way(ShoreTold t, HashSet<string> given, bool whales)
    {
        Vector2 a = t.at, b = t.at + World.Offset(t.at, t.toward);
        Vector2? crosses = null;
        if (whales)
        {
            var roads = new WhaleRoads(seed, GameDay.Seconds);
            if (HalfWay.CrossesARoad(roads.Nearest, a, b, out var where)) crosses = where;
        }
        string thing = HalfWay.Meets(seed, t.from, t.to, (b - a).magnitude / 1000f, crosses.HasValue, given);
        if (thing == null) return default;
        if (thing == HalfWay.Whale) return (thing, World.Wrap(crosses.Value), 0f);
        return HalfWay.Where(seed, t.from, t.to, a, b, OpenWater, out var at) ? (thing, World.Wrap(at), HalfWay.Heading(seed, t.from, t.to)) : default;
    }

    public IReadOnlyList<Vector3> Untold => untold ??= IslandWorld.Current.Stood(seed).FindAll(u => !isles.Exists(i => World.Distance(i.centre, new Vector2(u.x, u.y)) < 1f));

    float OpenWater(Vector2 at)
    {
        float open = float.PositiveInfinity;
        foreach (var i in isles) open = Mathf.Min(open, FromShore(i, at));
        foreach (var u in Untold) open = Mathf.Min(open, World.Distance(new Vector2(u.x, u.y), at) - u.z);
        return open - Clear;
    }
}
