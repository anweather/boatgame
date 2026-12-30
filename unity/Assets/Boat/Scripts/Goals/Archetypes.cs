using System.Collections.Generic;

// The kinds of ask (D25): each makes one ask from the asker's place, the day and a slot (all from the seed, D2) and what it may know of the world (IAskWorld): gather (on its own shore, K29), fetch, carry, ferry, find, chart, catch, raise, hunt, race, supply, sound, weather. A new kind is a new class here and a row in All; one that nothing in the game does yet, or that needs a better boat, has a row in Waits until it can be done (#1641); an archetype that finds nothing to ask (no wreck near, no fish) gives null and the board tries the next.
public interface IAskWorld
{
    IReadOnlyList<int> Near(int place, int most);
    bool Charted(int place);
    bool Sighted(int place);
    string[] GoodsOf(int place);
    string[] FishOf(int place);
    string[] BeastsOf(int place);
    string[] WrecksOf(int place);
    bool Peopled(int place);
    float KmBetween(int a, int b);
}

public readonly struct AskSeed
{
    public readonly int worldSeed, place, day, slot, most;
    public readonly AskPace pace;
    public readonly float withinKm;
    readonly System.Func<string, int> stock;
    readonly System.Func<int, bool> sends;
    readonly System.Func<int, int> ways;

    public AskSeed(int worldSeed, int place, int day, int slot, AskPace pace = null, float withinKm = float.PositiveInfinity, int most = int.MaxValue, System.Func<string, int> stock = null, System.Func<int, bool> sends = null, System.Func<int, int> ways = null)
    {
        this.sends = sends;
        this.ways = ways;
        this.stock = stock;
        this.most = most;
        this.withinKm = withinKm;
        this.worldSeed = worldSeed;
        this.place = place;
        this.day = day;
        this.slot = slot;
        this.pace = pace ?? AskPace.Default;
    }

    public AskSeed AtMost(int count) => new(worldSeed, place, day, slot, pace, withinKm, count, stock, sends, ways);

    public int Ways(int to) => ways == null ? 1 : ways(to);

    public bool Sends(int to) => sends == null || sends(to);

    public int Stock(string good) => stock == null ? 0 : stock(good);

    public bool Lacks(string good) => Stock(good) <= Trader.LeavesStock;

    public int Count(int drawn) => System.Math.Max(1, System.Math.Min(most, drawn));

    public float U(int k) => Seeded.Unit(worldSeed, place, day * 64 + slot * 8 + 1, k);

    public int Pick(int count, int k) => count <= 0 ? -1 : System.Math.Min(count - 1, (int)(U(k) * count));

    public T Pick<T>(IReadOnlyList<T> list, int k) => list.Count == 0 ? default : list[Pick(list.Count, k)];

    public double Start => day * pace.DaySeconds;
}

public abstract class Archetype
{
    public abstract string Id { get; }
    public virtual float Weight => 1f;
    public abstract Ask Make(AskSeed s, IAskWorld w);

    protected Ask New(AskSeed s, string words, int coins)
    {
        var a = new Ask { id = $"{s.place}:{s.day}:{s.slot}", archetype = Id, giver = s.place, words = words, offered = s.Start };
        a.reward.coins = coins;
        a.reward.standing = 1;
        return a;
    }

    protected static AskStep S(DeedKind kind, string what, int where, int need) => new AskStep { kind = kind, what = what, where = where, need = need };

    protected static int Elsewhere(AskSeed s, IAskWorld w, int k, System.Func<int, bool> fits = null)
    {
        var near = w.Near(s.place, s.pace.nearMost);
        var ok = new List<int>();
        foreach (var p in near)
            if (p != s.place && s.Sends(p) && w.KmBetween(s.place, p) <= s.withinKm && (fits == null || fits(p))) ok.Add(p);
        return ok.Count == 0 ? -1 : ok[s.Pick(ok.Count, k)];
    }

    protected static int Trip(AskSeed s, IAskWorld w, int a, int b) => s.pace.Pays(w.KmBetween(a, b));

    public static readonly Archetype[] All =
    {
        new FetchAsk(), new CarryAsk(), new FerryAsk(), new FindAsk(), new ChartAsk(), new CatchAsk(), new RaiseAsk(), new HuntAsk(), new RaceAsk(), new SupplyAsk(), new SoundAsk(), new StormAsk(),
    };

    public static readonly Dictionary<string, AskBoat?> Waits = new()
    {
        ["raise"] = null,
        ["hunt"] = null,
        ["sound"] = AskBoat.Canoe,
        ["weather"] = AskBoat.Ship,
    };

    public bool DoneBy(AskBoat boat) => !Waits.TryGetValue(Id, out var least) || least != null && boat >= least;

    public static readonly Archetype[] Near =
    {
        new GatherAsk(), new CatchAsk(), new FetchAsk(), new CarryAsk(),
    };
}

