using System.Collections.Generic;
using UnityEngine;

// The wreck's pieces on the castaway's beach as building-kit parts (C176, the user: "the wreck broken believably"), each in its own frame along +z: a log hewn with its axe-cut ends showing pale; a plank of the lost ship cut square at one end and broken at the other into splinters of a few lengths; a spar with a sail rolled round it and lashed in rope turns. PartsMesh draws them, the land through PartsDrawn (R41); WreckPartsTests hold their sizes.
public static class WreckParts
{
    public const int Splinters = 4, SailTurns = 3;
    public const float SplinterMost = 0.34f, SplinterLeast = 0.06f;
    const int Seed = 1176;

    static BuiltParts.Part P(BuiltParts.Kind kind, KitLook look, BuiltParts.Shape shape, Vector3 at, Vector3 size, Quaternion turn) => new(kind, look, shape, at, size, turn, "the wreck");

    public static List<BuiltParts.Part> Log(float thick, float length)
    {
        var log = P(BuiltParts.Kind.Keel, KitLook.Log, BuiltParts.Shape.Hewn, Vector3.zero, new Vector3(thick, thick, length), Quaternion.identity);
        return new List<BuiltParts.Part>
        {
            log,
            P(BuiltParts.Kind.Rung, KitLook.Sealed, BuiltParts.Shape.Round, PartsMesh.HewnEnd(log, false) + Vector3.forward * 0.004f, new Vector3(thick * 0.55f, thick * 0.55f, 0.014f), Quaternion.identity),
            P(BuiltParts.Kind.Rung, KitLook.Sealed, BuiltParts.Shape.Round, PartsMesh.HewnEnd(log, true) - Vector3.forward * 0.004f, new Vector3(thick * 0.4f, thick * 0.4f, 0.014f), Quaternion.identity),
        };
    }

    public static float SplinterLong(int plank, int i) => Mathf.Lerp(SplinterLeast, SplinterMost, Seeded.Unit(Seed, plank, i));

    public static List<BuiltParts.Part> BrokenPlank(float length, float wide, float thick, int plank)
    {
        var list = new List<BuiltParts.Part>();
        float body = length - SplinterMost;
        list.Add(P(BuiltParts.Kind.Board, KitLook.WornPlank, BuiltParts.Shape.Box, new Vector3(0f, 0f, -length * 0.5f + body * 0.5f), new Vector3(wide, thick, body), Quaternion.identity));
        float each = wide / Splinters, from = -length * 0.5f + body - 0.02f;
        for (int i = 0; i < Splinters; i++)
        {
            float reach = SplinterLong(plank, i) + 0.02f, x = -wide * 0.5f + each * (i + 0.5f);
            float lift = (Seeded.Unit(Seed, plank, i, 1) - 0.5f) * thick * 0.4f, splay = (Seeded.Unit(Seed, plank, i, 2) - 0.5f) * 10f;
            list.Add(P(BuiltParts.Kind.Board, KitLook.WornPlank, BuiltParts.Shape.Pointed, new Vector3(x, lift, from + reach * 0.5f), new Vector3(each * 0.92f, thick * 0.8f, reach), Quaternion.Euler(0f, splay, 0f)));
        }
        return list;
    }

    public static List<BuiltParts.Part> CrossLashing(Vector3 at, float beam, Vector3 logAt, float log)
    {
        var list = new List<BuiltParts.Part>();
        BuiltParts.Turns(list, at, Quaternion.Euler(0f, 90f, 0f), beam, BuiltParts.BeamTurns);
        foreach (float side in new[] { -1f, 1f })
            BuiltParts.Turns(list, new Vector3(logAt.x, logAt.y, at.z + side * (beam * 0.5f + BuiltParts.Rope * 3f)), Quaternion.identity, log, BuiltParts.LogTurns);
        return list;
    }

    public static List<BuiltParts.Part> RolledSail(float spar, float rolled, float rolledLong, float rolledAt)
    {
        var list = new List<BuiltParts.Part>
        {
            P(BuiltParts.Kind.Mast, KitLook.Log, BuiltParts.Shape.Tapered, Vector3.zero, new Vector3(spar, spar, 4f), Quaternion.identity),
            P(BuiltParts.Kind.FurledSail, KitLook.Cloth, BuiltParts.Shape.Round, new Vector3(0f, 0f, rolledAt), new Vector3(rolled, rolled, rolledLong), Quaternion.identity),
        };
        for (int i = 0; i < SailTurns; i++)
            BuiltParts.Turns(list, new Vector3(0f, 0f, rolledAt + rolledLong * (i / (SailTurns - 1f) - 0.5f) * 0.8f), Quaternion.identity, rolled, 2);
        return list;
    }
}
