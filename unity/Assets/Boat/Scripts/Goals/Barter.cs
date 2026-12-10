using System.Collections.Generic;

// The far villages' barter (K24, the user 2026-11-24): a settlement more than FarKm from every city (not a city itself) keeps no coins and swaps goods for goods, each swap judged on its own by what the village thinks each is worth (what it would pay for what it is given, what it asks for what it gives, its own prices), so a swap leaves the village with what it valued more, and it gives only what it has beyond a week's need; coins buy nothing there and its asks pay in its goods. Each barter village makes one good of its own that no other settlement has and every coin market wants (Specials, used at a luxury's rate). Home's elders tell of them, and the way, once the crew has the ship (Tells, Tale).
public readonly struct ElderTale
{
    public readonly int place;
    public readonly string good;
    public readonly float km;

    public ElderTale(int place, string good, float km)
    {
        this.place = place;
        this.good = good;
        this.km = km;
    }
}

public static class Barter
{
    public const float FarKm = 40f;
    public const int SpecialSlot = 59;

    public static readonly string[] Specials = { "spiced cider", "felted wool", "carved horn", "black honey", "dyed cord" };

    public static bool IsSpecial(string good) => System.Array.IndexOf(Specials, good) >= 0;

    public static bool Far(float kmFromCities) => kmFromCities > FarKm;

    public static bool Barters(SettlementKind kind, float kmFromCities) => kind != SettlementKind.City && kind != SettlementKind.GreatSite && Far(kmFromCities);

    public static float FromCitiesKm(Economy e, IAskWorld world, int place)
    {
        float least = float.PositiveInfinity;
        foreach (var s in e.settlements.Values)
            if (s.place != place && s.kind == SettlementKind.City) least = System.Math.Min(least, world.KmBetween(place, s.place));
        return least;
    }

    public static string SpecialOf(Economy e, int place)
    {
        int start = (int)(Seeded.Unit(e.worldSeed, place, SpecialSlot) * Specials.Length) % Specials.Length;
        for (int k = 0; k < Specials.Length; k++)
        {
            string g = Specials[(start + k) % Specials.Length];
            if (!Made(e, g)) return g;
        }
        return null;
    }

    static bool Made(Economy e, string good)
    {
        foreach (var s in e.settlements.Values)
            if (System.Array.IndexOf(s.wares, good) >= 0 || System.Array.IndexOf(s.crops, good) >= 0 || System.Array.IndexOf(s.fish, good) >= 0) return true;
        return false;
    }

    public static Settlement Add(Economy e, IAskWorld world, int place, SettlementKind kind, IEnumerable<string> goods, IEnumerable<string> fish)
    {
        if (!Barters(kind, FromCitiesKm(e, world, place))) return e.Add(Settlement.Make(e.worldSeed, place, kind, goods, fish));
        var all = new List<string>();
        if (goods != null) all.AddRange(goods);
        string special = SpecialOf(e, place);
        if (special != null) all.Add(special);
        var s = Settlement.Make(e.worldSeed, place, kind, all, fish);
        s.barters = true;
        s.special = special;
        s.chest.coins = 0;
        return e.Add(s);
    }

    public static int WorthOf(Settlement s, string give, int count)
    {
        int sum = 0, stock = s.Stock(give);
        for (int k = 0; k < count; k++) sum += Market.PriceAt(s, give, stock + 1 + k);
        return sum;
    }

    public static int Spare(Settlement s, string good) => System.Math.Max(0, s.Stock(good) - Market.NeedAWeek(s, good));

    public static int AskedFor(Settlement s, string get, int count)
    {
        int sum = 0, stock = s.Stock(get);
        for (int k = 0; k < count; k++) sum += Market.PriceAt(s, get, stock - 1 - k);
        return sum;
    }

    public static int Quote(Settlement s, string give, int count, string get)
    {
        if (s == null || !s.barters || give == get || count <= 0) return 0;
        int worth = WorthOf(s, give, count), most = Spare(s, get), n = 0;
        while (n < most && AskedFor(s, get, n + 1) < worth) n++;
        return n;
    }

    public static (int got, int gave) Swap(Settlement s, Hoard crew, string give, string get)
    {
        int count = crew.Has(give);
        int got = Quote(s, give, count, get);
        if (got <= 0) return (0, 0);
        int gave = count;
        for (int c = 1; c < count; c++)
            if (Quote(s, give, c, get) >= got)
            {
                gave = c;
                break;
            }
        crew.MoveGood(s.chest, give, gave);
        s.chest.MoveGood(crew, get, got);
        return (got, gave);
    }

    public static bool Tells(bool hasShip, bool atHome) => hasShip && atHome;

    public static List<ElderTale> Tale(Economy e, IAskWorld world, int home)
    {
        var list = new List<ElderTale>();
        foreach (var s in e.settlements.Values)
            if (s.barters) list.Add(new ElderTale(s.place, s.special, world.KmBetween(home, s.place)));
        list.Sort((a, b) => a.km.CompareTo(b.km));
        return list;
    }
}
