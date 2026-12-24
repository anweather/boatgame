// The end of the played voyage (PlayedVoyage): the Evening Door stood on, home told of it, the great storm that is given that evening (RuiningStorm, StormOverHome) and nothing ordinary before it, everybody and their singers aboard, the open sea to the arch, and the landing, the first fire and the first morning at the new home (WholeWay, which steps what play steps: PeopleCarried, AboardAlive, RisingDeeds, NewHomeAlive). In every step nobody is in two places and nobody is nowhere.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed partial class PlayedVoyage
{
    public const float WalksTheDoor = 600f, HelpsShut = 480f, CrowdStep = 0.2f;

    public static NewHomeLaid Laid => laidDoor.Value;

    static readonly Lazy<NewHomeLaid> laidDoor = new(() =>
    {
        string folder = Under("StreamingAssets", EveningDoorHanded.FolderName);
        var isle = EveningDoorHanded.Read(folder, DoorRock.Read(folder));
        var laid = NewHomeLaid.HandIn(isle, EveningDoorHanded.Ground(isle));
        _ = laid.Plan;
        return laid;
    });

    public WholeWay crossing;
    public double picture = double.NaN;
    int ordinary;

    static readonly Vector2 Gate = EveningDoorPlace.Centre + new Vector2(-900f, EveningDoorIsle.SeawayNorth), Anchorage = EveningDoorPlace.Centre + new Vector2(150f, 6f);

    bool byHand;

    public void HasHerAndTheSong()
    {
        byHand = true;
        for (int k = 0; k < ShipPieces.Count; k++) book.PayAPieceByHand(world);
        world = Asks.yard.ReadyAt + 1.0;
        ship.Launch(world, Vector3.zero, 0f);
        ship.TakeTheWedge();
        OpensTheSong();
        song.Story.Knows(1234);
        AtHome();
    }

    List<Vector2> ToTheDoor()
    {
        var start = sea.ToCity(Asks.yard.city).fromDock;
        var way = new List<Vector2> { start };
        float round = sea.home.half + 500f;
        var c = sea.home.centre;
        float At(Vector2 p) => Mathf.Atan2(p.y - c.y, p.x - c.x);
        float from = At(start), to = At(Gate), by = Mathf.DeltaAngle(from * Mathf.Rad2Deg, to * Mathf.Rad2Deg) * Mathf.Deg2Rad;
        int steps = Mathf.CeilToInt(Mathf.Abs(by) / 0.2f);
        for (int k = 0; k <= steps; k++)
        {
            float a = from + by * k / Mathf.Max(1, steps);
            way.Add(c + round * new Vector2(Mathf.Cos(a), Mathf.Sin(a)));
        }
        way.Add(Gate);
        way.Add(Anchorage);
        return way;
    }

    public void StandsAtTheDoor()
    {
        if (faults.Count > 0) return;
        Begins("the Evening Door");
        if (!song.Story.Heard.SaysWhereToSail) Fault("they do not know where to sail");
        var way = ToTheDoor();
        if (!ToThePeakIfUnseen(way[0])) return;
        AtSea();
        if (!Sails(way, AskBoat.Ship, "to the Evening Door")) return;
        stands = EveningDoorPlace.Centre;
        seen.atTheDoor = true;
        Hands("walking the Evening Door", WalksTheDoor);
        if (!song.Story.SeenTheDoor) Fault("they stand at the Evening Door and it is not known");
        SavesHere();
        AtSea();
        if (!HomeOverTheDeep(Enumerable.Reverse(way).ToList())) return;
        if (song.Story.StormGivenAt > 0.0) Fault("the great storm was given before they told home of the Door");
        if (MaySay(TheFirstCanoes)) Fault("home speaks of the Evening Door before anybody has told them of it");
        AtHome();
        if (!MaySay(TheFirstCanoes)) Fault("nobody at home can say where the first canoes were bound");
    }

    void OrdinaryStorms(double from, double to)
    {
        if (!RuiningStorm.Begun(weather) || RuiningStorm.OverheadAt(weather) > to)
            foreach (var front in StormsAtHome.Until(seed, weather, Storms.Clock(weather.Weather(to), weather)))
            {
                double over = StormsAtHome.WorldOf(front.overheadAt, weather);
                if (over < from || over >= to) continue;
                ordinary++;
                if (RuiningStorm.StageAt(weather, over) != RuinStage.NotBegun) Fault("an ordinary storm came as the great one was on its way");
            }
    }

    public void TheGreatStorm()
    {
        if (faults.Count > 0) return;
        Begins("the great storm");
        for (int evening = 0; evening < 3 && song.Story.StormGivenAt <= 0.0; evening++)
        {
            SitsUntil(NextHere(SongKeeping.FireFrom, SongKeeping.FireTo - 0.6f), "the evening at the fire", () => song.Story.StormGivenAt > 0.0);
            double until = NextHere(SongKeeping.FireTo + 0.1f, 24f);
            while (world < until && song.Story.StormGivenAt <= 0.0) Listens();
        }
        if (song.Story.StormGivenAt <= 0.0)
        {
            Fault("they have the way and have stood there and told home, and no storm is given");
            return;
        }
        OrdinaryStorms(0.0, song.Story.StormGivenAt);
        Say($"{ordinary} ordinary storms over home before it");
        weather = StormOverHome.Timed(RuiningStorm.BeginAfterAny(seed, weather, song.Story.StormGivenAt), RuiningStorm.Village(seed));
        double strikes = RuiningStorm.OverheadAt(weather), past = RuiningStorm.PastAt(weather);
        Say($"the swell begins on day {RuiningStorm.BegunAt(weather) / GameDay.Seconds:0.0}, it strikes at {weather.HourAt(strikes, 0f, stands):0.0}");
        SitsUntil(strikes - HomeStorm.WordAt, "the gong");
        SavesHere();
        Hands("helping to shut the village", Math.Max(0.0, Math.Min(HelpsShut, strikes - world)) / pace.hands);
        double was = played;
        SitsUntil(past + 1.0, "the storm to go over");
        Say($"it is past after {(played - was) / 60.0:0} min on the hill");
        if (RuiningStorm.StageAt(weather, world) != RuinStage.Past) Fault("the storm is never past");
    }

    public void CarriesEverybody()
    {
        if (faults.Count > 0) return;
        Begins("everybody aboard");
        foreach (string deed in new[] { CrewWatched.Ship, CrewWatched.Afloat, CrewWatched.Guest, CrewWatched.Door })
            if (!spoken.Has(deed) && !(deed == CrewWatched.Guest && byHand)) Fault($"nobody at home was ever told of \"{deed}\"");
        ship.BeforeTheLastVoyage(true);
        if (ship.Age != ShipAge.LastNight) Fault("she is not dressed for the last voyage");
        var alongside = NextHere(6.5f, 9f);
        SitsUntil(alongside, "the morning after the storm");
        var w = crossing = new WholeWay(seed, Laid, Rows, Frames, world, EveningDoorPlace.Centre) { singers = song.Story.HomeOn.Count };
        var watch = new CrowdWatch(this);
        AtHome();
        while (double.IsInfinity(w.sails) || w.world < w.sails)
        {
            Crossing(watch, "bringing them aboard", w.world + 3600.0);
            Once(w.told.Count(CarriedAt.Boarding) > 0 && w.told.Count(CarriedAt.Aboard) > 6);
            if (faults.Count > 0) return;
        }
        if (w.told.Count(CarriedAt.Aboard) != CarryPlan.People) Fault($"{w.told.Count(CarriedAt.Aboard)} of {CarryPlan.People} are aboard");
        Begins("the last voyage");
        AtSea();
        var way = ToTheDoor();
        Hands("casting off", 10f);
        SavesHere();
        double left = world;
        if (!Sails(way, AskBoat.Ship, "to the Evening Door with everybody aboard")) return;
        double sailed = world - left;
        (w.world, w.sails) = (w.world + sailed - WholeWay.AtSea, w.sails + sailed - WholeWay.AtSea);
        watch.Forgets();
        Begins("the landing");
        stands = EveningDoorPlace.Centre;
        while (w.deeds.ashore.Count == 0 && faults.Count == 0)
        {
            Crossing(watch, "bringing them ashore", w.world + 3600.0);
            Once(w.told.Count(CarriedAt.Landed) > 6);
        }
        if (faults.Count > 0) return;
        if (w.told.Count(CarriedAt.Home) != CarryPlan.People) Fault("not everybody is ashore");
        Begins("the first evening and the first morning");
        double morning = NextHere(17.5f, 20f) + GameDay.Seconds * 0.55;
        while (world < morning && faults.Count == 0)
        {
            Crossing(watch, "with them", morning + 60.0, true);
            Once(w.Rising.FireLit);
        }
        if (!w.Rising.FireLit) Fault("the first fire is never lit");
        if (w.Seen.Count() != CarryPlan.People) Fault($"{w.Seen.Count()} of {CarryPlan.People} are there in the morning");
        picture = played;
        Say("the last picture: morning at the new home");
        Ends();
    }

    string onceIn;

    void Once(bool when)
    {
        if (!when || onceIn == Now.name) return;
        onceIn = Now.name;
        SavesHere();
    }

    void Crossing(CrowdWatch watch, string at, double most, bool sits = false)
    {
        crossing.Step(CrowdStep);
        watch.Look();
        double times = sits && pace.sits ? PassingTime.Sitting : pace.hands < 1.01f ? 1.0 : 1.0 / pace.hands;
        played += CrowdStep / times;
        world += CrowdStep;
        Counts(at, CrowdStep / times);
        if (world > most) Fault($"{Now.name}: {at} never ends");
    }

    sealed class CrowdWatch
    {
        readonly PlayedVoyage v;
        readonly Vector3[] was = new Vector3[CarryPlan.Everybody];
        readonly bool[] seen = new bool[CarryPlan.Everybody];
        ShipNow ship;

        public CrowdWatch(PlayedVoyage v) => this.v = v;

        public void Forgets() => Array.Clear(seen, 0, seen.Length);

        public void Look()
        {
            var w = v.crossing;
            for (int i = 0; i < CarryPlan.People + w.singers; i++)
            {
                var n = w.Now(i);
                if (!n.seen)
                {
                    bool housed = !CarryPlan.Guest(i) && w.Rising is { } r && r.Housed(HomeCast.All[i].hut);
                    if (!housed) v.Fault($"person {i} is nowhere, {w.told.Of(i).where}");
                    seen[i] = false;
                    continue;
                }
                if (w.AtHome(i) && w.OnTheShip(i % CarryPlan.People)) v.Fault($"person {i} is on the ship and at the new home");
                float jump = Mathf.Min((n.at - was[i]).magnitude, (w.ship.Local(n.at) - ship.Local(was[i])).magnitude);
                if (seen[i] && jump > 3.2f * CrowdStep + 0.22f) v.Fault($"person {i} jumps {jump:0.0} m, {n.act.name}, {w.told.Of(i).where}");
                (seen[i], was[i]) = (true, n.at);
            }
            ship = w.ship;
        }
    }
}
