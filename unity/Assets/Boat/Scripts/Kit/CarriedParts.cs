using System.Collections.Generic;
using UnityEngine;

// The carried things as building-kit parts (B237, D18), each in its own frame with its length along +z and its middle at the origin: a bundle of flax as leaves tied twice, a lump of resin as two lumps run together, a rolled sail as cloth with rope turns round it (and shorter and thinner a length of cloth, a third of a sail), and the castaway's strip of sailcloth on its spar. Drawn by the land itself (PartsDrawn, R41; through the boats before); a timber log is the wreck's hewn log (WreckParts.Log). With them what a crew earns and buys (#1560, #1564): a coconut, a fish, and what the raft's next steps are carried to her as, the poles of the rack, the shelter rolled in its thatch, the woven mat rolled.
public static class CarriedParts
{
    public const int FlaxAcross = 3, FlaxUp = 3, FlaxTies = 2, RollTies = 3, ClothsASail = 3;
    public const float FlaxTieAt = 0.3f, RollTiesSpan = 0.8f, ClothLong = 0.62f, ClothThick = 0.13f;
    public const float NutSize = 0.2f, BundleLong = 1.15f, BundleThick = 0.27f, MatLong = 0.92f, MatThick = 0.15f;
    const int Seed = 1237;

    static BuiltParts.Part P(BuiltParts.Kind kind, KitLook look, BuiltParts.Shape shape, Vector3 at, Vector3 size, Quaternion turn) => new(kind, look, shape, at, size, turn, "carried");

    public static List<BuiltParts.Part> FlaxBundle(float wide, float high, float length)
    {
        var list = new List<BuiltParts.Part>();
        float eachWide = wide / FlaxAcross, eachHigh = high / FlaxUp;
        for (int i = 0; i < FlaxAcross; i++)
            for (int j = 0; j < FlaxUp; j++)
            {
                int leaf = i * FlaxUp + j;
                float x = -wide * 0.5f + eachWide * (i + 0.5f), y = -high * 0.5f + eachHigh * (j + 0.5f);
                float leafLong = length * Mathf.Lerp(0.86f, 1f, Seeded.Unit(Seed, leaf, 0)), shift = (length - leafLong) * (Seeded.Unit(Seed, leaf, 1) - 0.5f);
                var turn = Quaternion.Euler((Seeded.Unit(Seed, leaf, 2) - 0.5f) * 2f, (Seeded.Unit(Seed, leaf, 3) - 0.5f) * 3f, (Seeded.Unit(Seed, leaf, 4) - 0.5f) * 30f);
                list.Add(P(BuiltParts.Kind.FurledSail, KitLook.Flax, BuiltParts.Shape.Blade, new Vector3(x, y, shift), new Vector3(eachWide * 1.1f, eachHigh * 0.8f, leafLong), turn));
            }
        float round = Mathf.Max(wide, high) * 0.92f;
        for (int t = 0; t < FlaxTies; t++)
            BuiltParts.Turns(list, new Vector3(0f, 0f, (t == 0 ? -1f : 1f) * FlaxTieAt * length), Quaternion.identity, round, 2);
        return list;
    }

    public static List<BuiltParts.Part> ResinLump(float size) => new()
    {
        P(BuiltParts.Kind.Rung, KitLook.Resin, BuiltParts.Shape.Hewn, new Vector3(0f, -size * 0.06f, 0f), new Vector3(size * 0.95f, size * 0.62f, size), Quaternion.Euler(0f, 20f, 0f)),
        P(BuiltParts.Kind.Rung, KitLook.Resin, BuiltParts.Shape.Hewn, new Vector3(size * 0.12f, size * 0.14f, -size * 0.08f), new Vector3(size * 0.55f, size * 0.45f, size * 0.6f), Quaternion.Euler(0f, 75f, 8f)),
    };

    public static List<BuiltParts.Part> GuestsBundle(float wide, float high, float deep)
    {
        var list = new List<BuiltParts.Part>
        {
            P(BuiltParts.Kind.FurledSail, KitLook.Cloth, BuiltParts.Shape.Hewn, Vector3.zero, new Vector3(wide * 0.94f, high * 0.86f, deep * 0.94f), Quaternion.identity),
            P(BuiltParts.Kind.FurledSail, KitLook.Mat, BuiltParts.Shape.Round, new Vector3(0f, high * 0.36f, deep * 0.16f), new Vector3(high * 0.36f, high * 0.36f, wide * 1.04f), Quaternion.Euler(0f, 90f, 0f)),
            P(BuiltParts.Kind.FurledSail, KitLook.Cloth, BuiltParts.Shape.Hewn, new Vector3(wide * 0.1f, high * 0.46f, -deep * 0.2f), new Vector3(high * 0.3f, high * 0.24f, high * 0.3f), Quaternion.Euler(0f, 35f, 12f)),
        };
        for (int i = 0; i < RollTies - 1; i++)
            BuiltParts.Turns(list, new Vector3(wide * 0.5f * (i - 0.5f), 0f, 0f), Quaternion.Euler(0f, 90f, 0f), high * 0.98f, 2);
        return list;
    }

