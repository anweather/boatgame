using UnityEngine;

// What a boat is: its hull's shape and weight, its oars and its sail. A boat's handling comes out of
// these through the water model (Hull) and the sail and oar models, not from tuned speeds, so a
// better material or a new part (docs/design/IDEAS.md, "Boats") changes a number here and the boat sails
// differently. The three presets are the paper prototypes' boats (docs/design/paper/boats.md). No motors:
// oars (or paddles) and sails only. (But for the motor canoe, which is the sailing test's own: a
// way to feel the sea at speed.)
[System.Serializable]
public class BoatDesign
{
    public string name = "Boat";

    [Header("Hull (m)")]
    public float length = 5f;
    public float beam = 0.8f;
    [Tooltip("From the gunwale down to the bottom of the hull (not counting the keel).")]
    public float depth = 0.45f;
    [Tooltip("How square the hull's section is: 2 round, higher flatter and boxier (a raft).")]
    public float sectionSquareness = 2.2f;
    [Tooltip("How sharp the ends are: 0 square (a raft), 1 and up pointed.")]
    public float endSharpness = 1.6f;
    [Tooltip("How much the gunwale rises at the ends.")]
    public float sheer = 0.1f;
    [Tooltip("A flat stern (a transom): the share of the stern's half-length its narrowing is cut short by; 0 pointed.")]
    public float transom;
    [Tooltip("A keel fin under the hull: how deep (m, 0 for none) and how much of the length it runs.")]
    public float keelDepth;
    public float keelLength = 0.7f;
    [Tooltip("Carved from one log (a dugout, a float): smooth and thick-walled, rather than planked.")]
    public bool carved;
    [Tooltip("A deck this far below the gunwale (m), walked on and drawn; 0 for none: the crew stand in the bottom.")]
    public float deckBelow;

    [Header("Weight")]
    [Tooltip("Hull, gear and crew (kg).")]
    public float mass = 250f;
    [Tooltip("The centre of mass above the hull's bottom (m): lower is steadier.")]
    public float centreOfMassHeight = 0.18f;

    [Header("Water in the hull")]
    [Tooltip("Water runs straight through (a raft of logs): it never fills, and never sinks.")]
    public bool awash;
    [Tooltip("Sheds the water it ships as fast as it comes (the test's motor canoe): it never fills.")]
    public bool shedsWater;
    [Tooltip("Water seeping in through the seams (litres a second): pitch seals them.")]
    public float leak;

    [Header("Oars")]
    [Tooltip("How much of the water's pressure drag the hull feels (Hull.slips): 1 as its shape has it.")]
    public float slips = 1f;
    [Tooltip("How much of it the hull feels moving across her line (sideways, and her ends in a turn), when that differs from slips; below 0: as slips.")]
    public float slipsAcross = -1f;
    [Tooltip("People rowing or paddling.")]
    public int rowers = 2;
    [Tooltip("Average push of one rower (N) at a standstill.")]
    public float pushPerRower = 140f;
    [Tooltip("Above this speed a stroke can't push the water any faster (m/s).")]
    public float strokeSpeed = 3.2f;
    [Tooltip("Seconds per stroke.")]
    public float strokePeriod = 1.6f;
    [Tooltip("Oars pulled through the water by their blades (Oars.ApplyBlades): each blade's middle in the hull's frame at still water; none: the crew's push (rowers).")]
    public Vector3[] oarBlades = new Vector3[0];
    [Tooltip("Each blade's area (m^2) and height (m).")]
    public float bladeArea = 0.2f, bladeHigh = 0.5f;
    [Tooltip("The power her rowing station puts through every oar in the drive, her whole complement manned (W).")]
    public float placePower;
    [Tooltip("The way her oars always make (knots) into any wind from fresh to a gale, rowed ahead by her crew (Oars.HoldFloor, B354); 0: none.")]
    public float oarsFloor;
    [Tooltip("Her oars are manned by her crew (B349, B354): one player rows with her whole complement and a second takes a crew place, adding nothing; else each player's hands add to the oars' effort (the raft).")]
    public bool crewedOars;

    [Header("Motor (the sailing test's own)")]
    [Tooltip("The motor's push at a standstill (N); 0 for none.")]
    public float motorPush;
    [Tooltip("The speed at which its push has fallen to nothing (m/s).")]
    public float motorSpeed = 12f;
    [Tooltip("The most the wave-making drag grows to, as a share of the boat's weight: past its hull speed a fast boat climbs onto its bow wave and planes. 0: no limit (a hull that can't).")]
    public float planingDrag;
    [Tooltip("Her waterline's length (m) where the plan gives it; 0: from her length.")]
    public float waterline;
    [Tooltip("The wave-making drag at her hull speed (a Froude number of 0.4) as a share of her weight, rising steeply past it and never capped: a displacement hull that cannot climb onto its bow wave. 0: none.")]
    public float speedWall;
    [Tooltip("A many-masted boat's sails lean her (0: they push only along her line; 1: across her as a real sail, at the sail's height and her middle).")]
    public float sailLean;
    [Tooltip("Ports in her side, each at its sill in the hull's frame: open and under the sea they let water in.")]
    public Vector3[] ports = new Vector3[0];
    [Tooltip("Each port's opening (m^2), and how much of an open port's flow comes in (1 all, 0 none).")]
    public float portArea, portLeak = 1f;
    [Tooltip("The ports' lids shut themselves when the sea comes near a sill and open again in an easier sea; off, they stay as a player leaves them.")]
    public bool portsShutThemselves = true;
    public float WaterlineLength => waterline > 0f ? waterline : length * (endSharpness > 0f ? 0.9f : 1f);

