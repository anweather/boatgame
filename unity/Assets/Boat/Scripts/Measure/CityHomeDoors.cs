using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;

// A great city's home doors as the two-player door runs see them (CityDoorsTwo, CityDoorsAway): those shut and unlocked now, nearest the market first, the same on every machine; one pushed by the player's hand; and what each stands at, said.
public sealed class CityHomeDoors
{
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public readonly CityScene city;
    public readonly List<int> pushed = new();

    public CityHomeDoors(CityScene city) => this.city = city;

    public static bool Ready => CitiesInWorld.Instance != null && CitiesInWorld.Instance.LaidHere && CityIndoorsShown.Instance != null && CityIndoorsShown.Instance.Ready;

    public static IEnumerator Push(CityIndoorsShown doors, int door)
    {
        var s = Sailor.Mine;
        if (s == null) yield break;
        s.Fly(false);
        var stand = doors.DoorwayWorld(door, CityDoorHand.Before);
        var look = doors.DoorwayWorld(door, 0f) - stand;
        s.Strand(stand, Mathf.Atan2(look.x, look.z) * Mathf.Rad2Deg);
        for (var settle = MeasurerWait.Game(1.5f); settle.MoveNext();) yield return settle.Current;
        yield return CityDoorHand.Push(doors, door);
    }

    public static string Now(CityIndoorsShown doors, int d) => doors.Indoors.Open(d, doors.UnderNow(d)) ? "open" : doors.UnderNow(d).Locked ? "locked" : "shut";

    public List<int> Free(CityIndoorsShown doors)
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

    public string EachPushed(CityIndoorsShown doors)
    {
        var line = new StringBuilder();
        foreach (int d in pushed)
        {
            int held = doors.Indoors.HeldUnder(d);
            var under = doors.UnderNow(d);
            if (line.Length > 0) line.Append(", ");
            line.Append(string.Format(Inv, "{0} {1} held {2} now {3} ({4} {5})", d, doors.Indoors.Open(d, under) ? "open" : "shut", held < 0 ? "-" : held.ToString(Inv), CityIndoors.Code(under), under.state, under.sign));
        }
        return line.ToString();
    }

    public static string AllSaid(CityIndoorsShown doors)
    {
        int open = 0, shut = 0, locked = 0, stuck = 0;
        foreach (var d in doors.Indoors.doorways)
        {
            if (d.door == null || d.door.keeping != DoorKeeping.Home) continue;
            if (!doors.Opens(d.index)) { stuck++; continue; }
            var now = doors.UnderNow(d.index);
            if (doors.Indoors.Open(d.index, now)) open++; else if (now.Locked) locked++; else shut++;
        }
        return string.Format(Inv, "the city's hour {0:0.00}, its home doors {1} open, {2} shut, {3} locked, {4} with no leaf that opens", CityFaces.Hour, open, shut, locked, stuck);
    }
}
