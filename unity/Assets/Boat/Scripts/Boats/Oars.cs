using UnityEngine;

// The crew at the oars (or paddles): a push along the hull from each side, in strokes. Each side's
// push falls off with the boat's speed through the water (a blade can't push water faster than it
// moves), so rowing has a top speed of its own. Pulling one side and backing the other turns the boat
// on the spot. The stroke is a steady rhythm (no chance, D2): the push surges and eases each stroke.
// Where the bed is within an oar's reach the blade bears on it as a pole does, harder than on the water and
// with no water to slip through: a boat aground is shoved off (B187). The rudder's tiller stays where the hand leaves
// it (B191): a hand on it moves it while A or D is held, and letting go of it or of the keys leaves it set there.
public class Oars
{
    public const float PoleReach = 1.6f, PoleBy = 3f, PoleSpeed = 1.2f;

    public int rowers;
    public float push, strokeSpeed, period, beam, forward;

    /// <summary>-1 back water .. 1 full ahead, each side.</summary>
    public float port, starboard;

    /// <summary>Where in the stroke the crew is (0..1).</summary>
    public float Stroke { get; private set; }

    public float Strokes => period > 0f ? time / period : 0f;

    float time;

    public Oars(BoatDesign d)
    {
        rowers = d.rowers;
        push = d.pushPerRower;
        strokeSpeed = d.strokeSpeed;
        period = d.strokePeriod;
        beam = d.beam * 0.5f;
        forward = 0f;
    }

    public void Apply(IBody body, float waterline, float dt, System.Func<Vector3, float> depthAt = null)
    {
        if (rowers <= 0 || (Mathf.Abs(port) < 0.01f && Mathf.Abs(starboard) < 0.01f))
        {
            Stroke = 0f;
            time = 0f;
            return;
        }
        time += dt;
        Stroke = time / period % 1f;
        // A stroke: the drive, then the recovery. Its average is 1.
        float surge = 1f + 0.85f * Mathf.Sin(Stroke * 2f * Mathf.PI);
        float perSide = push * rowers * 0.5f * surge;
        Side(body, -beam, port, perSide, waterline, depthAt);
        Side(body, beam, starboard, perSide, waterline, depthAt);
    }

    void Side(IBody body, float x, float effort, float perSide, float waterline, System.Func<Vector3, float> depthAt)
    {
        if (Mathf.Abs(effort) < 0.01f) return;
        Vector3 at = body.TransformPoint(new Vector3(x, waterline, forward));
        Vector3 ahead = Vector3.ProjectOnPlane(body.Forward, Vector3.up).normalized;
        float speed = Vector3.Dot(body.GetPointVelocity(at), ahead) * Mathf.Sign(effort);
        float grip = Mathf.Clamp01(1f - speed / strokeSpeed);
        if (depthAt != null && depthAt(at) < PoleReach) grip = Mathf.Max(grip, PoleBy * Mathf.Clamp01(1f - speed / PoleSpeed));
        body.AddForceAtPosition(ahead * (effort * perSide * grip), at);
    }
}

// The rudder (or a steering oar over the stern): a small foil in the water behind the hull. It only
// turns the boat when water flows past it, so a boat needs way on to steer; at a standstill you row.
public class Rudder
{
    const float WaterDensity = 1025f;
    public const float Most = 35f, TillerRate = 40f;

    public float set;

    public void Turn(float push, float dt) => set = Mathf.Clamp(set + Mathf.Clamp(push, -1f, 1f) * TillerRate * dt, -Most, Most);

    public float area, aft, low;

    /// <summary>The rudder's angle (degrees, + turns the bow to starboard).</summary>
    public float angle;

    public Rudder(BoatDesign d)
    {
        area = d.rudderArea;
        aft = -d.length * 0.5f;
        low = -d.depth * 0.8f;
    }

    public void Apply(IBody body, Vector3 water)
    {
        Vector3 at = body.TransformPoint(new Vector3(0f, low, aft));
        Vector3 flowWorld = water - body.GetPointVelocity(at);
        Vector3 flow = body.InverseTransformDirection(flowWorld);
        flow.y = 0f;
        float speed = flow.magnitude;
        if (speed < 0.05f || area <= 0f) return;
        // The blade's chord, turned by the rudder; the flow's angle to it, stalling past 25 degrees.
        // (Turning the bow to starboard: the blade's trailing edge goes to starboard, the water pushes the stern to port.)
        float rad = -angle * Mathf.Deg2Rad;
        Vector3 chord = new(Mathf.Sin(rad), 0f, Mathf.Cos(rad));
        Vector3 f = flow / speed;
        float alpha = Mathf.Asin(Mathf.Clamp(chord.x * f.z - chord.z * f.x, -1f, 1f)); // signed angle flow -> chord
        float cl = 2f * Mathf.PI * Mathf.Sin(alpha) * Mathf.Clamp01(1.6f - Mathf.Abs(alpha) * Mathf.Rad2Deg / 25f);
        Vector3 lift = new Vector3(f.z, 0f, -f.x) * (0.5f * WaterDensity * speed * speed * area * cl);
        Vector3 drag = f * (0.5f * WaterDensity * speed * speed * area * (0.02f + 0.6f * Mathf.Sin(alpha) * Mathf.Sin(alpha)));
        body.AddForceAtPosition(body.TransformDirection(lift + drag), at);
    }
}
