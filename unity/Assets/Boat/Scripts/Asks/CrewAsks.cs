using System;
using System.Collections.Generic;
using UnityEngine;

// Home's asks in play (#1554, D25), one a crew, kept by the host: home's closed economy, the crew's journal, the crew's own coins (CrewHoards), the stall (HomeStall), the city's yard where the ship is built (ShipCity, when the game hands it in; Quote, PayTheYard, BeginOnTheirWord and SettleWithTheWright are a player at the yard), what the village gives (VillageGift: the cloth it lays on the board of an evening, in the purse of whoever takes it) and the day's board. Advance steps the economy each game day, lets asks lapse and lays the day's board within what home can pay beside all it has promised; Take, GiveUp, Tell and Collect are the hand on a token, the thing on the mat and the coins from home's chest into the purse of whoever collects. A thing given is counted once, to the ask soonest due, and goes into home's chest (a chart shown at the board stays the crew's); for a thing gathered or caught the giving is the whole ask, so it may be laid two at a time and in any order. A day that has turned puts the settled asks away, their standing kept, so what is saved does not grow. A thing given at the mat (Give) is the village's from then on and lies there, for the eye alone, until the day turns. What home's people ask from their own hands is kept beside it all (HandAsks) and is never on the board.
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

public sealed class CrewAsks
{
    public const int ReserveMilli = 250, MostEach = 8, MostFish = 4;

    public static readonly string[] Kinds = { "gather", "catch", "fetch" };

    public readonly int worldSeed;
    public readonly IAskWorld sea;
    public readonly AskPace pace;
    public readonly Economy economy;
    public readonly Journal journal = new();
    public readonly CrewHoards hoards;
    public readonly HandAsks hands;
    public readonly HomeStall stall;
    public readonly Shipyard yard;
    public readonly SortedDictionary<int, IStall> stalls = new();
    public readonly VillageGift gift = new();
    public readonly List<Ask> board = new();
    public readonly Dictionary<string, string> takers = new(StringComparer.Ordinal);
    public int day = -1, jobs, gullDay = -1;
    public bool givesTheRaft;
    bool stilled;

    public bool still
    {
        get => stilled;
        set
        {
            if (stilled == value) return;
            stilled = value;
            if (!stilled) return;
            board.Clear();
            hands.all.RemoveAll(a => a.state == AskState.Offered);
        }
    }

    public readonly RaftEarned raft = new();
    public readonly List<GivenThing> given = new();

    readonly AskTerms terms;
    int promised;

    public CrewAsks(int worldSeed, IAskWorld sea, AskPace pace = null, ShipCity city = null)
    {
        this.worldSeed = worldSeed;
        this.sea = sea;
        this.pace = pace ?? AskPace.Default;
        economy = new Economy(worldSeed) { reserveMilli = ReserveMilli, paysInKind = false };
        hoards = new CrewHoards(economy);
        hands = new HandAsks(this);
        stalls[HomeSea.Home] = stall = new HomeStall(this);
        economy.Add(Settlement.Home(worldSeed, HomeSea.Home, sea.GoodsOf(HomeSea.Home), sea.FishOf(HomeSea.Home)));
        if (city != null)
        {
            economy.Add(Settlement.Make(worldSeed, city.place, SettlementKind.City, city.goods, city.fish));
            yard = new Shipyard(city.place, null, null, city.offer) { wordFrom = HomeSea.Home };
            economy.Lane(HomeSea.Home, city.place);
        }
        economy.onTheStall = (s, good) => s == Home ? stall.Spare(good) : s.Stock(good) - Trader.LeavesStock;
        terms = new AskTerms { kinds = Kinds, mostEach = MostEach, covers = Covers };
        terms.mostOf["catch"] = MostFish;
    }

    public NearCounter OpenNear()
    {
        if (stalls.TryGetValue(NearStall.Place, out var open)) return (NearCounter)open;
        var near = new NearCounter(this);
        stalls[NearStall.Place] = near;
        return near;
    }

    public Settlement Home => economy.At(HomeSea.Home);

    public SortedDictionary<string, Hoard> purses => hoards.purses;

    public Hoard Purse(string player) => hoards.Purse(player);

    public long Coins
    {
        get
        {
            long sum = economy.Coins(hoards.Kept()) + gift.cloth.coins;
            foreach (var p in hands.purses.Values) sum += p.coins;
            return sum;
        }
    }

    public int DayOf(double world) => (int)Math.Floor(world / pace.DaySeconds);

    public bool Advance(double world)
    {
        bool changed = hands.Lapse(world);
        foreach (var a in journal.asks) changed |= a.Lapse(world);
        int today = DayOf(world);
        if (today <= day) return changed;
        if (day < 0) economy.day = today;
        else
            while (economy.day < today)
            {
                economy.Day();
                stall.Day();
            }
        day = today;
        given.Clear();
        PutAwaySettled();
        LayBoard();
        return true;
    }

    void PutAwaySettled()
    {
        journal.deeds.Clear();
        foreach (var a in journal.asks.ToArray())
            if (journal.PutAway(a)) takers.Remove(a.id);
        journal.asks.Sort(OldestFirst);
    }

    void LayBoard()
    {
        promised = 0;
        foreach (var a in journal.asks) promised += a.reward.coins;
        board.Clear();
        if (still) return;
        board.AddRange(AskBoard.For(worldSeed, HomeSea.Home, day, sea, AskBoard.Slots, pace, terms));
        foreach (var a in board) GivingIsAll(a);
    }

