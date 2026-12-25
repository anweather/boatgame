// Sailing's quick run without Unity (T16): on the core's open sea and the core's raft (CoreBoat), the first trip from the wreck to the village in the starting wind with the first trip's gust, steered as the scripted run's helm steers (Play/Probe, Play/TourRunner); a calm's coasting (B87, tools/measure/sea/glass.mjs); the swell's roll and pitch against heading and the raft's way in it (H02, B112, tools/measure/sea/swell.mjs). The ship left to herself (B269): her heading's drift with the helm centred under each set of sails and lying still in a swell, and her turn with the helm hard over. No land, no dock, no players' feet: the raft alone on the waves.
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

public static partial class QuickRun
{
    public const int Seed = 1;
    public const double TourClock = 31.0;
    const float Dt = CoreBody.PhysicsStep;
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    sealed class Hand : ICrew
    {
        public Vector3 Place { get; set; }
        public bool HasTiller { get; set; }
        public float Steer { get; set; }
        public float Throttle => 0f;
        public float OarPort => 0f;
        public float OarStarboard => 0f;
        public bool Bailing => false;
        public float Anchoring { get; set; }
        public float High { get; set; } = BoatWeight.CrewHigh;
    }

    public sealed class Trip
    {
        public bool arrived;
        public float time, went, wayMeant, tilt, low, high, signFrom = -1f, struckFrom = -1f, brokeFrom = -1f, mostStrain;
        public double brokeInto = double.NaN, rowedFor = double.NaN;
        public string line;
    }

    public sealed class Coast
    {
        public readonly List<float> madeGood = new List<float>(), speed = new List<float>(), wind = new List<float>();
        public string line;
    }

    public sealed class Feel
    {
        public string name;
        public float rollRms, rollMost, pitchRms, pitchMost, waterBefore, waterMost, overAt = -1f;
    }

    public sealed class Way
    {
        public string name;
        public float down, across, heading;
    }

    static float Yaw(Vector3 way) => Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg;

    static CoreBoat Raft(OpenSea sea, Vector3 at, float yaw, out Hand hand)
    {
        var d = BoatDesign.Raft;
        var boat = new CoreBoat(d, sea, at, yaw);
        hand = new Hand { Place = new Vector3(0f, 0f, -d.length * 0.5f + Mathf.Min(1.2f, d.length * 0.2f)), HasTiller = true };
        boat.crew.Add(hand);
        boat.Weigh();
        return boat;
    }

    static SeaWeather Swell(double world)
    {
        var pace = PaceSettings.Default;
        return SeaWaves.WithFarSwell(default, Seed, pace.Weather(world), pace[Storms.SwellStrength]);
    }

    static OpenSea SeaOf(SeaWeather w)
    {
        var waves = new SeaWaves();
        waves.Build(Seed, w);
        return new OpenSea(waves) { strength = w.windStrength };
    }

    static float Tipped(CoreBody b)
    {
        var down = b.InverseTransformDirection(Vector3.down);
        return down.y > 0f ? 180f : Mathf.Asin(Mathf.Clamp01(new Vector2(down.x, down.z).magnitude)) * Mathf.Rad2Deg;
    }

    static float Flat(Vector3 a, Vector3 b) => new Vector2(a.x - b.x, a.z - b.z).magnitude;

    public static SeaWeather FirstTripWind(double world, double strikes)
    {
        var weather = Swell(world);
        weather.windToward = IslandPlan.Wreck(Seed).villageWay.normalized;
        weather.gusts = 0.15f;
        weather.still = 0f;
        weather.seaBelow = 0f;
        weather.windStrength = FirstTripStrength(world, strikes);
        return weather;
    }

    static float FirstTripStrength(double world, double strikes) => StartingWind.Strength(world, strikes, IslandPlan.BreezeStrength, StartingWind.GustStrength, StartingWind.GustLeaves, true);

    public static Trip FirstTrip(float sailSet = 1f, int gustsSeed = Seed)
    {
        var wreck = IslandPlan.Wreck(Seed);
        var home = IslandPlan.Home(Seed);
        var wreckWay = new Vector3(wreck.villageWay.x, 0f, wreck.villageWay.y);
        var dockHead = new Vector3(home.DockHead.x, 0f, home.DockHead.y);
        var site = new Vector3(wreck.dockFrom.x, 0.02f, wreck.dockFrom.y);

        var weather = FirstTripWind(TourClock, double.NaN);
        var sea = SeaOf(weather);
        sea.waves.Advance(TourClock);
        site.y = sea.waves.Sample(new Vector2(site.x, site.z)).height + 0.15f;

        var boat = Raft(sea, site, Yaw(wreckWay), out _);
        boat.body.position = site;
        boat.time = TourClock;
        boat.step.Sail.set = sailSet;

        var gusts = new WindGusts();
        double strikes = double.NaN;
        bool gustDue = true, struck = false, broken = false;
        var felt = weather;
        boat.windAt = p =>
        {
            gusts.Set(gustsSeed, boat.time);
            return felt.Wind * gusts.At(p, felt.gusts);
        };

        var r = new Trip { low = float.MaxValue, high = float.MinValue };
        var from = boat.body.position;
        var track = Vector3.zero;
        double brokeAt = double.NaN;
        float time = 0f;
        while (time < 2400f)
        {
            double world = boat.time;
            var p = boat.body.position;
            float dock = Flat(p, dockHead);
            if (gustDue && dock < StartingWind.GustAt)
            {
                gustDue = false;
                strikes = world + StartingWind.Warns;
                r.signFrom = dock;
            }
            if (!struck && !double.IsNaN(strikes) && world >= strikes && world < strikes + StartingWind.Holds)
            {
                struck = true;
                r.struckFrom = dock;
            }
            if (boat.step.MastBroken && !broken)
            {
                broken = true;
                brokeAt = world;
                r.brokeFrom = dock;
                r.brokeInto = world - TourClock;
            }
            felt.windStrength = FirstTripStrength(world, strikes);
            if (boat.step.MastBroken) boat.row = 1f;

            Helm(boat, dockHead, ref track);
            boat.Tick(Dt);
            time += Dt;

            p = boat.body.position;
            r.tilt = Mathf.Max(r.tilt, Tipped(boat.body));
            r.mostStrain = Mathf.Max(r.mostStrain, boat.step.MastStrain);
            r.low = Mathf.Min(r.low, p.y);
            r.high = Mathf.Max(r.high, p.y);
            if (Flat(p, dockHead) <= 10f)
            {
                r.arrived = true;
                break;
            }
        }
        var made = boat.body.position - from;
        made.y = 0f;
        r.time = time;
        r.went = made.magnitude;
        r.wayMeant = Vector3.Dot(made, wreckWay.normalized);
        if (!double.IsNaN(brokeAt)) r.rowedFor = boat.time - brokeAt;
        int t = (int)time;
        r.line = (r.arrived ? string.Format(Inv, "9 the first crossing: arrived in {0:0} min {1:00} s", t / 60, t % 60) : string.Format(Inv, "9 the first crossing: not arrived in {0:0} min", time / 60f))
            + string.Format(Inv, " | raft went {0:0} m ({1:0.00} m/s), {2:0} m the way meant | tipped to {3:0} deg | carried {4:0.0} to {5:0.0} m", r.went, r.went / time, r.wayMeant, r.tilt, r.low, r.high);
        if (r.signFrom < 0f) r.line += " | no gust";
        else
        {
            r.line += string.Format(Inv, " | the warning sign {0:0.0} m from the dock's head, the gust {1:0.0} m", r.signFrom, r.struckFrom);
            if (double.IsNaN(r.brokeInto)) r.line += ", the mast held";
            else
            {
                int into = (int)r.brokeInto;
                r.line += string.Format(Inv, ", the mast broke {0:0.0} m, {1:0} min {2:00} s into the trip; within 10 m of the dock's head {3:0} s after it broke", r.brokeFrom, into / 60, into % 60, r.rowedFor);
            }
        }
        return r;
    }

    static void Helm(CoreBoat boat, Vector3 mark, ref Vector3 track)
    {
        var p = boat.body.position;
        var to = new Vector3(mark.x - p.x, 0f, mark.z - p.z);
        var fwd = Vector3.ProjectOnPlane(boat.body.Forward, Vector3.up);
        var going = boat.body.velocity;
        going.y = 0f;
        track = Vector3.Lerp(track, going, 1f - Mathf.Exp(-Dt / 3f));
        if (track.magnitude > 0.4f && Vector3.Angle(track, fwd) < 70f) fwd = track;
        if (to.sqrMagnitude < 0.01f || fwd.sqrMagnitude < 1e-4f) return;
        var sail = boat.step.Sail;
        sail.sheet = Mathf.MoveTowards(sail.sheet, sail.BestSheet(), 40f * Dt);
        float yawRate = boat.body.angularVelocity.y * Mathf.Rad2Deg;
        boat.steer = Mathf.Clamp(Vector3.SignedAngle(fwd, to, Vector3.up) / 40f - yawRate / 60f, -1f, 1f);
    }

    static void Run(CoreBoat boat, float seconds, System.Action each = null)
    {
        int steps = Mathf.RoundToInt(seconds / Dt);
        for (int i = 0; i < steps; i++)
        {
            each?.Invoke();
            boat.Tick(Dt);
        }
    }

    public static Coast Calm()
    {
        var weather = Swell(TourClock);
        weather.windStrength = 0f;
        weather.still = 1f;
        weather.gusts = 0f;
        weather.windToward = new Vector2(0f, 1f);
        var sea = SeaOf(weather);
        var boat = Raft(sea, Vector3.zero, 0f, out _);
        boat.time = TourClock;
        boat.wind = weather.Wind;
        boat.step.Sail.set = 1f;
        Run(boat, 20f);
        var fwd = Vector3.ProjectOnPlane(boat.body.Forward, Vector3.up).normalized;
        boat.body.velocity = fwd * 2f;
        var c = new Coast();
        var was = boat.body.position;
        var line = new System.Text.StringBuilder("B87 the raft under full sail set going at 2 m/s in a dead calm, made good each 10 s:");
        for (int k = 1; k <= 6; k++)
        {
            Run(boat, 10f);
            var p = boat.body.position;
            float made = Flat(p, was) / 10f;
            was = p;
            var v = boat.body.velocity;
            v.y = 0f;
            c.madeGood.Add(made);
            c.speed.Add(v.magnitude);
            c.wind.Add(boat.wind.magnitude);
            line.Append(string.Format(Inv, "{0} {1:0.00}", k == 1 ? "" : ",", made));
        }
        line.Append(string.Format(Inv, " m/s | the wind on the sail {0:0.000} m/s | its speed at the end {1:0.00} m/s", boat.wind.magnitude, c.speed[c.speed.Count - 1]));
        c.line = line.ToString();
        return c;
    }

    public static string SwellSaid(out SeaWeather w)
    {
        w = Swell(TourClock);
        float from = Mathf.Atan2(-w.swellToward.x, -w.swellToward.y) * Mathf.Rad2Deg;
        return string.Format(Inv, "H02 the swell {0:0.00} m crest to trough, {1:0} m long ({2:0.0} s), from {3:0} degrees", w.swellHeight, w.swellLength, SeaWaves.Period(w.swellLength), (from + 360f) % 360f);
    }

    public static readonly (string name, float turn)[] Headings = { ("ahead", 0f), ("on the bow", 45f), ("abeam", 90f), ("on the quarter", 135f), ("astern", 180f) };

    public static CoreBoat SeatedCanoe(OpenSea sea, Vector3 at, float yaw, bool outrigger = true)
    {
        var d = BoatDesign.Canoe;
        var canoe = new CoreBoat(d, sea, at, yaw);
        if (outrigger) canoe.Outrigger();
        canoe.crew.Add(new Hand { Place = new Vector3(0f, 0f, -d.length * 0.25f), HasTiller = true, High = Rest.SitHigh });
        canoe.Weigh();
        return canoe;
    }

    public static string WeatherSaid(SeaWeather w) => string.Format(Inv, "the swell {0:0.00} m crest to trough, {1:0} m long, from {2:0} degrees; the wind level {3:0.0} from {4:0} degrees",
        w.swellHeight, w.swellLength, (Mathf.Atan2(-w.swellToward.x, -w.swellToward.y) * Mathf.Rad2Deg + 360f) % 360f, w.windStrength, (Mathf.Atan2(-w.windToward.x, -w.windToward.y) * Mathf.Rad2Deg + 360f) % 360f);

    public const float RollWind = 2.5f;

