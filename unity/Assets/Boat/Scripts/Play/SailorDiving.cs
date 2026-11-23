using UnityEngine;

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

    sealed class DivingNow : WayOfBeing
    {
        public override int Order => 10;
        public override bool Takes(Sailor s, in Frame f)
        {
            if (s.boat != null || !s.Diving) return false;
            s.OffBoat();
            return s.Dive(Sea.Instance, GameClock.StepAtMost(0.05f));
        }
    }
}