    public const float ParcelWide = 0.36f, ParcelHigh = 0.2f, ParcelDeep = 0.26f, ParcelMass = 5f;

    public static List<BuiltParts.Part> Parcel()
    {
        var list = new List<BuiltParts.Part>
        {
            P(BuiltParts.Kind.FurledSail, KitLook.Mat, BuiltParts.Shape.Hewn, Vector3.zero, new Vector3(ParcelWide, ParcelHigh, ParcelDeep), Quaternion.identity),
            P(BuiltParts.Kind.FurledSail, KitLook.Rope, BuiltParts.Shape.Box, Vector3.zero, new Vector3(0.022f, ParcelHigh * 1.05f, ParcelDeep * 1.04f), Quaternion.identity),
            P(BuiltParts.Kind.FurledSail, KitLook.Rope, BuiltParts.Shape.Box, Vector3.zero, new Vector3(ParcelWide * 1.04f, ParcelHigh * 1.05f, 0.022f), Quaternion.identity),
            P(BuiltParts.Kind.FurledSail, KitLook.Rope, BuiltParts.Shape.Hewn, new Vector3(0f, ParcelHigh * 0.55f, 0f), new Vector3(0.07f, 0.035f, 0.05f), Quaternion.Euler(0f, 35f, 0f)),
        };
        return list;
    }

    public static List<BuiltParts.Part> SailRoll(float thick, float length)
    {
        var list = new List<BuiltParts.Part> { P(BuiltParts.Kind.FurledSail, KitLook.Cloth, BuiltParts.Shape.Round, Vector3.zero, new Vector3(thick * 0.94f, thick * 0.94f, length), Quaternion.identity) };
        for (int i = 0; i < RollTies; i++)
            BuiltParts.Turns(list, new Vector3(0f, 0f, length * RollTiesSpan * (i / (RollTies - 1f) - 0.5f)), Quaternion.identity, thick * 0.94f, 2);
        return list;
    }

    public static List<BuiltParts.Part> ClothStrip(Vector3 size) => new()
    {
        P(BuiltParts.Kind.Flag, KitLook.Cloth, BuiltParts.Shape.Cloth, Vector3.zero, size, Quaternion.identity),
        P(BuiltParts.Kind.LadderRope, KitLook.Rope, BuiltParts.Shape.Round, new Vector3(-size.x * 0.5f, 0f, 0f), new Vector3(size.z * 3f, size.y * 0.25f, size.z * 3f), Quaternion.Euler(90f, 0f, 0f)),
    };

    public const float ReelWide = 0.26f, ReelThick = 0.085f, SaltWide = 0.21f, SaltHigh = 0.1f;

    public static List<BuiltParts.Part> KiteReel() => new()
    {
        P(BuiltParts.Kind.Rung, KitLook.Pole, BuiltParts.Shape.Round, Vector3.zero, new Vector3(0.03f, ReelWide, 0.03f), Quaternion.Euler(0f, 0f, 90f)),
        P(BuiltParts.Kind.Rung, KitLook.Cloth, BuiltParts.Shape.Round, Vector3.zero, new Vector3(0.062f, 0.11f, 0.062f), Quaternion.Euler(0f, 0f, 90f)),
        P(BuiltParts.Kind.Rung, KitLook.WornPlank, BuiltParts.Shape.Round, new Vector3(-0.06f, 0f, 0f), new Vector3(ReelThick, 0.01f, ReelThick), Quaternion.Euler(0f, 0f, 90f)),
        P(BuiltParts.Kind.Rung, KitLook.WornPlank, BuiltParts.Shape.Round, new Vector3(0.06f, 0f, 0f), new Vector3(ReelThick, 0.01f, ReelThick), Quaternion.Euler(0f, 0f, 90f)),
    };