    public static List<Feel> Feels(float seconds = 40f) => Feels(seconds, false, 0f, out _);

    public static List<Feel> Feels(float seconds, bool canoe, float wind, out SeaWeather weather, bool outrigger = true, bool emptied = true)
    {
        SwellSaid(out weather);
        weather.windStrength = wind;
        weather.gusts = 0f;
        weather.windToward = new Vector2(0f, 1f);
        var sea = SeaOf(weather);
        var boat = canoe ? SeatedCanoe(sea, Vector3.zero, 0f, outrigger) : Raft(sea, Vector3.zero, 0f, out _);
        boat.time = TourClock;
        boat.wind = weather.Wind;
        boat.step.Sail.set = 0f;
        Run(boat, 20f);
        var r = new List<Feel>();
        float swellYaw = Mathf.Atan2(-weather.swellToward.x, -weather.swellToward.y) * Mathf.Rad2Deg;
        foreach (var (name, turn) in Headings)
        {
            boat.body.freezeYaw = false;
            boat.body.rotation = Quaternion.Euler(0f, swellYaw + turn, 0f);
            boat.body.angularVelocity = Vector3.zero;
            boat.body.velocity = Vector3.zero;
            boat.body.freezeYaw = true;
            float before = boat.step.Bilge.Water;
            if (emptied) boat.step.Bilge.Empty();
            Run(boat, 8f);
            double n = 0, rr = 0, pp = 0;
            float rm = 0f, pm = 0f, wm = 0f, over = -1f;
            Run(boat, seconds, () =>
            {
                var b = boat.body;
                float pitch = Mathf.Asin(Mathf.Clamp(-b.Forward.y, -1f, 1f)) * Mathf.Rad2Deg;
                float roll = Mathf.Atan2(b.Right.y, b.Up.y) * Mathf.Rad2Deg;
                n++;
                rr += roll * roll;
                pp += pitch * pitch;
                rm = Mathf.Max(rm, Mathf.Abs(roll));
                pm = Mathf.Max(pm, Mathf.Abs(pitch));
                wm = Mathf.Max(wm, boat.step.Bilge.Water);
                if (over < 0f && Mathf.Abs(roll) > 90f) over = (float)(n * Dt);
            });
            r.Add(new Feel { name = name, rollRms = (float)System.Math.Sqrt(rr / n), rollMost = rm, pitchRms = (float)System.Math.Sqrt(pp / n), pitchMost = pm, waterBefore = before, waterMost = wm, overAt = over });
        }
        return r;
    }

    public static readonly (string name, float off, bool swell)[] Ways = { ("no swell", 0f, false), ("the swell astern", 0f, true), ("the swell on the quarter", 45f, true), ("the swell abeam", 90f, true) };

    public static List<Way> Sailed(float seconds = 40f, float wind = 1f)
    {
        var r = new List<Way>();
        for (int i = 0; i < Ways.Length; i++) r.Add(Sailed(i, seconds, wind));
        return r;
    }

    public static Way Sailed(int which, float seconds = 40f, float wind = 1f)
    {
        SwellSaid(out var own);
        var (name, off, swell) = Ways[which];
        var w = own;
        w.windStrength = wind;
        w.gusts = 0f;
        w.windToward = new Vector2(0f, 1f);
        w.swellHeight = swell ? own.swellHeight : 0f;
        float a = (90f + off) * Mathf.Deg2Rad;
        w.swellToward = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
        var sea = SeaOf(w);
        var boat = Raft(sea, Vector3.zero, 0f, out _);
        boat.time = TourClock;
        boat.wind = w.Wind;
        boat.step.Sail.set = 1f;
        void Trim() => boat.step.Sail.sheet = Mathf.MoveTowards(boat.step.Sail.sheet, boat.step.Sail.BestSheet(), 40f * Dt);
        Run(boat, 15f, Trim);
        var from = boat.body.position;
        Run(boat, seconds, Trim);
        var to = boat.body.position;
        return new Way { name = name, down = (to.z - from.z) / seconds, across = (to.x - from.x) / seconds, heading = Mathf.DeltaAngle(0f, boat.Yaw) };
    }

    public static BoatDesign ShipOf247 => new()
    {
        name = "Ship (B247)",
        length = 20f,
        beam = 5.5f,
        depth = 1.25f,
        sectionSquareness = 2.6f,
        endSharpness = 1.5f,
        sheer = 0.2f,
        keelDepth = 1.3f,
        keelLength = 0.8f,
        mass = 14000f,
        centreOfMassHeight = 0.05f,
        slips = 0.1f,
        rowers = 4,
        pushPerRower = 160f,
        strokeSpeed = 3.6f,
        strokePeriod = 2.2f,
        rudderArea = 1.6f,
        sailArea = 300f,
        sailHeight = 6f,
        mastForward = 0.5f,
        squareSail = true,
        masts = 3,
        mastSpread = 6f,
        planingDrag = 0.008f,
        deckBelow = 0.45f,
    };

    public const float ShipMeasured = 300f, PlanSettle = 600f, PlanMeasured = 900f;
    public static readonly double[] PlanStarts = { 0, 1000, 2000 };

    public static (float knots, float least, float most, float wheel, string line) ShipAtThePlansSpeed(BoatDesign d, int course, IEnumerable<(float mass, Vector3 at)> passengers = null)
    {
        var starts = new System.Threading.Tasks.Task<ShipWay>[PlanStarts.Length];
        for (int k = 0; k < starts.Length; k++)
        {
            double at = PlanStarts[k];
            starts[k] = System.Threading.Tasks.Task.Factory.StartNew(() => ShipSailed(d, course, 2f, PlanSettle + PlanMeasured, true, PlanMeasured, at, passengers), System.Threading.Tasks.TaskCreationOptions.LongRunning);
        }
        var ways = new List<ShipWay>();
        foreach (var start in starts) ways.Add(start.Result);
        float sum = 0f, least = float.MaxValue, most = 0f;
        foreach (var w in ways)
        {
            sum += w.knots;
            least = Mathf.Min(least, w.knots);
            most = Mathf.Max(most, w.knots);
        }
        float knots = sum / ways.Count, planned = ShipPlan.PlannedKnots[course];
        string line = string.Format(Inv, "B283 {0} {1} ({2:0} degrees off a fresh wind), the wheel held, {3:0} s after {4:0} s under way, {5} starts: {6:0.0} knots ({7:0.0} to {8:0.0}); the plan's {9:0.0}: {10:+0;-0}%",
            d.name, ShipCourses[course].name, ShipCourses[course].off, PlanMeasured, PlanSettle, ways.Count, knots, least, most, planned, (knots / planned - 1f) * 100f);
        return (knots, least, most, 0f, line);
    }

    public static readonly (string name, float off)[] ShipCourses = { ("across", 90f), ("broad", 135f), ("running", 180f) };

    public sealed class ShipWay
    {
        public string design, course;
        public float off, knots, heel, leeway, water, strain;
        public string line;
    }

    public static CoreBoat ShipAfloat(BoatDesign d, OpenSea sea, float yaw)
    {
        var ship = new CoreBoat(d, sea, Vector3.zero, yaw);
        var helm = d.name == "Ship" ? ShipPlan.Helm : new Vector3(0f, -d.deckBelow, -d.length * 0.4f);
        ship.crew.Add(new Hand { Place = helm, HasTiller = true });
        ship.LayOnSea();
        return ship;
    }

    public static ShipWay ShipSailed(BoatDesign d, int course, float wind = 2f, float seconds = 600f, bool held = false, float measured = ShipMeasured, double startAt = 0, IEnumerable<(float mass, Vector3 at)> passengers = null, System.Action<CoreBoat> felt = null)
    {
        var (name, off) = ShipCourses[course];
        SwellSaid(out var w);
        w.windStrength = wind;
        w.gusts = 0f;
        w.windToward = new Vector2(0f, 1f);
        var sea = SeaOf(w);
        var from = new Vector3(0f, 0f, -1f);
        var want = Quaternion.Euler(0f, off, 0f) * from;
        var ship = ShipAfloat(d, sea, Yaw(want));
        if (passengers != null) ship.passengers.AddRange(passengers);
        ship.time = TourClock + startAt;
        ship.wind = w.Wind;
        ship.step.SetAll(1f);
        int steps = Mathf.RoundToInt(seconds / Dt), settled = Mathf.RoundToInt((seconds - measured) / Dt);
        Vector3 start = Vector3.zero, heading = Vector3.zero;
        double heel = 0, n = 0;
        float water = 0f, strain = 0f;
        double helm = 0;
        int helmed = 0, helmFrom = settled / 2;
        for (int i = 0; i < steps; i++)
        {
            var fwd = Vector3.ProjectOnPlane(ship.body.Forward, Vector3.up).normalized;
            float error = Vector3.SignedAngle(fwd, want, Vector3.up);
            float yawRate = ship.body.angularVelocity.y * Mathf.Rad2Deg;
            if (!held || i < settled)
            {
                ship.steer = Mathf.Clamp(error / 25f - yawRate / 40f, -1f, 1f);
                if (i >= helmFrom)
                {
                    helm += ship.step.Rudder.angle;
                    helmed++;
                }
            }
            else if (i == settled)
            {
                ship.steer = 0f;
                ship.step.Rudder.set = (float)(helm / helmed);
            }
            foreach (var sail in ship.step.Sails) sail.sheet = Mathf.MoveTowards(sail.sheet, sail.BestSheet(), 40f * Dt);
            ship.bailing = ship.step.Bilge.Fill > 0.01f ? 2 : 0;
            ship.Tick(Dt);
            felt?.Invoke(ship);
            if (i == settled) start = ship.body.position;
            if (i < settled) continue;
            n++;
            heel += Mathf.Abs(Vector3.SignedAngle(Vector3.ProjectOnPlane(Vector3.up, ship.body.Forward), ship.body.Up, ship.body.Forward));
            heading += fwd;
            water = Mathf.Max(water, ship.step.Bilge.Fill);
            strain = Mathf.Max(strain, ship.step.MastStrain);
        }
        var moved = ship.body.position - start;
        moved.y = 0f;
        float time = (steps - settled) * Dt;
        var r = new ShipWay
        {
            design = d.name,
            course = name,
            off = off,
            knots = moved.magnitude / time * 1.94384f,
            heel = (float)(heel / n),
            leeway = Mathf.Abs(Vector3.SignedAngle(heading, moved, Vector3.up)),
            water = water,
            strain = strain,
        };
        r.line = string.Format(Inv, "{10} {0} {1} ({2:0} degrees off a wind level {3:0.0}, {4:0} m/s){11}: {5:0.0} knots, heeled {6:0.0} deg, leeway {7:0} deg, at most {8:P0} water, the mast's strain {9:P0}",
            d.name, name, off, wind, w.WindSpeed, r.knots, r.heel, r.leeway, r.water, r.strain, held ? "B270" : "B260", held ? string.Format(Inv, ", the wheel held at {0:+0.0;-0.0;0.0} degrees for the last {1}", helm / helmed, measured == 300f ? "5 minutes" : string.Format(Inv, "{0:0} s", measured)) : "");
        return r;
    }

    public static readonly float[] HoldOffs = { 40f, 90f, 135f, 180f };
    public static readonly string[] HoldSets = { "m", "f", "a", "mf", "ma", "fa", "mfa" };
    public static readonly float[] SwellOffs = { 0f, 45f, 90f, 135f, 180f };
    public const float HoldSettle = 240f, HoldFree = 300f, HoldWindow = 60f, HoldSmooth = 20f, HoldSwell = 1f, TurnWind = 2f, TurnSet = 0.342f;

    public sealed class Hold
    {
        public string sails;
        public float off, knots, worst, net, signed, swing, total, wheel;
        public int tries;
        public string line;
    }

    static string SetsSaid(string sails) => sails.Length == 0 ? "no sail" : string.Join("+", System.Array.ConvertAll(sails.ToCharArray(), c => c == 'm' ? "middle" : c == 'f' ? "fore" : "aft"));

    static float FlatYaw(CoreBoat b)
    {
        var f = b.body.Forward;
        return Mathf.Atan2(f.x, f.z) * Mathf.Rad2Deg;
    }

