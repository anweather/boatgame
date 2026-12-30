using System;
using System.Collections.Generic;
using UnityEngine;

// Home's asks in play (#1554, D25), one a crew, kept by the host: home's closed economy, the crew's journal, the crew's own coins (CrewHoards), the stall (HomeStall), the city's yard where the ship is built (ShipCity, when the game hands it in; Quote, PayTheYard, BeginOnTheirWord and SettleWithTheWright are a player at the yard), what the village gives (VillageGift: the cloth it lays on the board of an evening, in the purse of whoever takes it) and each village's own board and what it has promised (VillageAsks), home's from the start and another's once it is open. Advance steps the economy each game day, lets asks lapse and has each village lay its day's board; Take, GiveUp, Tell and Collect are the hand on a token, the thing on the mat and the coins from the giver's own chest into the purse of whoever collects. A thing given is counted once, to the ask soonest due, and goes into the chest of the village it is given at (a chart shown at the board stays the crew's, a parcel goes to whoever it is for); for a thing gathered or caught the giving is the whole ask, so it may be laid two at a time and in any order. A day that has turned puts the settled asks away, their standing kept, so what is saved does not grow. A parcel (Parcels) is taken at one village's board and paid at the other's; lost, it is owned up to at the board it came from and nothing is held against anybody (OwnUp). Which island it sends a crew to see, and that a chart's ask starts from what is drawn already, is SendsOut's, when play sets it (sending). What home's people ask from their own hands is kept beside it all (HandAsks) and is never on the board.
public sealed class CrewAsks
{
    public const int ReserveMilli = 250;

    public readonly int worldSeed;
    public readonly IAskWorld sea;
    public readonly AskPace pace;
    public readonly Economy economy;
    public readonly Journal journal = new();
    public readonly CrewHoards hoards;
    public readonly HandAsks hands;
    public readonly SlipPay bench;
    public readonly HomeStall stall;
    public readonly Shipyard yard;
    public readonly SortedDictionary<int, IStall> stalls = new();
    public readonly VillageGift gift = new();
    public readonly SortedDictionary<int, VillageAsks> villages = new();
    public readonly Dictionary<string, string> takers = new(StringComparer.Ordinal);
    public int day = -1, jobs, gullDay = -1;
    public bool givesTheRaft, eachToAnotherShore;
    bool stilled;

    public bool still
    {
        get => stilled;
        set
        {
            if (stilled == value) return;
            stilled = value;
            if (!stilled) return;
            HomesAsks.board.Clear();
            hands.all.RemoveAll(a => a.state == AskState.Offered);
        }
    }

    public readonly NextShore shore;
    public SendsOut sending;
    public readonly SortedDictionary<int, string> questions = new();
    public readonly RaftEarned raft = new();

    public CrewAsks(int worldSeed, IAskWorld sea, AskPace pace = null, ShipCity city = null)
    {
        this.worldSeed = worldSeed;
        this.sea = sea;
        this.pace = pace ?? AskPace.Default;
        economy = new Economy(worldSeed) { reserveMilli = ReserveMilli, paysInKind = false };
        hoards = new CrewHoards(economy);
        hands = new HandAsks(this);
        shore = new NextShore(this);
        bench = new SlipPay(this);
        stalls[HomeSea.Home] = stall = new HomeStall(this);
        economy.Add(Settlement.Home(worldSeed, HomeSea.Home, sea.GoodsOf(HomeSea.Home), sea.FishOf(HomeSea.Home)));
        if (city != null)
        {
            economy.Add(Settlement.Make(worldSeed, city.place, SettlementKind.City, city.goods, city.fish));
            yard = new Shipyard(city.place, null, null, city.offer) { wordFrom = HomeSea.Home };
            economy.Lane(HomeSea.Home, city.place);
        }
        economy.onTheStall = (s, good) => s == Home ? stall.Spare(good) : s.Stock(good) - Trader.LeavesStock;
        villages[HomeSea.Home] = new VillageAsks(this, HomeSea.Home);
    }

    public NearCounter OpenNear()
    {
        if (stalls.TryGetValue(NearStall.Place, out var open)) return (NearCounter)open;
        var near = new NearCounter(this);
        stalls[NearStall.Place] = near;
        villages[NearStall.Place] = new VillageAsks(this, NearStall.Place);
        return near;
    }

