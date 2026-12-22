using UnityEngine;

// A sea anchor (B287, GLOSSARY: sea anchor): a cone of sailcloth on the anchor's line, bent on in place of the stone for deep water, paid out and hauled in by a hand on the line as the stone is (D7). The hand works the line at its post (cleat); the line pulls at her stem near the water (stem, B314). Streamed, the cone sinks to Hang under the sea as far as its line lets it: hanging in the air off the stem it pulls nothing. In the water it lies still until the line is stretched, and the stretch pulls it after her as fast as its drag, 0.5 rho Cd A u^2, matches the line's pull; the line is nylon, stretching Stretches of its length at the cone's drag at StretchedAt m/s, so a sea that throws her about loads it gently. While the hand pays out the line runs: the cone takes line out with it and pulls nothing until all of it is out. It holds the bow to the sea in a storm, where the stone finds no bottom. The water at the cone is taken as still: its orbit 2 m down is left out.
public class SeaAnchor
{
    public const float Hang = 2f, Drag = 1.3f, WaterDensity = 1025f, Stretches = 0.05f, StretchedAt = 2f, ShortestSpring = 1f, StemOver = 0.25f;

    public float area, line = 36f, lets = 5f, hauls = 1.6f, stretch = Stretches;
    public Vector3 cleat, stem;

    public float Out { get; private set; }
    public Vector3 Cone { get; private set; }
    public float Pull { get; private set; }
    public float Wet { get; private set; }
    public bool Streamed => Out > 0f;
    public bool Taut { get; private set; }

    public SeaAnchor(BoatDesign d)
    {
        area = d.seaAnchorArea;
        line = d.seaAnchorLine;
        cleat = new Vector3(0f, 0f, d.length * 0.5f);
        stem = StemOf(d);
    }

    public static Vector3 StemOf(BoatDesign d) => new Vector3(0f, Mathf.Min(0f, BoatStep.WaterlineOf(d) + StemOver), d.WaterlineLength * 0.5f);

    public float DragFactor => 0.5f * WaterDensity * Drag * area;

    public float Stiffness => DragFactor * StretchedAt * StretchedAt / stretch;

    public void Restore(Vector3 cone, float lineOut)
    {
        Out = Mathf.Clamp(lineOut, 0f, line);
        Cone = cone;
        Pull = 0f;
    }

    public void Show(Vector3 cone, float lineOut, bool taut)
    {
        Cone = cone;
        Out = lineOut;
        Taut = taut;
    }

    public void Stow()
    {
        Out = 0f;
        Pull = 0f;
        Taut = false;
        Wet = 0f;
    }

    public void Step(IBody body, float work, System.Func<Vector3, float> seaHeightAt, float dt)
    {
        Pull = 0f;
        Taut = false;
        if (area <= 0f) return;
        var at = body.TransformPoint(stem);
        if (Out <= 0f)
        {
            if (work <= 0.3f) return;
            Cone = at;
        }
        bool paying = work > 0.3f;
        if (paying) Out = Mathf.Min(line, Out + lets * dt);
        else if (work < -0.3f) Out = Mathf.Max(0f, Out - hauls * dt);
        if (Out <= 0f)
        {
            Wet = 0f;
            return;
        }
        var cone = Cone;
        cone.y = seaHeightAt(cone) - Hang;
        var to = cone - at;
        float far = to.magnitude;
        if (far <= Out || far < 1e-3f)
        {
            Cone = cone;
            Wet = WetAt(cone, seaHeightAt);
            return;
        }
        var along = to / far;
        var reach = at + along * Out;
        Wet = WetAt(reach, seaHeightAt);
        if (Wet <= 0f)
        {
            Cone = reach;
            return;
        }
        if (paying)
        {
            Out = Mathf.Min(line, far);
            reach = at + along * Out;
            if (far <= Out)
            {
                Cone = cone;
                return;
            }
        }
        float stretched = far - Out, k = Stiffness / Mathf.Max(Out, ShortestSpring);
        float u = Mathf.Sqrt(k * stretched / (DragFactor * Wet));
        stretched -= Mathf.Min(u * dt, stretched);
        Cone = reach + along * stretched;
        Taut = true;
        Pull = k * stretched;
        body.AddForceAtPosition(along * Pull, at);
    }

    static float WetAt(Vector3 p, System.Func<Vector3, float> seaHeightAt) => Mathf.Clamp01((seaHeightAt(p) - p.y) / Hang);
}
