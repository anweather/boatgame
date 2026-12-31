// Where each tall tree's leaves gather, for its crown from far off (LandPlan/PlantedHeaps.cs): `ashorelaid.dll far-heaps <file>` parts the leaves of every shape of every kind that has a far crown into its heaps and writes the file anew.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

public static class FarHeapsFound
{
    const int Turns = 30;

    static ForestShapes.Shape CrownOf(IslandPlant kind, int shape)
    {
        foreach (LeafSheet sheet in Enum.GetValues(typeof(LeafSheet)))
            if (IslandPlantShapes.Leafed(kind, shape, IslandPlantShapes.Level.Whole, sheet) is { } tree && LeafedWood.Without(sheet, tree) is { verts: { Count: > 0 } } crown) return crown;
        return null;
    }

    static List<(Vector3 at, float much)> Leaves(ForestShapes.Shape crown)
    {
        var all = new List<(Vector3, float)>();
        for (int t = 0; t < crown.tris.Count; t += 3)
        {
            Vector3 a = crown.verts[crown.tris[t]], b = crown.verts[crown.tris[t + 1]], c = crown.verts[crown.tris[t + 2]];
            float much = Vector3.Cross(b - a, c - a).magnitude * 0.5f;
            if (much <= 0f) continue;
            for (int k = 0; k < 6; k++)
            {
                float u = (k % 3 + 0.5f) / 3f, v = (k / 3 + 0.5f) / 2f * (1f - u);
                all.Add((a + (b - a) * u + (c - a) * v, much / 6f));
            }
        }
        return all;
    }

    static float At(IEnumerable<(float v, float much)> of, float share)
    {
        var all = of.OrderBy(x => x.v).ToList();
        float whole = all.Sum(x => x.much) * share, sum = 0f;
        foreach (var (v, much) in all)
            if ((sum += much) >= whole) return v;
        return all[^1].v;
    }

    static List<PlantedHeaps.Heap> Of(List<(Vector3 at, float much)> leaves, int many, bool above)
    {
        var middles = new List<Vector3>();
        float low = At(leaves.Select(l => (l.at.y, l.much)), 0.1f), high = At(leaves.Select(l => (l.at.y, l.much)), 0.9f);
        for (int k = 0; k < many; k++)
        {
            float share = (k + 0.5f) / many;
            var part = above ? leaves.Where(l => l.at.y >= Mathf.Lerp(low, high, k / (float)many) && l.at.y <= Mathf.Lerp(low, high, (k + 1f) / many)).ToList() : leaves.Where(l => Mathf.Repeat(Mathf.Atan2(l.at.z, l.at.x) / (2f * Mathf.PI), 1f) is var a && a >= share - 0.5f / many && a < share + 0.5f / many).ToList();
            middles.Add(part.Count == 0 ? leaves[leaves.Count * k / many].at : part.Aggregate(Vector3.zero, (s, l) => s + l.at) / part.Count);
        }
        int[] of = new int[leaves.Count];
        for (int turn = 0; turn < Turns; turn++)
        {
            for (int i = 0; i < of.Length; i++) of[i] = Enumerable.Range(0, many).OrderBy(k => (leaves[i].at - middles[k]).sqrMagnitude).First();
            for (int k = 0; k < many; k++)
            {
                var mine = leaves.Where((_, i) => of[i] == k).ToList();
                if (mine.Count > 0) middles[k] = mine.Aggregate(Vector3.zero, (s, l) => s + l.at * l.much) / mine.Sum(l => l.much);
            }
        }
        var heaps = new List<PlantedHeaps.Heap>();
        for (int k = 0; k < many; k++)
        {
            var mine = leaves.Where((_, i) => of[i] == k).ToList();
            if (mine.Count == 0) continue;
            float top = At(mine.Select(l => (l.at.y, l.much)), 0.97f), foot = At(mine.Select(l => (l.at.y, l.much)), 0.08f);
            float half = At(mine.Select(l => (new Vector2(l.at.x - middles[k].x, l.at.z - middles[k].z).magnitude, l.much)), 0.88f);
            heaps.Add(new PlantedHeaps.Heap(middles[k].x, top, middles[k].z, half, Mathf.Max(top - foot, 0.3f)));
        }
        return heaps.OrderByDescending(h => h.half * h.half * h.deep).ToList();
    }

    public static void Write(string file)
    {
        var text = new StringBuilder("using System.Collections.Generic;\nusing UnityEngine;\n\n// Where the leaves of each tall tree gather, as its crown from far off holds them (PlantedCrowns): for each kind and shape its heaps of leaves in the tree's own metres, the largest first, each the middle of its top, how far out it reaches and how deep it is. Found from the plants themselves and written by the ashore bench: `ashorelaid.dll far-heaps <this file>`.\npublic static class PlantedHeaps\n{\n    public readonly struct Heap\n    {\n        public readonly Vector3 top;\n        public readonly float half, deep;\n\n        public Heap(float x, float y, float z, float half, float deep) : this(new Vector3(x, y, z), half, deep) { }\n\n        public Heap(Vector3 top, float half, float deep) => (this.top, this.half, this.deep) = (top, half, deep);\n    }\n\n    static readonly Dictionary<(IslandPlant, int), Heap[]> found = new()\n    {\n");
        string N(float v) => v.ToString("0.##", CultureInfo.InvariantCulture) + "f";
        foreach (IslandPlant kind in Enum.GetValues(typeof(IslandPlant)))
            for (int shape = 0; PlantedCrowns.Leaf(kind).a > 0f && shape < Mathf.Min(3, IslandPlantShapes.ShapesOf(kind)); shape++)
            {
                if (CrownOf(kind, shape) is not { } crown) continue;
                var heaps = Of(Leaves(crown), PlantedCrowns.Heaps(kind), !PlantedCrowns.Round(kind));
                text.Append($"        [(IslandPlant.{kind}, {shape})] = new Heap[] {{ {string.Join(", ", heaps.Select(h => $"new({N(h.top.x)}, {N(h.top.y)}, {N(h.top.z)}, {N(h.half)}, {N(h.deep)})"))} }},\n");
            }
        text.Append("    };\n\n    public static Heap[] Of(IslandPlant kind, int shape) => found.TryGetValue((kind, shape), out var heaps) ? heaps : null;\n}\n");
        File.WriteAllText(file, text.ToString());
        Console.WriteLine(text);
    }
}
