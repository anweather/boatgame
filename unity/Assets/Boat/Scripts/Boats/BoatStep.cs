using System.Collections.Generic;
using UnityEngine;

// A boat's physics step as plain C# (T15): the crew's hands on the tiller, the oars, the buckets and the anchor's line; the bilge, the oars, the rudder, the anchor (or the sea anchor bent on its line in its place, B287), the mooring line, the motor, the wind on her hull and rigging (her windage, B287) and the sail pushing its body in that order; how long it has flown and how hard it has landed; the mast's strain. Boat runs it in the game each physics step, and the core runs it on a plain body.
public sealed class BoatStep
{
    public readonly Sail Sail;
    public readonly Sail[] Sails;
    public readonly Oars Oars;
    public readonly Motor Motor;
    public readonly Anchor Anchor;
    public readonly SeaAnchor SeaAnchor;
    public bool ConeOnLine;
    public readonly Rudder Rudder;
    public readonly Bilge Bilge;
    public readonly RollWatch Watch = new RollWatch();
    public readonly List<ICrew> Crew;
    public readonly WheelOrders Orders = new WheelOrders();
    public readonly bool[] SailHeld;

    public IBody body;
    public bool MastBroken { get; private set; }

    public bool NeedsAMast => MastBroken || System.Array.Exists(Sails, s => s.Split);
    public float MastStrain { get; private set; }
    public float MastStrength;
    public float Flying { get; private set; }
    public float LongestFlight { get; private set; }
    public float TimeFlying { get; private set; }
    public float Slam { get; private set; }
    public float HardestSlam { get; private set; }

    public bool tied;
    public Vector3 post;
    public float tieLength;
    public Vector3 painterCleat;

    readonly HullWater hull;
    readonly System.Func<Vector3, float> seaHeightAt;
    readonly System.Func<Vector2, float> bedAt;
    readonly System.Func<Vector3, Vector3> windAt;
    readonly System.Func<Vector3, float> depthAt;
    float mastLoad;
    public System.Action<Vector3[], int, float[]> seaHeightsAt;
    FinsAtOnce finsAtOnce;
    Vector3[] portsAt;
    float[] portsSea;

    public BoatStep(BoatDesign d, float sailArea, HullWater hull, List<ICrew> crew, IBody body,
        System.Func<Vector3, float> seaHeightAt, System.Func<Vector2, float> bedAt, System.Func<Vector3, Vector3> windAt)
    {
        this.hull = hull;
        this.body = body;
        this.seaHeightAt = seaHeightAt;
        this.bedAt = bedAt;
        this.windAt = windAt;
        depthAt = at => seaHeightAt(at) - bedAt(new Vector2(at.x, at.z));
        Crew = crew;
        Bilge = new Bilge(d, hull);
        Sails = new Sail[Mathf.Max(1, d.masts)];
        for (int m = 0; m < Sails.Length; m++)
        {
            Sails[m] = new Sail(d);
            Sails[m].area = sailArea / Sails.Length;
            Sails[m].forward = d.mastForward + MastOffset(d, m);
            Sails[m].drivesAlong = d.masts > 1;
            Sails[m].lean = d.masts > 1 ? d.sailLean : 0f;
        }
        Sail = Sails[0];
        SailHeld = new bool[Sails.Length];
        MastStrength = d.MastStrength;
        Oars = new Oars(d);
        Motor = new Motor(d);
        Anchor = new Anchor();
        SeaAnchor = new SeaAnchor(d);
        Rudder = new Rudder(d);
    }

    public static void DampedInTheWater(IBody body, BoatDesign d, Vector3 water) => body.AddForce(body.Mass * d.LinearDamping * new Vector3(water.x, 0f, water.z));

    public static float WaterlineOf(BoatDesign d) => -d.depth * 0.5f;

    public static float MastOffset(BoatDesign d, int m) => m == 0 ? 0f : (m % 2 == 1 ? 1f : -1f) * ((m + 1) / 2) * d.mastSpread;

