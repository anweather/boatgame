using System.Collections;
using System.Globalization;
using UnityEngine;

// The locked home door nearest the market (CityWalkIn): pushed by a hand it must rattle and stay shut, and walked into it must not be passed.
public sealed class LockedDoorTried
{
    const float WalkedIntoFor = 4f, WalkedFor = 15f, Behind = 2f, PassedAt = -0.05f;
    const string Homes = "rib house";

    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    readonly CityScene c;
    readonly Sailor s;
    readonly CityIndoorsShown doors;

    public LockedDoorTried(CityScene c, Sailor s, CityIndoorsShown doors)
    {
        this.c = c;
        this.s = s;
        this.doors = doors;
    }

    int Nearest()
    {
        int best = -1;
        float near = float.MaxValue;
        foreach (var d in doors.Indoors.doorways)
        {
            if (doors.Indoors.kits[d.kit].recipe.type != Homes || !doors.UnderNow(d.index).Locked || doors.Indoors.Open(d.index, doors.UnderNow(d.index))) continue;
            float far = (d.at - c.Plan.market).sqrMagnitude;
            if (far < near) (near, best) = (far, d.index);
        }
        return best;
    }

    public IEnumerator Try()
    {
        int door = Nearest();
        if (door < 0)
        {
            Debug.Log("CITY WALK IN a locked door: none locked now");
            yield break;
        }
        var w = doors.Indoors.doorways[door];
        var kit = doors.Indoors.kits[w.kit];
        var outside = doors.DoorwayWorld(door, CityDoorHand.OutsideBy);
        var before = doors.DoorwayWorld(door, CityDoorHand.Before);
        var inside = doors.DoorwayWorld(door, -Behind);
        s.Fly(false);
        var look = before - outside;
        s.Strand(outside, Mathf.Atan2(look.x, look.z) * Mathf.Rad2Deg);
        for (var settle = MeasurerWait.Game(1f); settle.MoveNext();) yield return settle.Current;
        WalkToward(before);
        float until = GameClock.Time + WalkedFor;
        while (GameClock.Time < until && new Vector2(s.transform.position.x - before.x, s.transform.position.z - before.z).magnitude > CityDoorHand.Reached * 2f) yield return null;
        s.TestMove(Vector2.zero);
        int rattles = doors.Rattles;
        yield return CityDoorHand.Push(doors, door);
        bool rattled = doors.Rattles > rattles;
        WalkToward(inside);
        until = GameClock.Time + WalkedIntoFor;
        float deepest = float.MaxValue;
        while (GameClock.Time < until)
        {
            yield return null;
            var local = kit.Local(s.transform.position - c.World(Vector3.zero));
            deepest = Mathf.Min(deepest, w.face - local.z);
        }
        s.TestMove(Vector2.zero);
        bool held = deepest > PassedAt;
        CityWalkIn.Say(string.Format(Inv, "CITY WALK IN a locked door ({0}, {1}): pushed by a hand, {2}; walked into for {3:0} s, {4} (the feet {5:0.00} m before its face at the nearest)", kit.recipe.type, doors.UnderNow(door), rattled ? "it rattled and stayed shut" : "it did NOT rattle", WalkedIntoFor, held ? "not passed" : "PASSED", deepest), rattled && held);
    }

    void WalkToward(Vector3 mark)
    {
        s.TestLook(() => mark + Vector3.up * CityWalk.LooksOver);
        s.TestMove(Vector2.up);
    }
}
