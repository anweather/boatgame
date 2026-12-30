// How long a loose thing is as one looks at it and how long and thick it is in a hand (Loose, LooseGrips), what may become of it (LooseState), and where one is put when a hand lays it down (LoosePut): plain numbers, the raft's own parts and the poles apart, whose lengths are the raft's and the boats'.
using UnityEngine;

public enum LooseState { Free, Used, Held, Aboard, Hung, Stood, Towed, Thrown }

public struct LoosePut
{
    public int goes, slot, boat;
    public LooseState becomes;
    public Vector3 at, local;
    public Quaternion turn;
}

public static class LooseSizes
{
    public const float SailLong = 1.6f, SailThick = 0.24f, GuestsWide = 0.62f;

    public static float Length(LooseKind kind) => kind switch
    {
        LooseKind.OldSail or LooseKind.WovenSail or LooseKind.MarusSail => SailLong,
        LooseKind.Torch => Torches.Length,
        LooseKind.LidLamp => LidLampShape.High,
        LooseKind.Mould => Moulds.Width,
        LooseKind.Resin => Haul.ResinSize,
        LooseKind.Fish => Haul.FishLength,
        LooseKind.GuestsBundle => GuestsWide,
        LooseKind.Parcel => CarriedParts.ParcelWide,
        LooseKind.Timber => Haul.TimberLength,
        LooseKind.Coconut => CarriedParts.NutSize,
        LooseKind.RaftMat => CarriedParts.MatLong,
        LooseKind.Cloth => CarriedParts.ClothLong,
        LooseKind.Lamp => FirstLamp.Wide,
        LooseKind.RackPoles or LooseKind.ShelterRoll => CarriedParts.BundleLong,
        LooseKind.Bucket or LooseKind.Basket or LooseKind.Egg => Pails.Length(kind),
        LooseKind.MarkPole => LeadingMarks.PoleLong,
        LooseKind.MarkStone => LeadingMarks.StoneWide,
        _ when HomeFinds.Is(kind) => HomeFinds.Length(kind),
        _ when FoundThings.Is(kind) => FoundThings.Size(kind).length,
        _ => Flax.BundleLength,
    };

    public static (float length, float radius) InTheHand(LooseKind kind) => kind switch
    {
        LooseKind.Mould => (Moulds.Height, Moulds.Width * 0.5f),
        LooseKind.Resin => (0f, Haul.ResinSize * 0.4f),
        LooseKind.Fish => (Haul.FishLength * 0.6f, Haul.FishThick * 0.4f),
        LooseKind.Timber => (Haul.TimberLength, Haul.TimberRadius),
        LooseKind.LidLamp => (0.02f, 0.03f),
        LooseKind.Torch => (Torches.Length, Torches.Thick * 0.5f),
        LooseKind.Cloth => (CarriedParts.ClothLong, CarriedParts.ClothThick * 0.5f),
        LooseKind.Parcel => (CarriedParts.ParcelWide * 0.7f, CarriedParts.ParcelHigh * 0.45f),
        LooseKind.Flax => (Flax.BundleLength, Flax.BundleThick * 0.4f),
        LooseKind.Lamp => (FirstLamp.High * 2f, 0.012f),
        LooseKind.Coconut => (0f, CarriedParts.NutSize * 0.45f),
        LooseKind.BlueKite => (CarriedParts.ReelWide * 0.8f, 0.031f),
        LooseKind.SaltCake => (0f, CarriedParts.SaltHigh * 0.5f),
        LooseKind.Bucket or LooseKind.Basket => (Pails.Lies(kind) * 2f, Pails.Length(kind) * 0.5f),
        LooseKind.Egg => (0f, Pails.EggWide * 0.5f),
        LooseKind.Hat => (HomeFinds.HatHigh, HomeFinds.HatWide * 0.48f),
        LooseKind.BrokenMast => (HomeFinds.MastLong, HomeFinds.MastThick * 0.5f),
        LooseKind.ShoreStone => (HomeFinds.StoneLong * 0.6f, HomeFinds.StoneHigh * 0.5f),
        > LooseKind.ShoreStone and <= LooseKind.IceTusk => (HomeFinds.Length(kind) * 0.7f, Mathf.Max(0.012f, HomeFinds.Lies(kind))),
        LooseKind.MarkPole => (LeadingMarks.PoleLong, LeadingMarks.PoleThick * 0.5f),
        LooseKind.MarkStone => (LeadingMarks.StoneHigh * 0.5f, LeadingMarks.StoneWide * 0.4f),
        >= LooseKind.MarusSail and <= LooseKind.KnottedWay => (FoundThings.Size(kind).length * 0.8f, FoundThings.Size(kind).thick * 0.5f),
        LooseKind.RaftMat => (CarriedParts.MatLong, CarriedParts.MatThick * 0.5f),
        LooseKind.RackPoles or LooseKind.ShelterRoll => (CarriedParts.BundleLong, CarriedParts.BundleThick * 0.4f),
        _ => (SailLong, SailThick * 0.5f),
    };
}
