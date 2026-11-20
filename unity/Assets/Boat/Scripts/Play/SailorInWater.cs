using UnityEngine;

// The player in the water (B170, split from Sailor.cs): a dive through the air and down under the water, and hanging on to a boat's side and hauling aboard.
public partial class Sailor
{
    bool Dive(Sea sea, float dt)
    {
        float water = sea != null ? sea.HeightAt(at) : -1000f;
        float eye = at.y + standHeight;
        if (!diveWet)
        {
            diveSpeed += Vector3.down * (9.81f * dt);
            if (eye <= water)
            {
                diveWet = true;
                Wake.Splash(new Vector3(at.x, water, at.z), 0.7f, 0.3f);
            }
        }
        else diveSpeed *= Mathf.Exp(-dt * 2.6f);
        at += diveSpeed * dt;
        float ground = Ground(at, standHeight - 0.05f);
        if (!diveWet && ground > water && at.y <= ground)
        {
            Diving = false;
            Swimming = false;
            at.y = ground;
            rise = 0f;
            fly = Vector3.zero;
            InAir = false;
            transform.SetPositionAndRotation(at, Quaternion.Euler(0f, yaw, 0f));
            return false;
        }
        if (at.y < ground + 0.2f - standHeight + 0.9f) { at.y = ground + 1.1f - standHeight; diveSpeed.y = Mathf.Max(diveSpeed.y, 0f); }
        float going = Mathf.Atan2(-diveSpeed.y, new Vector2(diveSpeed.x, diveSpeed.z).magnitude) * Mathf.Rad2Deg;
        pitch = Mathf.MoveTowards(pitch, Mathf.Clamp(going, -30f, 80f), 160f * dt);
        Swimming = true;
        floatAt = water;
        Under = Mathf.Max(0f, water + headAbove - (at.y + standHeight));
        transform.SetPositionAndRotation(at, Quaternion.Euler(0f, yaw, 0f));
        TestTrail?.Append(string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0:0.00}s eye {1:0.00} over the water, {2:0.0} m/s, looking {3:0} down{4}; ", GameClock.Time, at.y + standHeight - water, diveSpeed.magnitude, pitch, diveWet ? ", wet" : ""));
        if (diveWet && diveSpeed.magnitude < 0.9f)
        {
            Diving = false;
            return false;
        }
        return true;
    }

    bool Hang(Sea sea, Vector2 move, float dt)
    {
        var on = HangingOn;
        if (on == null || (!held[0] && !held[1]))
        {
            HangingOn = null;
            Climb = 0f;
            return false;
        }
        var grip = on.transform.TransformPoint(HangAt);
        float water = sea != null ? sea.HeightAt(grip) : grip.y;
        float need = (on.design.awash ? climbRaft : climbHull) * (1f + 0.25f * (sea != null ? sea.weather.windStrength : 0f));
        bool hauling = held[0] && held[1] && move.y > 0.3f;
        Climb = hauling ? Climb + dt / need : Mathf.Max(0f, Climb - dt * 0.6f);
        if (Climb >= 1f)
        {
            HangingOn = null;
            Climb = 0f;
            Board(on, grip);
            return true;
        }
        var outward = grip - on.transform.position;
        outward.y = 0f;
        outward = outward.sqrMagnitude > 1e-4f ? outward.normalized : Vector3.forward;
        float eye = Mathf.Max(water + headAbove, grip.y - 0.25f) + Climb * 0.75f;
        at = new Vector3(grip.x, eye - standHeight, grip.z) + outward * Mathf.Lerp(0.4f, 0.1f, Climb);
        Swimming = true;
        Under = 0f;
        floatAt = water;
        CouldBoard = on;
        moving = Mathf.Lerp(moving, hauling ? 1f : 0f, 1f - Mathf.Exp(-dt / 0.25f));
        transform.SetPositionAndRotation(at, Quaternion.Euler(0f, yaw, 0f));
        return true;
    }
}
