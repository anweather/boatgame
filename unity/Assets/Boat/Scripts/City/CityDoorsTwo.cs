using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Two players at a great city in the sailing world pushing its doors (C77, a measurer; tools/make/net.mjs citytwo): a game started with -city-doors-two, once the city laid in the world (CitiesInWorld) has its doors made, picks at a shared moment of the world's clock the Pushes * 2 home doors nearest the market that are shut and unlocked (the same on every machine: the same plan and the same hour), and in each of Pushes rounds, RoundEvery apart, stands the host before the round's first door and the crew member before its second and has each push its own by hand (CityWalk.PushByHand: the crew member's push asked of the host); SaidAfter into each round every machine says what it sees of every chosen door (CITY DOORS TWO round), for the tool to set side by side.
public class CityDoorsTwo : MonoBehaviour
{
    public const string Flag = "-city-doors-two";
    public const int Pushes = 10;
    public const float StartAfter = 30f, RoundEvery = 10f, SaidAfter = 7f, ReadyWithin = 300f;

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
        double at = System.Math.Ceiling((GameClock.World + StartAfter) / 30.0) * 30.0;
        yield return Until(at);
        var chosen = new List<(int index, float far)>();
        foreach (var d in doors.Indoors.doorways)
        {
            if (d.door == null || d.door.keeping != DoorKeeping.Home) continue;
            var now = doors.UnderNow(d.index);
            if (now.state != DoorState.Shut || doors.Indoors.Open(d.index, now) || !doors.Opens(d.index)) continue;
            chosen.Add((d.index, (d.at - city.Plan.market).sqrMagnitude));
        }
        chosen.Sort((a, b) => a.far.CompareTo(b.far) != 0 ? a.far.CompareTo(b.far) : a.index.CompareTo(b.index));
        if (chosen.Count > Pushes * 2) chosen.RemoveRange(Pushes * 2, chosen.Count - Pushes * 2);
        var ids = chosen.ConvertAll(c => c.index);
        Say(string.Format(System.Globalization.CultureInfo.InvariantCulture, "chosen at {0:0} s, {1}: {2} doorways {3}", at, Shared.Crew ? "the crew member" : "the host", ids.Count, string.Join(",", ids)));
        if (ids.Count < Pushes * 2) yield break;
        var s = Sailor.Mine;
        bool crew = Shared.Crew;
        for (int r = 0; r < Pushes; r++)
        {
            double begins = at + 10.0 + r * RoundEvery;
            yield return Until(begins);
            int mine = crew ? ids[Pushes + r] : ids[r];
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
            foreach (int d in ids) seen.Append(doors.OpenOf(d) ? '1' : '0');
            Say(string.Format(System.Globalization.CultureInfo.InvariantCulture, "round {0} {1}: pushed {2}, sees {3}", r, crew ? "the crew member" : "the host", mine, seen));
        }
        Say((crew ? "the crew member" : "the host") + " done");
    }
}
