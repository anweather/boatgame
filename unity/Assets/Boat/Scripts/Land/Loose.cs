using UnityEngine;

// A loose thing (GLOSSARY): something lying about that a hand takes, carries and lets go, kept by LooseThings: a log or the mast of the raft, a bundle of flax, a rolled sail, a torch, a sandcastle mould, a timber log from the forest island and a lump of its resin, a parcel one village sends another (Wet, once the sea or the rain has been at it).
public enum LooseState { Free, Used, Held, Aboard, Hung, Stood, Towed }

public class Loose : MonoBehaviour
{
    public LooseKind Kind { get; set; }
    public int Id { get; set; }
    public LooseState State { get; set; }
    public int Who { get; set; }
    public int Hand { get; set; } = -1;
    public ILandBoat On { get; set; }
    public int Slot { get; set; } = -1;
    public Rigidbody Body { get; set; }
    public Collider Solid { get; set; }
    public bool Moved { get; set; }
    public float Back { get; set; }
    public float BackDrawn { get; set; }
    public float Taken { get; set; }
    public (Vector3 at, Quaternion turn)? LayAt { get; set; }
    public float LetGoAt { get; set; } = -100f;
    public float Mass { get; set; }

    public bool OneHanded => Kind == LooseKind.Flax || IsSail || IsTorch || IsMould || IsResin || IsFish || IsPole || IsCoconut || IsRaftStep || IsGuests || IsCloth || IsParcel || IsFound || IsLidLamp || IsLamp || IsBlueKite || IsSaltCake || IsMark;
    public bool Part => Kind == LooseKind.Log || Kind == LooseKind.Mast;
    public bool IsSail => Kind is LooseKind.OldSail or LooseKind.WovenSail or LooseKind.MarusSail;
    public bool IsFound => FoundThings.Is(Kind);
    public bool IsTorch => Kind == LooseKind.Torch;
    public bool IsLidLamp => Kind == LooseKind.LidLamp;
    public bool IsMould => Kind == LooseKind.Mould;
    public bool IsTimber => Kind == LooseKind.Timber;
    public bool IsResin => Kind == LooseKind.Resin;
    public bool IsFish => Kind == LooseKind.Fish;
    public bool IsGuests => Kind == LooseKind.GuestsBundle;

    public bool IsCloth => Kind == LooseKind.Cloth;
    public bool IsParcel => Kind == LooseKind.Parcel;
    public bool Wet { get; set; }
    public bool IsPole => Kind == LooseKind.Hook || Kind == LooseKind.Oar;
    public bool IsCoconut => Kind == LooseKind.Coconut;
    public bool IsLamp => Kind == LooseKind.Lamp;
    public bool IsBlueKite => Kind == LooseKind.BlueKite;
    public bool IsSaltCake => Kind == LooseKind.SaltCake;
    public bool IsMarkPole => Kind == LooseKind.MarkPole;
    public bool IsMarkStone => Kind == LooseKind.MarkStone;
    public bool IsMark => IsMarkPole || IsMarkStone;
    public bool CanStand => IsTorch || IsLidLamp || IsMark;
    public bool IsRaftStep => Kind is LooseKind.RaftMat or LooseKind.RackPoles or LooseKind.ShelterRoll or LooseKind.Lamp;
    public double GotAt { get; set; }
    public HeldPole Pole => IsPole ? Poles.Of(Kind) : null;
    public SailCloth Cloth => Kind is LooseKind.WovenSail or LooseKind.MarusSail ? SailCloth.Woven : SailCloth.Own;
    public float Length => IsSail ? LooseThings.RolledSailLength : IsTorch ? Torches.Length : IsLidLamp ? LidLampShape.High : IsMould ? Moulds.Width : IsResin ? Haul.ResinSize : IsFish ? Haul.FishLength : IsPole ? Pole.length : IsGuests ? GuestsBundle.Wide : IsParcel ? CarriedParts.ParcelWide : IsTimber ? Haul.TimberLength : IsCoconut ? CarriedParts.NutSize : IsFound ? FoundThings.Size(Kind).length : Kind == LooseKind.RaftMat ? CarriedParts.MatLong : IsCloth ? CarriedParts.ClothLong : IsLamp ? FirstLamp.Wide : IsRaftStep ? CarriedParts.BundleLong : IsMarkPole ? LeadingMarks.PoleLong : IsMarkStone ? LeadingMarks.StoneWide : Flax.BundleLength;

