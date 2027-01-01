using UnityEngine;

// The player's feet in a town (TownWalk): among close walls, doors, stairs one over another and ceilings the body is a slim upright capsule moved by Unity's character controller by TownStride's rules, so walls stop it and it slides along them, stairs and doorsteps are taken in stride, a ceiling or a tabletop is never climbed through, and a bridge or a floor holds it; and in the water by a quay or a deck, in a town or out of it, pushing against its edge hauls one up onto it, whether one swims or wades too deep to jump.
public partial class Sailor
{
    CharacterController townBody;
    TownStride townStride;
    TownStride Stride => townStride ??= new TownStride(TownMoves, Numbers);

    CharacterController TownBody()
    {
        if (townBody != null) return townBody;
        townBody = new GameObject("The sailor's body in a town") { hideFlags = HideFlags.DontSave }.AddComponent<CharacterController>();
        townBody.enabled = false;
        townBody.radius = TownStride.Round;
        townBody.height = TownStride.Tall;
        townBody.skinWidth = TownStride.Skin;
        townBody.center = Vector3.up * (TownStride.Tall * 0.5f + TownStride.Skin);
        townBody.slopeLimit = TownStride.Slope;
        townBody.minMoveDistance = 0f;
        townBody.detectCollisions = false;
        return townBody;
    }

    Vector3 TownMoves(Vector3 from, Vector3 by, float stepUp, out bool below, out bool above)
    {
        var body = TownBody();
        body.transform.position = from;
        body.stepOffset = stepUp;
        body.enabled = true;
        var met = body.Move(by);
        below = (met & CollisionFlags.Below) != 0;
        above = (met & CollisionFlags.Above) != 0;
        var to = body.transform.position;
        body.enabled = false;
        return to;
    }

    bool TownStep(Vector3 step, float dt, float water, float depth)
    {
        bool leaps = OwnWalk.Leaps(Numbers, own, !InAir, jumped, depth, dt);
        if (leaps && DivesOffLand(step)) return false;
        float falling = InAir ? -rise : 0f;
        Stride.Steps(at, step, rise, InAir, leaps, Numbers.jumpSpeed, dt);
        if (!Stride.InAir) OwnWalk.Lands(Numbers, own, falling);
        (at, rise, InAir) = (Stride.At, Stride.Rise, Stride.InAir);
        JumpTop = Mathf.Max(JumpTop, at.y);
        if (own.leapt && rise > 0f && Numbers.hoistsUp > 0f && HoistsOntoALedge(step)) return false;
        if (rise <= 0f)
        {
            var deck = BoatUnder(at + Vector3.up * 1.2f, 1.3f, out var on);
            if (deck != null && on.y >= at.y - 0.1f)
            {
                Stride.Settled();
                if (InAir) OwnWalk.Lands(Numbers, own, falling);
                Board(deck, on);
                return true;
            }
        }
        OwnSwim.Dry(own, water, dt);
        return false;
    }

    static readonly Collider[] townOver = new Collider[8];

    bool HaulsOutOfTheWater(Vector3 heading, float water, float dt)
    {
        var stood = at;
        bool can = heading.sqrMagnitude >= 0.2f && TownStride.OutOfIt(Numbers, TopAhead(heading, water + Numbers.haulsOutHigh, out stood), water, at.y, Swimming) && RoomToStand(stood) && !WallBetween(stood);
        if (!Stride.Hauls(can, dt)) return false;
        PutOnto(stood);
        return true;
    }

    bool HoistsOntoALedge(Vector3 step)
    {
        if (step.sqrMagnitude < 1e-8f) return false;
        float top = TopAhead(step, JumpedFrom.y + Numbers.hoistsUp, out var stood);
        if (!TownStride.OntoLedge(Numbers, top, at.y, JumpedFrom.y) || !RoomToStand(stood)) return false;
        Stride.Settled();
        PutOnto(stood);
        return true;
    }

    float TopAhead(Vector3 way, float from, out Vector3 stood)
    {
        var ahead = at + way.normalized * TownStride.HaulReach;
        float top = Ground(new Vector3(ahead.x, from, ahead.z), 0f);
        stood = new Vector3(ahead.x, top + 0.02f, ahead.z);
        return top;
    }

    static readonly float[] wallAsked = { 0.5f, 1f, 1.5f };

    bool WallBetween(Vector3 stood)
    {
        foreach (float up in wallAsked)
            if (!Physics.Linecast(new Vector3(at.x, stood.y + up, at.z), stood + Vector3.up * up, ~0, QueryTriggerInteraction.Ignore)) return false;
        return true;
    }

    static bool RoomToStand(Vector3 stood) => Physics.OverlapCapsuleNonAlloc(stood + Vector3.up * (TownStride.StepUp + TownStride.Round), stood + Vector3.up * (TownStride.Tall - TownStride.Round), TownStride.Round, townOver, ~0, QueryTriggerInteraction.Ignore) == 0;

    void PutOnto(Vector3 stood)
    {
        EaseTheView();
        at = stood;
        Swimming = InAir = false;
        Under = rise = 0f;
        fly = Vector3.zero;
    }
}