public sealed class FetchAsk : Archetype
{
    public const string Kind = "fetch";
    public override string Id => Kind;
    public override float Weight => 3f;

    public override Ask Make(AskSeed s, IAskWorld w)
    {
        int from = Elsewhere(s, w, 1, p => System.Array.Exists(w.GoodsOf(p), s.Lacks));
        if (from < 0) return null;
        string good = s.Pick(System.Array.FindAll(w.GoodsOf(from), s.Lacks), 2);
        int n = s.Count(3 + (int)(s.U(3) * 8f));
        if (n <= s.Stock(good)) return null;
        var a = New(s, $"Bring me {n} {good}.", ForGoods(good, n) + Trip(s, w, s.place, from) * s.Ways(from));
        a.steps.Add(S(DeedKind.Gave, good, s.place, n));
        return a;
    }

    public static int ForGoods(string good, int count) => Goods.Value(good) * count * 3 / 2;
}

public sealed class GatherAsk : Archetype
{
    public override string Id => "gather";
    public override float Weight => 2f;

    public override Ask Make(AskSeed s, IAskWorld w)
    {
        var here = w.GoodsOf(s.place);
        if (here.Length == 0) return null;
        string good = s.Pick(here, 1);
        int n = s.Count(3 + (int)(s.U(2) * 6f));
        var a = New(s, $"Our hands are all at the nets. Gather us {n} {good} from our own shore.", Goods.Value(good) * n + (int)(n * s.pace.gatherMinutes * s.pace.bronzeAMinute));
        a.steps.Add(S(DeedKind.Got, good, s.place, n));
        a.steps.Add(S(DeedKind.Gave, good, s.place, n));
        return a;
    }
}

public sealed class CarryAsk : Archetype
{
    public const string Kind = "carry", Carried = "parcel";
    public override string Id => Kind;
    public override float Weight => 2f;

    public override Ask Make(AskSeed s, IAskWorld w)
    {
        int to = Elsewhere(s, w, 1, p => w.Sighted(p) && w.Peopled(p));
        if (to < 0) return null;
        var a = New(s, "Take this parcel to them over there.", Trip(s, w, s.place, to) * s.Ways(to) + 10);
        a.onDelivery = s.pace.onDelivery;
        a.steps.Add(S(DeedKind.Got, Carried, s.place, 1));
        a.steps.Add(S(DeedKind.Gave, Carried, to, 1));
        return a;
    }
}

public sealed class FerryAsk : Archetype
{
    public override string Id => "ferry";

    public override Ask Make(AskSeed s, IAskWorld w)
    {
        int to = Elsewhere(s, w, 1, p => w.Sighted(p) && w.Peopled(p));
        if (to < 0) return null;
        var a = New(s, "Take me across, and be quick about it.", Trip(s, w, s.place, to) * 2);
        a.onDelivery = s.pace.onDelivery;
        a.steps.Add(S(DeedKind.Got, "passenger", s.place, 1));
        a.steps.Add(S(DeedKind.Gave, "passenger", to, 1));
        a.until = s.Start + s.pace.Seconds(w.KmBetween(s.place, to)) * s.pace.ferryTimes + s.pace.ferrySpareMinutes * 60.0;
        return a;
    }
}

public sealed class FindAsk : Archetype
{
    public const string Kind = "find";
    public override string Id => Kind;

    public override Ask Make(AskSeed s, IAskWorld w)
    {
        int it = Elsewhere(s, w, 1, p => !w.Sighted(p));
        return it < 0 ? null : Of(s, w, it);
    }

    public Ask Of(AskSeed s, IAskWorld w, int it)
    {
        var a = New(s, "The birds fly home that way at dusk. Find where they go.", Trip(s, w, s.place, it) * 2);
        a.steps.Add(S(DeedKind.Sighted, AskStep.AnyThing, it, 1));
        a.steps.Add(S(DeedKind.Reached, AskStep.AnyThing, s.place, 1));
        a.reward.standing = 2;
        if (s.U(4) < 0.25f) a.reward.unlock = "verse";
        return a;
    }
}

public sealed class ChartAsk : Archetype
{
    public const string Kind = "chart";
    public const int Half = 50, Whole = 100;
    public override string Id => Kind;

    public override Ask Make(AskSeed s, IAskWorld w)
    {
        int it = Elsewhere(s, w, 1, p => w.Sighted(p) && !w.Charted(p));
        if (it < 0) return null;
        return Of(s, w, it, s.U(2) < 0.5f ? Half : Whole);
    }

    public Ask Of(AskSeed s, IAskWorld w, int it, int share)
    {
        var a = New(s, share == Whole ? "Draw me all of its shore, every cove." : "Draw me its shore, enough to find the landing.", Trip(s, w, s.place, it) + share);
        a.steps.Add(S(DeedKind.Charted, AskStep.AnyThing, it, share));
        a.steps.Add(S(DeedKind.Gave, "chart", s.place, 1));
        a.reward.unlock = $"chart copies of {it}";
        return a;
    }
}