    bool Covers(Ask ask)
    {
        if (economy.SellsItself(ask) || economy.Offer(ask) > 0 || promised + ask.reward.coins > economy.Spare(Home)) return false;
        promised += ask.reward.coins;
        return true;
    }

    static void GivingIsAll(Ask ask)
    {
        var last = ask.steps[ask.steps.Count - 1];
        if (last.kind == DeedKind.Gave && last.where == ask.giver)
            ask.steps.RemoveAll(s => s.what == last.what && (s.kind == DeedKind.Got || s.kind == DeedKind.Caught));
    }

    public int Unpromised
    {
        get
        {
            int owed = 0;
            foreach (var a in Hanging()) owed += a.reward.coins;
            return Math.Max(0, economy.Spare(Home) - owed);
        }
    }

    public Ask Find(string id) => board.Find(a => a.id == id) ?? journal.asks.Find(a => a.id == id) ?? hands.Find(id);

    public string TakerOf(Ask ask) => takers.TryGetValue(ask.id, out var player) ? player : null;

    public List<Ask> Hanging()
    {
        var hanging = new List<Ask>();
        foreach (var a in journal.asks)
            if (!board.Contains(a) && Hangs(a)) hanging.Add(a);
        foreach (var a in board)
            if (Hangs(a)) hanging.Add(a);
        return hanging;
    }

    static bool Hangs(Ask a) => a.state == AskState.Offered || a.state == AskState.Taken || a.state == AskState.Done;

    public bool Take(Ask ask, string player, double now)
    {
        if (ask == null || !board.Contains(ask) || now > ask.until || !journal.Take(ask, now)) return false;
        takers[ask.id] = player ?? "";
        return true;
    }

    public bool GiveUp(Ask ask)
    {
        if (ask == null || !journal.GiveUp(ask)) return false;
        takers.Remove(ask.id);
        return true;
    }

    public int Tell(Deed deed)
    {
        journal.deeds.Add(deed);
        if (deed.kind != DeedKind.Gave)
        {
            int moved = 0;
            foreach (var a in journal.asks)
                if (a.Take(deed)) moved = deed.count;
            return moved;
        }
        int left = deed.count;
        foreach (var a in SoonestDue())
        {
            if (left <= 0) break;
            int before = GivenOf(a, deed);
            a.Take(new Deed(deed.kind, deed.what, deed.where, left, deed.when, deed.who));
            left -= GivenOf(a, deed) - before;
        }
        int taken = deed.count - left;
        if (deed.what != ChartDeeds.ChartGood) economy.At(deed.where)?.chest.Add(deed.what, taken);
        return taken;
    }

    static int GivenOf(Ask ask, Deed deed)
    {
        int given = 0;
        foreach (var s in ask.steps)
            if (s.Counts(deed)) given += s.done;
        return given;
    }

    List<Ask> SoonestDue()
    {
        var due = journal.asks.FindAll(a => a.state == AskState.Taken);
        due.Sort((a, b) => a.until != b.until ? a.until.CompareTo(b.until) : OldestFirst(a, b));
        return due;
    }

    static int OldestFirst(Ask a, Ask b) => a.offered != b.offered ? a.offered.CompareTo(b.offered) : string.CompareOrdinal(a.id, b.id);

    public int Collect(Ask ask, string player)
    {
        int paid = ask == null || ask.state != AskState.Done ? -1 : economy.Claim(journal, ask, HomeSea.Home, Purse(player));
        if (paid >= 0) jobs++;
        if (paid >= 0) KeepSoon.Ask("a job paid");
        return paid;
    }

    public bool Give(string good, double gotAt, double now, Vector3 at, float yaw)
    {
        if (Goods.Spoiled(good, gotAt, now) || Tell(new Deed(DeedKind.Gave, good, HomeSea.Home, 1, now)) != 1) return false;
        given.Add(new GivenThing(good, at, yaw));
        return true;
    }

    public bool Wants(string good, double now) => journal.asks.Exists(a => a.state == AskState.Taken && now <= a.until && a.steps.Exists(s => s.what == good && s.done < s.need));

    public YardQuote Quote(string player, int count = 1) => yard?.Quote(economy, yard.city, journal, Purse(player), count);

    public int PayTheYard(string player, double now, int count = 1) => yard == null ? -1 : yard.Pay(economy, yard.city, journal, Purse(player), Purse(player), now, count);

    public bool VillageGives(double now, float hour)
    {
        if (still || !VillageGift.Evening(hour) || !gift.Wanted(yard, now)) return false;
        int owed = 0;
        foreach (var a in Hanging()) owed += a.reward.coins;
        return gift.Lay(Home, (Home.chest.coins - owed) / 2, now) > 0;
    }

    public int TakeTheCloth(string player)
    {
        int coins = gift.Take(Purse(player));
        Vouched();
        return coins;
    }

    public void Vouched()
    {
        if (yard != null) yard.vouched = gift.Vouches;
    }

    public int BeginOnTheirWord(string player, double now) => yard == null || Quote(player).Total <= Purse(player).coins ? -1 : yard.BeginOnTheirWord(economy, yard.city, journal, Purse(player), now);

    public int SettleWithTheWright(string player) => yard == null ? -1 : yard.Settle(economy, yard.city, Purse(player));

    public List<AskToken> Tokens(double now) => Hanging().ConvertAll(a => new AskToken(a, now));
}
