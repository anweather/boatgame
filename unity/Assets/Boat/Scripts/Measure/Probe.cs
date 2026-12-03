using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What a stretch of play was like, in numbers (for tools/check/tour.mjs: the cheap way to see whether the
// game has got harder to play or worse to look at, without looking at pictures). Between Begin and
// Report it follows the raft and the view: how far the raft went and how far toward where it was
// meant to go, how long it sat on the ground, how far it tipped and how high and low the sea carried
// it, whether you stayed aboard, the slowest frame, and how often the view was inside or against
// something solid (and what). For a long stretch it can also steer the raft to a mark (a helmsman for
// tests, never in the game), say when the raft got there, and run the whole world faster meanwhile.
public class Probe : MonoBehaviour
{
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public static Probe Instance { get; private set; }

    string label;
    Boat raft;
    Vector3 from, toward;
    float time, aground, aboard, tilt, low, high, slowest, path;
    float tiltSaid; // (the worst tip put in the log so far)
    int frames, touching;
    Vector3 last;
    readonly Dictionary<string, int> touched = new();
    Vector3? mark;
    float arriveWithin = 30f, arrived = -1f, nearest, until, scale = 1f;
    bool ended;
    Vector3 track; // the raft's way over the ground, over some seconds (the helm's)
    float asked;
    bool hurried;
    float multiplierBefore = 1f;
    static readonly Collider[] near = new Collider[8];
    // One's own body in one's own view (the body has no colliders, so the check above can't see it): the
    // nearest any of its parts came to the eyes (less the part's thickness), and in how many frames one was
    // in the view: nearer than 0.12 m, in front, within 50 degrees of the look (B19).
    readonly Vector3[] bodyAt = new Vector3[6];
    readonly float[] bodyThick = new float[6];
    float bodyNearest;
    int bodyIn, bodyFrames;
    string bodyWorst;
    // Overboard (B04): a swimmer put in the water by the raft swims to it, takes hold and hauls aboard; when it
    // first had hold of it and when it was aboard (s, -1 not yet), and how far off the raft was at the end.
    bool swimmer;
    float heldAt, backAt, swimFor;
    // Tied at the dock (B03): what happened, in words for the line.
    string moored;

    void Awake() => Instance = this;

    public float Tipped => tilt;
    public float AboardShare => time > 0f ? aboard / time : 0f;

    /// <summary>Start a stretch: its name, and the way the raft is meant to go (flat; zero: nowhere in particular).</summary>
    public void Begin(string name, Vector3 way) => Begin(name, way, null);

    public void Begin(string name, Vector3 way, Boat on)
    {
        label = name;
        raft = on;
        if (raft == null)
            foreach (var b in Every<Boat>.All)
                if (b.IsTheRaft && !b.Stowed) raft = b;
        from = last = raft != null ? raft.transform.position : Vector3.zero;
        way.y = 0f;
        toward = way.sqrMagnitude > 1e-4f ? way.normalized : Vector3.zero;
        time = aground = aboard = tilt = slowest = path = tiltSaid = 0f;
        low = float.MaxValue;
        high = float.MinValue;
        frames = touching = 0;
        touched.Clear();
        bodyNearest = float.MaxValue;
        bodyIn = bodyFrames = 0;
        swimmer = false;
        heldAt = backAt = -1f;
        endedBy = null;
        moored = null;
        bodyWorst = null;
        arrived = -1f;
        nearest = float.MaxValue;
        ended = false;
        track = Vector3.zero;
        SoundMeter.Measuring = true;
        if (SoundMeter.Instance != null) SoundMeter.Instance.BeginStretch();
    }

    /// <summary>Steer the raft to a mark (flat), as a helmsman would, until it comes within arriveWithin
    /// of it; null lets go of the helm. Only while a mark is set does it touch the raft's steering.</summary>
    public void SteerTo(Vector3? at)
    {
        if (mark != null && at == null && raft != null) raft.steer = 0f;
        mark = at;
        marks = null;
    }

    public void SteerBy(IList<Vector3> way, float turnWithin = 80f)
    {
        SteerTo(way.Count > 0 ? way[0] : null);
        marks = way.Count > 1 ? new List<Vector3>(way) : null;
        markAt = 0;
        turnsWithin = turnWithin;
    }

    public int MarkAt => markAt;

    List<Vector3> marks;
    int markAt;
    float turnsWithin;

    static float Flat(Vector3 a, Vector3 b) => new Vector2(a.x - b.x, a.z - b.z).magnitude;

    /// <summary>How near the mark counts as there (m).</summary>
    public float ArriveWithin { get => arriveWithin; set => arriveWithin = value; }

    /// <summary>Run the world this many times as fast (Time.timeScale) for at most this many seconds of
    /// game time, or until the raft arrives; then back to 1, whatever the script that asked does.</summary>
    public void Hurry(float times, float forSeconds)
    {
        scale = times;
        until = time + forSeconds;
        ended = false;
        asked = GameClock.RealSeconds;
        if (GameClock.Scripted) scale = 1f;
        else
        {
            if (!hurried) multiplierBefore = GameClock.Multiplier;
            hurried = true;
            GameClock.SetMultiplier(times);
        }
    }

    /// <summary>Whether a hurried stretch is over (arrived, or out of time): its numbers then stand still.
    /// Whoever hurried it must ask this now and then: unasked for 15 s (the script that asked was
    /// stopped), the stretch ends and the time scale goes back to 1.</summary>
    public bool Finished
    {
        get
        {
            asked = GameClock.RealSeconds;
            return label != null && ended;
        }
    }

    void Slow()
    {
        if (hurried) GameClock.SetMultiplier(multiplierBefore);
        hurried = false;
        scale = 1f;
        until = 0f;
        if (mark != null && raft != null) raft.steer = 0f;
        mark = null;
    }

    void OnDisable() => Slow();

    void Update()
    {
        using var cost = Cost.Of("Probe.Update");
        if (label == null || ended) return;
        float dt = GameClock.Step;
        time += dt;
        frames++;
        if (frames > 3) slowest = Mathf.Max(slowest, GameClock.FrameTookSeconds * 1000f);
        if (raft != null)
        {
            var p = raft.transform.position;
            path += new Vector2(p.x - last.x, p.z - last.z).magnitude;
            last = p;
            if (raft.Afloat.Aground) aground += dt;
            var down = raft.transform.InverseTransformDirection(Vector3.down);
            float tipped = down.y > 0f ? 180f : Mathf.Asin(Mathf.Clamp01(new Vector2(down.x, down.z).magnitude)) * Mathf.Rad2Deg;
            // (In the tour's log, where and how each new worst tip came: rolled or pitched, on the ground or not, how
            // far from the mark, and the water under it. B35.)
            if (TourRunner.Active && tipped > tiltSaid + 1f && tipped >= 15f)
            {
                tiltSaid = tipped;
                Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture,
                    "TILT {0}: {1:0.0} deg at {2:0.0} s (roll {3:0.0}, pitch {4:0.0}), {5:0} m from the mark, aground {6}, the raft at {7:0.00} m, the water there {8:0.00} m",
                    label, tipped, time, Mathf.Atan2(raft.transform.right.y, raft.transform.up.y) * Mathf.Rad2Deg,
                    Mathf.Atan2(raft.transform.forward.y, raft.transform.up.y) * Mathf.Rad2Deg,
                    mark is Vector3 mk ? new Vector2(mk.x - p.x, mk.z - p.z).magnitude : -1f, raft.Afloat.Aground, p.y,
                    theSea.HeightAt(p)));
            }
            tilt = Mathf.Max(tilt, tipped);
            low = Mathf.Min(low, p.y);
            high = Mathf.Max(high, p.y);
            if (marks != null && markAt < marks.Count - 1 && Flat(marks[markAt], p) <= turnsWithin) mark = marks[++markAt];
            bool atLast = marks == null || markAt == marks.Count - 1;
            if (mark is Vector3 m && atLast)
            {
                var to = new Vector3(m.x - p.x, 0f, m.z - p.z);
                nearest = Mathf.Min(nearest, to.magnitude);
                if (arrived < 0f && to.magnitude <= arriveWithin) arrived = time;
            }
        }
        if (until > 0f && (time >= until || arrived >= 0f || GameClock.RealSeconds - asked > 15f)) { endedBy = time >= until ? "time" : arrived >= 0f ? "arrived" : "unwatched"; Slow(); ended = true; }
        var s = Sailor.Mine;
        if (s != null && s.Aboard) aboard += dt;
        if (swimmer && s != null && raft != null)
        {
            if (heldAt < 0f && (s.HangingOn == raft || s.boat == raft)) heldAt = time;
            if (backAt < 0f && s.boat == raft) { backAt = time; endedBy = "aboard"; Slow(); ended = true; }
        }
        // The view inside or against something solid.
        var cam = Camera.main;
        if (cam == null) return;
        if (s != null && s.Robot != null)
        {
            int parts = s.Robot.ViewParts(bodyAt, bodyThick);
            bool inView = false;
            for (int i = 0; i < parts; i++)
            {
                var to = bodyAt[i] - cam.transform.position;
                float d = to.magnitude - bodyThick[i];
                if (d < bodyNearest) { bodyNearest = d; bodyWorst = Pose(s); }
                if (d < 0.12f && Vector3.Angle(cam.transform.forward, to) < 50f) inView = true;
            }
            if (parts > 0) bodyFrames++;
            if (inView) bodyIn++;
        }
        Shoot(cam);
        int n = Physics.OverlapSphereNonAlloc(cam.transform.position, 0.12f, near, ~0, QueryTriggerInteraction.Ignore);
        if (n == 0) return;
        touching++;
        for (int i = 0; i < n; i++)
        {
            var boat = near[i].GetComponentInParent<Boat>();
            string what = boat != null ? boat.design.name : near[i].name;
            touched[what] = touched.TryGetValue(what, out int c) ? c + 1 : 1;
        }
    }

    // The helm and the sheet, each physics step (with time hurried there are several to a frame, and a helm that
    // moved once a frame lagged, yawed the raft about and gybed it: B01): full over at 40 degrees off
    // the bearing to the mark, eased by how fast it is already turning. Once under way it steers the
    // way the raft is going over the ground, not the way its bow points: a raft slides off downwind
    // (it has no keel), and a helm that pointed the bow at the mark was carried past it (B22).
    void FixedUpdate()
    {
        using var cost = Cost.Of("Probe.FixedUpdate");
        if (label == null || ended || raft == null || !(mark is Vector3 m)) return;
        var p = raft.transform.position;
        var to = new Vector3(m.x - p.x, 0f, m.z - p.z);
        var fwd = Vector3.ProjectOnPlane(raft.transform.forward, Vector3.up);
        // (Over some seconds: the waves sway it to and fro under the steady way it makes.)
        var going = raft.Body.linearVelocity;
        going.y = 0f;
        track = Vector3.Lerp(track, going, 1f - Mathf.Exp(-GameClock.PhysicsStep / 3f));
        if (track.magnitude > 0.4f && Vector3.Angle(track, fwd) < 70f) fwd = track;
        if (to.sqrMagnitude < 0.01f || fwd.sqrMagnitude < 1e-4f) return;
        // And the sail trimmed as a crew would (Play/Helm): a square sail left braced at 45 degrees on a run
        // pushes the raft as much sideways as ahead, and it crabbed 40 degrees off its way (B22).
        if (raft.Sail != null) raft.Sail.sheet = Mathf.MoveTowards(raft.Sail.sheet, Helm.BestSheet(raft.Sail), 40f * GameClock.PhysicsStep);
        float yawRate = raft.Body.angularVelocity.y * Mathf.Rad2Deg;
        raft.steer = Mathf.Clamp(Vector3.SignedAngle(fwd, to, Vector3.up) / 40f - yawRate / 60f, -1f, 1f);
    }

    /// <summary>The stretch in a line.</summary>
    public string Report()
    {
        if (label == null) return "no stretch begun";
        var inv = System.Globalization.CultureInfo.InvariantCulture;
        var made = raft != null ? raft.transform.position - from : Vector3.zero;
        made.y = 0f;
        string line = string.Format(inv, "{0}: {1:0} s", label, time);
        if (nearest < float.MaxValue)
            line = arrived >= 0f
                ? string.Format(inv, "{0}: arrived in {1:0} min {2:00} s", label, (int)arrived / 60, (int)arrived % 60)
                : string.Format(inv, "{0}: not arrived in {1:0} min: {2:0} m short at the nearest", label, time / 60f, nearest - arriveWithin);
        if (raft != null)
        {
            line += string.Format(inv, " | raft went {0:0} m ({1:0.00} m/s)", made.magnitude, time > 0f ? made.magnitude / time : 0f);
            if (toward != Vector3.zero) line += string.Format(inv, ", {0:0} m the way meant", Vector3.Dot(made, toward));
            line += string.Format(inv, " | aground {0:0} s | tipped to {1:0} deg | carried {2:0.0} to {3:0.0} m", aground, tilt, low, high);
        }
        line += string.Format(inv, " | aboard {0:0}% | slowest frame {1:0} ms | view in something {2:0.0}% of frames", time > 0f ? aboard / time * 100f : 0f, slowest, frames > 0 ? touching * 100f / frames : 0f);
        if (touched.Count > 0) line += " (" + string.Join(", ", touched.OrderByDescending(t => t.Value).Take(3).Select(t => t.Key)) + ")";
        if (moored != null) line += " | " + moored;
        if (swimmer)
        {
            var s = Sailor.Mine;
            float apart = s != null && raft != null ? Vector3.ProjectOnPlane(raft.transform.position - s.transform.position, Vector3.up).magnitude : -1f;
            line += backAt >= 0f ? string.Format(inv, " | took hold in {0:0} s, aboard in {1:0} s", heldAt, backAt)
                : heldAt >= 0f ? string.Format(inv, " | took hold in {0:0} s, never aboard in {1:0} s", heldAt, swimFor)
                : string.Format(inv, " | never: the raft was {0:0} m off after {1:0} s", apart, time);
        }
        if (bodyFrames > 0)
            line += string.Format(inv, " | body nearest the view {0:0.00} m ({1}), in the view {2:0.0}%", bodyNearest, bodyWorst, bodyIn * 100f / bodyFrames);
        if (SoundMeter.Instance != null) line += " | " + SoundMeter.Instance.Stretch();
        return line;
    }

    /// <summary>Stretch 10 of the tour (B19), wrecked on the island before the raft is built: a few seconds each of
    /// standing and looking straight down and then up, running, carrying a log looking down, swimming looking level,
    /// down and up, swimming down under the water, hanging on to the raft's side looking at it, aboard with the
    /// tiller looking down and back over each shoulder, and a dive. Then back on the beach, the raft where it is
    /// built. Ask Finished for when it is over.</summary>
    public void BodyTour()
    {
        Underway();
        StartCoroutine(Poses());
    }

    IEnumerator Poses()
    {
        var s = Sailor.Mine;
        var c = Castaway.Instance;
        var cam = Camera.main != null ? Camera.main.transform : null;
        Boat boat = null;
        foreach (var b in Every<Boat>.All)
            if (b.IsTheRaft) boat = b;
        if (s == null || c == null || cam == null || boat == null || !c.Begun || c.Done) yield break;
        var up = Vector3.up;
        var way = Vector3.ProjectOnPlane(c.Site - c.Camp, up).normalized;
        float Yaw(Vector3 v) => Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg;
        var f = way;
        Begin("10 the body in the view", Vector3.zero);
        // (Twice as fast: it is only a body moving, and it keeps the tour under ten minutes.)
        Hurry(2f, 120f);
        // Standing on the beach: straight down, then straight up.
        s.Strand(c.Camp, Yaw(f));
        s.TestMove(Vector2.zero);
        s.TestLook(() => cam.position + f * 0.2f - up * 10f);
        yield return new WaitForSeconds(3f);
        s.TestLook(() => cam.position + f * 0.2f + up * 10f);
        yield return new WaitForSeconds(2f);
        // Running along the beach.
        s.TestLook(() => cam.position + f * 20f);
        s.TestMove(new Vector2(0f, 1f));
        s.TestRun(true);
        yield return new WaitForSeconds(3f);
        s.TestRun(false);
        s.TestMove(Vector2.zero);
        // Carrying a log, looking down.
        var p = (Vector3)c.PartPlace(0);
        var toCamp = Vector3.ProjectOnPlane(c.Camp - p, up).normalized;
        var by = p + toCamp * 1.3f;
        s.Strand(new Vector3(by.x, Mathf.Max(p.y, 0f), by.z), Yaw(-toCamp));
        s.TestLook(() => (Vector3)c.PartPlace(0));
        yield return new WaitForSeconds(1f);
        s.TestClose(true);
        yield return new WaitForSeconds(1f);
        var down = Vector3.ProjectOnPlane(cam.forward, up).normalized;
        s.TestLookAndHold(() => cam.position + down * 0.2f - up * 10f);
        yield return new WaitForSeconds(3f);
        // Swimming off the beach: level, down, up; then down under the water.
        s.TestLook(() => null);
        yield return null;
        s.Strand(c.Site + way * 25f - up * 1.2f, Yaw(way));
        s.TestLook(() => cam.position + way * 20f);
        s.TestMove(new Vector2(0f, 1f));
        yield return new WaitForSeconds(3f);
        s.TestLook(() => cam.position + way * 10f - up * 10f);
        yield return new WaitForSeconds(3f);
        s.TestLook(() => cam.position + way * 10f + up * 10f);
        yield return new WaitForSeconds(2f);
        s.TestLook(() => cam.position + way * 4f - up * 10f);
        yield return new WaitForSeconds(3f);
        // Hanging on to the raft's side, looking at it.
        s.TestMove(Vector2.zero);
        s.TestLook(() => null);
        c.SkipToRaft();
        s.TestLeap(false);
        yield return new WaitForSeconds(2f);
        s.TestHang(false);
        s.TestLookAndHold(() => boat.transform.position + up * 0.4f);
        yield return new WaitForSeconds(3f);
        // Aboard with the tiller: looking down, back over the left shoulder, back over the right.
        s.Strand(s.transform.position, s.Yaw);
        c.SkipToRaft();
        s.TestTake(Grip.Tiller, Vector2.zero);
        s.TestLookAndHold(() => cam.position + boat.transform.forward * 0.2f - up * 10f);
        yield return new WaitForSeconds(2f);
        s.TestLookAndHold(() => cam.position - boat.transform.forward * 10f - boat.transform.right * 4f);
        yield return new WaitForSeconds(2f);
        s.TestLookAndHold(() => cam.position - boat.transform.forward * 10f + boat.transform.right * 4f);
        yield return new WaitForSeconds(2f);
        // A dive off the side.
        s.TestTake(null, Vector2.zero);
        s.TestLook(() => null);
        s.TestLeap(true);
        yield return new WaitForSeconds(3f);
        // Done: the stretch's numbers stand; back on the beach, the raft where it is built.
        Slow();
        ended = true;
        s.TestLook(() => null);
        s.TestMove(Vector2.zero);
        s.Strand(c.Camp, s.Yaw);
        c.Place(c.Site + up * 0.15f, Quaternion.LookRotation(way, up));
    }

    /// <summary>Stretches 11 and 12 of the tour (B04): over the side of the raft, out at sea under sail in fair
    /// weather (or in the storm, the sail down): put in the water 3 m off its beam, the swimmer swims at it hard,
    /// takes hold when the ring is on it and hauls up with both hands, for at most a minute (a minute and a half in
    /// the storm), at twice speed. Ask Finished for when it is over.</summary>
    public void Overboard(bool storm, bool astern = false, float metres = 3f)
    {
        Underway();
        StartCoroutine(Swim(storm, astern, metres));
    }

    // (A stretch of Probe's own has begun: not Finished, whatever the last one was, until it is over.)
    void Underway()
    {
        label = null; // (the last stretch is over and read; nothing is followed until this one begins)
        swimmer = false;
        ended = false;
        asked = GameClock.RealSeconds;
        run++;
    }
    int run; // (each of Probe's own stretches is run so many: one left over from the last stops when it sees a new one)
    string endedBy;

    IEnumerator Swim(bool storm, bool astern, float metres)
    {
        int mine = run;
        var s = Sailor.Mine;
        var c = Castaway.Instance;
        Boat boat = null;
        foreach (var b in Every<Boat>.All)
            if (b.IsTheRaft && !b.Stowed) boat = b;
        if (s == null || c == null || boat == null) yield break;
        var up = Vector3.up;
        if (storm) c.SkipToStorm(); else c.SkipToSea();
        boat.row = boat.steer = 0f;
        s.TestTake(null, Vector2.zero);
        s.TestRun(false);
        yield return new WaitForSeconds(2f);
        boat.Sail.set = storm ? 0f : 1f;
        // (Let the sail fill and the raft get under way before going over.)
        yield return new WaitForSeconds(storm ? 0f : 6f);
        // (Off the beam, so many metres from its side; or, for a test by hand, astern of it.)
        var off = (astern ? boat.transform.position - boat.transform.forward * (boat.design.length * 0.5f + metres) : boat.transform.position + boat.transform.right * (HullShape.HalfWidth(boat.design, 0f) + metres)) - up * 1.5f;
        var to = boat.transform.position - off;
        s.Strand(off, Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg);
        Begin((storm ? "12 overboard in the storm" : "11 overboard under sail") + (astern || metres != 3f ? string.Format(System.Globalization.CultureInfo.InvariantCulture, ", {0:0} m {1}", metres, astern ? "astern" : "off the beam") : ""), Vector3.zero);
        swimmer = true;
        swimFor = storm ? 90f : 60f;
        Hurry(4f, swimFor);
        System.Func<Vector3?> at = () => boat.transform.position + up * 0.3f;
        s.TestLook(at);
        s.TestMove(new Vector2(0f, 1f));
        s.TestRun(true);
        while (!ended && run == mine)
        {
            // The ring on it: a hand closes on its side; hanging on, both hands and forward: up.
            if (s.HangingOn == boat) s.TestHaul();
            else if (!s.Aboard && s.CouldBoard == boat) s.TestLookAndHold(at);
            else if (!s.Aboard) { s.TestLook(at); s.TestMove(new Vector2(0f, 1f)); }
            yield return null;
        }
        if (run != mine) yield break;
        s.TestRun(false);
        s.TestMove(Vector2.zero);
        s.TestLook(() => null);
    }

    /// <summary>Stretch 13 of the tour (B03): at the village, row for the dock's head, take the painter, look at the
    /// nearest post and let go (made fast); the sail up for a minute: how far the bow strays from the post; then
    /// the painter taken up again (cast off) and rowed out: how far off it is twenty seconds later. At eight
    /// times speed (the raft sails within 3% at that). Ask Finished for when it is over.</summary>
    public void Moor()
    {
        Underway();
        StartCoroutine(Mooring());
    }

    IEnumerator Mooring()
    {
        int mine = run;
        var s = Sailor.Mine;
        var c = Castaway.Instance;
        var village = Village.Instance;
        Boat boat = null;
        foreach (var b in Every<Boat>.All)
            if (b.IsTheRaft && !b.Stowed) boat = b;
        if (s == null || c == null || boat == null || village == null) yield break;
        var inv = System.Globalization.CultureInfo.InvariantCulture;
        c.SkipToVillage();
        boat.row = boat.steer = 0f;
        s.TestTake(Grip.Tiller, Vector2.zero);
        yield return new WaitForSeconds(1f);
        Begin("13 tied at the dock", Vector3.zero);
        Hurry(8f, 300f);
        Bollard Nearest()
        {
            Bollard best = null;
            float d = float.MaxValue;
            var bow = boat.transform.TransformPoint(boat.Gear.PainterCleat);
            foreach (var post in Bollard.All)
                if ((post.Top - bow).magnitude < d) { d = (post.Top - bow).magnitude; best = post; }
            return best;
        }
        float Off(Bollard post) => post == null ? -1f : (post.Top - boat.transform.TransformPoint(boat.Gear.PainterCleat)).magnitude;
        // Row for the dock's head until a post is within the painter's reach. (Not "arrived": that is the
        // crossing's, and would end the stretch.)
        arriveWithin = 0f;
        SteerTo(village.DockHead);
        boat.row = 1f;
        float from = time;
        while (run == mine && Off(Nearest()) > BoatAfloat.PainterReach - 1.5f && time - from < 40f) yield return null;
        SteerTo(null);
        arriveWithin = 30f;
        nearest = float.MaxValue;
        boat.row = 0f;
        yield return new WaitForSeconds(1f);
        var postAt = Nearest();
        if (run != mine) yield break;
        if (Off(postAt) > BoatAfloat.PainterReach)
        {
            moored = string.Format(inv, "never came within reach of a post ({0:0.0} m)", Off(postAt));
            Slow(); ended = true;
            yield break;
        }
        // Made fast: the tiller let go, the painter taken, the post looked at, the hand opened.
        s.TestTake(null, Vector2.zero);
        s.TestClose(false);
        yield return new WaitForSeconds(0.3f);
        s.TestTake(Grip.Painter, Vector2.zero);
        yield return new WaitForSeconds(0.5f);
        s.TestLookAndHold(() => postAt.Top);
        yield return new WaitForSeconds(0.5f);
        s.TestTake(null, Vector2.zero);
        s.TestClose(false);
        yield return new WaitForSeconds(1f);
        if (boat.Afloat.TiedTo == null)
        {
            moored = string.Format(inv, "could not make fast ({0:0.0} m from the post)", Off(postAt));
            Slow(); ended = true;
            yield break;
        }
        float line = boat.Afloat.TieLength, worst = 0f;
        boat.Sail.set = 1f;
        from = time;
        while (run == mine && time - from < 60f)
        {
            worst = Mathf.Max(worst, Off(boat.Afloat.TiedTo));
            yield return null;
        }
        // Cast off: the painter taken up again (and held), the sail down, and rowed out, as a raft leaves the
        // village (the wind there pins it to the shore under sail: Q3).
        s.TestLook(() => Camera.main.transform.position - Vector3.up * 10f);
        s.TestTake(Grip.Painter, Vector2.zero);
        yield return new WaitForSeconds(0.5f);
        bool free = boat.Afloat.TiedTo == null;
        boat.Sail.set = 0f;
        var home = IslandPlan.Home(village.seed);
        SteerTo(village.DockHead + new Vector3(home.villageWay.x, 0f, home.villageWay.y) * 60f);
        arriveWithin = 0f;
        boat.row = 1f;
        from = time;
        while (run == mine && time - from < 20f) yield return null;
        SteerTo(null);
        arriveWithin = 30f;
        nearest = float.MaxValue;
        boat.row = 0f;
        moored = string.Format(inv, "made fast on {0:0.0} m of line: the bow at most {1:0.0} m from the post in 60 s, sail up; cast off{2} and rowed out: {3:0.0} m off 20 s later",
            line, worst, free ? "" : " (it would not!)", Off(postAt));
        s.TestLook(() => Camera.main.transform.position - Vector3.up * 10f);
        s.TestTake(null, Vector2.zero);
        Slow(); ended = true;
    }

    public void TieUp()
    {
        Underway();
        StartCoroutine(TyingUp());
    }

    static Bollard NearestPost(Boat boat)
    {
        Bollard best = null;
        float d = float.MaxValue;
        var bow = boat.transform.TransformPoint(boat.Gear.PainterCleat);
        foreach (var post in Bollard.All)
            if ((post.Top - bow).magnitude < d) { d = (post.Top - bow).magnitude; best = post; }
        return best;
    }

    static Bollard WantedPost()
    {
        var args = System.Environment.GetCommandLineArgs();
        for (int i = 0; i + 1 < args.Length; i++)
            if (args[i] == "-tour-post" && int.TryParse(args[i + 1], out int n)) return Bollard.At(n);
        return null;
    }

    static Bollard PostFor(Boat boat) => WantedPost() ?? NearestPost(boat);

    static float OffPost(Boat boat, Bollard post) => post == null ? -1f : (post.Top - boat.transform.TransformPoint(boat.Gear.PainterCleat)).magnitude;

    IEnumerator TyingUp()
    {
        int mine = run;
        var s = Sailor.Mine;
        var c = Castaway.Instance;
        var village = Village.Instance;
        Boat boat = null;
        foreach (var b in Every<Boat>.All)
            if (b.IsTheRaft && !b.Stowed) boat = b;
        if (s == null || c == null || boat == null || village == null) yield break;
        var inv = System.Globalization.CultureInfo.InvariantCulture;
        Begin("9 tied up at the village after the first trip", Vector3.zero);
        Hurry(1f, 240f);
        bool blew = c.Breezing;
        boat.Sail.set = 0f;
        arriveWithin = 0f;
        var wanted = WantedPost();
        SteerTo(wanted != null ? wanted.Top : village.DockHead);
        boat.row = 1f;
        while (run == mine && OffPost(boat, PostFor(boat)) > BoatAfloat.PainterReach - 1.5f && time < 120f) yield return null;
        SteerTo(null);
        arriveWithin = 30f;
        nearest = float.MaxValue;
        boat.row = 0f;
        yield return new WaitForSeconds(1f);
        var post = PostFor(boat);
        if (run != mine) yield break;
        if (OffPost(boat, post) > BoatAfloat.PainterReach)
        {
            moored = string.Format(inv, "never came within reach of a post ({0:0.0} m)", OffPost(boat, post));
            Slow(); ended = true;
            yield break;
        }
        s.TestTake(null, Vector2.zero);
        s.TestClose(false);
        yield return new WaitForSeconds(0.3f);
        s.TestTake(Grip.Painter, Vector2.zero);
        yield return new WaitForSeconds(0.5f);
        s.TestLookAndHold(() => post.Top);
        yield return new WaitForSeconds(0.5f);
        bool windBefore = c.Breezing;
        s.TestTake(null, Vector2.zero);
        s.TestClose(false);
        float tiedAt = -1f;
        double tiedWorld = double.NaN;
        for (float waited = 0f; waited < 1f && run == mine; waited += GameClock.Step)
        {
            if (tiedAt < 0f && boat.Afloat.TiedTo != null) { tiedAt = time; tiedWorld = GameClock.World; }
            yield return null;
        }
        if (run != mine) yield break;
        moored = boat.Afloat.TiedTo == null
            ? string.Format(inv, "could not make fast ({0:0.0} m from the post)", OffPost(boat, post))
            : string.Format(inv, "made fast to post {0} in {1:0} s; the starting wind {2} until then, {3}", boat.Afloat.TiedTo.Index, tiedAt,
                blew && windBefore ? "blowing" : "not blowing",
                c.Breezing ? "and still blowing (not let go!)" : double.IsNaN(tiedWorld) ? "let go" : string.Format(inv, "let go {0:0.00} s after the line was on ({1})", c.BreezeUntil - tiedWorld, c.LandedBy));
        s.TestLook(() => null);
        Slow(); ended = true;
    }

    public void NewMast()
    {
        Underway();
        StartCoroutine(TheNewMast());
    }

    IEnumerator TheNewMast()
    {
        int mine = run;
        var s = Sailor.Mine;
        var c = Castaway.Instance;
        var sky = theSky.InScene;
        var sea = theSea.InScene;
        var village = Village.Instance;
        Boat boat = null;
        foreach (var b in Every<Boat>.All)
            if (b.IsTheRaft && !b.Stowed) boat = b;
        if (s == null || c == null || boat == null || village == null || sky == null || sea == null) yield break;
        var inv = System.Globalization.CultureInfo.InvariantCulture;
        Begin("14 the new mast from the village", Vector3.zero);
        Hurry(1f, 400f);
        bool broken = boat.Rig.MastBroken;
        string fetched = "";
        yield return Fetch(s, boat, said => fetched = said, () => run != mine);
        if (run != mine) yield break;
        bool stepped = broken && !boat.Rig.MastBroken;
        s.TestLook(() => null);
        s.TestMove(Vector2.zero);
        s.Strand(s.transform.position, s.Yaw);
        s.Board(boat, boat.transform.position);
        boat.Afloat.MakeFast(null, 0f);
        sky.driveSea = false;
        var w = sea.weather;
        w.windStrength = IslandPlan.BreezeStrength;
        w.windToward = sky.breezeToward;
        w.gusts = 0.15f;
        sea.weather = w;
        var way = new Vector3(sky.breezeToward.x, 0f, sky.breezeToward.y).normalized;
        var start = village.DockHead - way * 200f;
        start.y = sea.HeightAt(start) + 0.15f;
        c.Place(start, Quaternion.LookRotation(way, Vector3.up));
        boat.Sail.set = 1f;
        s.TestTake(Grip.Tiller, Vector2.zero);
        yield return new WaitForSeconds(5f);
        var from = boat.transform.position;
        SteerTo(village.DockHead);
        arriveWithin = 0f;
        yield return new WaitForSeconds(30f);
        SteerTo(null);
        arriveWithin = 30f;
        nearest = float.MaxValue;
        if (run != mine) yield break;
        float made = Vector3.Dot(boat.transform.position - from, way) / 30f;
        sky.driveSea = true;
        moored = string.Format(inv, "{0}; the mast {1}; then under sail in the starting wind (by hand, wind level {2:0.0}) {3:0.00} m/s its way over 30 s",
            fetched, stepped ? "stepped" : broken ? "still broken" : "was not broken", IslandPlan.BreezeStrength, made);
        s.TestTake(null, Vector2.zero);
        Slow(); ended = true;
    }

    public static IEnumerator Fetch(Sailor s, Boat boat, System.Action<string> said, System.Func<bool> stop)
    {
        var mast = VillageMast.Instance;
        var village = Village.Instance;
        if (s == null || boat == null || mast == null || village == null) { said("no new mast to fetch"); yield break; }
        var inv = System.Globalization.CultureInfo.InvariantCulture;
        var up = Vector3.up;
        var home = IslandPlan.Home(village.seed);
        var way = new Vector3(home.villageWay.x, 0f, home.villageWay.y);
        var landward = new Vector3(home.dockFrom.x, village.deck, home.dockFrom.y) + way * 0.6f;
        float began = GameClock.Time;
        s.TestTake(null, Vector2.zero);
        s.TestClose(false);
        s.Strand(village.DockHead + up * 0.05f, Mathf.Atan2(-way.x, -way.z) * Mathf.Rad2Deg);
        yield return null;
        float walked = 0f;
        var last = s.transform.position;
        IEnumerator Walk(System.Func<Vector3> to, float within, bool holding, float most)
        {
            if (holding) s.TestLookAndHold(() => to() + up * 1.2f);
            else s.TestLook(() => to() + up * 1.2f);
            s.TestMove(new Vector2(0f, 1f));
            float from = GameClock.Time;
            while (!stop() && GameClock.Time - from < most)
            {
                var d = to() - s.transform.position;
                d.y = 0f;
                walked += Vector3.ProjectOnPlane(s.transform.position - last, up).magnitude;
                last = s.transform.position;
                if (d.magnitude < within) break;
                yield return null;
            }
            s.TestMove(Vector2.zero);
        }
        yield return Walk(() => landward, 0.6f, false, 60f);
        yield return Walk(() => mast.transform.position, 1.3f, false, 30f);
        if (stop()) yield break;
        s.TestLook(() => mast.transform.position);
        yield return new WaitForSeconds(0.6f);
        s.TestClose(true);
        yield return new WaitForSeconds(0.6f);
        if (!mast.HeldHere) { said(string.Format(inv, "could not take the new mast up ({0:0.0} m from it)", (mast.transform.position - s.transform.position).magnitude)); yield break; }
        float carriedFrom = walked;
        yield return Walk(() => landward, 0.6f, true, 60f);
        yield return Walk(() => boat.Rig.MastFoot, 3.2f, true, 60f);
        if (stop()) yield break;
        s.TestLookAndHold(() => boat.Rig.MastFoot);
        yield return new WaitForSeconds(0.6f);
        s.TestClose(false);
        yield return new WaitForSeconds(0.5f);
        said(string.Format(inv, "the new mast fetched from the dock's head: walked {0:0} m to it, carried it {1:0} m back to the raft, {2:0} s in all, {3}",
            carriedFrom, walked - carriedFrom, GameClock.Time - began, mast.Used ? "let go on the mast's step" : s.Carrying != 0 ? "still in hand" : "let go but not stepped"));
    }

    public void WashedUp()
    {
        Underway();
        StartCoroutine(Adrift());
    }

    IEnumerator Adrift()
    {
        int mine = run;
        var s = Sailor.Mine;
        var c = Castaway.Instance;
        var wash = WashUp.Instance;
        Boat boat = null;
        foreach (var b in Every<Boat>.All)
            if (b.IsTheRaft && !b.Stowed) boat = b;
        if (s == null || c == null || boat == null || wash == null) yield break;
        var inv = System.Globalization.CultureInfo.InvariantCulture;
        c.SkipToSea();
        boat.row = boat.steer = 0f;
        s.TestTake(null, Vector2.zero);
        s.TestRun(false);
        yield return new WaitForSeconds(2f);
        var off = boat.transform.position + boat.transform.right * 300f - Vector3.up * 1.5f;
        s.Strand(off, s.Yaw);
        s.TestLook(() => null);
        s.TestMove(Vector2.zero);
        int times = wash.Times;
        Begin("15 washed up", Vector3.zero);
        Hurry(1f, 200f);
        float beganAt = GameClock.Time;
        while (run == mine && !ended && (wash.Times == times || wash.Washing)) yield return null;
        if (run != mine) yield break;
        if (wash.Times == times)
        {
            moored = string.Format(inv, "never washed up: {0:0} s adrift, {1:0} m from the raft", wash.Adrift, Vector3.ProjectOnPlane(boat.transform.position - s.transform.position, Vector3.up).magnitude);
            yield break;
        }
        float dark = wash.LostAtTime - beganAt;
        yield return new WaitForSeconds(5f);
        if (run != mine) yield break;
        var feet = s.transform.position;
        float sea = theSea.HeightAt(feet);
        var lost = wash.LostAt - wash.CameTo;
        lost.y = 0f;
        string island = wash.CameOn == null ? "no island" : wash.CameOn == IslandPlan.Home(1) ? "the village's island" : wash.CameOn == IslandPlan.Wreck(1) ? "the wreck island" : "a " + wash.CameOn.kind + " island";
        moored = string.Format(inv, "dark {0:0} s after going over; came to {1:0} m from where lost, on {2}'s beach, its nearest; 5 s later {3}, the feet {4:0.00} m above the sea; the hour {5}",
            dark, lost.magnitude, island, s.Aboard ? "aboard" : s.Swimming ? "swimming" : "standing", feet.y - sea, wash.HourMoved ? "moved on " + WashUp.HoursOn + " h" : "not moved");
        Slow(); ended = true;
    }

    // What the player was doing, in a word (for where the body came nearest the eyes).

    public static readonly float[] ShotsAt = { 0.5f, 0.6f, 2f, 5f, 10f };
    static string shots;
    int shot;

    void Shoot(Camera cam)
    {
        if (!TourRunner.Active || cam == null) return;
        if (shots == null)
        {
            shots = "";
            var args = System.Environment.GetCommandLineArgs();
            for (int i = 0; i + 1 < args.Length; i++) if (args[i] == "-tour-shots") shots = args[i + 1];
        }
        if (shots.Length == 0 || label == null || !label.StartsWith("8 ")) return;
        if (time < 0.05f) shot = 0;
        if (shot >= ShotsAt.Length || time < ShotsAt[shot]) return;
        System.IO.Directory.CreateDirectory(shots);
        ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(shots, string.Format(System.Globalization.CultureInfo.InvariantCulture, "swim-{0:0.0}s.png", ShotsAt[shot])));
        shot++;
    }

    static string Pose(Sailor s)
    {
        if (s.Diving) return "diving";
        if (s.HangingOn != null) return "hanging on";
        if (s.Under > 0.05f) return "under water";
        if (s.Swimming) return "swimming";
        if (s.Aboard) return "aboard";
        if (s.Carrying != 0) return "carrying";
        return s.Running ? "running" : "afoot";
    }
}
