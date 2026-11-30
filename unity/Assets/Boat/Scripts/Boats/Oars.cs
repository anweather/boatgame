using UnityEngine;

// The crew at the oars (or paddles): a push along the hull from each side, in strokes. Each side's
// push falls off with the boat's speed through the water (a blade can't push water faster than it
// moves), so rowing has a top speed of its own. Pulling one side and backing the other turns the boat
// on the spot. The stroke is a steady rhythm (no chance, D2): the push surges and eases each stroke.
// Where the bed is within an oar's reach the blade bears on it as a pole does, harder than on the water and
// with no water to slip through: a boat aground is shoved off (B187). The rudder's tiller stays where the hand leaves
// it (B191): a hand on it moves it while A or D is held, and letting go of it or of the keys leaves it set there.
// On the ship the wheel steers the oars while she is rowed slower than her rudder grips (B343): its turn holds, then
// backs, the oars on the side the bow turns toward, fading out as she gathers way; a rower's strength goes into the oars he works.
// Her rowing station commands every oar she has (B349): manned, all of them pull with the station's whole power, whoever sits there.
// Oars always make way (B354): rowed ahead into any wind from fresh to strong, the crew dig in and pull her up to her floor, never past it; past a strong wind it fades, and into a gale they make none; across and before a gale she rows and turns as she did before B354 (B357). The ship's crew dig in with her oar ports shut as with them open (B358).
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
        pushAlone = d.pushPerRower;
        push = pushAlone * Pulls;
        strokeAlone = d.strokeSpeed;
        strokeSpeed = strokeAlone * HullWater.Swiftness;
        period = d.strokePeriod;
        beam = d.beam * 0.5f;
        forward = 0f;
        blades = d.oarBlades ?? new Vector3[0];
        bladeArea = d.bladeArea;
        bladeHigh = d.bladeHigh;
        powerAlone = d.placePower;
        placePower = powerAlone * Powers;
        wet = new float[blades.Length];
        floor = d.oarsFloor * HullWater.Swiftness / Knots;
    }

    public const float Pulls = 2.8f, Powers = 5.6f;

    public const float Knots = 1.94384f, FloorMost = 1f, WayTime = 1f, DigTime = 2f;

    public float floor;
    float pushAlone, powerAlone, strokeAlone;

    public static float SwiftIn(float wind)
    {
        var speeds = SeaWeather.Speeds;
        return 1f - Mathf.Clamp01((wind - speeds[3]) / (speeds[4] - speeds[3]));
    }

    public void Swift(float wind)
    {
        float s = SwiftIn(wind);
        push = pushAlone * Mathf.Lerp(1f, Pulls, s);
        placePower = powerAlone * Mathf.Lerp(1f, Powers, s);
        strokeSpeed = strokeAlone * Mathf.Lerp(1f, HullWater.Swiftness, s);
    }
    public float Floored { get; private set; }
    public float Way { get; private set; }
    public float Dig { get; private set; }

    public static float FloorStrength(float wind)
    {
        var speeds = SeaWeather.Speeds;
        float rising = Mathf.Clamp01((wind - speeds[1]) / (speeds[2] - speeds[1]));
        float fading = 1f - Mathf.Clamp01((wind - speeds[3]) / (speeds[4] - speeds[3]));
        return rising * fading;
    }

    public float Ahead => Mathf.Clamp01((port + starboard) * 0.5f);

    public void HoldFloor(IBody body, float waterline, Vector3 water, Vector3 wind, float dt)
    {
        Floored = 0f;
        Vector3 ahead = Vector3.ProjectOnPlane(body.Forward, Vector3.up).normalized;
        Way += (Vector3.Dot(body.Velocity - water, ahead) - Way) * Mathf.Clamp01(dt / WayTime);
        bool rowed = Bladed ? manned : rowers > 0;
        float strength = FloorStrength(new Vector2(wind.x, wind.z).magnitude), want = floor * Mathf.Clamp01(Mathf.Max(port, starboard));
        if (!rowed || Ahead <= 0f || want <= 0f || strength <= 0f)
        {
            Dig = 0f;
            return;
        }
        float lacking = Mathf.Min(1f, (want - Way) / want);
        Dig = Mathf.Clamp01(Dig + (lacking > 0f ? lacking : -1f) * dt / DigTime);
        float pull = Mathf.Clamp01(Dig + lacking);
        if (pull <= 0f) return;
        Floored = strength * body.Mass * FloorMost * pull;
        float portPull = Mathf.Max(0f, port), starboardPull = Mathf.Max(0f, starboard), both = portPull + starboardPull;
        body.AddForceAtPosition(ahead * (Floored * portPull / both), body.TransformPoint(PullAt(-1f, waterline)));
        body.AddForceAtPosition(ahead * (Floored * starboardPull / both), body.TransformPoint(PullAt(1f, waterline)));
    }

    public Vector3 PullAt(float side, float waterline)
    {
        if (!Bladed) return new Vector3(side * beam, waterline, forward);
        Vector3 sum = Vector3.zero;
        int n = 0;
        foreach (var b in blades)
            if (Mathf.Sign(b.x) == side) { sum += b; n++; }
        return n > 0 ? sum / n : new Vector3(side * beam, waterline, forward);
    }

    public const float BladeDrag = 1.2f, Drive = 0.5f, WaterDensity = 1025f;

    public Vector3[] blades;
    public float bladeArea, bladeHigh, placePower;
    public bool manned;
    public bool Bladed => blades.Length > 0;
    public int Catches { get; private set; }
    public int Dips { get; private set; }
    public float Pull { get; private set; }

    public void Keep(float dt)
    {
        if (Mathf.Abs(port) < 0.01f && Mathf.Abs(starboard) < 0.01f)
        {
            Stroke = 0f;
            time = 0f;
            return;
        }
        time += dt;
        Stroke = time / period % 1f;
    }

    readonly float[] wet;
    bool caught;

    public void ApplyBlades(IBody body, float dt, System.Func<Vector3, float> seaHeightAt, Vector3 water)
    {
        Pull = 0f;
        if (!manned || (Mathf.Abs(port) < 0.01f && Mathf.Abs(starboard) < 0.01f))
        {
            Stroke = 0f;
            time = 0f;
            caught = false;
            return;
        }
        time += dt;
        Stroke = time / period % 1f;
        bool drive = Stroke < Drive;
        bool middle = Stroke >= Drive * 0.5f;
        Vector3 ahead = Vector3.ProjectOnPlane(body.Forward, Vector3.up).normalized;
        for (int i = 0; i < blades.Length; i++)
        {
            Vector3 at = body.TransformPoint(blades[i]);
            float deep = seaHeightAt(at) - at.y;
            wet[i] = Mathf.Clamp01(deep / bladeHigh + 0.5f);
        }
        if (drive && middle && !caught)
        {
            caught = true;
            foreach (var w in wet)
            {
                Catches++;
                if (w > 0.5f) Dips++;
            }
        }
        if (!drive)
        {
            caught = false;
            return;
        }
        SideBlades(body, -1f, port, ahead, water);
        SideBlades(body, 1f, starboard, ahead, water);
    }

    void SideBlades(IBody body, float side, float effort, Vector3 ahead, Vector3 water)
    {
        if (Mathf.Abs(effort) < 0.01f) return;
        float way = Mathf.Sign(effort), k = 0f, s = 0f;
        float plate = 0.5f * WaterDensity * BladeDrag * bladeArea;
        for (int i = 0; i < blades.Length; i++)
        {
            if (Mathf.Sign(blades[i].x) != side || wet[i] <= 0f) continue;
            Vector3 at = body.TransformPoint(blades[i]);
            k += plate * wet[i];
            s += plate * wet[i] * Vector3.Dot(body.GetPointVelocity(at) - water, ahead) * way;
        }
        if (k <= 0f) return;
        s /= k;
        float power = placePower * Strength(effort);
        float low = Mathf.Max(0f, s), high = low + 20f;
        for (int n = 0; n < 30; n++)
        {
            float u = (low + high) * 0.5f, rel = u - s;
            if (k * rel * Mathf.Abs(rel) * u > power) high = u;
            else low = u;
        }
        float sweep = (low + high) * 0.5f;
        for (int i = 0; i < blades.Length; i++)
        {
            if (Mathf.Sign(blades[i].x) != side || wet[i] <= 0f) continue;
            Vector3 at = body.TransformPoint(blades[i]);
            float rel = sweep - Vector3.Dot(body.GetPointVelocity(at) - water, ahead) * way;
            float f = plate * wet[i] * rel * Mathf.Abs(rel);
            Pull += f;
            body.AddForceAtPosition(ahead * (way * f), at);
        }
    }

    public float Strength(float effort)
    {
        float both = Mathf.Abs(port) + Mathf.Abs(starboard);
        return both > 0f ? Mathf.Abs(effort) / both * Mathf.Max(Mathf.Abs(port), Mathf.Abs(starboard)) : 0f;
    }

    public const float RudderGrips = 2f;

    public static float WheelShare(float speed) => 1f - Mathf.Clamp01(speed * speed / (RudderGrips * RudderGrips));

    public void SteerBy(float wheel, float speed, bool atAnySpeed = false)
    {
        float most = Mathf.Max(Mathf.Abs(port), Mathf.Abs(starboard));
        float ease = 2f * Mathf.Clamp(Mathf.Abs(wheel), 0f, 1f) * (atAnySpeed ? 1f : WheelShare(speed)) * most;
        if (wheel > 0f && Mathf.Abs(starboard) > 0.01f) starboard = Mathf.Clamp(starboard - ease, -most, most);
        if (wheel < 0f && Mathf.Abs(port) > 0.01f) port = Mathf.Clamp(port - ease, -most, most);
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
    public const float Most = 35f, TillerRate = 40f, WheelRate = 14f, Profile = 0.01f;

    public float set;

    public float rate = TillerRate;

    public void Turn(float push, float dt) => set = Mathf.Clamp(set + Mathf.Clamp(push, -1f, 1f) * rate * dt, -Most, Most);

    public float area, aft, low, slope, aspect;

    /// <summary>The rudder's angle (degrees, + turns the bow to starboard).</summary>
    public float angle;

    public Rudder(BoatDesign d)
    {
        area = d.rudderArea;
        rate = d.wheel ? WheelRate : TillerRate;
        aft = -d.length * 0.5f;
        low = -d.depth * 0.8f;
        float span = Mathf.Sqrt(Mathf.Max(area, 0f) * BoatDesign.RudderAspect), chord = span / BoatDesign.RudderAspect;
        slope = Fin.SlopeOf(span, chord);
        aspect = Fin.AspectOf(span, chord);
    }

    public void Apply(IBody body, Vector3 water)
    {
        Vector3 at = body.TransformPoint(new Vector3(0f, low, aft));
        Vector3 flowWorld = water - body.GetPointVelocity(at);
        Vector3 flow = body.InverseTransformDirection(flowWorld);
        flow.y = 0f;
        float speed = flow.magnitude;
        if (speed < 0.05f || area <= 0f) return;
        float rad = -angle * Mathf.Deg2Rad;
        Vector3 chord = new(Mathf.Sin(rad), 0f, Mathf.Cos(rad));
        Vector3 f = flow / speed;
        float alpha = Mathf.Asin(Mathf.Clamp(chord.x * f.z - chord.z * f.x, -1f, 1f));
        float q = 0.5f * WaterDensity * speed * speed * area;
        float cl = Fin.LiftOf(slope, alpha);
        Vector3 lift = new Vector3(f.z, 0f, -f.x) * (q * cl);
        Vector3 drag = f * (q * (Profile + Fin.DragOf(cl, aspect, alpha)));
        body.AddForceAtPosition(body.TransformDirection(lift + drag), at);
    }
}
