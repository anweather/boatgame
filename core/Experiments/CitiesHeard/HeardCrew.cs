// The crews of the second evening with the three cities' signs in reach (EveningCrew's fifth part): the star seen from a deck or home's hill on clear nights, the fish and the knot on home's dock one day in four, what stands on the island half way, and what is seen of a city from the sea; when a crew begins to wonder, when it goes, how far off its course it steers, and when it gives up. What a crew notices and how curious it is are guesses, in one place each (NoticesAfter, Goes).
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class HeardTold
{
    public int seed, players;
    public string crew;
    public double ordered = double.NaN, afloat = double.NaN, away;
    public List<string> dull = new();
    public List<(double began, double ended, int city)> voyages = new();
    public int shores, worth, evenings, homecomings;
    public float endsKm;
    public string[] thing = new string[3];
    public double[] km = new double[3], first = { double.NaN, double.NaN, double.NaN }, noticed = { double.NaN, double.NaN, double.NaN }, half = { double.NaN, double.NaN, double.NaN }, sailed = { double.NaN, double.NaN, double.NaN }, went = { double.NaN, double.NaN, double.NaN }, met = { double.NaN, double.NaN, double.NaN }, inSight = { double.NaN, double.NaN, double.NaN }, arrived = { double.NaN, double.NaN, double.NaN }, home = { double.NaN, double.NaN, double.NaN };
    public int[] times = new int[3], tries = new int[3], leans = new int[3];
    public List<(double played, string text)> log = new();
}

public sealed partial class EveningCrew
{
    const float Cone = 25f, SteersOff = 5f, HopKm = 20f, GoesBackKm = 30f, GivesUpKm = 90f, StarKm = 140f, ToldWithinKm = 60f, CloudHides = 0.55f, SmokeWind = 1.5f;
    const int MostLeans = 6, SeenOften = 6;
    const double Stays = 40 * 60.0, Between = 90 * 60.0, Halts = 4 * 60.0;

    public CityHeard[] signs;
    public HeardSea heardSea;
    public HeardTold ear;
    public bool shy, deaf, waitsForTheShip, toldWithTheShip, litWithTheShip, metBetween, seesItsEyes, itsPeopleKnow;
    public float along = CitiesHeard.Along;
    readonly int[] lastTime = { -1, -1, -1 };
    readonly double[] triedAt = { double.NegativeInfinity, double.NegativeInfinity, double.NegativeInfinity };
    readonly WeatherCells.Systems own = new();
    readonly Dictionary<(int, int, int), WeatherAhead.Moment> skies = new();
    int leant;
    readonly HeardSign[] marks = new HeardSign[3];
    HeardSign[] goesThere = Array.Empty<HeardSign>();
    readonly HashSet<HeardAs> metThere = new();

    WeatherAhead.Moment SkyAt(Vector2 at)
    {
        var key = (Mathf.RoundToInt(at.x / 4000f), Mathf.RoundToInt(at.y / 4000f), (int)(now / 200.0));
        if (skies.TryGetValue(key, out var m)) return m;
        return skies[key] = WeatherAhead.At(e.seed, new Vector2(key.Item1 * 4000f, key.Item2 * 4000f), key.Item3 * 200.0, PaceSettings.Default, 0f, Sky.DefaultLatitude, own);
    }

    int NoticesAfter => (temper.name == "greedy" ? 3 : temper.name == "careful" ? 2 : 1) + (shy ? 1 : 0);

    int Day => (int)Math.Floor(now / GameDay.Seconds + PaceSettings.NewWorldHour / 24.0);

    bool wasHome;

    partial void Hears(double seconds, double real)
    {
        bool atHome = at == Home && Moored();
        if (atHome && !wasHome && shipPaid) ear.homecomings++;
        wasHome = atHome;
        if (signs == null) return;
        for (int c = 0; c < 3; c++)
        {
            if (atHome && double.IsNaN(ear.home[c]) && ear.tries[c] > 0 && played > triedAt[c]) ear.home[c] = played;
            var s = signs[c].atHome;
            if (double.IsNaN(ear.first[c]) || ear.times[c] < NoticesAfter) MeetsAtHome(c, s);
            if (double.IsNaN(ear.half[c]) && Array.Find(signs[c].onTheWay, x => x.isle == at) is { } h && (pos - sea.Of(at).centre).magnitude < 1f && !(temper.name == "greedy" && sea.visited.Count % 2 == 0))
            {
                ear.half[c] = played;
                marks[c] = h;
                New("half way", $"{h.thing}");
                HeardSays(c, $"on {sea.Of(at).name}: {CityHeardWords.Say(h, Array.IndexOf(signs[c].onTheWay, h), true)}");
            }
        }
    }

