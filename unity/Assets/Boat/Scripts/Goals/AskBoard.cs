using System.Collections.Generic;

// The asks a place offers on a day (D25; and since K29 a few more lying close, within a raft's reach: gathering on its own shore, a feast's catch, a fetch or a carry near by), and the crew's journal of the asks they took. The board is a sum of the seed, the place and the day (D2): every machine and every visit that day sees the same asks. It is where the place's people hang their tokens: each ask is one person's need, and the talk (AskGivers, K32) names who gives it in Ask.by. The journal takes the game's deeds, moves the asks along, lets a lapsed one fail, pays a done one into a hoard when the crew is back at the asker's place, hangs a given-up one back, and puts a settled one away with only its standing kept. What nobody can do yet is on no board, and what needs a better boat waits for it (Archetype.Waits, #1641). A board may be laid on terms (AskTerms, #1554): for the boat the crew has, the first asks within its reach, only some kinds, no more than so many of a thing, and each count cut until its giver can pay; and told which shores the crew has walked, its first ask leads to one it has not, if any lies near enough (Unwalked).
public static class AskBoard
{
    public const int Slots = 3;

    public static List<Ask> For(int worldSeed, int place, int day, IAskWorld world, int slots = Slots, AskPace pace = null, AskTerms terms = null)
    {
        pace ??= AskPace.Default;
        terms ??= AskTerms.Any;
        var all = terms.Of(Archetype.All);
        var close = terms.Of(Archetype.Near);
        float reachKm = terms.ReachKm(pace);
        var asks = new List<Ask>();
        for (int slot = 0; slot < slots; slot++)
        {
            var ask = slot == 0 && terms.walked != null ? LeadsOut(all, worldSeed, place, day, world, pace, terms) : null;
            ask ??= Draw(all, new AskSeed(worldSeed, place, day, slot, pace, reachKm, int.MaxValue, terms.stock), world, terms, x => asks.Exists(y => y.archetype == x.archetype));
            if (ask != null) asks.Add(ask);
        }
        var near = new List<Ask>();
        for (int k = 0; k < pace.nearAsks; k++)
        {
            var ask = Draw(close, new AskSeed(worldSeed, place, day, slots + k, pace, pace.nearKm, int.MaxValue, terms.stock), world, terms, x => asks.Exists(y => Same(x, y)) || near.Exists(y => Same(x, y)));
            if (ask != null) near.Add(ask);
        }
        asks.AddRange(near);
        return asks;
    }

    static Ask LeadsOut(Archetype[] all, int worldSeed, int place, int day, IAskWorld world, AskPace pace, AskTerms terms) =>
        Draw(all, new AskSeed(worldSeed, place, day, 0, pace, terms.leadsKm, int.MaxValue, terms.stock), new Unwalked(world, terms.walked), terms, x => !x.steps.Exists(s => s.where >= 0 && s.where != place && !terms.walked(s.where)));

    static bool Same(Ask a, Ask b) => a.archetype == b.archetype && a.steps.Count > 0 && b.steps.Count > 0 && a.steps[0].what == b.steps[0].what && a.steps[a.steps.Count - 1].where == b.steps[b.steps.Count - 1].where;

    static Ask Draw(Archetype[] kinds, AskSeed s, IAskWorld world, AskTerms terms, System.Func<Ask, bool> taken)
    {
        if (kinds.Length == 0) return null;
        float total = 0f;
        foreach (var a in kinds) total += a.Weight;
        float pick = s.U(0) * total;
        int first = 0;
        for (; first < kinds.Length - 1; first++)
        {
            pick -= kinds[first].Weight;
            if (pick < 0f) break;
        }
        for (int k = 0; k < kinds.Length; k++)
        {
            var kind = kinds[(first + k) % kinds.Length];
            var ask = kind.Make(s.AtMost(terms.Most(kind)), world);
            if (ask == null || taken(ask)) continue;
            ask = Covered(kind, s, world, terms, ask);
            if (ask != null) return ask;
        }
        return null;
    }

    static Ask Covered(Archetype kind, AskSeed s, IAskWorld world, AskTerms terms, Ask ask)
    {
        if (terms.covers == null) return ask;
        int count = ask.steps[0].need;
        while (!terms.covers(ask))
        {
            if (--count < 1) return null;
            ask = kind.Make(s.AtMost(count), world);
        }
        return ask;
    }
}

public sealed class Journal
{
    public readonly SortedDictionary<int, int> standings = new();
    public readonly List<Ask> asks = new();
    public readonly List<Deed> deeds = new();

    public bool Take(Ask ask, double now)
    {
        if (ask.state != AskState.Offered || asks.Exists(a => a.id == ask.id)) return false;
        ask.until = ask.DueBy(now);
        ask.state = AskState.Taken;
        asks.Add(ask);
        return true;
    }

    public bool GiveUp(Ask ask)
    {
        if (ask.state != AskState.Taken || !asks.Remove(ask)) return false;
        ask.state = AskState.Offered;
        if (!double.IsPositiveInfinity(ask.lasts)) ask.until = double.PositiveInfinity;
        return true;
    }

    public bool PutAway(Ask ask)
    {
        if (ask.state != AskState.Paid && ask.state != AskState.Failed || !asks.Remove(ask)) return false;
        Stands(ask.giver, ask.StandingWith(ask.giver));
        if (ask.PaysAt != ask.giver) Stands(ask.PaysAt, ask.StandingWith(ask.PaysAt));
        return true;
    }

    public void Stands(int place, int more)
    {
        if (more != 0) standings[place] = (standings.TryGetValue(place, out var had) ? had : 0) + more;
    }

    public List<Ask> Record(Deed deed)
    {
        deeds.Add(deed);
        var moved = new List<Ask>();
        foreach (var a in asks)
            if (a.Take(deed)) moved.Add(a);
        return moved;
    }

    public List<Ask> Lapse(double now)
    {
        var failed = new List<Ask>();
        foreach (var a in asks)
            if (a.Lapse(now)) failed.Add(a);
        return failed;
    }

    public float standingTimes = 1f;
    public int deliveredStanding;

    public bool Claim(Ask ask, int at, Hoard into)
    {
        if (ask.state != AskState.Done || at != ask.PaysAt) return false;
        into.Receive(ask.reward);
        Paid(ask);
        return true;
    }

    public int Claim(Ask ask, int at, Hoard into, Hoard giversChest) => Claim(ask, at, into, giversChest, out _);

    public int Claim(Ask ask, int at, Hoard into, Hoard giversChest, out Reward given)
    {
        given = null;
        if (ask.state != AskState.Done || at != ask.PaysAt) return -1;
        given = new Reward { coins = System.Math.Min(ask.reward.coins, giversChest.coins) };
        giversChest.MoveCoins(into, given.coins);
        foreach (var g in ask.reward.goods)
        {
            int n = System.Math.Min(g.Value, giversChest.Has(g.Key));
            giversChest.MoveGood(into, g.Key, n);
            if (n > 0) given.goods.Add(new KeyValuePair<string, int>(g.Key, n));
        }
        Paid(ask);
        return given.coins;
    }

    void Paid(Ask ask)
    {
        ask.state = AskState.Paid;
        ask.standingGot = (int)System.Math.Round(ask.reward.standing * standingTimes);
        ask.standingThere = ask.PaysAt != ask.giver ? deliveredStanding : 0;
    }

    public int Standing(int place)
    {
        int sum = standings.TryGetValue(place, out var had) ? had : 0;
        foreach (var a in asks) sum += a.StandingWith(place);
        return sum;
    }
}