    public VillageAsks HomesAsks => villages[HomeSea.Home];

    public VillageAsks AsksOf(int place) => villages.TryGetValue(place, out var asks) ? asks : null;

    public List<Ask> board => HomesAsks.board;

    public List<Ask> Hanging() => HomesAsks.Hanging();

    public int Unpromised => HomesAsks.Unpromised;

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
        if (today > day)
        {
            if (day < 0) economy.day = today;
            else
                while (economy.day < today)
                {
                    economy.Day();
                    stall.Day();
                }
            day = today;
            PutAwaySettled();
            if (eachToAnotherShore) shore.Turns(day);
        }
        foreach (var v in villages.Values) changed |= v.Turns(day);
        return changed;
    }

    void PutAwaySettled()
    {
        journal.deeds.Clear();
        foreach (var a in journal.asks.ToArray())
            if (journal.PutAway(a)) takers.Remove(a.id);
        journal.asks.Sort(OldestFirst);
    }

    public Ask Find(string id)
    {
        foreach (var v in villages.Values)
            if (v.board.Find(a => a.id == id) is { } hung) return hung;
        return journal.asks.Find(a => a.id == id) ?? hands.Find(id);
    }

    public bool PaidToday(string good) => journal.asks.Exists(a => a.state == AskState.Paid && a.giver == HomeSea.Home && a.steps[a.steps.Count - 1].what == good);

    public bool OnABoard(Ask ask) => AsksOf(ask.giver) is { } village && village.board.Contains(ask);

    public string TakerOf(Ask ask) => takers.TryGetValue(ask.id, out var player) ? player : null;

    public bool Take(Ask ask, string player, double now)
    {
        if (ask == null || !OnABoard(ask) || now > ask.until || !journal.Take(ask, now)) return false;
        takers[ask.id] = player ?? "";
        shore.Took(ask);
        sending?.CatchesUp(ask);
        return true;
    }

    public HashSet<string> NotFromAHand()
    {
        var not = new HashSet<string>();
        foreach (var a in Hanging())
            foreach (var s in a.steps)
                if (!eachToAnotherShore || !shore.OverTheWater(s.what)) not.Add(s.what);
        if (!eachToAnotherShore) return not;
        foreach (int place in sea.Near(HomeSea.Home, int.MaxValue))
            foreach (string good in sea.GoodsOf(place))
                if (shore.OverTheWater(good) && !shore.Asked(good)) not.Add(good);
        return not;
    }

    public bool GiveUp(Ask ask)
    {
        if (ask == null || !journal.GiveUp(ask)) return false;
        takers.Remove(ask.id);
        return true;
    }

    public bool OwnUp(Ask ask)
    {
        if (!Parcels.Is(ask) || ask.state != AskState.Taken) return false;
        ask.state = AskState.Failed;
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
        if (deed.what != ChartDeeds.ChartGood && deed.what != Parcels.Good) economy.At(deed.where)?.chest.Add(deed.what, taken);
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

    public int Collect(Ask ask, string player, int at = HomeSea.Home)
    {
        int paid = ask == null || ask.state != AskState.Done ? -1 : economy.Claim(journal, ask, at, Purse(player));
        if (paid >= 0) sending?.Paid(ask);
        if (paid >= 0) shore.Paid(jobs++ == 0);
        if (paid >= 0) KeepSoon.Ask("a job paid");
        return paid;
    }

    public bool Give(string good, double gotAt, double now, Vector3 at, float yaw) => HomesAsks.Give(good, gotAt, now, at, yaw);

    public YardQuote Quote(string player, int count = 1) => yard?.Quote(economy, yard.city, journal, Purse(player), count);

    public int PayTheYard(string player, double now, int count = 1) => yard == null ? -1 : yard.Pay(economy, yard.city, journal, Purse(player), Purse(player), now, count);

    public bool VillageGives(double now, float hour)
    {
        if (still || !VillageGift.Evening(hour) || !gift.Wanted(yard, now)) return false;
        return gift.Lay(Home, (Home.chest.coins - HomesAsks.Owing) / 2, now) > 0;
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

    public AskToken Token(Ask ask, double now) => new(ask, now, sending?.Shows(ask));

    public List<AskToken> Tokens(double now) => Hanging().ConvertAll(a => Token(a, now));
}
