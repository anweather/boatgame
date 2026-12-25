using System.Collections.Generic;
using UnityEngine;

// What the ship is to the sea, worked out from her plan (ShipPlan): her sails' area and its middle, her weight part by part with stone enough along the bottom to make it up, where that weight sits, and the design BoatDesign.Ship sails by (Lined).
public static partial class ShipPlan
{
    public const int PlaneStrips = 14;
    public const float BallastLower = 0.6f, PortLeak = 1f, MastHolds = 1f;
    public const float SailLean = 0.55f, PortRise = 1.4f, SailCut = 0.96f;
    public const bool PortsShutThemselves = true;
    public const float SpeedWall = 0.2f;
    public const float SlipsAcross = 1f;
    public const float RudderArea = 2.4f, SeaAnchorArea = 14f, SeaAnchorLine = 70f, Windage = 120f, PumpStroke = 0.12f;
    public const float WindageAhead = Windage * Breadth / Length;

    public static float SailArea(Mast m)
    {
        var (courseHigh, course) = m.yards[0];
        var (topHigh, top) = m.yards[1];
        return course * (courseHigh - (MainDeck + SailFoot)) + (course + top) * 0.5f * (topHigh - courseHigh);
    }

    public static float SailCentre(Mast m)
    {
        var (courseHigh, course) = m.yards[0];
        var (topHigh, top) = m.yards[1];
        float foot = MainDeck + SailFoot, h = topHigh - courseHigh;
        float a1 = course * (courseHigh - foot), a2 = (course + top) * 0.5f * h;
        float y1 = (courseHigh + foot) * 0.5f, y2 = courseHigh + h * (course + 2f * top) / (3f * (course + top));
        return (a1 * y1 + a2 * y2) / (a1 + a2);
    }

    public static float SailAreaAll
    {
        get
        {
            float sum = 0f;
            foreach (var m in Masts) sum += SailArea(m);
            return sum;
        }
    }

    public static float SailHeight
    {
        get
        {
            float sum = 0f, moment = 0f;
            foreach (var m in Masts)
            {
                sum += SailArea(m);
                moment += SailArea(m) * SailCentre(m);
            }
            return moment / sum;
        }
    }

    static float Spar(float length, float diameter, float taper) => Wood * Mathf.PI * diameter * diameter * 0.25f * length * taper;

    static Part[] MakeWeights()
    {
        var list = new List<Part>
        {
            new Part("hull: planking, frames and keel", 46000f, -2.3f),
            new Part("the lower deck's floor and beams", 6000f, LowerDeck - 0.1f),
            new Part("the main deck and its beams", 13500f, MainDeck - 0.1f),
            new Part("bulwarks and rails", 2500f, MainDeck + 0.5f),
            new Part("the stern room, the cabin and the decks over them", 8000f, MainDeck + 1.6f),
            new Part("beds, doors, windows, the wheel", 1500f, MainDeck + 1f),
            new Part("rigging, rope ladders and the furled sails", 3000f, MainDeck + 9f),
            new Part("stores, water, anchors and their cable", 6000f, LowerDeck - 0.6f),
        };
        foreach (var m in Masts)
        {
            float length = m.truck - m.Foot;
            list.Add(new Part(m.name, Spar(length, m.diameter, 0.75f), m.Foot + length * 0.42f));
            foreach (var (high, l) in m.yards) list.Add(new Part($"the {m.name}'s yard at {high - MainDeck:0.0} m", Spar(l, m.diameter * 0.45f, 0.8f), high));
        }
        list.Add(new Part("the pole over the bow", Spar((BowspritTip - BowspritHeel).magnitude, BowspritDiameter, 0.8f), (BowspritHeel.y + BowspritTip.y) * 0.5f));
        list.Add(new Part("one of the crew, counted in the design", BoatWeight.CrewMass, MainDeck + BoatWeight.CrewHigh));
        float rest = 0f;
        foreach (var p in list) rest += p.mass;
        list.Add(new Part("ballast: stone along the bottom", Mass - rest, HullPlan.BottomAt(Lines, 0f) + 0.35f));
        return list.ToArray();
    }

    public static float CentreOfMass
    {
        get
        {
            float sum = 0f, moment = 0f;
            foreach (var p in Weights)
            {
                sum += p.mass;
                moment += p.mass * p.high;
            }
            return moment / sum;
        }
    }

    public static BoatDesign Lined(BoatDesign d)
    {
        d.length = Length;
        d.beam = Breadth;
        d.depth = Depth;
        d.sectionSquareness = Squareness;
        d.endSharpness = Ends;
        d.sheer = Sheer;
        d.transom = Transom;
        d.keelDepth = KeelDepth;
        d.keelLength = KeelLength;
        d.deckBelow = -MainDeck;
        d.levels = true;
        d.summedInWater = true;
        d.mass = Mass;
        d.centreOfMassHeight = CentreOfMass + Depth;
        d.sailArea = SailAreaAll * SailCut;
        d.sailHeight = SailHeight;
        d.masts = Masts.Length;
        d.mastForward = MastForward;
        d.mastSpread = MastSpread;
        d.planingDrag = WaveDragOf247 * MassOf247 / Mass;
        d.slipsAcross = SlipsAcross;
        d.rudderArea = RudderArea;
        d.seaAnchorArea = SeaAnchorArea;
        d.seaAnchorLine = SeaAnchorLine;
        d.windage = Windage;
        d.windageAhead = WindageAhead;
        d.pumpStroke = PumpStroke;
        d.centreOfMassHeight -= BallastLower;
        d.sailLean = SailLean;
        d.ports = new List<Vector3>(PortSills()).ToArray();
        d.portArea = PortHigh * PortWide;
        d.portLeak = PortLeak;
        d.portsShutThemselves = PortsShutThemselves;
        d.mastStrength = d.MastStrength * MastHolds;
        d.waterline = WaterlineOf(d);
        d.speedWall = SpeedWall;
        d.oarBlades = new List<Vector3>(OarBlades()).ToArray();
        d.bladeArea = BladeArea;
        d.bladeHigh = BladeHigh;
        d.placePower = PlacePower;
        d.fins = LateralPlane(d);
        return d;
    }

    public static IEnumerable<Vector3> PortSills()
    {
        foreach (var p in OarPorts()) yield return p + Vector3.down * PortHigh * 0.5f;
    }

    public static float WaterlineOf(BoatDesign d)
    {
        float aft = 0f, fore = 0f;
        for (float z = -d.length * 0.5f; z <= d.length * 0.5f; z += 0.05f)
            if (ShipPlan.Waterline > HullPlan.BottomAt(d, z))
            {
                if (aft == 0f) aft = z;
                fore = z;
            }
        return fore - aft;
    }

    public static float UnderAt(BoatDesign d, float z) => Fin.UnderAt(d, ShipPlan.Waterline, z);

    public static Fin[] LateralPlane(BoatDesign d) => Fin.LateralPlane(d, ShipPlan.Waterline, PlaneStrips);
}
