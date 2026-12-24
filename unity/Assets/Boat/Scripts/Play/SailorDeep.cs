using UnityEngine;

// The player's own body in a place with rules of its own under the sea (SwumPlace: the city under the sea): the place says where one goes, how much breath is left and when somebody leads one by the wrist; here it is laid on the body, and the look turned with whoever leads.
public partial class Sailor
{
    const float TurnsWithTheHand = 2.2f;

    bool SwimsInAPlace(in Frame f, float dt)
    {
        var place = SwumPlace.Now;
        var eye = at + Vector3.up * standHeight;
        if (place == null || boat != null || !place.Holds(eye)) return false;
        var swum = place.Goes(eye, new SwumWish { ahead = f.move.y, side = f.move.x, up = f.up ? 1f : f.down ? -1f : 0f, yaw = yaw, pitch = -pitch, hurry = Running }, dt);
        Swimming = !swum.dry;
        InAir = Diving = false;
        rise = 0f;
        fly = Vector3.zero;
        Under = swum.under;
        Breath = swum.breath;
        own.floatAt = swum.eye.y + swum.under;
        own.moving = f.move.magnitude;
        own.stroke += SailorSums.Stroked(swum.under, own.moving, dt);
        at = swum.eye - Vector3.up * standHeight;
        if (swum.led)
        {
            float to = Mathf.Atan2(swum.looks.x, swum.looks.z) * Mathf.Rad2Deg;
            yaw = Mathf.LerpAngle(yaw, to, 1f - Mathf.Exp(-dt * TurnsWithTheHand));
        }
        transform.SetPositionAndRotation(at, Quaternion.Euler(0f, yaw, 0f));
        return true;
    }

    sealed class SwimsInTheDeep : WayOfBeing
    {
        public override int Order => 5;
        public override bool Takes(Sailor s, in Frame f) => SwumPlace.Now != null && s.SwimsInAPlace(f, GameClock.StepAtMost(0.05f));
    }
}
