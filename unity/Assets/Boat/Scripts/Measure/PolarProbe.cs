using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

// A probe for the sailing test (U1 step 6): puts copies of a boat out on the open sea, each held by an
// autopilot at a fixed angle off the wind, lets them settle, and reports each one's steady speed, heel
// and leeway: the boat's polar, to set beside its paper card (docs/design/paper/boats.md). Run it in Play mode:
//   PolarProbe.Begin(BoatDesign.Canoe, seconds: 60)  ...  PolarProbe.Report
// With pair > 0 each is two of the boat lashed side by side with that many beams (a catamaran), and
// the report says how hard the beams worked and whether one snapped. With outrigger, each has a float
// lashed out to port on two booms instead.
public class PolarProbe : MonoBehaviour
{
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public static string Report { get; private set; } = "";
    public static bool Running { get; private set; }

    const int TowedFrom = 900;

    static readonly float[] Angles = { 40f, 55f, 70f, 90f, 115f, 140f, 165f, 180f };

    public static void Begin(BoatDesign design, float seconds = 60f, float rowing = 0f, float timeScale = 4f, float sail = 1f, int pair = 0, bool outrigger = false, bool woven = false, bool tow = false, int masts = 0, int sails = 0, bool free = false)
    {
        var go = new GameObject("Polar probe");
        go.AddComponent<PolarProbe>().StartCoroutine(Run(go, design, seconds, rowing, timeScale, sail, outrigger ? 2 : pair, outrigger, woven, tow, masts, sails, free));
    }

