// Experiment #1744: does the village's fire arrive when a crew of 1, 2 or 4 takes turns at its pot, and who is short-handed for it in a squall? The last crossing (home to the Evening Door) sailed by the voyage's own sea (VoyageSea) in worlds 1 to 4, begun on eight days each, the game's own rules for the pot (PotAboard) in the hands of crews who look at it often, now and then or seldom, and who give it back when the wind gets up or hold on to it. `dotnet run --project core/Experiments/E1744 -c Release` prints one table.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public static class Program
{
    enum Looks { Often, NowAndThen, Seldom }

    enum Squall { GivesItBack, HoldsOn }

    sealed class Sailed
    {
        public bool arrives;
        public float least = 1f, minutes, ours, squalls, shorthanded;
        public int breaths, passed;
    }

    const float Step = 0.5f, Turn = 240f, GoesBelow = 20f, Strong = 2.4f;
    const double Day = 1200.0;

    static float Every(Looks l) => l switch { Looks.Often => 60f, Looks.NowAndThen => 150f, _ => 420f };

    static int Needed(bool storm, float level) => storm ? 3 : level >= Strong ? 2 : 1;

    static Sailed Sail(int seed, double begins, int players, Looks looks, Squall squall)
    {
        var pace = PaceSettings.Default;
        pace[StormsAtHome.On] = 1f;
        var sea = new VoyageSea(seed, pace);
        Vector2 at = IslandPlan.Home(seed).centre, to = EveningDoorPlace.Centre;
        var c = new PeopleCarried();
        c.AllOf(CarriedAt.Aboard, begins);
        (c.pot, c.gathered, c.sailedOn) = (new PotAboard(), begins - 2000.0, (int)(begins / Day));
        c.BeginsAgain();
        var did = new Sailed();
        var systems = new WeatherCells.Systems();
        double world = begins;
        float own = 0f, nextLook = 0f, turnEnds = 0f, rainSince = 0f, level = 1f, metres = 5f, rain = 0f;
        bool storm = false, breathing = false;
        int turn = 0, holder = -1;
        double weatherAt = double.NegativeInfinity;
        var below = new Vector3(0f, ShipPlan.LowerDeck, 3.7f);
        while (World.Distance(at, to) > 900f && own < 4f * 3600f)
        {
            if (world >= weatherAt)
            {
                weatherAt = world + 10.0;
                storm = sea.StormOver(at, world);
                (metres, level) = sea.Speed(AskBoat.Ship, at, World.Offset(at, to).normalized, world);
                var local = WeatherAhead.At(seed, at, world, pace, 0f, Sky.DefaultLatitude, systems).local;
                rain = Mathf.Max(storm ? 1f : 0f, Mathf.Max(local.Rain, local.rainSheet));
            }
            int needed = Needed(storm, level), spare = players - needed;
            float times = needed == 1 && players > 0 ? Hurry.OpenSea * 0.9f : 1f, dt = Step * times;
            world += dt;
            own += Step;
            at = World.Wrap(at + World.Offset(at, to).normalized * (metres * dt));
            var s = new CarrySeen { world = world, hour = sea.HourAt(world), day = (int)(world / Day), raisedTo = new List<int>(), lively = needed == 2, heavy = needed == 3, pot = new PotSeen { world = world, seconds = Step, hour = sea.HourAt(world), rain = rain, spray = storm ? 1f : needed == 2 ? 0.35f : 0f } };
            var pot = c.pot;
            holder = pot.crew;
            bool mayHold = spare > 0 || players == 1 && needed == 1, squalls = needed > 1, inTheSquall = squalls && spare < 1;
            if (holder >= 0)
            {
                did.ours += Step;
                rainSince = rain >= Torches.Drizzle ? rainSince + Step : 0f;
                if (own >= nextLook)
                {
                    breathing |= pot.embers.life < EmberPot.Dull;
                    nextLook = own + Every(looks) * (0.6f + 0.8f * Seeded.Unit(seed, (int)own, players, 1744));
                }
                if (pot.Says == PotSays.Grey && world < pot.saidAt + 2.0 * dt && !inTheSquall) nextLook = own + (looks == Looks.Seldom ? 20f : 5f);
                if (pot.embers.life > 0.85f) breathing = false;
                bool lets = !mayHold && squall == Squall.GivesItBack || own > turnEnds && !squalls, inside = rainSince > GoesBelow && looks != Looks.Seldom;
                var stands = inside ? below : CarryPlan.SeatOf(HomeCast.Nel, c.now).at + new Vector3(-0.8f, 0f, -0.3f);
                s.pot.crew.Add(new PotHand { id = holder, at = stands, aboard = true, both = !lets, close = breathing, sheltered = inside });
                if (lets && !squalls && players > 2) s.pot.crew.Add(new PotHand { id = turn = (turn + 1) % players, at = stands + Vector3.left * 0.6f, aboard = true, both = true });
                if (squalls && !lets && spare < 1) did.shorthanded += Step;
                if (lets) (turnEnds, breathing) = (own + Turn, false);
            }
            else if (!pot.embers.Out && mayHold && !squalls && c.fire >= 0 && own > turnEnds - Turn + (players == 1 ? Turn : 30f) && c.now == DeckHours.Day)
            {
                turn = (turn + 1) % players;
                s.pot.crew.Add(new PotHand { id = turn, at = CarryPlan.SeatOf(c.fire, c.now).at + new Vector3(0.5f, 0f, 0.5f), aboard = true, both = true });
                (turnEnds, nextLook) = (own + Turn, own + Every(looks));
            }
            if (squalls) did.squalls += Step;
            float before = pot.embers.life;
            c.Step(s);
            if (pot.embers.life > before + 0.1f && pot.crew >= 0) did.breaths++;
            if (pot.crew >= 0 && pot.crew != holder) did.passed++;
            did.least = Mathf.Min(did.least, pot.embers.life);
        }
        (did.arrives, did.minutes) = (!c.pot.embers.Out, own / 60f);
        return did;
    }

    public static void Main()
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        var asked = (from players in new[] { 1, 2, 4 } from looks in Enum.GetValues<Looks>() from squall in Enum.GetValues<Squall>() select (players, looks, squall)).ToList();
        var begins = (from seed in new[] { 1, 2, 3, 4 } from day in Enumerable.Range(0, 8) select (seed, at: (60 + 3 * day) * Day + 500.0)).ToList();
        var all = new Sailed[asked.Count, begins.Count];
        Parallel.For(0, asked.Count * begins.Count, k => all[k / begins.Count, k % begins.Count] = Sail(begins[k % begins.Count].seed, begins[k % begins.Count].at, asked[k / begins.Count].players, asked[k / begins.Count].looks, asked[k / begins.Count].squall));
        Console.WriteLine($"{begins.Count} crossings a row");
        Console.WriteLine("| friends | look at it | in a squall | it arrives | in the crew's hands | breaths | times taken | crossings with a squall | short of a hand in it | min short, where short | crossing, min |");
        Console.WriteLine("|---|---|---|---|---|---|---|---|---|---|---|");
        for (int a = 0; a < asked.Count; a++)
        {
            var row = Enumerable.Range(0, begins.Count).Select(b => all[a, b]).ToList();
            var windy = row.Where(r => r.squalls > 30f).ToList();
            var fewer = row.Where(r => r.shorthanded > 5f).ToList();
            Console.WriteLine($"| {asked[a].players} | {asked[a].looks} | {asked[a].squall} | {row.Count(r => r.arrives)} | {row.Average(r => r.ours / 60f / r.minutes):P0} | {row.Average(r => r.breaths):0.0} | {row.Average(r => r.passed):0.0} | {windy.Count} | {fewer.Count} | {(fewer.Count > 0 ? fewer.Average(r => r.shorthanded / 60f) : 0f):0.0} | {row.Average(r => r.minutes):0} |");
        }
    }
}
