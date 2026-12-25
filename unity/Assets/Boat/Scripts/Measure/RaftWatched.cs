using System.Globalization;
using UnityEngine;

// How a raft fared over a stretch (Probe): how far she went and toward where she was meant to, how long she sat on the ground, how far she tipped, how high and low the sea carried her; each new worst tip is a TILT line of the scripted run's log.
public sealed class RaftWatched
{
    const float TiltSaidFrom = 15f;

    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    readonly Boat raft;
    readonly Vector3 from, toward;
    float aground, tiltSaid, low = float.MaxValue, high = float.MinValue;

    public float Tipped { get; private set; }

    public RaftWatched(Boat raft, Vector3 way)
    {
        this.raft = raft;
        from = raft != null ? raft.transform.position : Vector3.zero;
        way.y = 0f;
        toward = way.sqrMagnitude > 1e-4f ? way.normalized : Vector3.zero;
    }

    public float TippedNow()
    {
        var down = raft.transform.InverseTransformDirection(Vector3.down);
        return down.y > 0f ? 180f : Mathf.Asin(Mathf.Clamp01(new Vector2(down.x, down.z).magnitude)) * Mathf.Rad2Deg;
    }

    public void Look(string stretch, float time, Vector3 p, float tipped, Vector3? mark, ISea sea)
    {
        if (raft.Afloat.Aground) aground += GameClock.Step;
        if (TourRunner.Active && tipped > tiltSaid + 1f && tipped >= TiltSaidFrom)
        {
            tiltSaid = tipped;
            Debug.Log(string.Format(Inv, "TILT {0}: {1:0.0} deg at {2:0.0} s (roll {3:0.0}, pitch {4:0.0}), {5:0} m from the mark, aground {6}, the raft at {7:0.00} m, the water there {8:0.00} m",
                stretch, tipped, time, Mathf.Atan2(raft.transform.right.y, raft.transform.up.y) * Mathf.Rad2Deg,
                Mathf.Atan2(raft.transform.forward.y, raft.transform.up.y) * Mathf.Rad2Deg,
                mark is Vector3 m ? ProbeHelm.Flat(m, p) : -1f, raft.Afloat.Aground, p.y, sea.HeightAt(p)));
        }
        Tipped = Mathf.Max(Tipped, tipped);
        low = Mathf.Min(low, p.y);
        high = Mathf.Max(high, p.y);
    }

    public string Said(float time)
    {
        if (raft == null) return "";
        var made = raft.transform.position - from;
        made.y = 0f;
        string line = string.Format(Inv, " | raft went {0:0} m ({1:0.00} m/s)", made.magnitude, time > 0f ? made.magnitude / time : 0f);
        if (toward != Vector3.zero) line += string.Format(Inv, ", {0:0} m the way meant", Vector3.Dot(made, toward));
        return line + string.Format(Inv, " | aground {0:0} s | tipped to {1:0} deg | carried {2:0.0} to {3:0.0} m", aground, Tipped, low, high);
    }
}
