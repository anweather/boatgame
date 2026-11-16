using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What a stretch of play was like, in numbers (for tools/tour.sh: the cheap way to see whether the
// game has got harder to play or worse to look at, without looking at pictures). Between Begin and
// Report it follows the raft and the view: how far the raft went and how far toward where it was
// meant to go, how long it sat on the ground, how far it tipped and how high and low the sea carried
// it, whether you stayed aboard, the slowest frame, and how often the view was inside or against
// something solid (and what).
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
    }

    void Update()
    {
        if (label == null) return;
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
        }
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

    /// <summary>The stretch in a line.</summary>
    public string Report()
    {
        if (label == null) return "no stretch begun";
        var inv = System.Globalization.CultureInfo.InvariantCulture;
        var made = raft != null ? raft.transform.position - from : Vector3.zero;
        made.y = 0f;
        string line = string.Format(inv, "{0}: {1:0} s", label, time);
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