    static CoreBoat ShipUnderSail(BoatDesign d, float off, string sails, float wind, out SeaWeather w, out System.Action trim, out float helm, float set = 1f)
    {
        SwellSaid(out w);
        w.windStrength = wind;
        w.gusts = 0f;
        w.windToward = new Vector2(0f, 1f);
        var sea = SeaOf(w);
        var want = Quaternion.Euler(0f, off, 0f) * new Vector3(0f, 0f, -1f);
        var ship = ShipAfloat(d, sea, Yaw(want));
        ship.time = TourClock;
        ship.wind = w.Wind;
        var all = ship.step.Sails;
        all[0].set = sails.Contains("m") ? set : 0f;
        if (all.Length > 1) all[1].set = sails.Contains("f") ? set : 0f;
        if (all.Length > 2) all[2].set = sails.Contains("a") ? set : 0f;
        ship.body.velocity = ship.body.Forward * 3f;
        trim = () =>
        {
            foreach (var sail in all) sail.sheet = Mathf.MoveTowards(sail.sheet, sail.BestSheet(), 40f * Dt);
            ship.bailing = ship.step.Bilge.Fill > 0.01f ? 2 : 0;
        };
        var t = trim;
        int steps = Mathf.RoundToInt(HoldSettle / Dt), i = 0;
        double held = 0;
        Run(ship, HoldSettle, () =>
        {
            t();
            var fwd = Vector3.ProjectOnPlane(ship.body.Forward, Vector3.up).normalized;
            float error = Vector3.SignedAngle(fwd, want, Vector3.up);
            float yawRate = ship.body.angularVelocity.y * Mathf.Rad2Deg;
            ship.steer = Mathf.Clamp(error / 25f - yawRate / 40f, -1f, 1f);
            if (i++ >= steps / 2) held += ship.step.Rudder.angle;
        });
        helm = (float)(held / (steps - steps / 2));
        return ship;
    }

    public static Hold ShipHolds(BoatDesign d, float off, string sails, float wind = 2f)
    {
        var ship = ShipUnderSail(d, off, sails, wind, out _, out var trim, out _);
        ship.steer = 0f;
        var r = Left(ship, trim, HoldFree);
        r.sails = sails;
        r.off = off;
        r.line = string.Format(Inv, "B269 {0} {1}, {2:0} degrees off a wind level {3:0.0}, the helm left centred: her heading (over {8:0} s) drifts {10:0.0} degrees a minute over {6:0} s, {4:0.0} in the worst minute, swinging {9:0.0} about it with the waves, {7:0.0} knots",
            d.name, SetsSaid(sails), off, wind, r.worst, r.total, HoldFree, r.knots, HoldSmooth, r.swing, r.net);
        return r;
    }

    public static Hold ShipInSwell(BoatDesign d, float off, float swell = HoldSwell)
    {
        SwellSaid(out var w);
        w.windStrength = 0f;
        w.gusts = 0f;
        w.swellHeight = swell;
        float a = off * Mathf.Deg2Rad;
        w.swellToward = new Vector2(-Mathf.Sin(a), -Mathf.Cos(a));
        var sea = SeaOf(w);
        var ship = ShipAfloat(d, sea, 0f);
        ship.time = TourClock;
        ship.step.SetAll(0f);
        Run(ship, 30f);
        var from = new Vector3(-w.swellToward.x, 0f, -w.swellToward.y);
        float OffSwell() => Vector3.Angle(Vector3.ProjectOnPlane(ship.body.Forward, Vector3.up), from);
        float began = OffSwell();
        var r = Left(ship, null, HoldFree);
        r.sails = "";
        r.off = off;
        r.line = string.Format(Inv, "B270 {0} no sail, the wheel centred, a {1:0.0} m swell ({2:0} m long), lying still: her bow from {3:0} to {10:0} degrees off the swell's coming in {6:0} s; her heading (over {7:0} s) drifts {9:0.0} degrees a minute, {4:0.0} in the worst minute, swinging {8:0.0} about it",
            d.name, swell, w.swellLength, began, r.worst, r.total, HoldFree, HoldSmooth, r.swing, r.net, OffSwell());
        return r;
    }

    public const float WheelMost = 10f;
    public const int BalanceTries = 6;

    static Hold HeldAt(BoatDesign d, float off, string sails, float wind, float? wheel, out float helm)
    {
        var ship = ShipUnderSail(d, off, sails, wind, out _, out var trim, out helm);
        ship.steer = 0f;
        ship.step.Rudder.set = wheel ?? helm;
        var r = Left(ship, trim, HoldFree);
        r.wheel = ship.step.Rudder.set;
        return r;
    }

    public static Hold ShipBalanced(BoatDesign d, float off, string sails, float wind = 2f)
    {
        var a = HeldAt(d, off, sails, wind, null, out float helm);
        var best = a;
        best.tries = 1;
        float step = a.signed > 0f ? -2f : 2f;
        var b = HeldAt(d, off, sails, wind, Mathf.Clamp(a.wheel + step, -Rudder.Most, Rudder.Most), out _);
        int tries = 2;
        if (b.net < best.net) best = b;
        while (tries < BalanceTries && best.net >= ShipSailsLimit)
        {
            float slope = (b.signed - a.signed) / (b.wheel - a.wheel);
            float next = Mathf.Abs(slope) > 1e-3f ? b.wheel - b.signed / slope : b.wheel + step;
            next = Mathf.Clamp(next, b.wheel - 8f, b.wheel + 8f);
            next = Mathf.Clamp(next, -Rudder.Most, Rudder.Most);
            a = b;
            b = HeldAt(d, off, sails, wind, next, out _);
            tries++;
            if (b.net < best.net) best = b;
        }
        best.tries = tries;
        best.sails = sails;
        best.off = off;
        best.line = string.Format(Inv, "B270 {0} {1}, {2:0} degrees off a wind level {3:0.0}, the wheel held at {4:+0.0;-0.0;0.0} degrees of rudder (steered: {5:+0.0;-0.0;0.0} on average; {6} tries): her heading (over {7:0} s) drifts {8:0.0} degrees a minute over {9:0} s, {10:0.0} in the worst minute, {11:0.0} knots",
            d.name, SetsSaid(sails), off, wind, best.wheel, helm, tries, HoldSmooth, best.net, HoldFree, best.worst, best.knots);
        return best;
    }

    public const float ShipSailsLimit = 5f;

    static Hold Left(CoreBoat ship, System.Action each, float seconds)
    {
        int steps = Mathf.RoundToInt(seconds / Dt), window = Mathf.RoundToInt(HoldWindow / Dt);
        var yaws = new float[steps + 1];
        float last = FlatYaw(ship), turned = 0f;
        var start = ship.body.position;
        for (int i = 0; i < steps; i++)
        {
            each?.Invoke();
            ship.Tick(Dt);
            float now = FlatYaw(ship);
            turned += Mathf.DeltaAngle(last, now);
            last = now;
            yaws[i + 1] = turned;
        }
        int half = Mathf.RoundToInt(HoldSmooth * 0.5f / Dt);
        var smooth = new float[steps + 1];
        double run = 0;
        for (int i = 0; i <= steps; i++)
        {
            run += yaws[i];
            if (i - 2 * half - 1 >= 0) run -= yaws[i - 2 * half - 1];
            if (i >= 2 * half) smooth[i - half] = (float)(run / (2 * half + 1));
        }
        float worst = 0f, swing = 0f;
        for (int i = half; i + window <= steps - half; i++) worst = Mathf.Max(worst, Mathf.Abs(smooth[i + window] - smooth[i]));
        for (int i = half; i <= steps - half; i++) swing = Mathf.Max(swing, Mathf.Abs(yaws[i] - smooth[i]));
        var moved = ship.body.position - start;
        moved.y = 0f;
        float signed = (smooth[steps - half] - smooth[half]) / ((steps - 2 * half) * Dt / 60f);
        return new Hold { worst = worst, net = Mathf.Abs(signed), signed = signed, swing = swing, total = turned, knots = moved.magnitude / seconds * 1.94384f };
    }

    public sealed class Turning
    {
        public float knots, least, tactical, advance, ninety, half;
        public string line;
    }

    public static Turning ShipTurns(BoatDesign d, float wind, string sails, float off = 90f, float set = 1f, float seconds = 900f)
    {
        var ship = ShipUnderSail(d, off, sails, wind, out var w, out var trim, out _, set);
        var r = new Turning();
        var v = ship.body.velocity;
        v.y = 0f;
        r.knots = r.least = v.magnitude * 1.94384f;
        var start = ship.body.position;
        var ahead = Vector3.ProjectOnPlane(ship.body.Forward, Vector3.up).normalized;
        var side = Vector3.Cross(Vector3.up, ahead);
        ship.steer = Vector3.Dot(side, w.Wind) > 0f ? 1f : -1f;
        float last = FlatYaw(ship), turned = 0f, t = 0f;
        r.ninety = r.half = -1f;
        int steps = Mathf.RoundToInt(seconds / Dt);
        for (int i = 0; i < steps && Mathf.Abs(turned) < 180f; i++)
        {
            trim();
            ship.Tick(Dt);
            t += Dt;
            float now = FlatYaw(ship);
            turned += Mathf.DeltaAngle(last, now);
            last = now;
            var at = ship.body.position - start;
            var flat = ship.body.velocity;
            flat.y = 0f;
            r.least = Mathf.Min(r.least, flat.magnitude * 1.94384f);
            if (r.ninety < 0f && Mathf.Abs(turned) >= 90f)
            {
                r.ninety = t;
                r.advance = Vector3.Dot(at, ahead);
            }
            if (r.half < 0f && Mathf.Abs(turned) >= 180f)
            {
                r.half = t;
                r.tactical = Mathf.Abs(Vector3.Dot(at, side));
            }
        }
        r.line = r.half < 0f
            ? string.Format(Inv, "B270 {0} {1} at {2:0.0} knots, {3:0} degrees off a wind level {4:0.0}, the wheel hard over away from the wind: not round 180 degrees in {5:0} s", d.name, SetsSaid(sails), r.knots, off, wind, seconds)
            : string.Format(Inv, "B270 {0} {1}{9} at {2:0.0} knots, {3:0} degrees off a wind level {4:0.0}, the wheel hard over away from the wind: round 90 degrees in {5:0} s (advance {6:0} m), 180 in {7:0} s: her turning circle (how far across she has come when round 180 degrees) {8:0} m, her speed down to {11:0.0} knots",
                d.name, SetsSaid(sails), r.knots, off, wind, r.ninety, r.advance, r.half, r.tactical, set < 1f ? string.Format(Inv, " set {0:0.00}", set) : "", 0f, r.least);
        return r;
    }

    public sealed class Rower : ICrew
    {
        public Vector3 Place { get; set; }
        public bool HasTiller => false;
        public float Steer => 0f;
        public float Throttle => 0f;
        public float OarPort { get; set; }
        public float OarStarboard { get; set; }
        public bool Bailing => false;
        public float Anchoring => 0f;
        public float High => BoatWeight.CrewHigh;
    }

    public const float RowSettle = 240f, RowMeasured = 120f;

    public sealed class Rowed
    {
        public int players;
        public float knots, turnTime, turnWidth, stopTime, stopRun, dipShare;
        public string line;
    }

    static OpenSea CalmSea() => new OpenSea(new SeaWaves());

    public static readonly int ShipCrew = ShipPlan.RowingPlaces.Length;

    static string AtTheOars(int players) => players == ShipCrew ? $"her crew of {ShipCrew} at her rowing places" : players == 1 ? "one player" : players + " players";

    static (CoreBoat ship, List<Rower> rowers) Manned(BoatDesign d, OpenSea sea, float yaw, int players)
    {
        var ship = ShipAfloat(d, sea, yaw);
        var rowers = new List<Rower>();
        for (int i = 0; i < players; i++)
        {
            var r = new Rower { Place = ShipPlan.RowingPlaces[i % ShipPlan.RowingPlaces.Length] };
            rowers.Add(r);
            ship.crew.Add(r);
        }
        ship.LayOnSea();
        return (ship, rowers);
    }

    static void Pull(List<Rower> rowers, float port, float starboard)
    {
        foreach (var r in rowers)
        {
            r.OarPort = port;
            r.OarStarboard = starboard;
        }
    }

    static float Knots(CoreBoat b)
    {
        var v = b.body.velocity;
        v.y = 0f;
        return v.magnitude * 1.94384f;
    }

    static System.Action SteeredByHelm(CoreBoat ship, Vector3 want, System.Action each) => () =>
    {
        each?.Invoke();
        var fwd = Vector3.ProjectOnPlane(ship.body.Forward, Vector3.up).normalized;
        float error = Vector3.SignedAngle(fwd, want, Vector3.up);
        ship.steer = Mathf.Clamp(error / 25f - ship.body.angularVelocity.y * Mathf.Rad2Deg / 40f, -1f, 1f);
    };