    [Header("Steering")]
    [Tooltip("The rudder or steering oar's area under water (m^2).")]
    public float rudderArea = 0.12f;
    [Tooltip("The sea anchor's cone (m^2): bent on the anchor's line for deep water (B287); 0 for none.")]
    public float seaAnchorArea;
    [Tooltip("What the wind finds of her above the water from abeam, hull and rigging (m^2, drag coefficient 1; B287, B307): it pushes her downwind as far as her sails are down, since a set sail's push was tuned to the plan's speeds with it in. From ahead or astern it finds windageAhead.")]
    public float windage;
    [Tooltip("What the wind finds of her from ahead or astern (m^2, B307); 0 for the same as from abeam.")]
    public float windageAhead;
    public float WindageAhead => windageAhead > 0f ? windageAhead : windage;

    public const float AnchorPostShare = 0.38f, AnchorPostShareAwash = 0.45f;
    public float AnchorPostForward => length * (awash ? AnchorPostShareAwash : AnchorPostShare);
    [Tooltip("What one hand at her pump lifts a stroke (m^3); 0 for no pump (B307).")]
    public float pumpStroke;
    [Tooltip("The strips of the hull's lateral plane felt as a low wing (Fin): her underwater side and keel; none on a boat whose faces alone hold her.")]
    public Fin[] fins = new Fin[0];

    [Header("Sail")]
    [Tooltip("Sail area (m^2); 0 for none.")]
    public float sailArea = 3f;
    [Tooltip("The sail's centre above the gunwale (m).")]
    public float sailHeight = 1.6f;
    [Tooltip("The mast's place along the hull, from the middle (m, + forward).")]
    public float mastForward = 0.4f;
    [Tooltip("A square sail can't be trimmed as close to the centreline as a fore-and-aft one, so it can't point as high.")]
    public bool squareSail;
    public bool levels;
    public bool wheel;
    public bool summedInWater;
    [Tooltip("The most bending the mast takes at its foot (N m); 0 for a spar sized to its sail: it holds a reefed sail in a gale, or a full one running before it, but not a full one across the wind.")]
    public float mastStrength;
    [Tooltip("Masts in a line along the hull, the sail's area shared among them; the first at mastForward, the others this far fore and aft of it (m).")]
    public int masts = 1;
    public float mastSpread;

    /// <summary>The sail's push acts this high above the mast's foot (m).</summary>
    public float MastArm => sailHeight + depth * 0.5f;
    public const float TurnDamping = 0.005f;

    public const float MostSpin = 7f;
    public const float Damping = 0.01f, DampedUpTo = ShipPlan.MassOf247;
    public float LinearDamping => Damping * Mathf.Min(1f, DampedUpTo / Mathf.Max(mass, 1f));
    public float MastStrength => mastStrength > 0f ? mastStrength : sailArea * MastArm * (squareSail ? 1.15f : 1.3f) * 230f;

    public const float WovenSailShare = 1.5f, WovenMastHoldsWind = 36f;
    public float SailAreaOf(SailCloth cloth) => cloth == SailCloth.Woven ? sailArea * WovenSailShare : sailArea;
    public float MastStrengthUnder(SailCloth cloth) => cloth == SailCloth.Woven
        ? SailAreaOf(cloth) * MastArm * (squareSail ? 1.15f : 1.3f) * 0.5f * 1.225f * WovenMastHoldsWind * WovenMastHoldsWind
        : MastStrength;

    // A raft of logs: square, flat, heavy, can't sink, slides sideways, a small square sail. Draws little.
    public static BoatDesign Raft => Finned(new()
    {
        name = "Log raft",
        length = 4f, beam = 2.4f, depth = 0.4f,
        sectionSquareness = 10f, endSharpness = 0f, sheer = 0f, keelDepth = 0f,
        mass = 820f, centreOfMassHeight = 0.2f, awash = true,
        // (Easier through the water and harder pulled than a real raft of logs, which would take an hour
        // to make a mile: the first boat of the game has to get somewhere. The user, 2026-11-15: "getting
        // the raft away from the island is really hard", "leaving the village was hard too".) Quicker
        // again for a first crossing of six minutes (B22): about 1.5 m/s under sail off the wreck beach,
        // the oars a little slower than that in a fair wind.
        slips = 0.1f,
        rowers = 2, pushPerRower = 150f, strokeSpeed = 2.6f, strokePeriod = 2.2f, oarsFloor = 1.5f,
        rudderArea = 0.4f, windage = 1.5f,
        sailArea = 12f, sailHeight = 1.9f, mastForward = 1.4f, squareSail = true,
    });

