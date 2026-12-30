// What each loose thing is to the one rule of hands (-between-two): one row a kind, from its weight and shape. What is light flies far, what is heavy a step or two; a pole flies straight as a spear, the rest turns over in the air; a fish slips; the raft's logs and mast take both hands and slide on when let go in a run; a timber log is long, an end for each of two. The rule keeps who has it, the world (LooseThings) where it lies.
using System.Collections.Generic;
using UnityEngine;

public static class LooseWays
{
    public const int First = 1000, Dog = 900;
    public const float Lying = 3.1f, LooksAt = 28f, Slides = 3f, TimberSlides = 1.4f, FishSlips = 3f, Farthest = 14f, WeightTells = 0.13f, LiesLeast = 0.035f;

    static readonly Dictionary<int, SharedKind> made = new();

    public static int Id(int loose) => First + loose;

    public static int Loose(int id) => id - First;

    public static bool Is(SharedThing x) => x.kind.number != 0;

    public static LooseKind Kind(SharedThing x) => (LooseKind)x.kind.number;

    public static SharedKind Of(int kind)
    {
        if (kind is < (int)LooseKind.Log or > (int)LooseKind.ShoreStone or > (int)LooseKind.MarkStone and < (int)LooseKind.Hat or > (int)LooseKind.Lamp and < (int)LooseKind.BlueKite or > (int)LooseKind.Egg and < (int)LooseKind.MarkPole) return null;
        lock (made)
        {
            if (!made.TryGetValue(kind, out var known)) made[kind] = known = Row((LooseKind)kind);
            return known;
        }
    }

    public static bool Fetched(LooseKind kind) => kind is LooseKind.Coconut or LooseKind.Mould or LooseKind.CarvedTern or LooseKind.WarningStick or LooseKind.RopeFid or LooseKind.Basket;

    public static bool Part(LooseKind kind) => kind is LooseKind.Log or LooseKind.Mast;

    public static float Kilos(LooseKind kind) => kind switch
    {
        LooseKind.Log => 45f,
        LooseKind.Mast => 30f,
        LooseKind.Timber => Haul.TimberMass,
        LooseKind.Flax => Flax.BundleMass,
        LooseKind.OldSail => 10f,
        LooseKind.WovenSail => 15f,
        LooseKind.Torch => Torches.Mass,
        LooseKind.Mould => Moulds.Mass,
        LooseKind.Resin => Haul.ResinMass,
        LooseKind.Fish => Haul.FishMass,
        LooseKind.Coconut => Haul.NutMass,
        LooseKind.Hook or LooseKind.Oar or LooseKind.RaftMat or LooseKind.SaltCake => 3f,
        LooseKind.RackPoles or LooseKind.ShelterRoll => 12f,
        LooseKind.GuestsBundle => 9f,
        LooseKind.Cloth or LooseKind.Parcel => 5f,
        LooseKind.LidLamp => LidLampShape.Mass,
        LooseKind.Lamp => FirstLamp.Mass,
        LooseKind.BlueKite => 0.6f,
        LooseKind.Bucket => Pails.Kilos,
        LooseKind.Basket => Pails.BasketKilos,
        LooseKind.Egg => Pails.EggKilos,
        LooseKind.Hat or LooseKind.BrokenMast or LooseKind.ShoreStone => HomeFinds.Mass(kind),
        LooseKind.MarkPole => LeadingMarks.PoleMass,
        LooseKind.MarkStone => LeadingMarks.StoneMass,
        _ => FoundThings.Size(kind).mass,
    };

    static float Spins(LooseKind kind) => kind switch
    {
        LooseKind.Hook or LooseKind.Oar or LooseKind.MarkPole => 0f,
        LooseKind.Torch => 430f,
        LooseKind.Fish or LooseKind.Egg => 520f,
        LooseKind.Bucket or LooseKind.Basket or LooseKind.Mould => 240f,
        LooseKind.LidLamp or LooseKind.Lamp or LooseKind.MarkStone => 90f,
        _ => 200f,
    };

    static SharedKind Row(LooseKind kind)
    {
        float kilos = Kilos(kind);
        bool part = Part(kind), timber = kind == LooseKind.Timber;
        return new SharedKind
        {
            number = (int)kind,
            length = timber ? Haul.TimberLength : 0f,
            lying = Lying + LooseSizes.Length(kind) * 0.5f,
            lies = Mathf.Max(LiesLeast, LooseSizes.InTheHand(kind).radius),
            twoHands = part || timber,
            thrown = !part && !timber,
            slides = part ? Slides : timber ? TimberSlides : 0f,
            fastest = Farthest / (1f + kilos * WeightTells),
            spins = part || timber ? 0f : Spins(kind),
            slips = kind == LooseKind.Fish ? FishSlips : 0f,
            keeps = part ? HandsAre.Afoot : timber ? HandsAre.Swimming : HandsAre.Aboard,
            aim = LooksAt,
            floats = true,
            passes = false,
            rolls = true,
            bumps = !part && !timber,
        };
    }
}