    (float length, float radius) Held => Kind switch
    {
        LooseKind.Log => (Castaway.Instance != null ? Castaway.Instance.LogLength : 4f, (Castaway.Instance != null ? Castaway.Instance.LogThick : 0.4f) * 0.5f),
        LooseKind.Mast => (VillageMast.Length, VillageMast.Thick),
        LooseKind.Mould => (Moulds.Height, Moulds.Width * 0.5f),
        LooseKind.Resin => (0f, Haul.ResinSize * 0.4f),
        LooseKind.Fish => (Haul.FishLength * 0.6f, Haul.FishThick * 0.4f),
        LooseKind.Timber => (Haul.TimberLength, Haul.TimberRadius),
        LooseKind.LidLamp => (0.02f, 0.03f),
        LooseKind.Torch => (Torches.Length, Torches.Thick * 0.5f),
        LooseKind.Hook or LooseKind.Oar => (Poles.Of(Kind).length, Poles.Thick * 0.5f),
        LooseKind.GuestsBundle => (GuestsBundle.Wide * 0.7f, GuestsBundle.High * 0.4f),
        LooseKind.Cloth => (CarriedParts.ClothLong, CarriedParts.ClothThick * 0.5f),
        LooseKind.Parcel => (CarriedParts.ParcelWide * 0.7f, CarriedParts.ParcelHigh * 0.45f),
        LooseKind.Flax => (Flax.BundleLength, Flax.BundleThick * 0.4f),
        LooseKind.Lamp => (FirstLamp.High * 2f, 0.012f),
        LooseKind.Coconut => (0f, CarriedParts.NutSize * 0.45f),
        LooseKind.BlueKite => (CarriedParts.ReelWide * 0.8f, 0.031f),
        LooseKind.SaltCake => (0f, CarriedParts.SaltHigh * 0.5f),
        LooseKind.MarkPole => (LeadingMarks.PoleLong, LeadingMarks.PoleThick * 0.5f),
        LooseKind.MarkStone => (LeadingMarks.StoneHigh * 0.5f, LeadingMarks.StoneWide * 0.4f),
        >= LooseKind.MarusSail and <= LooseKind.KnottedWay => (FoundThings.Size(Kind).length * 0.8f, FoundThings.Size(Kind).thick * 0.5f),
        LooseKind.RaftMat => (CarriedParts.MatLong, CarriedParts.MatThick * 0.5f),
        LooseKind.RackPoles or LooseKind.ShelterRoll => (CarriedParts.BundleLong, CarriedParts.BundleThick * 0.4f),
        _ => (LooseThings.RolledSailLength, LooseThings.RolledSailThick * 0.5f),
    };

    public float HeldRound => Held.radius;

    public Vector3 HeldAlong => transform.rotation * LooseGrips.Axis(Kind);

    public Vector3 HeldMiddle(Vector3 from)
    {
        var half = HeldAlong * (Held.length * 0.5f);
        return Grips.Nearest(transform.position - half, transform.position + half, from);
    }

    public Vector3 HandOn(Vector3 from)
    {
        var (length, radius) = Held;
        if (IsLidLamp) return transform.TransformPoint(Vector3.up * LidLampShape.RingAt);
        return LooseGrips.Hand(transform.position, transform.rotation * LooseGrips.Axis(Kind), length, radius, from);
    }

    public static LooseKind RolledSail(SailCloth cloth) => cloth == SailCloth.Woven ? LooseKind.WovenSail : LooseKind.OldSail;

    void OnCollisionEnter(Collision hit) => Landed(hit);

    void OnCollisionStay(Collision hit) => Landed(hit);

    void Landed(Collision hit)
    {
        if (!OneHanded || State != LooseState.Free || LooseThings.Instance == null || !LooseThings.Keeper) return;
        var boat = hit.collider.GetComponentInParent<ILandBoat>();
        if (LandFaces.Gone(boat) || boat.Stowed) return;
        for (int i = 0; i < hit.contactCount; i++)
            if (hit.GetContact(i).normal.y > 0.5f)
            {
                LooseThings.Instance.PutAboard(this, boat, boat.transform.InverseTransformPoint(transform.position), Quaternion.Inverse(boat.transform.rotation) * transform.rotation);
                return;
            }
    }
}
