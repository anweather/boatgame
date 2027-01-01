// A far shape's own coarser shapes (brief 683), for where its triangles are smaller than a dot of the picture: islands thirty kilometres off were drawn with up to 393 thousand triangles for some hundred dots. The first has each heap of a tree's leaves as three faces where it had four to ten, its outline as wide and as high. In the others the corners of each cube of the shape so many metres wide are laid together as one, in the middle of them by how much of the shape hangs on each and somewhat up toward the highest, or outlines would sink, with their colour and their turn; triangles that come to nothing or twice are left out. Their corners lie after the whole one's and their triangles after its triangles, a part of one mesh each. How far off each is shown is At's: where the cube is a share of a dot.
using System.Collections.Generic;
using UnityEngine;

public static class FarCoarse
{
    public static readonly float[] Cells = { 8.5f, 18f };
    public const float Dots = 1f, HeapsAs = 4.2f, FewerBy = 0.62f, Held = 0.92f, WiderHeaps = 1.2f, HigherHeaps = 1.4f, Upward = 0.6f;
    public const int Fewest = 6000;

    public struct Part
    {
        public int first, count;
        public float cell;
    }

    public static int At(Part[] parts, float away, float pixel, int now)
    {
        int at = 0;
        for (int k = 1; k < parts.Length; k++)
            if (parts[k].cell <= Dots * pixel * away * (now >= k ? 1f / Held : 1f)) at = k;
        return at;
    }

    sealed class Laid
    {
        public readonly List<Vector3> verts = new(), normals = new();
        public readonly List<Color> colors = new();
        public readonly List<Vector2> lets = new();
        public readonly List<int> tris = new();

        public void Cut(int corners, int triangles)
        {
            verts.RemoveRange(corners, verts.Count - corners);
            normals.RemoveRange(corners, normals.Count - corners);
            colors.RemoveRange(corners, colors.Count - corners);
            lets.RemoveRange(corners, lets.Count - corners);
            tris.RemoveRange(triangles, tris.Count - triangles);
        }
    }

    public static ForestFar.Shape With(ForestFar.Shape shape)
    {
        int whole = shape.tris.Length;
        if (whole / 3 < Fewest) return shape;
        var laid = new Laid();
        var parts = new List<Part> { new() { first = 0, count = whole } };
        void Take(float cell, System.Action<ForestFar.Shape, Laid> lay)
        {
            int corners = laid.verts.Count, first = laid.tris.Count;
            lay(shape, laid);
            int count = laid.tris.Count - first;
            if (count > parts[^1].count * FewerBy) laid.Cut(corners, first);
            else parts.Add(new Part { first = whole + first, count = count, cell = cell });
        }
        if (shape.heaps != null) Take(HeapsAs, Heaps);
        foreach (float cell in Cells) Take(cell, (of, into) => Cubes(of, cell, into));
        return parts.Count == 1 ? shape : Joined(shape, laid, parts.ToArray());
    }

    static ForestFar.Shape Joined(ForestFar.Shape shape, Laid laid, Part[] parts) => new()
    {
        n = shape.n, step = shape.step, highest = shape.highest, smoke = shape.smoke, birds = shape.birds, things = shape.things, parts = parts,
        verts = Joined(shape.verts, laid.verts), normals = Joined(shape.normals, laid.normals), colors = Joined(shape.colors, laid.colors),
        was = shape.was == null ? null : WasAsIs(shape.was, laid), wasNormals = shape.was == null ? null : Joined(shape.wasNormals, laid.normals), changesFor = shape.changesFor,
        lets = shape.lets == null ? null : Joined(shape.lets, laid.lets), tris = Joined(shape.tris, laid.tris),
    };

    static Vector4[] WasAsIs(Vector4[] was, Laid laid)
    {
        var all = new Vector4[was.Length + laid.verts.Count];
        for (int k = 0; k < all.Length; k++)
        {
            int own = k - was.Length;
            all[k] = own < 0 ? was[k] : new Vector4(laid.verts[own].y, laid.colors[own].r, laid.colors[own].g, laid.colors[own].b);
        }
        return all;
    }

    static Vector3[] Joined(Vector3[] one, List<Vector3> more)
    {
        var all = new Vector3[one.Length + more.Count];
        for (int k = 0; k < all.Length; k++) all[k] = k < one.Length ? one[k] : more[k - one.Length];
        return all;
    }

    static Color[] Joined(Color[] one, List<Color> more)
    {
        var all = new Color[one.Length + more.Count];
        for (int k = 0; k < all.Length; k++) all[k] = k < one.Length ? one[k] : more[k - one.Length];
        return all;
    }

    static Vector2[] Joined(Vector2[] one, List<Vector2> more)
    {
        var all = new Vector2[one.Length + more.Count];
        for (int k = 0; k < all.Length; k++) all[k] = k < one.Length ? one[k] : more[k - one.Length];
        return all;
    }

