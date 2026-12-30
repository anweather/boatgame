// Whether the ground's edge round its broken rock is shut upright too (#1770): where a square is left out of an island's grid and the rock drawn just within its edge lies lower than the ground beyond, a level look from over the rock at the bank between them must meet a drawn face turned this way, or one sees under the ground to the sea. The sea's own bed is not looked at. PiecesWhole looks straight down and cannot see it.
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public sealed class EdgesWhole
{
    const int Along = 4;
    public const float Low = 0.25f, From = 1.2f, Past = 1.5f, TallFrom = 1.5f;

    public int looks, open, turned, tall;
    public float most;
    public readonly List<(Vector3 at, float high)> opens = new();

    readonly Dictionary<(int, int), List<(Vector3 a, Vector3 b, Vector3 c)>> faces = new();
    readonly float step, half;

    public EdgesWhole(IBrokenRock rock, int n, float step, float half, int level)
    {
        (this.step, this.half) = (step, half);
        var keys = rock.Chunks.At(level);
        var pieces = new CliffPiece[keys.Count];
        Parallel.For(0, keys.Count, k => pieces[k] = rock.Piece(keys[k], out _));
        foreach (var piece in pieces)
            if (piece != null)
                foreach (var part in new[] { piece.rock, piece.ground })
                    for (int t = 0; t < part.tris.Length; t += 3) Laid(part.corners[part.tris[t]].at, part.corners[part.tris[t + 1]].at, part.corners[part.tris[t + 2]].at);
        for (int j = 1; j < n - 2; j++)
            for (int i = 1; i < n - 2; i++)
            {
                if (!rock.Hole(i, j)) continue;
                for (int e = 0; e < 4; e++)
                {
                    int a = e == 0 ? 1 : e == 1 ? -1 : 0, b = e == 2 ? 1 : e == 3 ? -1 : 0;
                    if (rock.Hole(i + a, j + b)) continue;
                    for (int s = 0; s < Along; s++)
                    {
                        float along = (s + 0.5f) / Along, u = a > 0 ? 1f : a < 0 ? 0f : along, v = b > 0 ? 1f : b < 0 ? 0f : along;
                        Look(rock, new Vector3((i + u) * step - half, 0f, (j + v) * step - half), new Vector3(a, 0f, b));
                    }
                }
            }
    }

    int Square(float v) => Mathf.FloorToInt((v + half) / step);

    void Laid(Vector3 a, Vector3 b, Vector3 c)
    {
        Vector3 lo = Vector3.Min(a, Vector3.Min(b, c)), hi = Vector3.Max(a, Vector3.Max(b, c));
        for (int j = Square(lo.z); j <= Square(hi.z); j++)
            for (int i = Square(lo.x); i <= Square(hi.x); i++)
            {
                if (!faces.TryGetValue((i, j), out var some)) faces[(i, j)] = some = new List<(Vector3, Vector3, Vector3)>();
                some.Add((a, b, c));
            }
    }

    void Look(IBrokenRock rock, Vector3 at, Vector3 way)
    {
        float ground = rock.Drawn(at.x, at.z), top = float.MinValue;
        at.y = ground;
        if (ground < 0f) return;
        var above = at - way * 0.05f + Vector3.up * 0.6f;
        if (Met(above, Vector3.down, 60f, out float down, out _)) top = above.y - down;
        if (top == float.MinValue || top > ground - Low) return;
        for (float y = ground - 0.1f; y > Mathf.Max(top, ground - 12f) + 0.1f; y -= 0.5f)
        {
            looks++;
            var from = new Vector3(at.x, y, at.z) - way * From;
            if (Met(from, way, From + Past, out _, out bool this_way))
            {
                if (!this_way) turned++;
                continue;
            }
            open++;
            if (ground - top > TallFrom) tall++;
            opens.Add((new Vector3(at.x, y, at.z), ground - top));
            most = Mathf.Max(most, ground - top);
        }
    }

    bool Met(Vector3 from, Vector3 way, float far, out float off, out bool facing)
    {
        off = far;
        facing = false;
        bool met = false;
        var to = from + way * far;
        for (int j = Square(Mathf.Min(from.z, to.z)); j <= Square(Mathf.Max(from.z, to.z)); j++)
            for (int i = Square(Mathf.Min(from.x, to.x)); i <= Square(Mathf.Max(from.x, to.x)); i++)
            {
                if (!faces.TryGetValue((i, j), out var some)) continue;
                foreach (var (a, b, c) in some)
                {
                    var n = Vector3.Cross(b - a, c - a);
                    float d = Vector3.Dot(n, way);
                    if (Mathf.Abs(d) < 1e-9f) continue;
                    float t = Vector3.Dot(n, a - from) / d;
                    if (t < 0f || t > off) continue;
                    var p = from + way * t;
                    float slack = -1e-4f * n.sqrMagnitude;
                    if (Vector3.Dot(Vector3.Cross(b - a, p - a), n) < slack || Vector3.Dot(Vector3.Cross(c - b, p - b), n) < slack || Vector3.Dot(Vector3.Cross(a - c, p - c), n) < slack) continue;
                    (off, facing, met) = (t, d < 0f, true);
                }
            }
        return met;
    }

    public override string ToString() => $"open {open} of {looks} looks at a bank under the ground's edge, {tall} of them over {TallFrom} m, turned away {turned}, the highest {most:0.0} m" + (open == 0 ? "" : $", such as {opens[open / 2].at}");
}
