using System.Collections.Generic;
using UnityEngine;

// The loose things in the hands: carried in front of the holder, looked at, taken, and let go where they go (a deck, a mast, the rack, a shelf, a torch's place) (LooseThings).
public partial class LooseThings
{
    public static readonly Vector3 PartCarried = PartInHands.Carried;
    public const float LampHungFrom = 1.5f, LampHungWithin = 25f;

    static void Carry(Loose x, Vector3 eyes, Quaternion look, bool own = false)
    {
        if (x.Part)
        {
            var at = own && Castaway.HandShown ? PartInHands.InSightAt(eyes, look) : PartInHands.At(eyes, look.eulerAngles.y);
            var across = PartInHands.Across(look.eulerAngles.y);
            if (own && x.Kind == LooseKind.Mast) at = eyes + Quaternion.Euler(0f, look.eulerAngles.y, 0f) * CarriedInSight.MastAcross;
            Lay(x, at, x.Kind == LooseKind.Log ? across * Quaternion.Euler(90f, 0f, 0f) : across, own);
            return;
        }
        float side = x.Hand == 0 ? -1f : 1f;
        if (x.IsPole)
        {
            var along = Poles.Along(look);
            var grip = Poles.Grip(eyes, look, side);
            x.BackDrawn = x.Back;
            x.transform.SetPositionAndRotation(Poles.Middle(grip, along, x.Pole.length, x.BackDrawn), Quaternion.LookRotation(along, Vector3.up));
            return;
        }
        var (to, turn) = (own ? CarriedInSight.ForOneself(x.Kind) : CarriedInSight.ForOthers(x.Kind)).From(eyes, look.eulerAngles.y, x.Hand);
        Lay(x, to, turn, own);
    }

    static void Lay(Loose x, Vector3 at, Quaternion turn, bool own)
    {
        if (own && x.LayAt is { } lay) (at, turn) = CarriedInSight.Comes(lay.at, lay.turn, at, turn, GameClock.Time - x.Taken);
        x.transform.SetPositionAndRotation(at, turn);
    }

    public Vector3? OwnHandFrom(int hand, Vector3 eyes, Quaternion body)
    {
        var x = mine[hand];
        if (x == null && VillageMast.Instance is { } mast && mast.HeldBy(Me)) return CarriedInSight.ReachesFrom(LooseKind.Mast, eyes, body, hand);
        return x == null || x.IsTimber || x.IsPole || x.Kind == LooseKind.Log ? null : CarriedInSight.ReachesFrom(x.Kind, eyes, body, hand);
    }

    public static System.Func<Transform, float, float> Others;

    public void CarryMine(Vector3 eyes, Quaternion look)
    {
        var cam = Camera.main;
        foreach (var x in All)
            if (x != null && x.IsTimber && x.State == LooseState.Held && (x.Who == Me || x.Slot == Me)) PoseTimber(x, Keeper, cam);
        for (int h = 0; h < 2; h++)
        {
            var x = mine[h];
            if (x == null || x.IsTimber || x.State != LooseState.Held || (h == 1 && mine[0] == x)) continue;
            Carry(x, eyes, look, !Settings.ThirdPerson);
        }
    }

    public void CarryFor(IShared holder)
    {
        int who = holder.Who;
        foreach (var x in All)
            if (x != null && x.IsTimber && x.State == LooseState.Held && (x.Who == who || x.Slot == who)) PoseTimber(x, Keeper, Camera.main);
            else if (x != null && x.State == LooseState.Held && x.Who == who && x != mine[0] && x != mine[1])
                Carry(x, holder.Eyes, Quaternion.Euler(0f, holder.LookYaw + (x.OneHanded && holder.Deck != null ? Heading(holder.Deck) : 0f), 0f));
        var mast = VillageMast.Instance;
        if (mast != null) mast.CarryFor(who, holder.Eyes, holder.LookYaw);
    }

    Loose HeldOf(int who, int hand)
    {
        Loose held = null;
        if (who == Me) held = mine[hand];
        if (held == null)
            foreach (var x in All)
            {
                if (x == null || x.State != LooseState.Held) continue;
                bool hers = x.IsTimber ? x.Who == who || x.Slot == who : x.Who == who && (x.Part || x.Hand == hand || x.Hand < 0);
                if (hers) { held = x; break; }
            }
        return held;
    }

