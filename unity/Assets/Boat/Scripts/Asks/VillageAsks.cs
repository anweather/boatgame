using System;
using System.Collections.Generic;
using UnityEngine;

// One village's ask board and its giving mat (#1554, #1728, D25), the same for every village and handed which one it is of: the day's board, laid within what this village's own chest can spare beside all it has promised; what hangs on its pegs (what it asks for itself, and a parcel come from another village once it lies here, since that is where it is paid); what may be laid on its mat and what lies given there, for the eye alone, until the day turns. What an ask on a peg is to a board is HungAsk's to say. A parcel, and a thing the village has none of, is asked for what it can spare when that is less than the way is worth, and never for less than Least; any other ask it cannot pay whole is not hung. For what lies over the water home pays out of its reserve too, since the trade ship fills it again in some days: a home short of coins else had next to nothing for the longest ways. While home is still (CrewAsks.still) its board stays bare and nobody asks for a parcel, since nobody is there to have it.
public readonly struct GivenThing
{
    public readonly string good;
    public readonly Vector3 at;
    public readonly float yaw;

    public GivenThing(string good, Vector3 at, float yaw)
    {
        this.good = good;
        this.at = at;
        this.yaw = yaw;
    }
}

public sealed class VillageAsks
{
    public const int MostEach = 8, MostFish = 4, FirstFish = 2, Least = 12, NewWayShareMilli = 400;

    public static readonly string[] Kinds = { "gather", "catch", FetchAsk.Kind }, WithParcels = { "gather", "catch", FetchAsk.Kind, CarryAsk.Kind };

    const string Later = ":later";

    public readonly int place;
    public readonly List<Ask> board = new();
    public readonly List<GivenThing> given = new();
    public int day = -1;

    readonly CrewAsks crew;
    readonly AskTerms terms;
    int promised;

    public VillageAsks(CrewAsks crew, int place)
    {
        this.crew = crew;
        this.place = place;
        terms = new AskTerms { kinds = SomebodyNear() ? WithParcels : Kinds, mostEach = MostEach, covers = Covers };
        terms.mostOf["catch"] = MostFish;
    }

    bool SomebodyNear()
    {
        foreach (int other in crew.sea.Near(place, int.MaxValue))
            if (crew.sea.Peopled(other)) return true;
        return false;
    }

    public Settlement Village => crew.economy.At(place);

    public bool Turns(int today)
    {
        if (today <= day) return false;
        day = today;
        given.Clear();
        promised = Promised();
        board.Clear();
        if (crew.still && place == HomeSea.Home) return true;
        if (crew.eachToAnotherShore)
        {
            terms.sends = shore => shore == HomeSea.Home || place == HomeSea.Home && shore == crew.shore.today && !(Sending is { } sends && sends.TheOneFarAsk);
            terms.mostOf["catch"] = crew.jobs == 0 ? FirstFish : MostFish;
            terms.ways = shore => place == HomeSea.Home ? crew.shore.Ways(shore) : 1;
            terms.stock = good => place == HomeSea.Home && !crew.shore.Asked(good) ? int.MaxValue : 0;
        }
        board.AddRange(Laid());
        if (Sending is { } sending) board.AddRange(sending.Laid(day, Covers));
        return true;
    }

    SendsOut Sending => place == HomeSea.Home && crew.eachToAnotherShore && crew.jobs > 0 ? crew.sending : null;

    List<Ask> Laid()
    {
        var laid = AskBoard.For(crew.worldSeed, place, day, crew.sea, AskBoard.Slots, crew.pace, terms);
        foreach (var a in laid)
        {
            HungAsk.GivingIsAll(a);
            Sending?.Names(a);
        }
        return laid;
    }

    public void HangsOneOverTheWater()
    {
        promised = Promised();
        foreach (var a in board)
            if (a.state == AskState.Offered) promised += a.reward.coins;
        foreach (var a in Laid())
        {
            if (!crew.shore.OverTheWater(a.steps[a.steps.Count - 1].what)) continue;
            a.id += Later;
            board.Add(a);
        }
    }

    int Promised()
    {
        int sum = 0;
        foreach (var a in crew.journal.asks)
            if (a.giver == place && HungAsk.Owed(a)) sum += a.reward.coins;
        return sum;
    }

    bool Covers(Ask ask)
    {
        var economy = crew.economy;
        if (Parcels.Is(ask) && crew.still) return false;
        if (Parcels.Is(ask) && crew.journal.asks.Exists(a => a.giver == place && Parcels.Is(a) && HungAsk.Owed(a))) return false;
        int reserve = economy.reserveMilli;
        if (FromTheReserve(ask)) economy.reserveMilli = 0;
        economy.askShareMilli = NewWay ? NewWayShareMilli : Economy.AskShareMilli;
        bool tooDear = economy.Offer(ask) > 0;
        int spare = economy.Spare(Village);
        economy.askShareMilli = Economy.AskShareMilli;
        economy.reserveMilli = reserve;
        if (economy.SellsItself(ask) || tooDear && !(MustHave(ask) && ask.reward.coins >= Least)) return false;
        if (promised + ask.reward.coins > spare) return false;
        promised += ask.reward.coins;
        return true;
    }

    bool NewWay => crew.eachToAnotherShore && place == HomeSea.Home && crew.shore.today != NextShore.None && crew.shore.Ways(crew.shore.today) > 1;

    bool FromTheReserve(Ask ask) => crew.eachToAnotherShore && place == HomeSea.Home && (SendsOut.Is(ask) || crew.shore.OverTheWater(ask.steps[ask.steps.Count - 1].what));

    bool MustHave(Ask ask) => Parcels.Is(ask) || SendsOut.Is(ask) || ask.archetype == FetchAsk.Kind && Village.Stock(ask.steps[ask.steps.Count - 1].what) == 0;

    public int Owing
    {
        get
        {
            int owed = Promised();
            foreach (var a in board)
                if (HungAsk.Hangs(a) && !crew.journal.asks.Contains(a)) owed += a.reward.coins;
            return owed;
        }
    }

    public int Unpromised => Math.Max(0, crew.economy.Spare(Village) - Owing);

    public List<Ask> Hanging()
    {
        var hanging = new List<Ask>();
        foreach (var a in crew.journal.asks)
            if (!board.Contains(a) && HungAsk.HangsAt(a, place)) hanging.Add(a);
        foreach (var a in board)
            if (HungAsk.HangsAt(a, place)) hanging.Add(a);
        return hanging;
    }

    Ask For(string good, double now) => crew.journal.asks.Find(a => HungAsk.Awaits(a, good, place, now));

    public bool Wants(string good, double now) => For(good, now) != null;

    public bool Give(string good, double gotAt, double now, Vector3 at, float yaw)
    {
        if (Goods.Spoiled(good, gotAt, now) || crew.Tell(new Deed(DeedKind.Gave, good, place, 1, now)) != 1) return false;
        given.Add(new GivenThing(good, at, yaw));
        return true;
    }

    public Ask ParcelComing(double now) => For(Parcels.Good, now);

    public Ask ParcelSent => crew.journal.asks.Find(a => a.giver == place && a.state == AskState.Taken && Parcels.Is(a));
}
