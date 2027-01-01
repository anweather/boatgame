// The three hours with somebody along (docs/work/reviews/somebody-comes-along): the game's own rule (PassengerVoyage) lived through each passage between home and the near village, second by second, with the raft tilting as she was measured to (SheTilts), one of the crew at the rudder and one forward; what the walk had not counted before, the rocks, gulls, masts and ships on the way, is counted with and without. The crew takes whoever asks aboard when it is bound for where they want to go, and else says nothing; home's weaver goes ashore with it on a shore it was told of, does what they came for while the crew looks round, and sails home again; and in the evening, before everybody lies down, somebody promises the morning.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed partial class Walk
{
    public const double Second = 1.0;
    const float LooksAhead = 1f / 6f;

    public bool along, seaCounts, alwaysYes, thirdToo = true, evenings = true;
    public readonly Dictionary<int, int> tookAlong = new();
    int voyages;
    public readonly List<(double from, double to, bool with)> atSea = new();
    public int pointedAt;
    public readonly Dictionary<PassengerDoes, double> did = new();
    PassengerVoyage passenger;
    SightsFromTheRaft fromTheRaft;
    readonly HashSet<long> seaMet = new();
    readonly PassengerSeen seen = new();
    int heardOfThem;

    public (HomeVillageAlive home, NearVillageAlive near) BothVillages()
    {
        Village();
        var isle = IslandPlan.NearIsle(seed);
        return (alive, new NearVillageAlive(new NearIsleLaid().Plan, isle.centre, rows, frames, 50f, 1));
    }

    void LivesAlong()
    {
        var laid = SeaLaid.Of(isles, isles.Lanes(), WindBelts.For(seed, pace), _ => float.PositiveInfinity);
        var near = new List<SeaOnTheWay.Laid>();
        fromTheRaft = isles.FromTheRaft(shores, () =>
        {
            laid.Near(seen.at, SightsFromTheRaft.LaidWithin, near);
            return near.Select(LaidLook.Of);
        });
        passenger = new PassengerVoyage(PassengerTold.Fresh(), seed);
    }

    Vector2 AsksAt(int shore) => shore == PassengerShores.Home ? home.DockHead : places.Find(p => p.key == AskPlaces.Near).at;

    static readonly Vector2 OffTheShore = new(0f, 40f);

    readonly HashSet<(int, PassengerDoes)> passes = new();

    void HearsOfShores()
    {
        seen.told.Clear();
        foreach (var t in new[] { shores.From(HomeIsle.key), three ? shores.Other(HomeIsle.key) : null })
            if (thirdToo && t != null && isles.Of(t.to) is { byHand: false } isle && heardOf.Contains(t.number)) seen.told.Add(new ShoreHeardOf { key = t.to, land = isle.biome, at = isle.centre, half = isle.half, walked = walked.Contains(t.to) });
        AskedOfTheBoard.Into(asks.journal.asks, places, home.DockHead, seen.told);
        seen.carriesFor = ShoreOf(seen.at) == PassengerShores.Near ? PassengerShores.Home : asks.board.Exists(a => a.state == AskState.Taken && Parcels.Is(a)) || asks.journal.asks.Exists(a => a.state == AskState.Taken && Parcels.Is(a)) || ToGive().Any(known.Contains) ? PassengerShores.Near : PassengerShores.Nowhere;
        seen.toldHere = 0L;
    }

    int BoundFor(Vector2 to)
    {
        int shore = ShoreOf(to);
        return shore != PassengerShores.Nowhere ? shore : seen.told.Exists(t => World.Distance(t.at, to) < 60f) ? PassengerShores.Told : PassengerShores.Nowhere;
    }

    long ToldAt(Vector2 at) => seen.told.Exists(t => World.Distance(t.at, at) < 60f) ? seen.told.Find(t => World.Distance(t.at, at) < 60f).key : passenger.told.goal != 0L && World.Distance(passenger.told.goalAt, at) < 60f ? passenger.told.goal : 0L;

    int ShoreOf(Vector2 at) => World.Distance(at, AsksAt(PassengerShores.Home)) < 60f ? PassengerShores.Home : World.Distance(at, AsksAt(PassengerShores.Near)) < 60f ? PassengerShores.Near : PassengerShores.Nowhere;

    void Sees(Vector2 at, int shore, double real)
    {
        (seen.world, seen.real, seen.hour, seen.day) = (world, (float)real, SkyHour, Mornings(TalkSettings.InPlay, world));
        (seen.raft, seen.at, seen.atShore, seen.speed) = (true, at, shore, shore == PassengerShores.Nowhere ? 1.2f : 0f);
        for (int k = 0; k < 2; k++) seen.asks[k] = AsksAt(k);
        seen.asks[PassengerShores.Told] = passenger.told.goalAt;
        HearsOfShores();
        (seen.seat, seen.comesFrom, seen.toTheRaft, seen.toTheirs) = (PassengerSeats.Rather, 45f, 12f, 70f);
        (seen.railed, seen.canoe, seen.no, seen.noWayToHer) = (byShip, null, ShoreNo.None, false);
        if (byShip) SeesTheShip(shore);
        seen.crew.Clear();
    }

    bool byShip => sailsBy == AskBoat.Ship;

    static readonly Dictionary<int, PassengerCanoe> ferries = new();

    void SeesTheShip(int shore)
    {
        (seen.seat, seen.toTheRaft, seen.onHer, seen.toTheCanoe, seen.fromTheCanoe, seen.boat) = (PassengerSeats.OnTheShip[0], 45f, 4f, 25f, 60f, "Ship");
        if (shore != PassengerShores.Near) return;
        if (!ferries.TryGetValue(shore, out var canoe))
        {
            canoe = new PassengerCanoe { shore = shore, name = "the salters' small canoe", walk = 29f, wet = 1 };
            canoe.points.AddRange(new[] { AsksAt(shore), AsksAt(shore) + new Vector2(33f, 0f), AsksAt(shore) + new Vector2(111f, 0f) });
            ferries[shore] = canoe;
        }
        (seen.no, seen.noWayToHer, seen.canoe) = (ShoreNo.Far, true, canoe);
    }

    void Stands(Vector2 at, int shore, bool hand, bool aboard = false)
    {
        Sees(at, shore, Second);
        (seen.storm, seen.rain, seen.heel) = (false, 0f, 0f);
        if (shore == PassengerShores.Nowhere) (seen.toldHere, seen.speed, seen.toTheirs) = (ToldAt(at), 0f, 16f);
        for (int i = 0; i < players; i++) seen.crew.Add(new PassengerCrew { id = i, at = at, raised = hand && i == 0, aboard = aboard });
    }

    void Hears()
    {
        foreach (var s in passenger.told.said.Where(s => s.number > heardOfThem).ToList())
        {
            heardOfThem = s.number;
            var line = PassengerWords.Named(s.line);
            Notes(Kind.Friend, $"{PassengerWords.Names[line.who]}: \"{line.words}\"{(s.to >= 0 && line.when.ToString().StartsWith("Other") ? $" (to {(s.to == 0 ? "the one at the rudder" : "the one forward")} alone)" : "")}");
        }
    }

    void AskedBeforeSailing(Vector2 from, int bound)
    {
        int shore = ShoreOf(from);
        if (shore == PassengerShores.Nowhere)
        {
            FetchesThem(from);
            return;
        }
        seen.heel = 0f;
        for (int k = 0; k < (byShip ? 260 : 90); k++)
        {
            int who = passenger.told.OnTheirWay;
            bool waits = who >= 0 && passenger.told.all[who].at == PassengerIs.Asks;
            if (k > 3 && who < 0 && PassengerVoyage.Next(passenger.told, seen) < 0 || who >= 0 && passenger.told.all[who].at == PassengerIs.Aboard) return;
            Stands(from, shore, waits && (alwaysYes || bound == passenger.told.Toward(who)) && world - passenger.told.all[who].since > passenger.told.all[who].takes + 4f);
            passenger.Step(seen);
            if (k == 0 && passenger.told.OnTheirWay is var early and >= 0 && passenger.told.all[early] is { Bundle: true, at: PassengerIs.Asks } stood) stood.since = world - stood.takes;
            Hears();
            if (waits && !alwaysYes && bound != passenger.told.Toward(who) && k > 80) return;
            Passes(Second);
        }
    }

    void FetchesThem(Vector2 at)
    {
        for (int k = 0; k < (byShip ? 240 : 90) && !Over && passenger.told.OnTheirWay is var who and >= 0 && !(passenger.told.all[who].at == PassengerIs.Aboard && (Dark || k > 6 || passenger.told.Toward(who) != PassengerShores.Told)); k++)
        {
            Stands(at, PassengerShores.Nowhere, false, passenger.told.all[who].at is PassengerIs.WaitsByHer or PassengerIs.Boards);
            passenger.Step(seen);
            Hears();
            Passes(Second);
        }
    }

    public void InTheEvening(Vector2 at)
    {
        if (!along || !evenings || passenger == null) return;
        int shore = ShoreOf(at);
        for (int k = 0; k < 60 && !Over; k++)
        {
            Stands(at, shore, false);
            passenger.Step(seen);
            Hears();
            if (k > 1 && passenger.told.OnTheirWay < 0) return;
            Passes(Second);
        }
    }

    void ComesIn(Vector2 at)
    {
        int shore = ShoreOf(at);
        if (shore == PassengerShores.Nowhere)
        {
            for (int k = 0; k < 60 && !Over && passenger.told.Along >= 0; k++)
            {
                Stands(at, shore, false);
                passenger.Step(seen);
                Hears();
                Passes(Second);
                if (k > 4 && seen.Dark) return;
            }
            return;
        }
        for (int k = 0; k < (byShip ? 330 : 60) && passenger.told.OnTheirWay >= 0; k++)
        {
            Stands(at, shore, false);
            passenger.Step(seen);
            Hears();
            Passes(Second);
        }
        for (int who = 0; who < PassengerWords.Many; who++)
            if (passenger.told.all[who].shore == shore && passenger.told.all[who].cameOn < seen.day && passenger.Found(who, 0, world)) Hears();
        if (shore == PassengerShores.Near) AskedBeforeSailing(at, PassengerShores.Home);
    }

    void SailsWithThem(Vector2 from, Vector2 to, List<Passage.Moment> way, bool hurried, Action rest)
    {
        if (fromTheRaft == null) LivesAlong();
        if (along)
        {
            Sees(from, ShoreOf(from), Second);
            AskedBeforeSailing(from, BoundFor(to));
        }
        if (passenger.told.Along is var who and >= 0 && voyages != passenger.told.voyage)
        {
            voyages = passenger.told.voyage;
            tookAlong[who] = tookAlong.GetValueOrDefault(who) + 1;
        }
        double began = played, lived = did.Values.Sum();
        if (along || seaCounts) onTheWay = (a, b, share) => Lived(way, hurried, a, b, share);
        rest();
        onTheWay = null;
        atSea.Add((began, played, did.Values.Sum() > lived));
        if (along) ComesIn(to);
    }

    void Lived(List<Passage.Moment> way, bool hurried, double share, double real, double times)
    {
        double all = hurried ? way[^1].hurried : way[^1].plain;
        int k = way.FindIndex(m => (hurried ? m.hurried : m.plain) >= share * all);
        var m = way[k < 0 ? way.Count - 1 : k];
        Sees(m.at, PassengerShores.Nowhere, real);
        var next = way[Math.Min(way.Count - 1, (k < 0 ? way.Count - 1 : k) + 1)].at;
        if (World.Distance(m.at, next) > 0.1f) seen.heading = Mathf.Atan2(World.Offset(m.at, next).x, World.Offset(m.at, next).y) * Mathf.Rad2Deg;
        seen.sights.Clear();
        fromTheRaft.Near(m.at, world, seen.sights);
        if (seaCounts && !seen.Dark)
            foreach (var x in seen.sights)
                if (x.kind is not (SeaSightKind.Isle or SeaSightKind.Shore or SeaSightKind.Whale) && x.key >= 1000L && World.Distance(m.at, x.at) < (x.kind == SeaSightKind.Gulls ? 1100f : x.kind == SeaSightKind.Sail ? 2500f : 750f) && seaMet.Add(x.key)) Notes(Kind.Sees, $"on the way: {x.kind}");
        if (!along || passenger.told.Along < 0) return;
        if (byShip) seen.leans = SheTilts.TheShipLeans(m.level, world);
        seen.heel = byShip ? Mathf.Abs(seen.leans) : SheTilts.At(m.level, world);
        (seen.rain, seen.storm) = (m.signs == Hurry.Why.Storm ? 0.6f : 0f, m.signs == Hurry.Why.Storm);
        float sway = 25f * Mathf.Sin((float)(played * LooksAhead));
        seen.crew.Add(new PassengerCrew { id = 0, aboard = true, at = m.at, on = new Vector2(0.3f, -1.3f), steers = (int)(played / 50.0) % 6 != 5, sits = hurried, looks = seen.heading + sway });
        if (players > 1) seen.crew.Add(new PassengerCrew { id = 1, aboard = true, at = m.at, on = new Vector2(0.75f, 0.9f), sits = hurried, looks = seen.heading - sway * 2f });
        double pointed = passenger.told.does == PassengerDoes.Points ? passenger.told.doesSince : -1.0;
        int said = passenger.told.next;
        double doing = passenger.told.doesSince;
        passenger.Step(seen);
        if (PassengerVoyage.Passes(passenger.told.does) && passenger.told.doesSince != doing)
        {
            var act = (passenger.told.Along, passenger.told.does);
            Notes(passes.Add(act) ? Kind.Sees : Kind.Again, $"{PassengerWords.Names[act.Along]} has no more to say: {act.does}");
        }
        if (passenger.told.does == PassengerDoes.Points && passenger.told.doesSince != pointed)
        {
            pointedAt++;
            if (passenger.told.next == said) Notes(Kind.Again, $"{PassengerWords.Names[passenger.told.Along]} points, and says nothing: {passenger.told.sight}, {World.Distance(m.at, passenger.told.sightAt):0} m off");
        }
        did[passenger.told.does] = did.GetValueOrDefault(passenger.told.does) + real;
        Hears();
    }

    public List<(double longest, bool with)> Longest()
    {
        var fresh = book.Where(IsNew).Select(b => b.played).ToList();
        return atSea.Select(a =>
        {
            double last = a.from, longest = 0.0;
            foreach (double at in fresh.Where(f => f > a.from && f < a.to).Append(a.to)) (longest, last) = (Math.Max(longest, at - last), at);
            return (longest, a.with);
        }).ToList();
    }

    public double LongestAtSea() => Longest().Max(l => l.longest);

    public (double sum, int over) EmptyAtSea(double than)
    {
        double sum = 0.0;
        int over = 0;
        var fresh = book.Where(IsNew).Select(b => b.played).ToList();
        foreach (var (from, to, _) in atSea)
        {
            double last = from;
            foreach (double at in fresh.Where(f => f > from && f < to).Append(to))
            {
                if (at - last >= than) (sum, over) = (sum + at - last, over + 1);
                last = at;
            }
        }
        return (sum, over);
    }
}
