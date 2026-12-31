using NUnit.Framework;
using UnityEngine;

// One handle, one hand across machines (B439): a handle a crew mate on another machine holds is not free for this machine's player, one nobody holds is, and this machine's own player's hold is not a mate's.
public class HeldByAMateTests
{
    sealed class Mate : IMate
    {
        public Handle left, right;
        public bool owner;
        public int who = 1;
        public Handle HandleIn(int hand) => hand == 0 ? left : right;
        public bool IsSpawned => true;
        public bool IsOwner => owner;
        public bool IsServer => false;
        public bool IsOwnedByServer => false;
        public Vector3 Feet => Vector3.zero;
        public int RestCode => 0;
        public string Key => "mate";
        public int Who => who;
        public int Look => 0;
        public bool InWater => false;
        public Vector3 Eyes => Vector3.up * 1.6f;
        public float LookYaw => 0f;
        public bool HandRaised => false;
        public bool HandHeldOut => false;
        public bool BothHeldOut => false;
        public int PurseHand => -1;
        public int BowlHand => -1;
        public Vector4? Wing => null;
        public Vector3 Palm(int hand, out Vector3 facing)
        {
            facing = Vector3.up;
            return Vector3.zero;
        }
        public bool Hips(out Vector3 at, out Quaternion facing)
        {
            (at, facing) = (Vector3.zero, Quaternion.identity);
            return false;
        }
        public Transform Deck => null;
        public void AskOwnRaft(Vector3 feet, Vector2 facing) { }
        public void SharePrint(Vector3 at, Vector3 forward, bool left) { }
        public void Struck(Vector3 stagger, float blow) { }
        public Boat OnBoat => null;
        public string CrewId => "mate";
        public Vector4 VoyageTold => Vector4.zero;
        public bool ChartUp => false;
        public bool IsCrewPlace(string saved) => saved == CrewId;
        public void PullAboard(Boat boat, Vector3 deckPlace) { }
        public void PutBack(Boat aboard, Vector3 at, float yaw) { }
        public float BodyYawSeen => 0f;
        public void HelpUp() { }
        public bool Seated => false;
        public bool AtTheOars => false;
        public bool HasTiller => left != null && left.grip == Grip.Tiller;
        public float Steer => 0f;
        public float Throttle => 0f;
        public float OarPort => 0f;
        public float OarStarboard => 0f;
        public bool Bailing => false;
        public float Anchoring => 0f;
        public Vector3 Place => Vector3.zero;
        public float High => 0.36f;
    }

    static Handle Made(Grip grip, GameObject on)
    {
        var h = on.AddComponent<Handle>();
        h.grip = grip;
        return h;
    }

    [Test]
    public void AHandleAMateHoldsIsNotFreeAndOneNobodyHoldsIs()
    {
        var mate = new Mate();
        Crews.Shared.Add(mate);
        try
        {
            var tiller = Made(Grip.Tiller, new GameObject("tiller") { hideFlags = HideFlags.HideAndDontSave });
            var bucket = Made(Grip.Bucket, new GameObject("bucket") { hideFlags = HideFlags.HideAndDontSave });
            Assert.IsTrue(Sailor.Free(tiller));
            mate.left = tiller;
            Assert.AreSame(mate, Sailor.MateHolding(tiller));
            Assert.IsFalse(Sailor.Free(tiller));
            Assert.IsTrue(Sailor.Free(bucket));
            mate.right = bucket;
            Assert.IsFalse(Sailor.Free(bucket));
            mate.left = mate.right = null;
            Assert.IsTrue(Sailor.Free(tiller));
            Assert.IsNull(Sailor.MateHolding(tiller));
            mate.left = tiller;
            mate.owner = true;
            Assert.IsNull(Sailor.MateHolding(tiller), "this machine's own player is not a mate");
            Assert.IsTrue(Sailor.Free(tiller));
            Object.DestroyImmediate(tiller.gameObject);
            Object.DestroyImmediate(bucket.gameObject);
        }
        finally
        {
            Crews.Shared.Remove(mate);
        }
    }
}
