using System.Collections.Generic;
using UnityEngine;

// A hull's shape as numbers, from its design (BoatDesign), for HullShape to make into meshes and for the core: sections across the hull at stations along it, port gunwale down round the bottom to the starboard gunwale, lofted into a closed shell with a deck over the gunwales and caps at the ends, and a keel fin under it laid in short segments so each face's push acts near its middle; every face turned to face out (cross(b - a, c - a), Hull's normal). Gunwale gives the gunwale's corners in the fine shell, stern to bow (Bilge: water comes over where they dip under the sea); HalfWidth, half the hull's width at the gunwale at a place along it, and HalfWidthAt at a height there, with TopAt and BottomAt the gunwale's and the bottom's heights; a design with a transom has its stern cut off square, flat across. Local axes: +z forward, +y up, the gunwale's middle at y = 0.
public static class HullPlan
{
    public const int Stations = 18, HalfSection = 6;

    public static (List<Vector3> verts, List<int> tris) Shell(BoatDesign d) => Shell(d, Stations, HalfSection);

    public static (int[] port, int[] starboard) Gunwale()
    {
        int ring = HalfSection * 2 + 1;
        var port = new int[Stations + 1];
        var starboard = new int[Stations + 1];
        for (int s = 0; s <= Stations; s++)
        {
            port[s] = s * ring;
            starboard[s] = s * ring + ring - 1;
        }
        return (port, starboard);
    }

    public static float HalfWidth(BoatDesign d, float z) => d.beam * 0.5f * Width(Cut(d, Mathf.Clamp(z / (d.length * 0.5f), -1f, 1f)), d.endSharpness);

    public static float TopAt(BoatDesign d, float z)
    {
        float u = Mathf.Clamp(z / (d.length * 0.5f), -1f, 1f);
        return d.sheer * u * u;
    }

    public static float BottomAt(BoatDesign d, float z)
    {
        float u = Mathf.Clamp(z / (d.length * 0.5f), -1f, 1f);
        return d.sheer * u * u - Draft(d, u);
    }

    public const float SeaWater = 1025f, LoadedBy = 80f;

    public static float VolumeUnder(BoatDesign d, float level)
    {
        const int along = 40, up = 24;
        float volume = 0f, dz = d.length / along;
        for (int i = 0; i < along; i++)
        {
            float z = -d.length * 0.5f + (i + 0.5f) * dz, bottom = BottomAt(d, z), top = Mathf.Min(level, TopAt(d, z));
            if (top <= bottom) continue;
            float dy = (top - bottom) / up;
            for (int j = 0; j < up; j++) volume += 2f * HalfWidthAt(d, z, bottom + (j + 0.5f) * dy) * dy * dz;
        }
        return volume;
    }

    public static float RestLevel(BoatDesign d, float load = LoadedBy)
    {
        float want = (d.mass + load) / SeaWater, lo = -d.depth - d.keelDepth, hi = 0f;
        if (VolumeUnder(d, hi) <= want) return hi;
        for (int k = 0; k < 30; k++)
        {
            float mid = (lo + hi) * 0.5f;
            if (VolumeUnder(d, mid) < want) lo = mid;
            else hi = mid;
        }
        return (lo + hi) * 0.5f;
    }

    public static float HalfWidthAt(BoatDesign d, float z, float y)
    {
        float u = Mathf.Clamp(z / (d.length * 0.5f), -1f, 1f);
        float top = d.sheer * u * u, draft = Draft(d, u), width = HalfWidth(d, z);
        if (y >= top) return width;
        if (y <= top - draft || draft <= 0f) return 0f;
        float e = 2f / d.sectionSquareness;
        float sn = Mathf.Pow((top - y) / draft, 1f / e);
        float c = Mathf.Sqrt(Mathf.Max(0f, 1f - sn * sn));
        return Mathf.Pow(c, e) * width;
    }

    static float Cut(BoatDesign d, float u) => u < 0f ? u * (1f - d.transom) : u;

    static float Draft(BoatDesign d, float u) => d.depth * (1f - (d.endSharpness > 0f ? 0.35f : 0f) * u * u);

