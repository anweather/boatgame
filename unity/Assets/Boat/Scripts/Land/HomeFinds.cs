using System.Collections.Generic;
using UnityEngine;

// Three things a hand can hold that are good for nothing but to be kept (-our-shelf, OurShelf): a straw hat that floats on the sea between home and the near isle, the broken-off piece of the raft's own mast once a new one is stepped, and a stone from a shore, one an island, its look by what the island is made of (Stone); and beside them the eight things of the far shores (FarFinds), known here by their place among the loose things (FarOf, KindOf). How large each is, what it is made of, and the numbers under which the stones and the hat are counted as taken on the flax's list of pulls, which every machine and every save has.
public static class HomeFinds
{
    public const float HatWide = 0.4f, HatHigh = 0.13f, HatMass = 0.2f, MastLong = 1.35f, MastThick = 0.12f, MastMass = 5f, StoneWide = 0.13f, StoneHigh = 0.08f, StoneLong = 0.17f, StoneMass = 1.4f;
    public const int StoneTaken = 70000, HatTaken = 71000, FarTaken = 72000, Stones = 6;
    public const float HatBetween = 0.42f, HatAside = 90f, HatWithin = 260f, StoneFromTheSea = 0.35f, StoneHighest = 1.6f;
    const int Salt = 6001;

    public static bool Is(LooseKind kind) => kind is >= LooseKind.Hat and <= LooseKind.IceTusk;

    public static FarFind FarOf(LooseKind kind) => kind is > LooseKind.ShoreStone and <= LooseKind.IceTusk ? (FarFind)(kind - LooseKind.ShoreStone) : FarFind.None;

    public static LooseKind KindOf(FarFind find) => LooseKind.ShoreStone + (int)find;

    public static bool TakesAFar(int stand) => stand > FarTaken && stand <= FarTaken + FarFinds.Many;

    public static bool Takes(int stand) => TakesAStone(stand) || TakesAFar(stand);

    public static bool OfWood(LooseKind kind) => kind is LooseKind.BrokenMast or LooseKind.PulleyBlock;

    public static float Lies(LooseKind kind) => kind switch { LooseKind.Hat => HatHigh * 0.5f, LooseKind.BrokenMast => MastThick * 0.5f, LooseKind.ShoreStone => StoneHigh * 0.5f, _ => FarFinds.Size(FarOf(kind)).high * 0.5f };

    public static float Mass(LooseKind kind) => kind switch { LooseKind.Hat => HatMass, LooseKind.BrokenMast => MastMass, LooseKind.ShoreStone => StoneMass, _ => FarFinds.Size(FarOf(kind)).mass };

    public static float Length(LooseKind kind) => kind switch { LooseKind.Hat => HatWide, LooseKind.BrokenMast => MastLong, LooseKind.ShoreStone => StoneLong, _ => FarFinds.Size(FarOf(kind)).length };

    public static bool TakesAStone(int stand) => stand >= StoneTaken && stand < StoneTaken + Stones;

    public static string LookOf(int stone) => stone switch
    {
        0 => CityLooks.LimedWhite,
        1 => CityLooks.OldRed,
        2 => CityLooks.TarBlack,
        3 => CityLooks.Ochre,
        4 => CityLooks.LeafDeep,
        _ => CityLooks.AshStone,
    };

    public static int StoneOf(int worldSeed, Vector2 island) => Mathf.Min(Stones - 1, (int)(Seeded.Unit(worldSeed, Mathf.RoundToInt(island.x), Mathf.RoundToInt(island.y), Salt) * Stones));

    public static float MarkOf(int stone) => (stone + 1f) / 16f;

    public static int StoneBy(float mark) => Mathf.Clamp(Mathf.RoundToInt(mark * 16f) - 1, 0, Stones - 1);

    public static Vector2 HatAt(int worldSeed, Vector2 dockHead, Vector2 nearIsle)
    {
        var way = nearIsle - dockHead;
        var side = new Vector2(way.y, -way.x).normalized;
        return dockHead + way * HatBetween + side * (HatAside * (Seeded.Unit(worldSeed, Salt) < 0.5f ? -1f : 1f));
    }

    public static Vector3? StoneAt(int worldSeed, Vector2 landing, System.Func<Vector2, float> height)
    {
        float first = Seeded.Unit(worldSeed, Mathf.RoundToInt(landing.x), Mathf.RoundToInt(landing.y), Salt + 1) * 360f;
        for (float away = 2.4f; away < 16f; away += 0.7f)
            for (int k = 0; k < 24; k++)
            {
                float a = (first + 15f * k) * Mathf.Deg2Rad;
                var at = landing + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * away;
                float h = height(at);
                if (h > StoneFromTheSea && h < StoneHighest) return new Vector3(at.x, h + StoneHigh * 0.4f, at.y);
            }
        return null;
    }

