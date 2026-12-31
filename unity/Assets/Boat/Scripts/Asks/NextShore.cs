using System.Collections.Generic;

// Which shore over the water home's people send a crew to today, by plain rules and no draw (docs/design/studies/first-evenings-jobs): none until the crew has been paid for a job at home, and that same moment one is hung (Paid); then one shore a day: a village it has never been to before any other, since a parcel there and one back pay for the first things of the raft; then the nearest it has not been sent to, so that each lies a little farther than the last; and when all have had their turn, the village every second time, for the parcels, and between them the one it was sent to longest ago. The shore somebody has told the crew of comes before these while the crew has not walked it (Told), if anything is to be had there, so that the way there is paid. Never the shore it was sent to last, unless there is no other and it has had Rests days. A shore has its turn for what a hand can bring from it that home lacks, of several with the same thing only the nearest, since a token does not say which; what home has a week of is not asked for (Enough); a shore with people always has its turn, for a parcel. The first job to a shore nobody lives on pays the way there and back (Ways), any after it the way there; a job to a village pays there and back every time. Everything asked that day, on the board or from a hand, lies on that one shore, so two jobs are one way there and back. It keeps the day the crew was last on each such shore or took a job there, whatever took it there (Been), which is saved; but a village's turn is taken only by a job there (Took), so a crew that calls to sell does not lose the parcel by it (docs/research/checks/her-launch-in-time.md). While the board sends crews out to see (CrewAsks.sending, #1568) an island on the chart whose shore is not drawn has its turn too, with or without anything to bring from it, and one the crew has not seen has none; of those never been to, which comes before the nearer is SendsOut's to say (Before).
public sealed class NextShore
{
    public const int None = 0, Rests = 4, ThereAndBack = 2;

    public readonly SortedDictionary<int, int> sent = new();
    public int today = None;
    public System.Func<int> Told;
    public System.Func<bool> TaleWaits;

    readonly CrewAsks asks;

    public NextShore(CrewAsks asks) => this.asks = asks;

    IAskWorld Sea => asks.sea;

    static bool Has(string[] all, string good) => System.Array.IndexOf(all, good) >= 0;

    public bool AtHome(string good) => Has(Sea.GoodsOf(HomeSea.Home), good) || Has(Sea.FishOf(HomeSea.Home), good);

    public bool Enough(string good) => asks.Home.Stock(good) >= Market.NeedAWeek(asks.Home, good);

    public bool OverTheWater(string good)
    {
        if (good == Parcels.Good) return true;
        if (AtHome(good)) return false;
        foreach (int shore in Sea.Near(HomeSea.Home, int.MaxValue))
            if (Has(Sea.GoodsOf(shore), good)) return true;
        return false;
    }

    public int Ways(int to) => Sea.Peopled(to) || !sent.ContainsKey(to) ? ThereAndBack : 1;

    public bool Asked(string good) => today != None && Has(Sea.GoodsOf(today), good) && (!sent.ContainsKey(today) || !Enough(good));

    public void Turns(int day)
    {
        today = None;
        if (asks.jobs == 0) return;
        var wanted = new HashSet<string>();
        int last = Last(), best = None, told = Told?.Invoke() ?? None;
        bool notAgain = TaleWaits?.Invoke() ?? false;
        foreach (int shore in ToldFirst(told))
        {
            if (asks.sending != null && !asks.sending.MaySendTo(shore, told) || notAgain && sent.ContainsKey(shore) && !Sea.Peopled(shore)) continue;
            bool turn = Sea.Peopled(shore) || asks.sending != null && asks.sending.Undrawn(shore);
            if (!turn)
                foreach (string good in Sea.GoodsOf(shore))
                    turn |= !AtHome(good) && wanted.Add(good) && (!Enough(good) || !sent.ContainsKey(shore));
            if (!turn || shore == last) continue;
            if (best == None || Before(shore, best, told)) best = shore;
        }
        if (best == None && !notAgain && last != None && day - sent[last] >= Rests) best = last;
        today = best;
    }

    bool Before(int shore, int other, int told)
    {
        bool been = sent.ContainsKey(shore), beenThere = sent.ContainsKey(other), people = Sea.Peopled(shore), peopleThere = Sea.Peopled(other);
        if (been == beenThere && people != peopleThere) return people;
        if (asks.sending != null && !been && !beenThere && !people && !peopleThere) return shore != told && asks.sending.Before(shore, other, other == told);
        if (other == told || peopleThere && !beenThere) return false;
        return people && !been || On(shore) < On(other);
    }

    IEnumerable<int> ToldFirst(int told)
    {
        var near = Sea.Near(HomeSea.Home, int.MaxValue);
        foreach (int shore in near)
            if (shore == told) yield return shore;
        foreach (int shore in near)
            if (shore != told) yield return shore;
    }

    int On(int shore) => sent.TryGetValue(shore, out int day) ? day : int.MinValue;

    int Last()
    {
        int last = None;
        foreach (var s in sent)
            if (last == None || s.Value >= sent[last]) last = s.Key;
        return last;
    }

    public void Paid(bool theFirst)
    {
        if (!theFirst || !asks.eachToAnotherShore || asks.still || today != None) return;
        Turns(asks.day);
        if (today != None) asks.HomesAsks.HangsOneOverTheWater();
    }

    public void Been(int place)
    {
        if (place != HomeSea.Home && place != None && asks.day >= 0 && !Sea.Peopled(place) && (Sea.GoodsOf(place).Length > 0 || asks.sending != null)) sent[place] = asks.day;
    }

    public void Took(Ask ask)
    {
        if (today != None && ask.giver != NearStall.Place && (ask.archetype == ChartAsk.Kind || OverTheWater(ask.steps[ask.steps.Count - 1].what))) sent[today] = asks.day;
    }
}