    public bool HandHolds(int who, int hand, Vector3 from, out Vector3 along, out float round, out Vector3 middle)
    {
        var held = HeldOf(who, hand);
        if (held == null && CarriedElse.Now.Of(who, hand) is { } grip)
        {
            (along, round, middle) = (grip.along, grip.round, grip.on);
            return true;
        }
        (along, round, middle) = held != null ? (held.HeldAlong, held.HeldRound, held.HeldMiddle(from)) : (Vector3.zero, 0.03f, from);
        return held != null;
    }

    public bool HandOn(int who, int hand, Vector3 from, out Vector3 on)
    {
        on = from;
        if (LidLamps.HandOnLid(who, hand, out on)) return true;
        on = from;
        var held = HeldOf(who, hand);
        if (held != null)
        {
            on = held.IsTimber ? TimberHandOn(held, who, from) : held.HandOn(from);
            return true;
        }
        var mast = VillageMast.Instance;
        if (mast != null && mast.HeldBy(who))
        {
            on = mast.HandOn(from);
            return true;
        }
        if (CarriedElse.Now.Of(who, hand) is not { } grip) return false;
        on = grip.on;
        return true;
    }

    static Vector3 TimberHandOn(Loose x, int who, Vector3 from)
    {
        int end = x.Who == who ? x.Hand : 1 - x.Hand;
        var e = End(x, end);
        var inward = x.transform.position - e;
        return LooseGrips.Hand(e + inward.normalized * 0.3f, inward, 0.6f, Haul.TimberRadius, from - Vector3.up * LooseGrips.ReachesFrom.y);
    }

    static float Heading(Transform b)
    {
        var fwd = Vector3.ProjectOnPlane(b.forward, Vector3.up);
        return fwd.sqrMagnitude > 1e-4f ? Mathf.Atan2(fwd.x, fwd.z) * Mathf.Rad2Deg : 0f;
    }

    Loose PartLooked(ILandCrew s, Transform eye)
    {
        int n = Physics.SphereCastNonAlloc(eye.position, PartInHands.TakenWithin, eye.forward, hits, s.ArmsReach + PartInHands.TakenPastReach, ~0, QueryTriggerInteraction.Ignore);
        float nearest = float.MaxValue;
        Loose looked = null;
        for (int h = 0; h < n; h++)
        {
            if (hits[h].rigidbody == null || hits[h].distance >= nearest) continue;
            foreach (var x in All)
                if (x != null && x.Part && x.Body == hits[h].rigidbody && x.State == LooseState.Free)
                {
                    nearest = hits[h].distance;
                    looked = x;
                    s.LooseAt = hits[h].distance > 0f ? hits[h].point : x.transform.position;
                }
        }
        return looked;
    }

    void PartHands(ILandCrew s, Camera cam, bool keeper)
    {
        var cast = Castaway.Instance;
        bool afoot = !s.Aboard && !s.Hanging && !s.Diving;
        s.LooseAt = null;
        var part = HeldPart;
        if (part != null && (!afoot || cam == null || part.State == LooseState.Used))
        {
            ReleasePart(part, false, keeper);
            part = null;
        }
        if (afoot && cam != null && part == null && mine[0] == null && mine[1] == null)
        {
            var looked = PartLooked(s, cam.transform);
            if (looked != null && s.HandClosed)
            {
                TakeLocally(looked, -1);
                if (!keeper) Shared.Send.Take(looked.Id, -1);
            }
        }
        else if (part != null)
        {
            var place = Vector3.zero;
            bool atRaft = cast != null && cast.LaysAt(s, cam.transform, part.Kind, out place);
            if (atRaft) s.LooseAt = place;
            if (!s.HandHeld) ReleasePart(part, atRaft, keeper);
        }
        s.Carrying = HeldPart != null ? (int)HeldPart.Kind : 0;
    }

    void ReleasePart(Loose part, bool lay, bool keeper)
    {
        ForgetParts();
        if (part.State == LooseState.Used) return;
        if (lay)
        {
            if (keeper) Castaway.Instance.LayPart(part);
            else
            {
                part.State = LooseState.Used;
                part.Taken = GameClock.Time;
                Shared.Send.Lay(part.Id);
            }
            return;
        }
        if (keeper) DropAt(part, part.transform.position, part.transform.rotation, Vector3.zero);
        else
        {
            part.State = LooseState.Free;
            Shared.Send.Drop(part.Id, part.transform.position, part.transform.rotation, Vector3.zero);
        }
    }