    public static (List<Vector3> verts, List<int> tris) Shell(BoatDesign d, int stations, int halfSection)
    {
        var verts = new List<Vector3>();
        var tris = new List<int>();
        int ring = halfSection * 2 + 1;
        for (int s = 0; s <= stations; s++)
        {
            float u = s / (float)stations * 2f - 1f;
            float z = u * d.length * 0.5f;
            float width = d.beam * 0.5f * Width(Cut(d, u), d.endSharpness);
            float draft = Draft(d, u);
            float top = d.sheer * u * u;
            for (int j = 0; j < ring; j++)
            {
                float theta = j / (float)(ring - 1) * Mathf.PI;
                float c = Mathf.Cos(theta), sn = Mathf.Sin(theta);
                float e = 2f / d.sectionSquareness;
                float x = -Mathf.Sign(c) * Mathf.Pow(Mathf.Abs(c), e) * Mathf.Max(width, 0.01f);
                float y = top - Mathf.Pow(Mathf.Abs(sn), e) * draft;
                verts.Add(new Vector3(x, y, z));
            }
        }
        for (int s = 0; s < stations; s++)
            for (int j = 0; j + 1 < ring; j++)
            {
                int a = s * ring + j, b = a + 1, c = a + ring, e = c + 1;
                Quad(tris, a, c, e, b);
            }
        for (int s = 0; s < stations; s++)
        {
            int port = s * ring, star = s * ring + ring - 1;
            Quad(tris, port, star, star + ring, port + ring);
        }
        Cap(verts, tris, 0, ring, facingForward: false);
        Cap(verts, tris, stations * ring, ring, facingForward: true);
        if (d.keelDepth > 0.01f) Keel(verts, tris, d, stations);
        for (int i = 0; i < tris.Count; i += 3) (tris[i + 1], tris[i + 2]) = (tris[i + 2], tris[i + 1]);
        return (verts, tris);
    }

    static float Width(float u, float sharpness)
    {
        if (sharpness <= 0f) return 1f;
        float a = 1f - Mathf.Pow(Mathf.Abs(u), 2.2f);
        return Mathf.Pow(Mathf.Max(a, 0f), sharpness * 0.6f);
    }

    static void Quad(List<int> tris, int a, int b, int c, int d)
    {
        tris.Add(a); tris.Add(b); tris.Add(c);
        tris.Add(a); tris.Add(c); tris.Add(d);
    }

    static void Cap(List<Vector3> verts, List<int> tris, int start, int ring, bool facingForward)
    {
        var centre = Vector3.zero;
        for (int j = 0; j < ring; j++) centre += verts[start + j];
        centre /= ring;
        int c = verts.Count;
        verts.Add(centre);
        for (int j = 0; j < ring; j++)
        {
            int a = start + j, b = start + (j + 1) % ring;
            if (facingForward)
            {
                tris.Add(c); tris.Add(b); tris.Add(a);
            }
            else
            {
                tris.Add(c); tris.Add(a); tris.Add(b);
            }
        }
    }

    static void Keel(List<Vector3> verts, List<int> tris, BoatDesign d, int segments)
    {
        float half = d.length * 0.5f * d.keelLength, w = Mathf.Max(0.04f, d.beam * 0.025f);
        float top = -d.depth * 0.9f, bottom = -d.depth - d.keelDepth;
        int o = verts.Count;
        var middles = new Vector3[segments + 1];
        for (int i = 0; i <= segments; i++)
        {
            float u = i / (float)segments * 2f - 1f;
            float rake = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((1f - Mathf.Abs(u)) / 0.3f));
            float low = Mathf.Lerp(top - 0.02f, bottom, rake);
            float z = u * half;
            verts.Add(new Vector3(-w, top, z));
            verts.Add(new Vector3(w, top, z));
            verts.Add(new Vector3(w, low, z));
            verts.Add(new Vector3(-w, low, z));
            middles[i] = new Vector3(0f, (top + low) * 0.5f, z);
        }
        for (int i = 0; i < segments; i++)
        {
            int a = o + i * 4, b = a + 4;
            var inside = (middles[i] + middles[i + 1]) * 0.5f;
            Facing(verts, tris, inside, a, a + 1, b + 1, b);
            Facing(verts, tris, inside, a + 1, a + 2, b + 2, b + 1);
            Facing(verts, tris, inside, a + 2, a + 3, b + 3, b + 2);
            Facing(verts, tris, inside, a + 3, a, b, b + 3);
        }
        var sternInside = (middles[0] + middles[1]) * 0.5f;
        var bowInside = (middles[segments] + middles[segments - 1]) * 0.5f;
        Facing(verts, tris, sternInside, o, o + 1, o + 2, o + 3);
        int e = o + segments * 4;
        Facing(verts, tris, bowInside, e, e + 1, e + 2, e + 3);
    }

    static void Facing(List<Vector3> verts, List<int> tris, Vector3 inside, int a, int b, int c, int e)
    {
        var n = Vector3.Cross(verts[b] - verts[a], verts[c] - verts[a]);
        var centre = (verts[a] + verts[b] + verts[c] + verts[e]) * 0.25f;
        if (Vector3.Dot(n, centre - inside) > 0f) Quad(tris, a, e, c, b);
        else Quad(tris, a, b, c, e);
    }
}
