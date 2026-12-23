// Unity's Mesh as PeopleShapes fills it: its corners, a list of triangles a part, and smooth normals worked out as Unity's RecalculateNormals does (each face's own size counts).
using System.Collections.Generic;

namespace UnityEngine
{
    public sealed class Mesh
    {
        public string name;
        public int subMeshCount;
        public Vector3[] vertices = new Vector3[0], normals = new Vector3[0];
        public readonly Dictionary<int, int[]> parts = new();

        public void SetVertices(List<Vector3> v) => vertices = v.ToArray();
        public void SetTriangles(List<int> t, int part) => parts[part] = t.ToArray();
        public void RecalculateBounds() { }

        public void RecalculateNormals()
        {
            normals = new Vector3[vertices.Length];
            foreach (var t in parts.Values)
                for (int i = 0; i < t.Length; i += 3)
                {
                    var n = Vector3.Cross(vertices[t[i + 1]] - vertices[t[i]], vertices[t[i + 2]] - vertices[t[i]]);
                    for (int k = 0; k < 3; k++) normals[t[i + k]] += n;
                }
            for (int i = 0; i < normals.Length; i++) normals[i] = normals[i].normalized;
        }
    }
}
