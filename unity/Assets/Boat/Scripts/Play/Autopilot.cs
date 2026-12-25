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
        var want = HelmSums.HeadingWanted(wind, offWind);
        var fwd = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;
        float yawRate = boat.Body.angularVelocity.y * Mathf.Rad2Deg;
        boat.steer = HelmSums.Steered(steers, fwd, want, yawRate);
        boat.row = row;
        foreach (var b in boat.Root.Craft)
        {
            b.bailing = HelmSums.Bailers(bail, bail ? b.Bilge.Fill : 0f, b.design.rowers);
            if (trim) for (int m = 0; m < b.MastCount; m++) b.SailOf(m).sheet = HelmSums.Trimmed(b.SailOf(m).sheet, Helm.BestSheet(b.SailOf(m)), GameClock.Step);
        }
    }
}
