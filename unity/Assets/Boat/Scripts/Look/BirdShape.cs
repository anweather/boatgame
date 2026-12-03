using System.Collections.Generic;
using UnityEngine;

// A sea bird as a few faces, made from numbers: a body, two wings and a tail, a metre from wing tip to
// wing tip (Birds.cs scales it to the kind's span). The wings' points carry how far out along the
// wing they are (the mesh's colour, r: 0 at the body, 1 at the tip), which Bird.shader flaps them by.
// Each kind has its own cut: the tern slight with a forked tail, the booby stout and pointed at both
// ends, the frigatebird all angles with a long scissor tail.
public static class BirdShape
{
    public static Mesh Build(BirdKind kind)
    {
        var verts = new List<Vector3>();
        var colors = new List<Color>();
        var tris = new List<int>();

        void Tri(Vector3 a, Vector3 b, Vector3 c, float wa = 0f, float wb = 0f, float wc = 0f)
        {
            int v = verts.Count;
            verts.Add(a); verts.Add(b); verts.Add(c);
            colors.Add(new Color(wa, 0f, 0f, 1f)); colors.Add(new Color(wb, 0f, 0f, 1f)); colors.Add(new Color(wc, 0f, 0f, 1f));
            tris.Add(v); tris.Add(v + 1); tris.Add(v + 2);
        }

        bool frigate = kind == BirdKind.Frigatebird, booby = kind == BirdKind.Booby, hawk = kind == BirdKind.Hawk;
        float length = frigate ? 0.42f : booby ? 0.5f : 0.44f, girth = booby ? 0.06f : 0.045f;
        var bill = new Vector3(0f, 0f, length * 0.5f);
        var rump = new Vector3(0f, 0f, -length * 0.42f);
        var ring = new[] { new Vector3(girth, 0f, 0.05f), new Vector3(0f, girth, 0.05f), new Vector3(-girth, 0f, 0.05f), new Vector3(0f, -girth * 0.8f, 0.05f) };
        for (int i = 0; i < 4; i++)
        {
            Tri(bill, ring[(i + 1) % 4], ring[i]);
            Tri(rump, ring[i], ring[(i + 1) % 4]);
        }
        float chord = hawk ? 0.21f : frigate ? 0.11f : booby ? 0.12f : 0.13f, sweep = hawk ? 0.03f : frigate ? 0.2f : booby ? 0.08f : 0.1f, wrist = frigate ? 0.08f : 0.02f;
        for (int s = -1; s <= 1; s += 2)
        {
            var rootFront = new Vector3(s * 0.03f, 0.01f, 0.1f);
            var rootBack = new Vector3(s * 0.03f, 0.01f, 0.1f - chord);
            var midFront = new Vector3(s * 0.26f, 0.01f, 0.1f + wrist);
            var midBack = new Vector3(s * 0.26f, 0.01f, 0.1f + wrist - chord * 0.8f);
            var tip = new Vector3(s * 0.5f, 0.01f, 0.1f + wrist - sweep - chord * 0.3f);
            Tri(rootFront, midFront, rootBack, 0f, 0.52f, 0f);
            Tri(rootBack, midFront, midBack, 0f, 0.52f, 0.52f);
            Tri(midFront, tip, midBack, 0.52f, 1f, 0.52f);
        }
        float tail = frigate ? 0.3f : booby ? 0.14f : hawk ? 0.17f : 0.13f, fork = frigate ? 0.07f : booby || hawk ? 0f : 0.045f;
        var tailRoot = new Vector3(0f, 0f, -length * 0.3f);
        if (fork > 0f)
        {
            Tri(tailRoot + Vector3.right * 0.02f, tailRoot + new Vector3(fork, 0f, -tail), tailRoot + new Vector3(0f, 0f, -tail * 0.35f));
            Tri(tailRoot - Vector3.right * 0.02f, tailRoot + new Vector3(0f, 0f, -tail * 0.35f), tailRoot + new Vector3(-fork, 0f, -tail));
        }
        else if (hawk)
        {
            Tri(tailRoot + Vector3.right * 0.03f, tailRoot + new Vector3(0.09f, 0f, -tail), tailRoot + new Vector3(-0.09f, 0f, -tail));
            Tri(tailRoot + Vector3.right * 0.03f, tailRoot + new Vector3(-0.09f, 0f, -tail), tailRoot - Vector3.right * 0.03f);
        }
        else Tri(tailRoot + Vector3.right * 0.03f, tailRoot + new Vector3(0f, 0f, -tail), tailRoot - Vector3.right * 0.03f);

        var mesh = new Mesh { name = kind.name, hideFlags = HideFlags.DontSave };
        mesh.SetVertices(verts);
        mesh.SetColors(colors);
        mesh.SetTriangles(tris, 0);
        mesh.RecalculateNormals();
        mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 1.4f);
        return mesh;
    }
}