    static float RowAlong(CoreBoat ship, Vector3 want, float settle, float measured, System.Action each = null)
    {
        var Helm = SteeredByHelm(ship, want, each);
        Run(ship, settle, Helm);
        var from = ship.body.position;
        Run(ship, measured, Helm);
        var moved = ship.body.position - from;
        moved.y = 0f;
        return Vector3.Dot(moved, want) / measured * 1.94384f;
    }

    public static Rowed RowedInACalm(BoatDesign d)
    {
        var boat = new CoreBoat(d, CalmSea(), Vector3.zero, 0f);
        boat.crew.Add(new Hand { Place = Vector3.zero, HasTiller = true, High = Rest.SitHigh });
        boat.Weigh();
        boat.LayOnSea();
        boat.row = 1f;
        var r = new Rowed { players = 1, knots = RowAlong(boat, Vector3.forward, RowedSettle, RowedMeasured) };
        r.line = string.Format(Inv, "B349 the {0} rowed ahead in a calm by one: {1:0.000} knots", d.name, r.knots);
        return r;
    }

    public const float RowedSettle = 60f, RowedMeasured = 60f;

    public static Rowed ShipRowedInACalm(BoatDesign d, int players)
    {
        var (ship, rowers) = Manned(d, CalmSea(), 0f, players);
        Pull(rowers, 1f, 1f);
        var r = new Rowed { players = players, knots = RowAlong(ship, Vector3.forward, RowSettle, RowMeasured) };
        r.line = string.Format(Inv, "B273 {0} in a calm, {1} at the rowing places, every oar pulling: {2:0.0} knots", d.name, AtTheOars(players), r.knots);
        return r;
    }

    public static Rowed ShipTurnedByOars(BoatDesign d, int players = 1)
    {
        var (ship, rowers) = Manned(d, CalmSea(), 0f, players);
        Pull(rowers, 1f, -1f);
        var start = ship.body.position;
        float last = FlatYaw(ship), turned = 0f, t = 0f, far = 0f;
        int most = Mathf.RoundToInt(900f / Dt);
        for (int i = 0; i < most && Mathf.Abs(turned) < 360f; i++)
        {
            ship.Tick(Dt);
            t += Dt;
            float now = FlatYaw(ship);
            turned += Mathf.DeltaAngle(last, now);
            last = now;
            var at = ship.body.position - start;
            at.y = 0f;
            far = Mathf.Max(far, at.magnitude);
        }
        var r = new Rowed { players = players, turnTime = Mathf.Abs(turned) >= 360f ? t : -1f, turnWidth = 2f * far + d.length };
        r.line = string.Format(Inv, "B273 {0} in a calm from a standstill, {1}: the port oars pulling and the starboard backing, round 360 degrees in {2:0} s, her middle wandering at most {3:0.0} m: she turns within {4:0} m",
            d.name, AtTheOars(players), r.turnTime, far, r.turnWidth);
        return r;
    }

    public static Rowed ShipStoppedByOars(BoatDesign d, float from = 3f, int players = 1)
    {
        var (ship, rowers) = Manned(d, CalmSea(), 0f, players);
        ship.body.velocity = Vector3.forward * (from / 1.94384f);
        Pull(rowers, -1f, -1f);
        var start = ship.body.position;
        float t = 0f;
        int most = Mathf.RoundToInt(300f / Dt);
        for (int i = 0; i < most && Vector3.Dot(ship.body.velocity, ship.body.Forward) > 0.05f; i++)
        {
            ship.Tick(Dt);
            t += Dt;
        }
        var run = ship.body.position - start;
        run.y = 0f;
        var r = new Rowed { players = players, stopTime = t, stopRun = run.magnitude };
        ship.steer = 0f;
        var coast = ShipCoasts(d, from);
        r.line = string.Format(Inv, "B273 {0} in a calm at {1:0.0} knots, {2} backing every oar: stopped (under 0.1 knots) in {3:0} s and {4:0} m; let coast, she is under 0.1 knots after {5:0} s and {6:0} m",
            d.name, from, AtTheOars(players), r.stopTime, r.stopRun, coast.time, coast.run);
        return r;
    }

    static (float time, float run) ShipCoasts(BoatDesign d, float from)
    {
        var (ship, _) = Manned(d, CalmSea(), 0f, 0);
        ship.body.velocity = Vector3.forward * (from / 1.94384f);
        var start = ship.body.position;
        float t = 0f;
        int most = Mathf.RoundToInt(900f / Dt);
        for (int i = 0; i < most && Vector3.Dot(ship.body.velocity, ship.body.Forward) > 0.05f; i++)
        {
            ship.Tick(Dt);
            t += Dt;
        }
        var run = ship.body.position - start;
        run.y = 0f;
        return (t, run.magnitude);
    }

    public static Rowed ShipRowedIntoTheWind(BoatDesign d, float off, float wind = 2f, int players = 1)
    {
        SwellSaid(out var w);
        w.windStrength = wind;
        w.gusts = 0f;
        w.windToward = new Vector2(0f, 1f);
        var want = Quaternion.Euler(0f, off, 0f) * new Vector3(0f, 0f, -1f);
        var (ship, rowers) = Manned(d, SeaOf(w), Yaw(want), players);
        ship.time = TourClock;
        ship.wind = w.Wind;
        ship.step.SetAll(0f);
        Pull(rowers, 1f, 1f);
        var r = new Rowed { players = players, knots = RowAlong(ship, want, RowSettle, RowMeasured, () => ship.bailing = ship.step.Bilge.Fill > 0.01f ? 2 : 0) };
        r.dipShare = ship.step.Oars.Catches > 0 ? (float)ship.step.Oars.Dips / ship.step.Oars.Catches : 0f;
        r.line = string.Format(Inv, "B273 {0} rowed {1:0} degrees off a wind level {2:0.0}, the sails furled, {3}: {4:0.0} knots made good along her heading; {5:P0} of the blades in the water at mid-stroke",
            d.name, off, wind, AtTheOars(players), r.knots, r.dipShare);
        return r;
    }

    public enum Oared { Raft, Canoe, Ship }

    public static readonly Oared[] AllOared = { Oared.Raft, Oared.Canoe, Oared.Ship };

    public static string Name(Oared o) => o switch
    {
        Oared.Raft => "the raft",
        Oared.Canoe => "the village canoe",
        _ => "the ship",
    };

    public sealed class Headway
    {
        public Oared boat;
        public int players;
        public float wind, knots, tilt;
        public string line;
    }

    public const float HeadwaySettle = 120f, HeadwayMeasured = 120f, ShipHeadwaySettle = 240f, TurnsOnTheSpotPast = 30f;

    static (CoreBoat boat, List<Rower> rowers) OaredAfloat(Oared o, OpenSea sea, float yaw, int players)
    {
        if (o == Oared.Ship)
        {
            var (ship, at) = Manned(BoatDesign.Ship, sea, yaw, players);
            Pull(at, 1f, 1f);
            return (ship, at);
        }
        var d = o == Oared.Raft ? BoatDesign.Raft : BoatDesign.Canoe;
        var boat = new CoreBoat(d, sea, Vector3.zero, yaw);
        if (o == Oared.Canoe) boat.Outrigger();
        float aft = o == Oared.Raft ? -d.length * 0.5f + Mathf.Min(1.2f, d.length * 0.2f) : -d.length * 0.25f;
        boat.crew.Add(new Hand { Place = new Vector3(0f, 0f, aft), HasTiller = true, High = Rest.SitHigh });
        var rowers = new List<Rower>();
        bool hands = ByHands(o);
        for (int i = hands ? 0 : 1; i < players; i++)
        {
            var r = new Rower { Place = new Vector3(0f, 0f, aft + 0.8f * (i + 1)), OarPort = 1f, OarStarboard = 1f };
            rowers.Add(r);
            boat.crew.Add(r);
        }
        if (!hands) boat.row = 1f;
        boat.step.Sail.set = 0f;
        boat.Weigh();
        boat.LayOnSea();
        return (boat, rowers);
    }

    public static bool ByHands(Oared o) => o == Oared.Raft;

    static System.Action SteeredByHands(CoreBoat boat, List<Rower> rowers, Vector3 want, System.Action each) => () =>
    {
        each?.Invoke();
        var fwd = Vector3.ProjectOnPlane(boat.body.Forward, Vector3.up).normalized;
        float error = Vector3.SignedAngle(fwd, want, Vector3.up);
        float c = Mathf.Clamp(error / 25f - boat.body.angularVelocity.y * Mathf.Rad2Deg / 40f, -1f, 1f);
        bool round = Mathf.Abs(error) > TurnsOnTheSpotPast;
        Pull(rowers, round ? Mathf.Sign(c) : Mathf.Clamp(1f + c, -1f, 1f), round ? -Mathf.Sign(c) : Mathf.Clamp(1f - c, -1f, 1f));
    };

    static float RowedByHands(CoreBoat boat, List<Rower> rowers, Vector3 want, float settle, float measured, System.Action each)
    {
        var Hands = SteeredByHands(boat, rowers, want, each);
        Run(boat, settle, Hands);
        var from = boat.body.position;
        Run(boat, measured, Hands);
        var moved = boat.body.position - from;
        moved.y = 0f;
        return Vector3.Dot(moved, want) / measured * 1.94384f;
    }

    public static Headway RowedStraightIntoTheWind(Oared o, float wind, int players = 1)
    {
        SwellSaid(out var w);
        w.windStrength = wind;
        w.gusts = 0f;
        w.windToward = new Vector2(0f, 1f);
        var want = new Vector3(0f, 0f, -1f);
        var (boat, rowers) = OaredAfloat(o, SeaOf(w), Yaw(want), players);
        boat.time = TourClock;
        boat.wind = w.Wind;
        boat.step.SetAll(0f);
        float tilt = 0f;
        void Each()
        {
            boat.bailing = boat.step.Bilge.Fill > 0.01f ? 2 : 0;
            tilt = Mathf.Max(tilt, Tipped(boat.body));
        }
        float knots = ByHands(o) ? RowedByHands(boat, rowers, want, HeadwaySettle, HeadwayMeasured, Each) : RowAlong(boat, want, o == Oared.Ship ? ShipHeadwaySettle : HeadwaySettle, HeadwayMeasured, Each);
        var r = new Headway { boat = o, players = players, wind = wind, knots = knots, tilt = tilt };
        r.line = string.Format(Inv, "B354 {0} rowed straight into a wind level {1:0}, the sail down, {2}, {3}: {4:0.00} knots made good along her heading; tilted {5:0} degrees at most",
            Name(o), wind, players == 1 ? "one player at the oars" : players + " players at the oars", ByHands(o) ? "steered by the oars, turning on the spot past " + TurnsOnTheSpotPast.ToString("0", Inv) + " degrees off" : o == Oared.Ship ? "held by the helm on the wheel" : "held by the helm", knots, tilt);
        return r;
    }

    public sealed class Answered
    {
        public Oared boat;
        public float wind, off, turnTime, turnRate, knots, endedOff;
        public string line;
    }

    public const float TurnedWithin = 20f, TurnMost = 300f;

    public static Answered RowedOffTheWind(Oared o, float off, float wind = 4f)
    {
        SwellSaid(out var w);
        w.windStrength = wind;
        w.gusts = 0f;
        w.windToward = new Vector2(0f, 1f);
        var into = new Vector3(0f, 0f, -1f);
        var want = Quaternion.Euler(0f, off, 0f) * into;
        var (boat, rowers) = OaredAfloat(o, SeaOf(w), Yaw(into), 1);
        boat.time = TourClock;
        boat.wind = w.Wind;
        boat.step.SetAll(0f);
        void Bail() => boat.bailing = boat.step.Bilge.Fill > 0.01f ? 2 : 0;
        var steer = ByHands(o) ? SteeredByHands(boat, rowers, want, Bail) : SteeredByHelm(boat, want, Bail);
        float t = 0f;
        float Off() => Mathf.Abs(Vector3.SignedAngle(Vector3.ProjectOnPlane(boat.body.Forward, Vector3.up).normalized, want, Vector3.up));
        while (t < TurnMost && Off() > TurnedWithin)
        {
            steer();
            boat.Tick(Dt);
            t += Dt;
        }
        float knots = ByHands(o) ? RowedByHands(boat, rowers, want, HeadwaySettle, HeadwayMeasured, Bail) : RowAlong(boat, want, o == Oared.Ship ? ShipHeadwaySettle : HeadwaySettle, HeadwayMeasured, Bail);
        var r = new Answered { boat = o, wind = wind, off = off, turnTime = t, turnRate = t > 0f ? (off - TurnedWithin) / t : 0f, knots = knots, endedOff = Off() };
        r.line = string.Format(Inv, "B357 {0} at her oars in a wind level {1:0}, the sail down, turned from head to wind to {2:0} degrees off it in {3:0.0} s ({4:0.0} degrees a second){5}, then {6:0.00} knots made good along that heading, ending {7:0} degrees off it",
            Name(o), wind, off, t, r.turnRate, t >= TurnMost ? ", never there" : "", knots, r.endedOff);
        return r;
    }

