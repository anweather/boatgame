using System.Collections.Generic;
using UnityEngine;

// The city's boats, on the game's side (T114, moved out of CityScene so the city's scene names no boat): the raft, the village canoe and the ship (OwnRafts) the scene uses; a boat laid alongside the quay (LayAtQuay, CityScene.Berth) or afloat off the yard's ways (LayInYard, by the plan's slip and the ground as drawn: YardDeepest); the raft laid at a place (LayRaft); the boats the city has no use for turned off as the world's start does (LeaveOut: all but the raft, the ship, the own rafts, the stowed and the lashed and the canoe); which hulls step (HullsStepping).
public static class CityBoats
{
    public const float QuayRoom = 0.4f, YardDeepest = 2.5f;

    public static Boat Raft
    {
        get
        {
            foreach (var b in Every<Boat>.All)
                if (b != null && b.IsTheRaft && !b.Stowed) return b;
            return null;
        }
    }

    public static Boat Canoe
    {
        get
        {
            foreach (var b in Every<Boat>.All)
                if (b != null && b.design.name == BoatDesign.Canoe.name && !b.ownRaft) return b;
            return null;
        }
    }

    public static Boat Ship => OwnRafts.Instance != null ? OwnRafts.Instance.ship : null;

    public static int LeftOut { get; private set; }

    public static float BerthOff(Boat b) => b.design.beam * 0.5f + QuayRoom;

    public static void LayAtQuay(CityScene c, Boat b)
    {
        var at = c.Berth(BerthOff(b), out var turn);
        if (OwnRafts.Instance != null) OwnRafts.Instance.Lay(b, at, turn);
        else
        {
            b.Stow(false);
            b.Body.position = at;
            b.Body.rotation = turn;
            b.transform.SetPositionAndRotation(at, turn);
        }
        b.Afloat.MakeFast(null, 0f);
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CITY {0} laid alongside the quay, {1:0.0} m off its side", b.name, BerthOff(b)));
    }

    public static Vector2 OffTheWays(CityScene c, Boat b)
    {
        var slip = c.Plan.slip;
        float half = b != null ? b.design.length * 0.5f : ShipBerth.Needs.z * 0.5f;
        return slip.foot + slip.along.normalized * half;
    }

    public static bool LayInYard(CityScene c, Boat b)
    {
        var slip = c.Plan != null ? c.Plan.slip : null;
        if (slip == null || b == null) return false;
        if (!slip.Holds)
        {
            Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CITY the {0} does not hold her by its plan ({1:0.0} m at its foot, {2} points of way out); {3} not laid there", slip.yard.type.name, slip.depth, slip.wayOut.Count, b.name));
            return false;
        }
        var dir = slip.along.normalized;
        var mid = slip.afloat ? slip.foot + dir * (b.design.length * 0.5f) : OffTheWays(c, b);
        float shallowest = c.ShallowestUnder(mid, dir, b.design.length, b.design.beam);
        if (shallowest < YardDeepest)
        {
            Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CITY off the {0}'s ways the ground as drawn is {1:0.0} m under the sea at its shallowest under her (under {2:0.0} m wanted to float her); {3} not laid there", slip.yard.type.name, shallowest, YardDeepest, b.name));
            return false;
        }
        var at = c.World(new Vector3(mid.x, 0f, mid.y));
        var turn = Quaternion.LookRotation(new Vector3(dir.x, 0f, dir.y));
        if (OwnRafts.Instance != null) OwnRafts.Instance.Lay(b, at, turn);
        b.Afloat.MakeFast(null, 0f);
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CITY {0} laid off the {1}'s ways, her stern at its foot, {2:0.0} m of water under her at the shallowest", b.name, slip.yard.type.name, shallowest));
        return true;
    }

    public static void LayRaft(Vector3 at, Quaternion turn)
    {
        var raft = Raft;
        if (raft == null || raft.remote) return;
        raft.Afloat.MakeFast(null, 0f);
        raft.Body.position = at;
        raft.Body.rotation = turn;
        raft.transform.SetPositionAndRotation(at, turn);
        raft.Body.linearVelocity = Vector3.zero;
        raft.Body.angularVelocity = Vector3.zero;
        raft.Sharing.Jump(at, turn);
    }

    public static string LeaveOut()
    {
        var raft = Raft;
        var ship = Ship;
        var spare = new List<Boat>();
        foreach (var b in Every<Boat>.All)
            if (b != null && b != raft && b != ship && !b.ownRaft && !b.stowedAtStart && b.design.name != BoatDesign.Canoe.name && b.LashedTo == null) spare.Add(b);
        foreach (var b in spare) b.gameObject.SetActive(false);
        LeftOut = spare.Count;
        return string.Join(", ", spare.ConvertAll(b => b.name));
    }

    public static string HullsStepping()
    {
        var said = new List<string>();
        foreach (var h in Object.FindObjectsByType<Hull>(FindObjectsSortMode.None))
            if (h.isActiveAndEnabled)
            {
                var b = h.GetComponentInParent<Boat>();
                var rb = h.GetComponentInParent<Rigidbody>();
                said.Add(string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0}{1}{2}", h.name, b != null && b.Stowed ? " (stowed)" : "", rb != null && rb.isKinematic ? " (kinematic)" : rb != null && rb.IsSleeping() ? " (asleep)" : ""));
            }
        return said.Count + ": " + string.Join(", ", said);
    }
}