    void MeetsAtHome(int c, HeardSign s)
    {
        if (!s.Shows(Hour) || lastTime[c] == Day) return;
        bool star = s.thing == HeardAs.LowStar;
        if (!star && (at != Home || (pos - sea.Of(Home).centre).magnitude > 1f || !CitiesHeard.HangsOn(signs[c].city, e.seed, Day))) return;
        if (star)
        {
            if (litWithTheShip && boat != AskBoat.Ship) return;
            float eye = (pos - sea.Of(at).centre).magnitude > 1f ? DeckEye : BeachEye;
            if (!CitiesHeard.StarOver(heardSea, World.Wrap(pos), eye, signs[c].at)) return;
            var here = SkyAt(pos);
            var half = SkyAt(Toward(pos, signs[c].at, 0.3f));
            if (here.local.overcast > CloudHides || half.local.overcast > CloudHides || here.fog > 0.3f || here.storm > 0.2f || Mathf.Exp(-(World.Distance(pos, signs[c].at)) / Air.ReachIn(here.local.humidity)) < 0.05f) return;
        }
        lastTime[c] = Day;
        ear.times[c]++;
        if (double.IsNaN(ear.first[c]))
        {
            ear.first[c] = played;
            New("half way", $"{s.thing}");
            HeardSays(c, star ? "a low star that does not go round with the others" : CityHeardWords.Say(s, 0, false));
        }
        if (ear.times[c] >= NoticesAfter && double.IsNaN(ear.noticed[c])) ear.noticed[c] = played;
    }

    static Vector2 Toward(Vector2 from, Vector2 to, float share) => from + World.Offset(from, to) * share;

    void HeardSays(int c, string text)
    {
        ear.log.Add((played, $"{signs[c].city}: {text}"));
        Say(text);
    }

    bool Asks(int c) => !deaf && (boat == AskBoat.Ship || !waitsForTheShip && !(toldWithTheShip && signs[c].atHome.thing != HeardAs.LowStar)) && double.IsNaN(ear.arrived[c]) && ear.tries[c] < 2 && played - triedAt[c] >= Between;

    int WouldSail()
    {
        if (signs == null || boat != AskBoat.Ship) return -1;
        for (int c = 0; c < 3; c++)
        {
            if (!Asks(c) || marks[c] == null || temper.name == "careful" && double.IsNaN(ear.noticed[c]) || shy && double.IsNaN(ear.noticed[c])) continue;
            if (at == marks[c].isle || sea.KmBetween(at, (int)marks[c].isle) < GoesBackKm) return c;
        }
        return -1;
    }

    Isle Leans(out int city)
    {
        city = -1;
        if (signs == null || temper.name == "greedy") return null;
        for (int k = 0; k < 3; k++)
        {
            int c = (k + leant) % 3;
            if (!Asks(c) || marks[c] != null || double.IsNaN(ear.noticed[c]) || ear.leans[c] >= MostLeans) continue;
            if (InTheCone(signs[c].atHome.thing == HeardAs.LowStar ? signs[c].atHome.toward : signs[c].atHome.runsFrom) is not { } next) continue;
            city = c;
            return next;
        }
        return null;
    }

    bool StraightAtTheStar => signs != null && !shy && boat == AskBoat.Ship && signs[0].atHome.thing == HeardAs.LowStar && Asks(0) && ear.tries[0] == 0 && !double.IsNaN(ear.noticed[0]) && (temper.name == "wandering" || temper.name == "careful" && ear.times[0] >= SeenOften);

    partial void WantsToGo(ref bool wonders) => wonders = WouldSail() >= 0 || SinceNew >= Patience && StraightAtTheStar || SinceNew >= Patience && Leans(out _) != null;

