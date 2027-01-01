using UnityEngine;

// The fine ground's skin drawn and stood on lower than it is where something is let into it (704, the steps in a path): what grows on it and what asks its height have it as it was.
public sealed partial class FineGround
{
    Vector3[] sunk;

    public Vector3[] Drawn => sunk ?? verts;

    public void Sink(System.Func<Vector2, float> by)
    {
        var drawn = new Vector3[verts.Length];
        GridRows.Each(verts.Length, k => drawn[k] = verts[k] - Vector3.up * by(new Vector2(verts[k].x, verts[k].z)));
        sunk = drawn;
    }
}
