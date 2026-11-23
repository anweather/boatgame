namespace Sea
{
    // The rules as data (rules/sea.json, rules/boats.json). Plain public fields so any
    // JSON reader can fill them: System.Text.Json in core/, Newtonsoft or JsonUtility in Unity.
    // Units are SI: metres, seconds, kilograms, newtons. Angles in the files are degrees.

    /// <summary>rules/sea.json: the water, the air and the sea at each wind strength.</summary>
    public sealed class SeaRules
    {
        public double gravity = 9.81;
        public double waterDensity = 1025;
        public double airDensity = 1.225;
        /// <summary>Sea water's kinematic viscosity (m²/s), for skin friction.</summary>
        public double viscosity = 1.19e-6;
        public StrengthRules[] strengths;
        public HydroRules hydro = new HydroRules();
        public BilgeRules bilge = new BilgeRules();
        public ContactRules contact = new ContactRules();
        public BreakingRules breaking = new BreakingRules();
    }

    /// <summary>
    /// Breaking crests: where the waves bunch the surface (its Jacobian) below
    /// <c>jacobian</c>, the crest tumbles, and water comes over a gunwale within
    /// <c>reach</c> of it on the side the sea comes from.
    /// </summary>
    public sealed class BreakingRules
    {
        public double jacobian = 0.5;
        /// <summary>Water over the gunwale in the worst of a breaker (m³/s per metre of gunwale).</summary>
        public double inflow = 0.05;
        /// <summary>How far above the crest a gunwale still takes the breaker's water (m); also how deep the surge reaches.</summary>
        public double reach = 0.4;
        /// <summary>How fast the breaking water surges, as a fraction of the crest's speed at full breaking.</summary>
        public double surge = 0.6;
    }

    /// <summary>One wind strength (0 calm to 4 gale): its wind speed and its waves.</summary>
    public sealed class StrengthRules
    {
        public string name;
        /// <summary>Wind speed (m/s).</summary>
        public double wind;
        /// <summary>How much the crests crowd together (scales every wave's steepness): past about 1 they start to break.</summary>
        public double choppiness = 1;
        public WaveRules[] waves;
    }

    /// <summary>One Gerstner wave.</summary>
    public sealed class WaveRules
    {
        /// <summary>Crest to crest (m). Its speed follows from deep-water dispersion.</summary>
        public double length;
        /// <summary>Trough to crest (m).</summary>
        public double height;
        /// <summary>Its direction, in degrees off the way the wind blows.</summary>
        public double angle;
        /// <summary>0 to 1: how sharp its crests are (Gerstner Q). The waves' sum stays under 1, so no loops.</summary>
        public double steepness = 0.5;
        /// <summary>Its phase in degrees; when left out, a fixed golden-ratio spread (no chance, D2).</summary>
        public double? phase;
    }

    /// <summary>How water pushes on a hull (the per-triangle model, docs/design/water-and-boats.md).</summary>
    public sealed class HydroRules
    {
        /// <summary>Pressure drag on faces moving into the water: rho * A * quadratic * v² * cos^falloff.</summary>
        public DragRules pressure = new DragRules { quadratic = 0.03, falloff = 1.5 };
        /// <summary>Suction on faces moving away from the water.</summary>
        public DragRules suction = new DragRules { quadratic = 0.015, falloff = 1.5 };
        /// <summary>Linear damping of motion square to a face (m/s): stands in for the waves a moving hull makes.</summary>
        public double normalDamping = 0.5;
        /// <summary>
        /// Eddy-making as a hull rolls and pitches: rho * A * c * |vr| vr on each face, for the
        /// part of its motion square to the face that comes from turning (vr), not from going
        /// ahead. The water shed off the bilges and keel is what stops a hull rolling for ever.
        /// </summary>
        public double rollDamping = 0.5;
        /// <summary>Drag coefficient of the hull above the water, in the wind.</summary>
        public double windage = 1.0;
        /// <summary>The waves a hull makes: its top speed, set by its length.</summary>
        public WaveMakingRules waveMaking = new WaveMakingRules();
    }

    /// <summary>
    /// Wave-making resistance: R = coefficient * weight * (Fr / hullSpeed)^power, with the
    /// Froude number Fr = v / sqrt(g L). It climbs steeply near the hull speed (Fr about 0.4),
    /// so a longer hull is a faster one, as in real displacement boats.
    /// </summary>
    public sealed class WaveMakingRules
    {
        public double coefficient = 0.02;
        public double hullSpeed = 0.4;
        public double power = 6;
    }

    public sealed class DragRules
    {
        public double quadratic;
        public double falloff = 1;
    }

    /// <summary>Water getting into and out of a hull.</summary>
    public sealed class BilgeRules
    {
        /// <summary>Weir flow over a gunwale: Q = weir * b * h^1.5 (m³/s).</summary>
        public double weir = 1.7;
        /// <summary>Flow through a hole: Q = orifice * A * sqrt(2 g h).</summary>
        public double orifice = 0.6;
        /// <summary>How quickly water in the hull settles when it sloshes (damping ratio).</summary>
        public double sloshDamping = 0.25;
    }

    /// <summary>Hulls touching the seabed.</summary>
    public sealed class ContactRules
    {
        /// <summary>Stiffness per touching vertex, as a multiple of the boat's weight per metre.</summary>
        public double stiffness = 20;
        public double damping = 4;
        public double friction = 0.5;
    }

    /// <summary>rules/boats.json.</summary>
    public sealed class BoatsRules
    {
        public CrewRules crew = new CrewRules();
        public BoatRules[] boats;
    }

    /// <summary>What one crew member weighs and can do.</summary>
    public sealed class CrewRules
    {
        public double mass = 80;
        /// <summary>Water one bailer moves (m³/s).</summary>
        public double bailRate = 0.0015;
        /// <summary>Steady thrust of one paddler or rower (N).</summary>
        public double paddleForce = 110;
        /// <summary>How far one crew member can lean or move out to windward (m).</summary>
        public double lean = 0.4;
    }

    public sealed class BoatRules
    {
        public string id;
        public string name;
        /// <summary>The parts that float: hulls and boxes, in boat coordinates.</summary>
        public PieceRules[] pieces;
        /// <summary>Foils: keels, rudders, steering oars, leeboards.</summary>
        public FoilRules[] foils;
        /// <summary>Fixed weights: ballast, mast, cargo.</summary>
        public MassRules[] masses;
        public SailRules sail;
        public PaddleRules paddles;
        /// <summary>A sea anchor, if the boat carries one.</summary>
        public DrogueRules drogue;
        /// <summary>Where crew sit, first come first seated.</summary>
        public double[][] seats;
        public int crewMin = 1;
        public int crewMax = 1;
        /// <summary>The impact speed (m/s) against the seabed above which the hull is holed.</summary>
        public double impactSpeed = 1.5;
        /// <summary>The area (m²) of a hole made at just over the impact speed.</summary>
        public double holeArea = 0.003;
        /// <summary>Holes the hull can take before it breaks up.</summary>
        public int hull = 2;
    }

    public sealed class PieceRules
    {
        /// <summary>"hull" (lofted: sections and taper) or "box".</summary>
        public string kind = "hull";
        public double length, beam, depth;
        /// <summary>Section shape: 1 a V, 2 round, higher boxier (a superellipse's exponent).</summary>
        public double fullness = 2;
        /// <summary>Plan shape: how the beam narrows to the ends; 2 an ellipse, higher fuller.</summary>
        public double taper = 2;
        /// <summary>How far the keel rises at the ends, as a fraction of the depth.</summary>
        public double rocker;
        /// <summary>How far the gunwale rises at the ends (m).</summary>
        public double sheer;
        public double mass;
        /// <summary>The fraction of its volume that's open hold, which water can fill (0 for solid logs).</summary>
        public double hold;
        /// <summary>Where its midship gunwale (hull) or its centre (box) is.</summary>
        public double[] at;
    }

    public sealed class FoilRules
    {
        public string name;
        /// <summary>Its centre of pressure.</summary>
        public double[] at;
        /// <summary>The way along its span (down for a keel).</summary>
        public double[] span = { 0, -1, 0 };
        /// <summary>The way along its chord, leading edge first (forward for a keel).</summary>
        public double[] chord = { 1, 0, 0 };
        public double area;
        public double aspect = 2;
        /// <summary>Stall angle (degrees).</summary>
        public double stall = 15;
        /// <summary>True when the rudder control turns it.</summary>
        public bool steers;
        /// <summary>How far it turns each way (degrees).</summary>
        public double maxAngle = 35;
    }

    public sealed class MassRules
    {
        public string name;
        public double mass;
        public double[] at;
    }

    public sealed class SailRules
    {
        public string kind;
        public double area;
        /// <summary>The mast's foot.</summary>
        public double[] mast;
        /// <summary>Height of the sail's centre of effort above the mast's foot.</summary>
        public double height;
        public double liftMax = 1.0;
        public double dragMin = 0.2;
        /// <summary>Extra drag when the sail stands square to the wind.</summary>
        public double dragSquare = 1.0;
        /// <summary>How far it swings off the centreline each way (degrees): 90 is square across the boat.</summary>
        public double swing = 80;
        /// <summary>How close to the centreline it can be hauled (degrees): a square sail's yard only braces so far.</summary>
        public double closest;
        /// <summary>The force (N) the mast and rigging take before they fail.</summary>
        public double strength = 5000;
    }

    /// <summary>
    /// A sea anchor (drogue): a drag cone streamed on a line from the bow. It barely moves in the
    /// water, so as the wind drives the boat back the line holds the bow into the sea.
    /// </summary>
    public sealed class DrogueRules
    {
        /// <summary>Its mouth's area (m²).</summary>
        public double area = 1;
        public double drag = 1.3;
        /// <summary>Where its line is made fast: the bow.</summary>
        public double[] at;
    }

    public sealed class PaddleRules
    {
        /// <summary>How far down a paddle or oar reaches below the gunwale (m).</summary>
        public double reach = 0.8;
        /// <summary>Crew who don't paddle: one steers.</summary>
        public int reserved = 1;
        /// <summary>Thrust per paddler as a fraction of the crew's (oars give more).</summary>
        public double force = 1;
    }
}