    partial void Follows(ref bool gone)
    {
        int c = WouldSail();
        if (c < 0)
        {
            if (SinceNew < Patience) return;
            if (StraightAtTheStar)
            {
                gone = true;
                GoesTo(0);
                return;
            }
            if (Leans(out c) is not { } next) return;
            ear.leans[c]++;
            leant = c + 1;
            if (double.IsNaN(ear.went[c])) ear.went[c] = played;
            HeardSays(c, $"of the shores they had not walked they took one that way, {sea.KmBetween(at, next.key):0} km");
            gone = Set(next.key);
            return;
        }
        gone = true;
        GoesTo(c);
    }

    void GoesTo(int c)
    {
        ear.tries[c]++;
        if (double.IsNaN(ear.sailed[c])) ear.sailed[c] = played;
        double began = played;
        SailsByTheMark(c);
        ear.away += played - began;
        ear.voyages.Add((began, played, c));
        triedAt[c] = played;
    }

    float SteersBy(int c) => (Seeded.Unit(e.seed * 31 + players, c * 17 + 9, temper.name.Length * 7 + ear.tries[c]) * 2f - 1f) * SteersOff;

    void SailsByTheMark(int c)
    {
        if (marks[c] != null && at != marks[c].isle && !Go((int)marks[c].isle)) return;
        HeardSays(c, marks[c] != null ? "they sail by the mark" : "they sail straight at the star");
        float toward = marks[c]?.toward ?? CitiesHeard.Bearing(World.Offset(World.Wrap(pos), signs[c].at));
        float km = marks[c] != null ? GivesUpKm : StarKm;
        goesThere = metBetween ? CitiesHeard.Between(signs[c], at, World.Wrap(sea.Of(at).centre), heardSea, along) : Array.Empty<HeardSign>();
        float off = SteersBy(c);
        SailsOut(toward + off, km, c);
        while (Meets(c) is { } met)
        {
            HaltsAt(met, c);
            if (Over || InSight(c)) break;
            SailsOut(met.toward + (off *= 0.5f), km, c);
        }
        if (InSight(c)) Arrives(c);
        else
        {
            HeardSays(c, "they gave it up on the open sea");
            Nearest();
        }
    }

    bool Moored() => (pos - sea.Of(at).centre).magnitude < 1f;

    Isle InTheCone(float bearing)
    {
        var home = sea.Of(Home).centre;
        float out_ = World.Distance(home, pos);
        Isle best = null;
        float least = float.PositiveInfinity;
        foreach (var i in world.isles)
        {
            if (i.HandMade || !sea.sighted.Contains(i.key) || sea.visited.Contains(i.key) || Stormy(i) || double.IsInfinity(WaySeconds(at, i.key)) || sea.KmBetween(at, i.key) > HopKm) continue;
            var off = World.Offset(home, i.centre);
            if (off.magnitude < out_ + 3000f || Mathf.Abs(Mathf.DeltaAngle(CitiesHeard.Bearing(off), bearing)) > Cone) continue;
            float far = World.Distance(pos, i.centre) * (i.people != null ? 0.5f : 1f);
            if (far < least) (least, best) = (far, i);
        }
        return best;
    }

    HeardSign Meets(int c)
    {
        if (Over) return null;
        var there = Array.Find(goesThere, s => !metThere.Contains(s.thing) && World.Distance(World.Wrap(pos), s.at) < CitiesHeard.MetKm(s.thing, Hour) * 1000f);
        if (there == null) return null;
        var here = SkyAt(pos);
        return here.fog > 0.5f || here.storm > 0.3f ? null : there;
    }

    void HaltsAt(HeardSign met, int c)
    {
        metThere.Add(met.thing);
        if (double.IsNaN(ear.met[c])) ear.met[c] = played;
        New("half way", $"{met.thing}");
        HeardSays(c, $"half way there: {met.thing}");
        Sail(pos + World.Offset(World.Wrap(pos), met.at), null, -1);
        if (!Over) Pass(Halts, 1.0, "ashore");
    }

    bool SailsOut(float bearing, float km, int c)
    {
        var way = new Vector2(Mathf.Sin(bearing * Mathf.Deg2Rad), Mathf.Cos(bearing * Mathf.Deg2Rad));
        if (Moored()) pos = sea.Of(at).centre + way * sea.Of(at).land;
        return Sail(pos + way * (km * 1000f), () => InSight(c) || Meets(c) != null, -1);
    }

