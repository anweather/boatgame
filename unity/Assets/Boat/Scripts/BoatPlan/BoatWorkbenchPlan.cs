using System.Collections.Generic;
using UnityEngine;

// The boat workbench's plan (C179, Scenes/Modules/BoatWorkbench.unity): every vessel on its own mooring in a row along the calm sea, the start raft, a raft of one's own, the village canoe with its float, the motor canoe, the ship and the wreck; how a mooring holds a boat (a soft spring to its place and its heading, no anchor line drawn); where the eye stands for a turntable, a close orbit and aboard; which of the four groups (hull, rigging, gear, inside) a drawn part belongs to by its name; and the faults a sweep counts: parts that float clear of every other part and bare shapes (a part drawn as a plain cube, sphere, cylinder or capsule).
public static class BoatWorkbenchPlan
{
    public enum Vessel { StartRaft, OwnRaft, VillageCanoe, MotorCanoe, Ship, Wreck }

    public enum PartGroup { Hull, Rigging, Gear, Inside }

    public const float Gap = 16f, Pull = 0.35f, Damp = 1.1f, TurnPull = 0.25f, TurnDamp = 1.2f, Slack = 0.05f;

    public static readonly Vessel[] All = { Vessel.StartRaft, Vessel.OwnRaft, Vessel.VillageCanoe, Vessel.MotorCanoe, Vessel.Ship, Vessel.Wreck };

    public static string NameOf(Vessel v) => v switch
    {
        Vessel.StartRaft => "Start raft",
        Vessel.OwnRaft => "Own raft",
        Vessel.VillageCanoe => "Village canoe",
        Vessel.MotorCanoe => "Motor canoe",
        Vessel.Ship => "Ship",
        _ => "Wreck",
    };

    public static bool TryNamed(string name, out Vessel vessel)
    {
        string wanted = Plain(name);
        foreach (var v in All)
            if (Plain(NameOf(v)) == wanted || Plain(v.ToString()) == wanted) { vessel = v; return true; }
        vessel = default;
        return false;
    }

    static string Plain(string s) => s.Replace(" ", "").Replace("-", "").ToLowerInvariant();

    public static float LengthOf(Vessel v) => v switch
    {
        Vessel.StartRaft or Vessel.OwnRaft => BoatDesign.Raft.length,
        Vessel.VillageCanoe => BoatDesign.Canoe.length,
        Vessel.MotorCanoe => BoatDesign.MotorCanoe.length,
        Vessel.Ship => BoatDesign.Ship.length,
        _ => 6f,
    };

    public static Vector3 Berth(Vessel v)
    {
        float x = 0f;
        foreach (var each in All)
        {
            float half = 0.5f * Mathf.Max(LengthOf(each), 6f);
            if (each == v) return new Vector3(x + half, 0f, 0f);
            x += 2f * half + Gap;
        }
        return Vector3.zero;
    }

    public static Vector3 Middle => 0.5f * (Berth(All[0]) + Berth(All[^1]));

    public static Vector3 Held(Vector3 off, Vector3 velocity) => new(-Pull * off.x - Damp * velocity.x, 0f, -Pull * off.z - Damp * velocity.z);

    public static float TurnHeld(float headingOff, float turning) => -TurnPull * headingOff - TurnDamp * turning;

    public enum Eye { Turntable, Orbit, Aboard }

    public static Vector3 EyeAt(Eye eye, Vector3 middle, float length, float turn)
    {
        float a = turn * Mathf.PI * 2f;
        var way = new Vector3(Mathf.Sin(a), 0f, -Mathf.Cos(a));
        return eye switch
        {
            Eye.Turntable => middle + way * (1.15f * length + 4f) + Vector3.up * (0.25f * length + 2f),
            Eye.Orbit => middle + way * (0.6f * length + 2f) + Vector3.up * (0.1f * length + 1.4f),
            _ => middle + new Vector3(0f, 2.2f + 0.08f * length, -0.3f * length),
        };
    }

    public static Vector3 LookAt(Eye eye, Vector3 middle, float length) => eye == Eye.Aboard ? middle + new Vector3(0f, 1.2f, 0.5f * length) : middle + Vector3.up * (0.08f * length + 0.4f);

    static readonly string[] RiggingWords = { "sail", "mast", "spar", "yard", "rope", "line", "stay", "shroud", "boom", "rig", "lashing", "pennant" };
    static readonly string[] InsideWords = { "below", "cabin", "inside", "hold", "bunk", "lantern", "table", "chest", "cask", "bench", "ceiling", "frame", "room", "stair", "hatch" };
    static readonly string[] GearWords = { "oar", "paddle", "anchor", "bucket", "rudder", "tiller", "wheel", "motor", "gear", "pole", "stores", "bailer", "net", "barrel", "flax", "resin", "timber" };

    public static PartGroup GroupOf(string partName)
    {
        string n = partName.ToLowerInvariant();
        foreach (var w in RiggingWords) if (n.Contains(w)) return PartGroup.Rigging;
        foreach (var w in InsideWords) if (n.Contains(w)) return PartGroup.Inside;
        foreach (var w in GearWords) if (n.Contains(w)) return PartGroup.Gear;
        return PartGroup.Hull;
    }

    public static bool Bare(string meshName)
    {
        string n = meshName.ToLowerInvariant();
        return n == "cube" || n == "sphere" || n == "cylinder" || n == "capsule" || n == "quad" || n == "plane";
    }

    public static List<int> FloatingClear(IReadOnlyList<Vector3> lows, IReadOnlyList<Vector3> highs, float slack = Slack)
    {
        var clear = new List<int>();
        for (int i = 0; i < lows.Count; i++)
        {
            bool touches = false;
            for (int j = 0; j < lows.Count && !touches; j++)
                touches = j != i && Overlap(lows[i], highs[i], lows[j], highs[j], slack);
            if (!touches) clear.Add(i);
        }
        return lows.Count > 1 ? clear : new List<int>();
    }

    static bool Overlap(Vector3 aLow, Vector3 aHigh, Vector3 bLow, Vector3 bHigh, float slack) =>
        aLow.x <= bHigh.x + slack && bLow.x <= aHigh.x + slack &&
        aLow.y <= bHigh.y + slack && bLow.y <= aHigh.y + slack &&
        aLow.z <= bHigh.z + slack && bLow.z <= aHigh.z + slack;
}