    enum Goes { Falls, Aboard, Hangs, Fits, Stands, Stamps, Shelves, Lays }

    struct Put
    {
        public Goes goes;
        public ILandBoat boat;
        public Vector3 local, at;
        public Quaternion turn;
        public int slot;
        public float yaw;
    }

    Put WhereItGoes(ILandCrew s, Transform eye, Loose x)
    {
        if (x.IsSail)
        {
            var mast = MastLooked(s, eye, x.Cloth);
            if (mast != null) return new Put { goes = Goes.Fits, boat = mast, at = mast.MastFoot };
        }
        if (x.IsMould && Sandcastles.Instance != null && Sandcastles.Instance.Looked(s, eye, out int heap, out var top, out var beside))
            return new Put { goes = Goes.Stamps, slot = heap, at = top, local = beside, yaw = eye.eulerAngles.y };
        if (x.IsMould)
        {
            int place = ShelfPlaceLooked(s, eye);
            if (place >= 0) return new Put { goes = Goes.Shelves, slot = place, at = Moulds.ShelfAt(place) };
        }
        if (x.IsLamp && PoleLooked(s, eye, out var pole, out var hook))
            return new Put { goes = Goes.Aboard, boat = pole, local = hook, turn = Quaternion.identity, at = pole.transform.TransformPoint(hook) };
        if (x.IsTorch && TorchPlaceLooked(s, eye) is >= 0 and var stand)
            return new Put { goes = Goes.Stands, slot = stand, at = Torches.PlaceAt(stand), turn = Torches.PlaceTurn(stand) };
        if (LampHangs(s, eye, x) is { } hung) return hung;
        if (OnOurWall(s, eye, x) is { } wall) return wall;
        var rack = FlaxRack.Instance;
        if (rack != null && x.Kind == LooseKind.Flax)
        {
            var to = rack.Middle - eye.position;
            int slot = FreeSlot();
            if (slot >= 0 && to.magnitude < s.ArmsReach + 2.2f && Vector3.Angle(eye.forward, to) < 35f) return new Put { goes = Goes.Hangs, at = rack.SlotAt(slot) };
        }
        int n = Physics.RaycastNonAlloc(eye.position, eye.forward, hits, s.ArmsReach + 1.5f, ~0, QueryTriggerInteraction.Ignore);
        float nearest = float.MaxValue;
        ILandBoat deck = null;
        var point = Vector3.zero;
        var normal = Vector3.zero;
        for (int i = 0; i < n; i++)
        {
            if (hits[i].distance >= nearest || hits[i].collider.GetComponent<Loose>() != null) continue;
            var b = hits[i].collider.GetComponentInParent<ILandBoat>();
            nearest = hits[i].distance;
            deck = !LandFaces.Gone(b) && !b.Stowed ? b : null;
            point = hits[i].point;
            normal = hits[i].normal;
        }
        var flat = Quaternion.Euler(0f, eye.eulerAngles.y, 0f);
        var toss = eye.position + eye.forward * Mathf.Clamp(Mathf.Min(TossedTo, nearest - 0.15f), 0.3f, TossedTo);
        if (LandFaces.Gone(deck) && s.Deck is ILandBoat on && !LandFaces.Gone(on) && OnDeck(on, toss))
        {
            deck = on;
            point = toss;
        }
        if (!LandFaces.Gone(deck))
        {
            var local = deck.transform.InverseTransformPoint(point);
            local.y = deck.Floor + StandsOver(x);
            var turn = Quaternion.Inverse(deck.transform.rotation) * flat;
            float yaw = turn.eulerAngles.y;
            return new Put { goes = Goes.Aboard, boat = deck, local = Inside(deck.design, local), turn = x.IsTorch ? Torches.Upright(yaw) : Quaternion.Euler(0f, yaw, 0f), at = deck.transform.TransformPoint(local) };
        }
        if (x.StandsUp && nearest < float.MaxValue && normal.y > 0.6f && theSea.Here && point.y > theSea.HeightAt(point) + 0.05f)
            return new Put { goes = Goes.Stands, slot = -1, at = point + Vector3.up * (x.IsMark ? MarkStands(x) : StandsOver(x)), turn = x.IsTorch ? Torches.Upright(eye.eulerAngles.y) : x.IsMarkPole ? LeadingMarks.Upright(eye.eulerAngles.y) : flat };
        return new Put { goes = Goes.Falls, at = toss };
    }

