// Just enough of Unity's Mesh for the game's own PalmShape.cs to build in the sea bench's inputs, so the palms on a pictured beach are the game's palms.
using System.Collections.Generic;

namespace UnityEngine
{
    public enum HideFlags { None, DontSave }

    public sealed class Mesh
    {
        public string name;
        public HideFlags hideFlags;
        public int subMeshCount;
        public Rendering.IndexFormat indexFormat;
        public Vector3[] normals;
        public readonly List<Vector3> vertices = new();
        public readonly List<Vector2> uv = new();
        public readonly List<int>[] triangles = { new(), new() };

        public void SetVertices(List<Vector3> v) => vertices.AddRange(v);

        public void SetUVs(int channel, List<Vector2> v)
        {
            if (channel == 0) uv.AddRange(v);
        }

        public void SetUVs(int channel, List<Vector4> v)
        {
        }

        public void SetTriangles(List<int> t, int part) => triangles[part].AddRange(t);

        public void RecalculateBounds()
        {
        }

        public void RecalculateNormals()
        {
            normals = new Vector3[vertices.Count];
            foreach (var part in triangles)
                for (int k = 0; k < part.Count; k += 3)
                {
                    int a = part[k], b = part[k + 1], c = part[k + 2];
                    var n = Vector3.Cross(vertices[b] - vertices[a], vertices[c] - vertices[a]);
                    normals[a] += n;
                    normals[b] += n;
                    normals[c] += n;
                }
            for (int k = 0; k < normals.Length; k++) normals[k] = normals[k].normalized;
        }
    }
}

namespace UnityEngine.Rendering
{
    public enum IndexFormat { UInt16, UInt32 }
}
