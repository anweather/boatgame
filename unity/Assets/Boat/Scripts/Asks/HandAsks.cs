using System;
using System.Collections.Generic;

// The jobs home's people give from their own hands (#1567), beside the board's: two or three a day, each one person's own lack (Errands says who and of what), offered when somebody raises a hand to them, taken by closing on the token in their palm, done by bringing the thing to their hand or their mat, and paid out of their own purse, never the village's chest. A job is laid only when its pay is already in that purse: what is short comes out of what home can spare that day, as their share of it, so what they promise they have. One person has one job at a time; one not taken is gone with the day, one taken stays until it is done or its time is out, and its coins then stay in their purse. What is given to them as a gift goes into the same purse. Every coin of theirs is among the economy's.
public sealed class HandAsks
{
    public const string Head = "hand/";
    public const int Standing = 1;

    public readonly SortedDictionary<int, Hoard> purses = new();
    public readonly List<Ask> all = new();
    public int day = -1;

    readonly CrewAsks asks;

    public HandAsks(CrewAsks asks) => this.asks = asks;

    public static int PersonOf(Ask ask) => ask != null && ask.id.StartsWith(Head, StringComparison.Ordinal) ? Number(ask.id, ask.id.LastIndexOf('/') + 1) : -1;

    static int Number(string text, int from)
    {
        if (from >= text.Length) return -1;
        int n = 0;
        for (int i = from; i < text.Length; i++)
        {
            if (text[i] < '0' || text[i] > '9') return -1;
            n = n * 10 + (text[i] - '0');
        }
        return n;
    }

    public Hoard Purse(int person)
    {
        if (purses.TryGetValue(person, out var purse)) return purse;
        purses[person] = purse = new Hoard(HoardKind.Purse);
        asks.economy.ledger.Name(purse, $"villager {person}");
        return purse;
    }

    public Ask Find(string id) => all.Find(a => a.id == id);

    public Ask Of(int person)
    {
        foreach (var a in all)
            if (PersonOf(a) == person && Open(a)) return a;
        return null;
    }

    static bool Open(Ask a) => a.state is AskState.Offered or AskState.Taken or AskState.Done;

    public bool Lay(int today, IEnumerable<Ask> wanted)
    {
        if (today <= day || asks.still) return false;
        day = today;
        all.RemoveAll(a => a.state is not (AskState.Taken or AskState.Done));
        foreach (var ask in wanted)
        {
            int person = PersonOf(ask);
            if (person < 0 || Of(person) != null || !Funded(person, ask.reward.coins)) continue;
            all.Add(ask);
        }
        return true;
    }

    bool Funded(int person, int pay)
    {
        var purse = Purse(person);
        int lacks = pay - purse.coins;
        return lacks <= 0 || lacks <= asks.Unpromised && asks.Home.chest.MoveCoins(purse, lacks, "their share of the day");
    }

    public bool Lapse(double now)
    {
        bool any = false;
        foreach (var a in all) any |= a.Lapse(now);
        return any | all.RemoveAll(a => a.state == AskState.Failed || a.state == AskState.Offered && now > a.until) > 0;
    }

    public bool Take(Ask ask, string player, double now)
    {
        if (ask == null || !all.Contains(ask) || ask.state != AskState.Offered || now > ask.until) return false;
        (ask.until, ask.offered) = (Math.Max(now, ask.offered) + ask.until - ask.offered, Math.Max(now, ask.offered));
        ask.state = AskState.Taken;
        asks.takers[ask.id] = player ?? "";
        asks.shore.Took(ask);
        return true;
    }

    public bool GiveUp(Ask ask)
    {
        if (ask == null || !all.Contains(ask) || ask.state != AskState.Taken) return false;
        ask.state = AskState.Offered;
        asks.takers.Remove(ask.id);
        return true;
    }

    public bool Wants(int person, string good, double now) => Of(person) is { state: AskState.Taken } a && now <= a.until && a.steps.Exists(s => s.what == good && !s.Done);

    public bool Give(int person, string good, double gotAt, double now)
    {
        if (!Wants(person, good, now) || Goods.Spoiled(good, gotAt, now)) return false;
        var job = Of(person);
        if (!job.Take(new Deed(DeedKind.Gave, good, job.steps.Find(x => x.what == good && !x.Done).where, 1, now))) return false;
        if (Array.IndexOf(HomeStall.Takes, good) >= 0) asks.Home.chest.Add(good, 1);
        return true;
    }

    public int Gift(int person, string player)
    {
        if (person < 0) return 0;
        var from = asks.Purse(player);
        int coins = Math.Min(CrewHoards.AHandful, from.coins);
        return coins > 0 && from.MoveCoins(Purse(person), coins, "a gift") ? coins : 0;
    }

    public int Pay(Ask ask, string player)
    {
        if (ask == null || !all.Contains(ask) || ask.state != AskState.Done) return 0;
        if (!Purse(PersonOf(ask)).MoveCoins(asks.Purse(player), ask.reward.coins, "a job from their hand")) return 0;
        ask.state = AskState.Paid;
        all.Remove(ask);
        asks.takers.Remove(ask.id);
        asks.journal.Stands(HomeSea.Home, Standing);
        asks.shore.Paid(asks.jobs++ == 0);
        KeepSoon.Ask("a job paid");
        return ask.reward.coins;
    }
}
