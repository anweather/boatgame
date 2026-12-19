using System.Collections.Generic;

// The asks a place offers on a day (D25; and since K29 a few more lying close, within a raft's reach: gathering on its own shore, a feast's catch, a fetch or a carry near by), and the crew's journal of the asks they took. The board is a sum of the seed, the place and the day (D2): every machine and every visit that day sees the same asks. It is where the place's people hang their tokens: each ask is one person's need, and the talk (AskGivers, K32) names who gives it in Ask.by. The journal takes the game's deeds, moves the asks along, lets a lapsed one fail, and pays a done one into a hoard when the crew is back at the asker's place.
public static class AskBoard
{
    public const int Slots = 3;

    public static List<Ask> For(int worldSeed, int place, int day, IAskWorld world, int slots = Slots, AskPace pace = null)
    {
        pace ??= AskPace.Default;
        var asks = new List<Ask>();
        for (int slot = 0; slot < slots; slot++)
        {
            var ask = Draw(Archetype.All, new AskSeed(worldSeed, place, day, slot, pace), world, x => asks.Exists(y => y.archetype == x.archetype));
            if (ask != null) asks.Add(ask);
        }
        var near = new List<Ask>();
        for (int k = 0; k < pace.nearAsks; k++)
        {
            var ask = Draw(Archetype.Near, new AskSeed(worldSeed, place, day, slots + k, pace, pace.nearKm), world, x => asks.Exists(y => Same(x, y)) || near.Exists(y => Same(x, y)));
            if (ask != null) near.Add(ask);
        }
        asks.AddRange(near);
        return asks;
    }

    static bool Same(Ask a, Ask b) => a.archetype == b.archetype && a.steps.Count > 0 && b.steps.Count > 0 && a.steps[0].what == b.steps[0].what && a.steps[a.steps.Count - 1].where == b.steps[b.steps.Count - 1].where;

    static Ask Draw(Archetype[] kinds, AskSeed s, IAskWorld world, System.Func<Ask, bool> taken)
    {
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
            var ask = kinds[(first + k) % kinds.Length].Make(s, world);
            if (ask == null || taken(ask)) continue;
            return ask;
        }
        return null;
    }
}

public sealed class Journal
{
    public readonly List<Ask> asks = new();
    public readonly List<Deed> deeds = new();

    public bool Take(Ask ask, double now)
    {
        if (ask.state != AskState.Offered || asks.Exists(a => a.id == ask.id)) return false;
        ask.state = AskState.Taken;
        asks.Add(ask);
        return true;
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
        int sum = 0;
        foreach (var a in asks) sum += a.StandingWith(place);
        return sum;
    }
}
