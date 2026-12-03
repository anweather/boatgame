using UnityEngine;

// Holds a boat on a heading against the wind and trims its sail as a good crew would: for the sailing
// probe (PolarProbe) now, and the start of a crew that can take a job (steer, trim) when a player
// doesn't. Steering is a plain proportional helm with a little damping.
[RequireComponent(typeof(Boat))]
public class Autopilot : MonoBehaviour
{
    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    [Tooltip("The heading to hold, in degrees off where the wind comes from (0 head to wind, 180 dead downwind); + to starboard tack.")]
    public float offWind = 90f;
    [Tooltip("Row as well (-1..1).")]
    public float row;
    public bool trim = true;
    public bool steers = true;
    [Tooltip("Bail when there's water in the hull, as a crew would (one bailer, two on a big boat).")]
    public bool bail = true;

    Boat boat;

    void Awake() => boat = GetComponent<Boat>();

    void Update()
    {
        using var cost = Cost.Of("Autopilot.Update");
        var sea = theSea;
        if (!sea.Here || boat.Sail == null) return;
        var wind = sea.Weather.Wind;
        var from = -new Vector3(wind.x, 0f, wind.z).normalized;
        // The heading: the wind's way round by offWind.
        var want = Quaternion.Euler(0f, offWind, 0f) * from;
        var fwd = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;
        float error = Vector3.SignedAngle(fwd, want, Vector3.up);
        float yawRate = boat.Body.angularVelocity.y * Mathf.Rad2Deg;
        boat.steer = steers ? Mathf.Clamp(error / 25f - yawRate / 40f, -1f, 1f) : 0f;
        boat.row = row;
        // Every hull of a lashed craft: its sail trimmed, its water bailed.
        foreach (var b in boat.Root.Craft)
        {
            b.bailing = bail && b.Bilge.Fill > 0.01f ? (b.design.rowers > 4 ? 2 : 1) : 0;
            if (trim) for (int m = 0; m < b.MastCount; m++) b.SailOf(m).sheet = Mathf.MoveTowards(b.SailOf(m).sheet, Helm.BestSheet(b.SailOf(m)), 40f * GameClock.Step);
        }
    }
}
