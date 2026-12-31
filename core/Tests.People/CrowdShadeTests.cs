// The lighter shape a person's shade is thrown by some metres off (602, CrowdMesh.shade): a third of the triangles at most, no point but the body's own, and beside the whole body's shade, both as soft as the ground there shows them, hardly anything elsewhere; standing and seated.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class CrowdShadeTests
{
    const float Dot = 0.0144f;
    const int Side = 160;

    static float[] Shade(Vector3[] at, int[] tris, Vector3 light)
    {
        Vector3 right = Vector3.Cross(Vector3.up, light).normalized, up = Vector3.Cross(light, right);
        var on = System.Array.ConvertAll(at, p => new Vector2(Vector3.Dot(p, right) / Dot + Side * 0.5f, Vector3.Dot(p - Vector3.up * 0.85f, up) / Dot + Side * 0.5f));
        var into = new float[Side * Side];
        for (int t = 0; t < tris.Length; t += 3)
        {
            Vector2 a = on[tris[t]], b = on[tris[t + 1]], c = on[tris[t + 2]];
            float area = (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x);
            if (Mathf.Abs(area) < 1e-6f) continue;
            for (int y = Mathf.Max(0, (int)Mathf.Min(a.y, Mathf.Min(b.y, c.y))); y <= Mathf.Min(Side - 1, Mathf.Max(a.y, Mathf.Max(b.y, c.y))); y++)
                for (int x = Mathf.Max(0, (int)Mathf.Min(a.x, Mathf.Min(b.x, c.x))); x <= Mathf.Min(Side - 1, Mathf.Max(a.x, Mathf.Max(b.x, c.x))); x++)
                {
                    float u = ((c.x - b.x) * (y + 0.5f - b.y) - (c.y - b.y) * (x + 0.5f - b.x)) / area, v = ((a.x - c.x) * (y + 0.5f - c.y) - (a.y - c.y) * (x + 0.5f - c.x)) / area;
                    if (u >= 0f && v >= 0f && u + v <= 1f) into[y * Side + x] = 1f;
                }
        }
        return Soft(Soft(into, 1), Side);
    }

    static float[] Soft(float[] of, int step)
    {
        var into = new float[of.Length];
        for (int k = 3 * step; k < of.Length - 3 * step; k++)
            for (int d = -3; d <= 3; d++) into[k] += of[k + d * step] * (4 - Mathf.Abs(d)) / 16f;
        return into;
    }

    static readonly Vector3[] Lights = { new(0f, 0.6f, 1f), new(1f, 0.5f, 0f), new(0.7f, 1f, 0.7f), new(0.2f, 0.25f, -1f), new(0.1f, 1f, 0.05f) };

    [Test]
    public void ALighterBodyThrowsTheSameShade()
    {
        foreach (string name in PeopleFiles.Frames.Keys)
        {
            var mesh = new CrowdMesh(PeopleFiles.Shape(name));
            Assert.That(mesh.shade.Length * 2.9f, Is.LessThanOrEqualTo(mesh.triangles.Length), name);
            var said = new List<string>();
            foreach (var at in new[] { mesh.points, mesh.points.Zip(mesh.seated, (p, s) => p + s).ToArray() })
                foreach (var light in Lights)
                {
                    float[] whole = Shade(at, mesh.triangles, light.normalized), few = Shade(at, mesh.shade, light.normalized);
                    float all = whole.Sum(), off = whole.Zip(few, (a, b) => Mathf.Abs(a - b)).Sum() / all;
                    said.Add($"{100f * few.Sum() / all:0}%/{100f * off:0.0}%");
                    Assert.That(off, Is.LessThan(0.145f), $"{name} from {light}");
                }
            TestContext.Out?.WriteLine($"{name}: {mesh.Triangles} triangles and {mesh.shade.Length / 3}; as much shade/elsewhere {string.Join(" ", said)}");
        }
    }
}
