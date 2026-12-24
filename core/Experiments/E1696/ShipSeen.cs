// The ship as her crew's eyes have her in the way (#1696): where the eyes at the wheel, in the bow and in the crow's nest are, her own parts (ShipParts) as boxes for the sea bench, and what her parts and sails hide of the water ahead, by rays.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class ShipSeen
{
    const float YardRound = 0.12f;

    public static readonly (string name, Vector3 at)[] Eyes =
    {
        ("wheel", ShipPlan.HelmEye),
        ("bow", new Vector3(0.9f, ShipPlan.ForeDeck + ShipPlan.Eye, 12.4f)),
        ("nest", new Vector3(0.75f, ShipPlan.NestFloor + ShipPlan.Eye, ShipPlan.MainMast.z + 0.6f)),
    };

    public static Vector3 EyeOf(string name) => Eyes.First(e => e.name == name).at;

    public static float Over(Vector3 eye) => eye.y - ShipPlan.Waterline;

    public readonly struct Block
    {
        public readonly Vector3 at, right, up, ahead;

        public Block(Vector3 at, Vector3 size, Vector3 r, Vector3 u, Vector3 f)
        {
            this.at = at;
            right = r * (size.x * 0.5f);
            up = u * (size.y * 0.5f);
            ahead = f * (size.z * 0.5f);
        }

        public bool Crosses(Vector3 from, Vector3 way, float far)
        {
            float near = 0.05f, end = far;
            var to = at - from;
            foreach (var axis in new[] { right, up, ahead })
            {
                float half = axis.magnitude;
                if (half < 1e-5f) return false;
                var unit = axis / half;
                float along = Vector3.Dot(way, unit), middle = Vector3.Dot(to, unit);
                if (Mathf.Abs(along) < 1e-6f)
                {
                    if (Mathf.Abs(middle) > half) return false;
                    continue;
                }
                float a = (middle - half) / along, b = (middle + half) / along;
                near = Mathf.Max(near, Mathf.Min(a, b));
                end = Mathf.Min(end, Mathf.Max(a, b));
            }
            return near < end;
        }
    }

    public static readonly Block[] Hull = ShipParts.All.Where(p => p.kind is not (BuiltParts.Kind.Ceiling or BuiltParts.Kind.Frame or BuiltParts.Kind.Wheel))
        .Select(p => new Block(p.at, p.size, p.Right, p.Up, p.Forward)).ToArray();

    public static IEnumerable<Block> Sails(float set, float braced)
    {
        if (set <= 0f) yield break;
        var turn = Quaternion.Euler(0f, braced, 0f);
        foreach (var m in ShipPlan.Masts)
        {
            var h = SailShape.ShipHang(new SailShape.Hang(), m, set, YardRound);
            for (int j = 0; j + 1 < h.y.Length; j++)
            {
                float y = (h.y[j] + h.y[j + 1]) * 0.5f, wide = (h.wide[j] + h.wide[j + 1]) * 0.5f, clear = (h.clear[j] + h.clear[j + 1]) * 0.5f;
                yield return new Block(new Vector3(0f, y, m.z) + turn * new Vector3(0f, 0f, clear), new Vector3(wide, Mathf.Abs(h.y[j + 1] - h.y[j]), 0.02f), turn * Vector3.right, Vector3.up, turn * Vector3.forward);
            }
        }
    }

    public static bool Sees(Block[] inTheWay, Vector3 eye, Vector2 water)
    {
        var to = new Vector3(water.x, ShipPlan.Waterline, water.y) - eye;
        float far = to.magnitude;
        var way = to / far;
        foreach (var b in inTheWay) if (b.Crosses(eye, way, Mathf.Min(far, 45f))) return false;
        return true;
    }

    public static float Share(Block[] inTheWay, Vector3 eye, float aheadOfStem, float halfWide)
    {
        int seen = 0, all = 0;
        for (float x = -halfWide; x <= halfWide + 1e-3f; x += halfWide / 40f, all++) if (Sees(inTheWay, eye, new Vector2(x, ShipPlan.Bow + aheadOfStem))) seen++;
        return seen / (float)all;
    }

    public static float ShareAt(Block[] inTheWay, Vector3 eye, float off)
    {
        int seen = 0, all = 0;
        foreach (float side in new[] { -1f, 1f })
            for (float b = off - 2f; b <= off + 2f; b += 0.5f)
                for (float d = 60f; d <= 100f; d += 10f, all++)
                    if (Sees(inTheWay, eye, new Vector2(eye.x + side * Mathf.Sin(b * Mathf.Deg2Rad) * d, eye.z + Mathf.Cos(b * Mathf.Deg2Rad) * d))) seen++;
        return seen / (float)all;
    }

    public static void Write(string folder, Vector2 stem, float yaw, float set = 0f)
    {
        Directory.CreateDirectory(folder);
        var corners = new List<float>();
        var tris = new List<int>();
        var turn = Quaternion.Euler(0f, yaw, 0f);
        Vector3 World(Vector3 p) => turn * (p - new Vector3(0f, ShipPlan.Waterline, ShipPlan.Bow)) + new Vector3(stem.x, 0f, stem.y);
        foreach (var b in Hull.Concat(Sails(set, 0f)))
        {
            var axes = new[] { b.right, b.up, b.ahead };
            for (int a = 0; a < 3; a++)
                foreach (float side in new[] { -1f, 1f })
                {
                    Vector3 n = turn * (axes[a].normalized * side), u = axes[(a + 1) % 3], v = axes[(a + 2) % 3];
                    int first = corners.Count / 8;
                    foreach (var (i, j) in new[] { (-1f, -1f), (1f, -1f), (1f, 1f), (-1f, 1f) })
                    {
                        var p = World(b.at + axes[a] * side + u * i + v * j);
                        corners.AddRange(new[] { p.x, p.y, p.z, n.x, n.y, n.z, 0f, 0f });
                    }
                    tris.AddRange(new[] { first, first + 1, first + 2, first, first + 2, first + 3 });
                }
        }
        void Raw(string name, Array data)
        {
            var bytes = new byte[data.Length * 4];
            Buffer.BlockCopy(data, 0, bytes, 0, bytes.Length);
            File.WriteAllBytes(Path.Combine(folder, name), bytes);
        }
        Raw("hull-vertices.bin", corners.ToArray());
        Raw("hull-triangles.bin", tris.ToArray());
    }
}
