using UnityEngine;

// A stone anchor on a line made fast at the bow (GLOSSARY: anchor). Its line is let out and hauled in
// by a hand on it (Grip.Anchor). Let go, the stone sinks straight down on its line; where the line is
// long enough to reach the bed it lies there, and the boat rides to it by the bow, head to the wind.
// It holds as an anchor does: best with three times the water's depth of line out, poorly on a short
// line, and past what it can hold it drags (a boat left with its sail set in a blow drags its anchor:
// the sign is the line standing taut and the stone's trail). Where the water is deeper than the line,
// it finds no bottom and holds nothing. Hauling in takes up the slack as the boat comes up to the
// stone; once the line is up and down the stone breaks out and comes aboard.
public class Anchor
{
    public float line = 36f, lets = 5f, hauls = 1.6f;
    public Vector3 cleat;

    public float Out { get; private set; }
    public Vector3 Stone { get; private set; }
    public bool OnBed { get; private set; }
    public float Pull { get; private set; }
    public float Holds { get; private set; }
    public bool Dragging { get; private set; }
    public bool DugIn { get; set; }
    public bool Holding => OnBed && Out > 0f;

    public static float Grip(float mass) => Mathf.Max(1200f, mass * 5f);

    public void Show(Vector3 stone, float lineOut, bool onBed)
    {
        Stone = stone;
        Out = lineOut;
        OnBed = onBed;
    }

    public void Restore(Vector3 stone, float lineOut, bool onBed)
    {
        Stone = stone;
        Out = Mathf.Clamp(lineOut, 0f, line);
        OnBed = onBed && Out > 0f;
        Dragging = false;
        Pull = 0f;
    }

    public void Stow()
    {
        Out = 0f;
        OnBed = Dragging = false;
        Pull = 0f;
    }

    public void Step(IBody body, float work, System.Func<Vector2, float> bed, float dt)
    {
        var at = body.TransformPoint(cleat);
        Pull = 0f;
        Dragging = false;
        if (Out <= 0f && work <= 0.3f) return;

        if (!OnBed)
        {
            if (work > 0.3f) Out = Mathf.Min(line, Out + lets * dt);
            else if (work < -0.3f) Out = Mathf.Max(0f, Out - hauls * dt);
            float floor = bed(new Vector2(at.x, at.z));
            float y = at.y - Out;
            if (Out > 0f && y <= floor + 0.15f)
            {
                OnBed = true;
                Stone = new Vector3(at.x, floor + 0.15f, at.z);
            }
            else Stone = new Vector3(at.x, y, at.z);
            return;
        }

        var to = Stone - at;
        float far = to.magnitude;
        float depth = Mathf.Max(0.5f, at.y - Stone.y);
        if (work > 0.3f) Out = Mathf.Min(line, Out + lets * dt);
        else if (work < -0.3f && far - Out < 0.35f) Out = Mathf.Max(0f, Out - hauls * dt);
        if (work < -0.3f && Out <= depth + 0.6f)
        {
            OnBed = false;
            Out = Mathf.Min(Out, depth);
            return;
        }
        if (far <= Out || far < 1e-3f) return;

        var along = to / far;
        float k = body.Mass * 6f, c = body.Mass * 3.5f;
        float pull = Mathf.Max(0f, k * (far - Out) - c * Vector3.Dot(body.GetPointVelocity(at), along));
        Holds = Grip(body.Mass) * Mathf.Lerp(0.3f, 1f, Mathf.InverseLerp(1.2f, 3f, Out / depth));
        var flat = new Vector3(along.x, 0f, along.z);
        float level = pull * flat.magnitude;
        if (level > Holds && !DugIn)
        {
            Dragging = true;
            float slip = Mathf.Min((level - Holds) / k, 3f * dt);
            var moved = Stone - flat.normalized * slip;
            moved.y = Mathf.Max(bed(new Vector2(moved.x, moved.z)), -200f) + 0.15f;
            if (at.y - moved.y > line) OnBed = false;
            Stone = moved;
            pull *= Holds / level;
        }
        Pull = pull;
        body.AddForceAtPosition(along * pull, at);
    }
}
