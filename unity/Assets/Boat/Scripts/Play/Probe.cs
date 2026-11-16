using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What a stretch of play was like, in numbers (for tools/tour.sh: the cheap way to see whether the
// game has got harder to play or worse to look at, without looking at pictures). Between Begin and
// Report it follows the raft and the view: how far the raft went and how far toward where it was
// meant to go, how long it sat on the ground, how far it tipped and how high and low the sea carried
// it, whether you stayed aboard, the slowest frame, and how often the view was inside or against
// something solid (and what). For a long stretch it can also steer the raft to a mark (a helmsman for
// tests, never in the game), say when the raft got there, and run the whole world faster meanwhile.
public class Probe : MonoBehaviour
{
    public static Probe Instance { get; private set; }

    string label;
    Boat raft;
    Vector3 from, toward;
    float time, aground, aboard, tilt, low, high, slowest, path;
    int frames, touching;
    Vector3 last;
    readonly Dictionary<string, int> touched = new();
    Vector3? mark;
    float arriveWithin = 30f, arrived = -1f, nearest, until, scale = 1f;
    bool ended;
    Vector3 track; // the raft's way over the ground, over some seconds (the helm's)
    float asked; // (real time) when whoever hurried the stretch last asked whether it was over
    static readonly Collider[] near = new Collider[8];

    void Awake() => Instance = this;

    /// <summary>Start a stretch: its name, and the way the raft is meant to go (flat; zero: nowhere in particular).</summary>
    public void Begin(string name, Vector3 way)
    {
        label = name;
        raft = null;
        foreach (var b in FindObjectsByType<Boat>(FindObjectsSortMode.None))
            if (b.design.awash && !b.Stowed) raft = b;
        from = last = raft != null ? raft.transform.position : Vector3.zero;
        way.y = 0f;
        toward = way.sqrMagnitude > 1e-4f ? way.normalized : Vector3.zero;
        time = aground = aboard = tilt = slowest = path = 0f;
        low = float.MaxValue;
        high = float.MinValue;
        frames = touching = 0;
        touched.Clear();
        arrived = -1f;
        nearest = float.MaxValue;
        ended = false;
        track = Vector3.zero;
    }

    /// <summary>Steer the raft to a mark (flat), as a helmsman would, until it comes within arriveWithin
    /// of it; null lets go of the helm. Only while a mark is set does it touch the raft's steering.</summary>
    public void SteerTo(Vector3? at)
    {
        if (mark != null && at == null && raft != null) raft.steer = 0f;
        mark = at;
    }

    /// <summary>How near the mark counts as there (m).</summary>
    public float ArriveWithin { get => arriveWithin; set => arriveWithin = value; }

    /// <summary>Run the world this many times as fast (Time.timeScale) for at most this many seconds of
    /// game time, or until the raft arrives; then back to 1, whatever the script that asked does.</summary>
    public void Hurry(float times, float forSeconds)
    {
        scale = times;
        until = time + forSeconds;
        ended = false;
        asked = Time.realtimeSinceStartup;
        Time.timeScale = times;
    }

    /// <summary>Whether a hurried stretch is over (arrived, or out of time): its numbers then stand still.
    /// Whoever hurried it must ask this now and then: unasked for 15 s (the script that asked was
    /// stopped), the stretch ends and the time scale goes back to 1.</summary>
    public bool Finished
    {
        get
        {
            asked = Time.realtimeSinceStartup;
            return label != null && ended;
        }
    }

    void Slow()
    {
        if (scale != 1f || Time.timeScale != 1f) Time.timeScale = 1f;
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
        float dt = Time.deltaTime;
        time += dt;
        frames++;
        if (frames > 3) slowest = Mathf.Max(slowest, Time.unscaledDeltaTime * 1000f);
        if (raft != null)
        {
            var p = raft.transform.position;
            path += new Vector2(p.x - last.x, p.z - last.z).magnitude;
            last = p;
            if (raft.Aground) aground += dt;
            var down = raft.transform.InverseTransformDirection(Vector3.down);
            tilt = Mathf.Max(tilt, down.y > 0f ? 180f : Mathf.Asin(Mathf.Clamp01(new Vector2(down.x, down.z).magnitude)) * Mathf.Rad2Deg);
            low = Mathf.Min(low, p.y);
            high = Mathf.Max(high, p.y);
            if (mark is Vector3 m)
            {
                var to = new Vector3(m.x - p.x, 0f, m.z - p.z);
                nearest = Mathf.Min(nearest, to.magnitude);
                if (arrived < 0f && to.magnitude <= arriveWithin) arrived = time;
            }
        }
        if (until > 0f && (time >= until || arrived >= 0f || Time.realtimeSinceStartup - asked > 15f)) { Slow(); ended = true; }
        var s = Sailor.Mine;
        if (s != null && s.Aboard) aboard += dt;
        // The view inside or against something solid.
        var cam = Camera.main;
        if (cam == null) return;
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
        if (label == null || ended || raft == null || !(mark is Vector3 m)) return;
        var p = raft.transform.position;
        var to = new Vector3(m.x - p.x, 0f, m.z - p.z);
        var fwd = Vector3.ProjectOnPlane(raft.transform.forward, Vector3.up);
        // (Over some seconds: the waves sway it to and fro under the steady way it makes.)
        var going = raft.Body.linearVelocity;
        going.y = 0f;
        track = Vector3.Lerp(track, going, 1f - Mathf.Exp(-Time.fixedDeltaTime / 3f));
        if (track.magnitude > 0.4f && Vector3.Angle(track, fwd) < 70f) fwd = track;
        if (to.sqrMagnitude < 0.01f || fwd.sqrMagnitude < 1e-4f) return;
        // And the sail trimmed as a crew would (Play/Helm): a square sail left braced at 45 degrees on a run
        // pushes the raft as much sideways as ahead, and it crabbed 40 degrees off its way (B22).
        if (raft.Sail != null) raft.Sail.sheet = Mathf.MoveTowards(raft.Sail.sheet, Helm.BestSheet(raft.Sail), 40f * Time.fixedDeltaTime);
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
        return line;
    }
}
