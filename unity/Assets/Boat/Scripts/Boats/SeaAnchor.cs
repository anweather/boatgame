using UnityEngine;

// A sea anchor (B287, GLOSSARY: sea anchor): a cone of sailcloth on the anchor's line, bent on in place of the stone for deep water, paid out and hauled in by a hand on the line as the stone is (D7). Streamed, it hangs Hang under the sea where the line's length puts it and pulls the bow toward it as the boat drags it through the water, 0.5 rho Cd A |u| u, u how fast the line drags the cone; with the line slack it lies still. It holds the bow to the sea in a storm, where the stone finds no bottom. The water at the cone is taken as still: its orbit 2 m down is left out.
public class SeaAnchor
{
    public const float Hang = 2f, Drag = 1.3f, WaterDensity = 1025f;

    public float area, line = 36f, lets = 5f, hauls = 1.6f;
    public Vector3 cleat;

    public float Out { get; private set; }
    public Vector3 Cone { get; private set; }
    public float Pull { get; private set; }
    public bool Streamed => Out > 0f;
    public bool Taut { get; private set; }

    public SeaAnchor(BoatDesign d)
    {
        area = d.seaAnchorArea;
        cleat = new Vector3(0f, 0f, d.length * 0.5f);
    }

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
    }

    public void Step(IBody body, float work, System.Func<Vector3, float> seaHeightAt, float dt)
    {
        Pull = 0f;
        Taut = false;
        if (area <= 0f) return;
        var at = body.TransformPoint(cleat);
        if (Out <= 0f)
        {
            if (work <= 0.3f) return;
            Cone = at;
        }
        if (work > 0.3f) Out = Mathf.Min(line, Out + lets * dt);
        else if (work < -0.3f) Out = Mathf.Max(0f, Out - hauls * dt);
        if (Out <= 0f) return;
        var cone = Cone;
        cone.y = seaHeightAt(cone) - Hang;
        var to = cone - at;
        float far = to.magnitude;
        if (far <= Out || far < 1e-3f)
        {
            Cone = cone;
            return;
        }
        var along = to / far;
        Cone = at + along * Out;
        float u = Mathf.Max(0f, -Vector3.Dot(body.GetPointVelocity(at), along));
        Taut = true;
        Pull = 0.5f * WaterDensity * Drag * area * u * u;
        body.AddForceAtPosition(along * Pull, at);
    }
}
