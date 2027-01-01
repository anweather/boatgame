// Where each tall tree's leaves gather, for its crown from far off (LandPlan/PlantedHeaps.cs): `ashorelaid.dll far-heaps <file>` parts the leaves of every shape of every kind that has a far crown into its heaps and writes the file anew; `ashorelaid.dll far-heaps-forest <file>` does it for the high forest island's (LandPlan/ForestHeaps.cs).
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

    static ForestShapes.Shape CrownOf(IslandPlant kind, int shape, IslandPlantShapes.Level level, out LeafSheet sheet)
    {
        foreach (LeafSheet one in Enum.GetValues(typeof(LeafSheet)))
            if (IslandPlantShapes.Leafed(kind, shape, level, sheet = one) is { } tree && LeafedWood.Without(one, tree) is { verts: { Count: > 0 } } crown) return crown;
        sheet = default;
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
        const string Opens = "found = new()\n    {\n", Shuts = "    };\n";
        string was = File.ReadAllText(file);
        int from = was.IndexOf(Opens, StringComparison.Ordinal) + Opens.Length;
        var text = new StringBuilder(was.Substring(0, from));
        foreach (IslandPlant kind in Enum.GetValues(typeof(IslandPlant)))
            for (int shape = 0; PlantedCrowns.Leaf(kind).a > 0f && shape < Mathf.Min(3, IslandPlantShapes.ShapesOf(kind)); shape++)
            {
                if (CrownOf(kind, shape, IslandPlantShapes.Level.Whole, out _) is not { } crown) continue;
                var heaps = Of(Leaves(crown), PlantedCrowns.Heaps(kind), !PlantedCrowns.Round(kind));
                var (corners, before, now) = Fit(PlantedCrowns.Round(kind), k => PlantedCrowns.Peaked(kind, k), CrownOf(kind, shape, IslandPlantShapes.Level.Far, out var sheet) ?? crown, sheet, heaps);
                text.Append($"        [(IslandPlant.{kind}, {shape})] = new Heap[] {{ {string.Join(", ", heaps.Select((h, k) => Said(h, corners[k])))} }},\n");
                Console.WriteLine($"{kind} {shape}: its outline {before:0.00} off with a heap's own corners, {now:0.00} with its leaves'");
            }
        text.Append(was.Substring(was.IndexOf(Shuts, from, StringComparison.Ordinal)));
        File.WriteAllText(file, text.ToString());
    }

    public static void WriteForest(string file)
    {
        const string Opens = "found = new()\n    {\n", Shuts = "    };\n";
        string was = File.ReadAllText(file);
        int from = was.IndexOf(Opens, StringComparison.Ordinal) + Opens.Length;
        var text = new StringBuilder(was.Substring(0, from));
        foreach (ForestTrees.Kind kind in Enum.GetValues(typeof(ForestTrees.Kind)))
        {
            if (!ForestTrees.Standing(kind)) continue;
            var crown = LeafedWood.Without(LeafSheet.Forest, ForestLeafed.Of(kind));
            var heaps = Of(Leaves(crown), ForestHeaps.Many(kind), !ForestHeaps.Round(kind));
            var (corners, before, now) = Fit(ForestHeaps.Round(kind), k => ForestHeaps.Peaked(kind, k), crown, LeafSheet.Forest, heaps);
            text.Append($"        [ForestTrees.Kind.{kind}] = new PlantedHeaps.Heap[] {{ {string.Join(", ", heaps.Select((h, k) => Said(h, corners[k])))} }},\n");
            Console.WriteLine($"{kind}: its outline {before:0.00} off with a heap's own corners, {now:0.00} with its leaves'");
        }
        text.Append(was.Substring(was.IndexOf(Shuts, from, StringComparison.Ordinal)));
        File.WriteAllText(file, text.ToString());
    }

    static string N(float v) => v.ToString("0.##", CultureInfo.InvariantCulture) + "f";

    static string Said(PlantedHeaps.Heap h, Vector3[] corners) => $"new({N(h.top.x)}, {N(h.top.y)}, {N(h.top.z)}, {N(h.half)}, {N(h.deep)}, {string.Join(", ", corners.Select(c => $"{N(c.x)}, {N(c.y)}, {N(c.z)}"))})";

    const int Looks = 12;
    const float Cell = 0.5f, Blurs = 0.9f, Closes = 0.5f, WorstCounts = 0.2f, OpenTo = 0.22f, ShutFrom = 0.55f, NeedlesOpenTo = 0.26f, NeedlesShutFrom = 0.62f, Dense = 0.9f, FirstStep = 0.8f, LastStep = 0.08f;

    sealed class Look
    {
        public Vector2 across, toward;
        public float[] leaves;
    }

    sealed class Fitted
    {
        public int wide, tall;
        public float left, low;
        public Look[] looks;
        public readonly List<(int, int, int)> faces;
        readonly float open, shut;
        float[] seen, soft;

        public Fitted(ForestShapes.Shape crown, Color[] sheet, List<(int, int, int)> faces, (float, float) closes)
        {
            (open, shut) = closes;
            this.faces = faces;
            var leaves = Leaves(crown);
            float reach = leaves.Max(l => new Vector2(l.at.x, l.at.z).magnitude) + 2f;
            (left, low) = (-reach, leaves.Min(l => l.at.y) - 2f);
            (wide, tall) = (Mathf.CeilToInt(2f * reach / Cell), Mathf.CeilToInt((leaves.Max(l => l.at.y) + 2f - low) / Cell));
            (seen, soft) = (new float[wide * tall], new float[wide * tall]);
            looks = Enumerable.Range(0, Looks).Select(k =>
            {
                float a = 2f * Mathf.PI * k / Looks;
                var look = new Look { across = new Vector2(Mathf.Cos(a), Mathf.Sin(a)), toward = new Vector2(-Mathf.Sin(a), Mathf.Cos(a)), leaves = new float[wide * tall] };
                var much = Leafed(look, crown, sheet);
                Soften(much, look.leaves, Blurs);
                return look;
            }).ToArray();
        }

        float[] Leafed(Look look, ForestShapes.Shape crown, Color[] sheet)
        {
            const int Fine = 4;
            int across = wide * Fine, up = tall * Fine, side = Mathf.RoundToInt(Mathf.Sqrt(sheet.Length));
            var leaf = new bool[across * up];
            for (int t = 0; t < crown.tris.Count; t += 3)
            {
                int a = crown.tris[t], b = crown.tris[t + 1], c = crown.tris[t + 2];
                Vector2 A = On(crown.verts[a]), B = On(crown.verts[b]), C = On(crown.verts[c]);
                float d = (B.x - A.x) * (C.y - A.y) - (B.y - A.y) * (C.x - A.x);
                if (Mathf.Abs(d) < 1e-4f) continue;
                int i0 = Mathf.Max(0, (int)Mathf.Min(A.x, Mathf.Min(B.x, C.x))), i1 = Mathf.Min(across - 1, (int)Mathf.Max(A.x, Mathf.Max(B.x, C.x))), j0 = Mathf.Max(0, (int)Mathf.Min(A.y, Mathf.Min(B.y, C.y))), j1 = Mathf.Min(up - 1, (int)Mathf.Max(A.y, Mathf.Max(B.y, C.y)));
                for (int j = j0; j <= j1; j++)
                    for (int i = i0; i <= i1; i++)
                    {
                        float x = i + 0.5f, y = j + 0.5f, u = ((B.x - x) * (C.y - y) - (B.y - y) * (C.x - x)) / d, v = ((C.x - x) * (A.y - y) - (C.y - y) * (A.x - x)) / d;
                        if (u < 0f || v < 0f || u + v > 1f || leaf[j * across + i]) continue;
                        var at = Spot(a) * u + Spot(b) * v + Spot(c) * (1f - u - v);
                        leaf[j * across + i] = !crown.Cut || sheet[Mathf.Clamp((int)(at.y * side), 0, side - 1) * side + Mathf.Clamp((int)(at.x * side), 0, side - 1)].a > 0.5f;
                    }
            }
            var much = new float[wide * tall];
            for (int k = 0; k < leaf.Length; k++)
                if (leaf[k]) much[k / across / Fine * wide + k % across / Fine] += 1f / (Fine * Fine);
            var full = new float[much.Length];
            Soften(much, full, Closes);
            float thin = Mathf.Min(1f, full.Max() / Dense);
            for (int k = 0; k < full.Length; k++) full[k] = Mathf.InverseLerp(open * thin, shut * thin, full[k]);
            return full;

            Vector2 Spot(int k) => crown.Cut ? new Vector2(crown.cut[k].x - Mathf.Floor(crown.cut[k].x), crown.cut[k].y - Mathf.Floor(crown.cut[k].y)) : Vector2.zero;
            Vector2 On(Vector3 p) => new Vector2(p.x * look.across.x + p.z * look.across.y - left, p.y - low) * (Fine / Cell);
        }

        void Soften(float[] of, float[] into, float by)
        {
            int round = Mathf.CeilToInt(2f * by / Cell);
            var aside = new float[of.Length];
            var share = Enumerable.Range(-round, 2 * round + 1).Select(k => Mathf.Exp(-0.5f * k * k * Cell * Cell / (by * by))).ToArray();
            float whole = share.Sum();
            for (int j = 0; j < tall; j++)
                for (int i = 0; i < wide; i++)
                {
                    float sum = 0f;
                    for (int k = Mathf.Max(-round, -i); k <= Mathf.Min(round, wide - 1 - i); k++) sum += share[k + round] * of[j * wide + i + k];
                    aside[j * wide + i] = sum / whole;
                }
            for (int j = 0; j < tall; j++)
                for (int i = 0; i < wide; i++)
                {
                    float sum = 0f;
                    for (int k = Mathf.Max(-round, -j); k <= Mathf.Min(round, tall - 1 - j); k++) sum += share[k + round] * aside[(j + k) * wide + i];
                    into[j * wide + i] = sum / whole;
                }
        }

        public float Off(Vector3[] corners)
        {
            float mean = 0f, worst = 0f;
            foreach (var look in looks)
            {
                Array.Clear(seen, 0, seen.Length);
                foreach (var (a, b, c) in faces) Paint(look, corners[a], corners[b], corners[c]);
                Soften(seen, soft, Blurs);
                float off = 0f, all = 0f;
                for (int k = 0; k < soft.Length; k++)
                {
                    off += (soft[k] - look.leaves[k]) * (soft[k] - look.leaves[k]);
                    all += look.leaves[k] * look.leaves[k];
                }
                mean += off / all / looks.Length;
                worst = Mathf.Max(worst, off / all);
            }
            return Mathf.Sqrt(Mathf.Lerp(mean, worst, WorstCounts));
        }

        void Paint(Look look, Vector3 a, Vector3 b, Vector3 c)
        {
            Vector2 A = On(a), B = On(b), C = On(c);
            float d = (B.x - A.x) * (C.y - A.y) - (B.y - A.y) * (C.x - A.x);
            if (d >= -1e-4f) return;
            int i0 = Mathf.Max(0, (int)Mathf.Min(A.x, Mathf.Min(B.x, C.x))), i1 = Mathf.Min(wide - 1, (int)Mathf.Max(A.x, Mathf.Max(B.x, C.x))), j0 = Mathf.Max(0, (int)Mathf.Min(A.y, Mathf.Min(B.y, C.y))), j1 = Mathf.Min(tall - 1, (int)Mathf.Max(A.y, Mathf.Max(B.y, C.y)));
            for (int j = j0; j <= j1; j++)
                for (int i = i0; i <= i1; i++)
                {
                    float x = i + 0.5f, y = j + 0.5f;
                    float u = ((B.x - x) * (C.y - y) - (B.y - y) * (C.x - x)) / d, v = ((C.x - x) * (A.y - y) - (C.y - y) * (A.x - x)) / d;
                    if (u >= 0f && v >= 0f && u + v <= 1f) seen[j * wide + i] = 1f;
                }

            Vector2 On(Vector3 p) => new((p.x * look.across.x + p.z * look.across.y - left) / Cell, (p.y - low) / Cell);
        }
    }

    static IEnumerable<(int, int, int)> Faces(int first, bool peaked)
    {
        int rim = first + (peaked ? 1 : 3);
        if (!peaked) yield return (first, first + 1, first + 2);
        for (int k = 0; k < 3; k++)
        {
            int next = (k + 1) % 3;
            yield return peaked ? (first, rim + k, rim + next) : (first + k, rim + k, first + next);
            if (!peaked) yield return (first + next, rim + k, rim + next);
        }
    }

    static IEnumerable<Vector3> Corners(PlantedHeaps.Heap h, bool peaked)
    {
        int over = peaked ? 1 : 3;
        for (int k = 0; k < over + 3; k++)
        {
            bool top = k < over;
            float a = -Mathf.PI * (top ? 2f * k : 2f * (k - over) + 1f) / 3f, wide = peaked ? top ? 0.2f : 1.45f : top ? 0.62f : 1.2f, dip = !top ? 0.85f : peaked ? 0f : 0.15f;
            yield return h.top + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * (h.half * wide) + Vector3.down * (h.deep * dip);
        }
    }

    static (List<Vector3[]> corners, float before, float now) Fit(bool round, Func<int, bool> peaked, ForestShapes.Shape crown, LeafSheet sheet, List<PlantedHeaps.Heap> heaps)
    {
        var of = new List<int>();
        var faces = new List<(int, int, int)>();
        for (int h = 0; h < heaps.Count; h++)
        {
            faces.AddRange(Faces(of.Count, peaked(h)));
            of.AddRange(Enumerable.Repeat(h, peaked(h) ? 4 : 6));
        }
        var fitted = new Fitted(crown, IslandSprayPaint.Sheet(sheet)[0], faces, round ? (OpenTo, ShutFrom) : (NeedlesOpenTo, NeedlesShutFrom));
        var corners = heaps.SelectMany((h, k) => Corners(h, peaked(k))).ToArray();
        float before = fitted.Off(corners), best = before;
        for (float step = FirstStep; step > LastStep; step *= 0.6f)
            for (int turn = 0; turn < 12; turn++)
            {
                float had = best;
                for (int k = 0; k < corners.Length * 6; k++)
                {
                    var was = corners[k / 6];
                    corners[k / 6][k % 6 / 2] += k % 2 == 0 ? step : -step;
                    float off = fitted.Off(corners);
                    if (off < best) best = off;
                    else corners[k / 6] = was;
                }
                if (best > had - 1e-4f) break;
            }
        return (Enumerable.Range(0, heaps.Count).Select(h => corners.Where((_, k) => of[k] == h).ToArray()).ToList(), before, best);
    }
}
