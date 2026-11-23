using UnityEngine;

// A motor over the stern: for the sailing test only, to feel the sea at speed (the game's boats have
// oars and sails, BoatDesign). It pushes along the hull, turned with the tiller as an outboard is, so
// it steers without way on; its push falls off toward its top speed; and its propeller only pushes
// while it is under the water, so a boat thrown off a crest coasts until it lands.
public class Motor
{
    public float push, topSpeed, aft, low;

    /// <summary>-1 full astern .. 1 full ahead.</summary>
    public float throttle;

    /// <summary>Whether the propeller was in the water in the last step.</summary>
    public bool InWater { get; private set; }

    public Motor(BoatDesign d)
    {
        push = d.motorPush;
        topSpeed = Mathf.Max(d.motorSpeed, 0.1f);
        aft = -d.length * 0.5f;
        low = -d.depth - 0.25f;
    }

    public void Apply(IBody body, System.Func<Vector3, float> seaHeightAt, float rudderAngle)
    {
        InWater = false;
        if (push <= 0f) return;
        Vector3 at = body.TransformPoint(new Vector3(0f, low, aft));
        InWater = seaHeightAt(at) > at.y;
        if (!InWater || Mathf.Abs(throttle) < 0.01f) return;
        // (Turning the bow to starboard: the push swings to port of the stern.)
        Vector3 way = body.TransformDirection(Quaternion.Euler(0f, -rudderAngle * 0.7f, 0f) * Vector3.forward);
        float speed = Vector3.Dot(body.GetPointVelocity(at), way) * Mathf.Sign(throttle);
        float grip = Mathf.Clamp01(1f - speed / topSpeed);
        // Astern a propeller pushes far less.
        body.AddForceAtPosition(way * (throttle * (throttle < 0f ? 0.35f : 1f) * push * grip), at);
    }
}
