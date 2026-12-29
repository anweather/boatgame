using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The small things a hand takes off a town's stalls and tables (-town-hands), as plain rules: whose it is sees it go, and there is no crime and no roll. Off a home's table the day's first food is a guest's; for anything else its owner holds out a hand, and it is paid for by the barter there is (Barter.WorthOf, Barter.AskedFor): so many of what you carry as are worth it there. Put back where it lay all is well. Walked away with, its owner calls after you once, and past the call it is owed: the town remembers, and whoever you next take from there asks for what is owed first. Taken with nobody by, it is owed all the same, once they come to the bare place at the day's end. Laid down elsewhere it lies there for whoever wants it, and brought back to its place nothing is owed. A table is laid again the next day.
public enum TownSays { Welcome, HoldsOutAHand, AsksWhatIsOwedFirst, NobodySaw, CallsAfterYou, Remembers, Thanks, TooLittle, Nods }

public sealed class TownGoodsTaken
{
    public const float SeesWithin = 12f, CallsAt = 7f, OwedAt = 18f, BackWithin = 0.9f;
    public const int Lays = 4;

    enum Now { Lying, Held, Gone, Laid }

    sealed class One
    {
        public Now now;
        public string by;
        public int day;
        public bool given, seen, called, away;
    }

    public readonly List<TownGood> goods;
    readonly Settlement town;
    readonly One[] ones;
    readonly HashSet<(string who, string player, int day)> guests = new();
    readonly SortedDictionary<string, List<int>> owed = new(System.StringComparer.Ordinal);

    public TownGoodsTaken(TownHands hands, Settlement town)
    {
        goods = hands.goods;
        this.town = town;
        ones = goods.Select(_ => new One()).ToArray();
        foreach (var g in goods.Where(g => g.Taken).GroupBy(g => g.good)) town.chest.Add(g.Key, g.Count() + Lays * Mathf.Max(1, Market.NeedAWeek(town, g.Key)));
    }

    public bool Lies(int i, int day)
    {
        if (ones[i].now is Now.Gone or Now.Laid && day != ones[i].day) ones[i] = new One();
        return goods[i].Taken && ones[i].now is Now.Lying or Now.Laid;
    }

    public string HeldBy(int i) => ones[i].now is Now.Held or Now.Gone ? ones[i].by : null;

    public bool InItsPlace(int i) => ones[i].now == Now.Lying;

    public void LaidDown(int i, int day) => (ones[i].now, ones[i].day) = (Now.Laid, day);

    public IReadOnlyList<int> Owed(string crew) => owed.TryGetValue(crew, out var list) ? list : System.Array.Empty<int>();

    public TownSays Take(int i, string crew, string player, int day, bool seen)
    {
        if (ones[i].now == Now.Laid)
        {
            (ones[i].now, ones[i].by) = (ones[i].away ? Now.Gone : Now.Held, player);
            return TownSays.Nods;
        }
        ones[i] = new One { now = Now.Held, by = player, day = day, seen = seen };
        if (!seen) return TownSays.NobodySaw;
        if (Owed(crew).Count > 0) return TownSays.AsksWhatIsOwedFirst;
        if (goods[i].sold || !Goods.Food(goods[i].good) || !guests.Add((goods[i].who, player, day))) return TownSays.HoldsOutAHand;
        ones[i].given = true;
        return TownSays.Welcome;
    }

    public bool PutBack(int i, Vector3 at)
    {
        if (HeldBy(i) == null || (at - goods[i].at).magnitude > BackWithin) return false;
        if (ones[i].away)
            foreach (var list in owed.Values) list.Remove(i);
        ones[i] = new One();
        return true;
    }

    public int Price(int i, string crew) => Barter.AskedFor(town, goods[i].good, 1) + Owed(crew).Sum(k => Barter.AskedFor(town, goods[k].good, 1));

    public int Wanted(int i, string give, string crew, int most)
    {
        if (give == goods[i].good) return Owed(crew).Count + 1 <= most ? Owed(crew).Count + 1 : 0;
        int price = Price(i, crew);
        for (int n = 1; n <= most; n++)
            if (Barter.WorthOf(town, give, n) >= price) return n;
        return 0;
    }

    public TownSays Pay(int i, string crew, Hoard from, string give)
    {
        if (ones[i].now != Now.Held || ones[i].given) return TownSays.Nods;
        int n = Wanted(i, give, crew, from.Has(give));
        if (n == 0) return TownSays.TooLittle;
        from.MoveGood(town.chest, give, n);
        town.chest.Take(goods[i].good, 1);
        foreach (int k in Owed(crew)) town.chest.Take(goods[k].good, 1);
        owed.Remove(crew);
        ones[i].given = true;
        return TownSays.Thanks;
    }

    public TownSays Walks(int i, string crew, Vector3 at)
    {
        var o = ones[i];
        if (o.now != Now.Held) return TownSays.Nods;
        float off = (at - goods[i].at).magnitude;
        if (off > OwedAt)
        {
            (o.now, o.away) = (Now.Gone, true);
            if (o.given) return TownSays.Nods;
            if (!owed.TryGetValue(crew, out var list)) owed[crew] = list = new List<int>();
            list.Add(i);
            return TownSays.Remembers;
        }
        if (off <= CallsAt || o.given || o.called || !o.seen) return TownSays.Nods;
        o.called = true;
        return TownSays.CallsAfterYou;
    }

    public static bool Sees(Vector3 good, Vector3 person, float faces)
    {
        var to = good - person;
        return to.magnitude <= SeesWithin && Mathf.Abs(to.y) < 2.5f && Mathf.Abs(Mathf.DeltaAngle(faces, Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg)) < 110f;
    }
}
