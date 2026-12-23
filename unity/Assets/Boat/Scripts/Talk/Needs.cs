using System.Collections.Generic;

// What a person needs on a day (K31) and the asks those needs make: hungry when the town's food in the economy's stock runs under a day's eating (the poor first, everyone under half of it), short when a good their job uses is under half a week's need in the stock, owed coins by a neighbour (fixed by the seed, until it is paid), worried when their city's creature shows its sign. A need changes what they do that day (the short go looking at the market, the owed call at the debtor's door at dusk, the worried keep the children in); a need the town cannot meet becomes an ask on the board, given by the person who has it, where their day puts them.
public enum NeedKind
{
    Hungry,
    Short,
    Owed,
    Worried,
}

public sealed class Need
{
    public NeedKind kind;
    public string good;
    public Person debtor;
    public int count;

    public override string ToString() => kind switch
    {
        NeedKind.Short => $"short of {good} ({count} wanted)",
        NeedKind.Hungry => $"hungry ({count} {good} wanted)",
        NeedKind.Owed => $"owed {Coins.Say(count)} by {debtor?.name}",
        _ => "worried",
    };
}

public sealed class PersonAsk
{
    public Person who;
    public Need need;
    public Ask ask;
}

public static class Needs
{
    public static int Food(Settlement s)
    {
        int n = 0;
        if (s == null) return int.MaxValue;
        foreach (var g in s.fish) n += s.Stock(g);
        foreach (var g in s.crops) n += s.Stock(g);
        return n;
    }

    public static string LeastFood(Settlement s)
    {
        string best = null;
        long scarcest = long.MinValue;
        foreach (var list in new[] { s.crops, s.fish })
            foreach (var g in list)
            {
                long r = Market.Ratio(s, g, s.Stock(g));
                if (r > scarcest)
                {
                    scarcest = r;
                    best = g;
                }
            }
        return best ?? (s.crops.Length > 0 ? s.crops[0] : s.fish.Length > 0 ? s.fish[0] : "grain");
    }

    public static bool Short(Settlement s, string good, PeopleSettings ps) => s != null && s.Stock(good) * 1000L < (long)Market.NeedAWeek(s, good) * ps.shortMilli;

    public static List<Need> Of(Folk folk, Person p, int day, DaySky sky, Settlement s)
    {
        var ps = folk.settings;
        var found = new List<Need>();
        if (s != null && p.home != null)
        {
            int food = Food(s), need = s.people * ps.foodDays;
            if (food < need && (p.home.poor || food * 2 < need))
                found.Add(new Need { kind = NeedKind.Hungry, good = LeastFood(s), count = folk.HouseholdOf(p).Count * 2 });
        }
        if (s != null && p.age != AgeBand.Child)
            foreach (var g in ps.Uses(p.job))
                if (Short(s, g, ps))
                {
                    int want = Market.NeedAWeek(s, g) - s.Stock(g);
                    found.Add(new Need { kind = NeedKind.Short, good = g, count = System.Math.Max(ps.askLeast, System.Math.Min(ps.askMost, want)) });
                }
        folk.Household(p.household);
        if (p.owedBy != null && !folk.Settled(OwedId(p))) found.Add(new Need { kind = NeedKind.Owed, debtor = p.owedBy, count = p.owed });
        if (sky != null)
            for (int h = 0; h < 24; h++)
                if (sky.creature[h])
                {
                    found.Add(new Need { kind = NeedKind.Worried });
                    break;
                }
        return found;
    }

    public static string OwedId(Person p) => $"{p.town.place}:owed:{p.index}";

    public static Ask AskOf(Person p, Need n, int day, PeopleSettings ps)
    {
        int place = p.town.place;
        var a = new Ask { archetype = "people", giver = place, offered = day * ps.daySeconds, until = (day + ps.askDays) * ps.daySeconds };
        a.reward.standing = 1;
        switch (n.kind)
        {
            case NeedKind.Hungry:
            case NeedKind.Short:
                a.id = $"{place}:{day}:{n.kind.ToString().ToLowerInvariant()}:{n.good}";
                a.words = $"Bring me {n.count} {n.good}.";
                a.steps.Add(new AskStep { kind = DeedKind.Gave, what = n.good, where = place, need = n.count });
                a.reward.coins = Goods.Value(n.good) * n.count * 3 / 2;
                return a;
            case NeedKind.Owed:
                a.id = OwedId(p);
                a.until = double.PositiveInfinity;
                a.words = $"{n.debtor.name} owes me {Coins.Say(n.count)}. Fetch it.";
                a.steps.Add(new AskStep { kind = DeedKind.Got, what = DebtOf(n.debtor), where = place, need = 1 });
                a.steps.Add(new AskStep { kind = DeedKind.Gave, what = DebtOf(n.debtor), where = place, need = 1 });
                a.reward.coins = n.count / 2;
                return a;
        }
        return null;
    }

    public static string DebtOf(Person debtor) => $"{debtor.name}'s debt";

    public static List<PersonAsk> Board(Folk folk, int day, DaySky sky, Settlement s)
    {
        var ps = folk.settings;
        var asks = new List<PersonAsk>();
        var given = new HashSet<string>();
        var order = new List<Person>(folk.people);
        order.Sort((a, b) =>
        {
            int c = Seeded.Unit(folk.town.seed, folk.town.place, a.index, Person.Salt + 31 + day).CompareTo(Seeded.Unit(folk.town.seed, folk.town.place, b.index, Person.Salt + 31 + day));
            return c != 0 ? c : a.index.CompareTo(b.index);
        });
        foreach (var kind in new[] { NeedKind.Hungry, NeedKind.Short, NeedKind.Owed })
            foreach (var p in order)
            {
                if (asks.Count >= ps.asksADay) return asks;
                if (p.age == AgeBand.Child) continue;
                foreach (var n in Of(folk, p, day, sky, s))
                {
                    if (n.kind != kind) continue;
                    string key = kind + ":" + (n.good ?? p.index.ToString());
                    if (given.Contains(key)) continue;
                    var ask = AskOf(p, n, day, ps);
                    if (ask == null) continue;
                    given.Add(key);
                    asks.Add(new PersonAsk { who = p, need = n, ask = ask });
                    break;
                }
            }
        return asks;
    }
}