    public static Vector2? ShoreToward(Vector2 toward, float half, System.Func<Vector2, float> height)
    {
        float first = Mathf.Atan2(toward.x, toward.y) * Mathf.Rad2Deg;
        for (int k = 0; k < 36; k++)
        {
            float a = (first + (k % 2 == 0 ? 10f : -10f) * ((k + 1) / 2)) * Mathf.Deg2Rad;
            var way = new Vector2(Mathf.Sin(a), Mathf.Cos(a));
            for (float out_ = half; out_ > 20f; out_ -= 2f)
            {
                float h = height(way * out_);
                if (h < StoneFromTheSea) continue;
                if (h < StoneHighest) return way * out_;
                break;
            }
        }
        return null;
    }

    static BuiltParts.Part P(KitLook look, BuiltParts.Shape shape, Vector3 at, Vector3 size, Quaternion turn) => new(BuiltParts.Kind.Rung, look, shape, at, size, turn, "home find");

    public static List<BuiltParts.Part> Hat()
    {
        var parts = new List<BuiltParts.Part>();
        const int leaves = 16;
        for (int k = 0; k < leaves; k++)
        {
            var turn = Quaternion.Euler(0f, k * 360f / leaves, 0f);
            float dip = k == 3 ? 24f : k == 4 ? 17f : 7f;
            parts.Add(P(KitLook.Mat, BuiltParts.Shape.Box, turn * new Vector3(0f, -HatHigh * 0.4f - Mathf.Sin(dip * Mathf.Deg2Rad) * 0.035f, HatWide * 0.355f), new Vector3(HatWide * 0.2f, 0.007f, HatWide * 0.29f), turn * Quaternion.Euler(dip, 0f, 0f)));
        }
        parts.Add(P(KitLook.Mat, BuiltParts.Shape.Cask, new Vector3(0f, -HatHigh * 0.02f, 0f), new Vector3(HatWide * 0.47f, HatWide * 0.44f, HatHigh * 0.92f), Quaternion.Euler(90f, 0f, 0f)));
        BuiltParts.Turns(parts, new Vector3(0f, -HatHigh * 0.26f, 0f), Quaternion.Euler(90f, 0f, 0f), HatWide * 0.45f, 2);
        return parts;
    }

    public static List<BuiltParts.Part> BrokenMast()
    {
        var parts = new List<BuiltParts.Part> { P(KitLook.Pole, BuiltParts.Shape.Round, new Vector3(0f, 0f, -MastLong * 0.06f), new Vector3(MastThick, MastThick, MastLong * 0.88f), Quaternion.identity) };
        for (int k = 0; k < 7; k++)
        {
            float a = k * 51.4f * Mathf.Deg2Rad, long_ = MastLong * (0.06f + 0.1f * Seeded.Unit(Salt, k, 5));
            parts.Add(P(KitLook.FreshPlank, BuiltParts.Shape.Pointed, new Vector3(Mathf.Sin(a) * MastThick * 0.3f, Mathf.Cos(a) * MastThick * 0.3f, MastLong * 0.38f + long_ * 0.5f), new Vector3(MastThick * 0.3f, MastThick * 0.24f, long_), Quaternion.Euler(0f, 0f, -k * 51.4f)));
        }
        BuiltParts.Turns(parts, new Vector3(0f, 0f, -MastLong * 0.2f), Quaternion.identity, MastThick * 1.06f, 4);
        return parts;
    }

    public static List<BuiltParts.Part> ShoreStone() => new()
    {
        P(KitLook.Stone, BuiltParts.Shape.Hewn, Vector3.zero, new Vector3(StoneWide * 0.94f, StoneHigh * 0.9f, StoneLong * 0.96f), Quaternion.identity),
        P(KitLook.Stone, BuiltParts.Shape.Hewn, new Vector3(0.004f, 0f, -0.006f), new Vector3(StoneWide * 0.78f, StoneHigh, StoneLong * 0.8f), Quaternion.Euler(0f, 28f, 4f)),
    };

    public static List<BuiltParts.Part> Of(LooseKind kind) => kind switch { LooseKind.Hat => Hat(), LooseKind.BrokenMast => BrokenMast(), _ => ShoreStone() };
}
