using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using UnityEngine;

// Home's waterfall as the game makes it (HomeFallShape), told for the walk page (page/homefall.js): its falling water, its pool and stream, its spray, the wet rock, the stream's bed and the stepping stones, each corner as sixteen numbers a column at a time; where its pool can be swum in; and its ferns and the village's own sprays of leaves as plants among the others.
public static class Fell
{
    public const float PoolCell = 0.5f, SprayCell = 26f;
    const int PoolAcross = 80;

    public static void Write(string folder, HomeFallShape fall, Vector3 corner)
    {
        var pieces = new Dictionary<string, object>();
        foreach (var (name, p) in new[] { ("sheet", fall.sheet), ("stream", fall.stream), ("mist", fall.mist), ("wall", fall.wall), ("wallfar", fall.wallFar), ("steps", fall.steps), ("bed", fall.bed) })
        {
            using var w = new BinaryWriter(File.Create(Path.Combine(folder, $"fell-{name}.bin")));
            Vector3 N(int k) => k < p.normal.Count ? p.normal[k] : Vector3.up;
            var columns = new List<Func<int, float>>
            {
                k => p.at[k].x + corner.x, k => p.at[k].y, k => p.at[k].z + corner.z, k => p.uv[k].x, k => p.uv[k].y, k => p.more[k].x, k => p.more[k].y, k => p.more[k].z, k => p.more[k].w,
                k => p.tint[k].r, k => p.tint[k].g, k => p.tint[k].b, k => p.tint[k].a, k => N(k).x, k => N(k).y, k => N(k).z,
            };
            foreach (var c in columns)
            {
                var bytes = Enumerable.Range(0, p.at.Count).Select(k => BitConverter.GetBytes(Mathf.Round(c(k) * 512f) / 512f)).ToArray();
                for (int part = 0; part < 4; part++) foreach (var b in bytes) w.Write(b[part]);
            }
            var steps = new List<int>();
            int was = 0;
            foreach (int t in p.tris)
            {
                int by = t - was;
                steps.Add(by >= 0 ? by * 2 : -by * 2 - 1);
                was = t;
            }
            for (int part = 0; part < 3; part++) foreach (int by in steps) w.Write((byte)(by >> (8 * part)));
            pieces[name] = new { corners = p.at.Count, tris = p.tris.Count / 3 };
        }
        var pool = Pool(fall);
        File.WriteAllBytes(Path.Combine(folder, "fell-pool.bin"), pool);
        float[] At(Vector3 v) => new[] { v.x + corner.x, v.y, v.z + corner.z }.Select(x => Mathf.Round(x * 1000f) / 1000f).ToArray();
        File.WriteAllText(Path.Combine(folder, "fell.json"), JsonSerializer.Serialize(new
        {
            foot = At(fall.foot), lip = At(fall.lip), stones = At(fall.stepsAt), pieces, along = fall.along.Where((_, k) => k % 6 == 0).Select(At).ToArray(),
            pool = new { x = fall.foot.x + corner.x - PoolAcross * PoolCell * 0.5f, z = fall.foot.z + corner.z - PoolAcross * PoolCell * 0.5f, across = PoolAcross, cell = PoolCell, level = fall.foot.y },
        }));
        Console.WriteLine($"fell: foot {string.Join(",", At(fall.foot))}, stones {string.Join(",", At(fall.stepsAt))}, {pool.Count(b => b > 0) * PoolCell * PoolCell:0} m2 of pool; {string.Join(", ", new[] { fall.wall, fall.bed, fall.stream, fall.sheet }.Select(p => p.tris.Count / 3))} faces");
    }

    static byte[] Pool(HomeFallShape fall)
    {
        var wet = new byte[PoolAcross * PoolAcross];
        var from = fall.foot - new Vector3(1f, 0f, 1f) * (PoolAcross * PoolCell * 0.5f);
        var s = fall.stream;
        for (int t = 0; t + 2 < s.tris.Count; t += 3)
        {
            Vector3 a = s.at[s.tris[t]] - from, b = s.at[s.tris[t + 1]] - from, c = s.at[s.tris[t + 2]] - from;
            if (new[] { a, b, c }.Any(p => Mathf.Abs(p.y) > 0.12f || p.x < 0f || p.z < 0f || p.x >= PoolAcross * PoolCell || p.z >= PoolAcross * PoolCell)) continue;
            float turned = (b.x - a.x) * (c.z - a.z) - (b.z - a.z) * (c.x - a.x);
            if (Mathf.Abs(turned) < 1e-6f) continue;
            for (int j = Mathf.FloorToInt(Mathf.Min(a.z, Mathf.Min(b.z, c.z)) / PoolCell); j <= Mathf.FloorToInt(Mathf.Max(a.z, Mathf.Max(b.z, c.z)) / PoolCell); j++)
                for (int i = Mathf.FloorToInt(Mathf.Min(a.x, Mathf.Min(b.x, c.x)) / PoolCell); i <= Mathf.FloorToInt(Mathf.Max(a.x, Mathf.Max(b.x, c.x)) / PoolCell); i++)
                {
                    float x = (i + 0.5f) * PoolCell, z = (j + 0.5f) * PoolCell;
                    float u = ((x - a.x) * (c.z - a.z) - (z - a.z) * (c.x - a.x)) / turned, v = ((b.x - a.x) * (z - a.z) - (b.z - a.z) * (x - a.x)) / turned;
                    if (u >= -0.05f && v >= -0.05f && u + v <= 1.05f) wet[j * PoolAcross + i] = 1;
                }
        }
        return wet;
    }

