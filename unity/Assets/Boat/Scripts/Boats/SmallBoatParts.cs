using System.Collections.Generic;
using UnityEngine;

// A carved boat's fittings as building-kit parts (C176, the user: "some of the wood planks on edges of boat are jagged and not cut clean"), in her own frame (+z forward, +x to starboard, her gunwale's middle at y = 0): a rail capping each gunwale along her sheer from end to end, a carved cap over each end where the two gunwales meet, thwarts across her lashed to the rails, the thole pins each oar or paddle works between, lashed to the rail, the steering oar's pins over her stern, the outrigger's float as a hewn log, and where a thing laid in her rests on her hollow (InsideAt). ShipMesh draws them; SmallBoatPartsTests hold them to her hull.
public static class SmallBoatParts
{
    public const int RailPieces = 14;
    public const float RailThick = 0.05f, RailHigh = 0.035f, CapLong = 0.32f, ThwartWide = 0.16f, ThwartThick = 0.035f, CapIn = 0.012f;
    public const KitLook Rail = KitLook.WornPlank, Plank = KitLook.WornPlank, Wood = KitLook.Log;

    static BuiltParts.Part P(BuiltParts.Kind kind, KitLook look, BuiltParts.Shape shape, Vector3 at, Vector3 size, Quaternion turn) => new(kind, look, shape, at, size, turn, "a carved boat");

    public static Vector3 GunwaleAt(BoatDesign d, float z, int side) => new Vector3(side * HullPlan.HalfWidth(d, z), HullPlan.TopAt(d, z), z);

    public static float Reach(BoatDesign d) => d.length * 0.5f - CapLong * 0.35f;

    public static List<BuiltParts.Part> Rails(BoatDesign d)
    {
        var list = new List<BuiltParts.Part>();
        float reach = Reach(d);
        foreach (int side in new[] { -1, 1 })
            for (int k = 0; k < RailPieces; k++)
            {
                float z0 = Mathf.Lerp(-reach, reach, k / (float)RailPieces), z1 = Mathf.Lerp(-reach, reach, (k + 1) / (float)RailPieces);
                var a = GunwaleAt(d, z0, side) + Vector3.up * (RailHigh * 0.5f);
                var b = GunwaleAt(d, z1, side) + Vector3.up * (RailHigh * 0.5f);
                var along = b - a;
                list.Add(P(BuiltParts.Kind.HandRail, Rail, BuiltParts.Shape.Round, (a + b) * 0.5f, new Vector3(RailThick, RailHigh, along.magnitude), Quaternion.LookRotation(along, Vector3.up)));
            }
        foreach (int end in new[] { -1, 1 })
        {
            float z = end * (d.length * 0.5f - CapLong * 0.5f - CapIn);
            float top = HullPlan.TopAt(d, z);
            list.Add(P(BuiltParts.Kind.Cap, Rail, BuiltParts.Shape.Pointed, new Vector3(0f, top + RailHigh * 0.3f, z), new Vector3(HullPlan.HalfWidth(d, z) * 2f + RailThick, RailHigh * 1.6f, CapLong), end > 0 ? Quaternion.identity : Quaternion.Euler(0f, 180f, 0f)));
        }
        return list;
    }

    public static List<BuiltParts.Part> Thwarts(BoatDesign d, float[] at)
    {
        var list = new List<BuiltParts.Part>();
        foreach (float z in at)
        {
            float half = HullPlan.HalfWidth(d, z), y = HullPlan.TopAt(d, z) - ThwartThick * 0.5f - 0.01f;
            list.Add(P(BuiltParts.Kind.Board, Plank, BuiltParts.Shape.Box, new Vector3(0f, y, z), new Vector3(half * 2f + RailThick * 0.6f, ThwartThick, ThwartWide), Quaternion.identity));
            foreach (int side in new[] { -1, 1 })
                RaftParts.Lashed(list, new Vector3(side * (half - 0.03f), y + 0.01f, z), Quaternion.Euler(0f, 90f, 0f), ThwartWide, ThwartThick + RailHigh + 0.02f);
        }
        return list;
    }

