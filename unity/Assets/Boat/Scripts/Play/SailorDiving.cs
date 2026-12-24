using UnityEngine;

public partial class Sailor
{
    bool Dive(ISea sea, float dt)
    {
        float water = sea.Here ? sea.HeightAt(at) : -1000f;
        if (OwnDive.Falls(Numbers, own, water, dt)) Wake.Splash(new Vector3(at.x, water, at.z), 0.7f, 0.3f);
        var now = OwnDive.Glides(Numbers, own, water, Ground(at, standHeight - 0.05f), dt);
        transform.SetPositionAndRotation(at, Quaternion.Euler(0f, yaw, 0f));
        if (now != OwnDive.Now.Lands) TestTrail?.Append(string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0:0.00}s eye {1:0.00} over the water, {2:0.0} m/s, looking {3:0} down{4}; ", GameClock.Time, at.y + standHeight - water, own.diveSpeed.magnitude, pitch, own.diveWet ? ", wet" : ""));
        return now == OwnDive.Now.Goes;
    }

    bool DivesOffLand(Vector3 step)
    {
        if (!OwnDive.OffLand(Numbers, pitch, step.sqrMagnitude > 1e-8f) || !theSea.Here || !DeepEnoughToDive(at, step)) return false;
        OwnDive.Begins(Numbers, own, Vector3.zero, SailorDeeds.Flat(step));
        InAir = false;
        return true;
    }

    sealed class DivingNow : WayOfBeing
    {
        public override int Order => 10;
        public override bool Takes(Sailor s, in Frame f)
        {
            if (s.boat != null || !s.Diving) return false;
            s.OffBoat();
            return s.Dive(s.theSea, GameClock.StepAtMost(0.05f));
        }
    }
}
