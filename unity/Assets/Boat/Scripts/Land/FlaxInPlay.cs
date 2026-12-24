using System.Collections.Generic;
using UnityEngine;

// The flax in play (GLOSSARY: flax): how many bundles a stand has left by the world's clock, each pull growing back in a day, and the stand's mesh, eighteen blades leaning out from a clump made once and shared by every stand; where the stands grow is Flax.cs.
public static partial class Flax
{
    public static readonly List<FlaxPull> Pulls = new();

    public static int Left(long island, int stand)
    {
        int left = Haul.Lumps(stand, Bundles);
        foreach (var p in Pulls)
            if (p.island == island && p.stand == stand && FoundThings.StillGone(stand, GameClock.World - p.at, Pace.DaySeconds)) left--;
        return Mathf.Max(left, 0);
    }

    public static void Prune() => Pulls.RemoveAll(p => !FoundThings.StillGone(p.stand, GameClock.World - p.at, Pace.DaySeconds));

    public static void Count(long island, int stand) => Pulls.Add(new FlaxPull { island = island, stand = stand, at = GameClock.World });

    public static (int times, double last) Counted(long island, int stand)
    {
        int times = 0;
        double last = double.NegativeInfinity;
        foreach (var p in Pulls)
        {
            if (p.island != island || p.stand != stand) continue;
            times++;
            last = System.Math.Max(last, p.at);
        }
        return (times, last);
    }

    static Mesh shape;

    public static Mesh Shape()
    {
        if (shape != null) return shape;
        const int blades = 18;
        var verts = new List<Vector3>();
        var tris = new List<int>();
        for (int i = 0; i < blades; i++)
        {
            float a = i * 2.39996f, lean = Mathf.Lerp(0.18f, 0.55f, Seeded.Unit(7, i)), tall = Mathf.Lerp(1.4f, 2.1f, Seeded.Unit(11, i));
            var out_ = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a));
            var across = Vector3.Cross(Vector3.up, out_);
            var foot = out_ * Mathf.Lerp(0.05f, 0.22f, Seeded.Unit(13, i));
            var tip = foot + out_ * lean + Vector3.up * tall;
            int b = verts.Count;
            verts.Add(foot - across * 0.035f);
            verts.Add(foot + across * 0.035f);
            verts.Add(Vector3.Lerp(foot, tip, 0.55f) + across * 0.02f);
            verts.Add(Vector3.Lerp(foot, tip, 0.55f) - across * 0.02f);
            verts.Add(tip);
            tris.AddRange(new[] { b, b + 3, b + 1, b + 1, b + 3, b + 2, b + 3, b + 4, b + 2 });
            for (int k = 0; k < 5; k++) verts.Add(verts[b + k]);
            int back = b + 5;
            tris.AddRange(new[] { back, back + 1, back + 3, back + 1, back + 2, back + 3, back + 3, back + 2, back + 4 });
        }
        shape = new Mesh { name = "Flax stand", hideFlags = HideFlags.DontSave };
        shape.SetVertices(verts);
        shape.SetTriangles(tris, 0);
        shape.RecalculateNormals();
        shape.RecalculateBounds();
        return shape;
    }
}