    public static void Green(List<Stand> stands, HomeFallShape fall) => Sprays(stands, "Fall ferns", CutLeaves.SheetOf(LeafSpray.FernFronds), fall.green.at, fall.green.normals, fall.green.cut, fall.green.triangles, 260f, 12f);

    public static void Village(List<Stand> stands, IslandPlan plan)
    {
        var laid = HomeVillageLaid.PlanOf(plan);
        HomeVillageMade.Hand(() => laid, null);
        var made = HomeVillageMade.Settlement(laid);
        var mesh = KitMesh.Made();
        foreach (var b in made.buildings)
        {
            var at = CottageDress.Corner(b);
            mesh.Add(SettlementKinds.Make(b, CottageDress.Below(b, (x, z) => laid.Ground(new Vector2(x, z)))), new Vector3(at.x, b.floor, at.y), Quaternion.Euler(0f, b.Turn, 0f), b.mirrored);
        }
        foreach (var (recipe, corner, turn) in made.pieces) mesh.Add(recipe, corner, Quaternion.Euler(0f, turn, 0f));
        var c = new Vector3(plan.centre.x, 0f, plan.centre.y);
        for (int sheet = 0; sheet < CityLooks.CutSheets.Length; sheet++)
            if (mesh.skins.Find(k => k.look == CityLooks.CutSheets[sheet]) is { } s) Sprays(stands, "Village sprays", sheet, s.vertices.Select(v => v - c).ToList(), s.normals, s.uvs, s.triangles, 4000f, SprayCell);
    }

    const float FinerTo = 55f, FewerGrown = 1.65f;
    const int FewerEach = 3;

    static ForestShapes.Shape Fewer(ForestShapes.Shape s)
    {
        var root = Enumerable.Range(0, s.verts.Count).ToArray();
        int Root(int i)
        {
            while (root[i] != i) i = root[i] = root[root[i]];
            return i;
        }
        for (int t = 0; t < s.tris.Count; t += 3) for (int k = 1; k < 3; k++) root[Root(s.tris[t + k])] = Root(s.tris[t]);
        var pieces = Enumerable.Range(0, s.verts.Count).GroupBy(Root).ToList();
        var made = new ForestShapes.Shape { cutSheet = s.cutSheet, cutFrom = 0 };
        var at = new Dictionary<int, int>();
        for (int p = 0; p < pieces.Count; p += FewerEach)
        {
            var middle = pieces[p].Aggregate(Vector3.zero, (sum, v) => sum + s.verts[v]) / pieces[p].Count();
            foreach (int v in pieces[p])
            {
                at[v] = made.verts.Count;
                made.verts.Add(middle + (s.verts[v] - middle) * FewerGrown);
                made.normals.Add(s.normals[v]);
                made.colors.Add(s.colors[v]);
                made.sway.Add(s.sway[v]);
                made.cut.Add(s.cut[v]);
            }
        }
        foreach (int v in s.tris) if (at.TryGetValue(v, out int i)) made.tris.Add(i);
        return made;
    }

    static void Sprays(List<Stand> stands, string name, int sheet, List<Vector3> at, List<Vector3> normals, List<Vector2> cut, List<int> triangles, float to, float cell)
    {
        var cells = new Dictionary<(int, int), List<int>>();
        for (int t = 0; t + 2 < triangles.Count; t += 3)
        {
            var p = at[triangles[t]];
            var key = (Mathf.FloorToInt(p.x / cell), Mathf.FloorToInt(p.z / cell));
            if (!cells.TryGetValue(key, out var own)) cells[key] = own = new List<int>();
            for (int k = 0; k < 3; k++) own.Add(triangles[t + k]);
        }
        int n = 0;
        foreach (var (key, own) in cells.OrderBy(c => c.Key))
        {
            var foot = new Vector3((key.Item1 + 0.5f) * cell, Mathf.Round(own.Min(k => at[k].y)), (key.Item2 + 0.5f) * cell);
            var s = new ForestShapes.Shape { cutSheet = sheet, cutFrom = 0 };
            var known = new Dictionary<int, int>();
            foreach (int k in own)
            {
                if (!known.TryGetValue(k, out int i))
                {
                    known[k] = i = s.verts.Count;
                    s.verts.Add(at[k] - foot);
                    s.normals.Add(normals[k]);
                    s.colors.Add(Color.white);
                    s.sway.Add(Vector4.zero);
                    s.cut.Add(cut[k]);
                }
                s.tris.Add(i);
            }
            var stand = new Stand($"{name} {sheet}.{n++}", (s, FinerTo), (Fewer(s), to)) { shadow = true, foot = 1f };
            stand.places.Add(Matrix4x4.TRS(foot, Quaternion.identity, Vector3.one));
            stands.Add(stand);
        }
    }
}
