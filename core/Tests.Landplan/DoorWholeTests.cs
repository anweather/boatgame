// The Evening Door's rock has no window but its arch (#1754): looked at over the sea from eight sides, near and from 3 km, at each of its finenesses and as the far view draws it, nowhere does one look into the rock through its wall, as one does where faces are missing: the first face met shows its inside, metres behind the faces round it. Left out: the seam where the rock ends on the island's ground, and single faces turned over, which lie as deep as their neighbours.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public sealed class DoorWholeTests
{
    const int Wide = 1100, High = 420;
    const float Cell = 1f, Low = 1f, LeastWindow = 16f, LeastDeep = 6f;
    const int OnTheFinest = 1;

    static string Assets(string folder)
    {
        for (var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory); d != null; d = d.Parent)
        {
            var at = Path.Combine(d.FullName, "unity", "Assets", "StreamingAssets", folder);
            if (Directory.Exists(at)) return at;
        }
        throw new DirectoryNotFoundException(folder);
    }

    sealed class Picture
    {
        readonly Vector3 eye, ahead, right;
        readonly float off;
        public readonly float[] near = new float[Wide * High];
        public readonly bool[] outside = new bool[Wide * High], ground = new bool[Wide * High];

        public Picture(float bearing, float off)
        {
            this.off = off;
            (float s, float c) = MathF.SinCos(bearing * Mathf.PI / 180f);
            ahead = new Vector3(-s, 0f, -c);
            right = new Vector3(ahead.z, 0f, -ahead.x);
            eye = -ahead * off + Vector3.up * 6f;
            Array.Fill(near, float.MaxValue);
        }

        public Picture(Picture ground)
        {
            (eye, ahead, right, off) = (ground.eye, ground.ahead, ground.right, ground.off);
            Array.Copy(ground.near, near, near.Length);
            for (int k = 0; k < near.Length; k++) outside[k] = this.ground[k] = near[k] < float.MaxValue;
        }

        Vector3 On(Vector3 p)
        {
            var to = p - eye;
            float deep = Vector3.Dot(to, ahead), grow = off / Mathf.Max(deep, 1f);
            return new Vector3(Vector3.Dot(to, right) * grow / Cell + 0.5f * Wide, (to.y * grow + 6f - Low) / Cell, deep);
        }

        public void Take(IReadOnlyList<Vector3> at, IReadOnlyList<int> tris)
        {
            for (int k = 0; k < tris.Count; k += 3)
            {
                Vector3 a = On(at[tris[k]]), b = On(at[tris[k + 1]]), c = On(at[tris[k + 2]]);
                if (Mathf.Min(a.z, Mathf.Min(b.z, c.z)) < 20f) continue;
                float ux = b.x - a.x, uy = b.y - a.y, vx = c.x - a.x, vy = c.y - a.y, det = ux * vy - vx * uy;
                if (Mathf.Abs(det) < 1e-7f) continue;
                int x0 = Mathf.Max(0, Mathf.CeilToInt(Mathf.Min(a.x, Mathf.Min(b.x, c.x)) - 0.5f)), x1 = Mathf.Min(Wide - 1, Mathf.FloorToInt(Mathf.Max(a.x, Mathf.Max(b.x, c.x)) - 0.5f));
                int y0 = Mathf.Max(0, Mathf.CeilToInt(Mathf.Min(a.y, Mathf.Min(b.y, c.y)) - 0.5f)), y1 = Mathf.Min(High - 1, Mathf.FloorToInt(Mathf.Max(a.y, Mathf.Max(b.y, c.y)) - 0.5f));
                for (int y = y0; y <= y1; y++)
                    for (int x = x0; x <= x1; x++)
                    {
                        float px = x + 0.5f - a.x, py = y + 0.5f - a.y, u = (px * vy - vx * py) / det, v = (ux * py - px * uy) / det;
                        if (u < 0f || v < 0f || u + v > 1f) continue;
                        float deep = a.z + (b.z - a.z) * u + (c.z - a.z) * v;
                        int cell = y * Wide + x;
                        if (deep >= near[cell]) continue;
                        near[cell] = deep;
                        outside[cell] = det < 0f;
                        ground[cell] = false;
                    }
            }
        }

        static float Middle(List<float> all)
        {
            all.Sort();
            return all.Count == 0 ? 0f : all[all.Count / 2];
        }

        Vector3 At(int cell)
        {
            float shrink = near[cell] / off;
            return eye + ahead * near[cell] + right * ((cell % Wide + 0.5f - 0.5f * Wide) * Cell * shrink) + Vector3.up * (((cell / Wide + 0.5f) * Cell + Low - 6f) * shrink);
        }

        public List<(float area, float deep, Vector3 middle)> Windows()
        {
            var seen = new bool[near.Length];
            var found = new List<(float, float, Vector3)>();
            var line = new List<int>();
            var rim = new List<float>();
            var inside = new List<float>();
            for (int s = 0; s < near.Length; s++)
            {
                if (seen[s] || near[s] == float.MaxValue || outside[s]) continue;
                line.Clear();
                line.Add(s);
                rim.Clear();
                inside.Clear();
                seen[s] = true;
                var sum = Vector3.zero;
                bool seam = false;
                for (int k = 0; k < line.Count; k++)
                {
                    int x = line[k] % Wide, y = line[k] / Wide;
                    sum += At(line[k]);
                    inside.Add(near[line[k]]);
                    for (int d = 0; d < 4; d++)
                    {
                        int i = x + (d == 0 ? 1 : d == 1 ? -1 : 0), j = y + (d == 2 ? 1 : d == 3 ? -1 : 0), o = j * Wide + i;
                        if (i < 0 || j < 0 || i >= Wide || j >= High || seen[o] || near[o] == float.MaxValue) continue;
                        if (outside[o])
                        {
                            rim.Add(near[o]);
                            seam |= ground[o];
                            continue;
                        }
                        seen[o] = true;
                        line.Add(o);
                    }
                }
                float deep = Middle(inside) - Middle(rim);
                if (!seam && deep > LeastDeep && line.Count * Cell * Cell >= LeastWindow) found.Add((line.Count * Cell * Cell, deep, sum / line.Count));
            }
            return found;
        }
    }

    static (List<Vector3> at, List<int> tris) Ground(DoorRock rock, EveningDoorIsle isle)
    {
        const float Half = EveningDoorPlace.Half;
        int n = new IslandPlan { half = Half }.GridPoints(out float step);
        var heights = new float[n * n];
        for (int k = 0; k < heights.Length; k++) heights[k] = isle.Height(new Vector2(k % n * step - Half, k / n * step - Half));
        var door = new DoorCliffs(rock, heights, n, step, Half);
        var at = new List<Vector3>();
        var tris = new List<int>();
        for (int k = 0; k < heights.Length; k++) at.Add(new Vector3(k % n * step - Half, heights[k], k / n * step - Half));
        for (int j = 0; j < n - 1; j++)
            for (int i = 0; i < n - 1; i++)
            {
                int k = j * n + i;
                if (Mathf.Max(Mathf.Max(heights[k], heights[k + 1]), Mathf.Max(heights[k + n], heights[k + n + 1])) < 0f || door.InHole(at[k].x + 0.5f * step, at[k].z + 0.5f * step)) continue;
                tris.AddRange(new[] { k, k + n, k + 1, k + 1, k + n, k + n + 1 });
            }
        return (at, tris);
    }

    static string Name(int level) => level == DoorRock.Levels ? "the far view" : $"fineness {level}";

    [Test]
    public void NoWindowButTheArchFromEightSides()
    {
        string folder = Assets(EveningDoorHanded.FolderName);
        var rock = DoorRock.Read(folder);
        var (at, tris) = Ground(rock, EveningDoorHanded.Read(folder, rock));
        var windows = new List<(int level, float area, string said)>();
        var looks = Enumerable.Range(0, 16).Select(k => (bearing: 45f * (k % 8), off: k < 8 ? 3000f : 900f)).ToArray();
        System.Threading.Tasks.Parallel.ForEach(looks, look =>
        {
            var ground = new Picture(look.bearing, look.off);
            ground.Take(at, tris);
            for (int level = 0; level <= DoorRock.Levels; level++)
            {
                var picture = new Picture(ground);
                if (level == DoorRock.Levels) picture.Take(rock.far.at, rock.far.tris);
                else foreach (var c in rock.cubes) picture.Take(c.levels[level].at, c.levels[level].tris);
                foreach (var (area, deep, middle) in picture.Windows())
                    lock (windows) windows.Add((level, area, $"{Name(level)}, from {look.bearing:0} degrees at {look.off:0} m: {area:0} m2, {deep:0} m deep, at {middle}"));
            }
        });
        TestContext.Out.WriteLine(string.Join("; ", Enumerable.Range(0, DoorRock.Levels + 1).Select(level => $"{Name(level)}: {windows.Count(w => w.level == level)} windows, {windows.Where(w => w.level == level).Sum(w => w.area):0} m2")));
        Assert.That(windows.Where(w => w.level > 0).OrderByDescending(w => w.area).Select(w => w.said), Is.Empty);
        Assert.That(windows.Count(w => w.level == 0), Is.LessThanOrEqualTo(OnTheFinest), "the finest skin's cracks where squares of unlike steps meet");
    }
}
