// A played voyage's first evenings with the board sending the crew out to see (SendsOut, #1568, #1569; PlayedVoyage.FirstEvenings): the crew's own chart, looked at from the raft along every way it sails, from the village and from every view it walks to; what the chart tells (ChartTells) once a crossing; an island asked for goes to as the token shows it, a shore to be drawn whole walked to its top; an island nobody has seen looked for along the bird's way until it comes up, and landed on if it is then no farther than a hop; and the chart held up at home's board.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed partial class PlayedVoyage
{
    const float LooksEvery = 200f, DeckEye = 2.5f, Standing = 1.7f, SeesFar = 100000f, AHop = 4500f;

    static readonly System.Collections.Concurrent.ConcurrentDictionary<(IslandWorld, int), Lazy<List<AskPlace>>> far = new();

    public Chart chart;
    readonly ChartTells tells = new();
    bool sendsOut;

    public void SendsOutToSee()
    {
        sendsOut = true;
        chart = new Chart(seed);
    }

    void LaysTheFarSea()
    {
        if (!sendsOut) return;
        places = far.GetOrAdd((IslandWorld.Current, seed), k => new Lazy<List<AskPlace>>(() => AskPlaces.Of(k.Item2, PlayedSea.FlaxGrows(k.Item2), SendsOut.FindsKm))).Value;
        near = new HomeSea(places, SendsOut.FindsKm) { Reads = () => chart };
        chart.Landed(IslandPlan.Wreck(seed).centre);
        LooksAlong(IslandPlan.Wreck(seed).centre, Dock, 1f);
    }

    void SetsTheBoard()
    {
        if (!sendsOut) return;
        Asks.eachToAnotherShore = true;
        Asks.sending = new SendsOut(Asks, near, ChartCoast.Of);
        chart.Landed(Dock);
        chart.Look(sea.home.village, sea.home.Height(sea.home.village) + Standing, SeesFar);
        chart.Visited(new ChartPlace { key = HomeSea.Home, x = Mathf.RoundToInt(sea.home.village.x), y = Mathf.RoundToInt(sea.home.village.y) });
        tells.Feed(chart, Asks, world);
    }

    float LooksAlong(Vector2 from, Vector2 to, float share, long until = 0L)
    {
        var way = World.Offset(from, to) * share;
        int looks = Mathf.Max(1, Mathf.CeilToInt(way.magnitude / LooksEvery));
        for (int k = 0; k <= looks; k++)
        {
            var at = from + way * (k / (float)looks);
            chart.Look(at, DeckEye, SeesFar);
            chart.Sailed(at, "Raft");
            if (until != 0L && chart.islands.ContainsKey(until)) return share * k / looks;
        }
        return share;
    }

    void Charts(Vector2 from, Vector2 to)
    {
        if (!sendsOut || Asks == null) return;
        LooksAlong(from, to, 1f);
        tells.Feed(chart, Asks, world);
    }

    void ChartsALanding(long isle)
    {
        if (!sendsOut) return;
        var at = Isles.Of(isle).centre;
        chart.Landed(at);
        tells.Landed(chart, at);
        tells.Feed(chart, Asks, world);
    }

    void ChartsTheView(long isle)
    {
        if (!sendsOut) return;
        var at = Isles.Of(isle).centre;
        chart.Walked(at, 10000f);
        var plans = new List<IslandPlan>();
        IslandPlan.NearInWorld(seed, at, 50f, plans);
        chart.Look(at, (plans.Count > 0 ? plans[0].Extent.peak : 10f) + Standing, SeesFar);
        tells.Feed(chart, Asks, world);
    }

    static bool WantsTheTop(IEnumerable<Ask> asks) => asks.Any(a => a.archetype == ChartAsk.Kind && a.steps[0].done < a.steps[0].need);

    void ShowsTheChart(List<Ask> asks)
    {
        if (!sendsOut || !asks.Exists(SendsOut.Is)) return;
        Hands("holding up the chart", 8f);
        Meets(NewKind.Deed, "showing the chart");
        tells.HeldUp(Asks, HomeSea.Home, 1f, world);
        foreach (var a in asks.Where(SendsOut.Is))
        {
            if (a.state != AskState.Done)
            {
                Fault($"the chart is held up and does not do {a}");
                continue;
            }
            int before = Held;
            Do(TradeAct.Token, HomeSea.Home, a.id);
            paidAt.Add((played, Held - before));
            Say($"paid {Held - before} for {(a.archetype == ChartAsk.Kind ? $"{a.steps[0].need} hundredths of the shore of {NameOf(a.sends)}" : $"finding {NameOf(a.sends)}")}; {Held} held");
        }
    }

    void LooksFor(Ask find)
    {
        long isle = near.Place(find.sends).Value.island;
        var to = Isles.Of(IsleOf(find.sends)).centre;
        float share = Mathf.Max(0.05f, LooksAlong(Dock, to, 1f, isle)), km = World.Distance(Dock, to) / 1000f;
        var seenFrom = Dock + World.Offset(Dock, to) * share;
        trips.Add((played, $"looked for: {NameOf(find.sends)}"));
        bool goesOn = (1f - share) * km * 1000f < AHop;
        Say($"the bird's way: it comes up after {share * km:0.0} of {km:0.0} km{(goesOn ? ", and they go on to it" : "")}");
        var turns = goesOn ? to : seenFrom;
        Crosses(Dock, turns, isle, "the way the bird flies");
        Meets(NewKind.Sight, $"{NameOf(find.sends)} comes up where the bird flew");
        if (goesOn)
        {
            Lands(IsleOf(find.sends), NameOf(find.sends));
            ToTheView(NameOf(find.sends));
            ChartsTheView(IsleOf(find.sends));
        }
        Crosses(turns, Dock, HomeIsle.key, "home");
    }
}
