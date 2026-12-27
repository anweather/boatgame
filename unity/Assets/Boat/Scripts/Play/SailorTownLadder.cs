using System.Collections.Generic;
using UnityEngine;

// The sailor on a town's ladder (-town-hands), or a village's (LaddersLaid: the home village's rope ladder up its great tree), by LadderWalk's rules over the ladders the town says are near (TownWalk.Ladders): walking into one takes it, out of the water by a pier too, the feet go up its rungs, a jump or a second full hand lets go. And the town's seats and beds as resting places an empty hand settles on.
public partial class Sailor
{
    LadderWalk ladder;
    readonly List<RestingPlaces.Place> townPlaces = new();

    public bool OnATownLadder => ladder != null && ladder.Climbing;

    int HandsFull => WingHeld.Carries ? 2 : (Laden[0] || Holding[0] != null ? 1 : 0) + (Laden[1] || Holding[1] != null ? 1 : 0);

    bool UpALadder(Vector2 move, Vector3 step, float dt)
    {
        ladder ??= new LadderWalk { pace = OneBody.Ladders(Felt) };
        if (!ladder.Climbing)
        {
            if (InAir || !ladder.Takes(TownWalk.At(at) ? TownWalk.LaddersNear(at) : LaddersLaid.Near(at), at, step, HandsFull, dt)) return false;
            EaseTheView();
            StandUp();
            Stride.Settled();
            Swimming = false;
            Under = 0f;
            yaw = SailorDeeds.Faced(ladder.Faces);
        }
        var how = ladder.Climbs(move.y, pitch, HandsFull, jumped, dt);
        at = ladder.Onto(how);
        fly = Vector3.zero;
        rise = 0f;
        InAir = how == LadderWalk.Left.LetGo;
        JumpedFrom = at;
        JumpTop = at.y;
        if (how is LadderWalk.Left.AtHead or LadderWalk.Left.AtFoot) EaseTheView();
        moving = SailorSums.Moving(moving, new Vector2(0f, move.y), dt);
        transform.SetPositionAndRotation(at, Quaternion.Euler(0f, yaw, 0f));
        return true;
    }

    IReadOnlyList<RestingPlaces.Place> TownPlaces(Vector3 near)
    {
        townPlaces.Clear();
        foreach (var r in ViewSeats.At(near)) townPlaces.Add(new RestingPlaces.Place(RestingPlaces.Kind.Bench, r.at, r.facing, Rest.Pose.Sitting, r.takes));
        if (TownWalk.Rests == null || !TownWalk.At(near)) return townPlaces;
        foreach (var r in TownWalk.Rests(near)) townPlaces.Add(SeatOf(r.at, r.facing, r.lying, r.takes));
        return townPlaces;
    }

    static RestingPlaces.Place SeatOf(Vector3 at, float facing, bool lying, int takes) => new(lying ? RestingPlaces.Kind.Bed : RestingPlaces.Kind.Bench, at, facing, lying ? Rest.Pose.Lying : Rest.Pose.Sitting, takes);

    IReadOnlyList<RestingPlaces.Place> LaidPlaces(Vector3 near)
    {
        townPlaces.Clear();
        foreach (var r in SeatsLaid.Near(near)) townPlaces.Add(SeatOf(r.at, r.facing, r.lying, r.takes));
        return townPlaces;
    }
}
