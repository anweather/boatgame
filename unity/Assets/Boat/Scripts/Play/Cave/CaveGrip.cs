using UnityEngine;

// One thing in a place that a hand can close on: a line from a to b (a ledge's edge, a rung, a root, a friend's palm where the two are one), and which way the climber's side of it is. A place lists them; nothing else can be held. Feet says whether a foot finds a hold on it too, which is what lets a climber with one hand full go on.
public sealed class CaveGrip
{
    public enum Kind { Ledge, Rung, Root, Palm }

    public Kind kind;
    public Vector3 a, b, side;
    public bool offered = true;

    public CaveGrip(Kind kind, Vector3 a, Vector3 b, Vector3 side)
    {
        this.kind = kind;
        this.a = a;
        this.b = b;
        this.side = new Vector3(side.x, 0f, side.z).normalized;
    }

    public bool Feet => kind != Kind.Palm;

    public Vector3 Nearest(Vector3 to)
    {
        var d = b - a;
        float long_ = d.sqrMagnitude;
        return long_ < 1e-8f ? a : a + d * Mathf.Clamp01(Vector3.Dot(to - a, d) / long_);
    }
}
