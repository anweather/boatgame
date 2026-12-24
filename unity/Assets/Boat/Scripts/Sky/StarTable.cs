using System.Collections.Generic;
using UnityEngine;

// Which stars are near a pixel's way of looking (#1713, #1599), as one small picture of numbers the sky and the sea's mirror both read (Shaders/ManyStars.hlsl StarsNear): the sphere cut into the cells of a cube, first a texel a cell saying where its stars begin and how many they are, then two texels a star, its place and light and then its tint and its flicker's phase. A star is listed in every cell its drawn spot and glow can reach, so a pixel asks its own cell and no other. Made once a world, in plain sums.
public sealed class StarTable
{
    public const int Cells = 64, Width = 512, Faces = 6, TexelsAStar = 2;
    public const float SpotReach = 0.0045f, GlowReach = 0.022f, Spare = 1.08f;

    public readonly float[] texels;
    public readonly int height, listed, fullest, empty;

    static readonly int[] Along = { 0, 0, 1, 1, 2, 2 };

    public StarTable(IReadOnlyList<ManyStars.Lit> stars)
    {
        int cells = Cells * Cells * Faces;
        var near = new List<int>[cells];
        for (int i = 0; i < stars.Count; i++) Lay(stars[i], i, near);
        foreach (var n in near)
        {
            if (n == null) empty++;
            else
            {
                listed += n.Count;
                fullest = Mathf.Max(fullest, n.Count);
            }
        }
        height = (cells + listed * TexelsAStar + Width - 1) / Width;
        texels = new float[Width * height * 4];
        int at = cells;
        for (int c = 0; c < cells; c++)
        {
            if (near[c] == null) continue;
            texels[c * 4] = at;
            texels[c * 4 + 1] = near[c].Count;
            foreach (int i in near[c])
            {
                var s = stars[i];
                Put(at++, s.place, s.Light);
                Put(at++, s.tint, s.phase);
            }
        }
    }

    void Put(int texel, Vector3 xyz, float w)
    {
        texels[texel * 4] = xyz.x;
        texels[texel * 4 + 1] = xyz.y;
        texels[texel * 4 + 2] = xyz.z;
        texels[texel * 4 + 3] = w;
    }

    public static (int face, float u, float v) OnFace(Vector3 d)
    {
        float x = Mathf.Abs(d.x), y = Mathf.Abs(d.y), z = Mathf.Abs(d.z);
        if (x >= y && x >= z) return (d.x > 0f ? 0 : 1, d.y / x, d.z / x);
        if (y >= z) return (d.y > 0f ? 2 : 3, d.x / y, d.z / y);
        return (d.z > 0f ? 4 : 5, d.x / z, d.y / z);
    }

    static int Cell(float u) => Mathf.Clamp((int)Mathf.Floor((u * 0.5f + 0.5f) * Cells), 0, Cells - 1);

    public static int CellOf(Vector3 d)
    {
        var (face, u, v) = OnFace(d);
        return (face * Cells + Cell(v)) * Cells + Cell(u);
    }

    static void Lay(ManyStars.Lit star, int index, List<int>[] near)
    {
        float reach = star.Light > 1f ? GlowReach : SpotReach;
        for (int face = 0; face < Faces; face++)
        {
            int along = Along[face];
            float ahead = star.place[along] * (face % 2 == 0 ? 1f : -1f);
            if (ahead < 0.4f) continue;
            float u = (along == 0 ? star.place.y : star.place.x) / ahead, v = (along == 2 ? star.place.y : star.place.z) / ahead;
            float wide = reach * (1f + u * u + v * v) * Spare;
            if (u - wide > 1f || u + wide < -1f || v - wide > 1f || v + wide < -1f) continue;
            for (int cv = Cell(v - wide); cv <= Cell(v + wide); cv++)
                for (int cu = Cell(u - wide); cu <= Cell(u + wide); cu++)
                {
                    float du = Mathf.Max(0f, Mathf.Abs(u - Middle(cu)) - 1f / Cells), dv = Mathf.Max(0f, Mathf.Abs(v - Middle(cv)) - 1f / Cells);
                    if (du * du + dv * dv > wide * wide) continue;
                    int cell = (face * Cells + cv) * Cells + cu;
                    (near[cell] ??= new List<int>()).Add(index);
                }
        }
    }

    static float Middle(int cell) => (cell + 0.5f) / Cells * 2f - 1f;
}