public sealed class CatchAsk : Archetype
{
    public override string Id => "catch";
    public override float Weight => 2f;

    public override Ask Make(AskSeed s, IAskWorld w)
    {
        var here = w.FishOf(s.place);
        if (here.Length == 0) return null;
        string fish = s.Pick(here, 1);
        int n = s.Count(2 + (int)(s.U(2) * 6f));
        var a = New(s, $"We feast tonight. {n} {fish}, fresh.", Goods.Value(fish) * n * 2);
        a.steps.Add(S(DeedKind.Caught, fish, Deed.Anywhere, n));
        a.steps.Add(S(DeedKind.Gave, fish, s.place, n));
        a.until = s.Start + Goods.KeepsSeconds(fish, Goods.FreshFishMinutes * 60.0);
        return a;
    }
}

public sealed class RaiseAsk : Archetype
{
    public override string Id => "raise";

    public override Ask Make(AskSeed s, IAskWorld w)
    {
        int at = Elsewhere(s, w, 1, p => w.WrecksOf(p).Length > 0);
        if (at < 0) return null;
        string wreck = s.Pick(w.WrecksOf(at), 2);
        string thing = s.U(3) < 0.5f ? "bronze bell" : "old anchor";
        var a = New(s, $"My grandfather's {wreck} went down off that island. Bring up its {thing}.", Goods.Value(thing) + Trip(s, w, s.place, at));
        a.steps.Add(S(DeedKind.Raised, thing, at, 1));
        a.steps.Add(S(DeedKind.Gave, thing, s.place, 1));
        a.reward.standing = 2;
        return a;
    }
}

public sealed class HuntAsk : Archetype
{
    public override string Id => "hunt";
    public override float Weight => 0.75f;

    public override Ask Make(AskSeed s, IAskWorld w)
    {
        int at = Elsewhere(s, w, 1, p => w.BeastsOf(p).Length > 0);
        if (at < 0) return null;
        string beast = s.Pick(w.BeastsOf(at), 2);
        var a = New(s, $"The {beast} on that island has taken two of ours. Drive it off.", 40 + Trip(s, w, s.place, at));
        a.steps.Add(S(DeedKind.Hunted, beast, at, 1));
        a.steps.Add(S(DeedKind.Reached, AskStep.AnyThing, s.place, 1));
        a.reward.standing = 3;
        return a;
    }
}

public sealed class RaceAsk : Archetype
{
    public override string Id => "race";
    public override float Weight => 0.75f;

    public override Ask Make(AskSeed s, IAskWorld w)
    {
        int to = Elsewhere(s, w, 1, w.Sighted);
        if (to < 0) return null;
        float km = w.KmBetween(s.place, to);
        var a = New(s, "My boat is faster than yours. To there and back before mine.", Trip(s, w, s.place, to) * 2);
        a.steps.Add(S(DeedKind.Reached, AskStep.AnyThing, to, 1));
        a.steps.Add(S(DeedKind.Reached, AskStep.AnyThing, s.place, 1));
        a.lasts = 2.0 * s.pace.Seconds(km) * s.pace.raceTimes;
        return a;
    }
}

public sealed class SupplyAsk : Archetype
{
    public override string Id => "supply";

    public override Ask Make(AskSeed s, IAskWorld w)
    {
        int to = Elsewhere(s, w, 1, w.Sighted);
        if (to < 0) return null;
        int n = 4 + (int)(s.U(2) * 6f);
        var a = New(s, $"The hermit out there is out of water again. Take {n} jars.", Trip(s, w, s.place, to) / 2);
        a.steps.Add(S(DeedKind.Gave, "fresh water", to, n));
        a.reward.standing = 3;
        return a;
    }
}

public sealed class SoundAsk : Archetype
{
    public override string Id => "sound";
    public override float Weight => 0.5f;

    public override Ask Make(AskSeed s, IAskWorld w)
    {
        int at = Elsewhere(s, w, 1, w.Charted);
        if (at < 0) return null;
        var a = New(s, "Is the gap in its reef deep enough for a ship? Sound it.", 25 + Trip(s, w, s.place, at) / 2);
        a.steps.Add(S(DeedKind.Sounded, "gap", at, 3));
        a.steps.Add(S(DeedKind.Reached, AskStep.AnyThing, s.place, 1));
        return a;
    }
}

public sealed class StormAsk : Archetype
{
    public override string Id => "weather";
    public override float Weight => 0.4f;

    public override Ask Make(AskSeed s, IAskWorld w)
    {
        var a = New(s, "No one is a sailor until they have ridden out a storm at sea.", 30);
        a.steps.Add(S(DeedKind.Weathered, "storm", Deed.AtSea, 1));
        a.steps.Add(S(DeedKind.Reached, AskStep.AnyThing, s.place, 1));
        a.reward.standing = 2;
        return a;
    }
}
