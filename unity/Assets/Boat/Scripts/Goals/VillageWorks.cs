using System.Collections.Generic;

// The village's works (K27, D6, D25: "the village's growth"): a ladder of six things home builds when a crew pays coins and goods into them, each only after the one below, each something seen and something useful. The coins go into the village's chest (the builders are its people), so the world stays closed; the goods go into the building. The smokehouse smokes fresh fish into salted fish, the loom house doubles what each weaver weaves, the signal fire burns on the headland at night, the longhouse gives room for more people and they come, the shipwright's shed mends boats in half the time, and the dredged quay lets the ship lie alongside and a trade ship call on a lane to the nearest city, fitted out from the village's chest. A built work is kept up (K28): each day it owes its keepers a share of what it cost (upkeepMilli of its coins), paid into the village's chest by whoever keeps it; owed more than idleAfterDays of it, it stands idle (no smoke, the loom still, the shed shut) until paid up, and is never lost.
public enum VillageWork
{
    Smokehouse,
    LoomHouse,
    SignalFire,
    Longhouse,
    ShipwrightsShed,
    DredgedQuay,
}

public sealed class WorkPlan
{
    public VillageWork work;
    public int coins;
    public (string good, int count)[] goods;
    public string seen, useful;
}

public sealed class VillageWorks
{
    public const int SmokesADay = 12, LoomTimes = 2, LonghouseRoom = 3, ShedDivides = 2, UpkeepMilli = 10, IdleAfterDays = 5;

    public static readonly WorkPlan[] Ladder =
    {
        new WorkPlan { work = VillageWork.Smokehouse, coins = 100, goods = new[] { ("timber", 2), ("salt", 4) }, seen = "smoke over a hut by the dock and fish on racks", useful = "fresh fish smoked into salted fish, food that keeps for a voyage and sells" },
        new WorkPlan { work = VillageWork.LoomHouse, coins = 200, goods = new[] { ("timber", 4), ("flax", 8) }, seen = "a roofed loom by the huts and sailcloth drying on lines", useful = "each weaver weaves twice the sailcloth" },
        new WorkPlan { work = VillageWork.SignalFire, coins = 300, goods = new[] { ("timber", 3), ("resin", 6) }, seen = "a fire on the headland every night, seen from far out", useful = "a light to steer home by at night" },
        new WorkPlan { work = VillageWork.Longhouse, coins = 600, goods = new[] { ("timber", 8), ("resin", 4), ("sailcloth", 2) }, seen = "a long hall beside the huts, more smoke and more people on the beach", useful = "room for more people, and they come: more fishers, growers, weavers and boatwrights" },
        new WorkPlan { work = VillageWork.ShipwrightsShed, coins = 1000, goods = new[] { ("timber", 10), ("resin", 6) }, seen = "a shed and a slipway with a hull on it", useful = "boats mended at home in half the time, for half the shipwright's pay" },
        new WorkPlan { work = VillageWork.DredgedQuay, coins = 2000, goods = new[] { ("timber", 20), ("resin", 10), ("salt", 6) }, seen = "a stone quay and a dredged channel, the ship lying alongside", useful = "the ship lies at home's quay, not at anchor off it, and a trade ship calls on a lane to the nearest city" },
    };

    public readonly int place;
    public readonly int quayLaneTo;
    public readonly int[] coinsIn = new int[Ladder.Length];
    public readonly SortedDictionary<string, int>[] goodsIn = new SortedDictionary<string, int>[Ladder.Length];
    public readonly int[] builtOn = new int[Ladder.Length];
    public bool wornInDay = true;
    public int upkeepMilli = UpkeepMilli, idleAfterDays = IdleAfterDays, owed, upkeepMilliOwed;

    public VillageWorks(int place, int quayLaneTo = -1)
    {
        this.place = place;
        this.quayLaneTo = quayLaneTo;
        for (int k = 0; k < Ladder.Length; k++)
        {
            goodsIn[k] = new SortedDictionary<string, int>(System.StringComparer.Ordinal);
            builtOn[k] = -1;
        }
    }

    public bool Built(VillageWork work) => builtOn[(int)work] >= 0;

    public bool Working(VillageWork work) => Built(work) && !Idle;

    public int UpkeepADayMilli
    {
        get
        {
            long sum = 0;
            for (int k = 0; k < Ladder.Length; k++)
                if (builtOn[k] >= 0) sum += (long)Ladder[k].coins * upkeepMilli;
            return (int)sum;
        }
    }

    public bool Idle => owed > 0 && (long)owed * 1000 > (long)UpkeepADayMilli * idleAfterDays;

    public void Wear()
    {
        upkeepMilliOwed += UpkeepADayMilli;
        owed += upkeepMilliOwed / 1000;
        upkeepMilliOwed %= 1000;
    }

    public int KeepUp(Hoard from, Settlement home, int most = int.MaxValue)
    {
        int n = System.Math.Min(owed, System.Math.Min(most, from.coins));
        if (n <= 0 || !from.MoveCoins(home.chest, n, "upkeep of the works")) return 0;
        owed -= n;
        return n;
    }

    public int Next
    {
        get
        {
            for (int k = 0; k < Ladder.Length; k++)
                if (builtOn[k] < 0) return k;
            return -1;
        }
    }

    public int CoinsWanted(int k) => k < 0 ? 0 : Ladder[k].coins - coinsIn[k];

    public int GoodsWanted(int k, string good)
    {
        if (k < 0) return 0;
        foreach (var g in Ladder[k].goods)
            if (g.good == good) return g.count - (goodsIn[k].TryGetValue(good, out var n) ? n : 0);
        return 0;
    }

    public bool Ready(int k)
    {
        if (CoinsWanted(k) > 0) return false;
        foreach (var g in Ladder[k].goods)
            if (GoodsWanted(k, g.good) > 0) return false;
        return true;
    }

    public int PayIn(Hoard from, Settlement home, int coins)
    {
        int k = Next;
        int n = System.Math.Min(coins, System.Math.Min(CoinsWanted(k), from.coins));
        if (n <= 0 || !from.MoveCoins(home.chest, n)) return 0;
        coinsIn[k] += n;
        return n;
    }

    public int GiveIn(Hoard from, string good, int count)
    {
        int k = Next;
        int n = System.Math.Min(count, System.Math.Min(GoodsWanted(k, good), from.Has(good)));
        if (n <= 0 || !from.Take(good, n)) return 0;
        goodsIn[k][good] = (goodsIn[k].TryGetValue(good, out var had) ? had : 0) + n;
        return n;
    }

    public VillageWork? Raise(Economy economy, Settlement home)
    {
        int k = Next;
        if (k < 0 || !Ready(k)) return null;
        builtOn[k] = economy.day;
        var work = Ladder[k].work;
        if (work == VillageWork.Longhouse) home.Grow(LonghouseRoom);
        if (work == VillageWork.DredgedQuay && quayLaneTo >= 0 && economy.At(quayLaneTo) != null)
        {
            var ship = economy.Lane(place, quayLaneTo, 0);
            home.chest.MoveCoins(ship.strongbox, System.Math.Min(Trader.Float, economy.Spare(home)), "fitting out the quay's trade ship");
        }
        return work;
    }

    public static void Smoke(Settlement s)
    {
        if (!s.Has(VillageWork.Smokehouse)) return;
        int left = SmokesADay;
        foreach (var f in s.fish)
        {
            int n = System.Math.Min(left, s.chest.Has(f));
            if (n <= 0) continue;
            s.chest.Take(f, n);
            s.chest.Add("salted fish", n);
            left -= n;
        }
    }
}
