using System.Collections.Generic;
using UnityEngine;

// The far figure of one build made ready to be drawn many times in one draw (#149): its flat faces' points split where the plane or the colour changes, each on two bones at most, the fingers and toes given to the hand and the foot, the square of the person's own small picture it is painted from, and how far it moves when seated. The bones are the twenty-three from the root to the head. CrowdBake gives the frames; the shader (People/Shaders/CrowdPerson.shader) does with both what CrowdDrawn does here. Its shade is thrown past the nearest by a few of its own points (602, shade): round each bone a ring of six every hand's breadth, the widest there, so an arm stays an arm.
public sealed class CrowdMesh
{
    public const int Bones = PersonBones.FirstFinger;

    public readonly string name;
    public readonly Vector3[] points, normals, seated;
    public readonly int[] squares;
    public readonly PersonPiece[] parts;
    public readonly byte[] first, second;
    public readonly float[] share;
    public readonly int[] triangles, from, shade;

    public int Vertices => points.Length;
    public int Triangles => triangles.Length / 3;

    static int Kept(int bone)
    {
        while (bone >= Bones) bone = PersonBones.Parents[bone];
        return bone;
    }

    CrowdMesh(CrowdMesh of, Vector3[] points)
    {
        this.points = points;
        (name, normals, seated, squares, parts, first, second, share, triangles, from, shade) = (of.name, of.normals, of.seated, of.squares, of.parts, of.first, of.second, of.share, of.triangles, of.from, of.shade);
    }

    public CrowdMesh With(Vector3[] moved) => new(this, moved);

    public CrowdMesh(PersonShape shape)
    {
        name = shape.name;
        var corner = shape.CornerNormals(shape.points);
        var moved = new Vector3[shape.points.Length];
        shape.Moved(moved, PersonShape.Seated, 1f);
        var at = new Dictionary<(int, int, int), int>();
        var of = new List<int>();
        var n = new List<Vector3>();
        var c = new List<int>();
        var part = new List<PersonPiece>();
        triangles = new int[shape.corners.Length];
        for (int i = 0; i < triangles.Length; i++)
        {
            int f = i / 3;
            var key = (shape.corners[i], shape.planes[f], shape.squares[f]);
            if (!at.TryGetValue(key, out int v))
            {
                at[key] = v = of.Count;
                of.Add(shape.corners[i]);
                n.Add(corner[i]);
                c.Add(shape.squares[f]);
                part.Add(shape.parts[f]);
            }
            triangles[i] = v;
        }
        int count = of.Count;
        from = of.ToArray();
        points = new Vector3[count];
        seated = new Vector3[count];
        first = new byte[count];
        second = new byte[count];
        share = new float[count];
        normals = n.ToArray();
        squares = c.ToArray();
        parts = part.ToArray();
        var weigh = new float[Bones];
        for (int v = 0; v < count; v++)
        {
            int p = of[v];
            points[v] = shape.points[p];
            seated[v] = moved[p];
            System.Array.Clear(weigh, 0, Bones);
            for (int k = p * 4; k < p * 4 + 4; k++) weigh[Kept(shape.bones[k])] += shape.weights[k] / 255f;
            int a = 0, b = -1;
            for (int k = 1; k < Bones; k++)
                if (weigh[k] > weigh[a]) a = k;
            for (int k = 0; k < Bones; k++)
                if (k != a && weigh[k] > 0f && (b < 0 || weigh[k] > weigh[b])) b = k;
            first[v] = (byte)a;
            second[v] = (byte)(b < 0 ? a : b);
            share[v] = b < 0 ? 1f : weigh[a] / (weigh[a] + weigh[b]);
        }
        shade = Lighter();
    }

    public const float ShadeRing = 0.13f;
    public const int ShadeSides = 6;

    int[] Lighter()
    {
        var stands = StandsFor();
        var known = new HashSet<(int, int, int)>();
        var left = new List<int>();
        for (int t = 0; t < triangles.Length; t += 3)
        {
            int a = stands[triangles[t]], b = stands[triangles[t + 1]], c = stands[triangles[t + 2]];
            if (a == b || b == c || c == a) continue;
            int least = Mathf.Min(a, Mathf.Min(b, c)), most = Mathf.Max(a, Mathf.Max(b, c));
            if (!known.Add((least, a + b + c - least - most, most))) continue;
            left.Add(a);
            left.Add(b);
            left.Add(c);
        }
        return left.ToArray();
    }

    int[] StandsFor()
    {
        Vector3[] lo = new Vector3[Bones], hi = new Vector3[Bones];
        for (int b = 0; b < Bones; b++) (lo[b], hi[b]) = (Vector3.one * float.MaxValue, Vector3.one * float.MinValue);
        for (int v = 0; v < points.Length; v++)
        {
            lo[first[v]] = Vector3.Min(lo[first[v]], points[v]);
            hi[first[v]] = Vector3.Max(hi[first[v]], points[v]);
        }
        var place = new (int, int, int)[points.Length];
        var widest = new Dictionary<(int, int, int), (float off, int v)>();
        for (int v = 0; v < points.Length; v++)
        {
            int bone = first[v];
            Vector3 wide = hi[bone] - lo[bone], off = points[v] - (lo[bone] + hi[bone]) * 0.5f;
            bool across = wide.x > wide.y && wide.x > wide.z, deep = !across && wide.z > wide.y;
            float along = across ? off.x : deep ? off.z : off.y, one = across ? off.y : off.x, two = deep ? off.y : off.z, length = across ? wide.x : deep ? wide.z : wide.y;
            int rings = Mathf.Max(1, Mathf.RoundToInt(length / ShadeRing)), ring = Mathf.RoundToInt((along / Mathf.Max(length, 1e-4f) + 0.5f) * rings);
            place[v] = (bone, ring, Mathf.FloorToInt(Mathf.Repeat(Mathf.Atan2(two, one) / (2f * Mathf.PI), 1f) * ShadeSides));
            float away = one * one + two * two;
            if (!widest.TryGetValue(place[v], out var was) || away > was.off) widest[place[v]] = (away, v);
        }
        return System.Array.ConvertAll(place, k => widest[k].v);
    }

    public Vector4[] Moves(PersonShape shape, string face)
    {
        var moves = new Vector4[Vertices];
        if (!shape.shapes.TryGetValue(face, out var s)) return moves;
        var by = new Vector3[shape.points.Length];
        for (int i = 0; i < s.of.Length; i++) by[s.of[i]] = s.by[i];
        for (int v = 0; v < moves.Length; v++) moves[v] = new Vector4(by[from[v]].x, by[from[v]].y, by[from[v]].z, 0f);
        return moves;
    }
}
