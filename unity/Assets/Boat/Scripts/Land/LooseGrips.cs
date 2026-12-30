using UnityEngine;

// Where a hand goes on a loose thing it carries (B217): every loose thing is a bar along one of its own axes with a thickness (a log or the mast of the raft, a timber log, a rolled sail, a torch, a bundle of flax, a mould stood on end) or a lump (resin); a hand takes it at the point of its surface nearest to where the hand reaches from, low in front of its shoulder.
public enum LooseKind { Log = 1, Mast = 2, Flax = 3, OldSail = 4, WovenSail = 5, Torch = 6, Mould = 7, Timber = 8, Resin = 9, Fish = 10, Hook = 11, Oar = 12, Coconut = 13, RaftMat = 14, RackPoles = 15, ShelterRoll = 16, GuestsBundle = 17, Cloth = 18, Parcel = 19, MarusSail = 20, CarvedTern = 21, MarkedBark = 22, RopeFid = 23, WarningStick = 24, ShellString = 25, NameBoard = 26, CountCord = 27, KnottedWay = 28, LidLamp = 29, Lamp = 30, BlueKite = 40, SaltCake = 41, Bucket = 42, Basket = 43, Egg = 44, MarkPole = 50, MarkStone = 51, Hat = 60, BrokenMast = 61, ShoreStone = 62, HoledFlint = 63, GlassTear = 64, ScratchedTooth = 65, LongFeather = 66, PulleyBlock = 67, HorseShoe = 68, RoofTile = 69, IceTusk = 70 }

public static class LooseGrips
{
    public static readonly Vector3 ReachesFrom = new(0f, -0.5f, 0.15f);

    public static Vector3 Axis(LooseKind kind) => kind switch
    {
        LooseKind.Log => Vector3.up,
        LooseKind.Mast => Vector3.forward,
        LooseKind.Flax => Vector3.forward,
        LooseKind.OldSail => Vector3.forward,
        LooseKind.WovenSail => Vector3.forward,
        LooseKind.Cloth => Vector3.forward,
        LooseKind.Torch => Vector3.forward,
        LooseKind.LidLamp => Vector3.up,
        LooseKind.Mould => Vector3.up,
        LooseKind.Timber => Vector3.forward,
        LooseKind.Resin => Vector3.up,
        LooseKind.Fish => Vector3.forward,
        LooseKind.Hook => Vector3.forward,
        LooseKind.Oar => Vector3.forward,
        LooseKind.Coconut => Vector3.up,
        LooseKind.RaftMat or LooseKind.RackPoles or LooseKind.ShelterRoll => Vector3.forward,
        LooseKind.Lamp => Vector3.up,
        LooseKind.BlueKite => Vector3.right,
        LooseKind.SaltCake => Vector3.up,
        LooseKind.MarkPole => Vector3.forward,
        LooseKind.MarkStone => Vector3.up,
        LooseKind.Bucket or LooseKind.Basket => Vector3.up,
        LooseKind.Egg => Vector3.forward,
        LooseKind.Hat => Vector3.up,
        >= LooseKind.BrokenMast and <= LooseKind.IceTusk => Vector3.forward,
        LooseKind.GuestsBundle or LooseKind.Parcel => Vector3.right,
        >= LooseKind.MarusSail and <= LooseKind.KnottedWay => Vector3.forward,
        _ => throw new System.ArgumentOutOfRangeException(nameof(kind), kind, "a loose thing with no place for the hand"),
    };

    public static Vector3 From(Vector3 shoulder, Quaternion body) => shoulder + body * ReachesFrom;

    public static Vector3 Hand(Vector3 middle, Vector3 axis, float length, float radius, Vector3 from)
    {
        var half = axis.normalized * (length * 0.5f);
        var on = Grips.Nearest(middle - half, middle + half, from);
        var outward = from - on;
        float d = outward.magnitude;
        return d <= radius ? from : on + outward / d * radius;
    }
}
