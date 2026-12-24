using System.Collections.Generic;
using UnityEngine;

// The things found where a view pointed (Finds) as the loose things know them: which kind each is in a hand, how long, thick and heavy those with no other use are; and the places they lie in counted on the flax's list of pulls, which every machine has and every save keeps: a find's number holds its kind, so the machine that keeps the things knows what a hand took with no plan of the island, and it never grows back; one given to the person it was for is counted beside it.
public static class FoundThings
{
    public const int FirstPlace = 40000, Slots = 4, GivenFirst = 60000;

    static readonly Dictionary<Find, LooseKind> kinds = new()
    {
        [Find.MarusSail] = LooseKind.MarusSail, [Find.BoatHook] = LooseKind.Hook, [Find.CarvedTern] = LooseKind.CarvedTern, [Find.MarkedBark] = LooseKind.MarkedBark,
        [Find.SpareOar] = LooseKind.Oar, [Find.RopeFid] = LooseKind.RopeFid, [Find.WarningStick] = LooseKind.WarningStick, [Find.Torch] = LooseKind.Torch,
        [Find.ShellString] = LooseKind.ShellString, [Find.NameBoard] = LooseKind.NameBoard, [Find.Flax] = LooseKind.Flax, [Find.CountCord] = LooseKind.CountCord, [Find.KnottedWay] = LooseKind.KnottedWay,
    };

    public static LooseKind KindOf(Find find) => kinds[find];

    public static Find FindOf(LooseKind kind)
    {
        foreach (var pair in kinds)
            if (pair.Value == kind && Is(kind)) return pair.Key;
        return Find.None;
    }

    public static bool Is(LooseKind kind) => kind >= LooseKind.MarusSail && kind <= LooseKind.KnottedWay;

    public static (float length, float thick, float mass) Size(LooseKind kind) => kind switch
    {
        LooseKind.MarusSail => (1.6f, 0.24f, 15f),
        LooseKind.CarvedTern => (0.34f, 0.11f, 0.4f),
        LooseKind.MarkedBark => (0.4f, 0.05f, 0.2f),
        LooseKind.RopeFid => (0.36f, 0.05f, 0.5f),
        LooseKind.WarningStick => (0.62f, 0.05f, 0.5f),
        LooseKind.ShellString => (0.42f, 0.07f, 0.3f),
        LooseKind.NameBoard => (0.6f, 0.08f, 1.6f),
        LooseKind.CountCord => (0.44f, 0.07f, 0.2f),
        LooseKind.KnottedWay => (0.5f, 0.06f, 0.2f),
        _ => throw new System.ArgumentOutOfRangeException(nameof(kind), kind, "not a found thing"),
    };

    public static long IslandKey(Vector2 world)
    {
        var at = World.Wrap(world);
        return ((long)Mathf.RoundToInt(at.x) << 32) ^ (uint)Mathf.RoundToInt(at.y);
    }

    public static int Stand(Find find, int slot) => FirstPlace + (int)find * Slots + slot;

    public static int Given(Find find) => GivenFirst + (int)find;

    public static bool IsFind(int stand) => stand >= FirstPlace && stand < GivenFirst;

    public static bool Kept(int stand) => stand >= FirstPlace;

    public static bool StillGone(int stand, double since, double day) => Kept(stand) || since < day;

    public static Find FindAt(int stand) => (Find)((stand - FirstPlace) / Slots);

    public static bool Known(int stand) => IsFind(stand) && Finds.Of(FindAt(stand)) != null;
}
