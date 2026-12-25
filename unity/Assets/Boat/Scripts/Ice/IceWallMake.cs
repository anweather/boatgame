using System.Collections.Generic;
using UnityEngine;

// The ice wall's meshes worked out round one middle as plain sums (T181): the strip, its shelter, normals and dents, the brash with its normals, the surge and the mist with its thickness, from a copy of what they read (the seed, the middle, the world's clock, the bites active and the weather's clock), so they can be made on a worker and only handed to the meshes on the frame's thread.
public sealed class IceWallMake
{
    public readonly int seed;
    public readonly float middle;
    public readonly double now, weather;
    public readonly bool surge, mist;
    public readonly List<IceBreaks.Bite> active;

    public readonly List<Vector3> wallPoints = new(), wallShelter = new(), brashPoints = new(), brashShelter = new(), surgePoints = new(), mistPoints = new();
    public readonly List<Vector2> wallUv = new(), wallLook = new(), brashUv = new(), brashLook = new(), surgeUv = new(), mistUv = new();
    public readonly List<int> wallTriangles = new(), brashTriangles = new(), surgeTriangles = new(), mistTriangles = new();
    public readonly List<Color> mistColors = new();
    public Vector3[] placed, sheltered, wallNormals, brashNormals;
    public float[] dentOf;
    public int dentLo, dentHi;

    public IceWallMake(int seed, float middle, double now, double weather, IReadOnlyList<IceBreaks.Bite> active, bool surge, bool mist)
    {
        this.seed = seed;
        this.middle = middle;
        this.now = now;
        this.weather = weather;
        this.active = new List<IceBreaks.Bite>(active);
        this.surge = surge;
        this.mist = mist;
    }

    public IceWallMake Make()
    {
        var bites = active;
        double at = now;
        IceStrip.Strip(seed, middle, wallPoints, wallUv, wallLook, wallTriangles, x => IceBreaks.Dent(x, at, bites));
        IceStrip.Shelter(wallPoints, wallShelter);
        placed = wallPoints.ToArray();
        sheltered = wallShelter.ToArray();
        wallNormals = new Vector3[placed.Length];
        IceStrip.Normals(placed, IceStrip.Columns, 0, IceStrip.Columns - 1, wallNormals);
        dentOf = new float[IceStrip.Columns];
        dentLo = int.MaxValue;
        dentHi = -1;
        for (int c = 0; c < dentOf.Length; c++)
        {
            dentOf[c] = active.Count > 0 ? IceBreaks.Dent(IceStrip.ColumnX(middle, c), now, active) : 0f;
            if (dentOf[c] > 0f) { dentLo = Mathf.Min(dentLo, c); dentHi = c; }
        }
        IceFoot.Brash(seed, middle, brashPoints, brashUv, brashLook, brashTriangles);
        for (int i = 0; i < brashPoints.Count; i++) brashShelter.Add(Vector3.zero);
        brashNormals = Normals(brashPoints, brashTriangles);
        if (surge) IceFoot.Surge(seed, middle, surgePoints, surgeUv, surgeTriangles);
        if (mist)
        {
            IceMist.Mist(seed, middle, mistPoints, mistUv, mistTriangles);
            IceMist.MistThick(seed, middle, weather, mistColors);
        }
        return this;
    }

    public static Vector3[] Normals(List<Vector3> points, List<int> triangles)
    {
        var normals = new Vector3[points.Count];
        for (int t = 0; t + 2 < triangles.Count; t += 3)
        {
            int i = triangles[t], j = triangles[t + 1], k = triangles[t + 2];
            var n = Vector3.Cross(points[j] - points[i], points[k] - points[i]).normalized;
            normals[i] += n;
            normals[j] += n;
            normals[k] += n;
        }
        for (int i = 0; i < normals.Length; i++) normals[i] = normals[i].normalized;
        return normals;
    }
}
