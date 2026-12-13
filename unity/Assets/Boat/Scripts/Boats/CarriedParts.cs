using System.Collections.Generic;
using UnityEngine;

// The carried things as building-kit parts (B237, D18), each in its own frame with its length along +z and its middle at the origin: a bundle of flax as leaves tied twice, a lump of resin as two lumps run together, a rolled sail as cloth with rope turns round it, and the castaway's strip of sailcloth on its spar. Drawn for the land through ILandBoats (LandFacesFilled); a timber log is the wreck's hewn log (WreckParts.Log).
public static class CarriedParts
{
    public const int FlaxAcross = 3, FlaxUp = 3, FlaxTies = 2, RollTies = 3;
    public const float FlaxTieAt = 0.3f, RollTiesSpan = 0.8f;
    const int Seed = 1237;

    static ShipParts.Part P(ShipParts.Kind kind, KitLook look, ShipParts.Shape shape, Vector3 at, Vector3 size, Quaternion turn) => new(kind, look, shape, at, size, turn, "carried");

    public static List<ShipParts.Part> FlaxBundle(float wide, float high, float length)
    {
        var list = new List<ShipParts.Part>();
        float eachWide = wide / FlaxAcross, eachHigh = high / FlaxUp;
        for (int i = 0; i < FlaxAcross; i++)
            for (int j = 0; j < FlaxUp; j++)
            {
                int leaf = i * FlaxUp + j;
                float x = -wide * 0.5f + eachWide * (i + 0.5f), y = -high * 0.5f + eachHigh * (j + 0.5f);
                float leafLong = length * Mathf.Lerp(0.86f, 1f, Seeded.Unit(Seed, leaf, 0)), shift = (length - leafLong) * (Seeded.Unit(Seed, leaf, 1) - 0.5f);
                var turn = Quaternion.Euler((Seeded.Unit(Seed, leaf, 2) - 0.5f) * 2f, (Seeded.Unit(Seed, leaf, 3) - 0.5f) * 3f, (Seeded.Unit(Seed, leaf, 4) - 0.5f) * 30f);
                list.Add(P(ShipParts.Kind.FurledSail, KitLook.Flax, ShipParts.Shape.Blade, new Vector3(x, y, shift), new Vector3(eachWide * 1.1f, eachHigh * 0.8f, leafLong), turn));
            }
        float round = Mathf.Max(wide, high) * 0.92f;
        for (int t = 0; t < FlaxTies; t++)
            RaftParts.Turns(list, new Vector3(0f, 0f, (t == 0 ? -1f : 1f) * FlaxTieAt * length), Quaternion.identity, round, 2);
        return list;
    }

    public static List<ShipParts.Part> ResinLump(float size) => new()
    {
        P(ShipParts.Kind.Rung, KitLook.Resin, ShipParts.Shape.Hewn, new Vector3(0f, -size * 0.06f, 0f), new Vector3(size * 0.95f, size * 0.62f, size), Quaternion.Euler(0f, 20f, 0f)),
        P(ShipParts.Kind.Rung, KitLook.Resin, ShipParts.Shape.Hewn, new Vector3(size * 0.12f, size * 0.14f, -size * 0.08f), new Vector3(size * 0.55f, size * 0.45f, size * 0.6f), Quaternion.Euler(0f, 75f, 8f)),
    };

    public static List<ShipParts.Part> SailRoll(float thick, float length)
    {
        var list = new List<ShipParts.Part> { P(ShipParts.Kind.FurledSail, KitLook.Cloth, ShipParts.Shape.Round, Vector3.zero, new Vector3(thick * 0.94f, thick * 0.94f, length), Quaternion.identity) };
        for (int i = 0; i < RollTies; i++)
            RaftParts.Turns(list, new Vector3(0f, 0f, length * RollTiesSpan * (i / (RollTies - 1f) - 0.5f)), Quaternion.identity, thick * 0.94f, 2);
        return list;
    }

    public static List<ShipParts.Part> ClothStrip(Vector3 size) => new()
    {
        P(ShipParts.Kind.Flag, KitLook.Cloth, ShipParts.Shape.Cloth, Vector3.zero, size, Quaternion.identity),
        P(ShipParts.Kind.LadderRope, KitLook.Rope, ShipParts.Shape.Round, new Vector3(-size.x * 0.5f, 0f, 0f), new Vector3(size.z * 3f, size.y * 0.25f, size.z * 3f), Quaternion.Euler(90f, 0f, 0f)),
    };
}