    public static List<BuiltParts.Part> OarPins(BoatDesign d, int side, Vector3 pivot)
    {
        var list = new List<BuiltParts.Part>();
        float top = HullPlan.TopAt(d, pivot.z), foot = top - 0.08f, high = pivot.y + 0.2f - foot;
        foreach (float z in new[] { -RaftParts.PinApart, RaftParts.PinApart })
            list.Add(P(BuiltParts.Kind.Post, Wood, BuiltParts.Shape.Round, new Vector3(pivot.x, foot + high * 0.5f, pivot.z + z), new Vector3(RaftParts.PinThick, RaftParts.PinThick, high), Quaternion.Euler(-90f, 0f, 0f)));
        BuiltParts.Turns(list, new Vector3(pivot.x, pivot.y + 0.1f, pivot.z), Quaternion.Euler(-90f, 0f, 0f), RaftParts.PinApart * 2f + RaftParts.PinThick, RaftParts.PinTurns);
        RaftParts.Lashed(list, new Vector3(pivot.x, top + RailHigh * 0.5f, pivot.z), Quaternion.identity, RailThick + 0.02f, RailHigh + 0.04f);
        return list;
    }

    public static List<BuiltParts.Part> SteerPins(BoatDesign d, Vector3 pivot)
    {
        var list = new List<BuiltParts.Part>();
        float foot = HullPlan.TopAt(d, pivot.z) - 0.06f, high = pivot.y + 0.2f - foot;
        foreach (float x in new[] { -RaftParts.PinApart, RaftParts.PinApart })
            list.Add(P(BuiltParts.Kind.Post, Wood, BuiltParts.Shape.Round, new Vector3(x, foot + high * 0.5f, pivot.z), new Vector3(RaftParts.PinThick, RaftParts.PinThick, high), Quaternion.Euler(-90f, 0f, 0f)));
        BuiltParts.Turns(list, new Vector3(0f, pivot.y + 0.1f, pivot.z), Quaternion.Euler(-90f, 0f, 0f), RaftParts.PinApart * 2f + RaftParts.PinThick, RaftParts.PinTurns);
        return list;
    }

    public static BuiltParts.Part FloatLog(BoatDesign d) => P(BuiltParts.Kind.Keel, KitLook.Log, BuiltParts.Shape.Hewn, new Vector3(0f, -d.depth * 0.5f, 0f), new Vector3(d.beam, d.depth, d.length), Quaternion.identity);

    public static List<BuiltParts.Part> Jar(float wide, float high)
    {
        var list = new List<BuiltParts.Part> { P(BuiltParts.Kind.Post, KitLook.Sealed, BuiltParts.Shape.Turned, Vector3.zero, new Vector3(wide, wide, high), Quaternion.Euler(-90f, 0f, 0f)) };
        BuiltParts.Turns(list, new Vector3(0f, high * 0.32f, 0f), Quaternion.Euler(-90f, 0f, 0f), wide * 0.8f, 2);
        BuiltParts.Turns(list, new Vector3(0f, -high * 0.05f, 0f), Quaternion.Euler(-90f, 0f, 0f), wide * 1.02f, 1);
        return list;
    }

    public static float InsideAt(BoatDesign d, float x, float z)
    {
        float top = HullPlan.TopAt(d, z), low = HullPlan.BottomAt(d, z);
        if (Mathf.Abs(x) >= HullPlan.HalfWidth(d, z)) return top;
        float a = low, b = top;
        for (int i = 0; i < 24; i++)
        {
            float m = (a + b) * 0.5f;
            if (HullPlan.HalfWidthAt(d, z, m) < Mathf.Abs(x)) a = m;
            else b = m;
        }
        return (a + b) * 0.5f;
    }

    public static float RestIn(BoatDesign d, float x, float z, float half) => Mathf.Max(InsideAt(d, x - half, z), Mathf.Max(InsideAt(d, x, z), InsideAt(d, x + half, z)));
}
