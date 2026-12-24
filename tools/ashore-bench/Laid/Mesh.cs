// The little of Unity's Mesh that PalmShape.cs and BirdShape.cs build into, so the game's own palms and birds are built here as they stand and read back as lists.
using System.Collections.Generic;

namespace UnityEngine
{
    public enum HideFlags { DontSave }

    namespace Rendering
    {
        public enum IndexFormat { UInt16, UInt32 }
    }

    public struct Bounds
    {
        public Bounds(Vector3 centre, Vector3 size) { }
    }

    public sealed class Mesh
    {
        public string name;
        public HideFlags hideFlags;
        public int subMeshCount;
        public Rendering.IndexFormat indexFormat;
        public Vector3[] vertices, normals;
        public Color[] colors;
        public Bounds bounds;

        public void SetColors(List<Color> c) => colors = c.ToArray();

        public readonly Dictionary<int, List<Vector4>> uvs = new();
        public List<Vector2> uv;
        public readonly Dictionary<int, List<int>> triangles = new();

        public void SetVertices(List<Vector3> v) => vertices = v.ToArray();

        public void SetUVs(int channel, List<Vector2> v) => uv = v;

        public void SetUVs(int channel, List<Vector4> v) => uvs[channel] = v;

        public void SetTriangles(List<int> t, int part) => triangles[part] = t;

        public void RecalculateNormals()
        {
            normals = new Vector3[vertices.Length];
            foreach (var t in triangles.Values)
                for (int i = 0; i < t.Count; i += 3)
                {
                    var n = Vector3.Cross(vertices[t[i + 1]] - vertices[t[i]], vertices[t[i + 2]] - vertices[t[i]]);
                    for (int k = 0; k < 3; k++) normals[t[i + k]] += n;
                }
            for (int i = 0; i < normals.Length; i++) normals[i] = normals[i].normalized;
        }

        public void RecalculateBounds() { }
    }
}