    bool InSight(int c)
    {
        var s = signs[c].inSight;
        float away = World.Distance(World.Wrap(pos), signs[c].at);
        if (away > CitiesHeard.SeenKm(signs[c].city, Hour) * 1000f) return false;
        var here = SkyAt(pos);
        float left = Mathf.Exp(-away / Air.ReachIn(here.local.humidity));
        bool day = here.sunHeight > 0.03f, clear = here.fog < 0.5f && here.storm < 0.3f;
        bool sees = signs[c].city switch
        {
            HeardCity.AboveTheClouds => day ? clear && left > 0.2f && (here.local.overcast < 0.6f || away < 14000f) : clear && here.local.overcast < 0.5f && Hour >= CitiesHeard.StarFrom,
            HeardCity.InTheCave => day && clear && left > 0.2f,
            _ => clear,
        };
        if (sees && double.IsNaN(ear.inSight[c]))
        {
            ear.inSight[c] = played;
            New("half way", $"{s.thing}");
            HeardSays(c, $"in sight, {away / 1000f:0} km off, at {Hour:0} o'clock");
        }
        return sees;
    }

    void Arrives(int c)
    {
        var to = pos + World.Offset(World.Wrap(pos), signs[c].at);
        do
        {
            if (Meets(c) is { } met) HaltsAt(met, c);
            if (Over || !Sail(to + (pos - to).normalized * 500f, () => Meets(c) != null, -1) || Over) return;
        }
        while (Meets(c) != null);
        ear.arrived[c] = played;
        New("landed", $"{signs[c].city}");
        HeardSays(c, "they are there");
        Pass(Stays, 1.0, "ashore");
        if (seesItsEyes && !Over) New("view", $"the last of what {signs[c].city} has to show");
        if (itsPeopleKnow && !Over && ShoreToldThere() is { } told)
        {
            sea.sighted.Add(told.key);
            HeardSays(c, $"somebody there knows a shore {World.Distance(pos, told.centre) / 1000f:0} km off");
            Sail(told.centre + (pos - told.centre).normalized * told.land, null, told.key);
            if (!Over) Arrive(told.key);
            return;
        }
        Nearest();
    }

    Isle ShoreToldThere() => world.isles.Where(i => !i.HandMade && !sea.visited.Contains(i.key) && !Stormy(i) && (i.centre - pos).magnitude < ToldWithinKm * 1000f).OrderBy(i => (i.centre - pos).magnitude).FirstOrDefault();

    void Nearest()
    {
        var near = world.isles.Where(i => sea.sighted.Contains(i.key)).OrderBy(i => (i.centre - pos).magnitude - i.land).First();
        if (Over) return;
        Sail(near.centre + (pos - near.centre).normalized * near.land, null, near.key);
        Arrive(near.key);
    }

    public void Dull(WayTold told)
    {
        for (int n = 1; n < told.cuts.Count; n++)
        {
            if (!told.Whole(n)) continue;
            var at = Judged.Moments(told, n);
            var ends = at.Append(told.Ends(n)).ToList();
            double last = told.Began(n), from = last, most = 0.0;
            foreach (double t in ends)
            {
                if (t - last > most) (most, from) = (t - last, last);
                last = t;
            }
            var gap = passed.Where(p => p.played >= from && p.played < from + most).ToList();
            string doing = string.Join(", ", gap.GroupBy(p => p.what).OrderByDescending(g => g.Sum(p => p.minutes)).Select(g => $"{g.Key} {g.Sum(p => p.minutes) / 60.0:0}"));
            float Far(Vector2 p) => World.Distance(World.Wrap(p), World.HomeCentre) / 1000f;
            ear.dull.Add($"{n + 1}|{(Judged.Worth(told, n) ? "worth" : "dull")}|{at.Count}|{most / 60.0:0}|{Judged.Idle(told, n):0}|{(told.shipAt < from ? "ship" : "before")}|{(gap.Count > 0 ? $"{Far(gap[0].at):0} to {Far(gap[^1].at):0} km" : "")}|{doing}|{from:0}|{string.Join(" / ", told.log.Where(l => l.played >= from && l.played <= from + most + 1.0).Select(l => $"{(l.played - from) / 60.0:0}: {l.text}"))}");
        }
    }

    public void Told()
    {
        ear.shores = sea.visited.Count;
        ear.endsKm = World.Distance(World.Wrap(pos), World.HomeCentre) / 1000f;
        ear.ordered = e.orderedAt;
        ear.afloat = e.shipAt;
    }
}
