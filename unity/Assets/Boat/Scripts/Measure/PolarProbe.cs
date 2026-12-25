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
    public static string Report { get; private set; } = "";
    public static bool Running { get; private set; }

    const int TowedFrom = 900;
    const float Knots = 1.94384f, Apart = 80f;

    static readonly float[] Angles = { 40f, 55f, 70f, 90f, 115f, 140f, 165f, 180f };

    BoatDesign design;
    float seconds, rowing, sail;
    int pair, masts, sails;
    bool outrigger, woven, tow, free;
    Boat template;
    Sea sea;
    Vector3 from;

    public static void Begin(BoatDesign design, float seconds = 60f, float rowing = 0f, float timeScale = 4f, float sail = 1f, int pair = 0, bool outrigger = false, bool woven = false, bool tow = false, int masts = 0, int sails = 0, bool free = false)
    {
        var p = new GameObject("Polar probe").AddComponent<PolarProbe>();
        (p.design, p.seconds, p.rowing, p.sail) = (design, seconds, rowing, sail);
        (p.pair, p.masts, p.sails) = (outrigger ? 2 : pair, masts, sails);
        (p.outrigger, p.woven, p.tow, p.free) = (outrigger, woven, tow, free);
        p.StartCoroutine(p.Run(timeScale));
    }

    sealed class Sailed
    {
        public Boat boat;
        public Loose log;
        public float angle, heel, off, water, mast, beam;
        public Vector3 course, start;

        public void Look(Vector3 from)
        {
            var fwd = Vector3.ProjectOnPlane(boat.transform.forward, Vector3.up).normalized;
            heel += Mathf.Abs(Vector3.SignedAngle(Vector3.ProjectOnPlane(Vector3.up, boat.transform.forward), boat.transform.up, boat.transform.forward));
            course += fwd;
            off += Mathf.Abs(Vector3.Angle(fwd, from) - angle);
            foreach (var c in boat.Craft)
            {
                water = Mathf.Max(water, c.Bilge.Fill);
                mast = Mathf.Max(mast, c.Rig.MastStrain);
            }
            foreach (var one in boat.Lashing.Beams) beam = Mathf.Max(beam, one.Strain);
        }
    }

    IEnumerator Run(float timeScale)
    {
        Running = true;
        Report = "";
        if (SkyInScene.Handed.Here) SkyInScene.Handed.InScene.driveSea = false;
        template = FindFirstObjectByType<Boat>();
        sea = SeaInScene.Handed.InScene;
        var wind = sea.weather.Wind;
        from = -new Vector3(wind.x, 0f, wind.z).normalized;
        var all = new List<Sailed>();
        for (int i = 0; i < Angles.Length; i++) all.Add(PutOut(i));
        float oldScale = GameClock.Multiplier;
        GameClock.SetMultiplier(timeScale);
        float settle = seconds * 2f / 3f;
        for (float t = 0f; t < settle; t += GameClock.Step) yield return null;
        foreach (var one in all) one.start = one.boat.transform.position;
        int frames = 0;
        float measured = 0f;
        while (measured < seconds - settle)
        {
            measured += GameClock.Step;
            foreach (var one in all) one.Look(from);
            frames++;
            yield return null;
        }
        var ends = all.ConvertAll(one => one.boat.transform.position);
        GameClock.SetMultiplier(oldScale);
        var r = new StringBuilder(Heading());
        for (int i = 0; i < all.Count; i++)
        {
            r.Append(Row(all[i], ends[i] - all[i].start, Mathf.Max(measured, 0.01f), frames));
            foreach (var c in new List<Boat>(all[i].boat.Craft)) if (c != all[i].boat) Destroy(c.gameObject);
            Destroy(all[i].boat.gameObject);
        }
        foreach (var one in all) if (one.log != null) LooseThings.Instance.Remove(one.log);
        Report = r.ToString();
        Running = false;
        Destroy(gameObject);
    }

    Sailed PutOut(int i)
    {
        float angle = Angles[i];
        var at = new Vector3(-2500f + i * Apart, 0f, -2000f);
        var heading = Quaternion.LookRotation(Quaternion.Euler(0f, angle, 0f) * from, Vector3.up);
        var b = Make(design, at, heading, $"{design.name} at {angle}");
        if (woven) b.Rig.Fit(SailCloth.Woven);
        if (pair > 0) LashAMate(b, at, heading, angle);
        ManAt(b);
        var pilot = b.gameObject.AddComponent<Autopilot>();
        pilot.offWind = angle;
        pilot.row = rowing;
        pilot.steers = !free;
        b.SetSails(sail);
        for (int m = masts; masts > 0 && m < b.MastCount; m++) b.SailOf(m).set = 0f;
        for (int m = 0; sails > 0 && m < b.MastCount; m++) b.SailOf(m).set = (sails >> m & 1) != 0 ? sail : 0f;
        return new Sailed { boat = b, angle = angle, log = tow ? TowALog(b, i, at, heading) : null };
    }

    void ManAt(Boat b) => b.Crew.Add(new CrewStub { Place = new Vector3(0f, Sailor.Floor(design), 0f) });

    void LashAMate(Boat b, Vector3 at, Quaternion heading, float angle)
    {
        var mate = outrigger
            ? Make(BoatDesign.Float, at + heading * Vector3.left * 2.1f, heading, $"Float at {angle}")
            : Make(design, at + heading * Vector3.right * (design.beam + 1.6f), heading, $"{design.name} at {angle}, lashed");
        for (int k = 0; k < pair; k++) BoatLashing.Lash(b, mate);
        if (outrigger) return;
        mate.SetSails(sail);
        ManAt(mate);
    }

    static Loose TowALog(Boat b, int i, Vector3 at, Quaternion heading)
    {
        var things = LooseThings.Instance;
        if (things == null) return null;
        var log = things.MakeTimber(TowedFrom + i, at - heading * Vector3.forward * 10f, heading);
        things.DropAt(log, log.transform.position, heading, Vector3.zero);
        things.TowBy(log, b);
        if (log.TryGetComponent(out Tow line)) line.LayAstern();
        return log;
    }

    string Heading()
    {
        string what = outrigger ? $"{design.name} with an outrigger to port" : pair > 0 ? $"Two of the {design.name} lashed with {pair} beam{(pair > 1 ? "s" : "")}" : design.name;
        string with = (sea.flat ? " (flat water)" : "") + (woven ? $", the woven sail ({design.sailArea * BoatDesign.WovenSailShare:0} m2)" : "") + (tow ? $", towing a timber log ({Haul.TimberLength:0} m, {Haul.TimberMass:0} kg)" : "");
        string set = (sail > 0.99f ? "full" : sail > 0.01f ? "reefed" : "furled") + (masts > 0 ? $" on {masts} of its masts" : "");
        return $"{what}{with}, wind {sea.weather.WindSpeed:0} m/s (strength {sea.weather.windStrength:0}), sea {sea.Waves.SignificantHeight:0.0} m, rowing {rowing:0.0}, sail {set}\n"
            + "off wind | knots | heel | leeway | upwind kn | off course | most water | mast strain | beam strain" + (free ? $" | heading drift over {seconds:0} s, the helm left centred" : "") + "\n";
    }

    string Row(Sailed one, Vector3 moved, float time, int frames)
    {
        var b = one.boat;
        moved.y = 0f;
        float knots = moved.magnitude / time * Knots, made = Vector3.Dot(moved, from) / time * Knots;
        float leeway = moved.magnitude > 1f ? Mathf.Abs(Vector3.SignedAngle(one.course, moved, Vector3.up)) : 0f;
        string row = $"{one.angle,7:0}° | {knots,5:0.0} | {one.heel / frames,3:0}° | {leeway,5:0}° | {made,6:0.0} | {one.off / frames,4:0}° | {one.water,5:P0}{(b.Bilge.Swamped ? " swamped" : "")} | {one.mast,4:P0}{(Broken(b) ? " broke" : "")} | ";
        int snapped = pair - b.Lashing.Beams.Count;
        row += pair > 0 ? $"{one.beam,4:P0}{(snapped > 0 ? $" {snapped} snapped" : "")}" : "-";
        if (free) row += $" | {Mathf.Abs(Mathf.DeltaAngle(Vector3.SignedAngle(from, Vector3.ProjectOnPlane(b.transform.forward, Vector3.up), Vector3.up), one.angle)),5:0.0}°";
        return row + "\n";
    }

    static bool Broken(Boat b)
    {
        foreach (var c in b.Craft) if (c.Rig.MastBroken) return true;
        return false;
    }

    Boat Make(BoatDesign design, Vector3 at, Quaternion heading, string name)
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