    int ShelfPlaceLooked(ILandCrew s, Transform eye)
    {
        if (!Moulds.Shelved) return -1;
        int best = -1;
        float angle = 25f;
        for (int i = 0; i < Moulds.ShelfPlaces; i++)
        {
            if (ShelfTaken(i, null)) continue;
            var to = Moulds.ShelfAt(i) - eye.position;
            float a = Vector3.Angle(eye.forward, to);
            if (to.magnitude < s.ArmsReach + 1.5f && a < angle)
            {
                angle = a;
                best = i;
            }
        }
        return best;
    }

    bool ShelfTaken(int place, Loose but)
    {
        foreach (var x in All)
            if (x != null && x != but && x.IsMould && x.State == LooseState.Free && (x.transform.position - Moulds.ShelfAt(place)).sqrMagnitude < Moulds.ShelfSpacing * Moulds.ShelfSpacing * 0.25f) return true;
        return false;
    }

    public void Shelve(Loose x, int place)
    {
        if (x == null || !x.IsMould || x.State == LooseState.Used || place < 0 || place >= Moulds.ShelfPlaces || !Moulds.Shelved) return;
        if (ShelfTaken(place, x))
        {
            place = -1;
            for (int i = 0; i < Moulds.ShelfPlaces && place < 0; i++)
                if (!ShelfTaken(i, x)) place = i;
            if (place < 0) return;
        }
        OffBoat(x);
        Settle(x);
        var turn = Quaternion.Euler(0f, x.transform.eulerAngles.y, 0f);
        PlaceStill(x, Moulds.ShelfAt(place), turn);
        if (x.Solid != null) x.Solid.enabled = true;
    }

    int TorchPlaceLooked(ILandCrew s, Transform eye)
    {
        if (!Torches.Placed) return -1;
        int best = -1;
        float angle = 25f;
        for (int i = 0; i < Torches.Places; i++)
        {
            if (TorchStandsIn(i, null)) continue;
            var to = Torches.PlaceAt(i) - eye.position;
            float a = Vector3.Angle(eye.forward, to);
            if (to.magnitude < s.ArmsReach + 1.5f && a < angle)
            {
                angle = a;
                best = i;
            }
        }
        return best;
    }

    static float StandsOver(Loose x) => x.IsPail ? Pails.Lies(x.Kind) + 0.01f : x.IsTorch ? Torches.Length * 0.5f - Torches.SunkIn : x.IsLidLamp ? LidLampShape.High * 0.5f : x.IsLamp ? FirstLamp.High * 0.4f : x.IsMark ? Lies(x) : Flax.BundleThick * 0.45f;

    static Put HungOn(ILandBoat b)
    {
        var hook = b.MastFoot + b.transform.up * LampHooks + b.transform.forward * LampOffMast;
        return new Put { goes = Goes.Aboard, boat = b, local = b.transform.InverseTransformPoint(hook), turn = Quaternion.identity, at = hook };
    }

    const float LampHooks = 1.75f, LampOffMast = 0.16f, HookWithin = 20f;

    static ILandBoat MastForALamp(ILandCrew s, Transform eye)
    {
        foreach (var b in LandFaces.BoatsHere)
        {
            if (LandFaces.Gone(b) || b.Stowed || b.MastBroken) continue;
            var to = b.MastFoot + b.transform.up * LampHooks - eye.position;
            if (to.magnitude < s.ArmsReach + FitWithin && Vector3.Angle(eye.forward, to) < HookWithin) return b;
        }
        return null;
    }

    static ILandBoat MastLooked(ILandCrew s, Transform eye, SailCloth cloth)
    {
        ILandBoat best = null;
        float angle = 30f;
        foreach (var b in LandFaces.BoatsHere)
        {
            if (!Fits(b, cloth)) continue;
            var to = b.MastFoot - eye.position;
            float a = Vector3.Angle(eye.forward, to);
            if (to.magnitude < s.ArmsReach + FitWithin && a < angle)
            {
                angle = a;
                best = b;
            }
        }
        return best;
    }

    static bool PoleLooked(ILandCrew s, Transform eye, out ILandBoat boat, out Vector3 hook)
    {
        boat = null;
        hook = Vector3.zero;
        float angle = LampHungWithin;
        foreach (var b in LandFaces.BoatsHere)
        {
            if (LandFaces.Gone(b) || b.Stowed || LandFaces.Boats.LampHangsAt(b) is not { } at) continue;
            var to = b.transform.TransformPoint(at) - eye.position;
            float a = Vector3.Angle(eye.forward, to);
            if (to.magnitude >= s.ArmsReach + LampHungFrom || a >= angle) continue;
            (angle, boat, hook) = (a, b, at);
        }
        return boat != null;
    }

