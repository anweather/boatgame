// A boat sailed from her helm (B359 the ship from her wheel; B369 the raft and the canoe from their tillers; B371 the sail place and the oar place): a hand on the wheel wants her sail with forward and back and her crew set and trim it; a hand at her oar place sets the stroke, her crew rowing it (the raft's player rowing it alone); her speed on a course so, steered by B270's helm, beside the plan's (ShipPlan.PlannedKnots).
using UnityEngine;

public static partial class QuickRun
{
    public sealed class WheelHand : ICrew
    {
        public Vector3 Place { get; set; }
        public bool HasTiller { get; set; } = true;
        public float Steer { get; set; }
        public float Throttle { get; set; }
        public float OarPort => 0f;
        public float OarStarboard => 0f;
        public bool Bailing => false;
        public float Anchoring => 0f;
        public float High => BoatWeight.CrewHigh;
    }

    public sealed class OarHand : ICrew
    {
        public Vector3 Place { get; set; }
        public bool HasTiller => false;
        public float Steer => 0f;
        public float Throttle => 0f;
        public float Stroke { get; set; }
        public float Turn { get; set; }
        public float OarPort => Mathf.Clamp(Stroke + Turn, -1f, 1f);
        public float OarStarboard => Mathf.Clamp(Stroke - Turn, -1f, 1f);
        public bool Bailing => false;
        public float Anchoring => 0f;
        public float High => BoatWeight.CrewHigh;
    }

    public const float WheelSettle = 600f, WheelMeasured = 300f, RowFoulWithin = 50f, RowFairPast = 60f;

    public static void Order(CoreBoat ship, WheelHand hand, SailOrder want)
    {
        ship.step.Orders.Want(WheelOrders.SetOf(want));
        ship.Tick(Dt);
    }

    public static bool OarsPulled(CoreBoat boat) => boat.step.CrewRowing || boat.crew.Exists(c => Mathf.Abs(c.OarPort) + Mathf.Abs(c.OarStarboard) > 0.01f);

    public static Vector3 OarPlace(BoatDesign d) => d.wheel ? ShipPlan.Helm + new Vector3(0f, 0f, 6f) : Vector3.zero;

    public static (float knots, bool rowing, float set, string line) ShipFromTheWheel(float off, float wind, SailOrder order, float settle = WheelSettle, float measured = WheelMeasured, float stroke = 0f)
    {
        var r = FromTheHelm(BoatDesign.Ship, ShipPlan.Helm, off, wind, order, settle, measured, stroke);
        string line = string.Format(Inv, "B359 the ship from her wheel, {0}, {1:0} degrees off a wind level {2:0.0}{8}: {3:0.00} knots over {4:0} s after {5:0} s, the sails set {6:0.00}, {7}",
            WheelOrders.Said(order), off, wind, r.knots, measured, settle, r.set, r.rowing ? "her crew rowing" : "not rowed", Stroked(stroke));
        return (r.knots, r.rowing, r.set, line);
    }

    public static (float knots, bool rowing, float set, string line) FromTheTiller(BoatDesign d, float off, float wind, SailOrder order, float settle = 120f, float measured = 120f, float stroke = 0f)
    {
        var r = FromTheHelm(d, new Vector3(0f, 0f, -d.length * 0.4f), off, wind, order, settle, measured, stroke);
        string line = string.Format(Inv, "B369 the {0} from her tiller, {1}, {2:0} degrees off a wind level {3:0.0}{9}: {4:0.00} knots over {5:0} s after {6:0} s, the sail set {7:0.00}, {8}",
            d.name, WheelOrders.Said(order), off, wind, r.knots, measured, settle, r.set, r.rowing ? d.crewedOars ? "her crew paddling" : "rowed by the player alone" : "not rowed", Stroked(stroke));
        return (r.knots, r.rowing, r.set, line);
    }

    static string Stroked(float stroke) => stroke != 0f ? string.Format(Inv, ", the stroke {0:0.0} set at her oar place", stroke) : "";