    public sealed class AtTheWheel : ICrew
    {
        public Vector3 Place { get; set; } = ShipPlan.Helm;
        public bool HasTiller => true;
        public float Steer { get; set; }
        public float Throttle => 0f;
        public float OarPort => 0f;
        public float OarStarboard => 0f;
        public bool Bailing => false;
        public float Anchoring => 0f;
        public float High => BoatWeight.CrewHigh;
    }

    public enum Steered { Helm, Wheel, Hands, Left }

    public const float WanderSettle = 60f, WanderMeasured = 300f;

    public sealed class HeldIntoTheWind
    {
        public int players;
        public Steered by;
        public float knots, wander, wanderMost, wheel;
        public string line;
    }

    static string SteeredSaid(Steered by) => by switch
    {
        Steered.Helm => "the helm's steer on the wheel",
        Steered.Wheel => "a second player at the wheel",
        Steered.Hands => "the rower steering by the oars alone, the wheel amidships",
        _ => "the wheel left amidships, nobody steering",
    };

    public static HeldIntoTheWind ShipHeldIntoTheWind(BoatDesign d, int players, Steered by, float wind = 2f)
    {
        SwellSaid(out var w);
        w.windStrength = wind;
        w.gusts = 0f;
        w.windToward = new Vector2(0f, 1f);
        var want = new Vector3(0f, 0f, -1f);
        var (ship, rowers) = Manned(d, SeaOf(w), Yaw(want), players);
        var hand = new AtTheWheel();
        if (by == Steered.Wheel) ship.crew.Add(hand);
        ship.time = TourClock;
        ship.wind = w.Wind;
        ship.step.SetAll(0f);
        Pull(rowers, 1f, 1f);
        float sum = 0f, most = 0f, wheel = 0f;
        int n = 0;
        bool measuring = false;
        void Helm()
        {
            ship.bailing = ship.step.Bilge.Fill > 0.01f ? 2 : 0;
            var fwd = Vector3.ProjectOnPlane(ship.body.Forward, Vector3.up).normalized;
            float error = Vector3.SignedAngle(fwd, want, Vector3.up);
            float c = Mathf.Clamp(error / 25f - ship.body.angularVelocity.y * Mathf.Rad2Deg / 40f, -1f, 1f);
            if (by == Steered.Helm) ship.steer = c;
            if (by == Steered.Wheel) hand.Steer = Mathf.Clamp((c * Rudder.Most - ship.step.Rudder.set) / (Rudder.WheelRate * 0.25f), -1f, 1f);
            if (by == Steered.Hands) Pull(rowers, Mathf.Clamp(1f + c, -1f, 1f), Mathf.Clamp(1f - c, -1f, 1f));
            if (!measuring) return;
            sum += error * error;
            most = Mathf.Max(most, Mathf.Abs(error));
            wheel += Mathf.Abs(ship.step.Rudder.angle);
            n++;
        }
        Run(ship, WanderSettle, Helm);
        measuring = true;
        var from = ship.body.position;
        Run(ship, WanderMeasured, Helm);
        var moved = ship.body.position - from;
        moved.y = 0f;
        var r = new HeldIntoTheWind { players = players, by = by, knots = Vector3.Dot(moved, want) / WanderMeasured * 1.94384f, wander = Mathf.Sqrt(sum / Mathf.Max(1, n)), wanderMost = most, wheel = wheel / Mathf.Max(1, n) };
        r.line = string.Format(Inv, "B343 {0} rowed straight into a wind level {1:0.0}, the sails furled, {2}, {3}: {4:0.0} knots made good over {5:0} minutes (after {6:0} s); her heading off the wind {7:0.0} degrees rms, {8:0} at most; the rudder {9:0} degrees off amidships on average",
            d.name, wind, AtTheOars(players), SteeredSaid(by), r.knots, WanderMeasured / 60f, WanderSettle, r.wander, r.wanderMost, r.wheel);
        return r;
    }

    public static Rowed ShipTurnedByOarsAndWheel(BoatDesign d, int players = 1)
    {
        var (ship, rowers) = Manned(d, CalmSea(), 0f, players);
        Pull(rowers, 1f, 1f);
        ship.steer = 1f;
        var start = ship.body.position;
        float last = FlatYaw(ship), turned = 0f, t = 0f, far = 0f, fastest = 0f;
        int most = Mathf.RoundToInt(900f / Dt);
        for (int i = 0; i < most && Mathf.Abs(turned) < 360f; i++)
        {
            ship.Tick(Dt);
            t += Dt;
            float now = FlatYaw(ship);
            turned += Mathf.DeltaAngle(last, now);
            last = now;
            var at = ship.body.position - start;
            at.y = 0f;
            far = Mathf.Max(far, at.magnitude);
            fastest = Mathf.Max(fastest, Knots(ship));
        }
        var r = new Rowed { players = players, knots = fastest, turnTime = Mathf.Abs(turned) >= 360f ? t : -1f, turnWidth = 2f * far + d.length };
        r.line = string.Format(Inv, "B343 {0} in a calm from a standstill, {1} pulling every oar and the wheel hard over: round 360 degrees in {2:0} s, her middle wandering at most {3:0.0} m: she turns within {4:0} m, at most {5:0.0} knots",
            d.name, AtTheOars(players), r.turnTime, far, r.turnWidth, r.knots);
        return r;
    }

    public static Rowed ShipRowedUnderSail(BoatDesign d, float off, float wind = 2f, int players = 1)
    {
        SwellSaid(out var w);
        w.windStrength = wind;
        w.gusts = 0f;
        w.windToward = new Vector2(0f, 1f);
        var want = Quaternion.Euler(0f, off, 0f) * new Vector3(0f, 0f, -1f);
        var (ship, rowers) = Manned(d, SeaOf(w), Yaw(want), players);
        ship.time = TourClock;
        ship.wind = w.Wind;
        ship.step.SetAll(1f);
        Pull(rowers, 1f, 1f);
        var sails = ship.step.Sails;
        var r = new Rowed
        {
            players = players,
            knots = RowAlong(ship, want, RowSettle * 1.25f, ShipMeasured, () =>
        {
            foreach (var sail in sails) sail.sheet = Mathf.MoveTowards(sail.sheet, sail.BestSheet(), 40f * Dt);
            ship.bailing = ship.step.Bilge.Fill > 0.01f ? 2 : 0;
        })
        };
        r.line = string.Format(Inv, "B273 {0} {1:0} degrees off a wind level {2:0.0}, every sail set and {3} rowing: {4:0.0} knots made good along her heading",
            d.name, off, wind, AtTheOars(players), r.knots);
        return r;
    }

    public static Rowed ShipRowedInASwell(BoatDesign d, float off, float swell = HoldSwell, int players = 1)
    {
        SwellSaid(out var w);
        w.windStrength = 0f;
        w.gusts = 0f;
        w.swellHeight = swell;
        float a = off * Mathf.Deg2Rad;
        w.swellToward = new Vector2(-Mathf.Sin(a), -Mathf.Cos(a));
        var (ship, rowers) = Manned(d, SeaOf(w), 0f, players);
        ship.time = TourClock;
        ship.step.SetAll(0f);
        Pull(rowers, 1f, 1f);
        var r = new Rowed { players = players, knots = RowAlong(ship, Vector3.forward, RowSettle * 0.5f, RowMeasured) };
        r.dipShare = ship.step.Oars.Catches > 0 ? (float)ship.step.Oars.Dips / ship.step.Oars.Catches : 0f;
        r.line = string.Format(Inv, "B273 {0} rowed by {1} in a {2:0.0} m swell ({3:0} m long) from {4:0} degrees off her bow, no wind: {5:P0} of the blades in the water at mid-stroke ({6} strokes of every oar), {7:0.0} knots",
            d.name, AtTheOars(players), swell, w.swellLength, off, r.dipShare, ship.step.Oars.Catches, r.knots);
        return r;
    }

    public static readonly (string name, float wind, float swell)[] HeavySeas = { ("a 1 m swell", 0f, 1f), ("the fresh sea", 2f, 0f), ("a gale's sea", 4f, 0f), ("a great storm's sea", 5.5f, 0f) };
    public static readonly (string name, float off)[] SeaWays = { ("ahead", 0f), ("abeam", 90f), ("astern", 180f) };
    public static readonly (string name, float off)[] SailWays = { ("across", 90f), ("broad", 135f), ("running", 180f) };
    public enum Riding { Lying, Sailing, Rowed }
    public const float RideSettle = 60f, RideMeasured = 180f;

    public static readonly (string name, Vector3 at)[] Footing =
    {
        ("the wheel", ShipPlan.Helm),
        ("the bow", new Vector3(0f, ShipPlan.ForeDeck, ShipPlan.ForeDeckEnd - 1.5f)),
        ("the crow's nest", new Vector3(0f, ShipPlan.NestFloor, ShipPlan.MainMast.z)),
    };

    public sealed class Ride
    {
        public string line;
        public float rollRms, rollMost, pitchRms, pitchMost, heel, knots, total, portsUnder, portsDeepest, railUnder, water;
        public bool over;
        public float tPort = -1f, tRail = -1f, tWater = -1f, tOver = -1f, tHeel = -1f;
        public float[] tilt, speed, lurch;
    }

    static SeaWeather HeavyWeather(float wind, float swell)
    {
        SwellSaid(out var w);
        w.windStrength = wind;
        w.gusts = 0f;
        w.windToward = new Vector2(0f, 1f);
        w.swellToward = new Vector2(0f, 1f);
        if (swell > 0f || wind <= 0f) w.swellHeight = swell;
        return w;
    }

    static float Roll(CoreBody b) => Mathf.Atan2(b.Right.y, b.Up.y) * Mathf.Rad2Deg;
    static float Pitch(CoreBody b) => Mathf.Asin(Mathf.Clamp(b.Forward.y, -1f, 1f)) * Mathf.Rad2Deg;