    static IEnumerator Run(GameObject host, BoatDesign design, float seconds, float rowing, float timeScale, float sail, int pair, bool outrigger, bool woven, bool tow, int masts, int sails, bool free)
    {
        Running = true;
        Report = "";
        if (SkyInScene.Handed.Here) SkyInScene.Handed.InScene.driveSea = false;
        var template = Object.FindFirstObjectByType<Boat>();
        var sea = SeaInScene.Handed.InScene;
        var wind = sea.weather.Wind;
        var from = -new Vector3(wind.x, 0f, wind.z).normalized;
        var boats = new List<Boat>();
        var logs = new List<Loose>();
        var things = LooseThings.Instance;
        for (int i = 0; i < Angles.Length; i++)
        {
            var at = new Vector3(-2500f + i * 80f, 0f, -2000f);
            var heading = Quaternion.LookRotation(Quaternion.Euler(0f, Angles[i], 0f) * from, Vector3.up);
            var b = Make(design, template, at, heading, $"{design.name} at {Angles[i]}");
            if (woven) b.Rig.Fit(SailCloth.Woven);
            if (pair > 0)
            {
                var mate = outrigger
                    ? Make(BoatDesign.Float, template, at + heading * Vector3.left * 2.1f, heading, $"Float at {Angles[i]}")
                    : Make(design, template, at + heading * Vector3.right * (design.beam + 1.6f), heading, $"{design.name} at {Angles[i]}, lashed");
                for (int k = 0; k < pair; k++) BoatLashing.Lash(b, mate);
                if (!outrigger)
                {
                    mate.SetSails(sail);
                    mate.Crew.Add(new CrewStub { Place = new Vector3(0f, Sailor.Floor(design), 0f) });
                }
            }
            // (Its crew: the one that steers, trims and bails, weighed at the middle, where a design's mass
            // counted it before crew were weighed where they stand, on its floor. B27.)
            b.Crew.Add(new CrewStub { Place = new Vector3(0f, Sailor.Floor(design), 0f) });
            var pilot = b.gameObject.AddComponent<Autopilot>();
            pilot.offWind = Angles[i];
            pilot.row = rowing;
            pilot.steers = !free;
            b.SetSails(sail);
            for (int m = masts; masts > 0 && m < b.MastCount; m++) b.SailOf(m).set = 0f;
            for (int m = 0; sails > 0 && m < b.MastCount; m++) b.SailOf(m).set = (sails >> m & 1) != 0 ? sail : 0f;
            boats.Add(b);
            if (tow && things != null)
            {
                var log = things.MakeTimber(TowedFrom + i, at - heading * Vector3.forward * 10f, heading);
                things.DropAt(log, log.transform.position, heading, Vector3.zero);
                things.TowBy(log, b);
                if (log.TryGetComponent(out Tow line)) line.LayAstern();
                logs.Add(log);
            }
        }

        float oldScale = GameClock.Multiplier;
        GameClock.SetMultiplier(timeScale);
        // Settle, then measure over the last third.
        float settle = seconds * 2f / 3f, t = 0f;
        while (t < settle)
        {
            t += GameClock.Step;
            yield return null;
        }
        var speed = new float[boats.Count];
        var heel = new float[boats.Count];
        var leeway = new float[boats.Count];
        var made = new float[boats.Count];
        var off = new float[boats.Count];
        var course = new Vector3[boats.Count];
        var water = new float[boats.Count];
        var mast = new float[boats.Count];
        var beam = new float[boats.Count];
        var beamsAtStart = new int[boats.Count];
        for (int i = 0; i < boats.Count; i++) beamsAtStart[i] = pair;
        int n = 0;
        var start = new Vector3[boats.Count];
        for (int i = 0; i < boats.Count; i++) start[i] = boats[i].transform.position;
        float measured = 0f;
        while (measured < seconds - settle)
        {
            measured += GameClock.Step;
            for (int i = 0; i < boats.Count; i++)
            {
                var b = boats[i];
                var v = b.Body.linearVelocity;
                var flat = new Vector3(v.x, 0f, v.z);
                var fwd = Vector3.ProjectOnPlane(b.transform.forward, Vector3.up).normalized;
                speed[i] += flat.magnitude;
                heel[i] += Mathf.Abs(Vector3.SignedAngle(Vector3.ProjectOnPlane(Vector3.up, b.transform.forward), b.transform.up, b.transform.forward));
                course[i] += fwd;
                off[i] += Mathf.Abs(Vector3.Angle(fwd, from) - Angles[i]);
                foreach (var c in b.Craft)
                {
                    water[i] = Mathf.Max(water[i], c.Bilge.Fill);
                    mast[i] = Mathf.Max(mast[i], c.Rig.MastStrain);
                }
                foreach (var bm in b.Lashing.Beams) beam[i] = Mathf.Max(beam[i], bm.Strain);
            }
            n++;
            yield return null;
        }
        // Over the whole measure, not moment to moment: the waves' own orbits swing a boat about each wave.
        for (int i = 0; i < boats.Count; i++)
        {
            var moved = boats[i].transform.position - start[i];
            moved.y = 0f;
            float time = Mathf.Max(measured, 0.01f);
            made[i] = Vector3.Dot(moved, from) / time; // speed made good toward the wind (m/s)
            speed[i] = moved.magnitude / time * n; // the speed made good (divided by n below)
            leeway[i] = moved.magnitude > 1f ? Mathf.Abs(Vector3.SignedAngle(course[i], moved, Vector3.up)) * n : 0f;
        }
        GameClock.SetMultiplier(oldScale);

        var r = new StringBuilder();
        r.Append($"{(outrigger ? $"{design.name} with an outrigger to port" : pair > 0 ? $"Two of the {design.name} lashed with {pair} beam{(pair > 1 ? "s" : "")}" : design.name)}{(sea.flat ? " (flat water)" : "")}{(woven ? $", the woven sail ({design.sailArea * BoatDesign.WovenSailShare:0} m2)" : "")}{(tow ? $", towing a timber log ({Haul.TimberLength:0} m, {Haul.TimberMass:0} kg)" : "")}, wind {sea.weather.WindSpeed:0} m/s (strength {sea.weather.windStrength:0}), sea {sea.Waves.SignificantHeight:0.0} m, rowing {rowing:0.0}, sail {(sail > 0.99f ? "full" : sail > 0.01f ? "reefed" : "furled")}{(masts > 0 ? $" on {masts} of its masts" : "")}\n");
        r.Append("off wind | knots | heel | leeway | upwind kn | off course | most water | mast strain | beam strain" + (free ? $" | heading drift over {seconds:0} s, the helm left centred" : "") + "\n");
        for (int i = 0; i < boats.Count; i++)
        {
            float kn = speed[i] / n * 1.94384f;
            r.Append($"{Angles[i],7:0}° | {kn,5:0.0} | {heel[i] / n,3:0}° | {leeway[i] / n,5:0}° | {made[i] * 1.94384f,6:0.0} | {off[i] / n,4:0}° | {water[i],5:P0}{(boats[i].Bilge.Swamped ? " swamped" : "")} | {mast[i],4:P0}{(Broken(boats[i]) ? " broke" : "")} | ");
            r.Append(pair > 0 ? $"{beam[i],4:P0}{(boats[i].Lashing.Beams.Count < beamsAtStart[i] ? $" {beamsAtStart[i] - boats[i].Lashing.Beams.Count} snapped" : "")}" : "-");
            if (free) r.Append($" | {Mathf.Abs(Mathf.DeltaAngle(Vector3.SignedAngle(from, Vector3.ProjectOnPlane(boats[i].transform.forward, Vector3.up), Vector3.up), Angles[i])),5:0.0}°");
            r.Append("\n");
            foreach (var c in new List<Boat>(boats[i].Craft)) if (c != boats[i]) Object.Destroy(c.gameObject);
            Object.Destroy(boats[i].gameObject);
        }
        foreach (var log in logs) if (log != null) things.Remove(log);
        Report = r.ToString();
        Running = false;
        Object.Destroy(host);
    }

    static bool Broken(Boat b)
    {
        foreach (var c in b.Craft) if (c.Rig.MastBroken) return true;
        return false;
    }

    static Boat Make(BoatDesign design, Boat template, Vector3 at, Quaternion heading, string name)
    {
        var go = new GameObject(name);
        go.SetActive(false);
        go.transform.SetPositionAndRotation(at, heading);
        go.AddComponent<Rigidbody>();
        go.AddComponent<Hull>();
        var b = go.AddComponent<Boat>();
        b.design = Copy(design);
        b.hullMaterial = template.hullMaterial;
        b.sailMaterial = template.sailMaterial;
        b.trimMaterial = template.trimMaterial;
        b.ropeMaterial = template.ropeMaterial;
        b.waterMaterial = template.waterMaterial;
        b.belowDeckWaterMaterial = template.belowDeckWaterMaterial;
        b.maskMaterial = template.maskMaterial;
        go.SetActive(true);
        return b;
    }

    static BoatDesign Copy(BoatDesign d) => JsonUtility.FromJson<BoatDesign>(JsonUtility.ToJson(d));
}