    public void TakeInAnchors()
    {
        Anchor.Stow();
        SeaAnchor.Stow();
        ConeOnLine = false;
    }

    public bool CrewBail(BoatDesign design) => design.crewedOars && !design.wheel && Orders.Given && Bilge.Fill > CrewBailsPast;

    public const float CrewBailsPast = 0.01f;

    public float CrewStroke { get; private set; }

    public bool CrewRowing => Mathf.Abs(CrewStroke) > 0.01f;

    public bool HearTheWheel(BoatDesign design, float dt)
    {
        float lever = 0f;
        foreach (var s in Crew)
            if (s.HasTiller)
            {
                lever = s.Throttle;
                break;
            }
        bool sail = Orders.Hear(lever, Sails, dt), oars = Orders.HearTheOars(WheelOrders.OrdersTheOars(design) && !tied ? lever : 0f, dt);
        return sail || oars;
    }

    public void SetAll(float set)
    {
        foreach (var s in Sails) s.set = set;
    }

    public void Fly(bool clear, float slam, float dt)
    {
        Flying = clear ? Flying + dt : 0f;
        if (clear) TimeFlying += dt;
        LongestFlight = Mathf.Max(LongestFlight, Flying);
        Slam = slam / (body.Mass * 9.81f);
        HardestSlam = Mathf.Max(HardestSlam, Slam);
    }

    public bool BendsOnTheCone(BoatDesign design, Vector3 cleat) => design.seaAnchorArea > 0f && depthAt(cleat) > Anchor.line;

    void BendOn(BoatDesign design, float anchoring)
    {
        if (anchoring <= 0.3f || Anchor.Out > 0f || SeaAnchor.Out > 0f) return;
        ConeOnLine = BendsOnTheCone(design, body.TransformPoint(Anchor.cleat));
    }

    struct Hands
    {
        public float tiller, lever, port, starboard, anchoring;
        public int buckets;
        public bool held, backs;
    }

    public bool Step(BoatDesign design, float row, float throttle, float steer, int bailing, bool manned, float dt)
    {
        var wind = windAt(body.Position);
        if (WheelOrders.SailsFrom(design)) Orders.Work(Sails, SailHeld, dt);
        var hands = HandsAtWork();
        bool blades = Oars.Bladed, wheelBacks = Orders.OarsBack && hands.held && Mathf.Abs(hands.port) + Mathf.Abs(hands.starboard) < 0.01f;
        if (wheelBacks) (hands.port, hands.starboard) = WheelOrders.Backed(hands.tiller);
        hands.backs = wheelBacks;
        SteerAndRow(design, hands, blades, row, steer, dt);

        Bilge.bailers = bailing + hands.buckets + (CrewBail(design) ? 1 : 0);
        Bilge.ported = Ports(design, dt);
        if (design.awash) DampedInTheWater(body, design, hull.SteadyFlow);
        Bilge.Step(body, hull, dt);
        Watch.Step(body, Bilge, dt);
        Oars.Swift(new Vector2(wind.x, wind.z).magnitude);
        if (blades && !PortsShut) Oars.ApplyBlades(body, dt, seaHeightAt, hull.WaterVelocity, seaHeightsAt);
        else Oars.Apply(body, WaterlineOf(design), dt, depthAt);
        Rudder.Apply(body, hull.WaterVelocity);
        if (design.fins != null)
        {
            if (seaHeightsAt != null) (finsAtOnce ??= new FinsAtOnce(design.fins)).Apply(body, hull.WaterVelocity, seaHeightsAt);
            else foreach (var f in design.fins) f.Apply(body, hull.WaterVelocity, seaHeightAt);
        }
        BendOn(design, hands.anchoring);
        if (ConeOnLine) SeaAnchor.Step(body, Mathf.Clamp(hands.anchoring, -1f, 1f), seaHeightAt, dt);
        else Anchor.Step(body, Mathf.Clamp(hands.anchoring, -1f, 1f), bedAt, dt);
        Moor();
        Motor.throttle = Mathf.Clamp(throttle + hands.lever, -1f, 1f);
        Motor.Apply(body, seaHeightAt, Rudder.angle);
        foreach (var s in Sails) s.Spilled = !manned || s.SheetParted;
        Windage(design, wind, manned);
        Oars.HoldFloor(body, WaterlineOf(design), hull.WaterVelocity, wind, dt);
        return MastGives(design, PushedBySails(wind, manned, dt), dt);
    }

