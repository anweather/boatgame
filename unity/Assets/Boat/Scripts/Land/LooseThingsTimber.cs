using System.Collections.Generic;
using UnityEngine;

// Timber hauled: taken by an end, dragged over the ground, towed behind a boat and let go, and landed at the village (LooseThings).
public partial class LooseThings
{
    static int NearEnd(Loose x, Vector3 from) => Vector3.Dot(from - x.transform.position, x.transform.forward) >= 0f ? 1 : 0;

    static Vector3 End(Loose x, int end) => x.transform.position + x.transform.forward * ((end == 1 ? 0.5f : -0.5f) * Haul.TimberLength);

    static string Said(Vector3 p) => string.Format(System.Globalization.CultureInfo.InvariantCulture, "({0:0.0}, {1:0.0}, {2:0.0})", p.x, p.y, p.z);

    public void TakeTimberBy(Loose x, int who, Vector3 from)
    {
        if (x == null || !x.IsTimber) return;
        if (x.State == LooseState.Held)
        {
            if (x.Who == who || x.Slot >= 0) return;
            x.Slot = who;
            Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "TIMBER {0} lifted at {1} by players {2} and {3} at {4:0.0} s of the world's clock", x.Id, Said(x.transform.position), x.Who, who, GameClock.World));
            return;
        }
        if (x.State != LooseState.Free && x.State != LooseState.Towed) return;
        bool wasTowed = x.State == LooseState.Towed;
        Untow(x);
        x.State = LooseState.Held;
        x.Who = who;
        x.Slot = -1;
        x.Hand = NearEnd(x, from);
        x.Moved = true;
        x.Taken = GameClock.Time;
        if (x.Solid != null) x.Solid.enabled = false;
        x.Body.isKinematic = true;
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "TIMBER {0} taken at {1} by player {2}{3} at {4:0.0} s of the world's clock", x.Id, Said(x.transform.position), who, wasTowed ? ", cast off the tow" : "", GameClock.World));
    }

    public void ReleaseTimberBy(Loose x, int who)
    {
        if (x == null || !x.IsTimber || x.State != LooseState.Held) return;
        if (x.Slot == who)
        {
            x.Slot = -1;
            Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "TIMBER {0} let go by player {1}; player {2} drags it", x.Id, who, x.Who));
            return;
        }
        if (x.Who != who) return;
        if (x.Slot >= 0)
        {
            x.Who = x.Slot;
            x.Slot = -1;
            x.Hand = 1 - x.Hand;
            Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "TIMBER {0} let go by player {1}; player {2} drags it", x.Id, who, x.Who));
            return;
        }
        float lift = 0f;
        for (int end = 0; end < 2; end++)
        {
            var e = End(x, end);
            lift = Mathf.Max(lift, Surface(e) - e.y);
        }
        DropAt(x, x.transform.position + Vector3.up * (lift + 0.05f), x.transform.rotation, Vector3.zero);
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "TIMBER {0} let go at {1} by player {2} at {3:0.0} s of the world's clock", x.Id, Said(x.transform.position), who, GameClock.World));
    }

    public void TowBy(Loose x, ILandBoat boat)
    {
        if (x == null || !x.IsTimber || LandFaces.Gone(boat) || x.State != LooseState.Free) return;
        x.State = LooseState.Towed;
        x.Moved = true;
        x.Slot = -1;
        if (x.Solid != null) x.Solid.enabled = true;
        x.Body.isKinematic = false;
        var tow = x.GetComponent<Tow>();
        if (tow == null) tow = x.gameObject.AddComponent<Tow>();
        tow.Tie(boat, NearEnd(x, boat.transform.TransformPoint(new Vector3(0f, 0f, -boat.design.length * 0.5f))));
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "TIMBER {0} tied astern of the {1} at {2} at {3:0.0} s of the world's clock", x.Id, boat.design.name, Said(x.transform.position), GameClock.World));
    }

    static void Untow(Loose x)
    {
        if (x.TryGetComponent(out Tow tow)) Destroy(tow);
    }

    static ILandBoat SpawnedBoat(ulong id)
    {
        foreach (var b in LandFaces.BoatsHere)
            if (!LandFaces.Gone(b) && b.Shared is { IsSpawned: true } s && s.Id == id) return b;
        return null;
    }

    public static ILandBoat TowedBy(Loose x) => x != null && x.State == LooseState.Towed && x.TryGetComponent(out Tow tow) ? tow.Boat : null;

    bool HolderAt(int who, Camera cam, out Vector3 hands)
    {
        hands = Vector3.zero;
        var s = LandCrew.Mine;
        if (who == Me && s != null && cam != null)
        {
            hands = Haul.Hands(cam.transform.position, cam.transform.eulerAngles.y, s.Swimming);
            return true;
        }
        foreach (var other in Crews.Shared)
            if (Crews.Alive(other) && !other.IsOwner && other.Who == who)
            {
                var eyes = other.Eyes;
                var sea = theSea;
                hands = Haul.Hands(eyes, other.LookYaw, sea.Here && sea.HeightAt(eyes) > eyes.y - 1f);
                return true;
            }
        return false;
    }

    static float Surface(Vector3 at)
    {
        float ground = float.NegativeInfinity;
        int n = Physics.RaycastNonAlloc(at + Vector3.up * 4f, Vector3.down, hits, 14f, ~0, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < n; i++)
            if (hits[i].collider.attachedRigidbody == null) ground = Mathf.Max(ground, hits[i].point.y);
        var sea = SeaInScene.Handed;
        float water = sea.Here ? sea.HeightAt(at) : float.NegativeInfinity;
        if (water > ground + Haul.TimberRadius) return water;
        return ground > float.NegativeInfinity ? ground + Haul.TimberRadius : at.y;
    }

    void PoseTimber(Loose x, bool keeper, Camera cam)
    {
        if (Rule != null) return;
        x.Moved = true;
        if (!x.Body.isKinematic) x.Body.isKinematic = true;
        if (x.Solid != null && x.Solid.enabled) x.Solid.enabled = false;
        bool a = HolderAt(x.Who, cam, out var ha);
        var hb = Vector3.zero;
        bool b = x.Slot >= 0 && HolderAt(x.Slot, cam, out hb);
        int held = x.Hand;
        if (!a && b)
        {
            ha = hb;
            a = true;
            b = false;
            held = 1 - x.Hand;
            if (keeper)
            {
                x.Who = x.Slot;
                x.Slot = -1;
                x.Hand = held;
            }
        }
        if (!a)
        {
            if (keeper) DropAt(x, x.transform.position, x.transform.rotation, Vector3.zero);
            return;
        }
        if (b && keeper && Haul.TooFar(ha, hb))
        {
            Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "TIMBER {0} slips from player {1}'s hands, {2:0.0} m from player {3}", x.Id, x.Slot, (ha - hb).magnitude, x.Who));
            x.Slot = -1;
            b = false;
        }
        Vector3 middle, along;
        if (b) Haul.Between(ha, hb, Haul.TimberLength, out middle, out along);
        else
        {
            var far = Haul.Trail(ha, End(x, 1 - held), Haul.TimberLength);
            far.y = Surface(far);
            far = Haul.Trail(ha, far, Haul.TimberLength);
            Haul.Between(ha, far, Haul.TimberLength, out middle, out along);
        }
        x.transform.SetPositionAndRotation(middle, Quaternion.LookRotation(held == 0 ? along : -along, Vector3.up));
    }

    Loose TimberLooked(Transform eye, float reach, out Vector3 point)
    {
        point = Vector3.zero;
        Loose best = null;
        float bestOff = Haul.TimberRadius + 0.35f;
        foreach (var x in All)
        {
            if (x == null || !x.IsTimber) continue;
            bool can = x.State == LooseState.Free || x.State == LooseState.Towed || (x.State == LooseState.Held && x.Who != Me && x.Slot < 0);
            if (!can) continue;
            var half = x.transform.forward * (Haul.TimberLength * 0.5f);
            if (Toward(eye, x.transform.position - half, x.transform.position + half, reach, out var p, out float off) && off < bestOff)
            {
                bestOff = off;
                best = x;
                point = p;
            }
        }
        return best;
    }

    void TakeTimber(ILandCrew s, Loose x, bool keeper)
    {
        hauling = x;
        x.Taken = GameClock.Time;
        if (keeper)
        {
            TakeTimberBy(x, Me, s.transform.position);
            if (!(x.State == LooseState.Held && (x.Who == Me || x.Slot == Me))) hauling = null;
            return;
        }
        if (x.State == LooseState.Held) x.Slot = Me;
        else
        {
            Untow(x);
            x.State = LooseState.Held;
            x.Who = Me;
            x.Slot = -1;
            x.Hand = NearEnd(x, s.transform.position);
        }
        if (x.Solid != null) x.Solid.enabled = false;
        Shared.Send.Haul(x.Id, true, s.transform.position);
    }

    void LetGoTimber(Loose x, bool keeper)
    {
        hauling = null;
        if (keeper)
        {
            ReleaseTimberBy(x, Me);
            return;
        }
        if (x.Slot == Me) x.Slot = -1;
        else if (x.Who == Me)
        {
            if (x.Slot >= 0)
            {
                x.Who = x.Slot;
                x.Slot = -1;
                x.Hand = 1 - x.Hand;
            }
            else x.State = LooseState.Free;
        }
        Shared.Send.Haul(x.Id, false, x.transform.position);
    }

    void Tie(Loose x, ILandBoat boat, bool keeper)
    {
        if (keeper)
        {
            TowBy(x, boat);
            return;
        }
        if (boat.Shared is not { IsSpawned: true } net) return;
        x.State = LooseState.Towed;
        Shared.Send.Tow(x.Id, net.Id);
    }

    void TimberHands(ILandCrew s, Camera cam, bool keeper)
    {
        if (timberPointed)
        {
            s.LooseAt = null;
            s.Reaching = false;
            timberPointed = false;
        }
        bool afoot = !s.Aboard && !s.Hanging && !s.Diving;
        var x = hauling;
        if (x != null)
        {
            bool still = x.State == LooseState.Held && (x.Who == Me || x.Slot == Me);
            if (!still && GameClock.Time - x.Taken > 1.5f) hauling = null;
            else if (!afoot || cam == null || !s.HandHeld) LetGoTimber(x, keeper);
        }
        else if (cam != null && mine[0] == null && mine[1] == null && HeldPart == null && !s.Holds(0) && !s.Holds(1) && (s.Carrying == 0 || s.Carrying == (int)LooseKind.Timber))
        {
            if (afoot)
            {
                var looked = TimberLooked(cam.transform, s.ArmsReach + Haul.TakeReach, out var point);
                if (looked != null)
                {
                    s.LooseAt = point;
                    s.Reaching = true;
                    timberPointed = true;
                    if (s.HandClosed) TakeTimber(s, looked, keeper);
                }
            }
            else if (s.Aboard && s.Deck is ILandBoat aboard && !LandFaces.Gone(aboard) && !aboard.Stowed)
            {
                var looked = TimberLooked(cam.transform, s.ArmsReach + Haul.TiesWithin, out var point);
                if (looked != null && looked.State == LooseState.Free)
                {
                    s.LooseAt = point;
                    s.Reaching = true;
                    timberPointed = true;
                    if (s.HandClosed) Tie(looked, aboard, keeper);
                }
            }
        }
        bool hauls = hauling != null;
        if (hauls) s.Carrying = (int)LooseKind.Timber;
        else if (s.Carrying == (int)LooseKind.Timber) s.Carrying = 0;
        s.Hauls = hauls ? Haul.Pace(hauling.Slot >= 0 ? 2 : 1, s.Swimming) * Waiting(hauling, cam) : 1f;
    }
}