    public static Ride ShipRides(BoatDesign d, int sea, float off, Riding riding, Vector3[] feet = null, float seconds = RideMeasured)
    {
        var (seaName, wind, swell) = HeavySeas[sea];
        var w = HeavyWeather(wind, swell);
        var want = Quaternion.Euler(0f, off, 0f) * new Vector3(0f, 0f, -1f);
        var (ship, rowers) = Manned(d, SeaOf(w), Yaw(want), riding == Riding.Rowed ? 1 : 0);
        ship.time = TourClock;
        ship.wind = w.Wind;
        ship.step.SetAll(riding == Riding.Sailing ? 1f : 0f);
        if (riding == Riding.Sailing) ship.body.velocity = ship.body.Forward * 3f;
        Pull(rowers, 1f, 1f);
        var sails = ship.step.Sails;
        var ports = new List<Vector3>(ShipPlan.OarPorts());
        var (gunPort, gunStar) = HullPlan.Gunwale();
        feet ??= new Vector3[0];
        var r = new Ride { tilt = new float[feet.Length], speed = new float[feet.Length], lurch = new float[feet.Length] };
        var last = new Vector3[feet.Length];
        double roll2 = 0, pitch2 = 0, heel = 0;
        int n = 0, under = 0, railed = 0;
        int settle = Mathf.RoundToInt(RideSettle / Dt), steps = settle + Mathf.RoundToInt(seconds / Dt);
        Vector3 from = Vector3.zero;
        for (int i = 0; i < steps; i++)
        {
            foreach (var sail in sails) sail.sheet = Mathf.MoveTowards(sail.sheet, sail.BestSheet(), 40f * Dt);
            ship.bailing = ship.step.Bilge.Fill > 0.01f ? 2 : 0;
            if (riding != Riding.Lying)
            {
                var fwd = Vector3.ProjectOnPlane(ship.body.Forward, Vector3.up).normalized;
                float error = Vector3.SignedAngle(fwd, want, Vector3.up);
                ship.steer = Mathf.Clamp(error / 25f - ship.body.angularVelocity.y * Mathf.Rad2Deg / 40f, -1f, 1f);
            }
            ship.Tick(Dt);
            float now = (i + 1) * Dt;
            Firsts(ship, ports, gunPort, gunStar, r, now);
            if (i == settle) from = ship.body.position;
            if (i < settle)
            {
                for (int f = 0; f < feet.Length; f++) last[f] = ship.body.GetPointVelocity(ship.body.TransformPoint(feet[f]));
                continue;
            }
            float ro = Roll(ship.body), pi = Pitch(ship.body);
            roll2 += ro * ro;
            pitch2 += pi * pi;
            heel += Mathf.Abs(ro);
            r.rollMost = Mathf.Max(r.rollMost, Mathf.Abs(ro));
            r.pitchMost = Mathf.Max(r.pitchMost, Mathf.Abs(pi));
            if (ship.body.Up.y < 0.17f) r.over = true;
            bool any = false;
            foreach (var p in ports)
            {
                var at = ship.body.TransformPoint(p + Vector3.down * ShipPlan.PortHigh * 0.5f);
                float deep = ship.sea.HeightAt(at) - at.y;
                if (deep > 0f) any = true;
                r.portsDeepest = Mathf.Max(r.portsDeepest, deep);
            }
            if (any) under++;
            bool wet = false;
            foreach (int v in gunPort) wet |= ship.water.DepthOf(v) > 0f;
            foreach (int v in gunStar) wet |= ship.water.DepthOf(v) > 0f;
            if (wet) railed++;
            r.water = Mathf.Max(r.water, ship.step.Bilge.Fill);
            for (int f = 0; f < feet.Length; f++)
            {
                var at = ship.body.TransformPoint(feet[f]);
                var v = ship.body.GetPointVelocity(at);
                var floor = ship.body.TransformDirection(Vector3.up);
                r.tilt[f] = Mathf.Max(r.tilt[f], Vector3.Angle(floor, Vector3.up));
                var drift = ship.body.velocity;
                drift.y = 0f;
                r.speed[f] = Mathf.Max(r.speed[f], (v - drift).magnitude);
                r.lurch[f] = Mathf.Max(r.lurch[f], (v - last[f]).magnitude / Dt / HullWater.Gravity);
                last[f] = v;
            }
            n++;
        }
        r.rollRms = Mathf.Sqrt((float)(roll2 / n));
        r.pitchRms = Mathf.Sqrt((float)(pitch2 / n));
        r.heel = (float)(heel / n);
        r.portsUnder = (float)under / n;
        r.railUnder = (float)railed / n;
        var moved = ship.body.position - from;
        moved.y = 0f;
        r.knots = Vector3.Dot(moved, want) / seconds * 1.94384f;
        string how = riding == Riding.Lying ? "lying still, no sail" : riding == Riding.Sailing ? "every sail set, steered" : "rowed by one player, steered";
        string way = riding == Riding.Sailing ? string.Format(Inv, "{0:0} degrees off the wind", off) : string.Format(Inv, "the sea {0}", off == 0f ? "ahead" : off == 90f ? "abeam" : "astern");
        r.line = string.Format(Inv, "B277 {0} in {1} ({2:0.0} m significant), {3}, {4}: roll {5:0.0} deg rms, {6:0.0} at most; pitch {7:0.0} rms, {8:0.0} at most; heel {9:0.0} on average; a lee oar port's sill under the sea {10:P0} of the time (at most {11:0.00} m under); the rail under {12:P0}; at most {13:P0} water in her; {14:0.0} knots{15}; first (s from laid): heeled past 20 {16}, a port under {17}, the rail under {18}, water in her {19}, over {20}",
            d.name, seaName, SeaOf(w).waves.SignificantHeight, how, way, r.rollRms, r.rollMost, r.pitchRms, r.pitchMost, r.heel, r.portsUnder, Mathf.Max(0f, r.portsDeepest), r.railUnder, r.water, r.knots, r.over ? "; SHE WENT OVER" : "",
            Said(r.tHeel), Said(r.tPort), Said(r.tRail), Said(r.tWater), Said(r.tOver));
        return r;
    }

    static string Said(float t) => t < 0f ? "never" : t.ToString("0", Inv);

    static void Firsts(CoreBoat ship, List<Vector3> ports, int[] gunPort, int[] gunStar, Ride r, float now)
    {
        if (r.tHeel < 0f && Mathf.Abs(Roll(ship.body)) > 20f) r.tHeel = now;
        if (r.tPort < 0f)
            foreach (var p in ports)
            {
                var at = ship.body.TransformPoint(p + Vector3.down * ShipPlan.PortHigh * 0.5f);
                if (ship.sea.HeightAt(at) > at.y) { r.tPort = now; break; }
            }
        if (r.tRail < 0f)
        {
            foreach (int v in gunPort) if (ship.water.DepthOf(v) > 0f) r.tRail = now;
            foreach (int v in gunStar) if (ship.water.DepthOf(v) > 0f) r.tRail = now;
        }
        if (r.tWater < 0f && ship.step.Bilge.Fill > 0.01f) r.tWater = now;
        if (r.tOver < 0f && ship.body.Up.y < 0.17f) r.tOver = now;
    }

    public const float SettingSail = 30f, LyingFirst = 30f, WarnMeasured = 300f;

    public static string ShipWarns(BoatDesign d, float wind, float off = 90f)
    {
        var w = HeavyWeather(wind, 0f);
        var want = Quaternion.Euler(0f, off, 0f) * new Vector3(0f, 0f, -1f);
        var (ship, _) = Manned(d, SeaOf(w), Yaw(want), 0);
        ship.time = TourClock;
        ship.wind = w.Wind;
        var all = ship.step.Sails;
        var (gp, gs) = HullPlan.Gunwale();
        int lie = Mathf.RoundToInt(LyingFirst / Dt), steps = lie + Mathf.RoundToInt(WarnMeasured / Dt), window = Mathf.RoundToInt(10f / Dt);
        var rolls = new float[steps];
        float t20 = -1f, tRoll20 = -1f, tRail = -1f, over = -1f, nearest = float.MaxValue;
        double run = 0, steady = 0, clear = 0;
        int counted = 0, under = 0;
        for (int i = 0; i < steps && over < 0f; i++)
        {
            float t = (i - lie + 1) * Dt;
            ship.step.SetAll(i < lie ? 0f : Mathf.Clamp01(t / SettingSail));
            foreach (var sail in all) sail.sheet = Mathf.MoveTowards(sail.sheet, sail.BestSheet(), 40f * Dt);
            ship.bailing = ship.step.Bilge.Fill > 0.01f ? 2 : 0;
            var fwd = Vector3.ProjectOnPlane(ship.body.Forward, Vector3.up).normalized;
            float error = Vector3.SignedAngle(fwd, want, Vector3.up);
            ship.steer = Mathf.Clamp(error / 25f - ship.body.angularVelocity.y * Mathf.Rad2Deg / 40f, -1f, 1f);
            ship.Tick(Dt);
            float roll = Roll(ship.body);
            rolls[i] = roll;
            run += roll;
            if (i >= window) run -= rolls[i - window];
            if (i < lie) continue;
            float lean = (float)(run / window);
            if (t20 < 0f && Mathf.Abs(lean) > 20f) t20 = t;
            if (tRoll20 < 0f && Mathf.Abs(roll) > 20f && roll * lean > 0f && t > SettingSail * 0.5f) tRoll20 = t;
            float deepest = float.MinValue;
            foreach (int v in gp) deepest = Mathf.Max(deepest, ship.water.DepthOf(v));
            foreach (int v in gs) deepest = Mathf.Max(deepest, ship.water.DepthOf(v));
            if (tRail < 0f && deepest > 0f) tRail = t;
            if (ship.body.Up.y < 0.17f) over = t;
            if (t > WarnMeasured - 180f)
            {
                steady += roll;
                clear += -deepest;
                nearest = Mathf.Min(nearest, -deepest);
                if (deepest > 0f) under++;
                counted++;
            }
        }
        float n = Mathf.Max(1, counted);
        string gap = tRail < 0f ? "the rail never under" : tRoll20 < 0f ? string.Format(Inv, "the rail under {0:0} s after sail was set, before she rolled past 20", tRail) : string.Format(Inv, "the rail under {0:0} s after she first rolled past 20 to leeward", tRail - tRoll20);
        return string.Format(Inv, "B281 {0} all sail set over {1:0} s, {2:0} degrees off a wind level {3:0.0} ({4:0.0} m sea): leaning {5:0.0} degrees on average over the last 3 minutes; the lowest point of her rail {6:0.00} m over the sea on average, {7:0.00} at the least, under {8:P0} of the time; first rolled past 20 to leeward {9} s after sail was set, her lean (over 10 s) past 20 {10}; {11}{12}",
            d.name, SettingSail, off, wind, SeaOf(w).waves.SignificantHeight, Mathf.Abs((float)(steady / n)), clear / n, nearest, under / n, Said(tRoll20), Said(t20), gap, over >= 0f ? string.Format(Inv, "; SHE WENT OVER at {0:0} s", over) : "");
    }

    public static Ride ShipSailsInto(BoatDesign d, float wind, string sails, float off, float seconds = 240f)
    {
        var w = HeavyWeather(wind, 0f);
        var want = Quaternion.Euler(0f, off, 0f) * new Vector3(0f, 0f, -1f);
        var (ship, _) = Manned(d, SeaOf(w), Yaw(want), 0);
        ship.time = TourClock;
        ship.wind = w.Wind;
        var all = ship.step.Sails;
        all[0].set = sails.Contains("m") ? 1f : 0f;
        all[1].set = sails.Contains("f") ? 1f : 0f;
        all[2].set = sails.Contains("a") ? 1f : 0f;
        ship.body.velocity = ship.body.Forward * 3f;
        var ports = new List<Vector3>(ShipPlan.OarPorts());
        var (gunPort, gunStar) = HullPlan.Gunwale();
        var r = new Ride();
        float most = 0f, fastest = 0f, rudder = 0f, held = 0f, through = 0f;
        double sum = 0;
        int window = Mathf.RoundToInt(10f / Dt);
        var back = ship.body.position;
        for (int i = 0; i < Mathf.RoundToInt(seconds / Dt) && r.tOver < 0f; i++)
        {
            foreach (var sail in all) sail.sheet = Mathf.MoveTowards(sail.sheet, sail.BestSheet(), 40f * Dt);
            ship.bailing = ship.step.Bilge.Fill > 0.01f ? 2 : 0;
            var fwd = Vector3.ProjectOnPlane(ship.body.Forward, Vector3.up).normalized;
            float error = Vector3.SignedAngle(fwd, want, Vector3.up);
            ship.steer = Mathf.Clamp(error / 25f - ship.body.angularVelocity.y * Mathf.Rad2Deg / 40f, -1f, 1f);
            ship.Tick(Dt);
            Firsts(ship, ports, gunPort, gunStar, r, (i + 1) * Dt);
            most = Mathf.Max(most, Mathf.Abs(Roll(ship.body)));
            fastest = Mathf.Max(fastest, Knots(ship));
            rudder = Mathf.Max(rudder, Mathf.Abs(ship.step.Rudder.angle));
            sum += Vector3.Dot(ship.body.velocity - ship.water.WaterVelocity, ship.body.Forward);
            if ((i + 1) % window == 0)
            {
                if (i + 1 > window) through = Mathf.Max(through, (float)(sum / window) * 1.94384f);
                sum = 0;
                var gone = ship.body.position - back;
                gone.y = 0f;
                if (i + 1 > window) held = Mathf.Max(held, gone.magnitude / 10f * 1.94384f);
                back = ship.body.position;
            }
        }
        r.rollMost = most;
        r.knots = through;
        r.total = held;
        r.line = string.Format(Inv, "B277 {0} {1}, {2:0} degrees off a wind level {3:0.0} ({4:0.0} m sea), steered, {5:0} s: rolled at most {6:0} degrees, {15:0.0} knots through the water at the fastest over 10 s ({14:0.0} over the ground, {7:0.0} for a moment on a wave), the rudder at most {8:0} degrees; first (s): heeled past 20 {9}, a port under {10}, the rail under {11}, water in her {12}, over {13}",
            d.name, SetsSaid(sails), off, wind, SeaOf(w).waves.SignificantHeight, seconds, most, fastest, rudder, Said(r.tHeel), Said(r.tPort), Said(r.tRail), Said(r.tWater), Said(r.tOver), held, through);
        return r;
    }