    Hands HandsAtWork()
    {
        var hands = new Hands();
        foreach (var s in Crew)
        {
            hands.anchoring += s.Anchoring;
            if (s.HasTiller)
            {
                hands.held = true;
                hands.tiller += s.Steer;
                hands.lever = s.Throttle;
            }
            hands.port += s.OarPort;
            hands.starboard += s.OarStarboard;
            if (s.Bailing) hands.buckets++;
        }
        return hands;
    }

    int Pullers()
    {
        int pullers = 0;
        foreach (var s in Crew)
            if (Mathf.Abs(s.OarPort) + Mathf.Abs(s.OarStarboard) > 0.01f) pullers++;
        return pullers;
    }

    void SteerAndRow(BoatDesign design, in Hands hands, bool blades, float row, float steer, float dt)
    {
        float perSide = Mathf.Max(1f, design.rowers * 0.5f), helm = steer;
        if (blades || design.crewedOars)
        {
            int pullers = Pullers();
            bool rowing = Mathf.Abs(row) > 0.01f;
            Oars.manned = pullers > 0 || rowing || hands.backs;
            perSide = Mathf.Max(1, pullers);
            if (blades && !rowing) steer = 0f;
        }
        CrewStroke = 0f;
        float oarTurn = 0f;
        if (design.crewedOars)
        {
            CrewStroke = Mathf.Clamp((hands.port + hands.starboard) * 0.5f / perSide, -1f, 1f);
            oarTurn = Mathf.Clamp((hands.port - hands.starboard) * 0.5f / perSide, -1f, 1f);
        }

        if (hands.held) Rudder.Turn(hands.tiller, dt);
        else if (Mathf.Abs(oarTurn) > 0.01f) Rudder.Turn(oarTurn, dt);
        Rudder.angle = Mathf.MoveTowards(Rudder.angle, Mathf.Clamp(Rudder.set + helm * Rudder.Most, -Rudder.Most, Rudder.Most), 90f * dt);
        Oars.port = Mathf.Clamp(row + steer * 0.6f + hands.port / perSide, -1f, 1f);
        Oars.starboard = Mathf.Clamp(row - steer * 0.6f + hands.starboard / perSide, -1f, 1f);
        if (!blades && Mathf.Abs(row) < 0.01f && Mathf.Abs(steer) > 0.01f && body.Velocity.magnitude < 0.6f)
        {
            Oars.port = steer * 0.7f;
            Oars.starboard = -steer * 0.7f;
        }
        if ((blades && design.wheel || CrewRowing && design.crewedOars) && Oars.manned && !hands.backs)
            Oars.SteerBy(Rudder.angle / Rudder.Most, Mathf.Abs(Vector3.Dot(body.Velocity - hull.WaterVelocity, body.Forward)), !blades);
    }

    float PushedBySails(Vector3 wind, bool manned, float dt)
    {
        float pushed = 0f;
        foreach (var s in Sails)
        {
            s.Flaps = !manned;
            s.Apply(body, wind, dt);
            pushed = Mathf.Max(pushed, s.Carried.magnitude);
        }
        return pushed;
    }

    bool MastGives(BoatDesign design, float pushed, float dt)
    {
        float bending = MastBroken ? 0f : pushed * design.MastArm;
        mastLoad = Mathf.Lerp(mastLoad, bending, Mathf.Clamp01(dt / 0.4f));
        MastStrain = MastStrength > 0f ? mastLoad / MastStrength : 0f;
        return !MastBroken && MastStrain >= 1f;
    }

    public const float AirDensity = 1.225f;
    public Vector3 WindageForce { get; private set; }

