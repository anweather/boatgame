using System.Collections.Generic;
using UnityEngine;

// The loose things kept by the one rule of hands (-between-two, Between/): who has a thing, who takes it out of whose hand and where it flies is the rule's; where it lies, on a deck, a rack, a mast or in the ground, is the world's, here. Each frame this says what an empty hand would take (Reached) and where what is held would go when let go by a tap (PutOf), and does what the rule has answered: held, thrown, laid, fallen. Without a rule nothing here is asked.
public interface ILooseRule
{
    void Take(Loose x, int hand);
}

public partial class LooseThings
{
    public ILooseRule Rule { get; set; }

    readonly Put?[] puts = new Put?[2];

    public (Loose thing, Vector3 thrower)? CameToRest { get; set; }

    public (int thing, Vector3 at)? InAMouth { get; set; }

    public float Hour => theSky.Here ? theSky.Hour : 12f;

    public Loose Reached { get; private set; }

    public void HandsByRule(ILandCrew s, Camera cam, bool keeper, bool building)
    {
        if (pointed)
        {
            s.LooseAt = null;
            s.LoosePuts = s.Reaching = pointed = false;
        }
        Reached = null;
        puts[0] = puts[1] = null;
        s.Carrying = HeldPart != null ? (int)HeldPart.Kind : hauling != null ? (int)LooseKind.Timber : 0;
        s.Hauls = hauling != null ? Haul.Pace(hauling.Slot >= 0 ? 2 : 1, s.Swimming) * Waiting(hauling, cam) : 1f;
        if (cam == null) return;
        for (int h = 0; h < 2; h++)
            if (mine[h] is { State: LooseState.Held } x && !(h == 1 && mine[0] == x)) PutsBy(s, cam.transform, x, h);
        if (s.Carrying == 0 && !s.Hanging && !s.Diving) Reaches(s, cam.transform, keeper, building);
    }

    void PutsBy(ILandCrew s, Transform eye, Loose x, int h)
    {
        var put = !x.Part ? WhereItGoes(s, eye, x) : Castaway.Instance != null && Castaway.Instance.LaysAt(s, eye, x.Kind, out var place) ? new Put { goes = Goes.Lays, at = place, turn = x.transform.rotation } : new Put { goes = Goes.Falls };
        if (put.goes == Goes.Falls) return;
        puts[h] = put;
        if (!pointed) Points(s, put.at, true);
    }

    void Points(ILandCrew s, Vector3 at, bool puts)
    {
        s.LooseAt = at;
        s.LoosePuts = puts;
        pointed = true;
    }

    void Reaches(ILandCrew s, Transform eye, bool keeper, bool building)
    {
        bool empty = mine[0] == null && mine[1] == null && !s.Holds(0) && !s.Holds(1);
        if (empty && Heavy(s, eye, keeper, building)) return;
        int free = mine[0] == null && !s.Holds(0) ? 0 : mine[1] == null && !s.Holds(1) ? 1 : -1;
        if (free < 0) return;
        var target = Looked(s, eye, out var stand, out var tree, out var at);
        if (target == null && stand == null && tree == null) return;
        if (s.LookedAt != null && Vector3.Angle(eye.forward, s.LookedAt.position - eye.position) <= Vector3.Angle(eye.forward, at - eye.position)) return;
        s.Reaching = true;
        if (!pointed) Points(s, at, false);
        Reached = target;
        if (target != null) return;
        for (int h = free; h < 2; h++)
        {
            if (!s.Closed(h) || mine[h] != null || s.Holds(h)) continue;
            Gathers(stand, tree, at, h, keeper);
            return;
        }
    }

    bool Heavy(ILandCrew s, Transform eye, bool keeper, bool building)
    {
        if (building && !s.Aboard && PartLooked(s, eye) is { } part)
        {
            pointed = true;
            Reached = part;
            return true;
        }
        var aboard = s.Aboard ? s.Deck as ILandBoat : null;
        if (s.Aboard && (LandFaces.Gone(aboard) || aboard.Stowed)) return false;
        var log = TimberLooked(eye, s.ArmsReach + (s.Aboard ? Haul.TiesWithin : Haul.TakeReach), out var point);
        if (log == null || s.Aboard && log.State != LooseState.Free) return false;
        s.Reaching = true;
        Points(s, point, false);
        if (!s.Aboard) Reached = log;
        else if (s.HandClosed) Tie(log, aboard, keeper);
        return true;
    }