    static (float knots, bool rowing, float set) FromTheHelm(BoatDesign d, Vector3 helm, float off, float wind, SailOrder order, float settle, float measured, float stroke)
    {
        SwellSaid(out var w);
        w.windStrength = wind;
        w.gusts = 0f;
        w.windToward = new Vector2(0f, 1f);
        var sea = SeaOf(w);
        var want = Quaternion.Euler(0f, off, 0f) * new Vector3(0f, 0f, -1f);
        var boat = new CoreBoat(d, sea, Vector3.zero, Yaw(want));
        var hand = new WheelHand { Place = helm };
        boat.crew.Add(hand);
        if (stroke != 0f) boat.crew.Add(new OarHand { Place = OarPlace(d), Stroke = stroke });
        boat.LayOnSea();
        boat.time = TourClock;
        boat.wind = w.Wind;
        boat.step.SetAll(0f);
        Order(boat, hand, order);
        int steps = Mathf.RoundToInt((settle + measured) / Dt), settled = Mathf.RoundToInt(settle / Dt);
        Vector3 start = Vector3.zero;
        bool rowing = false;
        for (int i = 0; i < steps; i++)
        {
            var fwd = Vector3.ProjectOnPlane(boat.body.Forward, Vector3.up).normalized;
            boat.steer = Mathf.Clamp(Vector3.SignedAngle(fwd, want, Vector3.up) / 25f - boat.body.angularVelocity.y * Mathf.Rad2Deg / 40f, -1f, 1f);
            boat.bailing = boat.step.Bilge.Fill > 0.01f ? 2 : 0;
            boat.Tick(Dt);
            if (i == settled) start = boat.body.position;
            if (i >= settled) rowing |= OarsPulled(boat);
        }
        var moved = boat.body.position - start;
        moved.y = 0f;
        float knots = moved.magnitude / measured * 1.94384f, set = 0f;
        foreach (var s in boat.step.Sails) set = Mathf.Max(set, s.set);
        return (knots, rowing, set);
    }

    public static (float seconds, float least, bool rowed, string line) ShipTacks(float wind = 2f, float seconds = 300f, bool oarPlace = true)
    {
        SwellSaid(out var w);
        w.windStrength = wind;
        w.gusts = 0f;
        w.windToward = new Vector2(0f, 1f);
        var sea = SeaOf(w);
        var from = new Vector3(0f, 0f, -1f);
        var ship = new CoreBoat(BoatDesign.Ship, sea, Vector3.zero, Yaw(Quaternion.Euler(0f, 90f, 0f) * from));
        var hand = new WheelHand { Place = ShipPlan.Helm };
        ship.crew.Add(hand);
        var oars = new OarHand { Place = OarPlace(BoatDesign.Ship) };
        if (oarPlace) ship.crew.Add(oars);
        ship.LayOnSea();
        ship.time = TourClock;
        ship.wind = w.Wind;
        ship.step.SetAll(0f);
        Order(ship, hand, SailOrder.Full);
        float aim = 90f, least = float.MaxValue, reached = -1f;
        bool rowed = false;
        int steps = Mathf.RoundToInt((120f + seconds) / Dt);
        for (int i = 0; i < steps; i++)
        {
            float t = i * Dt - 120f;
            if (t >= 0f) aim = t < 20f ? 20f : -90f;
            var want = Quaternion.Euler(0f, aim, 0f) * from;
            var fwd = Vector3.ProjectOnPlane(ship.body.Forward, Vector3.up).normalized;
            ship.steer = Mathf.Clamp(Vector3.SignedAngle(fwd, want, Vector3.up) / 25f - ship.body.angularVelocity.y * Mathf.Rad2Deg / 40f, -1f, 1f);
            float offWind = Mathf.Abs(Vector3.SignedAngle(fwd, from, Vector3.up));
            oars.Stroke = t >= 0f && (offWind < RowFoulWithin || oars.Stroke > 0f && offWind < RowFairPast) ? 1f : 0f;
            ship.Tick(Dt);
            if (t < 0f) continue;
            rowed |= ship.step.CrewRowing;
            var v = ship.body.velocity;
            least = Mathf.Min(least, new Vector2(v.x, v.z).magnitude * 1.94384f);
            if (reached < 0f && t > 20f && Mathf.Abs(Vector3.SignedAngle(fwd, Quaternion.Euler(0f, -90f, 0f) * from, Vector3.up)) < 20f) reached = t;
        }
        string line = string.Format(Inv, "B359 the ship tacked from her wheel at full sail in a wind level {0:0.0}, from 90 degrees off it to -90{4}: {1}, the least {2:0.00} knots, {3}",
            wind, reached >= 0f ? string.Format(Inv, "within 20 degrees of the other reach in {0:0} s", reached) : string.Format(Inv, "not round in {0:0} s", seconds), least,
            rowed ? "her crew rowed through the wind on the oar place's stroke" : "never rowed",
            oarPlace ? ", a hand at her oar place setting a hard stroke while the wind is within 50 degrees of her bow" : ", nobody at her oar place");
        return (reached, least, rowed, line);
    }
}