    public static List<BuiltParts.Part> SaltCake() => new()
    {
        P(BuiltParts.Kind.Rung, KitLook.Shell, BuiltParts.Shape.Hewn, Vector3.zero, new Vector3(SaltWide, SaltHigh, SaltWide), Quaternion.identity),
        P(BuiltParts.Kind.LadderRope, KitLook.Rope, BuiltParts.Shape.Round, Vector3.zero, new Vector3(0.02f, SaltWide * 1.04f, 0.02f), Quaternion.Euler(90f, 0f, 0f)),
        P(BuiltParts.Kind.LadderRope, KitLook.Rope, BuiltParts.Shape.Round, new Vector3(0f, SaltHigh * 0.5f, 0f), new Vector3(0.02f, SaltWide * 1.04f, 0.02f), Quaternion.Euler(0f, 0f, 90f)),
    };

    public static List<BuiltParts.Part> MarkPole(float length, float thick, float headHigh)
    {
        var list = new List<BuiltParts.Part> { P(BuiltParts.Kind.Rung, KitLook.Pole, BuiltParts.Shape.Hewn, Vector3.zero, new Vector3(thick, thick, length), Quaternion.identity) };
        BuiltParts.Turns(list, new Vector3(0f, 0f, length * 0.5f - headHigh - 0.04f), Quaternion.identity, thick * 1.1f, 3);
        return list;
    }

    public static List<BuiltParts.Part> MarkHead(float length, float wide, float high) => new()
    {
        P(BuiltParts.Kind.Rung, KitLook.Cloth, BuiltParts.Shape.Cask, new Vector3(0f, 0f, (length - high) * 0.5f), new Vector3(wide, wide, high), Quaternion.identity),
    };

    public static List<BuiltParts.Part> MarkStone(float wide, float high) => new()
    {
        P(BuiltParts.Kind.Rung, KitLook.Shell, BuiltParts.Shape.Hewn, Vector3.zero, new Vector3(wide, wide * 0.86f, high), Quaternion.Euler(-90f, 0f, 0f)),
    };

    public static List<BuiltParts.Part> Coconut(float size)
    {
        var parts = new List<BuiltParts.Part>();
        foreach (var (along, long_) in new[] { (Quaternion.identity, 0.96f), (Quaternion.Euler(0f, 90f, 0f), 0.62f), (Quaternion.Euler(90f, 0f, 0f), 0.62f), (Quaternion.Euler(45f, 45f, 0f), 0.62f) })
            parts.Add(new BuiltParts.Part(BuiltParts.Kind.Rung, KitLook.Log, BuiltParts.Shape.Cask, Vector3.zero, new Vector3(size * 0.74f, size * 0.74f, size * long_), along, "coconut"));
        foreach (var eye in new[] { new Vector2(-0.1f, 0.05f), new Vector2(0.1f, 0.05f), new Vector2(0f, -0.09f) })
            parts.Add(new BuiltParts.Part(BuiltParts.Kind.Rung, KitLook.Opening, BuiltParts.Shape.Round, new Vector3(eye.x * size, eye.y * size, size * 0.49f), new Vector3(size * 0.09f, size * 0.09f, size * 0.04f), Quaternion.identity, "coconut"));
        return parts;
    }

    public static List<BuiltParts.Part> Egg(float length, float wide) => new()
    {
        new(BuiltParts.Kind.Rung, KitLook.Shell, BuiltParts.Shape.Cask, Vector3.zero, new Vector3(wide, wide, length), Quaternion.identity, "egg"),
    };

    public static List<BuiltParts.Part> Basket(float wide, float high)
    {
        var parts = new List<BuiltParts.Part>();
        const int staves = 12;
        for (int i = 0; i < staves; i++)
        {
            float round = i * 360f / staves;
            var turn = Quaternion.Euler(0f, round, 0f);
            parts.Add(new BuiltParts.Part(BuiltParts.Kind.Rung, KitLook.Mat, BuiltParts.Shape.Box, turn * new Vector3(0f, 0f, wide * 0.44f), new Vector3(wide * 0.25f, high * 0.94f, wide * 0.035f), turn * Quaternion.Euler(9f, 0f, 0f), "basket"));
            parts.Add(new BuiltParts.Part(BuiltParts.Kind.Rung, KitLook.Rope, BuiltParts.Shape.Box, turn * new Vector3(0f, high * 0.46f, wide * 0.475f), new Vector3(wide * 0.27f, high * 0.1f, wide * 0.07f), turn, "basket"));
        }
        parts.Add(new BuiltParts.Part(BuiltParts.Kind.Rung, KitLook.Mat, BuiltParts.Shape.Box, new Vector3(0f, -high * 0.45f, 0f), new Vector3(wide * 0.62f, high * 0.06f, wide * 0.62f), Quaternion.identity, "basket"));
        parts.Add(new BuiltParts.Part(BuiltParts.Kind.Rung, KitLook.Mat, BuiltParts.Shape.Box, new Vector3(0f, -high * 0.45f, 0f), new Vector3(wide * 0.62f, high * 0.06f, wide * 0.62f), Quaternion.Euler(0f, 45f, 0f), "basket"));
        return parts;
    }