    public static string ShipUnderEachSet(BoatDesign d, int sea, string sails, float windOver = -1f)
    {
        var (seaName, wind, swell) = HeavySeas[sea];
        if (windOver >= 0f)
        {
            wind = windOver;
            seaName = string.Format(Inv, "a wind level {0:0.0}'s sea", windOver);
        }
        var w = HeavyWeather(wind, swell);
        var want = Quaternion.Euler(0f, 90f, 0f) * new Vector3(0f, 0f, -1f);
        var (ship, _) = Manned(d, SeaOf(w), Yaw(want), 0);
        ship.time = TourClock;
        ship.wind = w.Wind;
        var all = ship.step.Sails;
        all[0].set = sails.Contains("m") ? 1f : 0f;
        all[1].set = sails.Contains("f") ? 1f : 0f;
        all[2].set = sails.Contains("a") ? 1f : 0f;
        ship.body.velocity = ship.body.Forward * 3f;
        double heel = 0, signed = 0, clear = 0;
        float most = 0f, strain = 0f, nearest = float.MaxValue;
        int under = 0;
        var (gp, gs) = HullPlan.Gunwale();
        int n = 0, settle = Mathf.RoundToInt(240f / Dt), steps = settle + Mathf.RoundToInt(RideMeasured / Dt);
        for (int i = 0; i < steps; i++)
        {
            foreach (var sail in all) sail.sheet = Mathf.MoveTowards(sail.sheet, sail.BestSheet(), 40f * Dt);
            ship.bailing = ship.step.Bilge.Fill > 0.01f ? 2 : 0;
            var fwd = Vector3.ProjectOnPlane(ship.body.Forward, Vector3.up).normalized;
            float error = Vector3.SignedAngle(fwd, want, Vector3.up);
            ship.steer = Mathf.Clamp(error / 25f - ship.body.angularVelocity.y * Mathf.Rad2Deg / 40f, -1f, 1f);
            ship.Tick(Dt);
            if (i < settle) continue;
            float ro = Roll(ship.body);
            heel += Mathf.Abs(ro);
            signed += ro;
            most = Mathf.Max(most, Mathf.Abs(ro));
            strain = Mathf.Max(strain, ship.step.MastStrain);
            float deepest = float.MinValue;
            foreach (int v in gp) deepest = Mathf.Max(deepest, ship.water.DepthOf(v));
            foreach (int v in gs) deepest = Mathf.Max(deepest, ship.water.DepthOf(v));
            clear += -deepest;
            nearest = Mathf.Min(nearest, -deepest);
            if (deepest > 0f) under++;
            n++;
        }
        return string.Format(Inv, "B277 {0} {1}, across {2} (wind level {3:0.0}): heeled {4:+0.0;-0.0;0.0} deg to leeward on average (the sea's roll {5:0.0} on average either way, {6:0.0} at most); the lowest point of her rail {9:0.00} m over the sea on average, {10:0.00} at the least, under {11:P0} of the time; the masts' strain at most {7:P0}{8}",
            d.name, SetsSaid(sails), seaName, wind, -signed / n, heel / n, most, strain, ship.step.MastBroken ? "; A MAST BROKE" : "", clear / n, nearest, (float)under / n);
    }

    public static string ShipRollsInStillWater(BoatDesign d, float from = 10f)
    {
        var ship = ShipAfloat(d, new OpenSea(new SeaWaves()), 0f);
        Run(ship, 20f);
        ship.body.rotation = Quaternion.Euler(0f, 0f, from);
        ship.body.velocity = Vector3.zero;
        ship.body.angularVelocity = Vector3.zero;
        var peaks = new List<(float t, float roll)>();
        float t = 0f, before = Roll(ship.body), was = 0f;
        var crossings = new List<float>();
        float lastPeak = Mathf.Abs(before);
        float slope = 0f;
        for (int i = 0; i < Mathf.RoundToInt(120f / Dt); i++)
        {
            ship.Tick(Dt);
            t += Dt;
            float now = Roll(ship.body), s = now - before;
            if (slope != 0f && Mathf.Sign(s) != Mathf.Sign(slope)) peaks.Add((t, Mathf.Abs(before)));
            if (Mathf.Sign(now) != Mathf.Sign(before) && before != 0f) crossings.Add(t);
            slope = s;
            was = before;
            before = now;
        }
        float period = crossings.Count >= 3 ? (crossings[crossings.Count - 1] - crossings[0]) / ((crossings.Count - 1) * 0.5f) : -1f;
        var tops = peaks.FindAll(p => p.roll > 0.05f);
        string each = string.Join(", ", tops.GetRange(0, Mathf.Min(8, tops.Count)).ConvertAll(p => p.roll.ToString("0.0", Inv)));
        float halfAfter = -1f;
        foreach (var p in tops) if (p.roll <= from * 0.5f) { halfAfter = p.t; break; }
        float gm = ShipRightingArm(d, 5f) / Mathf.Sin(5f * Mathf.Deg2Rad);
        return string.Format(Inv, "B277 {0} heeled {1:0} degrees in still water and let go: rolls with a period of {2:0.0} s; each swing's top {3} degrees; half her heel gone after {4:0} s; her metacentric height (from the righting arm at 5 degrees) {5:0.00} m",
            d.name, from, period, each, halfAfter, gm);
    }

    public struct Flooded { public float water, lower, trim, roll, overFloor, deepestOverFloor, freeboard; }

    public static Flooded ShipWithWater(BoatDesign d, float m3)
    {
        var ship = ShipAfloat(d, new OpenSea(new SeaWaves()), 0f);
        ship.crew.Clear();
        Run(ship, 30f);
        float dry = ship.body.position.y;
        ship.step.Bilge.Pour(m3);
        Run(ship, 60f);
        double y = 0, trim = 0, roll = 0, deep = 0;
        int n = 0;
        Run(ship, 10f, () => { y += ship.body.position.y; trim += Pitch(ship.body); roll += Roll(ship.body); n++; });
        var b = ship.step.Bilge;
        float surface = b.Floored ? b.Depth : Mathf.Max(0f, b.Surface.height - ShipPlan.LowerDeck);
        float deepest = b.Floored ? b.DeepestOverFloor(ship.body.InverseTransformDirection(Vector3.down)) : surface;
        float at = (float)(y / n);
        var edge = ship.body.position + ship.body.rotation * new Vector3(HullPlan.HalfWidthAt(d, 0f, ShipPlan.MainDeck), ShipPlan.MainDeck, 0f);
        return new Flooded { water = b.Water, lower = dry - at, trim = (float)(trim / n), roll = (float)(roll / n), overFloor = surface, deepestOverFloor = deepest, freeboard = edge.y };
    }

    public struct Sinking { public float water, hold, farthest, deepest, fastest, heel; public string line; }

    public static Sinking ShipSinks(BoatDesign d, float m3, float seconds = 120f)
    {
        var ship = ShipAfloat(d, new OpenSea(new SeaWaves()), 0f);
        ship.crew.Clear();
        Run(ship, 20f);
        var b = ship.step.Bilge;
        var at = ship.body.position;
        b.Pour(m3 < 0f ? b.Hold : m3);
        var s = new Sinking { hold = b.Hold };
        Run(ship, seconds, () =>
        {
            var p = ship.body.position;
            var flat = new Vector2(p.x - at.x, p.z - at.z).magnitude;
            s.farthest = float.IsFinite(flat) && float.IsFinite(s.farthest) ? Mathf.Max(s.farthest, flat) : float.NaN;
            s.deepest = float.IsFinite(p.y) && float.IsFinite(s.deepest) ? Mathf.Min(s.deepest, p.y - at.y) : float.NaN;
            s.fastest = float.IsFinite(ship.body.velocity.magnitude) ? Mathf.Max(s.fastest, ship.body.velocity.magnitude) : float.PositiveInfinity;
            s.heel = Mathf.Max(s.heel, Vector3.Angle(ship.body.Up, Vector3.up));
        });
        s.water = b.Water;
        s.line = string.Format(Inv, "B372 {0} with {1:0} m3 poured in (she holds {2:0}): after {3:0} s {4:0} m3 in her, {5:0.0} m at most from where she filled, {6:0.0} m down at most, {7:0.0} m/s at most, heeled {8:0} degrees at most",
            d.name, m3 < 0f ? s.hold : m3, s.hold, seconds, s.water, s.farthest, -s.deepest, s.fastest, s.heel);
        return s;
    }

    static float ShipRightingArm(BoatDesign d, float heel)
    {
        var ship = ShipAfloat(d, new OpenSea(new SeaWaves()), 0f);
        Run(ship, 20f);
        ship.body.rotation = Quaternion.Euler(0f, 0f, heel);
        ship.body.velocity = Vector3.zero;
        ship.body.angularVelocity = Vector3.zero;
        double turn = 0;
        int n = 0;
        for (int i = 0; i < 4; i++)
        {
            ship.body.rotation = Quaternion.Euler(0f, 0f, heel);
            ship.body.angularVelocity = Vector3.zero;
            ship.Tick(Dt);
            turn += ship.water.Torque.z;
            n++;
        }
        return Mathf.Abs((float)(turn / n)) / (ship.body.mass * HullWater.Gravity);
    }

    public static string ShipWhereTheWaterMeets(BoatDesign d)
    {
        float sill = float.MaxValue, half = 0f;
        foreach (var p in ShipPlan.OarPorts())
            if (p.y - ShipPlan.PortHigh * 0.5f < sill)
            {
                sill = p.y - ShipPlan.PortHigh * 0.5f;
                half = Mathf.Abs(p.x);
            }
        float over = sill - ShipPlan.Waterline;
        float edge = HullPlan.HalfWidthAt(d, 0f, ShipPlan.MainDeck), deckOver = ShipPlan.MainDeck - ShipPlan.Waterline;
        float rail = HullPlan.HalfWidth(d, 0f), railOver = -ShipPlan.Waterline;
        float Angle(float up, float out_) => Mathf.Atan2(up, out_) * Mathf.Rad2Deg;
        return string.Format(Inv, "B277 {0} in still water, heeled (no heave): the lowest oar port's sill {1:0.00} m over the water, {2:0.0} m out, meets it at about {3:0} degrees; the main deck's edge ({4:0.00} m over, {5:0.0} out) at about {6:0}; the gunwale's top ({7:0.00} m over, {8:0.0} out) at about {9:0}",
            d.name, over, half, Angle(over, half), deckOver, edge, Angle(deckOver, edge), railOver, rail, Angle(railOver, rail));
    }

    public static string RaftFeels(int sea, float off)
    {
        var (seaName, wind, swell) = HeavySeas[sea];
        var w = HeavyWeather(wind, swell);
        var want = Quaternion.Euler(0f, off, 0f) * new Vector3(0f, 0f, -1f);
        var boat = Raft(SeaOf(w), Vector3.zero, Yaw(want), out _);
        boat.time = TourClock;
        boat.wind = w.Wind;
        boat.step.Sail.set = 0f;
        boat.LayOnSea();
        var foot = new Vector3(0f, 0f, 0f);
        float tilt = 0f, speed = 0f, lurch = 0f;
        var last = Vector3.zero;
        int settle = Mathf.RoundToInt(RideSettle / Dt), steps = settle + Mathf.RoundToInt(RideMeasured / Dt);
        for (int i = 0; i < steps; i++)
        {
            boat.Tick(Dt);
            var v = boat.body.GetPointVelocity(boat.body.TransformPoint(foot));
            if (i >= settle)
            {
                tilt = Mathf.Max(tilt, Vector3.Angle(boat.body.Up, Vector3.up));
                var drift = boat.body.velocity;
                drift.y = 0f;
                speed = Mathf.Max(speed, (v - drift).magnitude);
                lurch = Mathf.Max(lurch, (v - last).magnitude / Dt / HullWater.Gravity);
            }
            last = v;
        }
        return string.Format(Inv, "B277 the raft in {0}, the sea {1}, lying still: its deck tilts at most {2:0.0} degrees, moves at most {3:0.00} m/s under the feet, lurches at most {4:0.00} g",
            seaName, off == 0f ? "ahead" : off == 90f ? "abeam" : "astern", tilt, speed, lurch);
    }

    public static string ShipFeels(BoatDesign d, int sea, float off)
    {
        var feet = new Vector3[Footing.Length];
        for (int f = 0; f < feet.Length; f++) feet[f] = Footing[f].at;
        var r = ShipRides(d, sea, off, Riding.Lying, feet);
        var parts = new List<string>();
        for (int f = 0; f < feet.Length; f++)
            parts.Add(string.Format(Inv, "{0}: tilts at most {1:0.0} degrees, moves at most {2:0.00} m/s, lurches at most {3:0.00} g", Footing[f].name, r.tilt[f], r.speed[f], r.lurch[f]));
        return string.Format(Inv, "B277 {0} in {1}, the sea {2}, lying still, what a walker feels: {3}", d.name, HeavySeas[sea].name, off == 0f ? "ahead" : off == 90f ? "abeam" : "astern", string.Join("; ", parts));
    }

