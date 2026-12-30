using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;

// Two players at a great city in the sailing world pushing its doors (C77, a measurer; tools/make/net.mjs citytwo): a game started with -city-doors-two, once the city laid in the world (CitiesInWorld) has its doors made, in each of Pushes rounds, RoundEvery apart from StartsAt of the world's clock (one moment for every machine, whenever its doors were made before it), picks the two home doors nearest the market that are shut and unlocked then and not yet pushed (Free: the same on every machine, the same plan and the same hour), stands the host before the first and the crew member before the second and has each push its own by hand (CityWalk.PushByHand: the crew member's push asked of the host); SaidAfter into each round every machine says each door pushed so far as the day and the hands have it now (CityIndoors.Open, not the leaf last read near the eye), for the tool to set side by side (CITY DOORS TWO round). With -city-doors-away (C80; net.mjs cityaway) the host is then carried seaward from the quay's end, flying over the sea, at least AwayOff and on until PastTheDrop beyond where its city's island is dropped (Reach.DropBeyond past the island's edge; #1419: 6 km was 4157 m past a 1896 m island, short of the 4600 m drop), until its city is let go; the crew member pushes ten more home doors by hand, AwayPushEvery apart, each asked of the host, which keeps it (CityDoorsTold.Kept) as it has no doors there; the host comes back to where it stood, lays the city again, takes the kept swings as its doors are made, and CheckedAfter after its return each machine says the doors pushed while the host was away as it has them (CITY DOORS TWO away check).
public class CityDoorsTwo : MonoBehaviour
{
    const string Flag = "-city-doors-two", HourFlag = "-city-hour";
    public const int Pushes = 10;
    const float StartsAt = 180f, StartAfter = 10f, RoundEvery = 10f, SaidAfter = 7f, HourStep = 10f, HourFound = 0.5f, LeapAhead = 20f, AwayAfter = 10f;
    const double RoundsBeginOn = 30.0;
    public const float ReadyWithin = 300f;

    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Listen()
    {
        if (!CommandLine.Has(Flag) || CityStart.In) return;
        new GameObject("City doors, two players").AddComponent<CityDoorsTwo>();
    }

    public static void Say(string line) => Debug.Log("CITY DOORS TWO " + line);

    public static string F(string format, params object[] args) => string.Format(Inv, format, args);

    public static double WorldAtHour(System.Func<double, float> hourAt, double from, float hour)
    {
        static float Ahead(float now, float wanted) => ((wanted - now) % 24f + 24f) % 24f;
        double before = from;
        float left = Ahead(hourAt(before), hour);
        if (left < 1e-4f) return before;
        for (double after = from + HourStep; after < from + 3.0 * 86400.0; after += HourStep)
        {
            float leftAfter = Ahead(hourAt(after), hour);
            if (leftAfter > left)
            {
                double lo = before, hi = after;
                while (hi - lo > HourFound)
                {
                    double mid = (lo + hi) / 2.0;
                    if (Ahead(hourAt(mid), hour) > left) hi = mid; else lo = mid;
                }
                return hi;
            }
            before = after;
            left = leftAfter;
        }
        return from;
    }

    public static IEnumerator Until(double world)
    {
        while (GameClock.World < world) yield return null;
    }

    double begin;

    IEnumerator Start()
    {
        float wait = GameClock.Time + ReadyWithin;
        while (GameClock.Time < wait && !CityHomeDoors.Ready) yield return null;
        var doors = CityIndoorsShown.Instance;
        var city = CitiesInWorld.Instance != null ? CitiesInWorld.Instance.Laid : null;
        if (doors == null || !doors.Ready || city == null)
        {
            Say("FAILED: no city with its doors made within " + ReadyWithin + " s");
            yield break;
        }
        if (SwitchValue.Number(HourFlag, out float hour))
            for (var leap = LeapToTheHour(hour); leap.MoveNext();) yield return leap.Current;
        else
        {
            begin = System.Math.Max(StartsAt, System.Math.Ceiling((GameClock.World + StartAfter) / RoundsBeginOn) * RoundsBeginOn);
            if (begin > StartsAt) Say(F("its doors made late: the rounds begin at {0:0} s of the world, not {1:0}", begin, StartsAt));
        }
        yield return Until(begin);
        bool crew = Shared.Crew;
        var homes = new CityHomeDoors(city);
        for (int r = 0; r < Pushes; r++)
        {
            double begins = begin + r * RoundEvery;
            yield return Until(begins);
            var free = homes.Free(doors);
            if (free.Count < 2)
            {
                Say("FAILED: no two shut and unlocked home doors left in round " + r + "; " + CityHomeDoors.AllSaid(doors));
                yield break;
            }
            for (var round = Round(r, begins, doors, homes, free[0], free[1], crew); round.MoveNext();) yield return round.Current;
        }
        if (CommandLine.Has(CityDoorsAway.Flag)) yield return new CityDoorsAway(homes, crew).Play(begin + Pushes * RoundEvery + AwayAfter);
        Say((crew ? "the crew member" : "the host") + " done");
    }

    IEnumerator LeapToTheHour(float hour)
    {
        yield return Until(StartsAt);
        var people = CityFaces.People as CityPeopleFace;
        System.Func<double, float> hourAt = w => people != null ? people.HourAt(w) : CityFaces.Hour;
        double reached = WorldAtHour(hourAt, StartsAt + LeapAhead, hour);
        if (!Shared.Crew && reached < GameClock.World + LeapAhead) reached = WorldAtHour(hourAt, GameClock.World + LeapAhead, hour);
        Say(F("the city's hour {0:0.00} at {1:0} s of the world (now {2:0} s, its hour {3:0.00})", hour, reached, GameClock.World, CityFaces.Hour));
        if (!Shared.Crew && Shared.LeapTogether != null) Shared.LeapTogether(reached, new[] { LeapPlanned.EyeNow() }, () => GameClock.MoveWorldTo(reached));
        else if (!Shared.Crew) GameClock.MoveWorldTo(reached);
        yield return Until(reached);
        begin = reached + StartAfter;
        Say(F("the rounds begin at {0:0} s of the world, the city's hour {1:0.00}", begin, CityFaces.Hour));
    }

    static IEnumerator Round(int r, double begins, CityIndoorsShown doors, CityHomeDoors homes, int hosts, int crews, bool crew)
    {
        string me = crew ? "the crew member" : "the host";
        int mine = crew ? crews : hosts;
        homes.pushed.Add(hosts);
        homes.pushed.Add(crews);
        Say(F("round {0} chosen at {1:0} s by {2}: the host's {3}, the crew member's {4}", r, begins, me, hosts, crews));
        for (var push = CityHomeDoors.Push(doors, mine); push.MoveNext();) yield return push.Current;
        yield return Until(begins + SaidAfter);
        Say("round " + r + " each door: " + homes.EachPushed(doors));
        var open = new StringBuilder();
        foreach (int d in homes.pushed) open.Append(doors.Indoors.Open(d, doors.UnderNow(d)) ? '1' : '0');
        Say(F("round {0} {1}: pushed {2}, the host's {3} {4}, the crew member's {5} {6}; every door pushed so far {7} ({8})", r, me, mine, hosts, CityHomeDoors.Now(doors, hosts), crews, CityHomeDoors.Now(doors, crews), open, string.Join(",", homes.pushed)));
    }
}
