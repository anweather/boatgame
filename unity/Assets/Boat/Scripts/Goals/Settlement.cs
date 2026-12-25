using System.Collections.Generic;

// A settlement in the closed economy (K22): how many people live there by its kind and the seed, the job each share of them does, what its island gives (its fish, its crops, its other goods), and its chest, which holds both its coins and its stock of goods: at the start two of each of its own goods a person, or a week's need if more, and a week's need of what it uses but can't make. Every number is an integer (D9); the economy's day moves it. A village may have works (K27), and its longhouse grows its people. K35: a city has 180 to 450 people, as the plan's, and a village one or two a hut: the economy still counts a village as before by the seed (a village 36 to 48, a small village 14 to 24: Counted, what it makes, eats, uses, keeps and starts with, and its jobs shared over that count), and its people are a quarter of that (9 to 12) and a small village's half (7 to 12), so the villages trade as they did; the home village's people are its plan's nine households (C149, HomeVillagePeople, 24), counted as before, and the near village's its plan's five (Near, #1571, NearVillagePeople, 12): salt and flax to spare, mullet to eat, no coconut, no salted fish and no resin, and no weaver (weaves), so its flax stays flax.
public enum SettlementKind
{
    Hermit,
    Farmstead,
    SmallVillage,
    Village,
    GreatSite,
    City,
}

public enum Job
{
    Fisher,
    Grower,
    Weaver,
    Boatwright,
    Gatherer,
    Cook,
    Elder,
    Child,
}

public sealed class Settlement
{
    public const int CoinsEach = 20, StartStockEach = 2, HomeVillagePeople = 24, NearVillagePeople = 12;

    public static readonly string[] NearVillageGoods = { "salt", "flax" }, NearVillageFish = { "mullet" };

    public static readonly int[] CountsTimes = { 1, 1, 2, 4, 1, 1 };

    public static readonly int[] JobShareInHundredths = { 25, 20, 10, 8, 12, 8, 7, 10 };

    static readonly int[][] Counts = { new[] { 1, 1 }, new[] { 4, 8 }, new[] { 14, 24 }, new[] { 36, 48 }, new[] { 150, 400 }, new[] { 180, 450 } };

    public readonly int place;
    public readonly SettlementKind kind;
    public int people { get; private set; }
    public int Counted { get; private set; }
    public int[] jobs { get; private set; }
    public readonly string[] fish, crops, wares;
    public readonly Hoard chest = new(HoardKind.Chest);
    public VillageWorks works;
    public int hungryDays, lastHungryDay = -1;
    public bool barters, weaves = true;
    public string special;
    public int iceHeatMilli;

    public Settlement(int place, SettlementKind kind, int people, IEnumerable<string> goods, IEnumerable<string> fish) : this(place, kind, people, System.Math.Max(1, people) * CountsTimes[(int)kind], goods, fish)
    {
    }

    Settlement(int place, SettlementKind kind, int people, int counted, IEnumerable<string> goods, IEnumerable<string> fish)
    {
        this.place = place;
        this.kind = kind;
        this.people = System.Math.Max(1, people);
        Counted = System.Math.Max(this.people, counted);
        jobs = JobsOf(Counted);
        this.fish = Distinct(fish, _ => true);
        var all = Distinct(goods, g => System.Array.IndexOf(this.fish, g) < 0);
        crops = System.Array.FindAll(all, Goods.Food);
        wares = System.Array.FindAll(all, g => !Goods.Food(g));
        chest.coins = StartCoins;
        foreach (var g in this.fish) chest.Add(g, System.Math.Max(Counted * StartStockEach, Market.NeedAWeek(this, g)));
        foreach (var g in all) chest.Add(g, System.Math.Max(Counted * StartStockEach, Market.NeedAWeek(this, g)));
        for (int k = 0; k < Market.WantedCount; k++)
            if (chest.Has(Market.Wanted(k)) == 0) chest.Add(Market.Wanted(k), Market.NeedAWeek(this, Market.Wanted(k)));
    }

    public int CountsFor => CountsTimes[(int)kind];

    public int StartCoins => Counted * CoinsEach;

    public static Settlement Make(int worldSeed, int place, SettlementKind kind, IEnumerable<string> goods, IEnumerable<string> fish) => new(place, kind, PeopleOf(worldSeed, place, kind), CountOf(worldSeed, place, kind), goods, fish);

    public static Settlement Home(int worldSeed, int place, IEnumerable<string> goods, IEnumerable<string> fish) => new(place, SettlementKind.Village, HomeVillagePeople, CountOf(worldSeed, place, SettlementKind.Village), goods, fish);

    public static Settlement Near(int worldSeed, int place) => new(place, SettlementKind.SmallVillage, NearVillagePeople, CountOf(worldSeed, place, SettlementKind.SmallVillage), NearVillageGoods, NearVillageFish) { weaves = false };

    public static int CountOf(int worldSeed, int place, SettlementKind kind)
    {
        var r = Counts[(int)kind];
        return r[0] + System.Math.Min(r[1] - r[0], (int)(Seeded.Unit(worldSeed, place, 41) * (r[1] - r[0] + 1)));
    }

    public static int PeopleOf(int worldSeed, int place, SettlementKind kind)
    {
        int times = CountsTimes[(int)kind];
        return System.Math.Max(1, (CountOf(worldSeed, place, kind) + times / 2) / times);
    }

    public static int[] JobsOf(int people)
    {
        var jobs = new int[JobShareInHundredths.Length];
        var left = new int[jobs.Length];
        int given = 0;
        for (int k = 0; k < jobs.Length; k++)
        {
            jobs[k] = people * JobShareInHundredths[k] / 100;
            left[k] = people * JobShareInHundredths[k] % 100;
            given += jobs[k];
        }
        while (given < people)
        {
            int best = 0;
            for (int k = 1; k < jobs.Length; k++)
                if (left[k] > left[best]) best = k;
            jobs[best]++;
            left[best] = -1;
            given++;
        }
        return jobs;
    }

    static string[] Distinct(IEnumerable<string> list, System.Predicate<string> keep)
    {
        var seen = new List<string>();
        if (list != null)
            foreach (var g in list)
                if (!string.IsNullOrEmpty(g) && !seen.Contains(g) && keep(g)) seen.Add(g);
        return seen.ToArray();
    }

    public void Grow(int more)
    {
        if (more <= 0) return;
        people += more;
        Counted += more * CountsFor;
        jobs = JobsOf(Counted);
    }

    public bool Has(VillageWork work) => works != null && works.Working(work);

    public int Of(Job job) => jobs[(int)job];

    public int Stock(string good) => chest.Has(good);

    public bool Eats(string good) => Goods.Food(good) || System.Array.IndexOf(fish, good) >= 0;

    public float KeepsMinutes(string good) => Goods.KeepsMinutes(good, System.Array.IndexOf(fish, good) >= 0);

    public bool Spoils(string good) => KeepsMinutes(good) > 0f;
}
