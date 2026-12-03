using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// The tour, run by the game itself in a build (tools/check/tour.mjs): started with "-tour <file>" ("-tour-quick" for
// three stretches), it plays the same stretches as the old Editor tour did, through the same Probe, and writes a
// line of numbers for each, then quits. The game clock is scripted (GameClock.UseScript, D17): a fixed step a frame
// from a fixed start, one physics step a frame times the multiplier ("-tour-times <x>"), so the game runs as fast as
// it can draw and every run takes the same steps: no Editor, no clock to wait on. A played build is wrecked at the
// start, as the tour wants.
public class TourRunner : MonoBehaviour
{
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public static bool Active { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void ScriptedFromTheFirstFrame()
    {
        var args = System.Environment.GetCommandLineArgs();
        if (System.Array.IndexOf(args, "-tour") < 0) return;
        float times = 1f;
        for (int i = 0; i + 1 < args.Length; i++)
            if (args[i] == "-tour-times") float.TryParse(args[i + 1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out times);
        GameClock.SetMultiplier(times);
        GameClock.ScriptSteps();
    }

    string file;
    bool quick;
    int errors;
    readonly List<string> lines = new();

    void Start()
    {
        var args = System.Environment.GetCommandLineArgs();
        for (int i = 0; i + 1 < args.Length; i++) if (args[i] == "-tour") file = args[i + 1];
        quick = System.Array.IndexOf(args, "-tour-quick") >= 0;
        if (file == null) { enabled = false; return; }
        Active = true;
        Application.runInBackground = true;
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = -1;
        Application.logMessageReceived += (text, stack, type) => { if (type == LogType.Error || type == LogType.Exception) errors++; };
        StartCoroutine(System.Array.IndexOf(args, "-tour-start") >= 0 ? StartAboard() : Run());
    }

    public const float StartAboardSeconds = 30f, StartAboardMostTipped = 15f, LandBreezeAfter = 0.5f, RowedOutTo = 1000f;

    IEnumerator StartAboard()
    {
        while (Sailor.Mine == null || Probe.Instance == null) yield return null;
        var p = Probe.Instance;
        p.Begin("0 the start aboard, the raft as it lies", Vector3.zero);
        p.Hurry(1f, StartAboardSeconds);
        float atThree = -1f;
        while (!p.Finished)
        {
            if (atThree < 0f && GameClock.Time >= 3f) atThree = p.Tipped;
            yield return null;
        }
        bool upright = p.Tipped < StartAboardMostTipped && p.AboardShare > 0.999f;
        Line(p.Report() + string.Format(System.Globalization.CultureInfo.InvariantCulture, " | tipped to {0:0} deg by 3 s | errors in the log {1} | {2}",
            atThree, errors, upright ? "upright" : "NOT upright"));
        Active = false;
        GameClock.UseReal();
        Application.Quit();
    }

    static IEnumerator Seconds(float s) { yield return new WaitForSeconds(s); }

    void Line(string text)
    {
        lines.Add(text);
        File.WriteAllText(file, string.Join("\n", lines) + "\n"); // (LF, as the repository is)
    }

    static string FirstTrip(Castaway c, double from, double arrived)
    {
        var inv = System.Globalization.CultureInfo.InvariantCulture;
        if (c.SignFrom < 0f) return " | no gust";
        string said = string.Format(inv, " | the warning sign {0:0.0} m from the dock's head, the gust {1:0.0} m", c.SignFrom, c.StruckFrom);
        if (double.IsNaN(c.MastBrokeAt)) return said + ", the mast held";
        double into = c.MastBrokeAt - from;
        return said + string.Format(inv, ", the mast broke {0:0.0} m, {1:0} min {2:00} s into the trip; within 10 m of the dock's head {3:0} s after it broke",
            c.MastBrokeFrom, (int)into / 60, (int)into % 60, arrived - c.MastBrokeAt);
    }

    static string Landed(double from, double arrived)
    {
        var sky = SkyInScene.Handed;
        if (!sky.Here) return "";
        float landed = sky.HourAt(arrived), sunUp = Mathf.Asin(Sky.SunDirection(landed, sky.Latitude).y) * Mathf.Rad2Deg;
        return string.Format(System.Globalization.CultureInfo.InvariantCulture, " | set out at {0}, landed at {1}, the sun {2:0} deg up",
            Clock(sky.HourAt(from)), Clock(landed), sunUp);
    }

    static string Clock(float hour)
    {
        int minutes = Mathf.RoundToInt(hour * 60f) % (24 * 60);
        return $"{minutes / 60:00}:{minutes % 60:00}";
    }

    IEnumerator BeforeTheWindUnderEachSail(Probe p, Castaway c, Sailor s, Boat raft)
    {
        var inv = System.Globalization.CultureInfo.InvariantCulture;
        var sky = theSky.InScene;
        var sea = theSea;
        sky.driveSea = false;
        var speeds = new float[2];
        for (int k = 0; k < 2; k++)
        {
            c.SkipToSea();
            var cloth = k == 0 ? SailCloth.Own : SailCloth.Woven;
            raft.Rig.Fit(cloth);
            raft.Sail.set = 1f;
            s.TestTake(Grip.Tiller, Vector2.zero);
            var along = new Vector3(sea.Weather.windToward.x, 0f, sea.Weather.windToward.y).normalized;
            p.Begin(k == 0 ? "16 the open sea before the wind, the raft's own sail" : "16 the open sea before the wind, the woven sail", along);
            p.Hurry(1f, 60f);
            float settled = GameClock.Time + 15f;
            while (GameClock.Time < settled && !p.Finished) yield return null;
            var from = raft.transform.position;
            float began = GameClock.Time;
            while (!p.Finished) yield return null;
            speeds[k] = Vector3.Dot(raft.transform.position - from, along) / Mathf.Max(GameClock.Time - began, 1f);
            Line(p.Report() + string.Format(inv, " | {0:0.0} m2 of sail, {1:0.00} m/s before the wind after the first 15 s{2}", raft.Sail.area, speeds[k],
                k == 0 ? "" : string.Format(inv, ", {0:+0;-0}% on the raft's own sail in the same wind", (speeds[1] / Mathf.Max(speeds[0], 0.01f) - 1f) * 100f)));
            s.TestTake(null, Vector2.zero);
        }
        raft.Rig.Fit(SailCloth.Own);
        sky.driveSea = true;
    }

    IEnumerator SwimUnder(Probe p, Castaway c, Sailor s, Boat raft)
    {
        var up = Vector3.up;
        c.SkipToSea();
        s.Strand(raft.transform.position + raft.transform.right * 3f - up * 1.5f, 0f);
        s.TestLook(() => raft.transform.position - up * 0.6f);
        s.TestHaul();
        p.Begin("8 swimming at and under the raft", Vector3.zero);
        p.Hurry(1f, 20f);
        yield return Leg(p);
    }

    public const float WrapFrom = 200f, WrapWind = 3f, WrapSeconds = 240f;

    IEnumerator Wrap(Probe p, Castaway c, Sailor s, Boat raft)
    {
        var inv = System.Globalization.CultureInfo.InvariantCulture;
        var sky = theSky.InScene;
        var sea = theSea.InScene;
        var up = Vector3.up;
        c.SkipToSea();
        yield return Seconds(1f);
        sky.driveSea = false;
        var w = sea.weather;
        w.windStrength = WrapWind;
        w.windToward = Vector2.right;
        w.gusts = 0.15f;
        sea.weather = w;
        s.TestLook(() => null);
        s.TestMove(Vector2.zero);
        s.Strand(s.transform.position, s.Yaw);
        s.Board(raft, raft.transform.position);
        raft.Afloat.MakeFast(null, 0f);
        var east = Vector3.right;
        var start = new Vector3(World.East - WrapFrom, 0f, IslandPlan.Home(1).centre.y);
        start.y = sea.HeightAt(start) + 0.15f;
        c.Place(start, Quaternion.LookRotation(east, up));
        raft.Sail.set = 1f;
        s.TestTake(Grip.Tiller, Vector2.zero);
        yield return Seconds(5f);
        p.SteerTo(start + east * 5000f);
        p.Begin("W02 across the world's seam going east", east);
        p.Hurry(1f, WrapSeconds);
        float lastRide = float.NaN, lastRoll = 0f, lastPitch = 0f, worstRide = 0f, worstRoll = 0f, worstPitch = 0f, worstStep = 0f;
        float atSeamRide = 0f, atSeamRoll = 0f, atSeamPitch = 0f, atSeamStep = 0f, crossedAt = -1f;
        var lastAt = raft.transform.position;
        float sinceBegun = 0f;
        while (!p.Finished)
        {
            yield return null;
            sinceBegun += GameClock.Step;
            var at = raft.transform.position;
            float ride = at.y - sea.HeightAt(at);
            float roll = Mathf.Atan2(raft.transform.right.y, raft.transform.up.y) * Mathf.Rad2Deg;
            float pitch = Mathf.Atan2(raft.transform.forward.y, raft.transform.up.y) * Mathf.Rad2Deg;
            var moved = at - lastAt;
            float step = Mathf.Abs(moved.magnitude - raft.Body.linearVelocity.magnitude * GameClock.Step);
            if (!float.IsNaN(lastRide))
            {
                float dRide = Mathf.Abs(ride - lastRide), dRoll = Mathf.Abs(Mathf.DeltaAngle(roll, lastRoll)), dPitch = Mathf.Abs(Mathf.DeltaAngle(pitch, lastPitch));
                worstRide = Mathf.Max(worstRide, dRide);
                worstRoll = Mathf.Max(worstRoll, dRoll);
                worstPitch = Mathf.Max(worstPitch, dPitch);
                worstStep = Mathf.Max(worstStep, step);
                if (crossedAt < 0f && at.x >= World.East)
                {
                    crossedAt = sinceBegun;
                    atSeamRide = dRide;
                    atSeamRoll = dRoll;
                    atSeamPitch = dPitch;
                    atSeamStep = step;
                }
            }
            lastRide = ride;
            lastRoll = roll;
            lastPitch = pitch;
            lastAt = at;
        }
        p.SteerTo(null);
        var end = raft.transform.position;
        float seaApart = 0f, windApart = 0f;
        for (int k = -20; k <= 20; k++)
        {
            var here = new Vector3(World.East + k * 5f, 0f, end.z);
            var there = here - east * World.Around;
            seaApart = Mathf.Max(seaApart, Mathf.Abs(sea.HeightAt(here) - sea.HeightAt(there)));
            windApart = Mathf.Max(windApart, (sea.WindAt(here) - sea.WindAt(there)).magnitude);
        }
        var near = new System.Collections.Generic.List<IslandPlan>();
        var copies = new System.Collections.Generic.List<IslandPlan>();
        IslandPlan.Near(1, new Vector2(World.East + 3000f, end.z), 12000f, near);
        IslandPlan.Near(1, new Vector2(World.West + 3000f, end.z), 12000f, copies);
        int same = 0;
        foreach (var a in near)
            foreach (var b in copies)
                if ((a.centre - new Vector2(World.Around, 0f) - b.centre).magnitude < 0.01f && a.kind == b.kind) { same++; break; }
        Line(p.Report() + string.Format(inv,
            " | {0} the seam {1:0.0} s in, at {2:0.0} m east of it at the end | each frame at most: ride {3:0.000} m, roll {4:0.00} deg, pitch {5:0.00} deg, off its speed {6:0.000} m; at the seam {7:0.000} m, {8:0.00}, {9:0.00}, {10:0.000} m | the sea at x and x - {11:0} km apart by at most {12:0.000} m, the wind {13:0.000} m/s | islands within 12 km past the seam {14}, the same as their copies {15}",
            crossedAt >= 0f ? "crossed" : "never crossed", crossedAt, end.x - World.East, worstRide, worstRoll, worstPitch, worstStep,
            atSeamRide, atSeamRoll, atSeamPitch, atSeamStep, World.Around / 1000f, seaApart, windApart, near.Count, same));
        s.TestTake(null, Vector2.zero);
        sky.driveSea = true;
    }

    IEnumerator Leg(Probe p)

    {
        while (!p.Finished) yield return null;
        Line(p.Report());
    }

    IEnumerator Run()
    {
        float began = GameClock.RealSeconds;
        Castaway c = null;
        while (c == null || !c.Begun || c.Waiting || Sailor.Mine == null || Probe.Instance == null) { c = Castaway.Instance; yield return null; }
        double clock = 30.0;
        var args = System.Environment.GetCommandLineArgs();
        for (int i = 0; i + 1 < args.Length; i++)
            if (args[i] == "-tour-from") double.TryParse(args[i + 1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out clock);
        GameClock.UseScript(clock);
        GameClock.MoveAheadTo(0.0);
        yield return Seconds(1f);
        var p = Probe.Instance;
        var s = Sailor.Mine;
        Boat raft = null;
        foreach (var b in Every<Boat>.All) if (b.IsTheRaft) raft = b;
        var home = IslandPlan.Home(1);
        var wreck = IslandPlan.Wreck(1);
        var up = Vector3.up;
        var wreckWay = new Vector3(wreck.villageWay.x, 0f, wreck.villageWay.y);
        var homeWay = new Vector3(home.villageWay.x, 0f, home.villageWay.y);
        void Clear()
        {
            s.TestTake(null, Vector2.zero);
            s.TestLook(() => null);
            s.TestMove(Vector2.zero);
            s.TestRun(false);
            raft.row = raft.steer = 0f;
        }
        // The raft put on the water where it is, as it is at that moment: put at the sea's level, it was put under a
        // crest as often as not and thrown out of the water, and that throw was the worst the first crossing tipped
        // (20 to 26 degrees in its first second, under 10 for the rest of it; B35).
        Vector3 Afloat(Vector3 at)
        {
            at.y = theSea.HeightAt(at) + 0.15f;
            return at;
        }
        void Facing(Vector3 way)
        {
            var q = Quaternion.LookRotation(way, up);
            raft.Body.rotation = q;
            raft.transform.rotation = q;
        }

        if (System.Array.IndexOf(args, "-tour-swim") >= 0)
        {
            Clear();
            yield return SwimUnder(p, c, s, raft);
            Line($"errors in the log: {errors}");
            Active = false;
            GameClock.UseReal();
            Application.Quit();
            yield break;
        }

        if (System.Array.IndexOf(args, "-tour-wrap") >= 0)
        {
            Clear();
            yield return Wrap(p, c, s, raft);
            Line($"errors in the log: {errors}");
            Active = false;
            GameClock.UseReal();
            Application.Quit();
            yield break;
        }

        if (!quick)
        {
            // 1. Walk the beach from where you wake to the raft's frame.
            s.TestLook(() => c.Site + up);
            s.TestHaul();
            p.Begin("1 walk down the beach to the frame", Vector3.zero);
            yield return Seconds(8f);
            Line(p.Report());
            Clear();
            // 10. One's own body in one's own view.
            p.BodyTour();
            yield return Leg(p);
        }

        Clear();
        double lag = GameClock.Now - GameClock.TimeAsDouble;
        c.SkipToRaft();
        c.Place(Afloat(c.Site), Quaternion.LookRotation(wreckWay, up));
        c.SkipToRaft();
        raft.Sail.set = 1f;
        s.TestTake(Grip.Tiller, Vector2.zero);
        p.Begin("9 the first crossing", wreckWay);
        double tripFrom = GameClock.World;
        p.ArriveWithin = 10f;
        p.SteerTo(Village.Instance.DockHead);
        p.Hurry(1f, 2400f);
        float lowerAt = -1f;
        for (int i = 0; i + 1 < args.Length; i++)
            if (args[i] == "-tour-lower-sail") float.TryParse(args[i + 1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out lowerAt);
        bool lowered = false, raised = false, rowHands = System.Array.IndexOf(args, "-tour-row-hands") >= 0, tookOars = false;
        while (!p.Finished)
        {
            if (raft.Rig.MastBroken && rowHands && !tookOars)
            {
                tookOars = true;
                s.TestLetGo();
                s.TestTake(null, Vector2.zero);
                if (s.TestTakeTheOars()) s.TestMove(new Vector2(0f, 1f));
                Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "TOUR the mast broke: the oars taken at the rowing place in one deed, {0}", s.AtTheOars ? "both held" : "NOT both held"));
            }
            else if (raft.Rig.MastBroken && !rowHands) raft.row = 1f;
            if (lowerAt >= 0f && !double.IsNaN(c.GustStrikes))
            {
                if (!lowered && GameClock.World >= c.GustStrikes - Sky.GustWarns + lowerAt)
                {
                    lowered = true;
                    raft.Sail.set = 0f;
                    Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "TOUR the sail lowered {0:0.0} s into the warning sign, at {1:0.00} s of the world's clock", lowerAt, GameClock.World));
                }
                if (lowered && !raised && !raft.Rig.MastBroken && GameClock.World >= c.GustStrikes + Sky.GustHolds + 1f)
                {
                    raised = true;
                    raft.Sail.set = 1f;
                    Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "TOUR the sail raised again at {0:0.00} s of the world's clock", GameClock.World));
                }
            }
            yield return null;
        }
        double arrivedAt = GameClock.World;
        if (tookOars) s.TestLetGo();
        p.SteerTo(null);
        p.ArriveWithin = 30f;
        Line(p.Report() + FirstTrip(c, tripFrom, arrivedAt) + Landed(tripFrom, arrivedAt));
        Clear();
        p.TieUp();
        yield return Leg(p);
        Clear();
        p.NewMast();
        yield return Leg(p);
        Clear();
        double afterTrip = clock + (quick ? 351.525 : 398.9875);
        c.StartingWindLetGoAt(afterTrip - (quick ? 18.325 : 18.0875));
        while (System.Math.Abs(System.Math.IEEERemainder(GameClock.TimeAsDouble - (afterTrip - lag), 10.0)) > 0.004) yield return null;
        GameClock.UseScript(afterTrip - 20.0);
        while (GameClock.Now < afterTrip - 0.006) yield return null;


        // 2. Away from the wreck island under sail.
        Clear();
        c.Place(Afloat(c.Site), Quaternion.LookRotation(wreckWay, up));
        c.SkipToRaft();
        raft.Sail.set = 1f;
        s.TestTake(Grip.Tiller, Vector2.zero);
        p.Begin("2 away from the wreck island under sail", wreckWay);
        p.Hurry(1f, 60f);
        yield return Leg(p);

        if (!quick)
        {
            // 3. Away from the village by oar.
            Clear();
            c.SkipToVillage();
            raft.row = 1f;
            s.TestTake(Grip.Tiller, Vector2.zero);
            Facing(homeWay);
            p.Begin("3 away from the village by oar", homeWay);
            p.SteerTo(raft.transform.position + homeWay.normalized * RowedOutTo);
            p.Hurry(1f, 60f);
            yield return Leg(p);
            p.SteerTo(null);
            Clear();
            float dawn = Mathf.Repeat(Pace.Settings[LandAndSeaBreeze.LandBreezeMost] + LandBreezeAfter - theSky.Hour, 24f);
            theSky.ShiftHour(dawn);
            c.SkipToVillage();
            raft.Sail.set = 1f;
            s.TestTake(Grip.Tiller, Vector2.zero);
            Facing(homeWay);
            p.Begin("4 away from the village under sail", homeWay);
            p.Hurry(1f, 60f);
            yield return Leg(p);
            theSky.ShiftHour(-dawn);
            // 5. The open sea before the wind.
            Clear();
            c.SkipToSea();
            raft.Sail.set = 1f;
            s.TestTake(Grip.Tiller, Vector2.zero);
            p.Begin("5 the open sea before the wind", c.WindToward(Castaway.StormAt));
            p.Hurry(1f, 45f);
            yield return Leg(p);
            // 13. Tied at the dock.
            Clear();
            p.Moor();
            yield return Leg(p);
            // 11. Over the side under sail.
            Clear();
            p.Overboard(false, true, 8f);
            yield return Leg(p);
        }

        // 6. The storm, a hand on the anchor's post.
        Clear();
        c.SkipToStorm();
        s.TestTake(Grip.Anchor, Vector2.zero);
        p.Begin("6 the storm, holding on", Vector3.zero);
        p.Hurry(1f, 40f);
        yield return Leg(p);

        if (!quick)
        {
            // 7. The storm with empty hands.
            Clear();
            c.SkipToStorm();
            p.Begin("7 the storm, hands empty", Vector3.zero);
            p.Hurry(1f, 30f);
            yield return Leg(p);
            // 12. Over the side in the storm.
            Clear();
            p.Overboard(true, true, 8f);
            yield return Leg(p);
            // 8. Swimming at and under the raft in fair weather.
            Clear();
            yield return SwimUnder(p, c, s, raft);
            Clear();
            p.WashedUp();
            yield return Leg(p);
            Clear();
            yield return BeforeTheWindUnderEachSail(p, c, s, raft);
        }

        Line($"errors in the log: {errors}");
        Line($"(the tour took {GameClock.RealSeconds - began:0} s of the clock for {GameClock.Time:0} s of game time)");
        Active = false;
        GameClock.UseReal();
        Application.Quit();
    }
}
