using __Game__.Rules;
using UnityEngine;
using UnityEngine.Rendering;

// Lays a Shape made by a rule into a Mesh, with its own colours.
namespace __Game__.Play
{
    public static class Laid
    {
        public static GameObject Shape(Shape shape, Transform parent)
        {
            var mesh = new Mesh { indexFormat = IndexFormat.UInt32 };
            Fills(mesh, shape);
            var laid = new GameObject("Shape");
            laid.transform.SetParent(parent, false);
            laid.AddComponent<MeshFilter>().sharedMesh = mesh;
            laid.AddComponent<MeshRenderer>().sharedMaterial = new Material(Resources.Load<Shader>("Painted"));
            return laid;
        }

        public static void Again(GameObject laid, Shape shape) => Fills(laid.GetComponent<MeshFilter>().sharedMesh, shape);

        static void Fills(Mesh mesh, Shape shape)
        {
            mesh.Clear();
            mesh.SetVertices(shape.corners);
            mesh.SetColors(shape.colours);
            mesh.SetTriangles(shape.triangles, 0);
            mesh.RecalculateNormals();
        }
    }
}
