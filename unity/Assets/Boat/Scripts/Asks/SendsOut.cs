using System;
using System.Collections.Generic;
using UnityEngine;

// What home's board asks a crew to go and see (#1568, D25), beside what it asks them to bring: the shore of the day's island drawn, half of it or all, when that island is on the crew's chart and its shore is not (chart); and an island that is not on the chart yet, the nearest there is (find). An island nobody has drawn is asked to be drawn and nothing else (OnlyToSee): what grows there is asked for once its shore is known. And where another undrawn island lies by the way home from it (LiesByTheWayHome, over other water) half of that one's shore is asked for as well, which a boat has by sailing past it: out by one island and home by another, the way paid once, for the second only what it is farther. Each shore is asked for with a question (WhyThere) by a sign the island itself shows (Signs, handed in), one not asked before while it has such a one, else with none; an island keeps its question (CrewAsks.questions, saved). Both are done the same way, with the chart held up at the board (ChartTells): a find by an island newly on it, so that one seen from home's own hill, or from the top of the island whose shore was asked for, counts too; it pays the way there and back only as far as from where it comes up over the sea. One ask a day at most sends anybody past NearKm: when the day's island lies so far, its shore is all that is asked over the water. Nothing is asked twice while somebody has it in hand. It also says which island a token shows and what a chart's ask starts from, which is always what the chart holds, so that a shore drawn before the token was taken, or while the game was saved, is never lost nor counted twice. How an island's coast runs is handed in (ChartCoast), since the land is below neither this nor the chart's own sums.
public sealed class SendsOut
{
    public const float NearKm = 8f, RaftKm = 13f, FindsKm = 20f;
    public const float LongerBy = 0.7f;
    const int ChartSlot = 6, FindSlot = 7, ByTheWaySlot = 8;

    public Func<long, IReadOnlyList<ShoreSign>> Signs;

    readonly CrewAsks asks;
    readonly HomeSea sea;
    readonly Dictionary<long, Vector2[]> coasts = new();
    readonly Func<Chart, ChartedIsland, Vector2[]> coastOf;

    public SendsOut(CrewAsks asks, HomeSea sea, Func<Chart, ChartedIsland, Vector2[]> coastOf)
    {
        this.coastOf = coastOf;
        this.asks = asks;
        this.sea = sea;
    }

    public static bool Is(Ask ask) => ask.archetype is ChartAsk.Kind or FindAsk.Kind;

    float Km(int place) => sea.KmBetween(HomeSea.Home, place);

    public bool Undrawn(int place) => !sea.Peopled(place) && sea.Sighted(place) && !sea.Charted(place);

    public bool MaySendTo(int place, int told) => Km(place) <= RaftKm && (sea.Sighted(place) || place == told);

    bool AsksForItsShore(int place) => place != NextShore.None && Undrawn(place) && !InHand(ChartAsk.Kind, place);

    public bool OnlyToSee => asks.shore.today != NextShore.None && Undrawn(asks.shore.today);

    float FartherBy(int there, int homeBy) => sea.KmBetween(there, homeBy) + Km(homeBy) - Km(there);

    public bool LiesByTheWayHome(int there, int homeBy) => FartherBy(there, homeBy) <= 2f * Km(there) * LongerBy;

    public bool HasAnotherWayHome(int there) => ByTheWayHome(there) != NextShore.None;

    int ByTheWayHome(int there)
    {
        int best = NextShore.None;
        foreach (int place in sea.Near(HomeSea.Home, int.MaxValue))
        {
            if (place == there || Km(place) > NearKm || !AsksForItsShore(place) || sea.ShoreDrawn(place) >= ChartAsk.Half || !LiesByTheWayHome(there, place)) continue;
            if (best == NextShore.None || FartherBy(there, place) < FartherBy(there, best)) best = place;
        }
        return best;
    }

    bool InHand(string kind, int place) => asks.journal.asks.Exists(a => a.archetype == kind && HungAsk.Owed(a) && (place == NextShore.None || a.sends == place));

    AskSeed Seed(int day, int slot) => new(asks.worldSeed, HomeSea.Home, day, slot, asks.pace);

    public List<Ask> Laid(int day, Predicate<Ask> covers)
    {
        var laid = new List<Ask>();
        int today = asks.shore.today;
        if (AsksForItsShore(today)) Hang(laid, Chart(Seed(day, ChartSlot), today), today, covers);
        if (laid.Count > 0 && ByTheWayHome(today) is var homeBy && homeBy != NextShore.None)
        {
            var passed = new ChartAsk().Of(Seed(day, ByTheWaySlot), sea, homeBy, ChartAsk.Half);
            passed.reward.coins = asks.pace.Pays(FartherBy(today, homeBy)) + ChartAsk.Half;
            Hang(laid, passed, homeBy, covers);
        }
        if (today != NextShore.None && Km(today) > NearKm || InHand(FindAsk.Kind, NextShore.None)) return laid;
        int unseen = NearestUnseen();
        if (unseen == NextShore.None) return laid;
        var find = new FindAsk().Of(Seed(day, FindSlot), sea, unseen);
        find.reward.coins = Mathf.Max(VillageAsks.Least, NextShore.ThereAndBack * asks.pace.Pays(UntilItComesUp(unseen)));
        Hang(laid, find, unseen, covers);
        return laid;
    }

