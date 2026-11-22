using UnityEngine;

// The building kit's carved tub (B233; BuildingKit.Tub), as numbers: a tub hollowed from one piece of wood, turned round its upright axis, a little narrower at its foot than at its belly, its rim rounded over and its hollow open at the top down to a floor; a unit tub (1 across, 1 high, its middle at 0) that a part scales. TubTests (core) proves it.
public static class TubShape
{
    public const int Sides = 14;

    static readonly Vector2[] Profile =
    {
        new(0f, -0.5f), new(0.42f, -0.5f), new(0.48f, -0.42f), new(0.5f, -0.05f), new(0.48f, 0.4f), new(0.47f, 0.48f),
        new(0.44f, 0.5f), new(0.4f, 0.47f), new(0.38f, -0.32f), new(0.3f, -0.38f), new(0f, -0.38f),
    };

    public static DockDeck.Shape Build(int sides)
    {
        var s = new DockDeck.Shape();
        float along = 0f;
        for (int k = 0; k + 1 < Profile.Length; k++)
        {
            var a = Profile[k];
            var b = Profile[k + 1];
            float next = along + (b - a).magnitude;
            for (int i = 0; i < sides; i++)
            {
                float t0 = i * Mathf.PI * 2f / sides, t1 = (i + 1) * Mathf.PI * 2f / sides;
                var p00 = Ring(a, t0);
                var p01 = Ring(a, t1);
                var p10 = Ring(b, t0);
                var p11 = Ring(b, t1);
                var n = Vector3.Cross(p11 - p00, p01 - p10).normalized;
                int at = s.verts.Count;
                s.verts.Add(p00);
                s.verts.Add(p01);
                s.verts.Add(p10);
                s.verts.Add(p11);
                for (int j = 0; j < 4; j++) s.normals.Add(n);
                float u0 = (float)i / sides * 3f, u1 = (float)(i + 1) / sides * 3f;
                s.uvs.Add(new Vector2(u0, along));
                s.uvs.Add(new Vector2(u1, along));
                s.uvs.Add(new Vector2(u0, next));
                s.uvs.Add(new Vector2(u1, next));
                s.tris.Add(at);
                s.tris.Add(at + 2);
                s.tris.Add(at + 1);
                s.tris.Add(at + 1);
                s.tris.Add(at + 2);
                s.tris.Add(at + 3);
            }
            along = next;
        }
        return s;
    }

    static Vector3 Ring(Vector2 p, float turn) => new(Mathf.Cos(turn) * p.x, p.y, Mathf.Sin(turn) * p.x);
}
