using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

// A probe for the sailing test (U1 step 6): puts copies of a boat out on the open sea, each held by an
// autopilot at a fixed angle off the wind, lets them settle, and reports each one's steady speed, heel
// and leeway: the boat's polar, to set beside its paper card (docs/paper/boats.md). Run it in Play mode:
//   PolarProbe.Begin(BoatDesign.Canoe, seconds: 60)  ...  PolarProbe.Report
public class PolarProbe : MonoBehaviour
{
    public static string Report { get; private set; } = "";
    public static bool Running { get; private set; }

    static readonly float[] Angles = { 40f, 55f, 70f, 90f, 115f, 140f, 165f, 180f };

    public static void Begin(BoatDesign design, float seconds = 60f, float rowing = 0f, float timeScale = 4f, float sail = 1f)
    {
        var go = new GameObject("Polar probe");
        go.AddComponent<PolarProbe>().StartCoroutine(Run(go, design, seconds, rowing, timeScale, sail));
    }

    static IEnumerator Run(GameObject host, BoatDesign design, float seconds, float rowing, float timeScale, float sail)
    {
        Running = true;
        Report = "";
        var template = Object.FindFirstObjectByType<Boat>();
        var sea = Sea.Instance;
        var wind = sea.weather.Wind;
        var from = -new Vector3(wind.x, 0f, wind.z).normalized;
        var boats = new List<Boat>();
        for (int i = 0; i < Angles.Length; i++)
        {
            var at = new Vector3(-2500f + i * 80f, 0f, -2000f);
            var heading = Quaternion.LookRotation(Quaternion.Euler(0f, Angles[i], 0f) * from, Vector3.up);
            var go = new GameObject($"{design.name} at {Angles[i]}");
            go.SetActive(false);
            go.transform.SetPositionAndRotation(at, heading);
            go.AddComponent<Rigidbody>();
            go.AddComponent<Hull>();
            var b = go.AddComponent<Boat>();
            b.design = Copy(design);
            b.hullMaterial = template.hullMaterial;
            b.sailMaterial = template.sailMaterial;
            b.trimMaterial = template.trimMaterial;
            b.waterMaterial = template.waterMaterial;
            b.maskMaterial = template.maskMaterial;
            var pilot = go.AddComponent<Autopilot>();
            pilot.offWind = Angles[i];
            pilot.row = rowing;
            go.SetActive(true);
            b.Sail.set = sail;
            boats.Add(b);
        }

        float oldScale = Time.timeScale;
        Time.timeScale = timeScale;
        // Settle, then measure over the last third.
        float settle = seconds * 2f / 3f, t = 0f;
        while (t < settle)
        {
            t += Time.deltaTime;
            yield return null;
        }
        var speed = new float[boats.Count];
        var heel = new float[boats.Count];
        var leeway = new float[boats.Count];
        var made = new float[boats.Count];
        var off = new float[boats.Count];
        var course = new Vector3[boats.Count];
        var water = new float[boats.Count];
        int n = 0;
        var start = new Vector3[boats.Count];
        for (int i = 0; i < boats.Count; i++) start[i] = boats[i].transform.position;
        float measured = 0f;
        while (measured < seconds - settle)
        {
            measured += Time.deltaTime;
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
                water[i] = Mathf.Max(water[i], b.Bilge.Fill);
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
        Time.timeScale = oldScale;

        var r = new StringBuilder();
        r.Append($"{design.name}{(sea.flat ? " (flat water)" : "")}, wind {sea.weather.WindSpeed:0} m/s (strength {sea.weather.windStrength:0}), sea {sea.Waves.SignificantHeight:0.0} m, rowing {rowing:0.0}, sail {(sail > 0.99f ? "full" : sail > 0.01f ? "reefed" : "furled")}\n");
        r.Append("off wind | knots | heel | leeway | upwind kn | off course | most water\n");
        for (int i = 0; i < boats.Count; i++)
        {
            float kn = speed[i] / n * 1.94384f;
            r.Append($"{Angles[i],7:0}° | {kn,5:0.0} | {heel[i] / n,3:0}° | {leeway[i] / n,5:0}° | {made[i] * 1.94384f,6:0.0} | {off[i] / n,4:0}° | {water[i],5:P0}{(boats[i].Bilge.Swamped ? " swamped" : "")}\n");
            Object.Destroy(boats[i].gameObject);
        }
        Report = r.ToString();
        Running = false;
        Object.Destroy(host);
    }

    static BoatDesign Copy(BoatDesign d) => JsonUtility.FromJson<BoatDesign>(JsonUtility.ToJson(d));
}
