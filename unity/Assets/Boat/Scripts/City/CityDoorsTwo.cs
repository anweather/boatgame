using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Two players at a great city in the sailing world pushing its doors (C77, a measurer; tools/make/net.mjs citytwo): a game started with -city-doors-two, once the city laid in the world (CitiesInWorld) has its doors made, in each of Pushes rounds, RoundEvery apart from StartsAt of the world's clock (one moment for every machine, whenever its doors were made before it), picks the two home doors nearest the market that are shut and unlocked then and not yet pushed (Free: the same on every machine, the same plan and the same hour), stands the host before the first and the crew member before the second and has each push its own by hand (CityWalk.PushByHand: the crew member's push asked of the host); SaidAfter into each round every machine says each door pushed so far as the day and the hands have it now (CityIndoors.Open, not the leaf last read near the eye), for the tool to set side by side (CITY DOORS TWO round).
public class CityDoorsTwo : MonoBehaviour
{
    public const string Flag = "-city-doors-two";
    public const int Pushes = 10;
    public const float StartsAt = 180f, StartAfter = 10f, RoundEvery = 10f, SaidAfter = 7f, ReadyWithin = 300f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Listen()
    {
        if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), Flag) < 0 || CityStart.In) return;
        new GameObject("City doors, two players").AddComponent<CityDoorsTwo>();
    }

    static void Say(string line) => Debug.Log("CITY DOORS TWO " + line);

    static IEnumerator Until(double world)
    {
        while (GameClock.World < world) yield return null;
    }

    static string Now(CityIndoorsShown doors, int d) => doors.Indoors.Open(d, doors.UnderNow(d)) ? "open" : doors.UnderNow(d).Locked ? "locked" : "shut";

    static List<int> Free(CityIndoorsShown doors, CityScene city, List<int> pushed)
    {
        var chosen = new List<(int index, float far)>();
        foreach (var d in doors.Indoors.doorways)
        {
            if (d.door == null || d.door.keeping != DoorKeeping.Home || pushed.Contains(d.index) || !doors.Opens(d.index)) continue;
            var now = doors.UnderNow(d.index);
            if (now.state != DoorState.Shut || now.Locked || doors.Indoors.Open(d.index, now)) continue;
            chosen.Add((d.index, (d.at - city.Plan.market).sqrMagnitude));
        }
        chosen.Sort((a, b) => a.far.CompareTo(b.far) != 0 ? a.far.CompareTo(b.far) : a.index.CompareTo(b.index));
        return chosen.ConvertAll(c => c.index);
    }

    IEnumerator Start()
    {
        float wait = GameClock.Time + ReadyWithin;
        while (GameClock.Time < wait && (CitiesInWorld.Instance == null || !CitiesInWorld.Instance.LaidHere || CityIndoorsShown.Instance == null || !CityIndoorsShown.Instance.Ready)) yield return null;
        var doors = CityIndoorsShown.Instance;
        var city = CitiesInWorld.Instance != null ? CitiesInWorld.Instance.Laid : null;
        if (doors == null || !doors.Ready || city == null)
        {
            Say("FAILED: no city with its doors made within " + ReadyWithin + " s");
            yield break;
        }
        double at = System.Math.Max(StartsAt, System.Math.Ceiling((GameClock.World + StartAfter) / 30.0) * 30.0);
        if (at > StartsAt) Say(string.Format(System.Globalization.CultureInfo.InvariantCulture, "its doors made late: the rounds begin at {0:0} s of the world, not {1:0}", at, StartsAt));
        yield return Until(at);
        var s = Sailor.Mine;
        bool crew = Shared.Crew;
        var pushed = new List<int>();
        for (int r = 0; r < Pushes; r++)
        {
            double begins = at + r * RoundEvery;
            yield return Until(begins);
            var free = Free(doors, city, pushed);
            if (free.Count < 2)
            {
                Say("FAILED: no two shut and unlocked home doors left in round " + r);
                yield break;
            }
            int hosts = free[0], crews = free[1], mine = crew ? crews : hosts;
            pushed.Add(hosts);
            pushed.Add(crews);
            Say(string.Format(System.Globalization.CultureInfo.InvariantCulture, "round {0} chosen at {1:0} s by {2}: the host's {3}, the crew member's {4}", r, begins, crew ? "the crew member" : "the host", hosts, crews));
            if (s != null)
            {
                s.Fly(false);
                var stand = doors.DoorwayWorld(mine, CityWalk.BeforeTheDoor);
                var look = doors.DoorwayWorld(mine, 0f) - stand;
                s.Strand(stand, Mathf.Atan2(look.x, look.z) * Mathf.Rad2Deg);
                float settle = GameClock.Time + 1.5f;
                while (GameClock.Time < settle) yield return null;
                yield return CityWalk.PushByHand(doors, mine);
            }
            yield return Until(begins + SaidAfter);
            var seen = new System.Text.StringBuilder();
            foreach (int d in pushed) seen.Append(doors.Indoors.Open(d, doors.UnderNow(d)) ? '1' : '0');
            Say(string.Format(System.Globalization.CultureInfo.InvariantCulture, "round {0} {1}: pushed {2}, the host's {3} {4}, the crew member's {5} {6}; every door pushed so far {7} ({8})", r, crew ? "the crew member" : "the host", mine, hosts, Now(doors, hosts), crews, Now(doors, crews), seen, string.Join(",", pushed)));
        }
        Say((crew ? "the crew member" : "the host") + " done");
    }
}
