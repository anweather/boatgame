using System.Collections.Generic;

// The asks a place offers on a day (D25), and the crew's journal of the asks they took. The board is a sum of the seed, the place and the day (D2): every machine and every visit that day sees the same asks. The journal takes the game's deeds, moves the asks along, lets a lapsed one fail, and pays a done one into a hoard when the crew is back at the asker's place.
public static class AskBoard
{
    public const int Slots = 3;

    public static List<Ask> For(int worldSeed, int place, int day, IAskWorld world, int slots = Slots, AskPace pace = null)
    {
        var asks = new List<Ask>();
        float total = 0f;
        foreach (var a in Archetype.All) total += a.Weight;
        for (int slot = 0; slot < slots; slot++)
        {
            var s = new AskSeed(worldSeed, place, day, slot, pace);
            float pick = s.U(0) * total;
            int first = 0;
            for (; first < Archetype.All.Length - 1; first++)
            {
                pick -= Archetype.All[first].Weight;
                if (pick < 0f) break;
            }
            for (int k = 0; k < Archetype.All.Length; k++)
            {
                var ask = Archetype.All[(first + k) % Archetype.All.Length].Make(s, world);
                if (ask == null || asks.Exists(x => x.archetype == ask.archetype)) continue;
                asks.Add(ask);
                break;
            }
        }
        return asks;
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

    public bool Claim(Ask ask, int at, Hoard into)
    {
        if (ask.state != AskState.Done || at != ask.giver) return false;
        into.Receive(ask.reward);
        ask.state = AskState.Paid;
        return true;
    }

    public int Claim(Ask ask, int at, Hoard into, Hoard giversChest)
    {
        if (ask.state != AskState.Done || at != ask.giver) return -1;
        int paid = System.Math.Min(ask.reward.coins, giversChest.coins);
        giversChest.MoveCoins(into, paid);
        foreach (var g in ask.reward.goods) giversChest.MoveGood(into, g.Key, System.Math.Min(g.Value, giversChest.Has(g.Key)));
        ask.state = AskState.Paid;
        return paid;
    }

    public int Standing(int place)
    {
        int sum = 0;
        foreach (var a in asks)
            if (a.state == AskState.Paid && a.giver == place) sum += a.reward.standing;
        return sum;
    }
}
