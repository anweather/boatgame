using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// The walk into a great city's buildings (C59, C64; tools/measure/city/city.mjs --walk-in): one of each kind made to be entered, nearest the market (a rib house by each form; its door not locked, one shut first), each walked into and out as a player's own feet go (KitWalkedIn), then a door that is locked (LockedDoorTried); each a CITY WALK IN line.
public static class CityWalkIn
{
    const float ReadyWithin = 180f;

    static readonly List<string> said = new();

    public static bool Walking { get; private set; }
    public static int Walked { get; private set; }
    public static int Failed { get; private set; }
    public static IReadOnlyList<string> Said => said;
    public static HashSet<string> OnlyKinds { get; set; }

    public static IEnumerator All(CityScene c)
    {
        Walking = true;
        Walked = Failed = 0;
        said.Clear();
        var s = Sailor.Mine;
        var doors = CityIndoorsShown.Instance;
        float wait = GameClock.Time + ReadyWithin;
        while (doors != null && !doors.Ready && GameClock.Time < wait) yield return null;
        foreach (var (kind, kit) in Chosen(c, doors))
        {
            if (s == null) break;
            if (OnlyKinds != null && !OnlyKinds.Contains(kind)) continue;
            var walked = new KitWalkedIn(c, s, doors, kit, FirstDoorway(c, doors, kit));
            for (var walk = walked.Walk(); walk.MoveNext();) yield return walk.Current;
            Walked++;
            Say(walked.Said(kind), walked.Held);
        }
        if (doors != null && doors.Ready && s != null) yield return new LockedDoorTried(c, s, doors).Try();
        s?.TestLook(() => null);
        s?.TestMove(Vector2.zero);
        Debug.Log(string.Format("CITY WALK IN done: {0} walked, {1} failed", Walked, Failed));
        Walking = false;
    }

    public static void Say(string line, bool held)
    {
        if (!held) Failed++;
        said.Add(line);
        Debug.Log(line);
    }

    static int FirstDoorway(CityScene c, CityIndoorsShown doors, int kit)
    {
        var r = c.Blocks.kits[kit].recipe;
        if (doors == null || !doors.Ready || r.thresholds.Count == 0) return -1;
        var front = r.thresholds[0];
        foreach (var t in r.thresholds) if (t.lo.z < front.lo.z) front = t;
        return doors.Indoors.DoorwayOf(kit, (front.lo.x + front.hi.x) * 0.5f);
    }

    static Dictionary<string, int> Chosen(CityScene c, CityIndoorsShown doors)
    {
        var chosen = new Dictionary<string, int>();
        foreach (bool shutOnly in new[] { true, false })
        {
            var already = new HashSet<string>(chosen.Keys);
            for (int kit = 0; kit < c.Blocks.kits.Count; kit++)
            {
                var k = c.Blocks.kits[kit];
                if (!k.recipe.Walled || k.recipe.thresholds.Count == 0) continue;
                int doorway = FirstDoorway(c, doors, kit);
                if (doorway >= 0 && !(doors.Indoors.Open(doorway, doors.UnderNow(doorway)) ? !shutOnly : !doors.UnderNow(doorway).Locked)) continue;
                string kind = k.recipe.type + (KitBlueprints.Has(k.recipe.type) ? " " + (k.recipe.variant.tall * 2 + k.recipe.variant.extra) : "");
                if (already.Contains(kind)) continue;
                if (!chosen.TryGetValue(kind, out var had) || FromTheMarket(c, kit) < FromTheMarket(c, had)) chosen[kind] = kit;
            }
        }
        return chosen;
    }

    static float FromTheMarket(CityScene c, int kit)
    {
        var corner = c.Blocks.kits[kit].corner;
        return (new Vector2(corner.x, corner.z) - c.Plan.market).sqrMagnitude;
    }
}