    static bool OnDeck(ILandBoat b, Vector3 world)
    {
        var local = b.transform.InverseTransformPoint(world);
        float half = HullShape.HalfWidth(b.design, Mathf.Clamp(local.z, -b.design.length * 0.42f, b.design.length * 0.42f)) * (b.design.awash ? 0.9f : 0.6f);
        return Mathf.Abs(local.z) < b.design.length * 0.42f && Mathf.Abs(local.x) < half;
    }

    public static Vector3 Inside(BoatDesign d, Vector3 local)
    {
        local.z = Mathf.Clamp(local.z, -d.length * 0.4f, d.length * 0.4f);
        float half = HullShape.HalfWidth(d, local.z) * (d.awash ? 0.85f : 0.55f);
        local.x = Mathf.Clamp(local.x, -half, half);
        return local;
    }

    void FlaxHands(ILandCrew s, Camera cam, bool keeper)
    {
        if (pointed)
        {
            s.LooseAt = null;
            s.LoosePuts = false;
            s.Reaching = false;
        }
        pointed = false;
        if (cam == null) return;
        var eye = cam.transform;
        for (int h = 0; h < 2; h++)
        {
            var x = mine[h];
            if (x == null || x.Part) continue;
            if (x.State != LooseState.Held)
            {
                mine[h] = null;
                continue;
            }
            var put = WhereItGoes(s, eye, x);
            if (!s.Down(h)) LetGo(h, put, keeper);
            else if (put.goes != Goes.Falls && !pointed)
            {
                s.LooseAt = put.at;
                s.LoosePuts = true;
                pointed = true;
            }
        }
        if (HeldPart != null || s.Carrying != 0 || s.Hanging || s.Diving) return;
        int free = -1;
        for (int h = 1; h >= 0; h--) if (mine[h] == null && !s.Holds(h)) free = h;
        if (free < 0) return;
        var target = Looked(s, eye, out var stand, out var tree, out var at);
        if (target == null && stand == null && tree == null) return;
        if (s.LookedAt != null && Vector3.Angle(eye.forward, s.LookedAt.position - eye.position) <= Vector3.Angle(eye.forward, at - eye.position)) return;
        s.Reaching = true;
        if (!pointed)
        {
            s.LooseAt = at;
            s.LoosePuts = false;
        }
        pointed = true;
        for (int h = 0; h < 2; h++)
        {
            if (!s.Closed(h) || mine[h] != null || s.Holds(h)) continue;
            if (target != null) TakeInHand(target, h);
            else Gathers(stand, tree, at, h, keeper);
            break;
        }
    }

    void Gathers(FlaxStand stand, IGathered tree, Vector3 at, int h, bool keeper)
    {
        if (!keeper)
        {
            if (tree != null) Shared.Send.Resin(tree.Island, tree.Index, h, at);
            else Shared.Send.Pull(stand.Island, stand.Index, h);
            return;
        }
        var x = tree != null ? Gather(tree.Island, tree.Index, at, Me, h) : Pull(stand.Island, stand.Index, Me, h);
        if (x == null) return;
        x.Taken = GameClock.Time;
        mine[h] = x;
    }

    void LetGo(int h, Put put, bool keeper)
    {
        var x = mine[h];
        mine[h] = null;
        x.LetGoAt = GameClock.Time;
        if (keeper)
        {
            PutBy(x, put);
            return;
        }
        if (put.goes == Goes.Hangs)
        {
            x.State = LooseState.Hung;
            Shared.Send.Hang(x.Id);
        }
        else if (put.goes == Goes.Stamps)
        {
            x.State = LooseState.Free;
            x.transform.position = put.local;
            Shared.Send.Stamp(x.Id, put.slot, put.at, put.local, put.yaw);
        }
        else if (put.goes == Goes.Shelves)
        {
            x.State = LooseState.Free;
            x.transform.position = put.at;
            Shared.Send.Shelve(x.Id, put.slot);
        }
        else if (put.goes == Goes.Stands)
        {
            Stand(x, put.slot, put.at, put.turn);
            Shared.Send.Stand(x.Id, put.slot, put.at, put.turn);
        }
        else if (put.goes == Goes.Fits && put.boat.Shared is { IsSpawned: true } mastOn)
        {
            x.State = LooseState.Used;
            x.Taken = GameClock.Time;
            Shared.Send.Fit(x.Id, mastOn.Id);
        }
        else if (put.goes == Goes.Aboard && put.boat.Shared is { IsSpawned: true } net)
        {
            PutAboard(x, put.boat, put.local, put.turn);
            Shared.Send.PutAboard(x.Id, net.Id, put.local, put.turn);
        }
        else
        {
            x.State = LooseState.Free;
            x.transform.position = put.at;
            Shared.Send.Drop(x.Id, put.at, x.transform.rotation, Vector3.zero);
        }
    }

