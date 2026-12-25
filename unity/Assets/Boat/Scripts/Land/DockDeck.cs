using System.Collections.Generic;
using UnityEngine;

// The building kit's plank and decking (B222, B223; BuildingKit), as numbers: a plank as a box whose faces take one strip of Paint.DockPlanks; the village dock's deck as planks: the walk's planks laid across it side by side and the head's laid along the dock, a finger's gap between, their ends a little uneven, each plank a strip of Paint.DockPlanks chosen by the village's seed (D2); in the dock's own frame (z out to sea, the deck's top at 0). Village makes the mesh; DockDeckTests (core) proves it.
public static class DockDeck
{
    public const float Wide = 0.24f, Gap = 0.02f, Thick = 0.07f, Ragged = 0.05f, Strip = 0.8f;
    public const int Strips = PlankStrips.Count;

    public sealed class Shape
    {
        public readonly List<Vector3> verts = new(), normals = new();
        public readonly List<Vector2> uvs = new();
        public readonly List<int> tris = new();
        public int Planks { get; set; }
    }

    public static Shape Build(float walkWidth, float walkLength, float headWidth, float headDepth, int seed, System.Func<int, bool> open = null)
    {
        var s = new Shape();
        int index = 0;
        for (float z = Gap * 0.5f; z + Wide <= walkLength + 1e-3f; z += Wide + Gap, index++)
        {
            if (open != null && open(index)) continue;
            float left = -walkWidth * 0.5f - Ragged * Seeded.Sine(seed * 977 + index * 2), right = walkWidth * 0.5f + Ragged * Seeded.Sine(seed * 977 + index * 2 + 1);
            Plank(s, new Vector3(left, 0f, z), new Vector3(right, 0f, z), new Vector3(0f, 0f, Wide), Thick, StripOf(seed, index));
        }
        for (float x = -headWidth * 0.5f + Gap * 0.5f; x + Wide <= headWidth * 0.5f + 1e-3f; x += Wide + Gap, index++)
        {
            if (open != null && open(index)) continue;
            float near = walkLength - Ragged * 0.5f * Seeded.Sine(seed * 977 + index * 2), far = walkLength + headDepth + Ragged * Seeded.Sine(seed * 977 + index * 2 + 1);
            Plank(s, new Vector3(x, 0f, near), new Vector3(x, 0f, far), new Vector3(Wide, 0f, 0f), Thick, StripOf(seed, index));
        }
        return s;
    }

    public static int StripOf(int seed, int plank) => Mathf.FloorToInt(Seeded.Sine(seed * 389 + plank) * Strips) % Strips;

    public static void Plank(Shape s, Vector3 from, Vector3 to, Vector3 across, float thick, int strip)
    {
        s.Planks++;
        float v0 = (strip + (1f - Strip) * 0.5f) / Strips, v1 = (strip + 1f - (1f - Strip) * 0.5f) / Strips;
        var down = Vector3.down * thick;
        var along = (to - from).normalized;
        var side = across.normalized;
        Face(s, from, to, to + across, from + across, Vector3.up, v0, v1);
        Face(s, from + down, to + down, to, from, -side, v0, v0 + (v1 - v0) * 0.2f);
        Face(s, to + across + down, from + across + down, from + across, to + across, side, v1 - (v1 - v0) * 0.2f, v1);
        Face(s, from + across + down, from + down, from, from + across, -along, v0, v1);
        Face(s, to + down, to + across + down, to + across, to, along, v0, v1);
    }

    static void Face(Shape s, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 normal, float v0, float v1)
    {
        int at = s.verts.Count;
        s.verts.Add(a);
        s.verts.Add(b);
        s.verts.Add(c);
        s.verts.Add(d);
        for (int i = 0; i < 4; i++) s.normals.Add(normal);
        s.uvs.Add(new Vector2(0f, v0));
        s.uvs.Add(new Vector2(1f, v0));
        s.uvs.Add(new Vector2(1f, v1));
        s.uvs.Add(new Vector2(0f, v1));
        var n = Vector3.Cross(b - a, d - a);
        if (Vector3.Dot(n, normal) >= 0f)
        {
            s.tris.Add(at); s.tris.Add(at + 1); s.tris.Add(at + 2);
            s.tris.Add(at); s.tris.Add(at + 2); s.tris.Add(at + 3);
        }
        else
        {
            s.tris.Add(at); s.tris.Add(at + 2); s.tris.Add(at + 1);
            s.tris.Add(at); s.tris.Add(at + 3); s.tris.Add(at + 2);
        }
    }
}