    public static BoatDesign AsToday(BoatDesign d)
    {
        d.sailLean = 0f;
        d.portLeak = 0f;
        d.portsShutThemselves = false;
        return d;
    }

    public static string ShipPortsInASea(BoatDesign d, int sea, float off, bool shutThemselves, bool rowed)
    {
        d.portsShutThemselves = shutThemselves;
        var (seaName, wind, swell) = HeavySeas[sea];
        var w = HeavyWeather(wind, swell);
        var want = Quaternion.Euler(0f, off, 0f) * new Vector3(0f, 0f, -1f);
        var (ship, rowers) = Manned(d, SeaOf(w), Yaw(want), rowed ? 1 : 0);
        ship.time = TourClock;
        ship.wind = w.Wind;
        ship.step.SetAll(0f);
        Pull(rowers, 1f, 1f);
        int settle = Mathf.RoundToInt(60f / Dt), steps = settle + Mathf.RoundToInt(60f / Dt), shut = 0;
        float before = 0f, filled = 0f;
        var from = Vector3.zero;
        for (int i = 0; i < steps; i++)
        {
            if (rowed)
            {
                var fwd = Vector3.ProjectOnPlane(ship.body.Forward, Vector3.up).normalized;
                float error = Vector3.SignedAngle(fwd, want, Vector3.up);
                ship.steer = Mathf.Clamp(error / 25f - ship.body.angularVelocity.y * Mathf.Rad2Deg / 40f, -1f, 1f);
            }
            ship.Tick(Dt);
            if (i == settle)
            {
                before = ship.step.PortsWater;
                from = ship.body.position;
            }
            if (i < settle) continue;
            if (ship.step.PortsShut) shut++;
            filled = Mathf.Max(filled, ship.step.Bilge.Fill);
        }
        var moved = ship.body.position - from;
        moved.y = 0f;
        return string.Format(Inv, "B280 {0} in {1}, the sea {2}, {3}, the lids {4}: {5:0.00} m3 of water in through the ports in a minute, at most {6:P1} water in her; the lids shut {7:P0} of the minute (the oars worked {8:P0}); {9:0.0} knots",
            d.name, seaName, off == 0f ? "ahead" : off == 90f ? "abeam" : "astern", rowed ? "rowed by one player" : "lying still", shutThemselves ? "shutting themselves" : "left open",
            ship.step.PortsWater - before, filled, (float)shut / (steps - settle), 1f - (float)shut / (steps - settle), Vector3.Dot(moved, want) / 60f * 1.94384f);
    }

    public sealed class Righting
    {
        public float waterline, portsOver, backUnder5, rolledTo, water;
        public readonly List<float> each5 = new List<float>();
        public string line;
    }

    public static Righting ShipRights(float from = 40f, float seconds = 60f)
    {
        var d = BoatDesign.Ship;
        var sea = new OpenSea(new SeaWaves());
        var ship = ShipAfloat(d, sea, 0f);
        Run(ship, 30f);
        var r = new Righting { waterline = -ship.body.position.y };
        float lowest = float.MaxValue;
        foreach (var p in ShipPlan.OarPorts()) lowest = Mathf.Min(lowest, p.y - ShipPlan.PortHigh * 0.5f);
        r.portsOver = lowest - r.waterline;
        ship.body.rotation = Quaternion.Euler(0f, 0f, from);
        ship.body.velocity = Vector3.zero;
        ship.body.angularVelocity = Vector3.zero;
        r.backUnder5 = -1f;
        float t = 0f, next = 5f, least = 0f;
        bool crossed = false;
        Run(ship, seconds, () =>
        {
            float roll = Mathf.Atan2(ship.body.Right.y, ship.body.Up.y) * Mathf.Rad2Deg;
            if (roll * from < 0f) crossed = true;
            if (crossed && Mathf.Abs(roll) > Mathf.Abs(least) && roll * from < 0f) least = roll;
            if (r.backUnder5 < 0f && Mathf.Abs(roll) < 5f) r.backUnder5 = t;
            if (t >= next)
            {
                r.each5.Add(roll);
                next += 5f;
            }
            r.water = Mathf.Max(r.water, ship.step.Bilge.Fill);
            t += Dt;
        });
        r.rolledTo = least;
        r.line = string.Format(Inv, "B260 the ship in still water: her waterline at {0:0.00} m from the gunwale's middle (the plan {1:0.00}), the lowest oar port's sill {2:0.00} m over it; let go heeled {3:0} degrees: under 5 degrees after {4:0.0} s, over the other way to {5:0.0}, every 5 s {6} degrees; at most {7:P0} water",
            r.waterline, ShipPlan.Waterline, r.portsOver, from, r.backUnder5, r.rolledTo, string.Join(", ", r.each5.ConvertAll(x => x.ToString("0.0", Inv))), r.water);
        return r;
    }


    public static string SaidWet(Feel f) => Said(f) + string.Format(Inv, "; {0:0.000} m3 in her before she was emptied and held there, {1:0.000} at most while held{2}", f.waterBefore, f.waterMost, f.overAt >= 0f ? string.Format(Inv, ", OVER at {0:0} s", f.overAt) : "");

    public static string Said(Feel f) => string.Format(Inv, "H02 swell {0}: roll {1:0.00} deg rms ({2:0.0} at most), pitch {3:0.00} deg rms ({4:0.0} at most)", f.name, f.rollRms, f.rollMost, f.pitchRms, f.pitchMost);

    public static string Said(Way w) => string.Format(Inv, "B112 {0}: {1:0.00} m/s down the wind, {2:0.00} across it, heading {3:0} degrees off the wind at the end", w.name, w.down, w.across, w.heading);

    public const float CrossingMost = 7200f, Arrives = 60f, WindEvery = 10f, OffHome = 60f, TurnsWithin = 80f;

    public static List<Vector3> CrossingWay(int seed, bool outbound)
    {
        var home = HomeWater(seed);
        var marks = IslandPlan.Forest(seed).tall.Approach(new Vector2(home.x, home.z));
        var way = new List<Vector3>(marks.Count + 1);
        foreach (var m in marks) way.Add(new Vector3(m.x, 0f, m.y));
        if (outbound) return way;
        way.Reverse();
        way.RemoveAt(0);
        way.Add(home);
        return way;
    }

    public static float Length(Vector3 from, List<Vector3> way)
    {
        float sum = 0f;
        var at = from;
        foreach (var m in way)
        {
            sum += Flat(at, m);
            at = m;
        }
        return sum;
    }

    public enum Craft { RaftWoven, CanoePaddled, CanoePaddledAndSailed }

    public static string Name(Craft c) => c switch
    {
        Craft.RaftWoven => "the raft under the woven sail",
        Craft.CanoePaddled => "the village canoe paddled",
        _ => "the village canoe paddled and sailed",
    };

    public sealed class Crossing
    {
        public int seed;
        public Craft craft;
        public bool outbound, arrived, capsized, snapped;
        public float time, closest, start, wind, tilt, strain;
        public double from;
        public Vector3 end;
        public string line;
    }

    public static Vector3 HomeWater(int seed)
    {
        var home = IslandPlan.Home(seed);
        var way = new Vector3(home.villageWay.x, 0f, home.villageWay.y).normalized;
        return new Vector3(home.DockHead.x, 0f, home.DockHead.y) + way * OffHome;
    }

    public static Vector3 ForestWater(int seed)
    {
        var t = IslandPlan.Forest(seed).tall;
        return new Vector3(t.landingWater.x, 0f, t.landingWater.y);
    }

    static CoreBoat Afloat(Craft craft, OpenSea sea, Vector3 at, float yaw)
    {
        if (craft == Craft.RaftWoven)
        {
            var raft = Raft(sea, at, yaw, out _);
            raft.Fit(SailCloth.Woven);
            raft.step.Sail.set = 1f;
            return raft;
        }
        var d = BoatDesign.Canoe;
        var canoe = new CoreBoat(d, sea, at, yaw);
        canoe.Outrigger();
        canoe.crew.Add(new Hand { Place = new Vector3(0f, 0f, -d.length * 0.25f), HasTiller = true, High = Rest.SitHigh });
        canoe.row = 1f;
        canoe.step.Sail.set = craft == Craft.CanoePaddledAndSailed ? 1f : 0f;
        canoe.Weigh();
        return canoe;
    }

    public static string SeaSaid(CrossingSea crossing, Vector3 place, double world)
    {
        var w = crossing.At(place, world);
        return string.Format(Inv, "T28 {0:0.0} {1:0} {2:0}: the wind level {3:0.00} toward {4:0} deg, the sea's level {5:0.00}, the waves {6:0.00} m, the swell {7:0.00} m",
            world, place.x, place.z, w.windStrength, Bearing(w.windToward), w.SeaStrength, crossing.sea.waves.SignificantHeight, w.swellHeight);
    }

    static float Bearing(Vector2 v) => Mathf.Repeat(Mathf.Atan2(v.x, v.y) * Mathf.Rad2Deg, 360f);

    public static (Crossing there, Crossing home) Both(int seed, Craft craft, double world = TourClock, float most = CrossingMost)
    {
        var o = Cross(seed, true, craft, world, most);
        return (o, Cross(seed, false, craft, HomeFrom(o), most));
    }

    public static double HomeFrom(Crossing there) => there.from + there.time;

    public static Crossing Cross(int seed, bool outbound, Craft craft = Craft.RaftWoven, double world = TourClock, float most = CrossingMost)
    {
        var from = outbound ? HomeWater(seed) : ForestWater(seed);
        var to = outbound ? ForestWater(seed) : HomeWater(seed);
        var marks = CrossingWay(seed, outbound);
        int markAt = 0;
        var crossing = new CrossingSea(seed, PaceSettings.Default);
        crossing.At(from, world);
        crossing.Ahead(from, world);
        var boat = Afloat(craft, crossing.sea, from, Yaw(marks[0] - from));
        boat.time = world;
        boat.LayOnSea();
        var r = new Crossing { seed = seed, craft = craft, outbound = outbound, from = world, start = Length(from, marks), closest = Flat(from, to) };
        var track = Vector3.zero;
        float time = 0f, next = 0f, windSum = 0f;
        int winds = 0;
        while (time < most)
        {
            if (time >= next)
            {
                next += WindEvery;
                crossing.Ahead(boat.body.position, boat.time + WindEvery);
                windSum += crossing.weather.windStrength;
                winds++;
            }
            boat.wind = crossing.Blend(boat.time);
            if (markAt < marks.Count - 1 && Flat(boat.body.position, marks[markAt]) <= TurnsWithin) markAt++;
            Helm(boat, marks[markAt], ref track);
            boat.Tick(Dt);
            time += Dt;
            float tipped = Tipped(boat.body);
            r.tilt = Mathf.Max(r.tilt, tipped);
            if (tipped > 90f)
            {
                r.capsized = true;
                break;
            }
            if (boat.BeamSnapped)
            {
                r.snapped = true;
                break;
            }
            float left = Flat(boat.body.position, to);
            r.closest = Mathf.Min(r.closest, left);
            if (left <= Arrives)
            {
                r.arrived = true;
                break;
            }
        }
        r.time = time;
        r.end = boat.body.position;
        r.wind = winds > 0 ? windSum / winds : 0f;
        r.strain = boat.mostStrain;
        int t = (int)time;
        r.line = string.Format(Inv, "B155 seed {0} {1}, {2}, from {11:0} s of the world: {3} | {4:0} m to go at the start by the way round, {5:0} m at the closest, the wind level {6:0.0} on average, tilted {7:0} deg at most{10} | ended at ({8:0}, {9:0})",
            seed, outbound ? "out to the forest island" : "home to the village", Name(craft),
            r.capsized ? string.Format(Inv, "capsized after {0:0} min", time / 60f) : r.snapped ? string.Format(Inv, "a boom snapped after {0:0} min", time / 60f) : r.arrived ? string.Format(Inv, "arrived in {0:0} min {1:00} s ({2:0.00} m/s made good)", t / 60, t % 60, (r.start - Arrives) / Mathf.Max(time, 1f)) : string.Format(Inv, "not arrived in {0:0} min", time / 60f),
            r.start, r.closest, r.wind, r.tilt, r.end.x, r.end.z, boat.lashed.Count > 0 ? string.Format(Inv, ", the outrigger's booms at most {0:0.00} of their strength", r.strain) : "", world);
        return r;
    }
}