    Ask Chart(AskSeed seed, int place) => new ChartAsk().Of(seed, sea, place, sea.ShoreDrawn(place) < ChartAsk.Half && seed.U(2) < 0.5f ? ChartAsk.Half : ChartAsk.Whole);

    float UntilItComesUp(int place)
    {
        var s = ChartSettings.Default;
        var isle = sea.Place(place).Value;
        float seen = Mathf.Sqrt(2f * s.curveRadius * s.deckEye) + Mathf.Sqrt(2f * s.curveRadius * isle.top) + isle.wide;
        return Mathf.Max(0f, Km(place) - seen / 1000f);
    }

    int NearestUnseen()
    {
        foreach (int place in sea.Near(HomeSea.Home, int.MaxValue))
            if (Km(place) <= FindsKm && !sea.Peopled(place) && !sea.Sighted(place)) return place;
        return NextShore.None;
    }

    ShoreSign SignOf(int place)
    {
        if (asks.questions.TryGetValue(place, out var had)) return ShoreSigns.Named(had);
        if (Signs == null || sea.Place(place) is not { } at || Signs(at.island) is not { } signs) return null;
        foreach (var sign in signs)
        {
            bool asked = false;
            foreach (var other in asks.questions.Values) asked |= WhyThere.SameAs(ShoreSigns.Named(other), sign);
            if (asked) continue;
            asks.questions[place] = NameOf(sign);
            return sign;
        }
        return null;
    }

    static string NameOf(ShoreSign sign) => sign.look == ShoreLook.Land ? sign.seen : sign.sign;

    public string Answer(Ask ask) => ask.archetype == ChartAsk.Kind && ask.sign != null && ShoreSigns.Named(ask.sign) is { } sign ? WhyThere.Answer(sign) : null;

    void Hang(List<Ask> laid, Ask ask, int place, Predicate<Ask> covers)
    {
        ask.sends = place;
        ask.reward.unlock = null;
        if (ask.archetype == ChartAsk.Kind && SignOf(place) is { } sign)
        {
            ask.sign = NameOf(sign);
            ask.words = $"{WhyThere.Question(sign)} {ask.words}";
        }
        var told = ask.steps[ask.steps.Count - 1];
        (told.kind, told.what, told.where) = (DeedKind.Gave, ChartDeeds.ChartGood, HomeSea.Home);
        if (covers(ask)) laid.Add(ask);
    }

    public void Names(Ask ask)
    {
        if (Parcels.Is(ask)) ask.sends = ask.PaysAt;
        else if (asks.shore.OverTheWater(ask.steps[ask.steps.Count - 1].what)) ask.sends = asks.shore.today;
    }

    public void CatchesUp(Ask ask)
    {
        if (ask.state != AskState.Taken || !Is(ask)) return;
        var seen = ask.steps[0];
        seen.done = Mathf.Min(seen.need, ask.archetype == ChartAsk.Kind ? sea.ShoreDrawn(ask.sends) : sea.Sighted(ask.sends) ? 1 : 0);
    }

    public bool WaitsForTheChart(Ask ask, int board, double now) =>
        ask.state == AskState.Taken && now <= ask.until && ask.Current < ask.steps.Count && ask.steps[ask.Current] is { kind: DeedKind.Gave, what: ChartDeeds.ChartGood } step && step.where == board;

    Vector2 HomeAt => sea.Place(HomeSea.Home).Value.at;

    float Bearing(AskPlace place)
    {
        var way = World.Offset(HomeAt, place.at);
        return Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg;
    }

    public (long island, Vector2 from, float bearing)? Marked(Ask ask)
    {
        if (ask.sends == Ask.Nowhere || sea.Place(ask.sends) is not { } place) return null;
        return (sea.OnTheChart(ask.sends)?.key ?? 0L, HomeAt, Bearing(place));
    }

    public TokenPlace Shows(Ask ask)
    {
        if (ask.sends == Ask.Nowhere || sea.Place(ask.sends) is not { } place) return null;
        float bearing = Bearing(place);
        if (ask.archetype == FindAsk.Kind || sea.OnTheChart(ask.sends) is not { } island) return new TokenPlace(bearing, null, null, null);
        var chart = sea.Reads();
        if (!coasts.TryGetValue(island.key, out var coast)) coasts[island.key] = coast = coastOf(chart, island);
        return new TokenPlace(bearing, ChartOutline.Of(island, coast), island.named ? chart.NameOf(island) : null, ShoreSigns.Named(ask.sign));
    }
}
