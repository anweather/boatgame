using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

// Whether the view stayed clear over a stretch (Probe): the frames the eyes were in or against something solid and what, and how near the player's own body came to them, for the body has no colliders.
public sealed class ViewClear
{
    const float TooNear = 0.12f, InFront = 50f;

    static readonly Collider[] near = new Collider[8];

    readonly Vector3[] bodyAt = new Vector3[6];
    readonly float[] bodyThick = new float[6];
    readonly Dictionary<string, int> touched = new();
    float bodyNearest = float.MaxValue;
    int touching, bodyIn, bodyFrames;
    string bodyWorst;

    public void Body(Camera cam, Sailor s)
    {
        int parts = s.Robot.ViewParts(bodyAt, bodyThick);
        bool inView = false;
        for (int i = 0; i < parts; i++)
        {
            var to = bodyAt[i] - cam.transform.position;
            float d = to.magnitude - bodyThick[i];
            if (d < bodyNearest) { bodyNearest = d; bodyWorst = Pose(s); }
            if (d < TooNear && Vector3.Angle(cam.transform.forward, to) < InFront) inView = true;
        }
        if (parts > 0) bodyFrames++;
        if (inView) bodyIn++;
    }

    public void Solids(Camera cam)
    {
        int n = Physics.OverlapSphereNonAlloc(cam.transform.position, TooNear, near, ~0, QueryTriggerInteraction.Ignore);
        if (n == 0) return;
        touching++;
        for (int i = 0; i < n; i++)
        {
            var boat = near[i].GetComponentInParent<Boat>();
            string what = boat != null ? boat.design.name : near[i].name;
            touched[what] = touched.TryGetValue(what, out int c) ? c + 1 : 1;
        }
    }

    public string SolidsSaid(int frames)
    {
        string said = string.Format(CultureInfo.InvariantCulture, "view in something {0:0.0}% of frames", frames > 0 ? touching * 100f / frames : 0f);
        return touched.Count == 0 ? said : said + " (" + string.Join(", ", touched.OrderByDescending(t => t.Value).Take(3).Select(t => t.Key)) + ")";
    }

    public string BodySaid() => bodyFrames == 0 ? ""
        : string.Format(CultureInfo.InvariantCulture, " | body nearest the view {0:0.00} m ({1}), in the view {2:0.0}%", bodyNearest, bodyWorst, bodyIn * 100f / bodyFrames);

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
