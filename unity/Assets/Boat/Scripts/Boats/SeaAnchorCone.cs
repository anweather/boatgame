using UnityEngine;

// The sea anchor's cone as a mesh, one for every boat: its mouth a metre round at the origin, its tip a metre ahead along +z.
public static class SeaAnchorCone
{
    static Mesh made;

    public static Mesh Mesh => made != null ? made : made = Made();

    static Mesh Made()
    {
        const int Sides = 16;
        var v = new Vector3[Sides * 2 * 2];
        var t = new int[Sides * 6];
        for (int i = 0; i < Sides; i++)
        {
            float a = i * Mathf.PI * 2f / Sides, b = (i + 1) * Mathf.PI * 2f / Sides;
            var ra = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f);
            var rb = new Vector3(Mathf.Cos(b), Mathf.Sin(b), 0f);
            var tip = new Vector3(0f, 0f, 1f);
            int k = i * 4;
            v[k] = ra; v[k + 1] = rb; v[k + 2] = tip; v[k + 3] = tip;
            t[i * 6] = k; t[i * 6 + 1] = k + 2; t[i * 6 + 2] = k + 1;
            t[i * 6 + 3] = k; t[i * 6 + 4] = k + 1; t[i * 6 + 5] = k + 3;
        }
        var mesh = new Mesh { name = "Sea anchor cone", vertices = v, triangles = t };
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return mesh;
    }
}