    static int[] Joined(int[] one, List<int> more)
    {
        var all = new int[one.Length + more.Count];
        for (int k = 0; k < all.Length; k++) all[k] = k < one.Length ? one[k] : more[k - one.Length];
        return all;
    }

    static void Heaps(ForestFar.Shape shape, Laid into)
    {
        int own = shape.verts.Length, next = 0;
        for (int h = 0; h < shape.heaps.Length; h += 4)
        {
            var (from, to, first, over) = (shape.heaps[h], shape.heaps[h + 1], shape.heaps[h + 2], shape.heaps[h + 3]);
            for (; next < from; next++) into.tris.Add(shape.tris[next]);
            next = to;
            int rim = first + over;
            if (over == 1)
            {
                for (int k = 0; k < 3; k++) into.tris.AddRange(new[] { first, rim + k, rim + (k + 1) % 3 });
                continue;
            }
            int apex = own + into.verts.Count;
            var top = (shape.verts[first] + shape.verts[first + 1] + shape.verts[first + 2]) / 3f;
            var foot = (shape.verts[rim] + shape.verts[rim + 1] + shape.verts[rim + 2]) / 3f;
            Put(foot + (top - foot) * HigherHeaps, first);
            for (int k = 0; k < 3; k++) Put(foot + (shape.verts[rim + k] - foot) * WiderHeaps, rim + k);
            for (int k = 0; k < 3; k++) into.tris.AddRange(new[] { apex, apex + 1 + k, apex + 1 + (k + 1) % 3 });
        }
        for (; next < shape.tris.Length; next++) into.tris.Add(shape.tris[next]);

        void Put(Vector3 at, int like)
        {
            into.verts.Add(at);
            into.normals.Add(shape.normals[like]);
            into.colors.Add(shape.colors[like]);
            into.lets.Add(shape.lets == null ? Vector2.zero : shape.lets[like]);
        }
    }

    static float[] Weights(ForestFar.Shape shape)
    {
        var weights = new float[shape.verts.Length];
        for (int t = 0; t < shape.tris.Length; t += 3)
        {
            int a = shape.tris[t], b = shape.tris[t + 1], c = shape.tris[t + 2];
            float area = Vector3.Cross(shape.verts[b] - shape.verts[a], shape.verts[c] - shape.verts[a]).magnitude;
            weights[a] += area;
            weights[b] += area;
            weights[c] += area;
        }
        return weights;
    }

    static void Cubes(ForestFar.Shape shape, float cell, Laid into)
    {
        int count = shape.verts.Length, before = into.verts.Count, first = count + before;
        var weights = Weights(shape);
        var cubes = new Dictionary<(int, int, int), int>();
        var own = new int[count];
        var sums = new List<float>();
        var tones = new List<Vector4>();
        var highest = new List<float>();
        for (int k = 0; k < count; k++)
        {
            if (weights[k] <= 0f) continue;
            var v = shape.verts[k];
            float w = weights[k];
            var key = (Mathf.FloorToInt(v.x / cell), Mathf.FloorToInt(v.y / cell), Mathf.FloorToInt(v.z / cell));
            if (!cubes.TryGetValue(key, out int at))
            {
                cubes[key] = at = sums.Count;
                sums.Add(0f);
                tones.Add(Vector4.zero);
                highest.Add(float.MinValue);
                into.verts.Add(Vector3.zero);
                into.normals.Add(Vector3.zero);
                into.lets.Add(Vector2.zero);
            }
            own[k] = at;
            sums[at] += w;
            highest[at] = Mathf.Max(highest[at], v.y);
            into.verts[before + at] += v * w;
            into.normals[before + at] += shape.normals[k] * w;
            var tone = shape.colors[k];
            tones[at] += new Vector4(tone.r, tone.g, tone.b, tone.a) * w;
            if (shape.lets != null) into.lets[before + at] += shape.lets[k] * w;
        }
        for (int k = 0; k < sums.Count; k++)
        {
            float w = 1f / sums[k];
            var middle = into.verts[before + k] * w;
            into.verts[before + k] = new Vector3(middle.x, Mathf.Lerp(middle.y, highest[k], Upward), middle.z);
            var turn = into.normals[before + k];
            into.normals[before + k] = turn.sqrMagnitude > 0f ? turn.normalized : Vector3.up;
            var tone = tones[k] * w;
            into.colors.Add(new Color(tone.x, tone.y, tone.z, tone.w));
            into.lets[before + k] *= w;
        }
        Faces(shape.tris, own, first, into.tris);
    }

    static void Faces(int[] tris, int[] own, int first, List<int> into)
    {
        var had = new HashSet<(int, int, int)>();
        for (int t = 0; t < tris.Length; t += 3)
        {
            int a = own[tris[t]], b = own[tris[t + 1]], c = own[tris[t + 2]];
            if (a == b || b == c || a == c) continue;
            if (!had.Add(a < b && a < c ? (a, b, c) : b < c ? (b, c, a) : (c, a, b))) continue;
            into.Add(first + a);
            into.Add(first + b);
            into.Add(first + c);
        }
    }
}