    static int NumberOf(ILandBoat boat)
    {
        if (LandFaces.Gone(boat)) return 0;
        if (boat.Shared is { IsSpawned: true } net) return (int)net.Id + 1;
        int i = 0;
        foreach (var b in LandFaces.BoatsHere)
        {
            i++;
            if (b == boat) return -i;
        }
        return 0;
    }

    static ILandBoat BoatOf(int number)
    {
        if (number > 0) return SpawnedBoat((ulong)(number - 1));
        int i = 0;
        foreach (var b in LandFaces.BoatsHere)
            if (-++i == number) return b;
        return null;
    }

    public LoosePut? PutOf(int hand)
    {
        if (puts[hand] is not { } put) return null;
        int boat = NumberOf(put.boat);
        if (put.goes is Goes.Aboard or Goes.Fits && (boat == 0 || boat < 0 && Shared.Together)) return null;
        var becomes = put.goes switch
        {
            Goes.Aboard => LooseState.Aboard,
            Goes.Hangs => LooseState.Hung,
            Goes.Stands => LooseState.Stood,
            Goes.Fits or Goes.Lays => LooseState.Used,
            _ => LooseState.Free,
        };
        return new LoosePut { goes = (int)put.goes, slot = put.slot, boat = boat, becomes = becomes, at = put.at, local = put.local, turn = put.goes == Goes.Stamps ? Quaternion.Euler(0f, put.yaw, 0f) : put.turn };
    }

    public void Does(Loose x, LoosePut put)
    {
        PutBy(x, new Put { goes = (Goes)put.goes, slot = put.slot, boat = BoatOf(put.boat), at = put.at, local = put.local, turn = put.turn, yaw = put.turn.eulerAngles.y });
        if (x != null && All.Contains(x) && x.State == LooseState.Held) DropAt(x, put.at, x.transform.rotation, Vector3.zero);
    }

    public (int boat, Vector3 local, Quaternion turn) OnBoat(Loose x)
    {
        var on = x.State == LooseState.Aboard ? x.On : TowedBy(x);
        return LandFaces.Gone(on) ? (0, Vector3.zero, x.transform.rotation) : (NumberOf(on), x.State == LooseState.Aboard ? x.transform.localPosition : x.transform.position, x.State == LooseState.Aboard ? x.transform.localRotation : x.transform.rotation);
    }

    void InTheAirOrAHand(Loose x)
    {
        x.OnTheWall = null;
        heldOff.Remove(x.Id);
        OffBoat(x);
        if (x.IsTimber) Untow(x);
        if (x.Solid != null) x.Solid.enabled = false;
        x.Body.interpolation = RigidbodyInterpolation.None;
        x.Body.isKinematic = true;
        x.Moved = true;
    }

    public void HeldBy(Loose x, int who, int hand, int helper)
    {
        if (x.State == LooseState.Held && x.Who == who && x.Hand == hand && x.Slot == helper) return;
        if (x.State != LooseState.Held)
        {
            if (Keeper) LampFallsFrom(x);
            InTheAirOrAHand(x);
            x.LayAt = (x.transform.position, x.transform.rotation);
        }
        (x.State, x.Who, x.Hand, x.Slot, x.Taken) = (LooseState.Held, who, hand, helper, GameClock.Time);
    }

    public void InTheAir(Loose x)
    {
        if (x.State == LooseState.Thrown) return;
        InTheAirOrAHand(x);
        (x.State, x.Slot, x.LetGoAt) = (LooseState.Thrown, -1, GameClock.Time);
    }

    public void InMyHands(Loose left, Loose right, Loose hauled)
    {
        mine[0] = left;
        mine[1] = right;
        hauling = hauled;
    }

    public void Rested(Loose x, LooseShared told)
    {
        if (x.IsTimber) FollowTimber(x, told);
        else Lies(x, told);
        x.Body.isKinematic = true;
        if (x.Solid != null && x.State == LooseState.Free) x.Solid.enabled = true;
    }

    public Loose MadeAsTold(int kind, int id, Vector3 at, Quaternion turn)
    {
        if (Find(id) is { } there)
        {
            if ((int)there.Kind == kind) return there;
            if (!Made((int)there.Kind)) return null;
            Remove(there);
        }
        if (!Made(kind)) return null;
        var x = MakeThing((LooseKind)kind, id, at, turn);
        x.Body.isKinematic = true;
        return x;
    }
}