    public static List<BuiltParts.Part> Fish(float length, float thick) => new()
    {
        new(BuiltParts.Kind.Rung, KitLook.Fish, BuiltParts.Shape.Blade, new Vector3(0f, 0f, length * 0.06f), new Vector3(thick * 0.5f, thick, length * 0.86f), Quaternion.identity, "fish"),
        new(BuiltParts.Kind.Rung, KitLook.Fish, BuiltParts.Shape.Box, new Vector3(0f, thick * 0.2f, -length * 0.42f), new Vector3(0.006f, thick * 0.32f, length * 0.17f), Quaternion.Euler(24f, 0f, 0f), "fish"),
        new(BuiltParts.Kind.Rung, KitLook.Fish, BuiltParts.Shape.Box, new Vector3(0f, -thick * 0.2f, -length * 0.42f), new Vector3(0.006f, thick * 0.32f, length * 0.17f), Quaternion.Euler(-24f, 0f, 0f), "fish"),
        new(BuiltParts.Kind.Rung, KitLook.Opening, BuiltParts.Shape.Round, new Vector3(0f, thick * 0.1f, length * 0.4f), new Vector3(thick * 0.12f, thick * 0.12f, thick * 0.54f), Quaternion.Euler(0f, 90f, 0f), "fish"),
    };

    public static List<BuiltParts.Part> RackPoles(float long_)
    {
        var parts = new List<BuiltParts.Part>();
        for (int k = 0; k < 7; k++)
        {
            float a = 60f * k * Mathf.Deg2Rad, out_ = k == 6 ? 0f : 0.055f;
            parts.Add(new BuiltParts.Part(BuiltParts.Kind.Rail, KitLook.Pole, BuiltParts.Shape.Round, new Vector3(Mathf.Sin(a) * out_, Mathf.Cos(a) * out_, 0.02f * (k % 3 - 1)), new Vector3(0.05f, 0.05f, long_ * (0.94f + 0.02f * (k % 4))), Quaternion.identity, "rack poles"));
        }
        foreach (float z in new[] { -0.32f, 0.32f }) BuiltParts.Turns(parts, new Vector3(0f, 0f, z * long_), Quaternion.identity, 0.16f, 3);
        return parts;
    }

    public static List<BuiltParts.Part> ShelterRoll(float long_)
    {
        var parts = new List<BuiltParts.Part> { new(BuiltParts.Kind.FurledSail, KitLook.Thatch, BuiltParts.Shape.Cask, Vector3.zero, new Vector3(0.2f, 0.2f, long_ * 0.86f), Quaternion.identity, "shelter roll") };
        for (int k = 0; k < 4; k++)
        {
            float a = (45f + 90f * k) * Mathf.Deg2Rad;
            parts.Add(new BuiltParts.Part(BuiltParts.Kind.Rail, KitLook.Pole, BuiltParts.Shape.Round, new Vector3(Mathf.Sin(a) * 0.12f, Mathf.Cos(a) * 0.12f, 0f), new Vector3(0.036f, 0.036f, long_), Quaternion.identity, "shelter roll"));
        }
        foreach (float z in new[] { -0.34f, 0f, 0.34f }) BuiltParts.Turns(parts, new Vector3(0f, 0f, z * long_), Quaternion.identity, 0.27f, 2);
        return parts;
    }

    public static List<BuiltParts.Part> MatRoll(float long_)
    {
        var parts = new List<BuiltParts.Part> { new(BuiltParts.Kind.FurledSail, KitLook.Mat, BuiltParts.Shape.Round, Vector3.zero, new Vector3(0.15f, 0.15f, long_), Quaternion.identity, "mat roll") };
        foreach (float z in new[] { -0.3f, 0.3f }) BuiltParts.Turns(parts, new Vector3(0f, 0f, z * long_), Quaternion.identity, 0.15f, 2);
        return parts;
    }
}