    void Windage(BoatDesign d, Vector3 wind, bool manned)
    {
        float set = 0f;
        foreach (var s in Sails)
            if (manned && s.area > 0f) set = Mathf.Max(set, s.set);
        var apparent = wind - body.Velocity;
        apparent.y = 0f;
        var ahead = Vector3.ProjectOnPlane(body.Forward, Vector3.up);
        ahead = ahead.sqrMagnitude > 1e-6f ? ahead.normalized : Vector3.forward;
        var along = Vector3.Dot(apparent, ahead) * ahead;
        WindageForce = 0.5f * AirDensity * d.windage * (1f - set) * apparent.magnitude * apparent
            + 0.5f * AirDensity * (d.WindageAhead - d.windage) * (1f - set) * apparent.magnitude * along;
        if (d.windage > 0f) body.AddForceAtPosition(WindageForce, body.TransformPoint(Vector3.zero));
    }

    public const float PortsNear = 0f, PortsClear = 0.1f, PortsOpenAfter = 6f, PortFlow = 0.6f;

    public bool PortsShut;
    public float PortsInflow { get; private set; }
    public float PortsWater { get; private set; }
    float portsClearFor;

    float Ports(BoatDesign d, float dt)
    {
        PortsInflow = 0f;
        if (d.ports == null || d.ports.Length == 0) return 0f;
        float nearest = float.MinValue, flow = 0f, wide = Mathf.Sqrt(d.portArea);
        var outward = body.TransformDirection(Vector3.right);
        int n = d.ports.Length;
        if (portsAt == null || portsAt.Length != n)
        {
            portsAt = new Vector3[n];
            portsSea = new float[n];
        }
        for (int i = 0; i < n; i++) portsAt[i] = body.TransformPoint(d.ports[i]);
        if (seaHeightsAt != null) seaHeightsAt(portsAt, n, portsSea);
        else for (int i = 0; i < n; i++) portsSea[i] = seaHeightAt(portsAt[i]);
        for (int i = 0; i < n; i++)
        {
            var at = portsAt[i];
            float deep = portsSea[i] - at.y;
            nearest = Mathf.Max(nearest, deep);
            if (deep > 0f) flow += PortFlow * d.portArea * Mathf.Sqrt(2f * 9.81f * deep);
            if (hull.Breaking && deep > -hull.Reach)
                flow += hull.Inflow * wide * hull.BreakingAt(at) * Mathf.Pow(Bilge.Facing(d.ports[i].x < 0f ? -outward : outward, hull.CrestVelocity), hull.Square);
        }
        if (d.portsShutThemselves)
        {
            if (nearest > -PortsNear)
            {
                PortsShut = true;
                portsClearFor = 0f;
            }
            else if (PortsShut && nearest < -PortsClear)
            {
                portsClearFor += dt;
                if (portsClearFor >= PortsOpenAfter) PortsShut = false;
            }
            else portsClearFor = 0f;
        }
        if (PortsShut) return 0f;
        PortsInflow = flow * d.portLeak;
        PortsWater += PortsInflow * dt;
        return PortsInflow;
    }

    void Moor()
    {
        if (!tied) return;
        var at = body.TransformPoint(painterCleat);
        var to = post - at;
        float far = to.magnitude;
        if (far <= tieLength || far < 1e-3f) return;
        var along = to / far;
        float k = body.Mass * 6f, c = body.Mass * 3.5f;
        float pull = Mathf.Max(0f, k * (far - tieLength) - c * Vector3.Dot(body.GetPointVelocity(at), along));
        body.AddForceAtPosition(along * pull, at);
    }

    public void BreakMast()
    {
        MastBroken = true;
        foreach (var s in Sails) s.area = 0f;
        mastLoad = 0f;
    }

    public void StepMast(float area)
    {
        bool everyMast = MastBroken;
        MastBroken = false;
        foreach (var s in Sails)
        {
            if (!everyMast && !s.Split) continue;
            s.MendMast();
            s.area = area / Sails.Length * (1f - s.Burnt);
            s.set = 0f;
        }
        mastLoad = 0f;
    }
}
