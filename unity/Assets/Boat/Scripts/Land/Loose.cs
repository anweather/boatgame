using UnityEngine;

// A loose thing (GLOSSARY): something lying about that a hand takes, carries and lets go, kept by LooseThings: a log or the mast of the raft, a bundle of flax, a rolled sail, a torch, a sandcastle mould, a timber log from the forest island and a lump of its resin.
public enum LooseKind { Log = 1, Mast = 2, Flax = 3, OldSail = 4, WovenSail = 5, Torch = 6, Mould = 7, Timber = 8, Resin = 9 }

public enum LooseState { Free, Used, Held, Aboard, Hung, Stood, Towed }

public class Loose : MonoBehaviour
{
    public LooseKind Kind { get; set; }
    public int Id { get; set; }
    public LooseState State { get; set; }
    public int Who { get; set; }
    public int Hand { get; set; } = -1;
    public Boat On { get; set; }
    public int Slot { get; set; } = -1;
    public Rigidbody Body { get; set; }
    public Collider Solid { get; set; }
    public bool Moved { get; set; }
    public float Taken { get; set; }
    public float Mass { get; set; }

    public bool OneHanded => Kind == LooseKind.Flax || IsSail || IsTorch || IsMould || IsResin;
    public bool Part => Kind == LooseKind.Log || Kind == LooseKind.Mast;
    public bool IsSail => Kind == LooseKind.OldSail || Kind == LooseKind.WovenSail;
    public bool IsTorch => Kind == LooseKind.Torch;
    public bool IsMould => Kind == LooseKind.Mould;
    public bool IsTimber => Kind == LooseKind.Timber;
    public bool IsResin => Kind == LooseKind.Resin;
    public SailCloth Cloth => Kind == LooseKind.WovenSail ? SailCloth.Woven : SailCloth.Own;
    public float Length => IsSail ? LooseThings.RolledSailLength : IsTorch ? Torches.Length : IsMould ? Moulds.Width : IsResin ? Haul.ResinSize : IsTimber ? Haul.TimberLength : Flax.BundleLength;

    public static LooseKind RolledSail(SailCloth cloth) => cloth == SailCloth.Woven ? LooseKind.WovenSail : LooseKind.OldSail;

    void OnCollisionEnter(Collision hit) => Landed(hit);

    void OnCollisionStay(Collision hit) => Landed(hit);

    void Landed(Collision hit)
    {
        if (!OneHanded || State != LooseState.Free || LooseThings.Instance == null || !LooseThings.Keeper) return;
        var boat = hit.collider.GetComponentInParent<Boat>();
        if (boat == null || boat.Stowed) return;
        for (int i = 0; i < hit.contactCount; i++)
            if (hit.GetContact(i).normal.y > 0.5f)
            {
                LooseThings.Instance.PutAboard(this, boat, boat.transform.InverseTransformPoint(transform.position), Quaternion.Inverse(boat.transform.rotation) * transform.rotation);
                return;
            }
    }
}
