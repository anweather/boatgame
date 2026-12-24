using System.Collections;
using System.Globalization;
using UnityEngine;

// A great city's door worked by the scripted player's hand: looked at, waited for if something stands between, closed on and let go, and seen to swing. And where a player stands to do it.
public static class CityDoorHand
{
    public const float Before = 0.8f, OutsideBy = 1.8f, PastIt = 0.25f, Reached = 0.12f;
    const float LooksFor = 0.4f, ClearWithin = 4f, SwingsWithin = 3f, ShutSeenFor = 0.6f;

    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public static IEnumerator Push(CityIndoorsShown doors, int doorway)
    {
        var s = Sailor.Mine;
        var leaf = doors.LeafOf(doorway);
        if (s == null || leaf == null) yield break;
        var at = leaf.bounds.center;
        s.TestLook(() => at);
        for (var looked = MeasurerWait.Game(LooksFor); looked.MoveNext();) yield return looked.Current;
        string inTheWay = InTheWay(s, leaf);
        if (inTheWay != null)
        {
            float blockedFrom = GameClock.Time;
            while (GameClock.Time < blockedFrom + ClearWithin && InTheWay(s, leaf) != null) yield return null;
            string still = InTheWay(s, leaf);
            Debug.Log(string.Format(Inv, "CITY WALK door {0}: the hand's way to it {1}, {2}", doorway, inTheWay, still == null ? $"clear after {GameClock.Time - blockedFrom:0.0} s" : $"still {still} after {ClearWithin:0} s"));
        }
        s.TestClose(true);
        yield return null;
        yield return null;
        s.TestClose(false);
        float until = GameClock.Time + SwingsWithin;
        while (GameClock.Time < until && doors.OpenOf(doorway) && doors.AngleOf(doorway) < doors.Indoors.doorways[doorway].leaves[0].opens - 1f) yield return null;
        if (doors.OpenOf(doorway)) yield break;
        for (var shut = MeasurerWait.Game(ShutSeenFor); shut.MoveNext();) yield return shut.Current;
    }

    static string InTheWay(Sailor s, Collider leaf)
    {
        var cam = Camera.main;
        if (cam == null) return "seen by no camera";
        float reach = s.ArmsReach + CityIndoorsShown.ReachOver;
        if (!Physics.Raycast(cam.transform.position, cam.transform.forward, out var hit, reach, ~0, QueryTriggerInteraction.Ignore))
            return string.Format(Inv, "out of reach ({0:0.00} m to the leaf, the hand reaches {1:0.00} m)", Vector3.Distance(cam.transform.position, leaf.ClosestPoint(cam.transform.position)), reach);
        return hit.collider == leaf ? null : string.Format(Inv, "blocked by {0} at {1:0.00} m", hit.collider.name, hit.distance);
    }
}
