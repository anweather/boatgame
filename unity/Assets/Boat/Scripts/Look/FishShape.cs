using System.Collections.Generic;
using UnityEngine;

// A fish as a few faces, made from numbers: a body deeper than it is wide, a tail fin and a fin on its
// back, a metre from nose to tail tip (Fish.cs scales it to the kind's length). Each point carries how
// far back along the fish it is (the mesh's colour, r: 0 at the nose, 1 at the tail's tip), which
// Fish.shader swims it by. A shark is longer and lower with a tall fin; a reef fish is deep-bodied.
public static class FishShape
{
    public static Mesh Build(FishKind kind)
    {
        var verts = new List<Vector3>();
        var colors = new List<Color>();
        var tris = new List<int>();

        void Tri(Vector3 a, Vector3 b, Vector3 c)
        {
            int v = verts.Count;
            verts.Add(a); verts.Add(b); verts.Add(c);
            foreach (var p in new[] { a, b, c }) colors.Add(new Color(Mathf.InverseLerp(0.5f, -0.5f, p.z), 0f, 0f, 1f));
            tris.Add(v); tris.Add(v + 1); tris.Add(v + 2);
        }

        bool shark = kind == FishKind.Shark, reef = kind == FishKind.Reef;
        float deep = reef ? 0.2f : shark ? 0.09f : 0.11f, wide = shark ? 0.08f : 0.045f;
        // The body: two rings between the nose and the root of the tail.
        var nose = new Vector3(0f, 0f, 0.5f);
        var root = new Vector3(0f, 0f, -0.3f);
        Vector3[] Ring(float z, float scale) => new[]
        {
            new Vector3(wide * scale, 0f, z), new Vector3(0f, deep * scale, z), new Vector3(-wide * scale, 0f, z), new Vector3(0f, -deep * scale * 0.9f, z),
        };
        var fore = Ring(0.22f, 1f);
        var aft = Ring(-0.08f, 0.8f);
        for (int i = 0; i < 4; i++)
        {
            int j = (i + 1) % 4;
            Tri(nose, fore[j], fore[i]);
            Tri(fore[i], fore[j], aft[j]);
            Tri(fore[i], aft[j], aft[i]);
            Tri(root, aft[i], aft[j]);
        }
        // The tail: a forked fin, upright.
        float fin = shark ? 0.2f : 0.16f;
        Tri(root, new Vector3(0f, fin, -0.5f), new Vector3(0f, 0f, -0.4f));
        Tri(root, new Vector3(0f, 0f, -0.4f), new Vector3(0f, -fin * (shark ? 0.6f : 1f), -0.5f));
        // The fin on its back.
        float back = shark ? 0.2f : 0.07f;
        Tri(new Vector3(0f, deep * 0.95f, 0.16f), new Vector3(0f, deep + back, -0.02f), new Vector3(0f, deep * 0.8f, -0.1f));

        var mesh = new Mesh { name = kind.name, hideFlags = HideFlags.DontSave };
        mesh.SetVertices(verts);
        mesh.SetColors(colors);
        mesh.SetTriangles(tris, 0);
        mesh.RecalculateNormals();
        mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 1.3f);
        return mesh;
    }
}
