using System.Collections.Generic;
using UnityEngine;

// The near village as it is seen over the sea (#1571), before anybody comes near: its one far block, how high it stands and its lamps, a tenth of a megabyte out of the whole village (NearIsleMade), which takes a worker a quarter of a minute and two gigabytes passed through the heap. So it is kept in a file (WorkKept, #1708) that comes with the build, and the whole is made only for a crew that comes near (NearIsleInWorld).
public sealed class NearIsleFar
{
    public Vector3[] vertices, normals;
    public Color[] colours;
    public int[] triangles;
    public (Vector3 at, float wide)[] lamps;
    public float highest;

    static string Print => WorkKept.Print("the near village from afar", null).Said();

    public static NearIsleFar Of(IEnumerable<KitMesh.Skin> block, List<(Vector3 at, float wide)> lamps)
    {
        List<Vector3> vertices = new(), normals = new();
        var colours = new List<Color>();
        var triangles = new List<int>();
        float highest = 0f;
        foreach (var k in block)
        {
            int first = vertices.Count;
            var colour = KitMesh.ColourOf(KitMesh.Outdoors(k.look));
            vertices.AddRange(k.vertices);
            normals.AddRange(k.normals);
            for (int i = 0; i < k.vertices.Count; i++) colours.Add(colour);
            foreach (int t in k.triangles) triangles.Add(first + t);
            foreach (var v in k.vertices) highest = Mathf.Max(highest, v.y);
        }
        return new NearIsleFar { vertices = vertices.ToArray(), normals = normals.ToArray(), colours = colours.ToArray(), triangles = triangles.ToArray(), lamps = lamps.ToArray(), highest = highest };
    }

    public static NearIsleFar Kept()
    {
        NearIsleFar far = null;
        bool read = WorkKept.Read(Print, r => far = new NearIsleFar
        {
            vertices = r.Take<Vector3>(), normals = r.Take<Vector3>(), colours = r.Take<Color>(), triangles = r.Take<int>(), lamps = r.Take<(Vector3, float)>(), highest = r.ReadSingle(),
        });
        return read ? far : null;
    }

    public void Keep()
    {
        if (!WorkKept.On) return;
        RockKept.Write(Print, w =>
        {
            w.Put(vertices);
            w.Put(normals);
            w.Put(colours);
            w.Put(triangles);
            w.Put(lamps);
            w.Write(highest);
        });
    }
}