    void PutBy(Loose x, Put put)
    {
        if (put.goes == Goes.Hangs) Hang(x);
        else if (put.goes == Goes.Stamps) Stamp(x, put.slot, put.at, put.local, put.yaw);
        else if (put.goes == Goes.Stands) Stand(x, put.slot, put.at, put.turn);
        else if (put.goes == Goes.Shelves) Shelve(x, put.slot);
        else if (put.goes == Goes.Fits) Fit(x, put.boat);
        else if (put.goes == Goes.Aboard) PutAboard(x, put.boat, put.local, put.turn);
        else if (put.goes == Goes.Lays) Castaway.Instance.LayPart(x);
        else DropAt(x, put.at, x.transform.rotation, Vector3.zero);
    }

    public void Stamp(Loose x, int heap, Vector3 top, Vector3 beside, float yaw)
    {
        if (x == null || !x.IsMould || x.State == LooseState.Used) return;
        if (Sandcastles.Instance != null) Sandcastles.Instance.StampAt(heap, top, yaw);
        DropAt(x, beside, Quaternion.Euler(0f, yaw, 0f), Vector3.zero);
    }

    bool LyingLooked(Transform eye, float reach, out IGathered lying, out Vector3 at)
    {
        lying = null;
        if (CoconutsLying.Looked(eye, reach, out var nut, out at)) lying = nut;
        else if (finds != null && finds.Looked(eye, reach, out var left, out at)) lying = left;
        else if (stonesLying != null && stonesLying(eye, reach) is { } stone) (lying, at) = stone;
        return lying != null;
    }

    Loose Looked(ILandCrew s, Transform eye, out FlaxStand stand, out IGathered tree, out Vector3 at)
    {
        stand = null;
        tree = null;
        at = Vector3.zero;
        Loose best = null;
        float bestOff = TakeWithin;
        foreach (var x in All)
        {
            if (x == null || x.Pinned || !x.OneHanded || !(x.State == LooseState.Free || x.State == LooseState.Aboard || x.State == LooseState.Hung || x.State == LooseState.Stood)) continue;
            var half = x.transform.forward * (x.Length * 0.5f);
            if (Toward(eye, x.transform.position - half, x.transform.position + half, s.ArmsReach + 1f, out var point, out float off) && off < bestOff)
            {
                bestOff = off;
                best = x;
                at = point;
            }
        }
        if (Others != null && Others(eye, s.ArmsReach + 1f) < bestOff)
        {
            at = Vector3.zero;
            return null;
        }
        if (best != null) return best;
        if (LyingLooked(eye, s.ArmsReach + 1f, out tree, out at)) return null;
        float bestAngle = 25f;
        foreach (var r in ResinTree.All)
        {
            if (r.Left <= 0) continue;
            var look = r.Look(eye.position);
            var to = look - eye.position;
            float angle = Vector3.Angle(eye.forward, to);
            if (to.magnitude < s.ArmsReach + Haul.ResinReach && angle < bestAngle)
            {
                bestAngle = angle;
                tree = r;
                at = look;
            }
        }
        if (tree != null || Flax.Hidden) return null;
        foreach (var st in FlaxStand.All)
        {
            if (st.Left <= 0) continue;
            var to = st.Look - eye.position;
            float angle = Vector3.Angle(eye.forward, to);
            if (to.magnitude < s.ArmsReach + 1.5f && angle < bestAngle)
            {
                bestAngle = angle;
                stand = st;
                at = st.Look;
            }
        }
        return null;
    }

    public static bool Toward(Transform eye, Vector3 a, Vector3 b, float reach, out Vector3 point, out float off) =>
        PartInHands.Toward(eye.position, eye.forward, a, b, reach, out point, out off);
}