    // A dugout canoe: long, narrow, round: fast and light, tippy, paddles well; a little sail. Carved from
    // one log, so its sides run full most of its length and round into ends that sweep up.
    public static BoatDesign Canoe => Finned(new()
    {
        name = "Dugout canoe",
        length = 5.5f, beam = 0.8f, depth = 0.42f, carved = true,
        sectionSquareness = 2.2f, endSharpness = 1.1f, sheer = 0.2f, keelDepth = 0.06f, keelLength = 0.8f,
        // The crew sit low in the bottom: the centre of mass is low, and it still heels hard under sail.
        mass = 260f, centreOfMassHeight = 0.12f,
        rowers = 2, pushPerRower = 130f, strokeSpeed = 3.4f, strokePeriod = 1.3f, oarsFloor = 2.5f, crewedOars = true,
        rudderArea = 0.08f, seaAnchorArea = 0.5f, windage = 0.8f,
        sailArea = 2.0f, sailHeight = 1.2f, mastForward = 0.9f, squareSail = false,
    });

    // The sailing test's motor canoe: the dugout with an outboard and no sail, a little wider and
    // heavier so it stays upright at speed, and it sheds the water it ships (at full speed into a
    // fresh breeze's waves an open canoe fills in half a minute). Not one of the game's boats.
    public static BoatDesign MotorCanoe => Finned(new()
    {
        name = "Motor canoe",
        length = 5.5f, beam = 1.15f, depth = 0.5f, carved = true,
        sectionSquareness = 3f, endSharpness = 1.1f, sheer = 0.2f, keelDepth = 0.06f, keelLength = 0.8f,
        mass = 320f, centreOfMassHeight = 0.12f,
        rowers = 2, pushPerRower = 130f, strokeSpeed = 3.4f, strokePeriod = 1.3f,
        rudderArea = 0.08f,
        sailArea = 0f,
        motorPush = 2600f, motorSpeed = 16f, planingDrag = 0.12f, shedsWater = true,
    });

    // An outrigger's float: a small log, pointed at both ends, lashed out to one side of a canoe with two
    // booms (Boat.Lash, D9). Solid, so it never fills. Pressed under, it holds the canoe up; lifted, its
    // weight holds the canoe down: either way the canoe can't roll over toward it or away from it.
    public static BoatDesign Float => new()
    {
        name = "Outrigger float",
        length = 3.6f, beam = 0.26f, depth = 0.26f, carved = true,
        sectionSquareness = 2f, endSharpness = 1.2f, sheer = 0.06f, keelDepth = 0f,
        mass = 30f, centreOfMassHeight = 0.13f, awash = true,
        rowers = 0, rudderArea = 0f, sailArea = 0f,
    };

    // A clinker longship: big, seaworthy, a deep keel and a big square sail, many oars. Draws a metre:
    // it can't cross the shallows the canoe can.
    public static BoatDesign Longship => Finned(new()
    {
        name = "Longship",
        length = 14f, beam = 3.2f, depth = 1.05f,
        sectionSquareness = 2.4f, endSharpness = 1.4f, sheer = 0.5f, keelDepth = 0.4f, keelLength = 0.8f,
        mass = 6500f, centreOfMassHeight = 0.42f,
        rowers = 12, pushPerRower = 140f, strokeSpeed = 3.6f, strokePeriod = 2.0f,
        rudderArea = 0.6f, seaAnchorArea = 1.5f, windage = 10f,
        sailArea = 45f, sailHeight = 4.5f, mastForward = 0.5f, squareSail = true,
    });

    public const float RudderAspect = 2f;

    public static BoatDesign Finned(BoatDesign d)
    {
        var (verts, tris) = HullPlan.Shell(d);
        var water = new HullWater();
        water.Load(verts.ToArray(), tris.ToArray(), d.length);
        d.fins = Fin.LateralPlane(d, -water.Afloat(d.mass), Mathf.Clamp(Mathf.RoundToInt(d.length / 2f), 3, ShipPlan.PlaneStrips));
        return d;
    }

    public static BoatDesign Ship => ShipPlan.Lined(new()
    {
        name = "Ship",
        slips = 0.1f,
        wheel = true,
        rowers = 4, pushPerRower = 160f, strokeSpeed = 3.6f, strokePeriod = 2.2f, oarsFloor = 2f, crewedOars = true,
        squareSail = true,
    });
}
