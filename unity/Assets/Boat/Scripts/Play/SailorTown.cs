using UnityEngine;

// The player's feet in a town (TownWalk): among close walls, doors, stairs one over another and ceilings the body is a slim upright capsule moved by Unity's character controller by TownStride's rules, so walls stop it and it slides along them, stairs and doorsteps are taken in stride, a ceiling or a tabletop is never climbed through, and a bridge or a floor holds it; and in the water by a quay, swimming against its edge hauls one up onto it.
public partial class Sailor
{
    CharacterController townBody;
    TownStride townStride;
    TownStride Stride => townStride ??= new TownStride(TownMoves);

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
        bool leaps = !InAir && jumped && depth < 0.5f;
        if (leaps)
        {
            JumpedFrom = at;
            JumpTop = at.y;
        }
        Stride.Steps(at, step, rise, InAir, leaps, jumpSpeed, dt);
        (at, rise, InAir) = (Stride.At, Stride.Rise, Stride.InAir);
        JumpTop = Mathf.Max(JumpTop, at.y);
        if (rise <= 0f)
        {
            var deck = BoatUnder(at + Vector3.up * 1.2f, 1.3f, out var on);
            if (deck != null && on.y >= at.y - 0.1f)
            {
                Stride.Settled();
                Board(deck, on);
                return true;
            }
        }
        floatAt = water;
        Under = 0f;
        Breath = Mathf.Clamp01(Breath + dt / 3f);
        return false;
    }

    static readonly Collider[] townOver = new Collider[8];

    bool HaulsOutOfTheWater(Vector3 heading, float water, float dt)
    {
        var ahead = at + heading.normalized * TownStride.HaulReach;
        float top = heading.sqrMagnitude < 0.2f ? -1000f : Ground(new Vector3(ahead.x, water + TownStride.HaulsOut, ahead.z), 0f);
        var stood = new Vector3(ahead.x, top + 0.02f, ahead.z);
        bool can = TownStride.OntoIt(top, water) && Physics.OverlapCapsuleNonAlloc(stood + Vector3.up * (TownStride.StepUp + TownStride.Round), stood + Vector3.up * (TownStride.Tall - TownStride.Round), TownStride.Round, townOver, ~0, QueryTriggerInteraction.Ignore) == 0;
        if (!Stride.Hauls(can, dt)) return false;
        EaseTheView();
        at = stood;
        Swimming = InAir = false;
        Under = rise = 0f;
        fly = Vector3.zero;
        return true;
    }
}
