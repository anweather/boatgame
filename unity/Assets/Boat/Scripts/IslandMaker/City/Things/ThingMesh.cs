using System.Collections.Generic;
using UnityEngine;

// A household thing's parts as triangles (C146): a box's six faces, a round's sides and two caps, a ball's skin; each triangle keeps its part and its face, so a drawing can ink a part's edges and creases and leave a round's sides smooth.
public sealed class ThingMesh
{
    public const int RoundSides = 14, BallRings = 7;

    public readonly List<Vector3> points = new();
    public readonly List<int> triangles = new();
    public readonly List<int> partOf = new();
    public readonly List<int> faceOf = new();

    public int Triangles => triangles.Count / 3;

    public static ThingMesh Of(ThingRecipe recipe)
    {
        var mesh = new ThingMesh();
        for (int i = 0; i < recipe.parts.Count; i++) mesh.Add(recipe.parts[i], i);
        return mesh;
    }

    public static List<Vector3> Corners(ThingPart part)
    {
        var mesh = new ThingMesh();
        mesh.Add(part, 0);
        return mesh.points;
    }

    public void Add(ThingPart part, int index)
    {
        switch (part.shape)
        {
            case ThingShape.Box: AddBox(part, index); break;
            case ThingShape.Round: AddRound(part, index); break;
            default: AddBall(part, index); break;
        }
    }

    void Quad(ThingPart part, int index, int face, Vector3 a, Vector3 b, Vector3 c, Vector3 d)
    {
        Tri(part, index, face, a, b, c);
        Tri(part, index, face, a, c, d);
    }

    void Tri(ThingPart part, int index, int face, Vector3 a, Vector3 b, Vector3 c)
    {
        int n = points.Count;
        points.Add(part.Point(a));
        points.Add(part.Point(b));
        points.Add(part.Point(c));
        triangles.Add(n);
        triangles.Add(n + 1);
        triangles.Add(n + 2);
        partOf.Add(index);
        faceOf.Add(face);
    }

    static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

    void AddBox(ThingPart part, int index)
    {
        const float h = 0.5f;
        Quad(part, index, 0, V(-h, -h, -h), V(-h, h, -h), V(h, h, -h), V(h, -h, -h));
        Quad(part, index, 1, V(h, -h, h), V(h, h, h), V(-h, h, h), V(-h, -h, h));
        Quad(part, index, 2, V(-h, -h, h), V(-h, h, h), V(-h, h, -h), V(-h, -h, -h));
        Quad(part, index, 3, V(h, -h, -h), V(h, h, -h), V(h, h, h), V(h, -h, h));
        Quad(part, index, 4, V(-h, h, -h), V(-h, h, h), V(h, h, h), V(h, h, -h));
        Quad(part, index, 5, V(-h, -h, h), V(-h, -h, -h), V(h, -h, -h), V(h, -h, h));
    }

    static Vector3 Rim(int k, float y)
    {
        float a = k * Mathf.PI * 2f / RoundSides;
        return V(Mathf.Cos(a) * 0.5f, y, Mathf.Sin(a) * 0.5f);
    }

    void AddRound(ThingPart part, int index)
    {
        for (int k = 0; k < RoundSides; k++)
        {
            Vector3 a0 = Rim(k, -0.5f), a1 = Rim(k + 1, -0.5f), b0 = Rim(k, 0.5f), b1 = Rim(k + 1, 0.5f);
            Quad(part, index, 0, a0, b0, b1, a1);
            Tri(part, index, 1, V(0f, 0.5f, 0f), b1, b0);
            Tri(part, index, 2, V(0f, -0.5f, 0f), a0, a1);
        }
    }

    static Vector3 Skin(int ring, int k)
    {
        float lat = Mathf.PI * ring / BallRings - Mathf.PI * 0.5f, lon = k * Mathf.PI * 2f / RoundSides;
        return V(Mathf.Cos(lat) * Mathf.Cos(lon) * 0.5f, Mathf.Sin(lat) * 0.5f, Mathf.Cos(lat) * Mathf.Sin(lon) * 0.5f);
    }

    void AddBall(ThingPart part, int index)
    {
        for (int r = 0; r < BallRings; r++)
            for (int k = 0; k < RoundSides; k++)
                Quad(part, index, 0, Skin(r, k), Skin(r + 1, k), Skin(r + 1, k + 1), Skin(r, k + 1));
    }
}
